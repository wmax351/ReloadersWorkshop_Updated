# Workspace notes for agents

See `plan.md` for the Android companion/desktop sync plan and status.

## Projects

- Desktop app: `Modified source\ReloadersWorkShop.csproj` (.NET Framework 4.7.2 WinForms, built with the .NET 10 SDK).
- Android companion: `Modified source\Android Companion\ReloadersWorkShop.Companion.csproj`
  (.NET MAUI, `net10.0-android` only, standalone; does not reference the desktop project).
- Sync protocol: `Modified source\Companion Sync Protocol.md`. Desktop code: `cSync*.cs` in `Modified source\ReloadersWorkShop\`.
- Tests are PowerShell scripts in `Modified source\Tests\`.

## Android build environment (already set up on this machine)

- Installed: .NET 10 SDK (10.0.404), workload `maui-android` (`dotnet workload install maui-android`), Java 17,
  Android SDK at `%LOCALAPPDATA%\Android\Sdk` with platforms android-35 and android-36
  (.NET 10 Android requires API 36).
- Build from the repo root:

  ```powershell
  dotnet build "Modified source\Android Companion\ReloadersWorkShop.Companion.csproj" -f net10.0-android
  ```

  Output: `Modified source\Android Companion\bin\Debug\net10.0-android\com.reloadersworkshop.companion-Signed.apk`.
  A build takes about 3 minutes; use a long initial wait.
- Missing SDK pieces on a new machine: run the build with
  `-t:InstallAndroidDependencies -p:AndroidSdkDirectory=<sdk> -p:AcceptAndroidSDKLicenses=true`.
  Ask the user before accepting the Android SDK licenses.
- Error XA5207 means the API 36 platform is missing; the fix is the command above.
- Android emulator and `adb` are installed. The boot-verified AVD is `RWS_API_36`
  (Pixel 7 profile, API 36, x86-64, standard Android image); start it with
  `& "$env:LOCALAPPDATA\Android\Sdk\emulator\emulator.exe" -avd RWS_API_36`.
  The companion was installed and launched on it; pairing/sync remain unverified.
  See the Android companion README for install instructions and the host address `10.0.2.2`.

## Versioning and installer

- Whenever updating and building the desktop app, increment `Modified source\Properties\AssemblyInfo.cs`
  (`AssemblyFileVersion`, `AssemblyVersion`, `BuildDate`) and the launcher's matching
  `Modified source\Launcher\Properties\AssemblyInfo.cs` (`AssemblyFileVersion`, `AssemblyVersion`,
  `TargetAppVersion`, `TargetAppBuildDate`).
- After building the desktop app and launcher, refresh `Modified source\Installer\Package\Payload`
  and regenerate `Modified source\Installer\ReloadersWorkShop-Modified-UserProfile-Setup.zip`.

## Status

The Android companion implements pairing, sync, data screens and an offline queue;
see `plan.md` for remaining validation and recovery work.
Keep the project Android-only; do not re-add iOS, Mac Catalyst or Windows targets.
Do not build it together with the desktop project; they use different SDK targets.
