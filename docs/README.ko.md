<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="와플"></p>

<h1 align="center">와플 — 가장 쉽고 강력한 윈도우 매니저</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/ko/">웹사이트</a> · <a href="https://hobbyworker.me/ko/projects/waffle/">블로그</a> · <a href="mailto:support@hobbyworker.me">문의</a></p>

<p align="center"><a href="../README.md">English</a> · <b>한국어</b> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <a href="README.th.md">ไทย</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

와플은 격자로 창을 정리하는 Windows 트레이 앱입니다. 트레이 아이콘이나 단축키로 격자를 띄우고 칸을
고르면 앞 창이 그 영역에 정확히 맞춰지고, 자주 쓰는 배치는 단축키 하나에 저장해 둘 수 있습니다.

![와플로 창 넷을 정리하는 모습 — 셋은 격자 패널로, 넷째는 화면 모서리로 끌어서](../.github/waffle-windows.gif)

이 저장소의 소스는 MIT 라이선스입니다. 배포되는 앱의 일부 — 아이콘, 설정 창의 면 하나, 설치기와 업데이트
— 는 여기 들어 있지 않습니다.

## 기능

- **격자 패널** — 열·행을 1~12 까지 정하고 칸을 눌러 창을 놓습니다. 격자는 그 화면의 작업 영역을 그대로 줄인
  그림이라, 보이는 칸이 곧 창이 놓일 자리입니다
- **배치 단축키** — 이름·격자 영역·키 조합을 저장해 두면 패널 없이 창이 그 자리로 갑니다
- **화면 순환** — 같은 배치 단축키를 다시 누르면 다음 모니터의 같은 자리로 건너갑니다
- **모서리** — 창을 끌어 화면 모서리에서 잠깐 멈추면 정해 둔 자리들이 펼쳐지고, 그 위에서 놓으면 창이 그
  영역에 맞춰집니다
- **여백** — 화면 가장자리와 창 사이 간격을 따로 켜고 끕니다
- **패널을 닫을 때까지 열어 두면** 창을 하나씩 차례로 맞출 수 있고, 패널이 앞 창을 따라 갑니다
- **불투명도** — 격자와 그 바깥을 따로 정합니다
- **설정 내보내기 · 가져오기 · 초기화** (배치 목록과 단축키 포함)
- 트레이 앱, 로그인 시 자동 실행, 라이트·다크, 22개 언어

## macOS와 Windows

와플은 macOS와 Windows에서 돌아갑니다. 같은 기능을 각 운영체제에 맞게 따로 만들었습니다.

| 저장소 | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## 다운로드

[Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3)에서 받거나 [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest)에서 설치 파일(x64 · ARM64)을 받습니다. 설치 파일에는 서명이 없어 처음 열 때 “Windows의 PC 보호” 창이 뜹니다. *추가 정보*를 누르고 *실행*을 고르세요. 관리자 권한은 필요 없고, 업데이트는 앱이 스스로 합니다. Microsoft Store에서 받으면 이 창은 뜨지 않고, 업데이트는 Store가 합니다.

## 요구 사항

- Windows 10 (버전 2004) 이상, x64 · ARM64
- 권한을 묻지 않습니다. Windows 는 다른 앱의 창을 옮기는 데 허락을 요구하지 않습니다. 다만 관리자
  권한으로 실행된 앱의 창은 옮기지 못합니다 — Windows 가 일반 권한의 앱이 그 창을 건드리지 못하게 막습니다

## 빌드

Windows 와 .NET 10 SDK(`global.json`)가 필요합니다.

```powershell
copy Brand.props.example Brand.props   # 앱 이름 Waffle(BrandName)이 들어 있다
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ARM64 도. 경고는 에러다
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # Data · Presentation 도 같은 꼴
```

처음 빌드하기 전에 예시 파일을 복사해 주세요. 앱 이름(`BrandName`)이 Waffle로 들어 있습니다 — 트레이
아이콘의 도움말과 창, 그리고 설정을 두는 `%LOCALAPPDATA%` 아래 폴더의 이름이 됩니다. `Brand.props`가
없으면 라이브러리와 테스트는 그대로 빌드되고, 앱은 이름을 요구하며 멈춥니다. 저작권 줄 · 사이트 주소 · 아이콘은
없어도 됩니다 — 비워 두면 정보에 저작권 줄과 링크가 빠지고, 아이콘은 Windows 의 기본 아이콘입니다.

## 구조

```
src/
├── Waffle/                앱 — 진입점과 컴포지션 루트(CompositionRoot.cs). 아무것도 이것에 기대지 않는다
├── Waffle.Views/          WinUI 3 화면 — 트레이 아이콘 · 격자 패널 · 모서리 팔레트 · 설정. Presentation 만 안다
├── Waffle.Presentation/   뷰 모델과 화면이 그리는 값. 유스케이스만 부르고, UI 프레임워크를 모른다
├── Waffle.Domain/         규칙과 유스케이스 — 격자 계산 · 배치 · 설정 · 배치 목록 — 그리고 포트. Windows 를 모른다
├── Waffle.Data/           포트의 구현 — 창 · 화면 · 전역 단축키 · 설정과 그 저장 형식 · 로그인 시 실행 (Win32)
└── Waffle.Geometry/       층들이 주고받는 좌표 값 — 점 · 크기 · 사각형
tests/                     층마다의 테스트 — Domain · Data · Presentation, 그리고 그 테스트들이 같이 쓰는 포트의 가짜
```

의존은 바깥에서 안으로만 흐릅니다 — Data → Domain ← Presentation. 층이 프로젝트로 나뉘어 있어 거꾸로 가는
참조는 빌드되지 않고, 프로젝트 참조로는 막을 수 없는 선(안쪽 층은 파일 · 네트워크 · 시계를 직접 쓰지 않는
것 등)은 금지 API 분석기(BannedApiAnalyzers)가 빌드에서 막습니다 — 목록은 `src/BannedSymbols.*.txt` 입니다.
규칙에서 벗어난 곳은 이유와 함께 `architecture-exceptions.json` 에 하나씩 적혀 있습니다. 어떤 구현이 어떤
포트 뒤에 서는지는 `src/Waffle/CompositionRoot.cs` 한 곳만 압니다.

경고 0 이 기준입니다 — 경고는 에러로 다루고(`TreatWarningsAsErrors`), 서식은 `dotnet format` 이 봅니다.
경고를 끄는 설정으로 우회하지 않습니다.

## 쓰는 것

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — 설정 카드
