# Mini PDF user guide

**English** · [简体中文](README.zh-CN.md) · [Download and overview](../README.md) · [Build and test](CONTRIBUTING.md)

## Open a document

Run `Mini-PDF.exe` from a writable folder on 64-bit Windows. Extract the ZIP first if you chose the archive. Use **Ctrl+O** or drag one or more PDFs into the window. Press **Ctrl+S** to save and **Ctrl+Shift+S** to save a copy.

The reader uses the .NET Framework included with Windows. The first window unpacks its engine into a hidden `.MiniPDF-runtime-*` folder beside the EXE. Keep your documents outside that folder. Closing the application clears its temporary files.

## Read and navigate

- Drag a tab to reorder it. **Ctrl+Tab** cycles through documents, **Ctrl+W** closes the active tab and **Ctrl+Shift+N** opens a separate window.
- Use **V** to select text and **H** to pan with the Hand tool. Hold **Space** to pan temporarily. These shortcuts work when the reading area has focus.
- Press **Ctrl+F** to list matches with page numbers and context. Press **F3** to advance to the next match.
- Enter a zoom level between 1% and 6400%. A preview of the same page stays visible as sharper tiles arrive.
- When another application replaces the PDF, the reader reloads it at the same position. It waits if the file is still being written or you have unsaved edits. Use **F5** to reload manually.

## Editing and page management

| Area | Available features |
| --- | --- |
| Existing text | Preserve original fonts for supported top-level text edits. Native preview, same-line/paragraph grouping, local wrapping, explicit font replacement and one-step undo |
| New content | Add Chinese/English multiline text, images, rectangles and visible signatures |
| Objects | Select, move, resize and delete text, images and shapes. Double-click text or notes to edit |
| Annotations | Highlight, underline, strikeout, ink, sticky notes and annotation removal |
| Highlight colors | Select text, then choose a toolbar or right-click highlight color. Twelve presets plus a full custom color picker |
| Pages | Insert blank pages, duplicate, rotate, delete, extract, reorder and combine |
| Watermarks | Text/images, opacity, angle, position, tiling, page counters, ranges, Mini PDF replacement and checked third-party watermark removal |
| Navigation | Thumbnails, outline, current-page annotations, search, text selection/copy, internal and web links |
| Forms | Create, edit, fill and manage common AcroForm fields. Unicode XFDF data import/export |
| Export | Editable Word DOCX / Excel XLSX, current-page PNG, document TXT and printing |
| History | Per-document undo/redo, up to twelve steps with a 64 MiB target |
| Save | Reload validation, atomic replacement, safe new-font subsetting and preservation of existing encryption |

Drag across a page boundary in continuous or facing-page view. Choose a highlight color from the toolbar or context menu, or press **Ctrl+Alt+H** to reuse the last color.

Press **F2** to edit supported selections in the document. Use **Ctrl+Enter** to apply or **Esc** to cancel. Choose **Edit in window** for a separate preview. Keep page separators in place when editing across pages. The editor supports local text changes. Outlines, nested objects, vertical writing and complex scripts can limit editing. See [Text editing](TextEditing.md).

### Organize pages and combine files

Open Pages or press Ctrl+Shift+P to manage the active document. Expand a file group to see its individual pages. Ctrl-click selects multiple pages. Shift-click selects a range. Hold the left mouse button to drag selected pages to another position. Rotate, duplicate, remove, undo and redo are available. Apply commits the whole operation to the active document. Its normal undo restores the previous state. Destinations attached to retained original pages are preserved during reorder/delete. Links to deleted pages may no longer resolve.

Combine Files accepts dropped or selected PDF, PNG, JPEG and BMP files. Drag collapsed groups to change file order, or expand groups and drag pages across them. Images are placed on A4 pages. Combining creates a new unsaved document and preserves the original files. Word/Excel import is not provided. Source outlines are not unified. Standard AcroForm field trees and appearances are restored. Arbitrary form actions and document automation are not reconstructed. Default/view/print optional-content group states are preserved in the tested merge workflows, including distinct groups with identical names. Arbitrary named alternative configurations are not all retained. Importing layered or form pages into an encrypted target is rejected without changing that target. Combining an encrypted source into a new unencrypted output is supported. See [Compatibility](Compatibility.md). Each workspace supports up to 10,000 pages and twenty workspace undo steps.

The + / - square expands or collapses a file without adding a separate cover. The file title above its first page is the handle for moving the whole file. The image below selects and moves that page. Other thumbnails retain their source filename and original page number. Hover for the full filename. Wider thumbnail gaps and darker gray dividers separate files. The blue capped line marks the actual insertion point, with a destination hint. Hover over a collapsed destination to expand it. Edge dragging scrolls. Releasing outside the board or pressing Esc cancels the move.

### Arrange scans

A and B refer to the first two non-empty file groups in the current workspace order.

| Workspace shortcut | Arrangement |
| --- | --- |
| Ctrl+1 | Regroup by source, using original import order and page numbers. Retain duplicates and rotations |
| Ctrl+2 | A1, B1, A2, B2... (odd scan first) |
| Ctrl+3 | B1, A1, B2, A2... (even scan first) |
| Ctrl+4 | A1, B-last, A2, B-previous... (second scan in reverse order) |
| Ctrl+5 | Alternate two-file N-page blocks. N=2 gives A1, A2, B1, B2… |
| Ctrl+6 | Interleave every non-empty file group, one page each (A1, B1, C1, A2, B2…) |
| Ctrl+7 | Interleave every file in blocks of N pages (A1, A2, B1, B2, C1, C2…) |
| Ctrl+8 | Natural filename order (scan1, scan2, scan10). Keep each file's page order |
| Ctrl+9 | Reverse pages inside each current file group. Keep the file order |

Use the Arrange menu for the same commands. Ctrl+2–5 operate on the first two non-empty groups and retain later groups. Ctrl+6–7 include all non-empty groups in their current order, skipping exhausted inputs until every remaining page is included. Interleaved inputs become one expanded group with each page's original source details intact. Press Ctrl+1 before choosing another interleave mode, or Ctrl+Z to undo. Regrouping does not recreate deleted pages. These shortcuts apply only in Combine Files / Organize Pages. Ctrl+2 still means Fit Width in the reader.

Closing a changed Combine Files workspace asks whether to save the current arrangement as a PDF. Yes opens native Save As. No discards. Cancel keeps editing. Canceling Save As or a failed export keeps the workspace intact. View-only expansion and unchanged page order do not trigger a prompt. Closing changed Organize Pages offers to apply the changes instead. Application remains one undoable document operation. Save As requires a separate filename if the destination is already open in the reader.

## Permanent redaction

A rectangle with a solid fill can be moved or deleted. For redaction, select **Redact**, mark the areas on each page, then apply them with **Ctrl+Shift+R**. Save and inspect the new PDF before sharing it.

Both options rebuild the pages as images at 300 or 600 dpi. **Image only** drops all text. **Searchable** adds a new text layer outside the marked regions. Use image-only output when text placement is unreliable. The copy loses original vector objects, attachments, comment data and signatures. The original PDF stays intact.

## Scans, translation and equations

If a scan already contains a text layer, you can select, search and copy the recognized text. Editing supported hidden text leaves the scan image unchanged.

For new OCR, place [MiniAI-Portable.exe](https://github.com/dmz1207/Mini-AI/releases/latest/download/MiniAI-Portable.exe) beside the reader or select it in the OCR panel. Review the recognized text before adding a searchable layer.

- Select a passage to translate it or press **Alt+S** to translate a screen region.
- Press **Alt+Shift+O** to capture text or equations. Use the automatic mode for mixed content. Check small symbols and multiline expressions before copying LaTeX or MathML.

## Word and Excel export

Use **Menu > File > Convert PDF to Word… / Excel…**. Select all/current/custom pages and preview the first selected page. Word exports editable text, basic fonts/colors, aligned tables and extracted images to DOCX. Excel groups text by position into editable cells, with one worksheet per PDF page. Turn off automatic column detection for a single text column. Conversion runs in a separate, cancelable process and leaves the PDF untouched.

**Preserve layout** keeps text close to its original position. **Continuous text** creates paragraphs for editing. Check column order, charts, merged cells and page breaks after conversion. Identifiers with leading zeros stay intact in Excel.

With Mini-AI you can run OCR on scans during Word export. Equations can stay as images or be converted to editable Word equations when supported. Flowing paragraphs can also contain inline `$...$` and display `$$...$$` TeX. See [Word export](WordExport.md).

## Forms

Press **Ctrl+Shift+F** or choose **Menu > File > Form tools…**. Select a field, change its value on the right and choose Update field. Enable Design fields to add text, multiline/password fields, checkboxes, radio groups, dropdowns and single/multiple-selection lists. Drag to create/move, or drag a corner to resize. Name, tooltip, default/current values, options/export values, font size, alignment, length, read-only/required/NoExport flags and field order can be edited. Radio groups can have multiple selectable widgets. Undo/redo works inside the workspace.

Apply to document commits the form changes as one undoable operation. **Ctrl+S then saves the PDF**. Import/export uses standard Unicode XFDF data. Reset values respects defaults and read-only fields. Standard field parents, values and appearances are retained during tested merge/insert/duplicate/extract operations. Copied fields get independent names.

This covers common **AcroForm** authoring and filling. Dynamic XFA, JavaScript calculations/actions, submissions and editing existing signature/action-button fields are unsupported. Digitally signed documents and encrypted PDFs remain view-only in this workspace. It does not remove encryption to enable editing. Certificate signing remains a separate tool. See [Conversion and forms](OfficeAndForms.md) for details and verification.

## Printing

Press **Ctrl+P** to open the print preview. Use Printer Properties and Page Setup to choose settings supported by your printer.

- All/current/custom pages, explicit ranges such as 5,1-3,8, odd/even filtering and reverse order.
- Copies, collation, driver duplex defaults, simplex, long-edge or short-edge duplex where supported.
- Fit printable area, actual size, shrink oversized pages or an exact custom percentage. Auto/portrait/landscape orientation.
- Driver paper sizes, choosing paper from PDF page dimensions, optional extra margins, grayscale and annotation inclusion.
- 2/4/6/9/16 pages per side, booklet pairs with blank padding/fronts/backs/right binding, and poster tiles with overlap/crop marks.
- A preview of the same layout and sheet sequence used by the print job.

The default sends source PDF text and vector paths to the Windows printer device context using PDFium's native EMF output. Viewer zoom does not affect print resolution. Existing image detail stays limited by the source image. Complex transparency or printer drivers may rasterize some content. Actual paper detail, color, minimum margins and duplex depend on the printer and its driver. Mini PDF cannot make a low-resolution scan sharper than its source.

Enable **Print as image (compatibility mode)** only when needed. Choose 300, 600 (default) or 1200 DPI. Rendering uses bounded tiles instead of allocating a full high-resolution page bitmap. Existing AcroForm appearance streams are prepared in temporary in-memory copies for printing. The open PDF and its form fields are preserved.

Booklet printing normally uses landscape with short-edge duplex. For manual duplex, use front-only and back-only sequences and follow your printer's feed direction. Poster output is one-sided tiled artwork. Check the preview and paper selection before printing.

## Signatures, watermarks and certificates

### Visible signatures

Open the signatures and watermarks menu and choose Place visible signature. Draw with the mouse, type a name or import an image. Name entry stays enabled in every mode and typing automatically switches to typed preview. Chinese names use a suitable Windows CJK font. Image white backgrounds can be removed. Set Page width (mm). The preview responds and height remains proportional. Confirm, then click the PDF to place that size or drag a rectangle for another size. A mouse-following preview shows placement. The image is selected immediately. Drag it to move, use the bottom-right corner to resize without distortion, or right-click to enter a scaling percentage. Esc cancels placement. A visible signature is editable artwork. Use a certificate signature to verify the signed bytes. It is not stored as a reusable file or uploaded.

### Watermarks

Add text or images with color, opacity, rotation, center/top/bottom, foreground/background, tiling and page ranges. Text supports {page} and {pages}. Preview shows the current page and Apply is undoable. Automatic replacement recognizes Mini PDF-tagged watermarks.

### Remove watermarks

The removal workspace also works with third-party PDF objects. Choose a preview page, filter the candidate list, and check the text, image, whole Form group or stamp annotation to remove. Show all page objects exposes content omitted by the initial candidate filter. Before/after preview leaves the document untouched until Remove checked objects. Match same watermarks searches the specified page range for equal content/style and similar page-relative position/size. A separate button selects Mini PDF-tagged watermarks. The whole removal is one undoable document edit. Complex groups are removed as a whole, so inspect the preview. Large images without a computed fingerprint, or stamps without identifying content, may need per-page selection. Watermarks baked into scan pixels or combined with body content cannot be independently erased by object deletion. This does not provide image inpainting or guaranteed universal watermark recognition.

### Certificate signatures

Select an existing Windows personal certificate with a private key or load a PFX/P12 with its password. PFX keys are loaded ephemerally. Mini PDF does not install the certificate or persist its private key. Certificate signing creates a separate copy with a SHA-256 detached CMS approval signature. Existing AcroForm fields are preserved. Place any visible signature artwork before signing. The certificate approval signature itself is invisible.

Signature inspection separates cryptographic byte integrity, coverage of the current file and offline Windows certificate-chain trust. A self-signed certificate can have valid integrity while remaining untrusted. Bytes appended after a signature are flagged as later, unverified content. Signed documents open read-only. Save As copies their original bytes to preserve signatures.

The reader can add one approval signature to an editable, unsigned PDF under 128 MiB. Encrypted documents, XFA, and extra signatures on an already signed PDF are unsupported. Inspection supports detached CMS signatures, including the basic integrity of CAdES detached signatures. It does not validate trusted timestamps, revocation, DocMDP permissions or later revisions, or provide PAdES/LTV qualification, cloud signing or legal-identity assurance. The viewer flags unsupported signatures. Certificate viewing uses Windows UI.

## Languages and shortcuts

Menu > Language lists English and Simplified Chinese. Changes apply immediately to the current window while keeping document content, edits and reading state. Each new independent window starts in English. No language-settings file is created. Windows-owned file, certificate and driver dialogs follow Windows display language. Help lists the English guide first and the Chinese guide second. F1 opens English help.

| Action | Shortcut |
| --- | --- |
| Open / save / save as | Ctrl+O / Ctrl+S / Ctrl+Shift+S |
| New PDF / independent window | Ctrl+N / Ctrl+Shift+N |
| Fit page / fit width / actual size | Ctrl+1 / Ctrl+2 / Ctrl+0 |
| Automatic single / two-page width | Ctrl+6 / Ctrl+7 |
| Book / grid | Ctrl+8 / Ctrl+9 |
| Select / hand / temporary pan | V / H / hold Space |
| Highlight selected text | Ctrl+Alt+H |
| Form tools | Ctrl+Shift+F |
| Organize pages / print | Ctrl+Shift+P / Ctrl+P |
| Find / next result | Ctrl+F / Enter or F3 |
| Undo / redo | Ctrl+Z / Ctrl+Y |
| Sidebar | F12 or F9 |
| Reading mode / full screen / presentation | Ctrl+H / F11 / Ctrl+L |
| Exit tool/mode or cancel tab drag | Esc |
| Collapsed menu | F10 |

## Compatibility and credits

Mini PDF targets Windows 10 and 11 x64. Desktop testing used Windows 10 x64 build 19045. Very large files and many open tabs can increase memory use. See [Compatibility](Compatibility.md) for the scope of public PDF testing and outstanding issues.

Reading behavior and compact tabs are inspired by [SumatraPDF](https://github.com/sumatrapdfreader/sumatrapdf). Feature references include [PDF Looker Pro](https://github.com/dongfangxy/pdf-looker-pro) and Adobe Acrobat's printing/page workflows. Mini PDF uses its own application code and does not bundle or link SumatraPDF, MuPDF, Electron or Adobe SDKs. MuPDF is used only as an independent development-test renderer.

The application and launcher use the [MIT license](LICENSE). Preserve the [PDFium and third-party notices](third-party-licenses) when redistributing Mini PDF.
