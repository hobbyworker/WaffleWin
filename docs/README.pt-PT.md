<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — o gestor de janelas mais fácil e potente</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/pt/">Site</a> · <a href="https://hobbyworker.me/pt/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contacto</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <b>Português (Portugal)</b> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

O Waffle é uma app da área de notificação do Windows que arruma as janelas numa grelha. Abra a
grelha com o ícone da área de notificação ou com um atalho, escolha as células e a janela da frente
ajusta-se exatamente a essa área; as disposições que usa muitas vezes podem ficar guardadas, cada
uma, num atalho.

![Quatro janelas arrumadas com o Waffle — três com o painel da grelha, a quarta arrastada até um canto do ecrã](../.github/waffle-windows.gif)

O código-fonte deste repositório está sob a licença MIT. Algumas partes da app distribuída — os
ícones, um dos painéis da janela de definições, o instalador e as atualizações — não estão aqui.

## Funcionalidades

- **Painel da grelha** — defina de 1 a 12 colunas e linhas e clique numa célula para colocar a
  janela. A grelha é a área de trabalho desse ecrã desenhada à escala, por isso as células que vê
  são exatamente os sítios onde a janela vai ficar
- **Atalhos de disposição** — guarde um nome, uma área da grelha e uma combinação de teclas, e a
  janela vai para esse sítio sem que o painel apareça
- **Ciclo entre ecrãs** — prima de novo o mesmo atalho de disposição e a janela passa para o mesmo
  sítio do monitor seguinte
- **Canto** — arraste uma janela até um canto do ecrã e pare um instante: aparecem os lugares que
  definiu para esse canto; largue a janela sobre um deles e ela ajusta-se a essa área
- **Margens** — os limites do ecrã e o espaço entre janelas, ativados e desativados em separado
- **Mantenha o painel aberto até o fechar** e ajuste uma janela atrás da outra; o painel segue a
  janela da frente
- **Opacidade** — definida em separado para a grelha e para o que está à volta dela
- **Exportar, importar e repor as definições**, incluindo a lista de disposições e os atalhos
- App da área de notificação, abertura ao iniciar sessão, claro e escuro, 22 idiomas

## macOS e Windows

O Waffle funciona no macOS e no Windows. As mesmas funcionalidades foram feitas em separado para cada sistema operativo.

| Repositório | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Transferir

Obtenha-a na [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) ou transfira o instalador (x64 ou ARM64) em [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). O instalador não está assinado, por isso, na primeira vez que o abrir, aparece a janela “O Windows protegeu o seu PC”: escolha *Mais informações* e depois *Executar de qualquer forma*. Não são precisos direitos de administrador, e a app atualiza-se sozinha. Se a obtiver na Microsoft Store, essa janela não aparece, e é a própria loja que a atualiza.

## Requisitos

- Windows 10 (versão 2004) ou posterior, x64 e ARM64
- Não pede permissões: o Windows não exige autorização para mover as janelas de outras apps. Só não
  consegue mover as janelas de apps executadas como administrador — o Windows impede que uma app sem
  esses direitos lhes mexa

## Compilação

É preciso o Windows e o SDK do .NET 10 (`global.json`).

```powershell
copy Brand.props.example Brand.props   # traz o nome da app, Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # e ARM64. Os avisos são erros
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # e o mesmo para Data e Presentation
```

Antes de compilar pela primeira vez, copie o ficheiro de exemplo. Nele, o nome da app (`BrandName`)
é Waffle — é o nome que aparece na dica do ícone da área de notificação e nas janelas, e o da pasta
em `%LOCALAPPDATA%` onde ficam as definições. Sem o `Brand.props`, as bibliotecas e os testes
compilam na mesma, e a app para a pedir um nome. A linha de direitos de autor, o endereço do site e
os ícones são opcionais — se ficarem vazios, o painel Acerca de fica sem a linha de direitos de autor
e sem as ligações, e o ícone é o predefinido do Windows.

## Estrutura

```
src/
├── Waffle/                a app — ponto de entrada e raiz de composição (CompositionRoot.cs). Nada depende dela
├── Waffle.Views/          os ecrãs em WinUI 3 — ícone da área de notificação, painel da grelha, paleta do canto,
│                          definições. Só conhecem Presentation
├── Waffle.Presentation/   view models e os valores que os ecrãs desenham. Só casos de uso, nenhuma framework de
│                          interface
├── Waffle.Domain/         as regras e os casos de uso — cálculos da grelha, colocação, definições, lista de
│                          disposições — e as portas. Não sabe nada do Windows
├── Waffle.Data/           as implementações das portas — janelas, ecrãs, atalhos globais, definições e o formato
│                          em que são guardadas, abertura ao iniciar sessão (Win32)
└── Waffle.Geometry/       os valores de coordenadas que as camadas trocam entre si — pontos, tamanhos, retângulos
tests/                     os testes de cada camada — Domain, Data, Presentation — e as implementações falsas das
                           portas que esses testes partilham
```

As dependências só vão de fora para dentro — Data → Domain ← Presentation. Como as camadas são
projetos, uma referência no sentido contrário não compila; os limites que uma referência de projeto
não consegue impor (as camadas interiores não usam diretamente ficheiros, rede nem relógio, etc.)
são impostos na compilação pelo analisador de APIs proibidas (BannedApiAnalyzers) — as listas estão
em `src/BannedSymbols.*.txt`. Cada ponto em que a app se afasta das regras está registado, com o
motivo, em `architecture-exceptions.json`. O único sítio que sabe que implementação está por trás de
cada porta é `src/Waffle/CompositionRoot.cs`.

A norma é zero avisos — os avisos são tratados como erros (`TreatWarningsAsErrors`) e o
`dotnet format` verifica a formatação. Os avisos não são contornados com definições que os desligam.

## Utiliza

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — cartões de definições
