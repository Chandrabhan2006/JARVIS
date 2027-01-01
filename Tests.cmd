@echo off
cd /d "%~dp0"
if not exist Jarvis.exe call Install.cmd
if not exist Jarvis.exe exit /b 1
start "" /wait Jarvis.exe --test
if errorlevel 1 echo Core checks failed.
start "" /wait Jarvis.exe --desktop-test
if errorlevel 1 echo Desktop checks failed.
start "" /wait Jarvis.exe --smoke
type benchmarks\summary.txt
type benchmarks\ocr.txt
type smoke.log
pause

