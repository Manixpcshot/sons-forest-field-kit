param(
    [string] $GamePath,
    [ValidateSet('Install', 'Remove')]
    [string] $Mode = 'Install',
    [string] $LoaderArchive
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Get-RedLoader.ps1"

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
    if (Get-Process -Name SonsOfTheForest -ErrorAction SilentlyContinue) {
        throw 'Close Sons of the Forest before running the installer.'
    }

    $mods = Join-Path $GamePath 'Mods'
    $mod = Join-Path $mods 'SonsFieldKit.dll'
    $metadata = Join-Path $mods 'SonsFieldKit/manifest.json'
    if ($Mode -eq 'Remove') {
        foreach ($file in @($mod, $metadata)) {
            if (Test-Path -LiteralPath $file -PathType Leaf) {
                Remove-Item -LiteralPath $file -ErrorAction Stop
            }
        }
        Write-Host 'Sons Field Kit removed.'
        exit 0
    }

    $payload = Join-Path $PSScriptRoot 'Mods'
    foreach ($file in @('SonsFieldKit.dll', 'SonsFieldKit/manifest.json')) {
        if (!(Test-Path -LiteralPath (Join-Path $payload $file) -PathType Leaf)) {
            throw 'Extract the whole Windows ZIP before running the installer.'
        }
    }

    $loader = Join-Path $GamePath '_Redloader/net6/RedLoader.dll'
    $sdk = Join-Path $GamePath '_Redloader/net6/SonsSdk.dll'
    $proxy = Join-Path $GamePath 'version.dll'
    $doorstop = Join-Path $GamePath 'doorstop_config.ini'
    if (!(Test-Path -LiteralPath $loader -PathType Leaf)) {
        foreach ($entry in @($proxy, $doorstop, (Join-Path $GamePath '_Redloader'), (Join-Path $GamePath 'winhttp.dll'), (Join-Path $GamePath 'BepInEx'))) {
            if (Test-Path -LiteralPath $entry) {
                throw 'An existing loader or incomplete RedLoader installation was found. Install RedLoader through RedManager first.'
            }
        }
        $temp = Join-Path ([IO.Path]::GetTempPath()) "SonsFieldKit-$([guid]::NewGuid())"
        New-Item $temp -ItemType Directory | Out-Null
        try {
            if (!$LoaderArchive) {
                Write-Host "Downloading RedLoader $RedLoaderVersion..."
                $LoaderArchive = Join-Path $temp 'Redloader.zip'
                Get-VerifiedRedLoader $LoaderArchive -Download
            } else {
                Get-VerifiedRedLoader $LoaderArchive
            }
            $expanded = Join-Path $temp 'loader'
            Add-Type -AssemblyName System.IO.Compression.FileSystem
            [IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path -LiteralPath $LoaderArchive).ProviderPath, $expanded)
            Copy-Item -LiteralPath "$expanded/_Redloader" -Destination $GamePath -Recurse
            Copy-Item -LiteralPath "$expanded/doorstop_config.ini" -Destination $GamePath
            Copy-Item -LiteralPath "$expanded/version.dll" -Destination $GamePath
        } finally {
            if ((Split-Path -Parent $temp) -eq [IO.Path]::GetTempPath().TrimEnd('\')) {
                Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue
            }
        }
    }

    if (!(Test-Path -LiteralPath $sdk -PathType Leaf) -or
        !(Test-Path -LiteralPath $proxy -PathType Leaf) -or
        !(Test-Path -LiteralPath $doorstop -PathType Leaf)) {
        throw 'RedLoader is incomplete. Repair it with RedManager before installing the mod.'
    }
    New-Item (Split-Path -Parent $metadata) -ItemType Directory -Force | Out-Null
    Copy-Item -LiteralPath "$payload/SonsFieldKit/manifest.json" -Destination $metadata -Force
    Copy-Item -LiteralPath "$payload/SonsFieldKit.dll" -Destination $mod -Force
    Write-Host 'Sons Field Kit installed. Start the game, load Single Player, and press F5.'
} catch {
    Write-Error $_.Exception.Message -ErrorAction Continue
    exit 1
}
