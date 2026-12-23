# Mini PDF v0.12.9

[English](CHANGELOG.md) · **简体中文** · [项目首页](README.zh-CN.md)

适用于 Windows 10 和 11 的 x64 便携版。可直接运行 EXE，也可下载 ZIP 后解压使用。两种下载方式提供相同的标准版。

## 阅读和编辑

- 滚动、缩放或用抓手拖动时，先显示同一页对应位置的预览，清晰图块就绪后局部更新。向前、向后翻阅都会提前准备邻页。
- 外部程序重新生成 PDF 后，保留页码和缩放比例。存在未保存的编辑或待应用的涂黑标记时，暂停自动刷新。
- 跨页选字和高亮，修改支持编辑的段落，合并扫描件，填写或设计表单。
- 导出 Word 或 Excel。按需加载 [Mini-AI 功能包](https://github.com/dmz1207/Mini-AI)，即可离线识别文字、翻译和截取公式。

## 下载与校验

以下校验值对应[发布页](https://github.com/dmz1207/Mini-PDF/releases/tag/v0.12.9)的下载文件。请按文件名选择对应的校验值。

| 文件 | SHA-256 |
| --- | --- |
| [Mini-PDF.exe](https://github.com/dmz1207/Mini-PDF/releases/download/v0.12.9/Mini-PDF.exe) | `db55281ce72bbd56893da684438a86fedf248c9aed63e43572dbdeca54fa5c36` |
| [Mini-PDF.zip](https://github.com/dmz1207/Mini-PDF/releases/download/v0.12.9/Mini-PDF.zip) | `7544a88df37f205097a8a99023d4d1fc1286fdc85acfd73aebed700a7bf5f60b` |

发布页附有 65 项缩放与滚动检查、30 项渲染检查的结果，覆盖高倍放大、快速滚动、页面旋转和后台进程恢复。首次跳转到未缓存的页面仍可能需要等待。已知限制见[兼容性报告](源码/Compatibility.md)。
