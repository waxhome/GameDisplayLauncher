@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 8 SDK is required only to BUILD the application.
  echo The final published EXE does not require .NET on the target PC.
  pause
  exit /b 1
)
dotnet publish ".\GameDisplayLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ".\publish"
if errorlevel 1 pause
if not errorlevel 1 echo Build complete: publish\GameDisplayLauncher.exe
pause
