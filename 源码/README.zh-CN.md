# Mini PDF

## 0.12.9 — 滚动与拖动

[下载 Mini PDF（Windows x64）](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.exe) · [发布说明](https://github.com/dmz1207/Mini-PDF/releases/latest)

修复滚轮、抓手和拖动滚动条时容易闪白的问题。高倍放大时用同页预览补上新露出的区域，高清图块就绪后局部更新。相邻页面双向预读，画布缓存仍限制在 64 MiB。

## 0.12.8 — 连续缩放 / Continuous zoom

缩放期间保留已渲染的页面，新尺寸的清晰页面完成后替换，减少闪白。支持整页与分块预览；编辑或刷新文档时清除旧预览。最新程序请从 [Releases](https://github.com/dmz1207/Mini-PDF/releases/latest) 下载。

## 0.12.7 — 填充矩形与永久涂黑 / Rectangle fills and permanent redaction

编辑工具栏可选择矩形的填充颜色（无填充、黑色、白色或自定义），也可直接画实心“黑块”。已有矩形/路径可双击或右键修改边框、填充和线宽。普通填充是可编辑的遮盖，不会删除下面的内容。

脱敏请用主工具栏“涂黑”：框选一个或多个区域 → “应用永久涂黑”（Ctrl+Shift+R）→ 选择副本类型与 300/600 dpi → 另存副本。也可右键对象，用“以此范围标记永久涂黑”把已有黑块的范围转为标记。

- **高清图像型（默认）**：重建全部页面并擦除所选区域，清除全部文字层，副本不能直接选字或编辑。
- **保留区域外文字层**：页面外观同样重建为高清图像，仅从原字符坐标重建区域外文字，用于搜索和复制；不保留原矢量对象或原字体编辑能力。源文档文字坐标异常时用图像型。

两个模式都使用新建 PDF，不携带原附件、批注数据、数字签名、元数据或增量保存历史。黑块写入图像像素，原文字和扫描图内容不在副本黑块下面。原文件保留。标记支持跨页累积、撤销和清除；关窗时会询问，待应用标记会暂停外部刷新，文档编辑后旧标记失效，避免坐标错用。导出使用独立进程，可取消，完成校验后才保存目标文件。

Rectangle interiors and borders are independently editable, including custom fill colors and a solid black-box tool. Ordinary fills remain removable overlays. Use **Redact** to mark areas and **Apply permanent redactions** (Ctrl+Shift+R) to create a separate copy. Both output choices rebuild page appearance as lossless high-resolution images at 300 or 600 dpi: image-only removes all text, while searchable mode rebuilds only text outside the marked areas. Searchable output preserves search/copy, rather than original vector or font editing. Use image-only output for unreliable source text coordinates.

The fresh PDF writer never imports original page streams, attachments, annotation data, digital signatures, metadata or incremental history. Marks are previewed until applied; pending marks survive tab switches, prevent automatic refresh, and are invalidated by content edits. Canceling export keeps the original/previous destination. No runtime dependency or model was added; a generated 1 KiB geometry font supports the invisible rebuilt text layer.


## 0.12.6 — 自动刷新文档 / Automatic document refresh

原文件在其他程序中修改或替换后，Mini PDF 会自动刷新，保留当前页码、缩放、布局与阅读位置；后台标签同步更新。连续写入、暂时锁定、删除后重建或中间文件无效时保留原先可读内容，文件就绪后重试。搜索和缩略图同步更新。

有未保存修改或正在文档内编辑时，保留当前编辑。文件菜单的“重新加载文档”（F5）可手动刷新，放弃编辑或覆盖外部新版前会确认。另存为后自动监听新路径。使用 Windows 文件通知并配合低频检查，不增加依赖。

Changes made by another program refresh automatically, preserving page, zoom, layout and reading position. Background tabs update independently. Active writers and invalid intermediate files keep the previous readable snapshot until retry succeeds. Unsaved changes and inline drafts remain protected. Use File → Reload document (F5) for manual reload; discarding edits or overwriting an external revision requires confirmation. Save As retargets monitoring. Windows file notifications plus periodic metadata checks add no dependency.


TeX 文本模式：加载 AI 包后还可选择“公式：输出 TeX 文本”。程序使用连续正文，原生文字层中能可靠分离的行内公式以 `$...$` 代码放在同一句中，独立公式以 `$$...$$` 单独成段。普通正文仍是可编辑文字。截图/OCR 的公式位置和符号仍受识别质量限制，请核对；不是将任意混合截图的每个行内符号都准确分解的保证。

TeX text mode adds literal LaTeX to ordinary flowing Word paragraphs: separable native inline equations stay between their surrounding words; display equations get their own paragraph. This differs from native Office math. Tight captures of inline equations are supported; arbitrary mixed screenshot sentences and uncertain glyphs still require review.

## 0.12.5 — 截取识别与 Word 公式 / Capture OCR and Word equations

AI 包在阅读器旁边或已加载时，显示“截取识别”（Alt+Shift+O）。框选正文得到可编辑文字，框选公式得到 LaTeX；混合区域按顺序保留正文和公式，可分别修改、复制为 LaTeX 或 MathML。未加载 AI 包时隐藏入口。复制到 MathType 后请核对符号。

转 Word 增加“公式：保留图片（默认）”和“公式：自动转为可编辑公式”。有 AI 包时可选择，支持保留版式、连续正文及启用 OCR 的扫描页；不支持的语法和低置信度公式保留原图。无 AI 包默认保留图片。转换的是导出副本，不修改原 PDF。

With MiniAI installed, **Capture OCR** (Alt+Shift+O) returns editable prose and equation LaTeX, with separate formulas and MathML copy. Word offers image preservation or automatic conversion to native editable Office math in both export layouts. Unsupported or uncertain equations retain their image. Without the add-on, capture is hidden and Word defaults to equation images.

Package availability uses a short location-aware snapshot; repeated menu and mouse events do not reopen the package. MiniAI 1.0.2 adds ordinary-OCR prewarming, lazy formula initialization and a bounded in-memory image-result cache. Detection heuristics and the existing formula model can still substitute symbols: review the result against the source.


[English](README.md) | [简体中文](README.zh-CN.md)

**轻量、原生的 Windows PDF 阅读器与编辑器。**

v0.12.9，单 EXE 约 **3.37 MiB**，面向 Windows 10 / 11 x64。使用系统 Windows Forms、PDFium、Windows 打印及密码学接口，没有 Electron、WebView 或浏览器运行时。默认英文，简体中文排第二，可在菜单中即时切换。

[下载 Mini PDF.exe](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.exe) · [源代码](.) · [测试记录](测试记录.md) · [反馈问题](https://github.com/dmz1207/Mini-PDF/issues)

此前版本通过 **847 项阅读器回归断言、21 项照片／文件／截图检查及 10 项最终便携版集成检查**。[GitHub 检查通过](https://github.com/dmz1207/Mini-PDF/actions/runs/41366981239)，涵盖 4,211 个公开 PDF 路径、文字编辑、Office 转换和表单。范围与限制见[测试记录](测试记录.md)，外挂使用见[离线 AI](OfflineAI.md)。

## v0.12.4 更新

- 离线 OCR 面板支持拖入照片、多张图片、PDF 和文本；也能打开或粘贴图片、截图识别、截图翻译，直接识别 PDF 本页／全部／指定页。外部照片结果不会误加到当前 PDF 的文字层。
- 截图十字改成醒目的绿色。翻译气泡可从顶部拖动，四边和四角均可调整大小。
- 对接 Mini-AI 1.0.0：Hy-MT2 翻译、38 种目标语言、流式输出、后台准备及极速／高精度独立缓存。PDF 默认使用 PP-OCRv6 medium；模型继续由可选外挂包提供。

以下为历史版本记录。

## v0.12.3 更新

支持极速／高精度两档、译图与文字提取，切换原图、选择复制及保存。最后一个 AI 客户端退出时清理运行文件，普通结果单独保留，划词／即时截图不自动保存。

适配 Mini-AI 0.2.0：划词气泡和翻译面板支持流式输出、后台预热、选中输入范围翻译。等待时气泡不关闭，完成后保留阅读时间；可展开原文继续选取、复制、Ctrl 固定。支持新 CTranslate2 完整包，并保留旧包加载兼容。模型与硬件要求见 [OfflineAI.md](OfflineAI.md)。

## v0.12.2 更新

加载对话框可直接选择完整 **MiniAI-Portable.exe**，支持外部目录及改名后的完整包。首次 OCR、翻译自动准备；兼容已解包 EXE 和旧目录设置，拒绝无关程序。新增 9 项真实界面和推理检查通过。Mini-AI 0.1.2 为便携 EXE、任务栏和窗口加入 **Mini** 图标。

## v0.12.1 更新

把完整 [MiniAI-Portable.exe](https://github.com/dmz1207/Mini-AI/releases/latest/download/MiniAI-Portable.exe) 放在阅读器旁边，即可检测并在首次使用时自动准备离线包。新 AI 包补齐 OCR 运行库并移除多余 OpenSSL 依赖；独立窗口支持打开照片、拖入图片、粘贴图片和截图识别，文字可编辑、复制和保存。

## v0.12.0 更新

搜索改为独立进程，侧栏列出全部匹配与页码/上下文，并兼容常见连字、断行、行末连字符和中文空格。

可选 [MiniAI 离线外挂包](https://github.com/dmz1207/Mini-AI)，内含 PP-OCRv6 medium 与 Hy-MT2 1.25-bit。主 EXE 仍约 3 MiB，模型单独安装，其他 Windows 软件可共用本机 API。加载后划词松开即出现圆角翻译气泡，移开收起、Ctrl 固定，支持切换目标语言与复制。Alt+S 框选屏幕做 OCR 和翻译，识别文字可修正或选句再译。未安装时入口置灰提示安装。

Word 导出可勾选“扫描页先 OCR（MiniAI）”，普通高置信度正文成为可编辑文字；复杂公式、图形和不确定区域保留图片，扫描版式近似重建，需人工核对。导出始终使用副本。推理独立进程，CPU 多核/AVX2，复用模型、KV 前缀和最近译文缓存。


## v0.11.0 新增

- Word 提供“保留版式”和“连续正文”：前者保留原位置并编辑普通文字文本框；后者使用普通 Word 段落，方便全文连续编辑、重新换行。
- 修正矩阵缩放后的实际字号、补空格顺序和对象内大间隔；碎片化文字也可恢复常见双栏阅读顺序。
- 面向科研论文：内置 IEEE、Elsevier、Springer Nature、Wiley、ACM 等出版线索，按每页实际栏数、栏缝、字号与行距自适应，支持单栏、非居中/交错双栏和跨栏标题。
- 连续正文恢复可读出版字体、普通结构标签及嵌套正文，复杂公式、编号和图表标注保留外观；外侧细长竖排说明横向保留，减少大块空白。
- 复杂公式和图形保留高清图像。连续正文可选本地简单公式 OMML 转换，C# 几何规则阈值可调，结构不明确时保留原貌。
- 没有 OCR、AI 模型、PdfPig/PdfiumViewer 或新增运行时。预览复用隔离渲染进程，导出失败保护已有文件。
- 两种模式的可编辑程度及限制见 [Word 导出](WordExport.md)。

## v0.10.1 编辑细化

- 按实际文字选区编辑整段，支持多行、混合字体及跨页。修改、删除、百分比缩放覆盖整个支持的选区，首尾未选中的文字保留原位置。
- F2 或双击文字对象可在文档内编辑，Ctrl+Enter 应用、Esc 取消；点击“窗口编辑”进入独立预览窗口，也可切回并保留草稿。
- 保留未改字符的原始字距和样式；正确显示经过文字矩阵缩放后的实际字号。
- 跨页编辑可逐页预览，页面分隔标记保留页面归属，整次修改一次撤销。
- 修正高分屏输入对话框按钮文字被截断的问题。

## v0.10.0 更新

- 增加 PDF 转 Word DOCX / Excel XLSX，复用系统 ZIP/XML，导出 Unicode、常见对齐表格、数字/编号及可选 Word 图片，不依赖安装 Office。
- 新增标准 AcroForm 工作区，创建、移动、缩放、复制、删除、填写和排序常用字段，支持默认值、选项、标记、撤销及 XFDF 数据导入导出。
- 显示标准字段外观，并修复合并、插入、复制和提取中的字段父子引用、名称及资源，不修改来源文件。
- 默认在原文字对象上修改，保留 PDF 原字体、变换、基线、字距、透明度、剪裁和标记，不添加白色遮挡。
- 可选择单个对象、同一行相邻片段或相邻同样式横排段落，调整字号、颜色、局部换行宽度和行距。
- 右侧使用 PDFium 显示文字区域或整页预览，确认才应用；整次编辑可撤销，原样确认不新增历史。
- 无法确认原字体支持新增字符时，明确提示选择“自动”或系统字体。主动换字体可能改变字宽，应核对预览。
- 隐藏 OCR 识别层可按支持范围修改，扫描图像保持原样。竖排、复杂文字整形、文字剪裁及 ActualText 替代文本暂不保真改写；嵌套 Form、轮廓文字仍不支持逐字编辑。
- 复用现有 PDFium 和 Windows 界面，不增加运行时、字体包或 OCR 模型。范围及复现方法见 [文字编辑说明](TextEditing.md)。

## v0.9.0 更新

- 支持连续、双页视图跨页拖选，反向拖选仍按文档顺序复制；靠近上下边缘自动滚动，跨页高亮可一次撤销。
- 改善隐藏 OCR 文字层命中，覆盖透明文字、嵌套 Form、扫描图上下方文字层和旋转页。使用公开扫描 PDF 与六种中文样本验证；纯图片文件仍需外部 OCR。
- 缩略图与页码分别预留空间，验证 100%、125%、150%、200% 显示缩放，避免重叠。
- 保存时保留原有、导入字体，只在安全情况下压缩新字体；合并后重新载入字体状态，修复四种公开字体样本在合并、插入、复制后加文字保存时崩溃。
- 界面线程的快速渲染仅用于少量纯文字对象，图片和 Form 交给后台进程；实测异常 JPX 图片不会终止阅读进程，后续正常渲染可恢复。
- 保留合并、插入、复制、提取和页面管理中的图层默认、视图及打印状态；同名但独立的图层不会混淆，页面文字和矢量保持原有形式。
- 在私有导入副本中剔除异常 Contents 数组里缺失或非流引用，保留有效正文和原文件。
- 异常 JPX 原生渲染崩溃时尝试 Windows 内置 PDF 渲染器；该样本颜色仍有偏差，因此明确显示只读兼容预览提示并限制编辑和打印。后台渲染进程有时间及内存上限。
- 已测试 4,211 个公开 PDF 路径，按内容去重后为 4,206 份，来自固定版本的 PDFium、PDF.js、veraPDF。通过、密码、损坏文件、超时及尚存问题见 [兼容性报告](Compatibility.md)。测试库不放入软件。

## 之前的 v0.8.0 优化

- 复杂页面、可见区域分块、侧栏与合并缩略图使用后台渲染，最多按需启动两个独立 PDFium 工作进程；共享只读文档和图像缓冲区。
- 少量纯文字对象的首屏先使用短时渐进渲染，复杂页面交给后台。可见页面优先，空闲时预取相邻页。
- 页面尺寸缓存、可见行索引和按尺寸/旋转区分的 LRU 图像缓存，减少缩放、切页和重复布局开销；画布缓存目标 64 MiB。
- 合并按来源批量复用图片、字体，再一次恢复指定页序，兼顾生成速度和输出文件大小。
- 重复页使用独立导入批次，避免间接批注随其他副本联动；图标只在启动器保留一份，窗口复用。
- 撤销复用已有只读快照，保存复用分块缓冲区；后续打开文件直接转交现有窗口，无需再次解包内核。
- 合并新增 Ctrl+6 全文件逐页交错、Ctrl+7 全文件每 N 页交错、Ctrl+8 文件名自然排序、Ctrl+9 各文件内部倒序，均可撤销。
- 将输入、渲染调度、缩略图和文件转交逻辑拆为可读模块，删除失效接口声明。性能实测与内核状态见 Performance.md。

- 文件使用独立的 ＋/－ 按钮展开收起；展开后直接显示真实页面，不再重复放一张文件封面。
- 文件之间保留灰色分界线，拖动时用蓝色插入线和目标说明标出准确落点，松手位置与标记一致。
- 拖动展开文件顶部的文件名可移动整个文件，拖动缩略图则移动单页。悬停可展开目标文件，靠近边缘可自动滚动；Esc、丢失鼠标捕获或在区域外松手可取消。
- 新增奇偶扫描逐页交错、第二份优先、第二份倒序交错及每 N 页分块交错，支持撤销，保留各页来源、原页码和旋转。
- Ctrl+1 恢复按来源及原页码归组，Ctrl+2～Ctrl+5 执行交错排列；这些快捷键仅在合并/页面管理窗口生效，阅读区适宽快捷键保留。

## 已有功能

- 原生打印工作区：预览、打印机属性、页面设置、页码范围、奇偶页、逆序、份数、逐份和驱动支持的双面打印。
- 大小处理包含适合可打印区域、实际大小、仅缩小、自定义精确比例；支持 2/4/6/9/16 页合一、小册子和海报拼接。
- 默认将 PDF 文字和图形以原生矢量方式送到 Windows 打印设备；另有 300/600/1200 DPI 图像打印兼容模式。
- 可见签名支持手绘、输入姓名、导入图片和去白底。文字/图片水印支持透明度、旋转、平铺、页码、范围、预览和撤销。
- 证书签名使用 Windows 密码学接口生成真正的 SHA-256 CMS 签名；分别显示完整性、当前版本覆盖和离线证书信任结果。
- 合并工作区可拖入 PDF 或图片，展开每个文件的页面缩略图，拖动文件组或多选页面跨文件排序，生成新文档。
- 页面管理支持多选、拖动排序、复制、旋转、删除、撤销/重做；整次调整可应用到当前文档并一次撤销。
- 顶部增加选择、抓手、高亮、页面快捷入口；V 回到选择，H 进入抓手，Esc 退出抓手，按住空格临时平移。
- 连续或双页视图可按住左键跨页选择，靠近上下边缘自动滚动；复制按文档顺序，跨页高亮一次撤销。选中文字后直接高亮，十二种预设颜色及自定义颜色，支持右键菜单。

## 使用方法

将 Mini PDF.exe 放在可写文件夹，双击即可运行。Ctrl+O 打开 PDF，也可拖入文件。多个文件以标签切换，只显示当前选中的文档。

菜单展开按钮、圆角文档标签和窗口最小化/最大化/关闭处于同一顶行，下一行是紧凑工具栏。按住标签的文字区域，用鼠标左键连续拖动到任意位置；Esc 取消本次排序，边缘悬停可滚动更多标签。标签 ×、中键、Ctrl+W 或 Ctrl+F4 关闭；Ctrl+Tab 切换，Ctrl+Shift+N 新建独立窗口。

单页、双页、书籍、连续和多页网格指当前 PDF 内的页面。Ctrl+6 自适应单页，Ctrl+7 双页适宽，Ctrl+2 当前布局适宽。缩放框接受 1%–6400% 的精确小数比例；100% 保持实际比例，适宽用于填满可用宽度。适宽外部灰边约 0–1 像素，双页可能有两像素舍入误差；页间距四像素，原生滚动条在 100% 系统缩放下约十像素。

放大后点击抓手或按 H，用左键任意平移页面。点击选择、按 V 或 Esc 回到文字选择；按住空格可临时平移，松开保持原工具。中键仍可平移。V/H 仅在文档区域获得焦点时作为工具快捷键，不影响输入框正常打字。

Ctrl+H 阅读模式保留系统标题栏和窗口按钮；F11 真全屏，Ctrl+L 幻灯片，Esc 退出。F12/F9 或侧栏按钮切换缩略图、目录和批注面板。Ctrl+F 查找，F3 下一个结果。

无需安装、激活、账号和额外运行时，不含广告或遥测，不修改默认 PDF 关联。运行依赖 Windows 自带 .NET Framework 4.x；不需要 Python、Node.js 或现代 .NET SDK。

## 编辑及页面管理

| 类型 | 功能 |
| --- | --- |
| 文字 | 修改顶层原文字对象，添加中英文和多行文字，选择字体、字号及颜色 |
| 对象 | 移动、缩放、删除文字、图片及图形，插入图片并保留宽高比 |
| 批注 | 高亮、下划线、删除线、手写、便签、批注删除及便签编辑 |
| 页面 | 插入空白页、复制、旋转、删除、提取、排序、合并 |
| 水印 | 文字、图片、透明度、旋转、平铺、位置、范围、页码计数、替换及移除 |
| 表单 | 创建、编辑、填写、排序常用 AcroForm 字段，XFDF 数据导入导出 |
| 导出 | 可编辑 Word DOCX / Excel XLSX、当前页 PNG、全文 TXT、打印 |
| 保存 | 撤销/重做、重新读取验证、原子替换、字体子集化、保留已有加密 |

选中文字后按 F2，在文档内直接编辑完整选区，Ctrl+Enter 应用、Esc 取消；支持多行、混合字体和跨页。编辑工具栏提供“原文编辑”和“窗口编辑”，两种界面切换保留草稿；独立窗口中取消切换会回到文档内草稿。
跨页文本带 Page 分隔标记，请保留标记；可切换预览页面。修改、删除、百分比缩放覆盖整个支持的文字选区，首尾未选文字保留位置，整次操作可一次撤销。离开尚未应用的文档内草稿时会询问应用/放弃，取消可继续编辑。
隐藏、带标记、剪裁或嵌套文字不支持这样整组选区改写，请按支持范围单对象编辑；删除不是永久抹除。

展开编辑工具，使用对象工具选择文字后双击修改；Delete 删除，拖动移动；未旋转对象可拖角点缩放，另有百分比缩放命令。默认保留原文字对象和原字体；同一行/段落重排或主动换字体时按需调整对象，不以白色矩形遮挡。

选择模式下先拖选文字，再从高亮或右键菜单选择颜色即可标记；Ctrl+Alt+H 使用最近颜色。无文字选择时，高亮工具支持框选区域。标记保存为标准 PDF 批注。

### 页面管理与合并

点击页面或 Ctrl+Shift+P 管理当前文档。文件组可展开为各页缩略图；Ctrl 单击多选，Shift 单击范围选择，按住左键拖动页面排序。复制、旋转、删除以及工作区撤销/重做均可用。应用后整次操作进入当前文档的撤销记录。保留的原页面继续保留其页面目标，指向被删除页面的链接可能失效。

菜单中的合并文件可拖入 PDF、PNG、JPEG 或 BMP。收起时拖动文件组排序，展开后可跨文件移动页面。图片嵌入 A4 页面；合并产生新的未保存文档，原文件保持原样。不支持直接导入 Word/Excel；来源目录不自动统一。标准 AcroForm 字段结构与外观会恢复，任意表单动作和文档自动化不重建。工作区最多 10000 页、20 步内部撤销。

点击文件名旁的 ＋/－ 展开或收起，不额外保留文件封面。展开后首张缩略图上方的文件名可拖动整个文件，下方的页面图像可选中并拖动单页。各页显示来源文件和原页码，悬停查看完整名称。加宽缩略图间距，较深灰色线区分文件边界，带端点的蓝色线表示准确插入位置，同时显示目标说明。拖到折叠文件上停留可展开，靠近上下边缘可自动滚动；在区域外松手或 Esc 取消拖动。

**扫描件自动排列：** 下表 A、B 指当前工作区顺序中的前两个非空文件组。

| 工作区快捷键 | 排列方式 |
| --- | --- |
| Ctrl+1 | 按原始导入顺序、来源文件和原页码归组，保留复制页面及旋转 |
| Ctrl+2 | A1、B1、A2、B2…，适合奇数页扫描件在前 |
| Ctrl+3 | B1、A1、B2、A2…，适合偶数页扫描件在前 |
| Ctrl+4 | A1、B末页、A2、B倒数第二页…，适合第二份反向扫描 |
| Ctrl+5 | 输入 N，两份文件每 N 页交错；N=2 为 A1、A2、B1、B2… |
| Ctrl+6 | 全部非空文件逐页交错：A1、B1、C1、A2、B2… |
| Ctrl+7 | 全部文件每 N 页交错：A1、A2、B1、B2、C1、C2… |
| Ctrl+8 | 文件名自然排序：scan1、scan2、scan10，文件内页序保留 |
| Ctrl+9 | 各文件内部倒序，文件之间的排列顺序保留 |

也可以点击自动排列菜单。Ctrl+2～5 只处理前两份非空文件，保留后续文件；Ctrl+6～7 按当前顺序轮流处理全部非空文件，跳过已取完的输入，直至全部页面取完。交错后合成一个展开的文件组，各页来源及旋转仍保留。切换其他交错模式前可先 Ctrl+1 恢复归组，或 Ctrl+Z 撤销；归组不会重新生成已删除的页面。这些快捷键仅作用于合并/页面管理窗口，阅读区 Ctrl+2 仍为适宽。

合并窗口存在未保存的排列时，点击关闭或取消会询问是否保存为 PDF：是打开系统另存为，否放弃，取消继续编辑。取消另存为或导出失败均保留当前工作区。只展开/收起或没有改变页面内容和顺序时不询问。页面管理窗口关闭时询问是否应用，应用后仍可在原文档中一次撤销。已经在阅读器标签中打开的文件不能被合并另存为直接覆盖，请使用独立文件名。

### 双层 PDF

支持扫描图像上的既有 OCR 文字选择、复制、搜索和顶层文字对象编辑，保留文字隐藏/透明属性及原扫描图像。修改识别层不会改变图像中的字。嵌套 Form 内文字可读取及搜索，但不能逐字编辑。软件没有附带 OCR 识别引擎。

## PDF 转 Word / Excel 与表单工具

在**菜单 > 文件 > PDF 转 Word / Excel**中选择全部、当前页或自定义页码，可预览首个选中页。Word 导出可编辑文字、基础字体颜色、对齐表格及原有图片；Excel 按文字位置整理为单元格，每个 PDF 页对应一个工作表，关闭自动检测列可按单列文字导出。转换在可取消的独立进程中运行，不修改原 PDF。

复杂分栏、合并单元格、图表及阅读顺序可能需要人工整理，不保证逐像素还原。纯图片扫描页在 Word 中保留为图片，在 Excel 中不会凭空生成文字。已有文字层可以提取，但**不包含 OCR**。类似公式的文字按普通文本导出，保留带前导零的编号。

按 **Ctrl+Shift+F** 或选择**菜单 > 文件 > 表单工具**。选择字段，在右侧填写并点击更新字段；勾选设计字段后，可新建文字、多行/密码框、复选框、单选组、下拉框及单选/多选列表。拖框新建，拖动移动，角点调整大小。可修改字段名、提示、默认/当前值、选项与导出值、字号、对齐、字数及只读/必填/不导出标记，也可复制、删除、调整字段顺序及撤销重做。

“应用到文档”把整次操作加入撤销记录，之后用 **Ctrl+S 保存**。数据以标准 Unicode XFDF 导入导出；重置尊重默认值及只读字段。已测试的合并、插入、复制和提取保留标准表单字段父子关系、值与外观，复制字段使用独立名称。

目前覆盖常见 **AcroForm** 创建和填写；不支持动态 XFA、JavaScript 计算/动作、提交工作流及修改已有签名/动作按钮字段。数字签名文档和加密 PDF 在此窗口只读，不会为编辑而去掉加密；证书签署仍使用单独功能。详见 [转换与表单说明](OfficeAndForms.md)。

## 打印

Ctrl+P 打开 Mini PDF 的原生打印工作区，打印机属性及页面设置使用 Windows/驱动接口。可选全部、当前页、范围如 5,1-3,8、奇偶筛选和逆序；支持份数、逐份、驱动默认双面、单面和可用的长边/短边双面。

页面大小可适合可打印区域、实际大小、仅缩小过大页面或自定义比例；支持自动方向、纵向、横向、驱动纸张、按 PDF 大小选纸、附加页边距、灰度和批注。多页合一、小册子和海报按预览中的纸面顺序输出。小册子可选正反面/仅正面/仅背面和右侧装订，通常搭配横向及短边翻转；手动双面需要按打印机进纸方向翻纸。

默认通过 PDFium 原生 EMF 输出将文字和矢量路径直接发送到打印设备，查看时的缩放不影响打印精度。扫描图像的细节仍取决于源图像，复杂透明内容和驱动可能局部栅格化；纸面清晰度、颜色、最小边距和双面能力也受打印机及驱动限制。

作为图像打印用于兼容有问题的驱动，可选 300、600（默认）、1200 DPI，按块渲染控制内存。既有 AcroForm 外观在内存副本中准备，不修改打开的原文档或表单字段。

## 签名、水印与证书

**可见签名：** 可手绘、输入姓名或导入图片。姓名输入框始终可用，输入后自动切换实时文字预览，中文使用合适的系统字体；图片可去白底。设置页面上的宽度（毫米）后预览同步变化，高度锁定比例。确认后单击页面放置，或拖框设定大小，有鼠标跟随预览。放置后自动选中，拖动移动、拖右下角等比例缩放，右键可输入缩放百分比。Esc 取消放置。它是可编辑页面图像，不代表密码学身份验证，也不自动保存签名图文件或上传。

**水印：** 添加文字或图片、颜色、透明度、角度、居中/顶部/底部、前景/背景、平铺及范围；文字支持 {page}、{pages}，应用可撤销。自动替换仍只识别 Mini PDF 自己标记的水印。

**移除外部水印：** 打开移除水印，选择预览页，筛选并勾选独立文字、图片、整组 Form 对象或图章；显示全部页面对象可查看默认候选列表以外的内容。可以预览移除前后，确认才修改文档。匹配相同水印按内容/样式及页面相对位置和尺寸检查指定范围，避免删除同名但位置、字号不同的正文；另有按钮一键选择 Mini PDF 自带标记的水印。整次删除可撤销。组合对象会整体移除，请核对预览；过大图像或无识别内容的图章可能需要逐页勾选。已经印入扫描图像像素、或与正文混为同一对象的水印，不能作为独立对象完整擦除；此功能不含图像修补，也不保证自动识别所有水印。

**证书数字签名：** 使用 Windows 个人证书库中带私钥的证书，或读取带密码的 PFX/P12。PFX 使用临时密钥，不安装证书、不持久保存私钥。生成独立副本，以 SHA-256 detached CMS 签名，保留已有表单字段。证书审批签名本身不可见，如需手写签名外观请先放置再签署。

验证分别显示签名字节完整性、是否覆盖当前文件及 Windows 离线证书链信任。自签名证书可有完整性但不受信任；签名后追加数据会提示存在未验证的后续内容。签名文档以只读方式打开，另存为保留原字节。

当前范围：128 MiB 以内、未签名且允许编辑的 PDF，暂不支持加密/XFA 文档签名及追加第二个签名。验证支持 detached CMS 和 CAdES detached 的基本完整性，不验证可信时间戳、吊销、DocMDP 权限及后续版本，不提供 PAdES/LTV 完整合规、云签署或法律身份担保。无法支持的签名明确报告，不当作有效。证书查看使用系统窗口。

## 语言和快捷键

菜单 > Language 可即时切换 English / 简体中文，英文第一、中文第二，保留文档、修改及阅读状态；每个独立窗口默认英文。内置帮助英文第一、中文第二，F1 打开英文。系统文件、证书及驱动窗口跟随 Windows 显示语言。

| 功能 | 快捷键 |
| --- | --- |
| 打开 / 保存 / 另存为 | Ctrl+O / Ctrl+S / Ctrl+Shift+S |
| 适页 / 适宽 / 实际大小 | Ctrl+1 / Ctrl+2 / Ctrl+0 |
| 自适应单页 / 双页 | Ctrl+6 / Ctrl+7 |
| 书籍 / 多页网格 | Ctrl+8 / Ctrl+9 |
| 选择 / 抓手 / 临时平移 | V / H / 按住空格 |
| 高亮所选文字 | Ctrl+Alt+H |
| 表单工具 | Ctrl+Shift+F |
| 页面管理 / 打印 | Ctrl+Shift+P / Ctrl+P |
| 撤销 / 重做 | Ctrl+Z / Ctrl+Y |
| 阅读模式 / 全屏 / 幻灯片 | Ctrl+H / F11 / Ctrl+L |
| 退出模式或工具 / 取消标签拖动 | Esc |
| 展开菜单 / 侧栏 | F10 / F12（兼容 F9） |

## 便携运行、体积与限制

单 EXE 使用系统 LZMS 压缩，运行时在 EXE 旁建立隐藏 .MiniPDF-runtime-* 文件夹并将 TEMP/TMP 指向其中，正常退出清理，异常退出由下次启动清理；保护其他活动实例及用户自行放入的文件。后续打开直接转交现有窗口，无需再次解包；后台工作进程复用当前内核文件，空闲一段时间或退出时释放。程序目录必须可写，自己的文档请保存到运行缓存目录之外。

源码保持可读，删空格不会缩小编译结果；发行包不包含测试工具、Python、调试符号或编译缓存。

这是预览版，支持局部同样式横排文字的分行和重排；主动换字体可能改变字宽，不提供 Word 式整篇排版。竖排、复杂文字整形、ActualText 替代文本、嵌套 Form 和轮廓文字仍有编辑限制。暂不提供 OCR 引擎、动态 XFA、表单脚本计算/动作/提交、永久抹除、测量、批注回复、Adobe 云工作流或新建链接。大文档及多标签可能超过图像缓存和历史记录的目标内存。

已在 Windows 10 家庭中文版 x64 19045 测试；Windows 11 使用相同 API，仍需独立实机验证；没有 x86/ARM64 发行版。

## 构建与验证

使用系统 .NET Framework C# 编译器，无需另装 SDK：

~~~powershell
powershell -ExecutionPolicy Bypass -File .\源码\build.ps1
~~~

首次构建下载固定 PDFium 158.0.8111.0 x64 并检查 SHA-256。下载、编译和测试均位于项目 work 目录，输出根目录 Mini PDF.exe。

完整测试先按 [兼容性报告](Compatibility.md) 下载固定版本公开样本。开发依赖见 requirements-dev.txt，另需 OpenSSL；均不随应用分发：

~~~powershell
python .\源码\verify_pdf.py fixtures .\work\tests
python .\源码\verify_features.py fixtures .\work\tests
python .\源码\verify_fixes.py fixtures .\work\tests
python .\源码\selection_fixtures.py .\work\tests .\work\compatibility
python .\源码\verify_text_edit.py fixtures .\work\tests
python .\源码\verify_office_forms.py fixtures .\work\tests
powershell -ExecutionPolicy Bypass -File .\源码\build.ps1 -Test
python .\源码\verify_pdf.py verify .\work\tests
python .\源码\verify_features.py verify .\work\tests
python .\源码\verify_fixes.py verify .\work\tests
python .\源码\verify_merge.py verify .\work\tests
python .\源码\verify_selection.py .\work\tests
python .\源码\verify_compatibility.py .\work\tests
python .\源码\verify_text_edit.py verify .\work\tests
python .\源码\verify_office_forms.py verify .\work\tests
powershell -ExecutionPolicy Bypass -File .\源码\test-launcher.ps1
~~~

没有外部样本时，程序测试明确跳过相应部分。测试包括原生窗口、真实鼠标/按键消息、保存重读、OCR 图像保留、页面顺序与目标、打印矢量和几何、表单外观、证书完整性及篡改检测、最终 EXE 独立启动和清理。打印使用预览控制器，未发出实体打印任务；具体数量与构建校验见测试记录。通过测试不等于所有 PDF 和驱动都没有问题。

## 来源与许可

应用和启动器采用 MIT，PDFium 及其依赖保留 third-party-licenses 中的许可证，已内置于帮助。这些是开源归属说明，不是激活或付费许可证，重新分发需保留。

阅读界面及标签交互参考 [SumatraPDF](https://github.com/sumatrapdfreader/sumatrapdf)，功能参考 [PDF Looker Pro](https://github.com/dongfangxy/pdf-looker-pro) 和 Adobe 的打印/页面操作。应用代码独立实现，没有链接 SumatraPDF、MuPDF、Electron 或 Adobe SDK；MuPDF 仅用于开发中的独立结果验证。

公开兼容性测试的范围与剩余内核异常，见 [兼容性报告](Compatibility.md)。已验证的图层默认、视图及打印状态会保留，但任意命名的备用配置并非全部保留。向已加密目标导入带图层的页面会取消并回滚，以保留目标加密；加密源合并到新建未加密文件可用。仍有 3 份原生合并比较差异待处理。
