$ModLoaders = @{
    BepInEx = @{
        Version = '6.0.788'
        Uri = 'https://thunderstore.io/package/download/BepInEx/BepInExPack_IL2CPP/6.0.788/'
        Sha256 = 'CE25D925F9EABA817214F5D6B2083B8E135ED0592B5A61B9F75EA5D4C02F5300'
    }
    RedLoader = @{
        Version = '0.8.6'
        Uri = 'https://github.com/ToniMacaroni/RedLoader/releases/download/0.8.6/Redloader.zip'
        Sha256 = '1429BEE2FE6A5B1B82BB06A447762B09E9FAF077138966FBFE65C687123FD4EB'
    }
}

function Get-VerifiedLoaderArchive {
    param([string] $Loader, [string] $Archive, [switch] $Download)

    $package = $ModLoaders[$Loader]
    if ($Download) {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $client = [Net.WebClient]::new()
        try { $client.DownloadFile($package.Uri, $Archive) }
        finally { $client.Dispose() }
    }

    $stream = [IO.File]::OpenRead((Resolve-Path -LiteralPath $Archive).ProviderPath)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $digest = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
    finally {
        $stream.Dispose()
        $sha.Dispose()
    }
    if ($digest -ne $package.Sha256) {
        throw "$Loader archive failed SHA-256 verification. Use official version $($package.Version)."
    }
}
