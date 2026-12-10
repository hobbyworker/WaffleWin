<p align="center"><img src=".github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — the easiest, most powerful window manager</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/">Website</a> · <a href="https://hobbyworker.me/en/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contact</a></p>

<p align="center"><b>English</b> · <a href="docs/README.ko.md">한국어</a> · <a href="docs/README.ar.md">العربية</a> · <a href="docs/README.de.md">Deutsch</a> · <a href="docs/README.es.md">Español</a> · <a href="docs/README.es-419.md">Español (Latinoamérica)</a> · <a href="docs/README.fr.md">Français</a> · <a href="docs/README.hi.md">हिन्दी</a> · <a href="docs/README.id.md">Bahasa Indonesia</a> · <a href="docs/README.it.md">Italiano</a> · <a href="docs/README.ja.md">日本語</a> · <a href="docs/README.nl.md">Nederlands</a> · <a href="docs/README.pl.md">Polski</a> · <a href="docs/README.pt-BR.md">Português (Brasil)</a> · <a href="docs/README.pt-PT.md">Português (Portugal)</a> · <a href="docs/README.ru.md">Русский</a> · <a href="docs/README.sv.md">Svenska</a> · <a href="docs/README.th.md">ไทย</a> · <a href="docs/README.tr.md">Türkçe</a> · <a href="docs/README.vi.md">Tiếng Việt</a> · <a href="docs/README.zh-Hans.md">简体中文</a> · <a href="docs/README.zh-Hant.md">繁體中文</a></p>

Waffle is a Windows tray app that arranges windows on a grid. Bring up the grid from
the tray icon or a shortcut, pick the cells, and the front window lands exactly there.
Layouts you use often go behind a shortcut of their own.

![Waffle arranging four windows — three with the grid panel, the fourth by dragging it to a corner of the screen](.github/waffle-windows.gif)

The source in this repository is MIT licensed. A few parts of the shipped app are
not in it — its icons, one pane of the Settings window, and its installer and
updates.

## Features

- **Grid panel** — 1 to 12 columns and rows; click a cell to place the window.
  The grid is that screen's work area drawn to scale, so the cells you see are
  the spots a window will land on
- **Layout shortcuts** — save a name, a grid area and a key combination, and the
  window goes there without the panel appearing
- **Screen cycling** — press the same layout shortcut again and the window moves
  to the same spot on the next display
- **Corners** — drag a window to a corner of the screen and pause there, and the
  places you set for that corner fan out; drop the window on one and it fits that area
- **Margins** — screen edges and the gaps between windows, switched on separately
- **Keep the panel open** and fit one window after another; the panel follows the
  front window
- **Opacity** — the grid and everything around it, set apart
- **Export, import and reset settings**, layouts and their shortcuts included
- Tray app, launch at login, light and dark, 22 languages

## macOS and Windows

Waffle runs on macOS and Windows. Each edition is built separately for its own system, with the same features.

| Repository | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Download

Get it from the [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3), or download the installer for your PC (x64 or ARM64) from [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). The installer isn’t signed, so the first time you open it, Windows says it protected your PC: choose *More info*, then *Run anyway*. No administrator rights are needed, and the app keeps itself up to date. Get it from the Microsoft Store instead and you won’t see that message; the Store updates it.

## Requirements

- Windows 10 (version 2004) or later, x64 and ARM64
- No permission to grant: Windows doesn't ask for one to move other apps' windows.
  The exception is windows of apps running as administrator — Windows keeps an app
  without those rights from touching them

## Building

You need Windows and the .NET 10 SDK (`global.json`).

```powershell
copy Brand.props.example Brand.props   # names the app Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # or ARM64. Warnings are errors
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # and the same for Data and Presentation
```

Before your first build, copy the example. It names the app Waffle (`BrandName`) —
the tray icon's tooltip, the windows' title and the name of the folder in
`%LOCALAPPDATA%` that keeps its settings. Without `Brand.props` the libraries and
tests build as they are, and the app stops and asks for a name. The
copyright line, the site address and the icon are optional: left empty, About has no
copyright line and no link, and the app gets Windows' generic icon.

## Structure

```
src/
├── Waffle/                the app — entry point and composition root (CompositionRoot.cs). Nothing depends on it
├── Waffle.Views/          WinUI 3 screens — tray icon, grid panel, corner palette, Settings. They know Presentation only
├── Waffle.Presentation/   view models and the values the screens draw. Use cases only, no UI framework
├── Waffle.Domain/         the rules and use cases — grid maths, placements, settings, the layout list — and the ports.
│                          Knows nothing of Windows
├── Waffle.Data/           the ports' implementations — windows, screens, global shortcuts, settings and how they are
│                          stored, launch at login (Win32)
└── Waffle.Geometry/       the coordinate values the layers pass around — points, sizes, rectangles
tests/                     each layer's tests — Domain, Data, Presentation — and the ports' fakes they share
```

Dependencies point inward only — Data → Domain ← Presentation. The layers are
projects, so a reference that points the wrong way doesn't build; the lines a project
reference can't hold (the inner layers don't touch files, the network or the clock
themselves, and so on) the banned-API analyzer (BannedApiAnalyzers) holds in the
build — the lists are `src/BannedSymbols.*.txt`. Each place the app departs from the
rules is listed with its reason in `architecture-exceptions.json`.
`src/Waffle/CompositionRoot.cs` is the one place that knows which implementation
stands behind which port.

Zero warnings is the bar: warnings are errors (`TreatWarningsAsErrors`) and
`dotnet format` checks the formatting. Warnings are fixed, not switched off.

## Built with

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — settings cards
