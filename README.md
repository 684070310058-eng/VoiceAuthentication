# 🎤 Voice Authentication System

<div align="center">

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-Windows_Forms-239120?style=for-the-badge&logo=csharp)
![NAudio](https://img.shields.io/badge/NAudio-2.2.1-blue?style=for-the-badge)
![NWaves](https://img.shields.io/badge/NWaves-0.9.5-orange?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

ระบบพิสูจน์ตัวตนด้วยเสียง พัฒนาด้วย C# Windows Forms  
ใช้เทคนิค **MFCC** + **Euclidean Distance** ในการจดจำเสียงพูด

</div>

---

## 📋 สารบัญ

- [ภาพรวม](#-ภาพรวม)
- [คุณสมบัติ](#-คุณสมบัติ)
- [สถาปัตยกรรมระบบ](#-สถาปัตยกรรมระบบ)
- [ความต้องการของระบบ](#-ความต้องการของระบบ)
- [การติดตั้ง](#-การติดตั้ง)
- [วิธีใช้งาน](#-วิธีใช้งาน)
- [โครงสร้างโปรเจกต์](#-โครงสร้างโปรเจกต์)
- [การปรับแต่ง](#-การปรับแต่ง)
- [แนวทางพัฒนาต่อ](#-แนวทางพัฒนาต่อ)
- [การมีส่วนร่วม](#-การมีส่วนร่วม)
- [License](#-license)

---

## 🔍 ภาพรวม

Voice Authentication System คือโปรแกรมสาธิตการพิสูจน์ตัวตนด้วยเสียง  
โดยบันทึกเสียงผู้ใช้ สกัด **MFCC Feature** และเปรียบเทียบกับฐานข้อมูลด้วย **Euclidean Distance**

```
เสียงผู้ใช้ → บันทึก WAV → สกัด MFCC → เปรียบเทียบ DB → แสดงผล + พูดตอบ
```

> ⚠️ **หมายเหตุ:** โปรเจกต์นี้เป็น **Proof of Concept** เพื่อการศึกษา  
> ไม่เหมาะกับระบบ Production ที่ต้องการความปลอดภัยสูง

---

## ✨ คุณสมบัติ

- 🎙️ **Enroll** – บันทึกเสียงลงทะเบียนผู้ใช้ใหม่ (5 วินาที)
- 🔍 **Verify** – พิสูจน์ตัวตนจากเสียง เปรียบเทียบกับทุกคนในฐานข้อมูล
- 📋 **List DB** – แสดงรายชื่อผู้ใช้ที่ลงทะเบียนทั้งหมด
- 🔊 **TTS Feedback** – พูดตอบกลับผลการพิสูจน์ทางลำโพง
- ⏱️ **Progress Bar** – แสดงความคืบหน้าขณะบันทึกเสียง
- 🧹 **Auto Cleanup** – ลบไฟล์ชั่วคราวอัตโนมัติเมื่อปิดโปรแกรม

---

## 🏗️ สถาปัตยกรรมระบบ

```
┌─────────────────────────────────────────────────────┐
│                  Voice Authentication                │
├──────────────┬──────────────────┬───────────────────┤
│   UI Layer   │   Logic Layer    │   Data Layer      │
│  (WinForms)  │                  │                   │
│              │  ┌────────────┐  │  ┌─────────────┐  │
│  Form1.cs    │  │  Recording │  │  │   VoiceDB/  │  │
│  Designer.cs │  │  NAudio    │  │  │  *.wav files│  │
│              │  ├────────────┤  │  └─────────────┘  │
│              │  │   MFCC     │  │                   │
│              │  │   NWaves   │  │                   │
│              │  ├────────────┤  │                   │
│              │  │  Distance  │  │                   │
│              │  │  Euclidean │  │                   │
│              │  ├────────────┤  │                   │
│              │  │    TTS     │  │                   │
│              │  │ Sys.Speech │  │                   │
│              │  └────────────┘  │                   │
└──────────────┴──────────────────┴───────────────────┘
```

### MFCC Pipeline

```
WAV Input
   ↓  Pre-emphasis
   ↓  Framing (25ms frame, 10ms hop)
   ↓  FFT (512 points)
   ↓  Mel Filter Bank (26 filters)
   ↓  Log Energy
   ↓  DCT → 13 Coefficients / frame
   ↓  Flatten all frames
   ↓  Cepstral Mean Subtraction
Feature Vector (double[])
```

---

## 💻 ความต้องการของระบบ

| รายการ | ขั้นต่ำ |
|---|---|
| OS | Windows 10 / 11 |
| .NET SDK | 9.0 หรือสูงกว่า |
| IDE | Visual Studio 2022 (Community ขึ้นไป) |
| ไมโครโฟน | ใช้งานได้ปกติ |
| RAM | 4 GB ขึ้นไป |

---

## 🚀 การติดตั้ง

### วิธีที่ 1 – Visual Studio 2022

```bash
# 1. Clone โปรเจกต์
git clone https://github.com/YOUR_USERNAME/VoiceAuthentication.git

# 2. เปิดไฟล์ VoiceAuthentication.csproj ด้วย Visual Studio 2022

# 3. Restore NuGet Packages
#    Build → Restore NuGet Packages

# 4. Run
#    กด F5
```

### วิธีที่ 2 – Command Line

```bash
git clone https://github.com/YOUR_USERNAME/VoiceAuthentication.git
cd VoiceAuthentication
dotnet restore
dotnet run
```

### NuGet Packages (ติดตั้งอัตโนมัติ)

| Package | Version | ใช้สำหรับ |
|---|---|---|
| NAudio | 2.2.1 | บันทึก/เล่นเสียง |
| NWaves | 0.9.5 | MFCC Feature Extraction |
| System.Speech | 9.0.0 | Text-to-Speech |

---

## 📖 วิธีใช้งาน

### 1. ลงทะเบียนเสียง (Enroll)
1. พิมพ์ชื่อในช่อง **ชื่อบุคคล** (ภาษาอังกฤษ)
2. กดปุ่ม **บันทึกเสียง 5 วินาที**
3. พูดให้ชัดเจนจนแถบความคืบหน้าเต็ม
4. ระบบจะบันทึกไฟล์ `VoiceDB/{ชื่อ}.wav`

### 2. พิสูจน์ตัวตน (Verify)
1. กดปุ่ม **พิสูจน์ตัวตน (5 วินาที)**
2. พูดให้ชัดเจนจนแถบความคืบหน้าเต็ม
3. ระบบแสดงชื่อที่ใกล้เคียงที่สุด พร้อมพูดตอบกลับ

### 3. ดูรายชื่อในระบบ
- กดปุ่ม **แสดงรายชื่อในฐานข้อมูล**

---

## 📁 โครงสร้างโปรเจกต์

```
VoiceAuthentication/
├── .github/
│   ├── workflows/
│   │   └── build.yml          # CI – Auto build check
│   ├── ISSUE_TEMPLATE/
│   │   ├── bug_report.md      # Template รายงาน bug
│   │   └── feature_request.md # Template ขอ feature ใหม่
│   └── PULL_REQUEST_TEMPLATE.md
│
├── Form1.cs                   # Logic หลัก (Recording, MFCC, Match, TTS)
├── Form1.Designer.cs          # UI Layout
├── Program.cs                 # Entry point
├── VoiceAuthentication.csproj # Project configuration + NuGet refs
│
├── VoiceDB/                   # ฐานข้อมูลเสียง (ไม่อัปโหลด GitHub)
│   └── {Name}.wav
│
├── .gitignore
├── CHANGELOG.md
├── CONTRIBUTING.md
├── LICENSE
└── README.md
```

---

## ⚙️ การปรับแต่ง

แก้ค่าคงที่ใน `Form1.cs` (บรรทัดที่ 31–35):

```csharp
private const int    SAMPLE_RATE     = 16000;  // Hz – อัตรา sampling
private const int    RECORD_SECONDS  = 5;      // วินาที – ระยะเวลาบันทึก
private const int    MFCC_COEFFS     = 13;     // จำนวน MFCC coefficients
private const double MATCH_THRESHOLD = 500.0;  // ต่ำ = เข้มงวดมากขึ้น
```

### ปรับ Threshold

| ค่า | ผล |
|---|---|
| `< 300` | เข้มงวดมาก – อาจปฏิเสธเจ้าของเสียงเอง |
| `300–500` | สมดุล (ค่าเริ่มต้น) |
| `> 500` | หลวม – อาจยอมรับเสียงคนอื่น |

---

## 🔮 แนวทางพัฒนาต่อ

| หัวข้อ | รายละเอียด |
|---|---|
| **DTW Distance** | Dynamic Time Warping แทน Euclidean → แม่นยำกว่าเมื่อเสียงยาวต่างกัน |
| **GMM-UBM Model** | Gaussian Mixture Model – มาตรฐานอุตสาหกรรม Speaker Verification |
| **Anti-Spoofing** | ตรวจจับเสียงที่เล่นจากไฟล์แทนเสียงจริง |
| **Multi-Session Enroll** | บันทึกหลายรอบแล้วเฉลี่ย feature เพื่อความแม่นยำ |
| **Database Encryption** | เข้ารหัส VoiceDB ก่อน deploy จริง |
| **REST API** | แยก backend ออกเป็น API เพื่อรองรับ multi-platform |
| **Cross-platform** | ย้ายไป .NET MAUI เพื่อรองรับ macOS / Linux |

---

## 🤝 การมีส่วนร่วม

ยินดีรับ Pull Request และ Issue ทุกประเภทครับ  
กรุณาอ่าน [CONTRIBUTING.md](CONTRIBUTING.md) ก่อนเริ่มพัฒนา

---

## 📄 License

โปรเจกต์นี้ใช้ [MIT License](LICENSE)  
สามารถนำไปใช้ ดัดแปลง และแจกจ่ายได้อย่างอิสระ
