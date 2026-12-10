<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — el administrador de ventanas más fácil y potente</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/es-419/">Sitio web</a> · <a href="https://hobbyworker.me/es-419/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contacto</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <b>Español (Latinoamérica)</b> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle es una app para Windows que se ubica en la bandeja del sistema y organiza las ventanas en una
cuadrícula. Abre la cuadrícula desde el ícono de la bandeja o con un atajo, elige las celdas y la
ventana activa ocupa exactamente esa área. Las disposiciones que usas con frecuencia se pueden
guardar, cada una, en su propio atajo.

![Cuatro ventanas organizadas con Waffle: tres con el panel de la cuadrícula y la cuarta, arrastrada a una esquina de la pantalla](../.github/waffle-windows.gif)

El código fuente de este repositorio tiene licencia MIT. Algunas partes de la app que se distribuye
no están aquí: los íconos, uno de los paneles de la ventana de Configuración, el instalador y las
actualizaciones.

## Funciones

- **Panel de la cuadrícula** — elige de 1 a 12 columnas y filas y haz clic en una celda para colocar
  la ventana. La cuadrícula es el área de trabajo de esa pantalla dibujada a escala, así que las
  celdas que ves son exactamente los lugares donde va a quedar la ventana
- **Atajos de disposición** — guarda un nombre, un área de la cuadrícula y una combinación de
  teclas, y la ventana va a ese lugar sin que aparezca el panel
- **Cambio entre pantallas** — vuelve a presionar el mismo atajo de disposición y la ventana pasa al
  mismo lugar del monitor siguiente
- **Esquinas** — arrastra una ventana a una esquina de la pantalla y detente un momento: se
  despliegan los lugares que definiste para esa esquina; suelta la ventana sobre uno y ocupará esa
  área
- **Márgenes** — bordes de la pantalla y espacio entre ventanas, que se activan y desactivan por
  separado
- **Deja el panel abierto** hasta que lo cierres y podrás acomodar una ventana tras otra; el panel
  sigue a la ventana activa
- **Opacidad** — se ajusta por separado para la cuadrícula y para lo que la rodea
- **Exportar, importar y restablecer la configuración**, con la lista de disposiciones y los atajos
  incluidos
- App de la bandeja del sistema, apertura automática al iniciar sesión, modo claro y oscuro,
  22 idiomas

## macOS y Windows

Waffle funciona en macOS y en Windows. Cada edición se hizo por separado para su sistema, con las mismas funciones.

| Repositorio | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Descargar

Consíguela en [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) o descarga el instalador para tu PC (x64 o ARM64) desde [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). El instalador no está firmado, así que la primera vez que lo abres aparece “Windows protegió su PC”: elige *Más información* y después *Ejecutar de todas formas*. No hacen falta permisos de administrador, y la app se actualiza sola. Si lo descargas desde Microsoft Store, ese aviso no aparece y es la propia tienda la que lo actualiza.

## Requisitos

- Windows 10 (versión 2004) o posterior, x64 y ARM64
- La app no pide ningún permiso: Windows no exige autorización para mover las ventanas de otras
  apps. Sin embargo, la app no puede mover las ventanas de las apps que se ejecutan como
  administrador: Windows impide que una app sin permisos de administrador las toque

## Compilación

Necesitas Windows y el SDK de .NET 10 (`global.json`).

```powershell
copy Brand.props.example Brand.props   # contiene el nombre de la app, Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # o ARM64. Las advertencias son errores
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # igual para Data y Presentation
```

Antes de compilar por primera vez, copia el archivo de ejemplo. En él, el nombre de la app
(`BrandName`) es Waffle: es el que aparece en la información sobre herramientas del ícono de la
bandeja y en el título de las ventanas, y el de la carpeta de `%LOCALAPPDATA%` donde se guarda la
configuración. Sin `Brand.props`, las bibliotecas y las pruebas se compilan tal cual, pero la
compilación de la app se detiene y pide un nombre. La línea de copyright, la dirección del sitio web
y el ícono son opcionales: si los dejas vacíos, el panel Acerca de no muestra la línea de copyright
ni el enlace, y la app usa el ícono genérico de Windows.

## Estructura

```
src/
├── Waffle/                la app — punto de entrada y raíz de composición (CompositionRoot.cs). Nada depende de ella
├── Waffle.Views/          pantallas de WinUI 3 — ícono de la bandeja, panel de la cuadrícula, paleta de esquina,
│                          Configuración. Solo conocen Presentation
├── Waffle.Presentation/   modelos de vista y los valores que dibujan las pantallas. Solo casos de uso, ningún
│                          framework de UI
├── Waffle.Domain/         las reglas y los casos de uso — cálculos de la cuadrícula, colocación, configuración,
│                          lista de disposiciones — y los puertos. No sabe nada de Windows
├── Waffle.Data/           las implementaciones de los puertos — ventanas, pantallas, atajos globales,
│                          configuración y su formato de almacenamiento, apertura al iniciar sesión (Win32)
└── Waffle.Geometry/       los valores de coordenadas que se pasan las capas — puntos, tamaños, rectángulos
tests/                     las pruebas de cada capa — Domain, Data, Presentation — y las implementaciones falsas
                           de los puertos que comparten
```

Las dependencias solo van de afuera hacia adentro: Data → Domain ← Presentation. Como las capas son
proyectos, una referencia en sentido contrario no compila; los límites que una referencia de
proyecto no puede imponer (que las capas internas no usen directamente archivos, la red ni el reloj,
etc.) los impone el analizador de API prohibidas (BannedApiAnalyzers) durante la compilación, con
las listas de `src/BannedSymbols.*.txt`. Cada punto en el que la app se aparta de las reglas figura,
con su motivo, en `architecture-exceptions.json`. `src/Waffle/CompositionRoot.cs` es el único lugar
que sabe qué implementación hay detrás de cada puerto.

El criterio es cero advertencias: las advertencias son errores (`TreatWarningsAsErrors`) y
`dotnet format` revisa el formato. Las advertencias no se evitan con opciones que las desactiven.

## Hecho con

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — tarjetas de configuración
