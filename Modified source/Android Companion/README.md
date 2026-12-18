# Android companion

The companion is a standalone .NET MAUI Android project. It does not reference
the .NET Framework desktop project or read/write the desktop `.rwd` database.
The desktop remains authoritative; the phone stores an encrypted local
snapshot and an encrypted, durable queue of identified operations.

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

## Android emulator

This machine has the Android emulator and an API 36 x86-64 virtual device
named `RWS_API_36`, configured with the Pixel 7 profile (1080 x 2400, 420 dpi).
Hardware-keyboard input is enabled in the AVD configuration. Restart the
emulator after changing that setting. Double-click `Start Android Emulator.cmd`
in this directory, or start it from PowerShell:

```powershell
& "$env:LOCALAPPDATA\Android\Sdk\emulator\emulator.exe" -avd RWS_API_36
& "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
```

Wait for Android to finish booting before installing the app. For a debug APK
that can be installed directly with `adb`, double-click
`Build and Install APK.cmd` in this directory. It builds a self-contained
debug APK and installs it on the running `RWS_API_36` emulator without
clearing its existing app data. Alternatively, run:

```powershell
dotnet build "Modified source\Android Companion\ReloadersWorkShop.Companion.csproj" -f net10.0-android -p:EmbedAssembliesIntoApk=true
& "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" -s emulator-5554 install -r "Modified source\Android Companion\bin\Debug\net10.0-android\com.reloadersworkshop.companion-Signed.apk"
```

Replace `emulator-5554` with the serial reported by `adb devices` if different.
The emulator's address for the host computer is `10.0.2.2`; use it as the
desktop address when the desktop listener is running on the same machine.

## Pair and sync

The startup screen uses the desktop launcher's workshop background image.

1. In the desktop app, open **Tools > Companion Sync**, enter a phone name,
   choose **Pair / Re-pair**, and copy the displayed 32-character hexadecimal
   secret.
2. Start the desktop listener. Keep the desktop app open and both devices on
   the same trusted private network. Use the desktop IPv4 address shown in its
   sync window and TCP port `47831`.
3. In the Android app, open **Sync settings** from the top menu, enter that
   address, port and pairing secret, and choose **Save and close**. Optionally
   enter the exact Wi-Fi network name for automatic sync. Android requires
   location permission and enabled location services to identify Wi-Fi; the
   app uses the permission only to check the network name. Then tap
   **Sync now**. The first successful connection binds the phone to that
   desktop database ID and pairing epoch. Later database or epoch mismatches
   pause synchronization; review pending changes before choosing **Pair
   another desktop**.
4. Use **Batches** to view batches and their tests, append notes, or enter
   batch test data including conditions and individual shots. Use
   **Ammunition** to inspect inventory and queue a separate fired-ammo
   transaction. The fired-ammo dialog shows the rounds on hand and accepts
   rounds fired, a location, and a date. After a fired-ammo change is queued,
   the on-hand quantity is reduced locally until the desktop snapshot is
   refreshed. It remembers successfully queued locations on the phone and
   offers Today and Yesterday date shortcuts.
   Ammunition linked to a batch shows its bullet, case and
   powder; unavailable or ambiguous batch details are labeled unavailable.
   Each view has a caliber selector; archived batches and
   zero-quantity ammunition are hidden by default. Use the switch to show
   them. Filters remain separate for each view while the app is open.
   The desktop's **Tools > Short Names** editor sets optional manufacturer
   abbreviations and supply short names. The phone uses them after the next
   sync and falls back to full descriptions when unavailable; the editor's
   checkbox separately controls their display in desktop lists. The editor's
   Save button applies changes to the open desktop data; the usual desktop
   save and autosave behavior persists them.
5. Pending changes are saved before transmission, retry with the same
   operation ID, and remain queued until the desktop acknowledges them.
   Each pending item shows its batch number (or that it is unlinked) and can be
   edited before syncing; editing resets it to queued for retry. Conflicts and
   rejected changes stay visible in **Pending changes**. The user can explicitly
   discard an operation after review; refreshing a snapshot or resetting pairing
   does not silently delete queued operations.

The desktop endpoint uses the encrypted framing described in
`..\Companion Sync Protocol.md`. The phone encrypts its app-private state using
AES-GCM with a key stored by Android secure storage. Android app backup is
disabled so the encryption key and pairing data are not copied as an ordinary
device backup. If secure storage is unavailable or the local encryption key is
missing, the app reports the problem rather than replacing local data.

Automatic sync runs only on the designated Wi-Fi, when the network name can be
verified. It is also attempted after queueing a change. A failed connection
pauses automatic attempts until a manual sync succeeds, including across app
restarts. **Sync now** and pending-change retry remain
available on any network. This is not a background service. The listener must
be running, and network/firewall configuration must permit the phone to connect.

The emulator has been boot-verified and the companion has been installed and
launched on it. Runtime pairing and sync still need end-to-end verification.
