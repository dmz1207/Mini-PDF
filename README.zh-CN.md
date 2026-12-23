# Mini PDF

[English](README.md) · **简体中文**

轻量的 Windows PDF 阅读器与编辑器。一个 EXE 就能读论文、批注改稿、整理页面、导出正文和表格。免安装，无需注册，离线可用。

**v0.12.9** · Windows 10 / 11 x64 · 3.37 MiB

[**下载 EXE**](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.exe) · [下载 ZIP](https://github.com/dmz1207/Mini-PDF/releases/latest/download/Mini-PDF.zip) · [版本说明](CHANGELOG.zh-CN.md)

## 快速上手

1. 把 `Mini-PDF.exe` 放在可写的文件夹里。如果下载的是 ZIP，先解压。
2. 双击运行，在 **菜单 → Language** 中选择 **简体中文**。拖入 PDF 或按 **Ctrl+O** 打开，多份文档可用标签切换。
3. 按 **Ctrl+F** 查看所有匹配项、页码和上下文。跨页拖选文字后，按 **Ctrl+Alt+H** 即可高亮。

## 常用功能

| 场景 | 可以做什么 |
| --- | --- |
| 阅读论文 | 切换连续、双页和书籍视图。外部程序重新生成 PDF 后，自动刷新并保留阅读位置。 |
| 编辑批注 | 高亮段落、添加备注。选中可编辑的文字后按 **F2** 原位修改，也可以在独立窗口预览和编辑。 |
| 整理页面 | 拖动排序、旋转、提取或复制页面。合并多份 PDF 和图片，按奇偶页交错排列扫描件。 |
| 导出文档 | 转 Word 时可保留原版式，也可生成便于修改的连续正文。对齐的表格可导出到 Excel。 |
| 处理表单 | 创建和填写常用表单字段，导入导出 XFDF 数据，添加水印和签名。 |
| 打印 | 预览小册子、海报和多页合一的排版效果。 |

**需要脱敏时**，用“涂黑”标记区域，再按 **Ctrl+Shift+R** 应用永久涂黑并另存副本。普通实心矩形可以移除。分享前请检查导出的副本。

## 可选的离线 OCR 与翻译

将 [MiniAI-Portable.exe](https://github.com/dmz1207/Mini-AI/releases/latest/download/MiniAI-Portable.exe) 放在阅读器旁边，即可启用 OCR、划词翻译和公式识别。模型由独立的 [Mini-AI 功能包](https://github.com/dmz1207/Mini-AI) 提供。

- 按 **Alt+Shift+O** 框选正文或公式，核对后复制为文字、LaTeX 或 MathML。
- 按 **Alt+S** 框选屏幕区域翻译。扫描页还可以通过 OCR 添加可搜索的文字层。
- 导出 Word 时可保留公式图片，或尝试转换成可编辑公式。连续正文模式还可直接输出 TeX 文本。

遇到复杂公式或分栏排版，请核对符号、上下标和阅读顺序。

## 使用与开发

[使用指南与快捷键](源码/README.zh-CN.md) · [构建与贡献](CONTRIBUTING.zh-CN.md) · [兼容性报告](源码/Compatibility.md) · [反馈问题](https://github.com/dmz1207/Mini-PDF/issues/new/choose)

Mini PDF 主程序和启动器采用 [MIT 许可证](LICENSE)。[PDFium](https://pdfium.googlesource.com/pdfium/) 及其依赖遵循[各自的许可条款](源码/third-party-licenses)。
