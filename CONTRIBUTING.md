# 🤝 Contributing Guide

ขอบคุณที่สนใจมีส่วนร่วมในโปรเจกต์นี้ครับ!  
กรุณาอ่านแนวทางต่อไปนี้ก่อนเริ่มพัฒนา

---

## 📋 ขั้นตอนการ Contribute

### 1. Fork & Clone

```bash
# Fork โปรเจกต์บน GitHub ก่อน แล้ว clone
git clone https://github.com/YOUR_USERNAME/VoiceAuthentication.git
cd VoiceAuthentication
```

### 2. สร้าง Branch ใหม่

ตั้งชื่อ branch ให้สื่อความหมาย:

```bash
# Feature ใหม่
git checkout -b feature/dtw-distance

# แก้ bug
git checkout -b fix/progress-bar-crash

# ปรับปรุง docs
git checkout -b docs/update-readme
```

### 3. พัฒนาและ Test

```bash
dotnet build
dotnet run
```

ตรวจสอบว่า:
- Build ผ่านโดยไม่มี error
- ฟีเจอร์ Enroll / Verify ทำงานได้ปกติ
- ไม่มี resource leak (WaveInEvent, WaveFileWriter ถูก dispose)

### 4. Commit

ใช้รูปแบบ [Conventional Commits](https://www.conventionalcommits.org/):

```bash
# รูปแบบ
git commit -m "type: สิ่งที่เปลี่ยนแปลง"

# ตัวอย่าง
git commit -m "feat: add DTW distance comparison"
git commit -m "fix: prevent crash when VoiceDB is empty"
git commit -m "docs: update installation steps in README"
git commit -m "refactor: extract MFCC logic to separate class"
```

| Type | ใช้เมื่อ |
|---|---|
| `feat` | เพิ่มฟีเจอร์ใหม่ |
| `fix` | แก้ไข bug |
| `docs` | แก้ไขเอกสาร |
| `refactor` | ปรับโครงสร้างโค้ด (ไม่เปลี่ยน behavior) |
| `style` | จัดรูปแบบโค้ด (whitespace, formatting) |
| `test` | เพิ่ม/แก้ไข test |
| `chore` | งานที่ไม่ใช่โค้ด (update .gitignore, dependencies) |

### 5. Push & Pull Request

```bash
git push origin feature/your-feature-name
```

แล้วเปิด Pull Request บน GitHub พร้อมกรอก:
- สิ่งที่เปลี่ยนแปลง
- วิธีทดสอบ
- Screenshot (ถ้ามี UI เปลี่ยน)

---

## 🐛 การรายงาน Bug

ใช้ [Bug Report Template](.github/ISSUE_TEMPLATE/bug_report.md) แล้วระบุ:
- ขั้นตอนที่ทำให้เกิด bug
- สิ่งที่คาดว่าจะเกิด vs สิ่งที่เกิดจริง
- OS, .NET version, Visual Studio version

---

## 💡 การขอฟีเจอร์ใหม่

ใช้ [Feature Request Template](.github/ISSUE_TEMPLATE/feature_request.md) แล้วอธิบาย:
- ปัญหาที่ต้องการแก้
- วิธีแก้ที่เสนอ
- ทางเลือกอื่นที่พิจารณาแล้ว

---

## 📐 มาตรฐานโค้ด

- ใช้ **C# naming conventions** (PascalCase สำหรับ method/class, camelCase สำหรับ local variable)
- ตั้งชื่อ private field ขึ้นต้นด้วย `_` เช่น `_waveIn`, `_dbPath`
- เขียน XML comment สำหรับ public/private method ที่ซับซ้อน
- ทุก `IDisposable` ต้อง dispose อย่างถูกต้อง
- หลีกเลี่ยง magic number ให้ใช้ `const` แทน

---

## 🚫 สิ่งที่ไม่รับ PR

- โค้ดที่ break existing functionality
- ไฟล์ `bin/`, `obj/`, `VoiceDB/` ใน commit
- API Key หรือ sensitive data ใดๆ
- โค้ดที่ไม่ผ่าน build
