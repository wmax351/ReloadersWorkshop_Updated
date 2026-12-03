param([string]$OutputDirectory = (Join-Path (Split-Path (Split-Path $PSScriptRoot)) 'Modified Installer'))
$ErrorActionPreference = 'Stop'
$source = Split-Path $PSScriptRoot
$root = Split-Path $source
$app = Join-Path $root 'Modified App'
$build = Join-Path $source 'bin\Debug\net472'
$launcher = Join-Path $source 'Launcher\bin\Debug\net472\ReloadersWorkShopModifiedLauncher.exe'
if (Test-Path -LiteralPath $OutputDirectory) { throw "Output directory already exists: $OutputDirectory" }
foreach ($required in @((Join-Path $build 'ReloadersWorkShop.exe'), $launcher, (Join-Path $app 'Pdfium'))) {
    if (-not (Test-Path -LiteralPath $required)) { throw "Required build output missing: $required" }
}
$payload = Join-Path $OutputDirectory 'Payload'
New-Item -ItemType Directory -Path $payload -Force | Out-Null
Get-ChildItem -LiteralPath $app -File -Filter '*.dll' | Copy-Item -Destination $payload
Get-ChildItem -LiteralPath $build -File -Filter '*.dll' | Copy-Item -Destination $payload -Force
Copy-Item -LiteralPath (Join-Path $build 'ReloadersWorkShop.exe'), (Join-Path $build 'ReloadersWorkShop.exe.config'), $launcher, ($launcher + '.config'), (Join-Path $app 'ReleaseNotes.rtf') -Destination $payload
Copy-Item -LiteralPath (Join-Path $app 'Pdfium') -Destination $payload -Recurse
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'InstalledDataMode') -Destination $payload
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install.ps1'), (Join-Path $PSScriptRoot 'Setup.cmd'), (Join-Path $PSScriptRoot 'README.txt') -Destination $OutputDirectory
Write-Output "Installer prepared in $OutputDirectory"
