# FC Optimizer

A C# / WPF Windows optimization tool with a fully custom dark interface, hand-made vector
icons (including a Discord mark) and no emojis. Commands run silently in the background and
are never shown in the UI, only each optimization's name, description and status.

- Website: https://fc-cloud.vercel.app/
- Discord: https://discord.gg/We6xFMA8uY

## Categories

| Category | Contents |
|---|---|
| Performance | Maximum performance power plan, Power Throttling, hibernation, Search, SysMain, visual effects, NTFS |
| FPS & Games | Game Mode, Game DVR / Game Bar, fullscreen optimizations, GPU scheduling, multimedia priority, timer, mouse acceleration |
| Network & Ping | TCP/IP, Nagle, QoS, Cloudflare DNS, flush DNS / renew IP, Winsock reset |
| Cleanup & Maintenance | Temp, Prefetch, Update cache, shader caches, Recycle Bin, DISM, SFC, WinGet |
| Privacy | Telemetry, advertising ID, suggestions, activity history |
| Advanced | Memory, chkdsk, DEP / EFS (marked RISK) |

Items marked **RESTART** only take full effect after a reboot. When you finish, the app offers
to restart. Before applying, it can create a **restore point**.

## Administrator

The app asks for administrator rights by itself: if it is opened without them, it relaunches
with "Run as administrator" (UAC prompt). Works with F5, `dotnet run` and double-clicking the .exe.

## Languages

The sidebar has a language selector (PT / ES / FR / EN):

| Code | Language |
|---|---|
| PT | Portuguese (Portugal) |
| ES | Spanish (Spain) |
| FR | French (France) |
| EN | English (United Kingdom) |

The whole interface changes instantly, including optimization names and descriptions, dialogs and the log.
The choice is saved in `%AppData%\FC Optimizer\language.txt`; on first run the Windows language is used
(English if it is not one of the four).

- `Localization.cs` - current language, text lookup and saving (`Loc`)
- `Strings.cs` - interface texts (pt, es, fr, en)
- `ItemTranslations.cs` - translated name and description of every optimization

## Styling ("CSS")

WPF does not use CSS. The equivalent files are:

- `Theme.xaml` - colors, buttons, switches, cards, scrollbars, progress bar and icon styles
- `Icons.xaml` - all vector icons (Performance, Gaming, Network, Cleanup, Privacy, Advanced, Website, Discord, title bar)

Change a color once in `Theme.xaml` and the whole app updates. `app.ico` is the app/window icon.

## How to build

1. Delete the old WinForms files (`MainForm.cs`, `Program.cs`) if they are in the same folder.
2. Open `WindowsOptimizer.csproj` in Visual Studio 2022+ and press F5, or run:

```
dotnet build
dotnet run
```

Standalone .exe:

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Requirements: Windows 10/11 and the .NET 8 SDK.

## Project structure

| File | Purpose |
|---|---|
| `App.xaml` / `App.xaml.cs` | Loads the theme and icons, requests administrator rights |
| `Theme.xaml` | Styles (the CSS equivalent) |
| `Icons.xaml` | Vector icons |
| `MainWindow.xaml` / `.cs` | Main interface |
| `DialogWindow.xaml` / `.cs` | Custom dialogs |
| `OptimizationItem.cs` | Data model |
| `OptimizationCatalog.cs` | **List of optimizations: edit here to add or remove items** (English UK text) |
| `Localization.cs` / `Strings.cs` / `ItemTranslations.cs` | Language selector, interface texts and optimization translations |
| `CommandRunner.cs` | Runs commands (cmd and PowerShell) in the background |
| `app.manifest`, `app.ico` | DPI settings and app icon |

## Adding an optimization

In `OptimizationCatalog.cs`, inside one of the categories:

```csharp
yield return I(c, "Short name",
    "Description shown in the UI.",
    new[] { "command 1", "command 2" },   // prefix with "ps:" for PowerShell
    restart: false, risky: false);
```

To translate the new item, add an entry in `ItemTranslations.cs` using the English name as the key
(without one, the English text is shown in every language). New interface texts go in `Strings.cs`.

## Adding an icon

Add a `<Geometry x:Key="IconMyIcon">...path data...</Geometry>` to `Icons.xaml`, then use it with
`<Path Style="{StaticResource NavIcon}" Data="{StaticResource IconMyIcon}"/>`.
