@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-SonsFieldKit.ps1" %*
set "kit_exit=%errorlevel%"
if "%~1"=="" pause
exit /b %kit_exit%
