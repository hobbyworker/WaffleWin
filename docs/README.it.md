<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — il gestore di finestre più semplice e potente</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/it/">Sito web</a> · <a href="https://hobbyworker.me/it/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contatti</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <b>Italiano</b> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle è un’app per Windows che risiede nell’area di notifica e dispone le finestre su una griglia.
Richiama la griglia dalla sua icona o con una scorciatoia, scegli le celle e la finestra attiva ne
occupa esattamente l’area. Ogni disposizione che usi spesso può essere salvata in una scorciatoia
dedicata.

![Quattro finestre sistemate con Waffle — tre con il pannello della griglia, la quarta trascinata in un angolo dello schermo](../.github/waffle-windows.gif)

Il codice sorgente di questo repository è rilasciato con licenza MIT. Alcune parti dell’app
distribuita non sono incluse: le icone, un pannello della finestra Impostazioni, il programma di
installazione e gli aggiornamenti.

## Funzioni

- **Pannello della griglia** — scegli da 1 a 12 colonne e righe e fai clic su una cella per
  posizionare la finestra. La griglia riproduce in scala l’area di lavoro di quello schermo, quindi
  le celle che vedi sono esattamente i punti in cui la finestra andrà a posarsi
- **Scorciatoie di disposizione** — salva un nome, un’area della griglia e una combinazione di tasti,
  e la finestra va in quel punto senza che il pannello compaia
- **Passaggio tra gli schermi** — premi di nuovo la stessa scorciatoia di disposizione e la finestra
  passa allo stesso punto dello schermo successivo
- **Angoli** — trascina una finestra in un angolo dello schermo e fermati un attimo: si aprono a
  ventaglio i punti impostati per quell’angolo; rilasciala su uno di essi e la finestra si adatta a
  quell’area
- **Margini** — bordi dello schermo e spazio tra le finestre, attivabili separatamente
- **Tieni aperto il pannello** finché non lo chiudi per sistemare una finestra dopo l’altra; il
  pannello segue la finestra attiva
- **Opacità** — impostata separatamente per la griglia e per ciò che la circonda
- **Esportazione, importazione e ripristino delle impostazioni**, comprese la lista delle
  disposizioni e le scorciatoie
- App dell’area di notifica, avvio automatico al login, modalità chiara e scura, 22 lingue

## macOS e Windows

Waffle funziona su macOS e su Windows. Ogni edizione è realizzata a parte per il proprio sistema, con le stesse funzioni.

| Repository | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Download

Ottienila dal [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) oppure scarica il programma di installazione per il tuo PC (x64 o ARM64) da [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). Il programma di installazione non è firmato, quindi la prima volta che lo apri compare “Windows ha protetto il PC”: scegli *Ulteriori informazioni*, poi *Esegui comunque*. Non servono diritti di amministratore, e l’app si aggiorna da sola. Se la scarichi dal Microsoft Store, quell’avviso non compare, e gli aggiornamenti li gestisce lo Store.

## Requisiti

- Windows 10 (versione 2004) o successivo, x64 e ARM64
- L’app non chiede alcuna autorizzazione: Windows non ne richiede per spostare le finestre di altre
  app. L’app non può però spostare le finestre delle app eseguite come amministratore — Windows
  impedisce a un’app senza diritti di amministratore di toccarle

## Compilazione

Servono Windows e l’SDK di .NET 10 (`global.json`).

```powershell
copy Brand.props.example Brand.props   # contiene il nome dell’app, Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # o ARM64. Gli avvisi sono errori
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # lo stesso per Data e Presentation
```

Prima di compilare per la prima volta, copia il file di esempio. Contiene il nome dell’app
(`BrandName`), Waffle: è il nome che compare nella descrizione comando dell’icona nell’area di
notifica e nel titolo delle finestre, e quello della cartella in `%LOCALAPPDATA%` che conserva le
impostazioni. Senza `Brand.props` le librerie e i test si compilano così come sono, mentre la
compilazione dell’app si ferma e chiede un nome. La riga del copyright, l’indirizzo del sito e
l’icona sono facoltativi: se li lasci vuoti, il pannello Informazioni non mostra né la riga del
copyright né il link, e l’app usa l’icona generica di Windows.

## Struttura

```
src/
├── Waffle/                l’app — punto d’ingresso e radice di composizione (CompositionRoot.cs). Nulla ne dipende
├── Waffle.Views/          schermate WinUI 3 — icona nell’area di notifica, pannello della griglia, palette
│                          dell’angolo, Impostazioni. Conoscono solo Presentation
├── Waffle.Presentation/   view model e valori che le schermate disegnano. Solo casi d’uso, nessun framework di UI
├── Waffle.Domain/         le regole e i casi d’uso — calcoli della griglia, posizionamenti, impostazioni, lista
│                          delle disposizioni — e le porte. Non sa nulla di Windows
├── Waffle.Data/           le implementazioni delle porte — finestre, schermi, scorciatoie globali, impostazioni e
│                          il loro formato di salvataggio, avvio al login (Win32)
└── Waffle.Geometry/       i valori di coordinate che i livelli si scambiano — punti, dimensioni, rettangoli
tests/                     i test di ogni livello — Domain, Data, Presentation — e le implementazioni fittizie delle
                           porte che condividono
```

Le dipendenze vanno solo dall’esterno verso l’interno — Data → Domain ← Presentation. I livelli sono
progetti, quindi un riferimento nel verso sbagliato fa fallire la compilazione; i confini che un
riferimento di progetto non può imporre (che i livelli interni non usino direttamente file, rete e
orologio, e così via) li impone in compilazione l’analizzatore delle API vietate
(BannedApiAnalyzers) — gli elenchi sono in `src/BannedSymbols.*.txt`. Ogni punto in cui l’app si
discosta dalle regole è elencato, con il suo motivo, in `architecture-exceptions.json`.
`src/Waffle/CompositionRoot.cs` è l’unico punto che sa quale implementazione sta dietro a ciascuna
porta.

Il criterio è zero avvisi: gli avvisi sono errori (`TreatWarningsAsErrors`) e `dotnet format`
controlla la formattazione. Gli avvisi non si aggirano con opzioni che li disattivano.

## Realizzato con

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — schede delle impostazioni
