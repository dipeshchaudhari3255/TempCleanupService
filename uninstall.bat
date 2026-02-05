@echo off
REM Uninstallation script for Temporary Files Cleanup Service
REM Run this as Administrator

echo.
echo ========================================
echo Temp Cleanup Service Uninstaller
echo ========================================
echo.

REM Check if running as administrator
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script must be run as Administrator!
    echo.
    echo Please:
    echo 1. Right-click on this batch file
    echo 2. Select "Run as administrator"
    pause
    exit /b 1
)

REM Check if service exists
sc query TempCleanupService >nul 2>&1
if %errorLevel% neq 0 (
    echo Service is not installed.
    pause
    exit /b 0
)

REM Stop the service
echo Stopping service...
net stop TempCleanupService >nul 2>&1
timeout /t 2 /nobreak

REM Delete the service
echo Removing service...
sc delete TempCleanupService >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: Failed to delete service
    pause
    exit /b 1
)

echo.
echo ========================================
echo Uninstallation completed successfully!
echo ========================================
echo.
echo The service has been removed from your system.
echo Log files are still available at: C:\ProgramData\TempCleanupService\
pause
