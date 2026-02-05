# Temporary Files Cleanup Service - Setup Guide

## Quick Start

### Prerequisites
- Windows 7 or later
- Administrator account
- .NET 6.0 Runtime (or .NET Framework 4.7.2)

### Installation Steps

#### 1. Build the Service
```bash
cd "d:\DC\My Projects\TempDeleted System"
dotnet publish -c Release
```

Or use the provided script:
```bash
build.bat
```

#### 2. Install as Windows Service
- Right-click `install.bat` → Select "Run as administrator"
- The service will be installed and started automatically

#### 3. Verify Installation
```bash
check-status.bat
```

---

## What Gets Cleaned

### User Profile Temporary Files
- `%TEMP%` (usually `C:\Users\<User>\AppData\Local\Temp`)
- `C:\Users\<User>\AppData\Local\Temp`

### System Temporary Files
- `C:\Windows\Temp`

### Recycle Bin
- `C:\$Recycle.Bin` (all users)

### Application Crash Data
- `C:\Users\<User>\AppData\Local\CrashDumps`

### Windows Error Reporting
- `C:\ProgramData\Microsoft\Windows\WER\ReportQueue`
- `C:\ProgramData\Microsoft\Windows\WER\ReportArchive`

### Windows Update & Services
- `C:\Windows\ServiceProfiles\NetworkService\AppData\Local\Microsoft\Windows\DeliveryOptimization\Cache`
- `C:\Windows\SoftwareDistribution\Download` (guarded - skips locked files)

---

## Schedule

- **On Startup**: Cleanup runs immediately when Windows starts
- **Daily**: Cleanup runs at exactly 10:00 AM
- **Check Interval**: Service monitors every 60 seconds

---

## Managing the Service

### View Service Status
```bash
sc query TempCleanupService
```

### Start Service
```bash
net start TempCleanupService
```

### Stop Service
```bash
net stop TempCleanupService
```

### View Event Logs
Open Event Viewer and check:
- Windows Logs → System → Source: TempCleanupService

### Manual Cleanup Run
Currently, the service runs on schedule only. To add manual cleanup, you can:
1. Restart Windows (cleanup runs on startup)
2. Wait until 10:00 AM
3. Modify the code to add a command-line argument

---

## Logs

Location: `C:\ProgramData\TempCleanupService\`

Daily log files: `CleanupLog_YYYY-MM-DD.txt`

Example log content:
```
[2026-02-05 08:00:00] Service starting...
[2026-02-05 08:00:00] Running cleanup on startup...
[2026-02-05 08:00:02] Cleaning: C:\Users\User\AppData\Local\Temp
[2026-02-05 08:00:02]   - Deleted 45 files, 3 folders, freed 127.50 MB
[2026-02-05 08:00:02] Cleanup Summary: 150 files deleted, 10 folders deleted, 512.30 MB freed
```

---

## Uninstallation

- Right-click `uninstall.bat` → Select "Run as administrator"
- Service will be stopped and removed
- Log files are preserved

---

## Troubleshooting

### Service won't start after installation
**Solution:**
- Check Event Viewer for errors
- Verify .NET runtime is installed
- Run `dotnet publish -c Release` again
- Reinstall using `uninstall.bat` then `install.bat`

### Cleanup not running at 10 AM
**Solution:**
- Verify service is running: `sc query TempCleanupService`
- Check system clock is correct
- Check logs for errors
- If service crashed, restart it: `net start TempCleanupService`

### "Access Denied" in logs
**Solution:**
- This is normal! The service automatically skips files in use
- Some system files are protected by Windows
- If specific files need deletion, restart Windows and try again

### Not freeing much space
**Solution:**
- Many files may be locked by running programs
- Restart Windows to unlock more files
- Check logs to see which files were skipped
- Some directories like `C:\Windows\SoftwareDistribution` have special protection

---

## Advanced Configuration

### Change Cleanup Time (10 AM)
Edit `TempCleanupService.cs`, find this line:
```csharp
if (now.Hour == 10 && now.Minute == 0)
```
Change `10` to desired hour (0-23 format, 24-hour)

### Add More Directories
Edit `CleanupWorker.cs`, add to `_pathsToClean` list:
```csharp
@"C:\Path\To\Clean",
```

### Change Service Startup User
Edit `ProjectInstaller.cs`:
```csharp
serviceProcessInstaller.Account = ServiceAccount.LocalService;  // or NetworkService
```

After any code changes:
1. Run `build.bat`
2. Run `uninstall.bat` (as admin)
3. Run `install.bat` (as admin)

---

## File Structure

```
TempDeleted System/
├── TempCleanupService.csproj    (Project file)
├── Program.cs                    (Entry point)
├── TempCleanupService.cs         (Main service class)
├── CleanupWorker.cs              (Cleanup logic)
├── ProjectInstaller.cs           (Service installer)
├── App.config                    (Configuration)
├── install.bat                   (Install script - run as admin)
├── uninstall.bat                 (Uninstall script - run as admin)
├── build.bat                     (Build script)
├── check-status.bat              (View status and logs)
├── README.md                     (Full documentation)
├── SETUP.md                      (This file)
└── bin/Release/net6.0-windows/   (Built executable)
    └── TempCleanupService.exe
```

---

## Support

For issues or questions:
1. Check logs at `C:\ProgramData\TempCleanupService\CleanupLog_*.txt`
2. Review Event Viewer (Event Viewer → Windows Logs → System)
3. Verify .NET runtime is installed: `dotnet --version`

