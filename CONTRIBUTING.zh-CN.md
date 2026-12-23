# 参与 Mini PDF 开发

[English](CONTRIBUTING.md) · **简体中文** · [项目首页](README.zh-CN.md)

## 反馈问题

[提交问题](https://github.com/dmz1207/Mini-PDF/issues/new/choose)时，请提供 Mini PDF 版本、Windows 版本、显示缩放比例、复现步骤、预期表现和实际结果。遇到渲染或编辑问题时，可附公开的 PDF 链接或能复现问题的精简样本。分享前请移除隐私信息。

## 本地构建

在 Windows x64 上进入仓库根目录，打开 PowerShell 并运行构建脚本。

~~~powershell
powershell -File .\源码\build.ps1
~~~

脚本使用 Windows 自带的 .NET Framework 编译器，下载指定的 PDFium 构建并校验 SHA-256。输出文件为仓库根目录的 `Mini PDF.exe`。测试准备和命令见[构建与测试](源码/CONTRIBUTING.zh-CN.md)。

## 提交修改

- 每次修改聚焦一个问题，优先使用 Windows 原生接口，保留原文件、文字和矢量内容。
- 先复现问题，补充小型回归测试，再用独立解析器或渲染器核对保存结果。
- 临时下载、生成的样本和测试输出放在 `work` 下。请勿提交私人 PDF、测试证书、公开样本库或解包后的运行文件。
- 修改测试基线前，请核对[已知兼容性问题](源码/Compatibility.md)。桌面交互和实体打印机仍需单独验证。
