@echo off
cd /d "%~dp0"
dotnet run --project Week3_Prototype\Week3_Prototype.csproj --configuration Release -- --setup
if errorlevel 1 pause
