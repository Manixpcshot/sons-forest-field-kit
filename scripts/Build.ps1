param(
    [string] $OutputDir = (Join-Path $PSScriptRoot '../dist'),
    [string] $LoaderArchive,
    [string] $BepInExArchive,
    [string] $DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Get-ModLoaders.ps1"
$root = Split-Path -Parent $PSScriptRoot
$scratch = Join-Path $root '.build'
New-Item $scratch -ItemType Directory -Force | Out-Null
function Expand-BuildLoader([string] $Name, [string] $Archive, [string] $Assembly) {
    $version = $ModLoaders[$Name].Version
    $path = Join-Path $scratch "$Name-$version"
    if (!$Archive) {
        $Archive = Join-Path $scratch "$Name-$version.zip"
        Get-VerifiedLoaderArchive $Name $Archive -Download:(!(Test-Path -LiteralPath $Archive))
    } else {
        Get-VerifiedLoaderArchive $Name $Archive
    }
    if (!(Test-Path -LiteralPath (Join-Path $path $Assembly))) {
        Expand-Archive -LiteralPath $Archive -DestinationPath $path -Force
    }
    return $path
}

$red = Expand-BuildLoader RedLoader $LoaderArchive '_Redloader/net6/SonsSdk.dll'
$bep = Expand-BuildLoader BepInEx $BepInExArchive 'BepInExPack/BepInEx/core/BepInEx.Unity.IL2CPP.dll'

$compiled = Join-Path $scratch 'compiled'
& $DotNet build "$root/src/SonsFieldKit.csproj" -c Release "-p:LoaderRoot=$red" -o "$compiled/redloader"
if ($LASTEXITCODE -ne 0) { throw 'RedLoader mod build failed.' }
& $DotNet build "$root/src/bepinex/SonsFieldKit.BepInEx.csproj" -c Release "-p:BepInExCore=$bep/BepInExPack/BepInEx/core" -o "$compiled/bepinex"
if ($LASTEXITCODE -ne 0) { throw 'BepInEx mod build failed.' }

$manifest = Get-Content -LiteralPath "$root/src/manifest.json" -Raw | ConvertFrom-Json
$stage = Join-Path $scratch "package-$($manifest.version)"
New-Item "$stage/Mods/SonsFieldKit","$stage/BepInEx/plugins" -ItemType Directory -Force | Out-Null
Copy-Item -LiteralPath "$compiled/redloader/SonsFieldKit.dll" "$stage/Mods/SonsFieldKit.dll" -Force
Copy-Item -LiteralPath "$root/src/manifest.json" "$stage/Mods/SonsFieldKit/manifest.json" -Force
Copy-Item -LiteralPath "$compiled/bepinex/SonsFieldKit.BepInEx.dll" "$stage/BepInEx/plugins/SonsFieldKit.BepInEx.dll" -Force
Copy-Item -LiteralPath "$root/installer/Install-SonsFieldKit.cmd","$root/installer/Install-SonsFieldKit.ps1","$PSScriptRoot/Get-ModLoaders.ps1","$root/README.md" -Destination $stage -Force

New-Item $OutputDir -ItemType Directory -Force | Out-Null
$package = Join-Path $OutputDir "SonsFieldKit-$($manifest.version)-Windows.zip"
Compress-Archive -Path "$stage/*" -DestinationPath $package -Force
Get-FileHash -LiteralPath $package -Algorithm SHA256
