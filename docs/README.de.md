<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — der einfachste und stärkste Fenstermanager</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/de/">Website</a> · <a href="https://hobbyworker.me/de/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Kontakt</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <b>Deutsch</b> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle ist eine Windows-App im Infobereich der Taskleiste, die Fenster in einem Raster anordnet.
Über das Symbol im Infobereich oder einen Kurzbefehl rufst du das Raster auf, und sobald du Felder
wählst, passt sich das aktive Fenster genau in diesen Bereich ein. Layouts, die du oft brauchst,
lassen sich jeweils unter einem eigenen Kurzbefehl speichern.

![Mit Waffle werden vier Fenster angeordnet – drei über das Raster-Panel, das vierte durch Ziehen in eine Bildschirmecke](../.github/waffle-windows.gif)

Der Quellcode in diesem Repository steht unter der MIT-Lizenz. Einige Teile der ausgelieferten App
sind darin nicht enthalten – die Symbole, ein Bereich des Einstellungsfensters sowie das
Installationsprogramm und die Updates.

## Funktionen

- **Raster-Panel** – 1 bis 12 Spalten und Zeilen; ein Klick auf ein Feld setzt das Fenster dorthin.
  Das Raster ist der Arbeitsbereich dieses Bildschirms, maßstabsgetreu verkleinert – die Felder, die
  du siehst, sind genau die Plätze, an denen das Fenster landet
- **Layout-Kurzbefehle** – hast du einen Namen, einen Rasterbereich und eine Tastenkombination
  gespeichert, geht das Fenster ohne Panel direkt an diese Stelle
- **Bildschirmwechsel** – drückst du denselben Layout-Kurzbefehl erneut, springt das Fenster an
  dieselbe Stelle auf dem nächsten Bildschirm
- **Ecken** – ziehst du ein Fenster in eine Bildschirmecke und hältst kurz inne, fächern sich die
  festgelegten Plätze auf; lässt du das Fenster über einem davon los, füllt es diesen Bereich
- **Abstände** – zu den Bildschirmrändern und zwischen den Fenstern, getrennt ein- und ausschaltbar
- **Panel geöffnet lassen**, bis du es schließt, und ein Fenster nach dem anderen einpassen; das
  Panel folgt dem aktiven Fenster
- **Deckkraft** – für das Raster und alles darum herum getrennt einstellbar
- **Einstellungen exportieren, importieren und zurücksetzen**, samt Layouts und ihren Kurzbefehlen
- App im Infobereich, automatischer Start bei der Anmeldung, hell und dunkel, 22 Sprachen

## macOS und Windows

Waffle läuft unter macOS und Windows. Jede Ausgabe ist eigens für ihr System gebaut – mit denselben Funktionen.

| Repository | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Download

Hol sie dir im [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) oder lade das Installationsprogramm für deinen PC (x64 oder ARM64) unter [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest) herunter. Das Installationsprogramm ist nicht signiert, daher zeigt Windows beim ersten Öffnen „Der Computer wurde durch Windows geschützt“: Wähle *Weitere Informationen* und dann *Trotzdem ausführen*. Administratorrechte sind nicht nötig, und die App hält sich selbst aktuell. Lädst du sie stattdessen aus dem Microsoft Store, erscheint diese Meldung nicht; aktualisiert wird sie dann über den Store.

## Voraussetzungen

- Windows 10 (Version 2004) oder neuer, x64 und ARM64
- Waffle fragt nach keiner Berechtigung: Windows verlangt keine Erlaubnis, um die Fenster anderer
  Apps zu bewegen. Nur die Fenster von Apps, die mit Administratorrechten ausgeführt werden, lassen
  sich nicht bewegen – Windows hindert Apps mit normalen Rechten daran, sie anzutasten

## Bauen

Du brauchst Windows und das .NET 10 SDK (`global.json`).

```powershell
copy Brand.props.example Brand.props   # enthält den App-Namen Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ebenso für ARM64. Warnungen sind Fehler
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # für Data und Presentation genauso
```

Kopiere vor dem ersten Build die Beispieldatei. Sie enthält den App-Namen (`BrandName`) Waffle – er
erscheint in der QuickInfo des Symbols im Infobereich und in den Fenstertiteln, und er ist der Name
des Ordners unter `%LOCALAPPDATA%`, in dem die Einstellungen liegen. Ohne `Brand.props` werden die
Bibliotheken und Tests wie gewohnt gebaut, nur die App bricht ab und verlangt einen Namen.
Copyright-Zeile, Website-Adresse und Symbol sind optional: Bleiben sie leer, fehlen unter „Über“ die
Copyright-Zeile und der Link, und die App erhält das Standardsymbol von Windows.

## Aufbau

```
src/
├── Waffle/                die App – Einstiegspunkt und Composition Root (CompositionRoot.cs). Nichts hängt davon ab
├── Waffle.Views/          Oberflächen in WinUI 3 – Symbol im Infobereich, Raster-Panel, Eckpalette, Einstellungen.
│                          Sie kennen nur Presentation
├── Waffle.Presentation/   View-Models und die Werte, die die Oberflächen zeichnen. Nur Use Cases, kein UI-Framework
├── Waffle.Domain/         Regeln und Use Cases – Rasterberechnung, Platzierung, Einstellungen, Layoutliste – und die
│                          Ports. Weiß nichts von Windows
├── Waffle.Data/           Implementierungen der Ports – Fenster, Bildschirme, globale Kurzbefehle, Einstellungen und
│                          ihr Speicherformat, Start bei der Anmeldung (Win32)
└── Waffle.Geometry/       die Koordinatenwerte, die die Schichten austauschen – Punkte, Größen, Rechtecke
tests/                     Tests jeder Schicht – Domain, Data, Presentation – und die Port-Fakes, die sie gemeinsam nutzen
```

Abhängigkeiten zeigen nur von außen nach innen – Data → Domain ← Presentation. Weil die Schichten
Projekte sind, lässt sich ein Verweis in die falsche Richtung nicht bauen. Die Grenzen, die ein
Projektverweis nicht absichern kann (die inneren Schichten greifen nicht selbst auf Dateien,
Netzwerk oder Uhr zu und so weiter), sichert der Analyzer für verbotene APIs (BannedApiAnalyzers) im
Build ab – die Listen stehen in `src/BannedSymbols.*.txt`. Jede Stelle, an der die App von den
Regeln abweicht, ist mit Begründung in `architecture-exceptions.json` aufgeführt. Nur
`src/Waffle/CompositionRoot.cs` weiß, welche Implementierung hinter welchem Port steht.

Maßstab sind null Warnungen: Warnungen gelten als Fehler (`TreatWarningsAsErrors`), und die
Formatierung prüft `dotnet format`. Warnungen werden nicht durch Einstellungen umgangen, die sie
abschalten.

## Verwendete Pakete

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) – WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) – Einstellungskarten
