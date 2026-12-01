using System.Collections.Generic;
using System.Linq;

namespace WindowsOptimizer
{
    /// <summary>
    /// Catalog of every optimization. Add, remove or edit items here.
    /// Commands are never shown in the UI, only the name and description.
    /// Commands starting with "ps:" run in PowerShell, the rest run in cmd.
    /// </summary>
    public static class OptimizationCatalog
    {
        // ---------- helpers ----------
        private static string D(string key, string name, string value) =>
            $"reg add \"{key}\" /v \"{name}\" /t REG_DWORD /d {value} /f";

        private static string S(string key, string name, string value) =>
            $"reg add \"{key}\" /v \"{name}\" /t REG_SZ /d \"{value}\" /f";

        // Best-effort command: never counts as a failure (e.g. stopping a service that is already stopped).
        private static string Soft(string cmd) => cmd + " & exit /b 0";

        private static string[] DisableServices(params string[] names) =>
            names.SelectMany(n => new[]
            {
                Soft($"net stop \"{n}\" /y"),
                $"sc config \"{n}\" start=disabled"
            }).ToArray();

        private const string MM = @"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management";
        private const string MMPre = MM + @"\PrefetchParameters";
        private const string SysProfile = @"HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";
        private const string GameConfig = @"HKCU\System\GameConfigStore";
        private const string GameBar = @"HKCU\Software\Microsoft\GameBar";
        private const string CDM = @"HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";

        private static OptimizationItem I(OptimizationCategory cat, string name, string desc, string[] cmds,
            bool restart = false, bool risky = false) =>
            new OptimizationItem(cat, name, desc, cmds, restart, risky);

        public static List<OptimizationItem> GetAll()
        {
            var list = new List<OptimizationItem>();
            list.AddRange(Performance());
            list.AddRange(Gaming());
            list.AddRange(Network());
            list.AddRange(Cleanup());
            list.AddRange(Privacy());
            list.AddRange(Advanced());
            return list;
        }

        // ============================ PERFORMANCE ============================
        private static IEnumerable<OptimizationItem> Performance()
        {
            const OptimizationCategory c = OptimizationCategory.Performance;

            yield return I(c, "Power plan: Maximum Performance",
                "Activates the Ultimate Performance plan and disables CPU throttling, core parking, USB selective suspend and PCIe power saving.",
                new[]
                {
                    Soft("powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61"),
                    "powercfg -setactive e9a42b02-d5df-448d-aa00-03f14749eb61",
                    "powercfg -setacvalueindex scheme_current sub_processor PROCTHROTTLEMIN 100",
                    "powercfg -setacvalueindex scheme_current sub_processor CPMINCORES 100",
                    "powercfg -setacvalueindex scheme_current 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0",
                    "powercfg -setacvalueindex scheme_current 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 0",
                    "powercfg -setactive scheme_current"
                });

            yield return I(c, "Disable Power Throttling",
                "Stops Windows from lowering the performance of background apps to save power.",
                new[] { D(@"HKLM\SYSTEM\CurrentControlSet\Control\Power\PowerThrottling", "PowerThrottlingOff", "1") });

            yield return I(c, "Disable hibernation",
                "Frees several GB of disk space (hiberfil.sys). Fast Startup will no longer be available.",
                new[] { "powercfg -h off" });

            yield return I(c, "Disable indexing (Windows Search)",
                "Stops the service that indexes files in the background, reducing disk and CPU usage. File Explorer searches become slower.",
                DisableServices("WSearch"));

            yield return I(c, "Disable SysMain (Superfetch)",
                "Recommended on SSDs. On mechanical hard drives it can slow down app launches.",
                DisableServices("SysMain"));

            yield return I(c, "Reduce visual effects and animations",
                "Turns off transparency and animations for windows, the taskbar and menus for a snappier interface.",
                new[]
                {
                    D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", "0"),
                    D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", "2"),
                    D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarAnimations", "0"),
                    S(@"HKCU\Control Panel\Desktop\WindowMetrics", "MinAnimate", "0"),
                    S(@"HKCU\Control Panel\Desktop", "MenuShowDelay", "0")
                });

            yield return I(c, "Remove startup app delay",
                "Removes the artificial delay Windows adds to startup apps after sign-in.",
                new[] { D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", "0") });

            yield return I(c, "Disable background apps",
                "Prevents Microsoft Store apps from running in the background and using CPU and RAM.",
                new[] { D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", "1") });

            yield return I(c, "Foreground app CPU priority",
                "Gives scheduling priority to the program or game you are using.",
                new[] { D(@"HKLM\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", "38") },
                restart: true);

            yield return I(c, "Optimise NTFS file system",
                "Stops updating last-access timestamps and creating 8.3 short names, and lets NTFS use more memory for internal structures. Fewer disk writes.",
                new[]
                {
                    "fsutil behavior set disablelastaccess 1",
                    "fsutil behavior set disable8dot3 1",
                    "fsutil behavior set memoryusage 2"
                },
                restart: true);
        }

        // ============================ FPS & GAMES ============================
        private static IEnumerable<OptimizationItem> Gaming()
        {
            const OptimizationCategory c = OptimizationCategory.Gaming;

            yield return I(c, "Enable Game Mode",
                "Windows prioritises the game in the foreground and keeps background tasks such as updates from interrupting it.",
                new[]
                {
                    D(GameBar, "AllowAutoGameMode", "1"),
                    D(GameBar, "AutoGameModeEnabled", "1")
                });

            yield return I(c, "Disable background recording (Game DVR)",
                "Removes automatic clip recording that uses GPU, CPU and disk while you play.",
                new[]
                {
                    D(GameConfig, "GameDVR_Enabled", "0"),
                    D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", "0"),
                    D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", "0")
                });

            yield return I(c, "Disable Xbox Game Bar",
                "Turns off the Game Bar overlay and its shortcuts, freeing resources and avoiding pop-ups during games.",
                new[]
                {
                    D(GameBar, "ShowStartupPanel", "0"),
                    D(GameBar, "UseNexusForGameBarEnabled", "0"),
                    D(GameBar, "GamePanelStartupTipIndex", "3")
                });

            yield return I(c, "Disable fullscreen optimisations",
                "Runs games in true exclusive fullscreen for lower input lag and steadier frame times.",
                new[]
                {
                    D(GameConfig, "GameDVR_FSEBehaviorMode", "2"),
                    D(GameConfig, "GameDVR_HonorUserFSEBehaviorMode", "1"),
                    D(GameConfig, "GameDVR_FSEBehavior", "2"),
                    D(GameConfig, "GameDVR_DXGIHonorFSEWindowsCompatible", "1")
                });

            yield return I(c, "Windowed game optimisations",
                "Enables DirectX's most efficient presentation model for windowed and borderless games.",
                new[] { S(@"HKCU\Software\Microsoft\DirectX\UserGpuPreferences", "DirectXUserGlobalSettings", "SwapEffectUpgradeEnable=1;") });

            yield return I(c, "Hardware-accelerated GPU scheduling",
                "The GPU manages its own video memory, lowering CPU load and latency. Requires a compatible GPU and drivers.",
                new[] { D(@"HKLM\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", "2") },
                restart: true);

            yield return I(c, "Maximum priority for games (multimedia)",
                "Removes resource limits for the foreground and raises the CPU and GPU priority of game tasks.",
                new[]
                {
                    D(SysProfile, "SystemResponsiveness", "0"),
                    D(SysProfile, "NetworkThrottlingIndex", "4294967295"),
                    D(SysProfile + @"\Tasks\Games", "GPU Priority", "8"),
                    D(SysProfile + @"\Tasks\Games", "Priority", "6"),
                    S(SysProfile + @"\Tasks\Games", "Scheduling Category", "High"),
                    S(SysProfile + @"\Tasks\Games", "SFIO Priority", "High")
                },
                restart: true);

            yield return I(c, "Optimise system timer (lower latency)",
                "Disables Dynamic Tick and uses the platform clock, which can reduce input latency and micro-stutter on some systems.",
                new[]
                {
                    "bcdedit /set disabledynamictick yes",
                    "bcdedit /set useplatformtick yes",
                    Soft("bcdedit /deletevalue useplatformclock")
                },
                restart: true);

            yield return I(c, "Global timer resolution",
                "Lets each application request its own timer resolution (Windows 11), improving frame pacing.",
                new[] { D(@"HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\kernel", "GlobalTimerResolutionRequests", "1") },
                restart: true);

            yield return I(c, "Disable mouse acceleration",
                "1:1 mouse movement with no acceleration, ideal for shooters. Applies after you sign out and back in.",
                new[]
                {
                    S(@"HKCU\Control Panel\Mouse", "MouseSpeed", "0"),
                    S(@"HKCU\Control Panel\Mouse", "MouseThreshold1", "0"),
                    S(@"HKCU\Control Panel\Mouse", "MouseThreshold2", "0")
                },
                restart: true);
        }

        // ============================ NETWORK ============================
        private static IEnumerable<OptimizationItem> Network()
        {
            const OptimizationCategory c = OptimizationCategory.Network;

            yield return I(c, "Optimise TCP/IP",
                "Tunes auto-tuning, congestion control and RSS, and disables timestamps and ECN for more responsive connections.",
                new[]
                {
                    "netsh int tcp set global autotuninglevel=normal",
                    "netsh int tcp set supplemental Internet congestionprovider=ctcp",
                    "netsh int tcp set heuristics disabled",
                    "netsh int tcp set global rss=enabled",
                    "netsh int tcp set global timestamps=disabled",
                    "netsh int tcp set global ecncapability=disabled"
                });

            yield return I(c, "Lower ping: disable Nagle's algorithm",
                "Sends packets immediately instead of batching them, reducing latency in online games.",
                new[]
                {
                    @"ps:Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces' | ForEach-Object { New-ItemProperty -Path $_.PSPath -Name TcpAckFrequency -Value 1 -PropertyType DWord -Force | Out-Null; New-ItemProperty -Path $_.PSPath -Name TCPNoDelay -Value 1 -PropertyType DWord -Force | Out-Null }"
                },
                restart: true);

            yield return I(c, "Unlock reserved bandwidth (QoS)",
                "Removes the bandwidth limit Windows reserves for QoS traffic.",
                new[] { D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\Psched", "NonBestEffortLimit", "0") });

            yield return I(c, "Fast DNS (Cloudflare 1.1.1.1)",
                "Sets 1.1.1.1 / 1.0.0.1 as DNS on active connections for faster, more private name resolution.",
                new[]
                {
                    @"ps:Get-NetAdapter | Where-Object { $_.Status -eq 'Up' } | ForEach-Object { Set-DnsClientServerAddress -InterfaceIndex $_.ifIndex -ServerAddresses ('1.1.1.1','1.0.0.1') }",
                    "ipconfig /flushdns"
                });

            yield return I(c, "Flush DNS and renew IP",
                "Clears the DNS cache and renews your IP address. Your connection drops for a few seconds.",
                new[] { "ipconfig /flushdns", "ipconfig /release", "ipconfig /renew" });

            yield return I(c, "Reset Winsock and IP stack",
                "Fixes connection, lag and DNS problems by resetting the network stack to defaults.",
                new[] { "netsh winsock reset", "netsh int ip reset" },
                restart: true);
        }

        // ============================ CLEANUP & MAINTENANCE ============================
        private static IEnumerable<OptimizationItem> Cleanup()
        {
            const OptimizationCategory c = OptimizationCategory.Cleanup;

            yield return I(c, "Clear temporary files",
                "Deletes the contents of the user and Windows temp folders.",
                new[]
                {
                    Soft("del /q/f/s \"%TEMP%\\*\""),
                    Soft("for /d %i in (\"%TEMP%\\*\") do @rd /s /q \"%i\""),
                    Soft("del /q/f/s \"C:\\Windows\\Temp\\*\""),
                    Soft("for /d %i in (\"C:\\Windows\\Temp\\*\") do @rd /s /q \"%i\"")
                });

            yield return I(c, "Clear Prefetch",
                "Deletes old Windows prefetch files.",
                new[] { Soft("del /q/f/s \"C:\\Windows\\Prefetch\\*\"") });

            yield return I(c, "Clear Windows Update cache",
                "Stops the service, deletes downloaded updates and starts it again.",
                new[]
                {
                    Soft("net stop wuauserv /y"),
                    Soft("del /f /s /q \"C:\\Windows\\SoftwareDistribution\\Download\\*\""),
                    Soft("net start wuauserv")
                });

            yield return I(c, "Clear shader caches (DirectX / NVIDIA)",
                "Deletes shader caches. Fixes stutter caused by corrupted caches; games rebuild them on first launch.",
                new[]
                {
                    Soft("del /q/f/s \"%LOCALAPPDATA%\\D3DSCache\\*\""),
                    Soft("del /q/f/s \"%LOCALAPPDATA%\\NVIDIA\\DXCache\\*\""),
                    Soft("del /q/f/s \"%LOCALAPPDATA%\\NVIDIA\\GLCache\\*\"")
                });

            yield return I(c, "Empty Recycle Bin",
                "Permanently deletes everything in the Recycle Bin.",
                new[] { "ps:Clear-RecycleBin -Force" });

            yield return I(c, "Clear error reports and Delivery Optimisation",
                "Removes old error reports and the update-sharing cache.",
                new[]
                {
                    Soft("del /q/f/s \"C:\\ProgramData\\Microsoft\\Windows\\WER\\ReportQueue\\*\""),
                    Soft("del /q/f/s \"C:\\ProgramData\\Microsoft\\Windows\\WER\\ReportArchive\\*\""),
                    "ps:Delete-DeliveryOptimizationCache -Force"
                });

            yield return I(c, "Optimise drive C:",
                "Runs the Windows optimiser (TRIM on SSDs, defragmentation on HDDs).",
                new[] { "defrag C: /O" });

            yield return I(c, "Enable Compact OS",
                "Compresses system files to save disk space.",
                new[] { "compact.exe /CompactOS:always" });

            yield return I(c, "Clean up old Windows components (DISM)",
                "Removes superseded component versions and frees space. May take a few minutes.",
                new[] { "DISM /Online /Cleanup-Image /StartComponentCleanup" });

            yield return I(c, "Repair system image (DISM RestoreHealth)",
                "Scans and repairs the Windows component store. May take a long time.",
                new[] { "DISM /Online /Cleanup-Image /RestoreHealth" });

            yield return I(c, "Verify system files (SFC)",
                "Scans and repairs corrupted protected Windows files. May take a long time.",
                new[] { "sfc /scannow" });

            yield return I(c, "Update all apps (WinGet)",
                "Updates every program installed through the Windows Package Manager.",
                new[] { "winget upgrade --all --silent --accept-source-agreements --accept-package-agreements" });
        }

        // ============================ PRIVACY ============================
        private static IEnumerable<OptimizationItem> Privacy()
        {
            const OptimizationCategory c = OptimizationCategory.Privacy;

            yield return I(c, "Disable telemetry services",
                "Stops and disables DiagTrack and dmwappushservice, which collect and send usage data.",
                DisableServices("DiagTrack", "dmwappushservice"));

            yield return I(c, "Minimum telemetry",
                "Sets the Windows diagnostic data level to the lowest allowed.",
                new[] { D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", "0") });

            yield return I(c, "Disable advertising ID",
                "Stops apps from using an identifier to show personalised ads.",
                new[] { D(@"HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", "0") });

            yield return I(c, "Disable Windows suggestions and ads",
                "Removes Start menu suggestions, promotional notifications and silent installation of sponsored apps.",
                new[]
                {
                    D(CDM, "SubscribedContent-338388Enabled", "0"),
                    D(CDM, "SubscribedContent-338389Enabled", "0"),
                    D(CDM, "SubscribedContent-353694Enabled", "0"),
                    D(CDM, "SubscribedContent-353696Enabled", "0"),
                    D(CDM, "SystemPaneSuggestionsEnabled", "0"),
                    D(CDM, "SilentInstalledAppsEnabled", "0"),
                    D(CDM, "SoftLandingEnabled", "0")
                });

            yield return I(c, "Disable activity history",
                "Stops Windows from storing and syncing your activity history.",
                new[]
                {
                    D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "EnableActivityFeed", "0"),
                    D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", "0"),
                    D(@"HKLM\SOFTWARE\Policies\Microsoft\Windows\System", "UploadUserActivities", "0")
                });

            yield return I(c, "Disable Windows error reporting",
                "Stops the error reporting service and prevents crash data from being sent to Microsoft.",
                new[] { D(@"HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting", "Disabled", "1") }
                    .Concat(DisableServices("WerSvc")).ToArray());
        }

        // ============================ ADVANCED (RESTART / RISK) ============================
        private static IEnumerable<OptimizationItem> Advanced()
        {
            const OptimizationCategory c = OptimizationCategory.Advanced;

            yield return I(c, "Optimise memory management",
                "Keeps the page file at shutdown, prevents kernel paging, enables the large system cache and turns off Prefetcher/Superfetch. Recommended with 16 GB of RAM or more.",
                new[]
                {
                    D(MM, "ClearPageFileAtShutdown", "0"),
                    D(MM, "DisablePagingExecutive", "1"),
                    D(MM, "LargeSystemCache", "1"),
                    D(MMPre, "EnablePrefetcher", "0"),
                    D(MMPre, "EnableSuperfetch", "0")
                },
                restart: true);

            yield return I(c, "Check disk C: on next boot",
                "Schedules a full scan for errors and bad sectors. It can take a long time during startup.",
                new[] { "echo y|chkdsk C: /f /r /x" },
                restart: true);

            yield return I(c, "Disable DEP / NX",
                "Turns off Data Execution Prevention. Weakens protection against malware and brings almost no real gains. Only for users who know what they are doing.",
                new[] { "bcdedit /set nx AlwaysOff" },
                restart: true, risky: true);

            yield return I(c, "Disable NTFS encryption (EFS)",
                "Prevents use of the Encrypting File System on this computer. Files that are already encrypted may stop opening.",
                new[] { D(@"HKLM\SYSTEM\CurrentControlSet\Control\FileSystem", "NtfsDisableEncryption", "1") },
                restart: true, risky: true);
        }
    }
}
