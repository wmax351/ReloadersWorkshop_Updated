param(
    [string]$InstallDirectory = (Join-Path $env:ProgramFiles "Reloader's Workshop (Modified)"),
    [string]$DataDirectory = (Join-Path ([Environment]::GetFolderPath('UserProfile')) "Reloader's Workshop (Modified)\Data"),
    [string]$ProgramsDirectory = ([Environment]::GetFolderPath('Programs')),
    [switch]$NoShortcut,
    [switch]$NonInteractive,
    [switch]$ElevatedWorker
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$title = "Reloader's WorkShop - Modified Setup"
$payload = Join-Path $PSScriptRoot 'Payload'
$mutex = $null
$held = $false

function Copy-ProgramFiles {
    if (-not (Test-Path -LiteralPath (Join-Path $payload 'ReloadersWorkShopModifiedLauncher.exe') -PathType Leaf) -or
        -not (Test-Path -LiteralPath (Join-Path $payload 'ReloadersWorkShop.exe') -PathType Leaf) -or
        -not (Test-Path -LiteralPath (Join-Path $payload 'InstalledDataMode') -PathType Leaf)) {
        throw 'The installer payload is missing. Extract the complete package before running setup.'
    }
    if (Test-Path -LiteralPath (Join-Path $payload 'Data')) { throw 'Installer payload must not contain a Data folder.' }
    New-Item -ItemType Directory -Force -Path $InstallDirectory | Out-Null
    foreach ($item in Get-ChildItem -LiteralPath $payload -Force) {
        Copy-Item -LiteralPath $item.FullName -Destination $InstallDirectory -Recurse -Force
    }
}

try {
    if ($ElevatedWorker) {
        Copy-ProgramFiles
        exit 0
    }
    if (-not $NonInteractive) {
        $answer = [System.Windows.Forms.MessageBox]::Show(
            "Install the modified edition in:`n`n$InstallDirectory`n`nData for this Windows user will be stored in:`n`n$DataDirectory`n`nAdministrator approval is needed for Program Files. Existing data will not be overwritten.",
            $title, 'OKCancel', 'Information')
        if ($answer -ne 'OK') { return }
    }
    $mutex = New-Object System.Threading.Mutex($false, 'ReloadersWorkShopModified')
    try { $held = $mutex.WaitOne(0) }
    catch [System.Threading.AbandonedMutexException] { $held = $true }
    if (-not $held) { throw 'Close the modified application before installing or updating it.' }
    if (@(Get-Process -Name 'ReloadersWorkShopModifiedLauncher' -ErrorAction SilentlyContinue).Count -gt 0) {
        throw 'Close the modified launcher before installing or updating it.'
    }
    $defaultProgramFolder = Join-Path $env:ProgramFiles "Reloader's Workshop (Modified)"
    if ([IO.Path]::GetFullPath($InstallDirectory).TrimEnd('\') -ieq [IO.Path]::GetFullPath($defaultProgramFolder).TrimEnd('\')) {
        $encodedScript = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($PSCommandPath))
        $encodedFolder = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($InstallDirectory))
        $command = "`$script=[Text.Encoding]::Unicode.GetString([Convert]::FromBase64String('$encodedScript')); `$folder=[Text.Encoding]::Unicode.GetString([Convert]::FromBase64String('$encodedFolder')); & `$script -InstallDirectory `$folder -ElevatedWorker -NonInteractive; exit `$LASTEXITCODE"
        $encodedCommand = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $worker = Start-Process -FilePath 'powershell.exe' -ArgumentList "-NoProfile -ExecutionPolicy Bypass -EncodedCommand $encodedCommand" -Verb RunAs -Wait -PassThru
        if ($worker.ExitCode -ne 0) { throw "The administrator installation step failed (exit code $($worker.ExitCode))." }
    } else {
        Copy-ProgramFiles
    }
    foreach ($name in '', 'Backup', 'Share', 'Exported Data', 'Firearm Images', 'SAAMI', 'Target Files') {
        $folder = if ($name) { Join-Path $DataDirectory $name } else { $DataDirectory }
        New-Item -ItemType Directory -Force -Path $folder | Out-Null
    }
    if (-not $NoShortcut) {
        if ([string]::IsNullOrWhiteSpace($ProgramsDirectory)) { throw 'The Start Menu Programs folder is unavailable.' }
        $menu = Join-Path $ProgramsDirectory "Reloader's WorkShop - Modified"
        New-Item -ItemType Directory -Force -Path $menu | Out-Null
        $shell = New-Object -ComObject WScript.Shell
        $shortcut = $shell.CreateShortcut((Join-Path $menu "Reloader's WorkShop - Modified.lnk"))
        $shortcut.TargetPath = Join-Path $InstallDirectory 'ReloadersWorkShopModifiedLauncher.exe'
        $shortcut.WorkingDirectory = $InstallDirectory
        $shortcut.Description = "Reloader's WorkShop - Modified"
        $shortcut.Save()
    }
    $message = "Installation complete.`n`nProgram: $InstallDirectory`nData: $DataDirectory`n`nNo personal data is included or moved. Before starting the app, copy any existing data into this Data folder. See README.txt for previous locations."
    if ($NonInteractive) { Write-Output $message } else { [System.Windows.Forms.MessageBox]::Show($message, $title, 'OK', 'Information') | Out-Null }
}
catch {
    $message = "Installation did not complete: $($_.Exception.Message)`n`nExisting data was not removed."
    if ($NonInteractive) { [Console]::Error.WriteLine($message); exit 1 }
    [System.Windows.Forms.MessageBox]::Show($message, $title, 'OK', 'Error') | Out-Null
    exit 1
}
finally {
    if ($held) { $mutex.ReleaseMutex() }
    if ($null -ne $mutex) { $mutex.Dispose() }
}
