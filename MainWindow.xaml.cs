using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

namespace WindowsOptimizer
{
    public partial class MainWindow : Window
    {
        private const string WebsiteUrl = "https://fc-cloud.vercel.app/";
        private const string DiscordUrl = "https://discord.gg/We6xFMA8uY";

        private readonly List<OptimizationItem> _all = OptimizationCatalog.GetAll();
        private OptimizationCategory _current = OptimizationCategory.Performance;
        private bool _busy;
        private bool _ready; // true once the constructor has finished (ignores startup Checked events)
        private Func<string> _status = () => Loc.T("Status_Ready"); // re-evaluated when the language changes

        public MainWindow()
        {
            InitializeComponent();

            foreach (var item in _all)
            {
                item.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(OptimizationItem.IsSelected)) UpdateSelectedCount();
                };
            }

            StateChanged += (_, _) =>
            {
                // With WindowChrome a maximized window overflows the screen by ~8px; compensate here.
                RootBorder.Margin = WindowState == WindowState.Maximized ? new Thickness(8) : new Thickness(0);
                MaxIcon.Data = (Geometry)FindResource(WindowState == WindowState.Maximized ? "IconRestore" : "IconMaximize");
            };

            // Select the chip of the current language (Lang_Checked is ignored until _ready = true).
            foreach (var chip in LangPanel.Children.OfType<RadioButton>())
                chip.IsChecked = chip.Tag as string == Loc.Instance.Language.ToString();

            SetStatus(() => Loc.T("Status_Ready"));
            NavPerformance.IsChecked = true; // triggers Nav_Checked -> ShowCategory
            AppendLog(Loc.T("Log_Ready"));
            _ready = true;
        }

        // ============================ Language ============================
        private void Lang_Checked(object sender, RoutedEventArgs e)
        {
            if (!_ready) return;

            if (sender is RadioButton rb && rb.Tag is string tag &&
                Enum.TryParse<AppLanguage>(tag, out var language))
            {
                Loc.Instance.SetLanguage(language); // XAML bindings update by themselves
                foreach (var item in _all) item.RefreshLanguage();
                ShowHeader(_current);
                UpdateSelectedCount();
                StatusText.Text = _status();
            }
        }

        private void SetStatus(Func<string> status)
        {
            _status = status;
            StatusText.Text = status();
        }

        // ============================ Navigation ============================
        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tag &&
                Enum.TryParse<OptimizationCategory>(tag, out var category))
            {
                ShowCategory(category);
            }
        }

        private void ShowCategory(OptimizationCategory category)
        {
            _current = category;
            ShowHeader(category);
            ItemsList.ItemsSource = _all.Where(i => i.Category == category).ToList();
            ItemsScroll.ScrollToTop();
            UpdateSelectedCount();
        }

        private void ShowHeader(OptimizationCategory category)
        {
            PageTitle.Text = Loc.T("Nav_" + category);     // Nav_Performance, Nav_Gaming, ...
            PageSubtitle.Text = Loc.T("Sub_" + category);  // Sub_Performance, Sub_Gaming, ...
        }

        private void UpdateSelectedCount()
        {
            int n = _all.Count(i => i.IsSelected);
            SelectedCountText.Text = n == 1 ? Loc.T("Selected_One") : Loc.T("Selected_Many", n);
        }

        // ============================ Selection ============================
        private void SelectPage_Click(object sender, RoutedEventArgs e)
        {
            var page = _all.Where(i => i.Category == _current).ToList();
            bool selectAll = page.Any(i => !i.IsSelected);
            foreach (var item in page) item.IsSelected = selectAll;
        }

        private void ClearSelection_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in _all) item.IsSelected = false;
        }

        // ============================ Apply ============================
        private async void Apply_Click(object sender, RoutedEventArgs e)
        {
            if (_busy) return;

            var selected = _all.Where(i => i.IsSelected).ToList();
            if (selected.Count == 0)
            {
                DialogWindow.Ask(this, Loc.T("Dlg_NothingTitle"), Loc.T("Dlg_NothingMsg"));
                return;
            }

            if (selected.Any(i => i.IsRisky) &&
                !DialogWindow.Ask(this, Loc.T("Dlg_WarningTitle"), Loc.T("Dlg_WarningMsg"),
                    Loc.T("Dlg_Continue"), Loc.T("Dlg_Cancel")))
            {
                return;
            }

            SetBusy(true);
            foreach (var item in selected) item.State = ItemState.Idle;

            try
            {
                if (RestorePointSwitch.IsChecked == true)
                {
                    SetStatus(() => Loc.T("Status_RestorePoint"));
                    AppendLog(Loc.T("Log_CreatingRP"));
                    var rp = await CommandRunner.RunAsync(
                        @"ps:Enable-ComputerRestore -Drive 'C:\'; Checkpoint-Computer -Description 'FC Optimizer' -RestorePointType MODIFY_SETTINGS");
                    AppendLog("   " + (rp.Success ? Loc.T("Log_RPOk") : Loc.T("Log_RPFail")));
                }

                Progress.Minimum = 0;
                Progress.Maximum = Math.Max(1, selected.Sum(i => i.Commands.Length));
                Progress.Value = 0;

                bool needsRestart = false;
                int okCount = 0, warnCount = 0;

                foreach (var item in selected)
                {
                    item.State = ItemState.Running;
                    var current = item; // captured so the status follows a language change
                    SetStatus(() => Loc.T("Status_Applying", current.Name));
                    AppendLog($"> {item.Name}");

                    bool allOk = true;
                    foreach (var command in item.Commands)
                    {
                        var result = await CommandRunner.RunAsync(command);
                        if (!result.Success) allOk = false;
                        Progress.Value += 1;
                    }

                    item.State = allOk ? ItemState.Success : ItemState.Warning;
                    AppendLog("   " + (allOk ? Loc.T("Log_Done") : Loc.T("Log_Partial")));

                    if (allOk) okCount++; else warnCount++;
                    if (item.RequiresRestart) needsRestart = true;

                    item.IsSelected = false; // avoid applying again by accident
                }

                SetStatus(() => Loc.T("Status_Finished"));
                AppendLog(Loc.T("Log_Finished", okCount, warnCount));

                if (needsRestart)
                {
                    if (DialogWindow.Ask(this, Loc.T("Dlg_RestartTitle"), Loc.T("Dlg_RestartMsg"),
                            Loc.T("Dlg_RestartNow"), Loc.T("Dlg_Later")))
                    {
                        RestartComputer();
                    }
                }
                else
                {
                    DialogWindow.Ask(this, Loc.T("Dlg_DoneTitle"), Loc.T("Dlg_DoneMsg"));
                }
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            ActionBar.IsEnabled = !busy;
            LangPanel.IsEnabled = !busy;
            ItemsScroll.IsEnabled = !busy;
        }

        private void RestartComputer()
        {
            AppendLog(Loc.T("Log_Restarting"));
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "shutdown.exe",
                    Arguments = "/r /t 5",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex)
            {
                AppendLog("   " + Loc.T("Log_RestartFail", ex.Message));
            }
        }

        // ============================ Log ============================
        private void AppendLog(string message)
        {
            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            LogBox.ScrollToEnd();
        }

        // ============================ Links ============================
        private void Website_Click(object sender, RoutedEventArgs e) => OpenUrl(WebsiteUrl);
        private void Discord_Click(object sender, RoutedEventArgs e) => OpenUrl(DiscordUrl);

        private static void OpenUrl(string url)
        {
            try
            {
                // Going through explorer.exe opens the browser without administrator privileges.
                Process.Start(new ProcessStartInfo("explorer.exe", url) { UseShellExecute = false });
            }
            catch
            {
                try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
                catch { /* no browser available */ }
            }
        }

        // ============================ Title bar ============================
        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void Maximize_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
