<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — 最簡單、最強大的視窗管理器</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/zh-hant/">網站</a> · <a href="https://hobbyworker.me/zh-hant/projects/waffle/">部落格</a> · <a href="mailto:support@hobbyworker.me">聯絡</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <b>繁體中文</b></p>

Waffle 是一款用網格整理視窗的 Windows 系統匣 App。透過系統匣圖示或快速鍵叫出網格並選擇格子，最前方的視窗就會精準地放進那個範圍；常用的佈局可以儲存到一個快速鍵上。

![用 Waffle 整理四個視窗——三個用網格面板，第四個拖曳到螢幕角落](../.github/waffle-windows.gif)

本儲存庫的原始碼採用 MIT 授權。發佈的 App 有幾個部分不在這裡：圖示、設定視窗中的一頁，以及安裝程式和更新功能。

## 功能

- **網格面板**：欄數和列數可設為 1 到 12，按一下格子即可放置視窗。網格是該螢幕工作區域按比例縮小後的樣子，所以你看到的格子就是視窗會放置的位置
- **佈局快速鍵**：儲存名稱、網格範圍和按鍵組合後，不必打開面板，視窗就會移到那個位置
- **螢幕循環**：再按一次同一個佈局快速鍵，視窗就會移到下一台顯示器上的相同位置
- **角落**：把視窗拖曳到螢幕角落並稍作停留，事先設定好的位置就會展開；在其中一個位置上放開，視窗就會貼齊該範圍
- **間距**：螢幕邊緣間距和視窗間距可以分別開關
- **讓面板保持開啟**直到你關閉它，就能一個接一個地整理視窗，面板會跟著最前方的視窗
- **不透明度**：網格和網格以外的區域可分別設定
- **輸出、輸入和重置設定**（包括佈局列表和快速鍵）
- 系統匣 App、登入時自動啟動、淺色與深色模式、22 種語言

## macOS 與 Windows

Waffle 可在 macOS 和 Windows 上執行。同樣的功能，針對各自的作業系統分別打造。

| 儲存庫 | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## 下載

可以從 [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) 取得，也可以從 [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest) 下載適合您電腦的安裝程式（x64 · ARM64）。安裝程式沒有簽署，因此第一次打開時會出現「Windows 已保護您的電腦」視窗。按一下*其他資訊*，然後按一下*仍要執行*。不需要系統管理員權限，App 會自行更新。從 Microsoft Store 取得的話，就不會出現這個視窗，更新由 Store 負責。

## 系統需求

- Windows 10（版本 2004）或以上版本，x64 和 ARM64
- 不會要求任何權限。在 Windows 上，移動其他 App 的視窗不需要許可。但以系統管理員身分執行的 App，其視窗無法移動——Windows 會阻止以一般權限執行的 App 操作這些視窗

## 建置

需要 Windows 和 .NET 10 SDK（`global.json`）。

```powershell
copy Brand.props.example Brand.props   # 其中寫有 App 名稱 Waffle（BrandName）
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ARM64 亦同。警告視為錯誤
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # Data、Presentation 也照此執行
```

第一次建置前，請先複製範例檔案。其中的 App 名稱（`BrandName`）是 Waffle——系統匣圖示的工具提示、視窗標題，以及 `%LOCALAPPDATA%` 下存放設定的資料夾，都會使用這個名稱。沒有 `Brand.props` 時，函式庫和測試照常建置，App 則會停下來要求提供名稱。版權資訊、網站位址和圖示可以不填——留空時，「關於」中不會顯示版權資訊和連結，圖示則是 Windows 的預設圖示。

## 架構

```
src/
├── Waffle/                App — 進入點和組合根（CompositionRoot.cs）。沒有任何東西依賴它
├── Waffle.Views/          WinUI 3 畫面 — 系統匣圖示、網格面板、角落面板、設定。只知道 Presentation
├── Waffle.Presentation/   視圖模型和畫面繪製的值。只呼叫使用案例，不知道 UI 框架
├── Waffle.Domain/         規則和使用案例 — 網格計算、視窗放置、設定、佈局列表 — 以及 Port。不知道 Windows
├── Waffle.Data/           Port 的實作 — 視窗、螢幕、全域快速鍵、設定及其儲存格式、登入時啟動（Win32）
└── Waffle.Geometry/       各層之間傳遞的座標值 — 點、尺寸、矩形
tests/                     各層的測試 — Domain、Data、Presentation，以及這些測試共用的 Port 假實作
```

相依性只從外向內——Data → Domain ← Presentation。各層是獨立的專案，反向的參考無法通過建置；專案參考擋不住的界線（內層不直接使用檔案、網路或時鐘等）由禁用 API 分析器（BannedApiAnalyzers）在建置時擋下——清單在 `src/BannedSymbols.*.txt`。偏離規則之處連同原因逐條記錄在 `architecture-exceptions.json` 中。哪個 Port 由哪個實作提供，只有 `src/Waffle/CompositionRoot.cs` 這一處知道。

以零警告為標準——警告視為錯誤（`TreatWarningsAsErrors`），格式由 `dotnet format` 檢查。不會靠關閉警告的設定來繞過。

## 使用的函式庫

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — 設定卡片
