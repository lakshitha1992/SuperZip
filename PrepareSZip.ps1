$ErrorActionPreference = 'Stop'
$zip = Join-Path $PSScriptRoot 'obj/python-3.14.4-embed-amd64.zip'
$hash = 'cda80a9b1e75c0f1b4f9872ca1b417f0d19bce32facc811aea9180e70fad5fb9'
if (!(Test-Path $zip) -or (Get-FileHash $zip).Hash -ne $hash) {
    Invoke-WebRequest -UseBasicParsing 'https://www.python.org/ftp/python/3.14.4/python-3.14.4-embed-amd64.zip' -OutFile $zip
}
if ((Get-FileHash $zip).Hash -ne $hash) { throw 'Embedded Python checksum mismatch.' }
Expand-Archive -LiteralPath $zip -DestinationPath (Join-Path $PSScriptRoot 'obj/szip-runtime') -Force
