@echo off
cd /d "%~dp0"
set "f=%windir%\Microsoft.NET\Framework64\v4.0.30319"
for /r "%windir%\Microsoft.NET\assembly\GAC_MSIL\System.Speech" %%i in (System.Speech.dll) do if exist "%%i" set "speech=%%i"
"%f%\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:Jarvis.exe /r:System.Web.Extensions.dll,System.Net.Http.dll,System.Security.dll,"%speech%","%f%\WPF\UIAutomationClient.dll","%f%\WPF\UIAutomationTypes.dll","%f%\WPF\WindowsBase.dll" /r:"%f%\System.Runtime.WindowsRuntime.dll","%f%\System.Runtime.dll","%f%\System.Runtime.InteropServices.WindowsRuntime.dll","%windir%\System32\WinMetadata\Windows.Foundation.winmd","%windir%\System32\WinMetadata\Windows.Media.winmd","%windir%\System32\WinMetadata\Windows.Graphics.winmd","%windir%\System32\WinMetadata\Windows.Storage.winmd" actions\*.cs agent\*.cs benchmarks\*.cs core\*.cs memory\*.cs models\*.cs perception\*.cs security\*.cs tests\*.cs ui\*.cs voice\*.cs
if errorlevel 1 exit /b 1
echo Built Jarvis.exe



