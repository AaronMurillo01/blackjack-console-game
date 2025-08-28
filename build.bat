@echo off
title Professional Blackjack - Build Script
echo.
echo ╔════════════════════════════════════════╗
echo ║     Professional Blackjack Game        ║
echo ║           Build Script v1.0            ║
echo ╚════════════════════════════════════════╝
echo.

REM Clean previous builds
echo [1/3] Cleaning previous builds...
if exist bin rmdir /s /q bin >nul 2>&1
if exist obj rmdir /s /q obj >nul 2>&1
echo     ✓ Clean completed

REM Build the project
echo [2/3] Building project in Release mode...
dotnet build -c Release --nologo -v minimal

if %ERRORLEVEL% NEQ 0 (
    echo     ✗ Build failed!
    echo.
    pause
    exit /b 1
)

echo     ✓ Build successful!

REM Show completion
echo [3/3] Build completed successfully!
echo.
echo ╔════════════════════════════════════════╗
echo ║              Build Complete            ║
echo ╚════════════════════════════════════════╝
echo.
echo Run with: dotnet run
echo Or direct: bin\Release\net8.0\BlackjackGame.exe
echo.
echo Press any key to exit...
pause >nul
