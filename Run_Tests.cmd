@echo off
cd /d "%~dp0"
dotnet run --project Tests --configuration Release
if errorlevel 1 exit /b 1
dotnet run --project CrudTests --configuration Release
if errorlevel 1 exit /b 1
echo To execute isolated SQL tests after installing LocalDB: dotnet run --project CrudTests -c Release -- --database
pause
