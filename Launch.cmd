@echo off
cd /d "%~dp0"
if not exist Jarvis.exe call Install.cmd
if not exist Jarvis.exe (pause & exit /b 1)
start "" "%~dp0Jarvis.exe"
