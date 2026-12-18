$RedLoaderVersion = '0.8.6'
$RedLoaderSha256 = '1429BEE2FE6A5B1B82BB06A447762B09E9FAF077138966FBFE65C687123FD4EB'

function Get-VerifiedRedLoader {
    param([string] $Archive, [switch] $Download)

    if ($Download) {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $url = "https://github.com/ToniMacaroni/RedLoader/releases/download/$RedLoaderVersion/Redloader.zip"
        $client = [Net.WebClient]::new()
        try { $client.DownloadFile($url, $Archive) }
        finally { $client.Dispose() }
    }

    $stream = [IO.File]::OpenRead((Resolve-Path -LiteralPath $Archive).ProviderPath)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { $digest = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
    finally {
        $stream.Dispose()
        $sha.Dispose()
    }
    if ($digest -ne $RedLoaderSha256) {
        throw 'RedLoader SHA-256 verification failed. Get the official 0.8.6 archive.'
    }
}
