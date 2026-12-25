<p align="center"><img src="../.github/icon.png" width="128" height="128" alt="Waffle"></p>

<h1 align="center">Waffle — ตัวจัดการหน้าต่างที่ง่ายและทรงพลังที่สุด</h1>

<p align="center">
  <img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white">
  <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6">
  <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white">
  <a href="../LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"></a>
</p>

<p align="center"><a href="https://waffle.hobbyworker.me/th/">เว็บไซต์</a> · <a href="https://hobbyworker.me/th/projects/waffle/">บล็อก</a> · <a href="mailto:support@hobbyworker.me">ติดต่อ</a></p>

<p align="center"><a href="../README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ar.md">العربية</a> · <a href="README.de.md">Deutsch</a> · <a href="README.es.md">Español</a> · <a href="README.es-419.md">Español (Latinoamérica)</a> · <a href="README.fr.md">Français</a> · <a href="README.hi.md">हिन्दी</a> · <a href="README.id.md">Bahasa Indonesia</a> · <a href="README.it.md">Italiano</a> · <a href="README.ja.md">日本語</a> · <a href="README.nl.md">Nederlands</a> · <a href="README.pl.md">Polski</a> · <a href="README.pt-BR.md">Português (Brasil)</a> · <a href="README.pt-PT.md">Português (Portugal)</a> · <a href="README.ru.md">Русский</a> · <a href="README.sv.md">Svenska</a> · <b>ไทย</b> · <a href="README.tr.md">Türkçe</a> · <a href="README.vi.md">Tiếng Việt</a> · <a href="README.zh-Hans.md">简体中文</a> · <a href="README.zh-Hant.md">繁體中文</a></p>

Waffle เป็นแอปบนถาดระบบของ Windows ที่จัดหน้าต่างด้วยตาราง เปิดตารางจากไอคอนในถาดระบบหรือด้วยปุ่มลัดแล้วเลือกช่อง หน้าต่างด้านหน้าจะปรับเข้าพอดีกับพื้นที่นั้น และยังบันทึกการจัดวางที่ใช้บ่อยไว้กับปุ่มลัดปุ่มเดียวได้

![การจัดหน้าต่างสี่บานด้วย Waffle — สามบานด้วยแผงตาราง บานที่สี่ด้วยการลากไปที่มุมหน้าจอ](../.github/waffle-windows.gif)

ซอร์สโค้ดในที่เก็บนี้ใช้สัญญาอนุญาต MIT แอปที่เผยแพร่มีบางส่วนที่ไม่ได้อยู่ในนี้ ได้แก่ ไอคอน หน้าหนึ่งในหน้าต่างการตั้งค่า ตัวติดตั้ง และการอัปเดต

## คุณสมบัติ

- **แผงตาราง** — กำหนดจำนวนคอลัมน์และแถวได้ตั้งแต่ 1 ถึง 12 แล้วคลิกช่องเพื่อวางหน้าต่าง ตารางคือภาพย่อของพื้นที่ทำงานบนหน้าจอนั้นตามสัดส่วนจริง ช่องที่เห็นจึงเป็นตำแหน่งที่หน้าต่างจะไปอยู่
- **ปุ่มลัดการจัดวาง** — บันทึกชื่อ พื้นที่บนตาราง และชุดปุ่มที่กดร่วมกันไว้ แล้วหน้าต่างจะไปอยู่ตำแหน่งนั้นได้โดยไม่ต้องเปิดแผง
- **วนหน้าจอ** — กดปุ่มลัดการจัดวางเดิมอีกครั้ง หน้าต่างจะย้ายไปยังตำแหน่งเดียวกันบนจอแสดงผลถัดไป
- **มุม** — ลากหน้าต่างไปหยุดไว้ที่มุมหน้าจอครู่หนึ่ง ตำแหน่งที่ตั้งไว้จะกางออกมา เมื่อปล่อยหน้าต่างลงบนตำแหน่งใด หน้าต่างจะปรับให้พอดีกับพื้นที่นั้น
- **ระยะขอบ** — เปิดหรือปิดระยะขอบที่ขอบหน้าจอและระยะห่างระหว่างหน้าต่างแยกกันได้
- **เปิดแผงค้างไว้จนกว่าจะสั่งปิด** แล้วจัดหน้าต่างทีละบานต่อเนื่องกันได้ โดยแผงจะย้ายตามหน้าต่างด้านหน้าไปด้วย
- **ความทึบ** — ตั้งค่าตารางและพื้นที่รอบตารางแยกกันได้
- **ส่งออก นำเข้า และรีเซ็ตการตั้งค่า** (รวมรายการการจัดวางและปุ่มลัดด้วย)
- แอปบนถาดระบบ เปิดอัตโนมัติเมื่อเข้าสู่ระบบ มีรูปแบบสว่างและมืด และรองรับ 22 ภาษา

## macOS และ Windows

Waffle ใช้งานได้บน macOS และ Windows แต่ละรุ่นสร้างแยกกันให้เหมาะกับระบบของตัวเอง โดยมีคุณสมบัติเหมือนกัน

| รีโพซิทอรี | GitHub |
|---|---|
| **WaffleApple**<br><img alt="macOS 14+" src="https://img.shields.io/badge/macOS-14%2B-0A84FF?logo=apple&logoColor=white"> <img alt="Universal: Apple Silicon + Intel" src="https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-5E5CE6"> <img alt="Swift 6" src="https://img.shields.io/badge/Swift-6-F05138?logo=swift&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleApple](https://github.com/hobbyworker/WaffleApple) |
| **WaffleWin**<br><img alt="Windows 10 (2004)+ · 11" src="https://img.shields.io/badge/Windows-10%20(2004)%2B%20·%2011-0078D4?logo=windows&logoColor=white"> <img alt="x64 · ARM64" src="https://img.shields.io/badge/x64%20·%20ARM64-5E5CE6"> <img alt=".NET 10 · WinUI 3" src="https://img.shields.io/badge/.NET%2010-WinUI%203-512BD4?logo=dotnet&logoColor=white"> <img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-yellow"> | [github.com/hobbyworker/WaffleWin](https://github.com/hobbyworker/WaffleWin) |

## ดาวน์โหลด

รับได้จาก [Microsoft Store](https://apps.microsoft.com/detail/9N6WMZN1R1R3) หรือดาวน์โหลดตัวติดตั้งที่ตรงกับพีซีของคุณ (x64 หรือ ARM64) จาก [Releases](https://github.com/hobbyworker/WaffleWin/releases/latest) ตัวติดตั้งไม่ได้ลงนาม เมื่อเปิดครั้งแรก Windows จึงแสดง “Windows ได้ป้องกันพีซีของคุณ” (Windows protected your PC) ให้เลือก *ข้อมูลเพิ่มเติม* (More info) แล้วเลือก *ยืนยันการเรียกใช้* (Run anyway) ไม่ต้องใช้สิทธิ์ผู้ดูแลระบบ และแอปจะอัปเดตตัวเอง ถ้ารับจาก Microsoft Store แทน จะไม่เห็นข้อความนั้น และ Store จะเป็นผู้อัปเดตให้

## ข้อกำหนด

- Windows 10 (เวอร์ชัน 2004) ขึ้นไป บน x64 และ ARM64
- แอปไม่ขอสิทธิ์ใด ๆ เพราะ Windows ไม่ได้กำหนดให้ต้องขออนุญาตก่อนย้ายหน้าต่างของแอปอื่น แต่หน้าต่างของแอปที่เรียกใช้ในฐานะผู้ดูแลระบบจะย้ายไม่ได้ — Windows ป้องกันไม่ให้แอปที่มีสิทธิ์ทั่วไปแตะต้องหน้าต่างเหล่านั้น

## การบิลด์

ต้องใช้ Windows และ .NET 10 SDK (`global.json`)

```powershell
copy Brand.props.example Brand.props   # มีชื่อแอป Waffle (BrandName) อยู่แล้ว
dotnet build src\Waffle\Waffle.csproj -c Release -p:Platform=x64             # ARM64 ก็ได้ คำเตือนถือเป็นข้อผิดพลาด
dotnet test --project tests\Waffle.Domain.Tests\Waffle.Domain.Tests.csproj   # Data และ Presentation ก็ใช้รูปแบบเดียวกัน
```

ก่อนบิลด์ครั้งแรก ให้คัดลอกไฟล์ตัวอย่าง ในไฟล์นั้นตั้งชื่อแอป (`BrandName`) ไว้เป็น Waffle — ชื่อนี้จะใช้เป็นคำแนะนำเครื่องมือของไอคอนในถาดระบบ ชื่อหน้าต่าง และชื่อโฟลเดอร์ใต้ `%LOCALAPPDATA%` ที่เก็บการตั้งค่า ถ้าไม่มี `Brand.props` ไลบรารีและการทดสอบจะบิลด์ได้ตามปกติ แต่แอปจะหยุดและขอให้ตั้งชื่อ บรรทัดลิขสิทธิ์ ที่อยู่เว็บไซต์ และไอคอนจะใส่หรือไม่ก็ได้ — ถ้าเว้นว่างไว้ หน้า “เกี่ยวกับ” จะไม่มีบรรทัดลิขสิทธิ์และลิงก์ และไอคอนจะเป็นไอคอนเริ่มต้นของ Windows

## โครงสร้าง

```
src/
├── Waffle/                แอป — จุดเริ่มต้นและ composition root (CompositionRoot.cs); ไม่มีส่วนใดพึ่งพาส่วนนี้
├── Waffle.Views/          หน้าจอ WinUI 3 — ไอคอนในถาดระบบ, แผงตาราง, พาเลตต์มุม, การตั้งค่า; รู้จักเฉพาะ Presentation
├── Waffle.Presentation/   view model และค่าที่หน้าจอวาด; เรียกใช้เฉพาะ use case และไม่รู้จักเฟรมเวิร์ก UI
├── Waffle.Domain/         กฎและ use case — การคำนวณตาราง, การวางหน้าต่าง, การตั้งค่า, รายการการจัดวาง — และ port; ไม่รู้จัก Windows
├── Waffle.Data/           implementation ของ port — หน้าต่าง, หน้าจอ, ปุ่มลัดทั่วระบบ, การตั้งค่าและรูปแบบการจัดเก็บ, การเปิดเมื่อเข้าสู่ระบบ (Win32)
└── Waffle.Geometry/       ค่าพิกัดที่เลเยอร์ส่งต่อกัน — จุด, ขนาด, สี่เหลี่ยมผืนผ้า
tests/                     การทดสอบของแต่ละเลเยอร์ — Domain, Data, Presentation และ fake ของ port ที่การทดสอบเหล่านั้นใช้ร่วมกัน
```

การพึ่งพาชี้จากด้านนอกเข้าด้านในเท่านั้น — Data → Domain ← Presentation เลเยอร์แยกกันเป็นโปรเจกต์ การอ้างอิงที่ชี้กลับทิศจึงบิลด์ไม่ผ่าน ส่วนเส้นแบ่งที่การอ้างอิงโปรเจกต์ป้องกันไม่ได้ (เลเยอร์ด้านในไม่ใช้ไฟล์ เครือข่าย หรือนาฬิกาโดยตรง เป็นต้น) ตัววิเคราะห์ API ต้องห้าม (BannedApiAnalyzers) จะป้องกันไว้ระหว่างบิลด์ — รายการอยู่ใน `src/BannedSymbols.*.txt` จุดที่ออกนอกกฎมีบันทึกไว้ทีละรายการพร้อมเหตุผลใน `architecture-exceptions.json` มีเพียง `src/Waffle/CompositionRoot.cs` ที่เดียวที่รู้ว่า implementation ใดอยู่เบื้องหลัง port ใด

มาตรฐานคือไม่มีคำเตือนเลย — คำเตือนถือเป็นข้อผิดพลาด (`TreatWarningsAsErrors`) และ `dotnet format` เป็นผู้ตรวจรูปแบบโค้ด จะไม่เลี่ยงคำเตือนด้วยการตั้งค่าที่ปิดคำเตือน

## ไลบรารีที่ใช้

- [Windows App SDK](https://github.com/microsoft/WindowsAppSDK) — WinUI 3
- [Windows Community Toolkit](https://github.com/CommunityToolkit/Windows) — การ์ดการตั้งค่า
