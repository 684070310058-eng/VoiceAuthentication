# Changelog

รูปแบบตาม [Keep a Changelog](https://keepachangelog.com/en/1.0.0/)  
โปรเจกต์นี้ใช้ [Semantic Versioning](https://semver.org/)

---

## [Unreleased]

### Planned
- DTW (Dynamic Time Warping) distance สำหรับเปรียบเทียบเสียงแม่นยำกว่า
- Multi-session enrollment (บันทึกหลายรอบแล้ว average features)
- Unit tests สำหรับ MFCC pipeline
- Anti-spoofing: ตรวจจับเสียงที่เล่นจากไฟล์
- Export/Import VoiceDB (backup & restore)

---

## [1.0.0] - 2026-04-14

### Added
- ระบบ Enroll บันทึกเสียง 5 วินาที บันทึกเป็น `.wav` ใน `VoiceDB/`
- ระบบ Verify พิสูจน์ตัวตนด้วยการเปรียบเทียบ MFCC
- MFCC Feature Extraction ด้วย NWaves (13 coefficients, 25ms frame, 10ms hop)
- Cepstral Mean Subtraction สำหรับ normalize เสียง
- Euclidean Distance (normalised) สำหรับเปรียบเทียบ feature vector
- TTS feedback ด้วย System.Speech พูดผลการพิสูจน์ตัวตน
- Progress Bar แสดงเวลาที่เหลือขณะบันทึก
- List DB แสดงรายชื่อทุกคนในฐานข้อมูล
- Thread-safe UI ด้วย `InvokeRequired`
- Auto cleanup ไฟล์ชั่วคราว `temp_verify.wav` เมื่อปิดโปรแกรม
- `.gitignore` สำหรับ C# .NET projects
- README, LICENSE (MIT), CONTRIBUTING, CHANGELOG
- GitHub templates: Bug Report, Feature Request, Pull Request
- CI workflow: Auto build check บน push/pull request

### Technical Stack
- .NET 9.0 Windows Forms
- NAudio 2.2.1
- NWaves 0.9.5
- System.Speech 9.0.0

---

[Unreleased]: https://github.com/YOUR_USERNAME/VoiceAuthentication/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/YOUR_USERNAME/VoiceAuthentication/releases/tag/v1.0.0
