param(
    [string] $GamePath,
    [ValidateSet('Install', 'Remove')]
    [string] $Mode = 'Install',
    [string] $LoaderArchive
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Get-ModLoaders.ps1"

function Test-GameDirectory([string] $Folder) {
    return (Test-Path -LiteralPath (Join-Path $Folder 'SonsOfTheForest.exe') -PathType Leaf) -and
           (Test-Path -LiteralPath (Join-Path $Folder 'GameAssembly.dll') -PathType Leaf) -and
           (Test-Path -LiteralPath (Join-Path $Folder 'SonsOfTheForest_Data') -PathType Container)
}

function Find-SteamGame {
    $steamRoots = @(
        (Get-ItemProperty 'HKCU:\Software\Valve\Steam' -ErrorAction SilentlyContinue).SteamPath
        (Get-ItemProperty 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam' -ErrorAction SilentlyContinue).InstallPath
        (Join-Path ${env:ProgramFiles(x86)} 'Steam')
    ) | Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Container) } | Select-Object -Unique

    $libraries = foreach ($steam in $steamRoots) {
        $steam
        $vdf = Join-Path $steam 'steamapps/libraryfolders.vdf'
        if (Test-Path -LiteralPath $vdf -PathType Leaf) {
            foreach ($match in [regex]::Matches([IO.File]::ReadAllText($vdf), '"path"\s+"([^"]+)"')) {
                $match.Groups[1].Value.Replace('\\', '\')
            }
        }
    }

    foreach ($library in ($libraries | Select-Object -Unique)) {
        $apps = Join-Path $library 'steamapps'
        $manifest = Join-Path $apps 'appmanifest_1326470.acf'
        $directory = 'Sons Of The Forest'
        if (Test-Path -LiteralPath $manifest -PathType Leaf) {
            $match = [regex]::Match([IO.File]::ReadAllText($manifest), '"installdir"\s+"([^"]+)"')
            if ($match.Success) { $directory = $match.Groups[1].Value }
        }
        $candidate = Join-Path (Join-Path $apps 'common') $directory
        if (Test-GameDirectory $candidate) { return $candidate }
    }
}

function Install-Loader([string] $Name, [string] $Folder, [string] $Archive) {
    $files = if ($Name -eq 'BepInEx') {
        @('BepInEx', 'dotnet', 'doorstop_config.ini', '.doorstop_version', 'winhttp.dll')
    } else {
        @('_Redloader', 'doorstop_config.ini', 'version.dll')
    }

    foreach ($entry in @($files) + @('version.dll', 'winhttp.dll', '_Redloader', 'BepInEx')) {
        if (Test-Path -LiteralPath (Join-Path $Folder $entry)) {
            throw 'An existing loader or incomplete installation was found. Repair it before continuing.'
        }
    }

    $tempRoot = [IO.Path]::GetTempPath().TrimEnd('\')
    $temp = Join-Path $tempRoot "SonsFieldKit-$([guid]::NewGuid())"
    New-Item $temp -ItemType Directory | Out-Null
    try {
        if (!$Archive) {
            Write-Host "Downloading $Name $($ModLoaders[$Name].Version)..."
            $Archive = Join-Path $temp 'loader.zip'
            Get-VerifiedLoaderArchive $Name $Archive -Download
        } else {
            Get-VerifiedLoaderArchive $Name $Archive
        }
        $expanded = Join-Path $temp 'loader'
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path -LiteralPath $Archive).ProviderPath, $expanded)
        if ($Name -eq 'BepInEx') { $expanded = Join-Path $expanded 'BepInExPack' }
        foreach ($entry in $files) {
            if (!(Test-Path -LiteralPath (Join-Path $expanded $entry))) { throw "$Name archive is incomplete." }
        }
        foreach ($entry in $files) {
            Copy-Item -LiteralPath (Join-Path $expanded $entry) -Destination $Folder -Recurse
        }
    } finally {
        if ((Split-Path -Parent $temp) -eq $tempRoot) {
            Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
}

try {
    if (!$GamePath) {
        $detected = Find-SteamGame
        if ($detected) {
            Write-Host "Found: $detected"
            $GamePath = Read-Host 'Press Enter to use this folder or enter another path'
            if (!$GamePath) { $GamePath = $detected }
        } else {
            $GamePath = Read-Host 'Enter the folder containing SonsOfTheForest.exe'
        }
    }
    if (!$GamePath -or !(Test-GameDirectory ($GamePath.Trim().Trim('"')))) {
        throw 'Select the installed Sons of the Forest game folder.'
    }
    $GamePath = (Resolve-Path -LiteralPath ($GamePath.Trim().Trim('"'))).ProviderPath
    $gameExe = Join-Path $GamePath 'SonsOfTheForest.exe'
    $running = Get-Process -Name SonsOfTheForest -ErrorAction SilentlyContinue |
        Where-Object { !$_.Path -or $_.Path -eq $gameExe }
    if ($running) {
        throw 'Close Sons of the Forest before running the installer.'
    }

    $redMod = 'Mods/SonsFieldKit.dll'
    $redMetadata = 'Mods/SonsFieldKit/manifest.json'
    $bepMod = 'BepInEx/plugins/SonsFieldKit.BepInEx.dll'
    if ($Mode -eq 'Remove') {
        foreach ($relative in @($redMod, $redMetadata, $bepMod)) {
            $file = Join-Path $GamePath $relative
            if (Test-Path -LiteralPath $file -PathType Leaf) {
                Remove-Item -LiteralPath $file -ErrorAction Stop
            }
        }
        Write-Host 'Sons Field Kit removed.'
        exit 0
    }

    $redPresent = Test-Path -LiteralPath (Join-Path $GamePath '_Redloader')
    $bepPresent = Test-Path -LiteralPath (Join-Path $GamePath 'BepInEx')
    if ($redPresent -and $bepPresent) {
        throw 'Both RedLoader and BepInEx are present. Select a game folder with one loader.'
    }
    $name = if ($redPresent) { 'RedLoader' } else { 'BepInEx' }
    $payload = if ($redPresent) { @($redMetadata, $redMod) } else { @($bepMod) }
    $loaderFiles = if ($redPresent) {
        @('_Redloader/net6/RedLoader.dll', '_Redloader/net6/SonsSdk.dll', 'version.dll')
    } else {
        @('BepInEx/core/BepInEx.Unity.IL2CPP.dll', 'winhttp.dll')
    }

    foreach ($relative in $payload) {
        if (!(Test-Path -LiteralPath (Join-Path $PSScriptRoot $relative) -PathType Leaf)) {
            throw 'Extract the whole Windows ZIP before running the installer.'
        }
    }
    if (!$redPresent -and !$bepPresent) { Install-Loader $name $GamePath $LoaderArchive }
    foreach ($relative in @($loaderFiles) + @('doorstop_config.ini')) {
        if (!(Test-Path -LiteralPath (Join-Path $GamePath $relative) -PathType Leaf)) {
            throw "$name is incomplete or incompatible. Repair it before installing the mod."
        }
    }
    foreach ($relative in $payload) {
        $target = Join-Path $GamePath $relative
        New-Item (Split-Path -Parent $target) -ItemType Directory -Force | Out-Null
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $relative) -Destination $target -Force
    }
    Write-Host "Sons Field Kit installed for $name. Start the game, load Single Player, and press F5."
} catch {
    Write-Error $_.Exception.Message -ErrorAction Continue
    exit 1
}
