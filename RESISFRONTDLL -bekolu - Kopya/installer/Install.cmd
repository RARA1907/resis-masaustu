@echo off
setlocal
set SCRIPT_DIR=%~dp0
powershell -ExecutionPolicy Bypass -NoProfile -File "%SCRIPT_DIR%Install.ps1"
if %ERRORLEVEL% NEQ 0 (
  echo Kurulum basarisiz oldu. Lutfen yukaridaki hatayi kontrol edin.
  pause
  exit /b 1
)
echo Kurulum tamamlandi.
pause
