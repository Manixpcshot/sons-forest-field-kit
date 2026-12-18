param(
    [string] $OutputDir = (Join-Path $PSScriptRoot '../dist'),
    [string] $LoaderArchive,
    [string] $DotNet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Get-RedLoader.ps1"
$root = Split-Path -Parent $PSScriptRoot
$scratch = Join-Path $root '.build'
New-Item $scratch -ItemType Directory -Force | Out-Null
if (!$LoaderArchive) {
    $LoaderArchive = Join-Path $scratch 'Redloader.zip'
    Get-VerifiedRedLoader $LoaderArchive -Download:(!(Test-Path -LiteralPath $LoaderArchive))
} else {
    Get-VerifiedRedLoader $LoaderArchive
}

$loaderPath = Join-Path $scratch "RedLoader-$RedLoaderVersion"
if (!(Test-Path -LiteralPath "$loaderPath/_Redloader/net6/SonsSdk.dll")) {
    Expand-Archive -LiteralPath $LoaderArchive -DestinationPath $loaderPath -Force
}

$compiled = Join-Path $scratch 'compiled'
& $DotNet build "$root/src/SonsFieldKit.csproj" -c Release "-p:LoaderRoot=$loaderPath" -o $compiled
if ($LASTEXITCODE -ne 0) { throw 'Mod build failed.' }

$stage = Join-Path $scratch 'package'
$manifest = Get-Content -LiteralPath "$root/src/manifest.json" -Raw | ConvertFrom-Json
New-Item "$stage/Mods/SonsFieldKit" -ItemType Directory -Force | Out-Null
Copy-Item -LiteralPath "$compiled/SonsFieldKit.dll" "$stage/Mods/SonsFieldKit.dll" -Force
Copy-Item -LiteralPath "$root/src/manifest.json" "$stage/Mods/SonsFieldKit/manifest.json" -Force
Copy-Item -LiteralPath "$root/installer/Install-SonsFieldKit.cmd","$root/installer/Install-SonsFieldKit.ps1","$PSScriptRoot/Get-RedLoader.ps1","$root/README.md" -Destination $stage -Force

New-Item $OutputDir -ItemType Directory -Force | Out-Null
$package = Join-Path $OutputDir "SonsFieldKit-$($manifest.version)-Windows.zip"
Compress-Archive -Path "$stage/*" -DestinationPath $package -Force
Get-FileHash -LiteralPath $package -Algorithm SHA256
