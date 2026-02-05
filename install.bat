@echo off
REM =========================================================
REM Temporary Files Cleanup Service - Installer
REM Must be run as Administrator
REM =========================================================

setlocal enabledelayedexpansion

echo.
echo ========================================
echo Temp Cleanup Service Installer
echo ========================================
echo.

REM ---------------------------------------------------------
REM Check if running as Administrator
REM ---------------------------------------------------------
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: This script must be run as Administrator!
    echo.
    echo Please:
    echo 1. Right-click this file
    echo 2. Select "Run as administrator"
    echo.
    pause
    exit /b 1
)

REM ---------------------------------------------------------
REM Resolve service executable path (relative to this script)
REM ---------------------------------------------------------
set SERVICE_NAME=TempCleanupService
set DISPLAY_NAME=Temporary Files Cleanup Service
set SERVICE_PATH=%~dp0bin\Release\net6.0-windows\win-x64\publish\TempCleanupService.exe

echo Batch file location:
echo %~dp0
echo.
echo Expected service executable:
echo %SERVICE_PATH%
echo.

REM ---------------------------------------------------------
REM Check if executable exists
REM ---------------------------------------------------------
if not exist "%SERVICE_PATH%" (
    echo ERROR: Service executable not found!
    echo.
    echo Expected at:
    echo %SERVICE_PATH%
    echo.
    echo Please build the project first using:
    echo   dotnet publish -c Release -r win-x64
    echo.
    pause
    exit /b 1
)

REM ---------------------------------------------------------
REM Check if service already exists
REM ---------------------------------------------------------
sc query "%SERVICE_NAME%" >nul 2>&1
if %errorLevel% equ 0 (
    echo Service already exists.
    echo Stopping and deleting existing service...
    net stop "%SERVICE_NAME%" >nul 2>&1
    sc delete "%SERVICE_NAME%" >nul 2>&1
    timeout /t 2 /nobreak >nul
)

REM ---------------------------------------------------------
REM Create the service
REM ---------------------------------------------------------
echo Creating Windows service...
sc create "%SERVICE_NAME%" ^
    binPath= "\"%SERVICE_PATH%\"" ^
    DisplayName= "%DISPLAY_NAME%" ^
    start= auto

if %errorLevel% neq 0 (
    echo ERROR: Failed to create service!
    pause
    exit /b 1
)

REM ---------------------------------------------------------
REM Configure service details
REM ---------------------------------------------------------
sc description "%SERVICE_NAME%" "Cleans temporary files daily and on Windows startup"

REM ---------------------------------------------------------
REM Start the service
REM ---------------------------------------------------------
echo.
echo Starting service...
net start "%SERVICE_NAME%"
if %errorLevel% neq 0 (
    echo ERROR: Failed to start the service!
    echo.
    echo Possible reasons:
    echo - .NET runtime missing
    echo - Permission issues
    echo - Invalid executable
    echo.
    echo Try starting manually:
    echo   net start %SERVICE_NAME%
    pause
    exit /b 1
)

REM ---------------------------------------------------------
REM Success
REM ---------------------------------------------------------
echo.
echo ========================================
echo Installation completed successfully!
echo ========================================
echo.
echo Service status:
sc query "%SERVICE_NAME%"
echo.
echo Logs location:
echo C:\ProgramData\TempCleanupService\
echo.
pause
endlocal
