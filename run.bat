@echo off
echo Building ProjectPulse...
cd /d "%~dp0"
dotnet build ProjectPulse.csproj

if %ERRORLEVEL% EQU 0 (
    echo Build successful! Starting application...
    dotnet run --project ProjectPulse.csproj
) else (
    echo Build failed! Please check the errors above.
    pause
)
