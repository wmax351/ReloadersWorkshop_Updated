@echo off
setlocal
set "emulator=%LOCALAPPDATA%\Android\Sdk\emulator\emulator.exe"
set "adb=%LOCALAPPDATA%\Android\Sdk\platform-tools\adb.exe"
if not exist "%emulator%" (
    echo Android emulator not found at "%emulator%".
    pause
    exit /b 1
)
if not exist "%adb%" (
    echo Android Debug Bridge not found at "%adb%".
    pause
    exit /b 1
)
for /f "tokens=1,2" %%A in ('"%adb%" devices') do (
    if "%%B"=="device" (
        "%adb%" -s %%A emu avd name 2>nul | findstr /x /c:"RWS_API_36" >nul && goto already_running
    )
)
set "found="
for /f "delims=" %%A in ('"%emulator%" -list-avds') do if "%%A"=="RWS_API_36" set "found=1"
if not defined found (
    echo Android virtual device RWS_API_36 was not found.
    pause
    exit /b 1
)
start "" "%emulator%" -avd RWS_API_36
exit /b

:already_running
echo RWS_API_36 is already running.
pause
exit /b 0
