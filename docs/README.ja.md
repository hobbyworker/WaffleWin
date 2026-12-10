<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — いちばん簡単で強力なウインドウマネージャ</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/ja/">ウェブサイト</a> · <a href="https://hobbyworker.me/ja/projects/waffle/">ブログ</a> · <a href="mailto:support@hobbyworker.me">お問い合わせ</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <b>日本語</b> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffleは、グリッドでウインドウを整理するWindowsのシステムトレイ常駐アプリです。トレイアイコンかショートカットでグリッドを表示してマスを選ぶと、最前面のウインドウがその範囲にぴったり収まります。よく使うレイアウトは、ショートカット1つに登録しておけます。

![Waffleで4つのウインドウを整理する様子 — 3つはグリッドパネルで、4つ目は画面の隅へドラッグして](../.github/waffle-windows.gif)

このリポジトリのソースはMITライセンスです。配布しているアプリの一部（アイコン、設定ウインドウのページの1つ、インストーラーとアップデート機能）は、ここには含まれていません。

## 機能

- **グリッドパネル**：列と行を1〜12の範囲で決め、マスをクリックしてウインドウを配置します。グリッドはその画面の作業領域をそのまま縮小して描いたものなので、見えているマスがウインドウの置かれる位置になります
- **レイアウトショートカット**：名前・グリッドの範囲・キーの組み合わせを保存しておくと、パネルを出さずにウインドウがその位置へ移動します
- **画面の循環**：同じレイアウトショートカットをもう一度押すと、ウインドウが次のディスプレイの同じ位置へ移ります
- **コーナー**：ウインドウをドラッグして画面の隅で少し止めると、設定しておいた場所が並んで表示されます。そのどれかの上で放すと、ウインドウがその範囲に収まります
- **余白**：画面の端の余白とウインドウ同士の間隔を、それぞれオン/オフできます
- **閉じるまでパネルを開いたままにする**と、ウインドウを1つずつ順に合わせられます。パネルは最前面のウインドウについていきます
- **不透明度**：グリッドとその外側を別々に設定できます
- **設定の書き出し・読み込み・リセット**（レイアウトの一覧とショートカットを含む）
- システムトレイ常駐アプリ、ログイン時の自動起動、ライト/ダークモード、22言語

## macOSとWindows

WaffleはmacOSとWindowsで動きます。同じ機能を、それぞれのOSに合わせて別々に作っています。

| リポジトリ | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## ダウンロード

[Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3)で入手するか、[Releases](https://github.com/hobbyworker/WaffleWin/releases/latest)からお使いのPCに合ったインストーラー（x64・ARM64）をダウンロードします。インストーラーには署名がないため、初めて開くときに「Windows によって PC が保護されました」が表示されます。*詳細情報*をクリックしてから、*実行*をクリックしてください。管理者権限は必要なく、アップデートはアプリが自動で行います。Microsoft Storeで入手すればこの画面は表示されず、アップデートはStoreが行います。

## 動作環境

- Windows 10（バージョン2004）以降、x64・ARM64
- 権限を求めることはありません。Windowsは、ほかのアプリのウインドウを動かすことに許可を必要としません。ただし、管理者として実行されているアプリのウインドウは動かせません — 通常の権限で実行されているアプリがそのウインドウに触れないよう、Windowsが防いでいます

## ビルド

Windowsと.NET 10 SDK（`global.json`）が必要です。

```powershell
copy Brand.props.example Brand.props   # アプリ名Waffle（BrandName）が入っている
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ARM64も同様。警告はエラー
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # Data・Presentationも同じ形で
```

初めてビルドする前に、サンプルファイルをコピーしてください。アプリ名（`BrandName`）としてWaffleが入っています — この名前は、トレイアイコンのツールヒントとウインドウのタイトル、そして設定を保存する`%LOCALAPPDATA%`下のフォルダーの名前に使われます。`Brand.props`がない場合、ライブラリとテストはそのままビルドできますが、アプリは名前を求めて停止します。著作権表示・サイトのアドレス・アイコンはなくてもかまいません — 空のままにすると「情報」に著作権表示とリンクが表示されず、アイコンはWindowsの既定のアイコンになります。

## 構成

```
src/
├── Waffle/                アプリ — エントリポイントとコンポジションルート（CompositionRoot.cs）。これに依存するものはない
├── Waffle.Views/          WinUI 3の画面 — トレイアイコン・グリッドパネル・コーナーパレット・設定。Presentationだけを知っている
├── Waffle.Presentation/   ビューモデルと画面が描く値。ユースケースだけを呼び、UIフレームワークを知らない
├── Waffle.Domain/         規則とユースケース — グリッドの計算・配置・設定・レイアウトの一覧 — とポート。Windowsを知らない
├── Waffle.Data/           ポートの実装 — ウインドウ・画面・グローバルショートカット・設定とその保存形式・ログイン時の起動（Win32）
└── Waffle.Geometry/       レイヤー間で受け渡す座標の値 — 点・サイズ・矩形
tests/                     レイヤーごとのテスト — Domain・Data・Presentation、そしてそれらのテストが共有するポートのフェイク
```

依存関係は外側から内側へだけ向かいます — Data → Domain ← Presentation。レイヤーがプロジェクトに分かれているので、逆向きの参照はビルドできません。プロジェクト参照では防げない境界（内側のレイヤーはファイル・ネットワーク・時計を直接使わない、など）は、禁止APIアナライザー（BannedApiAnalyzers）がビルド時に防ぎます。一覧は`src/BannedSymbols.*.txt`です。規則から外れている箇所は、理由とともに`architecture-exceptions.json`に1つずつ記載しています。どのポートの背後にどの実装があるかを知っているのは、`src/Waffle/CompositionRoot.cs`の1か所だけです。

警告ゼロが基準です。警告はエラーとして扱い（`TreatWarningsAsErrors`）、書式は`dotnet format`が検査します。警告を無効にする設定で回避することはありません。

## 使用ライブラリ

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — 設定カード
