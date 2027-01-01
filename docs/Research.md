# Engineering notes and remaining work

OpenAI describes live desktop video, streaming audio and a tightly coupled inference stack [1]. Its OSWorld 2.1 comparison measures outcome and elapsed time. The public OSWorld 2.0 site [2] presents long-horizon tasks, binary and partial grading, release and step-budget controls. Our fixture uses final-state assertions only. It does not reproduce that environment.

UltraDive [3] documents Python, local Whisper and local or hosted vision backends. Mikuda [4] is a Rust desktop alternative with a voice workflow. Both repositories identify MIT licensing. Neither source tree was copied. This implementation uses Windows .NET Framework C# because this machine exposes the compiler, UIA, WinRT OCR and WinForms directly. Python was a WindowsApps alias in the execution session. No additional C++, Rust, Python, PySide or Tauri toolchain is required. There is no NuGet dependency graph.

UIA [5] supplies semantic control names and InvokePattern. Desktop Duplication [6] exposes changed regions for high-rate capture. This version instead uses a bounded control tree, visible-window GDI copy, JPEG downscaling, hash comparison, and Windows OCR [7]. A future Windows Graphics Capture backend should isolate occluded windows and avoid allocating full bitmaps. Benchmark UI-specific grounding against marked controls before enabling higher autonomy.

The Q4_K_M candidates [8,9] are approximately 1.4 GB and 1.9 GB on disk. Context, projector and runtime memory are additional. Test one at a time. The 3072-token request and 90-second keep-alive are starting settings. A text-only model cannot infer unlabeled pixels. A visual model can still misplace clicks. The Ollama client uses bounded JSON actions, no HTTP redirects and no proxy. Check local-only configuration [10]. Whisper.cpp [11] is optional. These third-party tools and weights are not bundled.

Next priorities are live model trials, tighter focus and stale-screen tests, independent emergency cancellation, thermal and battery profiling, reliable Notepad editing, workflow recording, natural multilingual streaming, robust replay after dialogs, permission controls per directory, native window capture and full task evaluation. Current teaching mode previews one step. Explicit aliases substitute for recording. Search opens a browser. Autonomous handoff between applications, automatic repair of arbitrary failures and verified success across third-party apps remain unfinished.

1. https://openai.com/index/meet-skydive/
2. https://osworld-v2.xlang.ai/
3. https://github.com/ReallyFloppyPenguin/UltraDive
4. https://github.com/ferdousmikdad/Mikuda
5. https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-overview
6. https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/desktop-dup-api
7. https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr.ocrengine
8. https://ollama.com/library/qwen3:1.7b
9. https://ollama.com/library/qwen3-vl:2b
10. https://docs.ollama.com/faq
11. https://github.com/ggml-org/whisper.cpp
