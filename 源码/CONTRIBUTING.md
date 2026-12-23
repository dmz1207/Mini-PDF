# Build and test Mini PDF

**English** · [简体中文](CONTRIBUTING.zh-CN.md) · [Contributing](../CONTRIBUTING.md)

## Build on Windows x64

Run the following commands from the repository root. The [build script](build.ps1) uses the Windows .NET Framework compiler, pins PDFium without V8 or XFA and checks the download before compiling.

~~~powershell
powershell -File .\源码\build.ps1
~~~

## Test the reader

Install Python packages from [requirements-dev.txt](requirements-dev.txt) for development tests. Install OpenSSL for independent signature checks. The reader itself runs without these tools.

Prepare the fixed public corpus as described in the [compatibility report](Compatibility.md). Missing external fixtures are skipped, so check the test log for actual coverage.

~~~powershell
python .\源码\verify_pdf.py fixtures .\work\tests
python .\源码\verify_features.py fixtures .\work\tests
python .\源码\verify_fixes.py fixtures .\work\tests
python .\源码\selection_fixtures.py .\work\tests .\work\compatibility
python .\源码\verify_text_edit.py fixtures .\work\tests
python .\源码\verify_office_forms.py fixtures .\work\tests
powershell -File .\源码\build.ps1 -Test
python .\源码\verify_pdf.py verify .\work\tests
python .\源码\verify_features.py verify .\work\tests
python .\源码\verify_fixes.py verify .\work\tests
python .\源码\verify_merge.py verify .\work\tests
python .\源码\verify_selection.py .\work\tests
python .\源码\verify_compatibility.py .\work\tests
python .\源码\verify_text_edit.py verify .\work\tests
python .\源码\verify_office_forms.py verify .\work\tests
powershell -File .\源码\test-launcher.ps1
~~~

The desktop tests cover input, saving and reopening PDFs, scan images, page order, forms, print layout, certificate signatures and launcher cleanup. Print tests use a preview controller and send no physical print jobs.

For relevant changes, the Windows workflow compares results with the reviewed baseline for matching file contents. Investigate timeouts under different machine loads before changing that baseline.
