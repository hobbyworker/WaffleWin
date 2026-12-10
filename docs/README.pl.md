<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — najprostszy i najpotężniejszy menedżer okien</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/pl/">Strona</a> · <a href="https://hobbyworker.me/pl/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Kontakt</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <b>Polski</b> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle to aplikacja dla systemu Windows, która działa w zasobniku systemowym i układa okna według
siatki. Siatkę wywołuje się ikoną w zasobniku systemowym lub skrótem klawiszowym, a po wybraniu pól
aktywne okno dokładnie wypełnia ich obszar. Często używane układy można zapisać, każdy pod własnym
skrótem.

![Waffle układa cztery okna — trzy za pomocą panelu siatki, czwarte przez przeciągnięcie do rogu ekranu](../.github/waffle-windows.gif)

Kod źródłowy w tym repozytorium jest dostępny na licencji MIT. Kilku części rozpowszechnianej
aplikacji tu nie ma — ikon, jednej sekcji okna ustawień oraz instalatora i aktualizacji.

## Funkcje

- **Panel siatki** — od 1 do 12 kolumn i wierszy; kliknięcie pola umieszcza w nim okno. Siatka to
  obszar roboczy danego ekranu odwzorowany w skali, więc widoczne pola to dokładnie te miejsca, w
  których stanie okno
- **Skróty układów** — zapisz nazwę, obszar siatki i kombinację klawiszy, a okno trafi na to miejsce
  bez otwierania panelu
- **Przełączanie ekranów** — ponowne naciśnięcie tego samego skrótu układu przenosi okno w to samo
  miejsce na następnym monitorze
- **Narożniki** — przeciągnij okno do rogu ekranu i zatrzymaj się na chwilę, a rozwiną się ustawione
  wcześniej miejsca; upuść okno nad jednym z nich, a wypełni ono ten obszar
- **Marginesy** — przy krawędziach ekranu i między oknami, włączane i wyłączane osobno
- **Zostaw panel otwarty**, dopóki go nie zamkniesz, i dopasowuj okna jedno po drugim; panel podąża
  za aktywnym oknem
- **Krycie** — ustawiane osobno dla siatki i dla wszystkiego wokół niej
- **Eksport, import i reset ustawień**, łącznie z układami i ich skrótami
- Aplikacja w zasobniku systemowym, uruchamianie podczas logowania, tryb jasny i ciemny, 22 języki

## macOS i Windows

Waffle działa w systemach macOS i Windows. Każda edycja powstała osobno dla swojego systemu, z tymi samymi funkcjami.

| Repozytorium | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Pobieranie

Zainstaluj ją z [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) albo pobierz instalator dla swojego komputera (x64 lub ARM64) z [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). Instalator nie jest podpisany, więc przy pierwszym otwarciu Windows wyświetla komunikat „System Windows ochronił ten komputer”: wybierz *Więcej informacji*, a potem *Uruchom mimo to*. Uprawnienia administratora nie są potrzebne, a aplikacja sama się uaktualnia. Po pobraniu z Microsoft Store ten komunikat się nie pojawia, a uaktualnienia dostarcza sklep.

## Wymagania

- Windows 10 (wersja 2004) lub nowszy, x64 i ARM64
- Aplikacja nie prosi o żadne uprawnienia: Windows nie wymaga zgody na przenoszenie okien innych
  aplikacji. Nie da się przenieść jedynie okien aplikacji uruchomionych z uprawnieniami
  administratora — Windows nie pozwala, by aplikacje ze zwykłymi uprawnieniami ich dotykały

## Kompilacja

Potrzebny jest system Windows i .NET 10 SDK (`global.json`).

```powershell
copy Brand.props.example Brand.props   # zawiera nazwę aplikacji Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # także dla ARM64. Ostrzeżenia są błędami
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # i tak samo dla Data i Presentation
```

Przed pierwszą kompilacją skopiuj plik przykładowy. Zawiera on nazwę aplikacji (`BrandName`) Waffle,
która pojawia się w etykietce narzędzia ikony w zasobniku systemowym i w tytułach okien, a także
jest nazwą folderu w `%LOCALAPPDATA%`, w którym przechowywane są ustawienia. Bez `Brand.props`
biblioteki i testy kompilują się normalnie, a aplikacja zatrzymuje się i żąda nazwy. Informacja o
prawach autorskich, adres strony i ikona są opcjonalne: jeśli zostaną puste, w sekcji „Informacje”
zabraknie informacji o prawach autorskich i odnośnika, a aplikacja otrzyma ogólną ikonę systemu
Windows.

## Struktura

```
src/
├── Waffle/                aplikacja — punkt wejścia i composition root (CompositionRoot.cs). Nic od niej nie zależy
├── Waffle.Views/          ekrany w WinUI 3 — ikona w zasobniku systemowym, panel siatki, paleta narożnika, ustawienia.
│                          Znają tylko Presentation
├── Waffle.Presentation/   modele widoku i wartości rysowane przez ekrany. Tylko przypadki użycia, bez frameworka UI
├── Waffle.Domain/         reguły i przypadki użycia — obliczenia siatki, rozmieszczenie, ustawienia, lista
│                          układów — oraz porty. Nie wie nic o Windows
├── Waffle.Data/           implementacje portów — okna, ekrany, skróty globalne, ustawienia i sposób ich zapisu,
│                          uruchamianie podczas logowania (Win32)
└── Waffle.Geometry/       wartości współrzędnych przekazywane między warstwami — punkty, rozmiary, prostokąty
tests/                     testy każdej warstwy — Domain, Data, Presentation — oraz wspólne dla nich atrapy portów
```

Zależności biegną wyłącznie z zewnątrz do środka — Data → Domain ← Presentation. Warstwy są
projektami, więc odwołanie skierowane w złą stronę się nie skompiluje. Granic, których odwołanie do
projektu nie upilnuje (warstwy wewnętrzne nie sięgają same po pliki, sieć ani zegar itd.), pilnuje
podczas kompilacji analizator zakazanych API (BannedApiAnalyzers) — listy znajdują się w
`src/BannedSymbols.*.txt`. Każde miejsce, w którym aplikacja odstępuje od reguł, jest opisane wraz z
uzasadnieniem w `architecture-exceptions.json`. Tylko `src/Waffle/CompositionRoot.cs` wie, która
implementacja stoi za którym portem.

Standardem jest zero ostrzeżeń: ostrzeżenia są traktowane jako błędy (`TreatWarningsAsErrors`), a
formatowanie sprawdza `dotnet format`. Ostrzeżeń nie obchodzi się ustawieniami, które je wyłączają.

## Wykorzystywane pakiety

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — karty ustawień
