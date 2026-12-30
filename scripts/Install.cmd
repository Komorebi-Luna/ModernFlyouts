@echo off
setlocal
cd /d "%~dp0"
rem Use Windows PowerShell's inbox modules even when launched from PowerShell 7.
set "PSModulePath=%SystemRoot%\System32\WindowsPowerShell\v1.0\Modules;%ProgramFiles%\WindowsPowerShell\Modules"
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
set "result=%errorlevel%"
if not "%result%"=="0" echo Installation failed. Please see the message above.
pause
exit /b %result%
