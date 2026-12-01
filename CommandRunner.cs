using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace WindowsOptimizer
{
    public class CommandResult
    {
        public string Command { get; set; } = string.Empty;
        public int ExitCode { get; set; }
        public string Output { get; set; } = string.Empty;
        public bool Success => ExitCode == 0;
    }

    /// <summary>
    /// Runs commands in the background (no windows). Output is captured but
    /// NOT shown to the user.
    ///   - "ps:..."  -> runs as a PowerShell script (Base64-encoded, no quoting problems)
    ///   - everything else -> runs through cmd.exe
    /// The app is already elevated (see App.xaml.cs).
    /// </summary>
    public static class CommandRunner
    {
        public static async Task<CommandResult> RunAsync(string command)
        {
            var result = new CommandResult { Command = command };
            var output = new StringBuilder();

            ProcessStartInfo startInfo;
            if (command.StartsWith("ps:", StringComparison.OrdinalIgnoreCase))
            {
                var script = "$ErrorActionPreference='Stop'; " + command.Substring(3);
                var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
                startInfo = new ProcessStartInfo("powershell.exe",
                    $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encoded}");
            }
            else
            {
                startInfo = new ProcessStartInfo("cmd.exe", $"/c {command}");
            }

            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.RedirectStandardInput = true;
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;

            try
            {
                using var process = new Process { StartInfo = startInfo };
                process.OutputDataReceived += (_, e) => { if (e.Data != null) output.AppendLine(e.Data); };
                process.ErrorDataReceived += (_, e) => { if (e.Data != null) output.AppendLine(e.Data); };

                process.Start();
                process.StandardInput.Close(); // prevents commands from waiting for input
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                await process.WaitForExitAsync();

                result.ExitCode = process.ExitCode;
                result.Output = output.ToString();
            }
            catch (Exception ex)
            {
                result.ExitCode = -1;
                result.Output = ex.Message;
            }

            return result;
        }
    }
}
