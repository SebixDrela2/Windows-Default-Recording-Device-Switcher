# 🎧 Windows Default Recording Device Switcher

**AudioSwitcher** is a lightweight Windows tray utility that cycles the system default recording device when you press **F7** — no need to open the Sound settings panel.

[![.NET](https://img.shields.io/badge/.NET-10.0--windows-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

---

## ✨ Features

- **One-key switching** — Press `F7` to cycle through default recording devices; supports multiple devices
- **All three roles synced** — Sets Console, Multimedia, and Communications default devices at once
- **Lives in the tray** — System tray icon with a right-click Exit menu; a balloon tip shows the new device name after each switch
- **Lightweight, no dependencies** — Single WinExe process; no background service, no registry persistence, no installer
- **Safe guardrails** — Windows-only check; clear error message if hotkey registration fails

---

## 📋 Requirements

| Item | Requirement |
|------|-------------|
| OS | Windows 10 / 11 |
| Runtime | .NET 10.0 (Windows target) |
| Build environment | .NET 10 SDK |

> The project targets `net10.0-windows`. Make sure your build and runtime environments match.

---

## 🚀 Quick Start

### Build from source

```bash
git clone https://github.com/SebixDrela2/Windows-Default-Recording-Device-Switcher.git
cd Windows-Default-Recording-Device-Switcher
dotnet build AudioSwitcher.csproj -c Release