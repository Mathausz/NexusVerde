@echo off
cd /d "C:\Projetos\NexusVerde-Fiap"
echo Building project...
dotnet clean >nul 2>&1
dotnet build
echo.
echo Build complete. Starting API...
cd "NexusVerde WebAPI"
dotnet run --no-build
pause

