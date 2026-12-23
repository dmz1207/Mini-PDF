# 构建与测试 Mini PDF

[English](CONTRIBUTING.md) · **简体中文** · [参与开发](../CONTRIBUTING.zh-CN.md)

## 在 Windows x64 上构建

以下命令均在仓库根目录运行。[构建脚本](build.ps1)使用 Windows 自带的 .NET Framework 编译器，下载指定的不含 V8 和 XFA 的 PDFium 构建，并在编译前完成校验。

~~~powershell
powershell -File .\源码\build.ps1
~~~

## 验证阅读器

开发测试使用 [requirements-dev.txt](requirements-dev.txt) 中的 Python 依赖，独立签名校验还需安装 OpenSSL。阅读器本身无需这些工具。

请先按[兼容性报告](Compatibility.md)准备指定的公开样本。程序会跳过缺失的外部样本，实际覆盖范围以测试日志为准。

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

桌面测试涵盖键鼠交互、保存重读、扫描图像、页面顺序、表单、打印布局、证书签名和启动器清理。打印测试采用预览方式，不向实体打印机发送任务。

相关修改会触发 Windows 自动测试，按文件内容匹配已审核的基线。遇到超时时，请先核对不同机器负载下的表现，再决定是否调整基线。
