<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — den enklaste och kraftfullaste fönsterhanteraren</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/sv/">Webbplats</a> · <a href="https://hobbyworker.me/en/projects/waffle/">Blogg</a> · <a href="mailto:support@hobbyworker.me">Kontakt</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <b>Svenska</b> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle är en Windows-app i systemfältet som ordnar fönster i ett rutnät. Via ikonen i
systemfältet eller ett kortkommando tar du fram rutnätet, och när du väljer rutor passar det
främre fönstret in exakt i det området. Layouter som du använder ofta kan du spara, var och en under
ett eget kortkommando.

![Fyra fönster ordnas med Waffle – tre med rutnätspanelen, det fjärde genom att dras till ett hörn av skärmen](../.github/waffle-windows.gif)

Källkoden i det här arkivet är MIT-licensierad. Några delar av den distribuerade appen finns inte
med här – ikonerna, en panel i inställningsfönstret samt installationsprogrammet och
uppdateringarna.

## Funktioner

- **Rutnätspanel** – 1 till 12 kolumner och rader; klicka på en ruta för att placera fönstret där.
  Rutnätet är skärmens arbetsyta återgiven i skala, så rutorna du ser är exakt de platser där
  fönstret hamnar
- **Layoutkortkommandon** – spara ett namn, ett rutnätsområde och en tangentkombination, så flyttas
  fönstret dit utan att panelen visas
- **Skärmväxling** – tryck på samma layoutkortkommando igen, så hoppar fönstret till samma plats på
  nästa bildskärm
- **Hörn** – dra ett fönster till ett hörn av skärmen och stanna en kort stund, så visas de platser
  du har ställt in; släpp det över en av dem, så fyller fönstret det området
- **Marginaler** – vid skärmkanterna och mellan fönstren; båda slås på och av var för sig
- **Håll panelen öppen** tills du stänger den och passa in ett fönster i taget; panelen följer det
  främre fönstret
- **Opacitet** – ställs in separat för rutnätet och för allt runt omkring
- **Exportera, importera och återställ inställningar**, layouter och deras kortkommandon inräknade
- App i systemfältet, start vid inloggning, ljust och mörkt, 22 språk

## macOS och Windows

Waffle finns för macOS och Windows. Varje utgåva är byggd separat för sitt system, med samma funktioner.

| Repo | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Hämta

Hämta appen från [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) eller ladda ned installationsprogrammet för din dator (x64 eller ARM64) från [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). Installationsprogrammet är inte signerat, så första gången du öppnar det visar Windows ”Windows har skyddat datorn”: välj *Mer information* och sedan *Kör ändå*. Ingen administratörsbehörighet behövs, och appen uppdaterar sig själv. Hämtar du den i stället från Microsoft Store visas inte meddelandet, och då uppdateras appen av Store.

## Krav

- Windows 10 (version 2004) eller senare, x64 och ARM64
- Waffle ber inte om någon behörighet: Windows kräver inget tillstånd för att flytta andra appars
  fönster. Det enda Waffle inte kan flytta är fönster från appar som körs med
  administratörsbehörighet, eftersom Windows hindrar appar med vanlig behörighet från att röra dem

## Bygga

Du behöver Windows och .NET 10 SDK (`global.json`).

```powershell
copy Brand.props.example Brand.props   # innehåller appnamnet Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # likaså för ARM64. Varningar är fel
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # och på samma sätt för Data och Presentation
```

Kopiera exempelfilen innan du bygger första gången. Den innehåller appnamnet (`BrandName`) Waffle –
namnet visas i knappbeskrivningen för ikonen i systemfältet och i fönstertitlarna, och det är
namnet på mappen i `%LOCALAPPDATA%` där inställningarna sparas. Utan `Brand.props` byggs biblioteken
och testerna som vanligt, men appen stannar och ber om ett namn. Copyrightraden, webbplatsadressen
och ikonen är valfria: lämnas de tomma saknas copyrightraden och länken under ”Om”, och appen får
Windows standardikon.

## Struktur

```
src/
├── Waffle/                appen – startpunkt och composition root (CompositionRoot.cs). Inget är beroende av den
├── Waffle.Views/          vyer i WinUI 3 – ikonen i systemfältet, rutnätspanelen, hörnpaletten, inställningarna.
│                          De känner bara till Presentation
├── Waffle.Presentation/   vymodeller och värdena som vyerna ritar. Bara användningsfall, inget UI-ramverk
├── Waffle.Domain/         reglerna och användningsfallen – rutnätsberäkning, placering, inställningar, layoutlistan –
│                          och portarna. Vet ingenting om Windows
├── Waffle.Data/           portarnas implementationer – fönster, skärmar, globala kortkommandon, inställningar och
│                          hur de lagras, start vid inloggning (Win32)
└── Waffle.Geometry/       koordinatvärdena som lagren skickar mellan sig – punkter, storlekar, rektanglar
tests/                     varje lagers tester – Domain, Data, Presentation – och portarnas låtsasversioner som de delar
```

Beroenden går bara utifrån och in – Data → Domain ← Presentation. Lagren är projekt, så en referens
som pekar åt fel håll går inte att bygga. Gränserna som en projektreferens inte kan upprätthålla (de
inre lagren rör inte själva filer, nätverk eller klocka och så vidare) upprätthålls i bygget av
analysatorn för förbjudna API:er (BannedApiAnalyzers) – listorna finns i `src/BannedSymbols.*.txt`.
Varje ställe där appen avviker från reglerna står med sitt skäl i `architecture-exceptions.json`.
Bara `src/Waffle/CompositionRoot.cs` vet vilken implementation som står bakom vilken port.

Ribban är noll varningar: varningar behandlas som fel (`TreatWarningsAsErrors`) och `dotnet format`
kontrollerar formateringen. Varningar kringgås inte med inställningar som stänger av dem.

## Paket som används

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) – WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) – inställningskort
