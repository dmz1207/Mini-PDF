# Contributing to Mini PDF

**English** · [简体中文](CONTRIBUTING.zh-CN.md) · [Project overview](README.md)

## Report a problem

[Open an issue](https://github.com/dmz1207/Mini-PDF/issues/new/choose) with the application version, Windows build, display scaling, steps to reproduce, expected behavior and actual result. A public sample or a short PDF that demonstrates the issue helps us reproduce rendering and editing problems. Remove private information before sharing files.

## Build locally

Open PowerShell in the repository root on Windows x64 and run the build script.

~~~powershell
powershell -File .\源码\build.ps1
~~~

The script uses the .NET Framework compiler supplied with Windows, downloads the pinned PDFium build and checks its SHA-256 digest. It writes `Mini PDF.exe` in the project root. See [Build and test](源码/CONTRIBUTING.md) for test setup and commands.

## Submit changes

- Keep changes focused, use native Windows APIs and preserve the original PDF, text and vector content.
- Reproduce the issue first. Add a small regression test and compare saved output with an independent parser or renderer.
- Keep temporary downloads, generated fixtures and test output under `work`. Leave private PDFs, test certificates, corpus downloads and unpacked runtimes out of commits.
- Check [known compatibility issues](源码/Compatibility.md) before changing a test baseline. Automated checks complement desktop and physical printer tests.
