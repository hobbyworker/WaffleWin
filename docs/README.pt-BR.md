<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — o gerenciador de janelas mais fácil e poderoso</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/pt-br/">Site</a> · <a href="https://hobbyworker.me/pt-br/projects/waffle/">Blog</a> · <a href="mailto:support@hobbyworker.me">Contato</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <b>Português (Brasil)</b> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

O Waffle é um app para Windows que fica na bandeja do sistema e organiza as janelas em uma grade.
Abra a grade pelo ícone da bandeja ou com um atalho, escolha as células e a janela ativa se encaixa
exatamente nessa área. Os layouts que você usa com frequência podem ficar guardados, cada um, em um
atalho próprio.

![Quatro janelas organizadas com o Waffle — três com o painel da grade, a quarta arrastada até um canto da tela](../.github/waffle-windows.gif)

O código-fonte deste repositório está sob a licença MIT. Algumas partes do app distribuído não estão
aqui: os ícones, um dos painéis da janela de Ajustes, o instalador e as atualizações.

## Recursos

- **Painel da grade** — escolha de 1 a 12 colunas e linhas e clique em uma célula para posicionar a
  janela. A grade é a área de trabalho daquela tela desenhada em escala, então as células que você
  vê são exatamente os lugares onde a janela vai ficar
- **Atalhos de layout** — salve um nome, uma área da grade e uma combinação de teclas, e a janela vai
  para esse lugar sem que o painel apareça
- **Alternância entre telas** — pressione o mesmo atalho de layout de novo e a janela passa para o
  mesmo lugar no monitor seguinte
- **Cantos** — arraste uma janela até um canto da tela e pare por um instante: os lugares que você
  definiu para aquele canto se abrem em leque; solte a janela sobre um deles e ela preenche essa área
- **Margens** — bordas da tela e espaço entre as janelas, ativados e desativados separadamente
- **Mantenha o painel aberto** até fechá-lo para encaixar uma janela depois da outra; o painel
  acompanha a janela ativa
- **Opacidade** — definida separadamente para a grade e para o que fica ao redor dela
- **Exportar, importar e redefinir os ajustes**, incluindo a lista de layouts e os atalhos
- App da bandeja do sistema, abertura automática no início da sessão, modo claro e escuro, 22 idiomas

## macOS e Windows

O Waffle funciona no macOS e no Windows. Cada edição foi feita separadamente para o seu sistema, com os mesmos recursos.

| Repositório | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## Download

Instale pela [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) ou baixe o instalador para o seu PC (x64 ou ARM64) em [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest). O instalador não é assinado, então, na primeira vez que você o abrir, aparece a janela “O Windows protegeu o computador”: clique em *Mais informações* e depois em *Executar assim mesmo*. Não são necessários direitos de administrador, e o app se atualiza sozinho. Se você baixar pela Microsoft Store, essa janela não aparece, e quem atualiza o app é a própria loja.

## Requisitos

- Windows 10 (versão 2004) ou posterior, x64 e ARM64
- O app não pede nenhuma permissão: o Windows não exige autorização para mover janelas de outros
  apps. A exceção são as janelas de apps executados como administrador — o Windows impede que um app
  sem direitos de administrador mexa nelas

## Compilação

Você precisa do Windows e do SDK do .NET 10 (`global.json`).

```powershell
copy Brand.props.example Brand.props   # traz o nome do app, Waffle (BrandName)
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ou ARM64. Avisos são erros
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # e o mesmo para Data e Presentation
```

Antes de compilar pela primeira vez, copie o arquivo de exemplo. Nele, o nome do app (`BrandName`)
é Waffle — é o nome que aparece na dica de ferramenta do ícone da bandeja e no título das janelas, e
o da pasta em `%LOCALAPPDATA%` que guarda os ajustes. Sem o `Brand.props`, as bibliotecas e os
testes compilam normalmente, mas a compilação do app é interrompida e pede um nome. A linha de
copyright, o endereço do site e o ícone são opcionais — se ficarem vazios, o painel Sobre fica sem a
linha de copyright e sem o link, e o app usa o ícone genérico do Windows.

## Estrutura

```
src/
├── Waffle/                o app — ponto de entrada e raiz de composição (CompositionRoot.cs). Nada depende dele
├── Waffle.Views/          telas em WinUI 3 — ícone da bandeja, painel da grade, paleta de canto, Ajustes. Só
│                          conhecem Presentation
├── Waffle.Presentation/   view models e os valores que as telas desenham. Só casos de uso, nenhum framework de UI
├── Waffle.Domain/         as regras e os casos de uso — cálculos da grade, posicionamento, ajustes, lista de
│                          layouts — e as portas. Não sabe nada do Windows
├── Waffle.Data/           as implementações das portas — janelas, telas, atalhos globais, ajustes e o formato em
│                          que são guardados, abertura no início da sessão (Win32)
└── Waffle.Geometry/       os valores de coordenadas que as camadas trocam entre si — pontos, tamanhos, retângulos
tests/                     os testes de cada camada — Domain, Data, Presentation — e as implementações falsas das
                           portas que eles compartilham
```

As dependências só vão de fora para dentro — Data → Domain ← Presentation. Como as camadas são
projetos, uma referência no sentido contrário não compila; os limites que uma referência de projeto
não consegue impor (as camadas internas não usam diretamente arquivos, rede nem relógio etc.) são
impostos na compilação pelo analisador de APIs proibidas (BannedApiAnalyzers) — as listas ficam em
`src/BannedSymbols.*.txt`. Cada ponto em que o app foge das regras está listado, com o motivo, em
`architecture-exceptions.json`. O único lugar que sabe qual implementação fica por trás de cada
porta é `src/Waffle/CompositionRoot.cs`.

O padrão é zero avisos — avisos são tratados como erros (`TreatWarningsAsErrors`) e o
`dotnet format` confere a formatação. Avisos não são contornados com configurações que os desligam.

## Feito com

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — cartões de ajustes
