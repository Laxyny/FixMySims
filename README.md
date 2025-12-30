<div align="center">

# 🛠️ FixMySims  
### Smart Mod Diagnostic & Repair Tool for The Sims 4

[![Platform](https://img.shields.io/badge/platform-Windows-blue)](#)
[![Language](https://img.shields.io/badge/language-C%23%20%2F%20.NET-purple)](#)
[![License](https://img.shields.io/badge/license-MIT-green)](#)
[![Status](https://img.shields.io/badge/status-active--development-orange)](#)

**Less crashes. Less guessing. More playing.**

---

[🚀 Download (Coming Soon)](#) •  
[📄 Documentation](#) •  
[🐞 Report a Bug](#) •  
[💡 Feature Request](#)

</div>

---

## 🔍 What is FixMySims?

**FixMySims** is a Windows desktop application designed to **analyze, diagnose, and fix common issues caused by mods in The Sims 4**.

It helps players:
- Find broken or conflicting mods
- Clean unnecessary cache files
- Detect duplicates and outdated content
- Isolate problematic mods efficiently

The goal is not magic — the goal is **clarity, safety, and reliability**.

---

## 🚀 Key Features

### 🔧 Mod Analysis
- Automatic scan of the Sims 4 `Mods` folder
- Detection of:
  - Duplicate mods (hash-based)
  - Broken or unreadable files
  - Mods installed too deep in subfolders
  - Archived mods left as `.zip`, `.rar`, `.7z`
  - Multiple versions of the same mod

### 🧠 Smart Diagnostic Mode
- Binary search diagnostic assistant
- Disable mods in batches to isolate the problematic one
- Guided testing workflow
- Efficient even with hundreds of mods installed

### 🧹 Safe Fixes
- Clean Sims 4 cache files (`localthumbcache.package`, etc.)
- Disable mods safely by moving them to a quarantine folder
- Folder structure correction suggestions
- No destructive actions without user consent

### 📄 Reports & Logs
- Generate detailed diagnostic reports (TXT / JSON)
- Export results for Discord, forums, or Reddit
- Clear logs for transparency and troubleshooting

---

## 🛡️ Safety Philosophy

FixMySims **never deletes files automatically**.

✔ Automatic backups before changes  
✔ Reversible actions  
✔ Dedicated `_Disabled` / `_Quarantine` folders  
✔ Optional **Analysis-Only Mode**

Your mods stay under your control.

---

## 🧰 Technical Stack

| Component | Technology |
|---------|-----------|
| Platform | Windows 10 / 11 |
| Language | C# |
| Framework | .NET |
| UI | WPF |
| Distribution | Standalone `.exe` |
| Updates | Planned (optional auto-update) |

**Why C# / .NET?**  
Stable, performant, native Windows support with long-term maintainability.

---

## 🧪 Supported Files

| File Type | Support | Notes |
|----------|--------|------|
| `.package` | ✅ | Scanned & analyzed |
| `.ts4script` | ✅ | Script mod detection |
| `.zip/.rar/.7z` | ⚠️ | Detected & reported |
| Cache files | ✅ | Cleanable |

---

## 🧭 Roadmap

### ✔ Version 1 (MVP)
- Mods folder scan
- Duplicate detection
- Cache cleaning
- Folder depth validation
- Manual mod disable/enable
- Report generation

### 🚧 Version 2
- Binary diagnostic assistant
- Known-mod compatibility database
- Mod version detection
- Patch-related warnings

### 🧠 Version 3
- Advanced `.package` conflict analysis
- Resource override detection
- Load order suggestions
- Mod profiles (Play / Test / Clean)

---

## ⚠️ Known Limitations

- Not all conflicts can be fixed automatically
- Some mods require updates from their authors
- Sims 4 patches may temporarily break mods
- FixMySims assists — it does not replace mod creators

---

## 🤝 Contributing

Contributions are welcome:
- Bug reports
- Feature suggestions
- Compatibility data
- Documentation improvements

Please open an issue before submitting major changes.

---

## 📜 License

This project is licensed under the **MIT License**.

You are free to:
- Use
- Modify
- Distribute
- Include FixMySims in other projects

As long as the original license and copyright are preserved.

See [`LICENSE`](LICENSE) for full details.

---

## ❤️ Final Note

FixMySims is not a “one-click miracle”.

It is a **reliable diagnostic tool**, built to **explain problems**, **guide users**, and **protect their game environment**.

---

**FixMySims**  
Built for players.  
Designed for stability.
