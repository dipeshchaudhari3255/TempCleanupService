@echo off
REM Quick build and deploy script

echo Building Temp Cleanup Service...
dotnet publish -c Release

if %errorLevel% equ 0 (
    echo.
    echo Build completed successfully!
    echo.
    echo Next steps:
    echo 1. Run install.bat as Administrator to install the service
    echo 2. Check logs at C:\ProgramData\TempCleanupService\
    echo.
) else (
    echo.
    echo Build failed! Check error messages above.
    echo.
)

pause
