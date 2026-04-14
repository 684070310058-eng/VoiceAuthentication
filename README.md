# 🎤 Voice Authentication System

ระบบพิสูจน์ตัวตนด้วยเสียง – C# Windows Forms (.NET 6)

---

## เทคโนโลยีที่ใช้

| ส่วน | เทคนิค / ไลบรารี |
|---|---|
| บันทึกเสียง | **NAudio** (WaveInEvent) |
| สกัดคุณลักษณะ | **MFCC** ผ่าน **NWaves** |
| เปรียบเทียบเสียง | **Euclidean Distance** (normalised) |
| พูดตอบกลับ | **System.Speech** (TTS) |
| UI | Windows Forms (.NET 6) |

---

## ขั้นตอนติดตั้ง

### 1. ความต้องการระบบ
- Windows 10/11
- Visual Studio 2022 (หรือ VS Code + .NET 6 SDK)
- ไมโครโฟนที่ใช้งานได้

### 2. เปิดโปรเจกต์
```
เปิดไฟล์  VoiceAuthentication.csproj  ด้วย Visual Studio 2022
```

### 3. Restore NuGet Packages
Visual Studio จะ restore อัตโนมัติ หรือรันคำสั่ง:
```bash
dotnet restore
```

### 4. Build & Run
```
กด F5  หรือ  dotnet run
```

---

## โครงสร้างโปรเจกต์

```
VoiceAuthentication/
├── Program.cs              ← Entry point
├── Form1.cs                ← Logic หลัก (MFCC, Record, Match)
├── Form1.Designer.cs       ← UI Layout (auto-generated style)
├── VoiceAuthentication.csproj
├── VoiceDB/                ← สร้างอัตโนมัติ – เก็บไฟล์ .wav ของแต่ละคน
│   ├── Somchai.wav
│   ├── Malee.wav
│   └── ...
└── temp_verify.wav         ← ไฟล์ชั่วคราว (ลบอัตโนมัติเมื่อปิดโปรแกรม)
```

---

## วิธีใช้งาน

### ลงทะเบียนเสียง (Enroll)
1. พิมพ์ชื่อในช่อง **txtName** (ภาษาอังกฤษ เช่น `Somchai`)
2. กดปุ่ม **⏺ บันทึกเสียง 5 วินาที**
3. พูดให้ชัดเจนเป็นเวลา 5 วินาที
4. ระบบจะบันทึกไฟล์ `VoiceDB/Somchai.wav`

### พิสูจน์ตัวตน (Verify)
1. กดปุ่ม **🎙 พิสูจน์ตัวตน (5 วินาที)**
2. พูดให้ชัดเจนเป็นเวลา 5 วินาที
3. ระบบดึง MFCC → เปรียบเทียบกับฐานข้อมูล → แสดงชื่อ + พูดออกลำโพง

### ดูรายชื่อในระบบ
กดปุ่ม **📋 แสดงรายชื่อในฐานข้อมูล**

---

## การปรับแต่ง

| ค่า | ตำแหน่งในโค้ด | คำอธิบาย |
|---|---|---|
| `MATCH_THRESHOLD` | `Form1.cs` line ~20 | ค่า threshold (ต่ำ = เข้มงวดมากขึ้น) |
| `RECORD_SECONDS` | `Form1.cs` line ~18 | ระยะเวลาบันทึกเสียง |
| `MFCC_COEFFS` | `Form1.cs` line ~19 | จำนวน coefficients (13 = มาตรฐาน) |
| `SAMPLE_RATE` | `Form1.cs` line ~17 | อัตรา sampling (16000 Hz) |

---

## หลักการทำงาน (MFCC Pipeline)

```
WAV File
   ↓
Pre-emphasis + Framing (25ms frame, 10ms hop)
   ↓
FFT  (512 points)
   ↓
Mel Filter Bank (26 filters)
   ↓
Log Energy
   ↓
DCT  → 13 MFCC Coefficients per frame
   ↓
Flatten all frames → Feature Vector
   ↓
Cepstral Mean Subtraction (normalisation)
   ↓
Euclidean Distance vs DB vectors
   ↓
Best match < THRESHOLD → Authenticated ✅
```

---

## ข้อจำกัด & แนวทางพัฒนาต่อ

- **ความแม่นยำ**: ตัวอย่างนี้ใช้ Euclidean Distance แบบง่าย – ระบบจริงควรใช้ **DTW** หรือ **GMM-UBM**
- **Security**: ระบบนี้เป็น demo เท่านั้น ไม่ควรใช้ในระบบ production โดยไม่เพิ่ม anti-spoofing
- **Multi-session averaging**: ลงทะเบียนหลายรอบแล้วเฉลี่ย feature เพื่อเพิ่มความแม่นยำ
- **Database encryption**: เข้ารหัสไฟล์ใน VoiceDB ก่อน deploy จริง
