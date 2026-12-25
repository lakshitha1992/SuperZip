@echo off
cd /d "%~dp0"
if exist "%LOCALAPPDATA%\Microsoft\dotnet\sdk\10.0.100" set "PATH=%LOCALAPPDATA%\Microsoft\dotnet;%PATH%"
powershell.exe -NoProfile -File BuildIcon.ps1
if errorlevel 1 exit /b 1
powershell.exe -NoProfile -File PrepareSZip.ps1
if errorlevel 1 exit /b 1
dotnet publish SuperZip.csproj -c Release -p:Platform=x64 --self-contained true -o publish %*
if errorlevel 1 exit /b 1
echo Done. Run publish\SuperZip.exe
