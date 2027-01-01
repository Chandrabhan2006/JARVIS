@echo off
cd /d "%~dp0"
setlocal
set "OLLAMA_HOST=127.0.0.1:11434"
set "OLLAMA_NO_CLOUD=1"
set "OLLAMA_MAX_LOADED_MODELS=1"
set "PATH=%LOCALAPPDATA%\Programs\Ollama;%PATH%"
where ollama.exe >nul 2>&1
if errorlevel 1 (
 echo Ollama is missing. Install Ollama from https://ollama.com/download/windows then run this again.
 choice /m "Open official Windows download page"
 if not errorlevel 2 start "" "https://ollama.com/download/windows"
 exit /b 1
)
ollama list >nul 2>&1
if errorlevel 1 (
 start "JARVIS local inference" /min ollama serve
 timeout /t 5 >nul
)
choice /m "Download Qwen3 1.7B and Qwen3 VL 2B, about 3.3 GB"
if errorlevel 2 exit /b 1
ollama pull qwen3:1.7b || goto fail
ollama pull qwen3-vl:2b || goto fail
ollama list
echo Models installed. Run Launch.cmd. The Ollama service must stay available.
pause
exit /b 0
:fail
echo Model setup incomplete. Check Ollama and your connection.
pause
exit /b 1

