@echo off
REM Check service status and view recent logs

echo.
echo ========================================
echo Temp Cleanup Service - Status & Logs
echo ========================================
echo.

REM Check service status
echo Service Status:
sc query TempCleanupService
echo.

REM Show latest log if it exists
if exist "C:\ProgramData\TempCleanupService\" (
    echo.
    echo Latest Log File:
    for /f "delims=" %%A in ('dir /b /o-d "C:\ProgramData\TempCleanupService\*.txt" ^| findstr /m "."') do (
        echo Found: %%A
        echo.
        echo Content:
        type "C:\ProgramData\TempCleanupService\%%A"
        goto :done
    )
    echo No log files found yet
) else (
    echo Log directory not found at C:\ProgramData\TempCleanupService\
    echo Service may not have run yet.
)

:done
echo.
pause
