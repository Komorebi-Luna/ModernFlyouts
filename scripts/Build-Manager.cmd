@echo off
setlocal
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath`) do set "VSROOT=%%i"
if not defined VSROOT exit /b 1
set "target=%~1"
if not defined target set "target=x64"
rem SDK 26100 dropped C++/WinRT support for ARM32.
set "sdk="
if /i "%target%"=="arm" set "sdk=-winsdk=10.0.22621.0"
call "%VSROOT%\Common7\Tools\VsDevCmd.bat" -arch=%target% -host_arch=x64 %sdk%
if errorlevel 1 exit /b 1
cd /d "%~dp0.."
if not exist artifacts\manager mkdir artifacts\manager
cl /nologo /std:c++20 /EHsc /O2 /utf-8 /MT /DWINAPI_FAMILY=WINAPI_FAMILY_APP /D_WIN32_WINNT=0x0A00 /Foartifacts\manager\Manager.obj ModernFlyouts.Manager\Manager.cpp /link /APPCONTAINER /SUBSYSTEM:WINDOWS /OUT:artifacts\manager\ModernFlyouts.Manager.exe windowsapp.lib
exit /b %errorlevel%
