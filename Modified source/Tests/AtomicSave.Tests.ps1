$ErrorActionPreference = 'Stop'
$bin = Join-Path (Split-Path $PSScriptRoot) 'bin\Debug\net472'
foreach ($file in @('CommonLib.dll', 'RWCommonLib.dll', 'ReloadersWorkShop.exe')) {
    [Reflection.Assembly]::LoadFrom((Join-Path $bin $file)) | Out-Null
}

$dir = Join-Path ([IO.Path]::GetTempPath()) ('rws_save_' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $dir | Out-Null
try {
    $path = Join-Path $dir 'test.rwd'
    $data = New-Object ReloadersWorkShop.cDataFiles
    if (-not $data.Save($path)) { throw 'First save failed' }
    if (Test-Path "$path.tmp") { throw 'Temp file left behind after first save' }
    $firstLength = (Get-Item $path).Length
    if (-not $data.Save($path)) { throw 'Second save failed' }
    if (Test-Path "$path.tmp") { throw 'Temp file left behind after second save' }
    if (-not (Test-Path "$path.prev")) { throw 'Previous copy was not kept' }
    if ((Get-Item $path).Length -ne $firstLength) { throw 'Saved file length changed unexpectedly' }
    Write-Host 'Atomic save checks passed.'
}
finally {
    Remove-Item -LiteralPath $path, "$path.tmp", "$path.prev" -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $dir -ErrorAction SilentlyContinue
}
