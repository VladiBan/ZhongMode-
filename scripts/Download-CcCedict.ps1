$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$dataDirectory = Join-Path $projectRoot 'data'
$archivePath = Join-Path $dataDirectory 'cedict_ts.u8.gz'
$dictionaryPath = Join-Path $dataDirectory 'cedict_ts.u8'
$source = 'https://www.mdbg.net/chinese/export/cedict/cedict_1_0_ts_utf-8_mdbg.txt.gz'

New-Item -ItemType Directory -Path $dataDirectory -Force | Out-Null
Invoke-WebRequest -Uri $source -OutFile $archivePath

$input = [System.IO.File]::OpenRead($archivePath)
try {
    $gzip = [System.IO.Compression.GZipStream]::new($input, [System.IO.Compression.CompressionMode]::Decompress)
    try {
        $output = [System.IO.File]::Create($dictionaryPath)
        try {
            $gzip.CopyTo($output)
        }
        finally {
            $output.Dispose()
        }
    }
    finally {
        $gzip.Dispose()
    }
}
finally {
    $input.Dispose()
    Remove-Item $archivePath -Force
}

Write-Host "CC-CEDICT installed at $dictionaryPath"
