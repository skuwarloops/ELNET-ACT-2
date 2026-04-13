@echo off
echo =============================================
echo   Student System - ASP.NET Core MVC App
echo =============================================
echo.

REM Check if dotnet is installed
dotnet --version >nul 2>&1
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] .NET SDK not found.
    echo Please install .NET 8 SDK from:
    echo https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

echo [1/2] Restoring NuGet packages...
dotnet restore
IF %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Restore failed.
    pause
    exit /b 1
)

echo.
echo [2/2] Starting the application...
echo Open your browser at: http://localhost:5000
echo Press Ctrl+C to stop the server.
echo.
dotnet run
pause
