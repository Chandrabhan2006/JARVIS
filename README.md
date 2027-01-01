# JARVIS

**Windows 11 x64 · C# · Local-first desktop assistant · Preview**

JARVIS lets you create notes, launch apps and inspect a selected window from a native Windows interface. It can highlight a control before you act, read visible text with Windows OCR and ask for approval before desktop actions. Optional local models handle free-form instructions.

## Build and run

Clone the repository into a writable directory and open JARVIS.code-workspace in VS Code. The source checkout excludes executables, model weights, logs and personal data. In the integrated PowerShell terminal, run

~~~powershell
.\Install.cmd
.\Launch.cmd
~~~

The build uses the Windows .NET Framework compiler and requires no NuGet restore. Close the app before rebuilding. Ctrl Shift B builds in VS Code. F5 requires a C# debugger with CLR support.

## Preview status

Start with the built-in commands below. Free-form planning requires a running local Ollama server and installed models. Multilingual speech and autonomous completion across third-party apps are unverified. Keep the app supervised.

[Benchmark report](benchmarks/Report.md) · [Desktop test checklist](benchmarks/Practical.csv) · [Design and research](docs/Research.md) · [Dependency notices](NOTICE.txt)

## First run

1. Try “note Study DBMS” and open Workspace to verify the text. “sheet Timetable” writes a small CSV. “create python project Lab1” writes main.py and requests VS Code. Reusing names is blocked.
2. Try “open notepad”, “chrome kholo”, “open calculator” or “open explorer”. Check the result yourself. A process launch is only a request.
3. Place a harmless target window beside JARVIS. Click Windows and choose the main window in the dropdown. Use “describe” for numbered controls. Select Teach and type “click #3” to preview the third control. If the label and location are correct, uncheck Teach and repeat. Every desktop action needs confirmation. Never approve a stale target. Leave credentials and sensitive apps closed.
4. “type Hello” requires a blank Notepad field exposing UI Automation ValuePattern. Modern Notepad may reject this. “key tab”, “key ctrl f”, “scroll down”, “right #2”, “move 500,500”, “double 500,500” and “drag 200,200,350,350” use the selected window. Coordinates are thousandths of the window. Avoid dragging files. Focus changes or covered targets can abort actions.
5. “folder Lab”, “find Lab” and “undo” work within private/Workspace. Undo affects the latest reversible file change in this session, one per call. An edited file is protected. Undoing a project leaves its folder. “organize downloads” moves recognized document and photo types among the first 200 top-level files in the standard Downloads directory into Jarvis-extension subfolders after confirmation. Duplicate destinations are skipped. Empty folders remain. This has only been tested with temporary data. Do not use it on important files without a backup.
6. “search artificial intelligence” sends the query to Google via the default browser only after confirmation. It does not perform a full research task.
7. In Memory save a line like study = open calculator then open notepad. Run “study” to replay. Use only trusted, non-sensitive commands. Manual aliases are encrypted with Windows DPAPI. Clear then Save deletes them. Export makes a plaintext copy. History contains operation names and timestamps. Workspace and logs are ordinary files. Close the app to clear chat and screenshots from the live session.

## Controls and privacy

- Double Escape is polled while the UI is responsive. STOP cancels outstanding work and turns off Watch and audio. Pause gates steps. A currently running file write, click or native call may finish. Reject a pending dialog with No. There is no system-wide input lock or guaranteed kill switch. Never run unattended.
- Ctrl Alt J restores the app where registration succeeds. Minimize to tray, double-click to restore. If the shortcut fails use the tray. Lite stops animation. Slow increases the wait before desktop input. Always on top can cover a target.
- No target means no screen observation. A selected window exposes its title and accessible names to local planning. Password fields are skipped where marked. Vision captures the visible rectangle, including overlapping content, and enables local OCR for describe or sparse trees. Watch periodically compares JPEG hashes. It does not reason continuously. Turn both off and select Private after use.
- Unknown prompts go to an Ollama service on 127.0.0.1:11434 only. Use a trusted, local-only service. No hosted fallback. Before enabling Vision, ensure other windows and private data are out of the capture area. Never feed credentials to a model. Model replies are unverified. Avoid approving purchases, sends, deletion, installations, permission dialogs or security changes. JARVIS cannot reliably classify every button. File creation from model text also needs approval.
- Action policy is in security/Step.cs. The process allowlist is in perception/Window.cs. Only select trusted programs. Names alone do not authenticate software. Workspace, private directory and tools must be under your control. Code can open files in other programs that have their own network behavior.

## Local AI and voice

Run Setup-AI.cmd while online. If necessary use its official Ollama link, install Ollama, then run setup again. The script requests permission to pull two quantized models. For an existing service configure OLLAMA_NO_CLOUD=1 and OLLAMA_MAX_LOADED_MODELS=1 before restarting it. Setup sets these only for a server it starts. Keep Ollama running. Vision off selects qwen3:1.7b, Vision on selects qwen3-vl:2b. CPU requests zero GPU layers. With low VRAM close games, switch to text or use CPU. Use scripts/ModelTrials.ps1 from PowerShell after setup to test both with synthetic input.

Mic off starts local Windows dictation with partial text. Click again to stop. Review the draft before Run. Check Hey Jarvis before starting for continuous prefix filtering with an installed recognizer. Turn off the mic before Run. Speak uses the default Windows synthesizer. If unavailable, check offline speech packs, microphone access and sound devices. The default path favors US English.

Optional multilingual push-to-talk uses the official whisper.cpp Windows x64 release from https://github.com/ggml-org/whisper.cpp/releases and multilingual ggml-base.bin from https://huggingface.co/ggerganov/whisper.cpp/tree/main . Verify the release before installing. Place whisper-cli.exe, matching runtime DLLs and ggml-base.bin directly in private/whisper. Leave Hey Jarvis off. Click Mic, speak up to 20 seconds and click Finish. A temporary WAV is removed after decoding, but a crash may leave it in TEMP. Hindi and Hinglish quality is unmeasured. No Hindi TTS guarantee or full duplex.

## Diagnostics

Run Tests.cmd in an extracted copy. It overwrites benchmark outputs and creates a startup verification note. See benchmarks/Report.md for scope and docs/Research.md for decisions and limitations. If build fails verify 64-bit Windows 11, .NET Framework 4.8, System.Speech and Windows metadata. If a window is absent restore it first. Only the main window of each supported process is listed. Elevated apps and certain custom controls may be inaccessible. Errors at launch go to startup-error.log. Use a fresh folder for each release and keep private out of version control.

