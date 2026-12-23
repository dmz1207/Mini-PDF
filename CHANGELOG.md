# Mini PDF v0.12.9

**English** · [简体中文](CHANGELOG.zh-CN.md) · [Project overview](README.md)

Portable reader and editor for Windows 10 and 11 on x64. Download the EXE to run it directly, or extract the ZIP. Both options provide the same standard edition.

## Reading and editing

- Scroll, zoom or drag a page with the Hand tool. A preview of the same page fills newly visible areas while sharper tiles render. The reader preloads nearby pages in both directions.
- Keep your page and zoom when an external editor rebuilds the PDF. Unsaved edits and pending redaction marks pause automatic refresh.
- Select and highlight text across pages, edit supported passages, combine scans and fill or design forms.
- Export to Word or Excel. The optional [Mini-AI package](https://github.com/dmz1207/Mini-AI) enables offline OCR, translation and formula capture.

## Files and verification

The checksums below apply to the [published downloads](https://github.com/dmz1207/Mini-PDF/releases/tag/v0.12.9). The ZIP has its own checksum.

| File | SHA-256 |
| --- | --- |
| [Mini-PDF.exe](https://github.com/dmz1207/Mini-PDF/releases/download/v0.12.9/Mini-PDF.exe) | `db55281ce72bbd56893da684438a86fedf248c9aed63e43572dbdeca54fa5c36` |
| [Mini-PDF.zip](https://github.com/dmz1207/Mini-PDF/releases/download/v0.12.9/Mini-PDF.zip) | `7544a88df37f205097a8a99023d4d1fc1286fdc85acfd73aebed700a7bf5f60b` |

The release includes results for 65 zoom and scrolling checks and 30 rendering checks. Those checks cover high zoom, rapid scrolling, rotated pages and worker recovery. Uncached pages can still take time to render. See the [compatibility report](源码/Compatibility.md) for known limits.
