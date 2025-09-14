@echo off
REM File Ingestion System Startup Script for Windows
REM This script helps start all components of the system

echo 🚀 Starting File Ingestion System...
echo ==================================

REM Check if .NET is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ❌ .NET SDK not found. Please install .NET 8 SDK first.
    pause
    exit /b 1
)

REM Check if Node.js is installed
node --version >nul 2>&1
if errorlevel 1 (
    echo ❌ Node.js not found. Please install Node.js first.
    pause
    exit /b 1
)

echo ✅ Prerequisites check passed
echo.

echo 🔧 Starting Backend API...
start "Backend API" cmd /k "cd Backend && dotnet run"
timeout /t 5 /nobreak >nul

echo 🌐 Starting Frontend...
start "Frontend" cmd /k "cd Frontend\file-ingestion-frontend && python -m http.server 4200"
timeout /t 2 /nobreak >nul

echo ⚙️  Starting Background Processor...
start "Background Processor" cmd /k "cd BackgroundProcessor && dotnet run"

echo.
echo 🎉 File Ingestion System is running!
echo ==================================
echo Frontend: http://localhost:4200
echo Backend API: https://localhost:7000
echo Swagger UI: https://localhost:7000/swagger
echo.
echo Press any key to exit...
pause >nul
