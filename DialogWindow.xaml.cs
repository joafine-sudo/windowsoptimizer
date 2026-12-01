using System.Windows;
using System.Windows.Input;

namespace WindowsOptimizer
{
    /// <summary>Custom dialog window (replaces the Windows MessageBox).</summary>
    public partial class DialogWindow : Window
    {
        private DialogWindow(string title, string message, string? yesText, string? noText)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
            YesButton.Content = yesText ?? Loc.T("Dlg_Ok");

            if (noText == null)
                NoButton.Visibility = Visibility.Collapsed;
            else
                NoButton.Content = noText;
        }

        /// <summary>Shows the dialog. Returns true if the user clicked the primary button.</summary>
        public static bool Ask(Window owner, string title, string message, string? yesText = null, string? noText = null)
        {
            var dialog = new DialogWindow(title, message, yesText, noText) { Owner = owner };
            return dialog.ShowDialog() == true;
        }

        private void Yes_Click(object sender, RoutedEventArgs e) => DialogResult = true;
        private void No_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }
    }
}
