<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — de eenvoudigste en krachtigste vensterbeheerder</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <b>Nederlands</b> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle is een Windows-app in het systeemvak die vensters op een raster schikt. Via het pictogram in
het systeemvak of een sneltoets roep je het raster op; kies je vakjes, dan past het actieve venster
precies in dat gebied. Indelingen die je vaak gebruikt, sla je elk op onder een eigen sneltoets.

![Vier vensters geschikt met Waffle — drie met het rasterpaneel, het vierde door het naar een hoek van het scherm te slepen](../.github/waffle-windows.gif)

De broncode in deze repository valt onder de MIT-licentie. Een paar onderdelen van de uitgebrachte
app zitten er niet in — de pictogrammen, één paneel van het instellingenvenster, en het
installatieprogramma en de updates.

## Functies

- **Rasterpaneel** — 1 tot 12 kolommen en rijen; klik op een vakje om het venster daar te plaatsen.
  Het raster is het werkgebied van dat scherm, op schaal verkleind, dus de vakjes die je ziet zijn
  precies de plekken waar het venster terechtkomt
- **Indelingssneltoetsen** — sla een naam, een gebied op het raster en een toetscombinatie op, en
  het venster gaat zonder paneel naar die plek
- **Doorschakelen tussen schermen** — druk nogmaals op dezelfde indelingssneltoets en het venster
  springt naar dezelfde plek op het volgende scherm
- **Hoeken** — sleep een venster naar een hoek van het scherm en wacht even: de plekken die je hebt
  ingesteld, waaieren uit; laat het venster boven een ervan los en het vult dat gebied
- **Marges** — langs de schermranden en tussen vensters, elk apart aan en uit te zetten
- **Houd het paneel open** tot je het sluit en plaats het ene venster na het andere; het paneel
  volgt het actieve venster
- **Dekking** — apart in te stellen voor het raster en voor alles eromheen
- **Instellingen exporteren, importeren en herstellen**, inclusief indelingen en hun sneltoetsen
- App in het systeemvak, automatisch starten bij aanmelden, licht en donker, 21 talen

## Vereisten

- Windows 10 (versie 2004) of nieuwer, x64 en ARM64
- Waffle vraagt geen toestemming: Windows vereist die niet om vensters van andere apps te
  verplaatsen. Alleen vensters van apps die met beheerdersrechten worden uitgevoerd, kan Waffle niet
  verplaatsen — Windows voorkomt dat apps met gewone rechten eraan komen

## Bouwen

Je hebt Windows en de .NET 10 SDK (`global.json`) nodig.

```powershell
copy Brand.props.example Brand.props   # bevat de appnaam Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ook voor ARM64. Waarschuwingen zijn fouten
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # en net zo voor Data en Presentation
```

Kopieer vóór je eerste build het voorbeeldbestand. Het bevat de appnaam (`BrandName`) Waffle — die
naam verschijnt in de knopinfo van het pictogram in het systeemvak en in de venstertitels, en is de
naam van de map in `%LOCALAPPDATA%` waarin de instellingen staan. Zonder `Brand.props` worden de
bibliotheken en tests gewoon gebouwd, maar de app stopt en vraagt om een naam. De copyrightregel,
het websiteadres en het pictogram zijn optioneel: blijven ze leeg, dan ontbreken in ‘Over’ de
copyrightregel en de link, en krijgt de app het standaardpictogram van Windows.

## Structuur

```
src/
├── Waffle/                de app — startpunt en composition root (CompositionRoot.cs). Niets hangt hiervan af
├── Waffle.Views/          schermen in WinUI 3 — pictogram in het systeemvak, rasterpaneel, hoekpalet, instellingen.
│                          Ze kennen alleen Presentation
├── Waffle.Presentation/   viewmodellen en de waarden die de schermen tekenen. Alleen use cases, geen UI-framework
├── Waffle.Domain/         de regels en use cases — rasterberekening, plaatsing, instellingen, de lijst met
│                          indelingen — en de ports. Weet niets van Windows
├── Waffle.Data/           de implementaties van de ports — vensters, schermen, globale sneltoetsen, instellingen
│                          en hoe ze worden opgeslagen, starten bij aanmelden (Win32)
└── Waffle.Geometry/       de coördinaatwaarden die de lagen aan elkaar doorgeven — punten, groottes, rechthoeken
tests/                     de tests van elke laag — Domain, Data, Presentation — en de fakes van de ports die ze delen
```

Afhankelijkheden lopen alleen van buiten naar binnen — Data → Domain ← Presentation. De lagen zijn
projecten, dus een verwijzing die de verkeerde kant op wijst, laat de build mislukken. De grenzen
die een projectverwijzing niet kan bewaken (de binnenste lagen gebruiken zelf geen bestanden,
netwerk of klok, enzovoort), bewaakt de analyzer voor verboden API's (BannedApiAnalyzers) tijdens de
build — de lijsten staan in `src/BannedSymbols.*.txt`. Elke plek waar de app van de regels afwijkt,
staat met de reden erbij in `architecture-exceptions.json`. Alleen `src/Waffle/CompositionRoot.cs`
weet welke implementatie achter welke port staat.

De norm is nul waarschuwingen: waarschuwingen gelden als fouten (`TreatWarningsAsErrors`) en
`dotnet format` controleert de opmaak. Waarschuwingen worden niet omzeild met instellingen die ze
uitzetten.

## Gebruikte pakketten

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — instellingenkaarten
