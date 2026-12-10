<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — самый простой и мощный менеджер окон</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/ru/">Сайт</a> · <a href="https://hobbyworker.me/ru/projects/waffle/">Блог</a> · <a href="mailto:support@hobbyworker.me">Связаться</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <b>Русский</b> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle — приложение для Windows, которое работает в области уведомлений и расставляет окна по сетке.
Вызовите сетку значком в области уведомлений или сочетанием клавиш и выберите ячейки — активное окно
точно займёт эту область. Часто используемые макеты можно сохранить, закрепив за каждым своё
сочетание клавиш.

![Waffle расставляет четыре окна — три с помощью панели сетки, четвёртое перетаскиванием в угол экрана](../.github/waffle-windows.gif)

Исходный код в этом репозитории доступен по лицензии MIT. Некоторых частей выпускаемого приложения
здесь нет — значков, одного раздела окна настроек, а также установщика и обновлений.

## Возможности

- **Панель сетки** — от 1 до 12 столбцов и строк; щёлкните ячейку, чтобы поставить туда окно.
  Сетка — это рабочая область этого экрана в уменьшенном масштабе, поэтому ячейки, которые вы
  видите, и есть те места, куда встанет окно
- **Сочетания для макетов** — сохраните название, область на сетке и сочетание клавиш, и окно будет
  вставать на это место без панели
- **Переход между экранами** — нажмите то же сочетание для макета ещё раз, и окно перейдёт на то же
  место следующего монитора
- **Углы** — перетащите окно в угол экрана и ненадолго задержите его там: раскроются заданные вами
  места; отпустите окно над одним из них, и оно займёт эту область
- **Отступы** — от краёв экрана и между окнами, включаются по отдельности
- **Оставьте панель открытой**, пока сами её не закроете, и размещайте окна одно за другим; панель
  следует за активным окном
- **Непрозрачность** — отдельно для сетки и для всего, что вокруг неё
- **Экспорт, импорт и сброс настроек**, включая макеты и их сочетания клавиш
- Приложение в области уведомлений, автозапуск при входе в систему, светлый и тёмный режим, 22 языка

## macOS и Windows

Waffle работает в macOS и Windows. Каждая версия сделана отдельно под свою систему, с теми же возможностями.

| Репозиторий | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Загрузка

Установите программу из [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) или скачайте установщик для своего компьютера (x64 или ARM64) со страницы [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). У установщика нет цифровой подписи, поэтому при первом запуске Windows показывает «Система Windows защитила ваш компьютер»: выберите *Подробнее*, а затем *Выполнить в любом случае*. Права администратора не нужны, программа обновляется сама. Если установить её из Microsoft Store, этого сообщения не будет, а обновлять её будет Store.

## Требования

- Windows 10 (версия 2004) или новее, x64 и ARM64
- Приложение не запрашивает разрешений: Windows не требует разрешения на перемещение окон других
  приложений. Нельзя переместить только окна приложений, запущенных от имени администратора, —
  Windows не даёт приложениям с обычными правами их трогать

## Сборка

Нужны Windows и .NET 10 SDK (`global.json`).

```powershell
copy Brand.props.example Brand.props   # содержит название приложения Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # и для ARM64. Предупреждения — это ошибки
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # для Data и Presentation — так же
```

Перед первой сборкой скопируйте файл-пример. В нём задано название приложения (`BrandName`) Waffle —
оно появляется во всплывающей подсказке значка в области уведомлений и в заголовках окон, а также
служит названием папки в `%LOCALAPPDATA%`, где хранятся настройки. Без `Brand.props` библиотеки и
тесты собираются как обычно, а приложение останавливается и требует название. Строка об авторских
правах, адрес сайта и значок необязательны: если оставить их пустыми, в разделе «О программе» не
будет строки об авторских правах и ссылки, а приложение получит стандартный значок Windows.

## Структура

```
src/
├── Waffle/                приложение — точка входа и корень композиции (CompositionRoot.cs). От него ничего не зависит
├── Waffle.Views/          экраны на WinUI 3 — значок в области уведомлений, панель сетки, палитра угла, настройки.
│                          Знают только Presentation
├── Waffle.Presentation/   модели представления и значения, отображаемые экранами. Только сценарии использования,
│                          без UI-фреймворка
├── Waffle.Domain/         правила и сценарии использования — расчёт сетки, размещение, настройки, список
│                          макетов — и порты. Ничего не знает о Windows
├── Waffle.Data/           реализации портов — окна, экраны, глобальные сочетания клавиш, настройки и формат их
│                          хранения, запуск при входе в систему (Win32)
└── Waffle.Geometry/       значения координат, которыми обмениваются слои, — точки, размеры, прямоугольники
tests/                     тесты каждого слоя — Domain, Data, Presentation — и общие для них фиктивные реализации портов
```

Зависимости направлены только снаружи внутрь — Data → Domain ← Presentation. Слои — это проекты,
поэтому ссылка в обратную сторону не собирается. Границы, которые ссылка на проект удержать не может
(внутренние слои сами не обращаются к файлам, сети, часам и т. д.), при сборке удерживает анализатор
запрещённых API (BannedApiAnalyzers) — списки лежат в `src/BannedSymbols.*.txt`. Каждое место, где
приложение отступает от правил, записано вместе с причиной в `architecture-exceptions.json`. Какая
реализация стоит за каким портом, знает только `src/Waffle/CompositionRoot.cs`.

Стандарт — ноль предупреждений: предупреждения считаются ошибками (`TreatWarningsAsErrors`), а
форматирование проверяет `dotnet format`. Предупреждения не обходят настройками, которые их
отключают.

## Используемые пакеты

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — карточки настроек
