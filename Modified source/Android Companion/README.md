# Android companion build

The companion is a standalone .NET MAUI Android project. It does not reference
the .NET Framework desktop project.

## Requirements

- .NET 10 SDK
- .NET Android workload: `dotnet workload install maui-android`
- Java 17 and Android SDK command-line/build tools (Android API 36 for the current .NET 10 target)

## Build

From the repository root, run:

```powershell
dotnet build "Modified source\Android Companion\ReloadersWorkShop.Companion.csproj" -f net10.0-android
```

The debug APK is written under
`Modified source\Android Companion\bin\Debug\net10.0-android`.
Pairing, synchronization, offline operations, and companion screens remain
unimplemented; this project currently verifies the Android build pipeline.
