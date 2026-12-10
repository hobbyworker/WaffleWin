<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — 最简单、最强大的窗口管理器</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/zh-hans/">网站</a> · <a href="https://hobbyworker.me/zh-hans/projects/waffle/">博客</a> · <a href="mailto:support@hobbyworker.me">联系</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <b>简体中文</b> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle 是一款用网格整理窗口的 Windows 托盘应用。通过托盘图标或快捷键调出网格并选择格子，最前面的窗口就会精确贴合该区域；常用的布局可以保存到一个快捷键上。

![用 Waffle 整理四个窗口——三个用网格面板，第四个拖动到屏幕角落](../.github/waffle-windows.gif)

本仓库的源代码采用 MIT 许可证。发布的应用中有几个部分不在这里：图标、设置窗口中的一页，以及安装程序和更新功能。

## 功能

- **网格面板**：行数和列数可设为 1 到 12，点击格子即可放置窗口。网格是该屏幕工作区域按比例缩小后的样子，所以你看到的格子就是窗口将要放置的位置
- **布局快捷键**：保存名称、网格区域和按键组合后，无需打开面板，窗口就会移到那个位置
- **屏幕循环**：再次按下同一个布局快捷键，窗口就会移到下一台显示器上的相同位置
- **角落**：把窗口拖动到屏幕角落并稍作停留，事先设定好的位置就会展开；在其中一个位置上松开，窗口就会贴合该区域
- **间距**：屏幕边缘间距和窗口间距可以分别开关
- **让面板保持打开**直到你关闭它，就能一个接一个地整理窗口，面板会跟随最前面的窗口
- **不透明度**：网格和网格之外的区域可分别设置
- **导出、导入和重置设置**（包括布局列表和快捷键）
- 托盘应用、登录时自动启动、浅色与深色模式、22 种语言

## macOS 与 Windows

Waffle 可在 macOS 和 Windows 上运行。同样的功能，针对各自的操作系统分别打造。

| 仓库 | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## 下载

可以从 [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) 获取，也可以从 [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest) 下载适合你电脑的安装程序（x64 · ARM64）。安装程序没有签名，因此首次打开时会出现“Windows 已保护你的电脑”窗口。点击*更多信息*，然后点击*仍要运行*。无需管理员权限，App 会自行更新。从 Microsoft Store 获取则不会出现这个窗口，更新由 Store 负责。

## 系统要求

- Windows 10（版本 2004）或更高版本，x64 和 ARM64
- 不会请求任何权限。在 Windows 上，移动其他应用的窗口不需要许可。但以管理员身份运行的应用，其窗口无法移动——Windows 会阻止以普通权限运行的应用操作这些窗口

## 构建

需要 Windows 和 .NET 10 SDK（`global.json`）。

```powershell
copy Brand.props.example Brand.props   # 其中写有应用名称 Waffle（BrandName）
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ARM64 同理。警告视为错误
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # Data、Presentation 也照此运行
```

首次构建前，请先复制示例文件。其中的应用名称（`BrandName`）是 Waffle——托盘图标的工具提示、窗口标题，以及 `%LOCALAPPDATA%` 下存放设置的文件夹，都使用这个名称。没有 `Brand.props` 时，库和测试照常构建，应用则会停下来要求提供名称。版权信息、网站地址和图标可以不填——留空时，“关于”中不显示版权信息和链接，图标则是 Windows 的默认图标。

## 结构

```
src/
├── Waffle/                应用 — 入口和组合根（CompositionRoot.cs）。没有任何东西依赖它
├── Waffle.Views/          WinUI 3 界面 — 托盘图标、网格面板、角落面板、设置。只知道 Presentation
├── Waffle.Presentation/   视图模型和界面绘制的值。只调用用例，不知道 UI 框架
├── Waffle.Domain/         规则和用例 — 网格计算、窗口放置、设置、布局列表 — 以及端口。不知道 Windows
├── Waffle.Data/           端口的实现 — 窗口、屏幕、全局快捷键、设置及其存储格式、登录时启动（Win32）
└── Waffle.Geometry/       各层之间传递的坐标值 — 点、尺寸、矩形
tests/                     各层的测试 — Domain、Data、Presentation，以及这些测试共用的端口假实现
```

依赖只从外向内——Data → Domain ← Presentation。各层是独立的项目，反向的引用无法通过构建；项目引用拦不住的界线（内层不直接使用文件、网络或时钟等）由禁用 API 分析器（BannedApiAnalyzers）在构建时拦下——清单在 `src/BannedSymbols.*.txt`。偏离规则之处连同原因逐条记录在 `architecture-exceptions.json` 中。哪个端口由哪个实现提供，只有 `src/Waffle/CompositionRoot.cs` 这一处知道。

以零警告为标准——警告视为错误（`TreatWarningsAsErrors`），格式由 `dotnet format` 检查。不会靠关闭警告的设置来绕过。

## 使用的库

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — 设置卡片
