<h1 align="center">FC Optimizer</h1>

<p align="center"><b>A modern, dark-themed Windows optimization tool for gamers and power users.</b><br>
Faster Windows, higher FPS, lower ping, cleaner system, more privacy. All in one window.</p>

<p align="center">
  <img alt="Status" src="https://img.shields.io/badge/status-BETA-orange?style=for-the-badge">
  <img alt="Platform" src="https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-0078D4?style=for-the-badge&logo=windows&logoColor=white">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white">
  <img alt="WPF" src="https://img.shields.io/badge/UI-WPF-7C5CFF?style=for-the-badge">
  <img alt="Languages" src="https://img.shields.io/badge/languages-PT%20%7C%20ES%20%7C%20FR%20%7C%20EN-3DDC97?style=for-the-badge">
</p>

<p align="center">
  <a href="https://fc-cloud.vercel.app/">Website</a> ·
  <a href="https://discord.gg/We6xFMA8uY">Discord</a> ·
  <a href="../../releases">Download</a> ·
  <a href="../../issues">Report a bug</a>
</p>

---

> [!WARNING]
> **FC Optimizer is in BETA.**
> The project is still under active development and may contain bugs or unfinished features.
> Some updates and parts of the code are written with the help of **artificial intelligence (AI)**, so
> they may **not always work as well as expected**. Review what you apply, create a restore point, and
> use the app **at your own risk**.

---

## What does it do?

FC Optimizer applies a curated list of Windows tweaks with a single click. You pick the optimizations you
want, press **Apply**, and the app runs everything silently in the background. No command windows, no
scripts to copy and paste. Each optimization has a plain-language name and description so you know exactly
what it changes.

### Categories

| Category | What you get |
|---|---|
| **Performance** | Maximum Performance power plan, Power Throttling, hibernation, Windows Search, SysMain, visual effects, startup delay, background apps, CPU priority, NTFS tuning |
| **FPS & Games** | Game Mode, Game DVR / Game Bar, fullscreen optimisations, windowed game optimisations, GPU scheduling, multimedia priority, system timer, mouse acceleration |
| **Network & Ping** | TCP/IP tuning, Nagle's algorithm, QoS bandwidth, Cloudflare DNS, flush DNS / renew IP, Winsock reset |
| **Cleanup & Maintenance** | Temp files, Prefetch, Windows Update cache, shader caches, Recycle Bin, error reports, drive optimisation, Compact OS, DISM, SFC, WinGet updates |
| **Privacy** | Telemetry, advertising ID, suggestions and ads, activity history, error reporting |
| **Advanced** | Memory management, disk check, DEP and EFS (marked **RISK**) |

---

## Features

- **Fully custom dark interface** with hand-made vector icons
- **Silent execution**: commands run in the background and are never shown
- **Restore point**: optionally created automatically before applying anything
- **Badges on every optimization**: `RESTART` (needs a reboot) and `RISK` (reduces Windows protections)
- **Live progress** and a status log while optimizations are applied
- **Automatic administrator elevation** (UAC prompt on launch)
- **4 languages**, switchable instantly from the sidebar:

| Code | Language |
|---|---|
| `PT` | Portuguese (Portugal) |
| `ES` | Spanish (Spain) |
| `FR` | French (France) |
| `EN` | English (United Kingdom) |

---

## Getting started

### Download

1. Go to the [**Releases**](../../releases) page.
2. Download `WindowsOptimizer.exe`.
3. Run it and accept the Windows (UAC) prompt.

> Windows SmartScreen may show a warning because the app is not digitally signed. This is normal for
> small open projects. The full source code is available here so you can check it yourself.

### Build from source

Requirements: **Windows 10/11** and the **.NET 8 SDK**.

```bash
git clone https://github.com/<your-user>/<your-repo>.git
cd <your-repo>
dotnet build
dotnet run
```

Create a standalone `.exe`:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The result is in `bin/Release/net8.0-windows/win-x64/publish/`.

---

## Safety

- Always keep **"Create a restore point before applying"** enabled the first time.
- Read the description of every option. Anything marked **RISK** lowers Windows protections.
- Some tweaks only take full effect after a **restart**.
- Not every tweak exists on every Windows version, so some items may show as **Partial**.
- Results depend on your hardware. Gains are not guaranteed.

---

## Project structure

| File | Purpose |
|---|---|
| `App.xaml` / `App.xaml.cs` | Loads the theme and icons, requests administrator rights |
| `MainWindow.xaml` / `.cs` | Main interface |
| `DialogWindow.xaml` / `.cs` | Custom dialogs |
| `Theme.xaml` | Styles (colours, buttons, switches, cards, scrollbars) |
| `Icons.xaml` | Vector icons |
| `OptimizationItem.cs` | Data model |
| `OptimizationCatalog.cs` | **List of optimizations: edit here to add or remove items** |
| `CommandRunner.cs` | Runs cmd and PowerShell commands in the background |
| `Localization.cs` / `Strings.cs` / `ItemTranslations.cs` | Language selector, interface texts and optimization translations |

### Adding an optimization

In `OptimizationCatalog.cs`:

```csharp
yield return I(c, "Short name",
    "Description shown in the UI.",
    new[] { "command 1", "command 2" },   // prefix with "ps:" for PowerShell
    restart: false, risky: false);
```

Then add its translations in `ItemTranslations.cs`, using the English name as the key.

---

## Contributing

Bug reports, ideas and pull requests are welcome. Since this is a beta, please open an
[issue](../../issues) describing your Windows version and what happened. You can also join the
[Discord](https://discord.gg/We6xFMA8uY).

---

## Disclaimer

FC Optimizer modifies system settings, services and the registry. It is provided **"as is"**, without
warranty of any kind. The authors are not responsible for any damage, data loss or instability caused by
its use. Parts of this project are developed with the assistance of AI and may contain mistakes.

<p align="center">Made with C# and WPF · <a href="https://fc-cloud.vercel.app/">Website</a> · <a href="https://discord.gg/We6xFMA8uY">Discord</a></p>
