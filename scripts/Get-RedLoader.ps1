$RedLoaderVersion = '0.8.6'
$RedLoaderSha256 = '1429BEE2FE6A5B1B82BB06A447762B09E9FAF077138966FBFE65C687123FD4EB'

function Get-VerifiedRedLoader {
    param([string] $Archive, [switch] $Download)

    if ($Download) {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $url = "https://github.com/ToniMacaroni/RedLoader/releases/download/$RedLoaderVersion/Redloader.zip"
        Invoke-WebRequest -UseBasicParsing -Uri $url -OutFile $Archive
    }

    if ((Get-FileHash -LiteralPath $Archive -Algorithm SHA256).Hash -ne $RedLoaderSha256) {
        throw 'RedLoader SHA-256 verification failed. Get the official 0.8.6 archive.'
    }
}
