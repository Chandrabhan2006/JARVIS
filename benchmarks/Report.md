# JARVIS preview • January 1, 2027

Tests ran in the available isolated Windows session on the Victus. NVIDIA reported 4094 MiB of dedicated memory, 2968 MiB free and 37°C during initial inspection. These are baseline readings only.

|Experiment|Result|Interpretation|
|---|---:|---|
|Core suite, 41 checks × 3|123/123|Parsing, validation, two coordinate conversions, temporary filesystem operations, cancellation and recovery. Opening applications here tests parsing only.|
|Native fixture, 30 checks × 3|90/90|Direct WinForms calls at widths 480, 640 and 800. Includes editing, selection, menu events, dialog closure and disabled controls.|
|UI Automation, 6 checks × 3|18/18|Nine live accessibility reads and nine Save button invocations on an isolated WinForms fixture. Each invocation was checked against a list count change.|
|Windows OCR|JARVIS PROJECT|One generated two-word image, exact match.|
|Smoke test|Passed for note creation|Form opened, command traveled through the Run handler, resulting text file was read back. Ctrl Alt J registration failed in this session.|

The core process used 78.125 ms of CPU during the measured section and reached a peak working set of 24,047,616 bytes. These values exclude the desktop fixture and model inference. See results.csv and desktop.csv for timings. The two UIA rows in each width group share one stopwatch and include an 80 ms wait. Do not add those times or treat them as independent latencies.

No end-to-end task completion rate, incorrect-action rate, speech accuracy, first-action latency, sustained CPU, GPU load or model VRAM is established. No model weights were installed. The full desktop checklist in Practical.csv is unrun. Run it in a disposable Windows account with harmless sample files and three fresh resets per task. Score against the stated final state. Record interrupted or unsafe actions separately. Count a recovery only when an induced failure is followed by the correct state. Take first-action time from Run to first observable input and total time through verified completion. Do not count parser checks in task success.

The local harness is not OSWorld 2.1. There is no comparison with Skydive.
