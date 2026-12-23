# Mini PDF

**English** · [简体中文](README.zh-CN.md)

A portable PDF reader and editor for Windows. Read a paper, mark up a draft, rearrange pages and export text or tables from a single executable. The reader works offline and runs without an installer or an account.

**v0.12.9** · Windows 10 / 11 x64 · 3.37 MiB

[**Download EXE**](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.exe) · [Download ZIP](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.zip) · [Release notes](CHANGELOG.md)

## Open your first PDF

1. Save `Mini-PDF.exe` in a writable folder. If you downloaded the ZIP, extract it first.
2. Run the app and drop a PDF into the window, or press **Ctrl+O**. Open more files in tabs.
3. Press **Ctrl+F** to see matches with page numbers and context. Select text across pages and press **Ctrl+Alt+H** to highlight it.

## What you can do

| Task | Tools |
| --- | --- |
| Read papers | Switch between continuous, facing-page and book views. Keep your place when another program rebuilds the PDF. |
| Edit and annotate | Highlight passages, add notes and edit supported text in place with **F2** or in a separate preview window. |
| Organize pages | Drag to reorder, rotate, extract or duplicate pages. Combine PDFs and images, or interleave scans of odd and even pages. |
| Export | Keep the page layout in Word or choose flowing paragraphs for editing. Export aligned tables to Excel. |
| Prepare documents | Create and fill common PDF forms, exchange XFDF data, add watermarks and sign documents. |
| Print | Preview booklets, posters and multiple pages per sheet. |

**For confidential material**, use **Redact** and apply the marks with **Ctrl+Shift+R** to create a separate copy. A filled rectangle can be removed. Review the exported copy before sharing it.

## Optional offline OCR and translation

Put [MiniAI-Portable.exe](https://github.com/dmz1207/Mini-AI/releases/latest/download/MiniAI-Portable.exe) beside the reader to enable OCR, selection translation and formula recognition. The models stay in the separate [Mini-AI package](https://github.com/dmz1207/Mini-AI).

- Press **Alt+Shift+O** to capture text or an equation. Review the result and copy it as text, LaTeX or MathML.
- Press **Alt+S** to translate a screen region. For scanned pages, OCR can add a searchable text layer.
- When exporting to Word, keep equations as images or try editable equations. Flowing text also supports literal TeX.

Check symbols, subscripts and reading order in complex layouts.

## Documentation

[User guide and shortcuts](源码/README.md) · [Build and contribute](CONTRIBUTING.md) · [Compatibility report](源码/Compatibility.md) · [Report a problem](https://github.com/dmz1207/Mini-PDF/issues/new/choose)

Mini PDF and its launcher use the [MIT license](LICENSE). [PDFium](https://pdfium.googlesource.com/pdfium/) and its dependencies have [separate license notices](源码/third-party-licenses).
