using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Windows;

namespace WindowsOptimizer
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Loc.Instance.Load(); // saved language, or the Windows language

            // If not running as administrator, relaunch itself with "Run as administrator".
            if (!IsAdministrator())
            {
                RelaunchAsAdministrator();
                Shutdown();
                return;
            }

            new MainWindow().Show();
        }

        private static bool IsAdministrator()
        {
            using var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        }

        private static void RelaunchAsAdministrator()
        {
            try
            {
                var exe = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule!.FileName;
                var args = Environment.GetCommandLineArgs();

                var psi = new ProcessStartInfo
                {
                    FileName = exe,
                    UseShellExecute = true,
                    Verb = "runas",
                    WorkingDirectory = AppContext.BaseDirectory
                };

                // In case it is running through "dotnet WindowsOptimizer.dll"
                if (Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
                    psi.Arguments = string.Join(" ", args.Select(a => $"\"{a}\""));
                else
                    psi.Arguments = string.Join(" ", args.Skip(1).Select(a => $"\"{a}\""));

                Process.Start(psi);
            }
            catch (Win32Exception)
            {
                MessageBox.Show(Loc.T("App_AdminNeeded"),
                    "FC Optimizer", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
