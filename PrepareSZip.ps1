$ErrorActionPreference = 'Stop'
$build = [IO.Path]::Combine($PSScriptRoot, 'obj')
$zip = [IO.Path]::Combine($build, 'python-3.14.4-embed-amd64.zip')
$runtime = [IO.Path]::Combine($build, 'szip-runtime')
$expected = 'cda80a9b1e75c0f1b4f9872ca1b417f0d19bce32facc811aea9180e70fad5fb9'

# Use .NET directly so a nested Windows PowerShell process needs no hash or archive modules.
function Test-RuntimeChecksum([string]$Path) {
    if (![IO.File]::Exists($Path)) { return $false }
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        $stream = [IO.File]::OpenRead($Path)
        try {
            $actual = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '')
            return $actual -eq $expected
        } finally { $stream.Dispose() }
    } finally { $sha.Dispose() }
}

[void][IO.Directory]::CreateDirectory($build)
if (!(Test-RuntimeChecksum $zip)) {
    Invoke-WebRequest -UseBasicParsing 'https://www.python.org/ftp/python/3.14.4/python-3.14.4-embed-amd64.zip' -OutFile $zip
    if (!(Test-RuntimeChecksum $zip)) { throw 'Embedded Python checksum mismatch.' }
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
[void][IO.Directory]::CreateDirectory($runtime)
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    foreach ($entry in $archive.Entries) {
        # The pinned Windows package contains only top-level files.
        if ($entry.FullName -ne $entry.Name -or !$entry.Name) { throw 'Unexpected embedded Python archive layout.' }
        $target = [IO.Path]::Combine($runtime, $entry.Name)
        for ($attempt = 0; ; $attempt++) {
            try {
                [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $target, $true)
                break
            } catch [IO.IOException] {
                if ($attempt -ge 5 -or ($_.Exception.HResult -band 0xffff) -notin 32, 33) { throw }
                [Threading.Thread]::Sleep(500 * ($attempt + 1))
            }
        }
    }
} finally { $archive.Dispose() }
Write-Host 'Embedded Python verified and extracted.'
