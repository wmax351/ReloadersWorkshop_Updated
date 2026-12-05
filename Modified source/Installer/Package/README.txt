Reloader's WorkShop - Modified

Extract the entire ZIP, then double-click Setup.cmd. Setup installs the program
in %ProgramFiles%\Reloader's Workshop (Modified) and creates a Start Menu
shortcut for the current Windows user. Administrator approval is required for
the program files. .NET Framework 4.7.2 or newer is required.

Email reporting requires the RW_SMTP_PASSWORD environment variable in the
application process environment. This package does not include credentials.

Each Windows user has separate writable data in:
%USERPROFILE%\Reloader's Workshop (Modified)\Data

No personal database is included or moved. Before starting the updated app,
close it, back up your data, and copy the contents of the old Data folder to
the new Data folder. For the previous Program Files installation, the old
folder is:
%LOCALAPPDATA%\Reloader's Workshop (Modified)\Data
For the earlier per-user installer, the old folder is:
%LOCALAPPDATA%\Programs\ReloadersWorkShopModified\Data
If you use the development/portable copy, use its adjacent Data folder instead.
No old folder is moved or removed automatically. Without this manual copy the
app will start with a new, empty database.

Re-running setup updates program files without replacing or deleting user data.
The original program and data updater is disabled. To remove the modified
edition, remove its program folder and Start Menu shortcut. Preserve the user
Data folder if needed. No Apps & Features uninstaller entry is created.
