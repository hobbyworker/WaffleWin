<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — le gestionnaire de fenêtres le plus simple et le plus puissant</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/fr/">Site web</a> · <a href="https://hobbyworker.me/fr/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contact</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <b>Français</b> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle est une app Windows qui se loge dans la zone de notification et organise les fenêtres sur une
grille. Affichez la grille depuis son icône ou avec un raccourci, choisissez les cellules : la
fenêtre active s’ajuste exactement à la zone choisie. Chaque disposition que vous utilisez souvent
peut être enregistrée sous un raccourci qui lui est propre.

![Quatre fenêtres rangées avec Waffle — trois avec le panneau de grille, la quatrième glissée dans un coin de l’écran](../.github/waffle-windows.gif)

Le code source de ce dépôt est publié sous licence MIT. Certaines parties de l’app distribuée n’y
figurent pas : les icônes, une section de la fenêtre Réglages, le programme d’installation et
les mises à jour.

## Fonctionnalités

- **Panneau de grille** — choisissez de 1 à 12 colonnes et lignes, puis cliquez sur une cellule pour
  y placer la fenêtre. La grille reproduit à l’échelle la zone de travail de cet écran : les
  cellules que vous voyez sont exactement les emplacements où la fenêtre viendra se poser
- **Raccourcis de disposition** — enregistrez un nom, une zone de la grille et une combinaison de
  touches, et la fenêtre s’y place sans que le panneau apparaisse
- **Passage d’un écran à l’autre** — appuyez de nouveau sur le même raccourci de disposition, et la
  fenêtre passe au même endroit sur l’écran suivant
- **Coins** — faites glisser une fenêtre dans un coin de l’écran et marquez une pause : les
  emplacements définis pour ce coin se déploient en éventail ; relâchez la fenêtre sur l’un
  d’eux, et elle s’ajuste à cette zone
- **Marges** — bords de l’écran et espace entre les fenêtres, activables séparément
- **Gardez le panneau ouvert** jusqu’à ce que vous le fermiez pour ajuster une fenêtre après
  l’autre ; le panneau suit la fenêtre active
- **Opacité** — réglée séparément pour la grille et pour ce qui l’entoure
- **Exporter, importer et réinitialiser les réglages**, liste des dispositions et raccourcis compris
- App de la zone de notification, démarrage à l’ouverture de session, mode clair et sombre,
  22 langues

## macOS et Windows

Waffle fonctionne sur macOS et sur Windows. Chaque édition est conçue séparément pour son système, avec les mêmes fonctions.

| Dépôt | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Téléchargement

Obtenez-la dans le [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) ou téléchargez le programme d’installation adapté à votre PC (x64 ou ARM64) depuis [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). Le programme d’installation n’est pas signé : la première fois que vous l’ouvrez, Windows affiche « Windows a protégé votre ordinateur ». Choisissez *Informations complémentaires*, puis *Exécuter quand même*. Aucun droit d’administrateur n’est nécessaire, et l’app se met à jour elle-même. Si vous l’obtenez plutôt dans le Microsoft Store, ce message n’apparaît pas ; c’est alors le Store qui la met à jour.

## Configuration requise

- Windows 10 (version 2004) ou version ultérieure, x64 et ARM64
- L’app ne demande aucune autorisation : Windows n’en exige pas pour déplacer les fenêtres
  d’autres apps. En revanche, elle ne peut pas déplacer les fenêtres des apps exécutées en tant
  qu’administrateur — Windows empêche une app sans droits d’administrateur d’y toucher

## Compilation

Il vous faut Windows et le SDK .NET 10 (`global.json`).

```powershell
copy Brand.props.example Brand.props   # donne à l’app le nom Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ou ARM64. Les avertissements sont des erreurs
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # idem pour Data et Presentation
```

Avant la première compilation, copiez le fichier d’exemple. Il donne à l’app le nom Waffle
(`BrandName`) : c’est le nom qu’affichent l’info-bulle de l’icône de la zone de notification et
le titre des fenêtres, et celui du dossier de `%LOCALAPPDATA%` qui conserve ses réglages. Sans
`Brand.props`, les bibliothèques et les tests se compilent tels quels, mais la compilation de l’app
s’arrête et demande un nom. La ligne de copyright, l’adresse du site et l’icône sont
facultatives : si vous les laissez vides, la section À propos n’affiche ni ligne de copyright
ni lien, et l’app prend l’icône générique de Windows.

## Structure

```
src/
├── Waffle/                l’app — point d’entrée et racine de composition (CompositionRoot.cs). Rien n’en dépend
├── Waffle.Views/          écrans WinUI 3 — icône de la zone de notification, panneau de grille, palette de coin,
│                          Réglages. Ils ne connaissent que Presentation
├── Waffle.Presentation/   modèles de vue et valeurs que dessinent les écrans. Cas d’utilisation seulement, aucun
│                          framework d’UI
├── Waffle.Domain/         règles et cas d’utilisation — calcul de la grille, placements, réglages, liste des
│                          dispositions — et les ports. Ne sait rien de Windows
├── Waffle.Data/           implémentations des ports — fenêtres, écrans, raccourcis globaux, réglages et leur
│                          format d’enregistrement, démarrage à l’ouverture de session (Win32)
└── Waffle.Geometry/       les valeurs de coordonnées qu’échangent les couches — points, tailles, rectangles
tests/                     les tests de chaque couche — Domain, Data, Presentation — et les fausses implémentations
                           des ports qu’ils partagent
```

Les dépendances ne vont que de l’extérieur vers l’intérieur — Data → Domain ← Presentation. Les
couches étant des projets, une référence dans le mauvais sens empêche la compilation ; les
limites qu’une référence de projet ne peut pas imposer (les couches internes n’accèdent elles-mêmes
ni aux fichiers, ni au réseau, ni à l’horloge, etc.) sont imposées à la compilation par l’analyseur
d’API interdites (BannedApiAnalyzers) — les listes sont dans `src/BannedSymbols.*.txt`. Chaque écart
de l’app par rapport aux règles est consigné, avec sa raison, dans `architecture-exceptions.json`.
`src/Waffle/CompositionRoot.cs` est le seul endroit qui sait quelle implémentation se trouve
derrière quel port.

Zéro avertissement, c’est la règle : les avertissements sont des erreurs
(`TreatWarningsAsErrors`) et `dotnet format` vérifie la mise en forme. On ne contourne pas les
avertissements par des options qui les désactivent.

## Réalisé avec

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — cartes de réglages
