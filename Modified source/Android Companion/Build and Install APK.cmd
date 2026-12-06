@echo off
setlocal
set "adb=%LOCALAPPDATA%\Android\Sdk\platform-tools\adb.exe"
set "apk=%~dp0bin\Debug\net10.0-android\com.reloadersworkshop.companion-Signed.apk"
if not exist "%adb%" (
    echo Android Debug Bridge not found at "%adb%".
    goto failed
)
where dotnet >nul 2>nul
if errorlevel 1 (
    echo The .NET SDK was not found on PATH.
    goto failed
)
for /f "tokens=1,2" %%A in ('"%adb%" devices') do if "%%B"=="device" call :check_device "%%A"
if defined multiple (
    echo More than one RWS_API_36 emulator is running. Leave only one running and try again.
    goto failed
)
if not defined serial (
    echo Start the RWS_API_36 emulator and wait for it to boot, then try again.
    goto failed
)
"%adb%" -s %serial% shell getprop sys.boot_completed | findstr /x /c:"1" >nul
if errorlevel 1 (
    echo The emulator has not finished booting. Wait and try again.
    goto failed
)
echo Building Android companion...
dotnet build "%~dp0ReloadersWorkShop.Companion.csproj" -f net10.0-android -p:EmbedAssembliesIntoApk=true
if errorlevel 1 goto failed
if not exist "%apk%" (
    echo The signed APK was not found at "%apk%".
    goto failed
)
echo Installing on %serial%...
"%adb%" -s %serial% install -r "%apk%"
if errorlevel 1 goto failed
echo Build and installation succeeded.
pause
exit /b 0

:check_device
echo(%~1| findstr /r /x "emulator-[0-9][0-9]*" >nul
if errorlevel 1 exit /b
"%adb%" -s %~1 emu avd name 2>nul | findstr /x /c:"RWS_API_36" >nul
if errorlevel 1 exit /b
if defined serial set "multiple=1"
set "serial=%~1"
exit /b

:failed
echo Build or installation did not complete.
pause
exit /b 1
