using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;

namespace WindowsOptimizer
{
    /// <summary>
    /// Supported languages. The numeric order is the column index used in
    /// Strings.cs (pt, es, fr, en) and ItemTranslations.cs (pt, es, fr).
    /// </summary>
    public enum AppLanguage
    {
        Portuguese = 0, // Portugal (pt-PT)
        Spanish = 1,    // Spain (es-ES)
        French = 2,     // France (fr-FR)
        English = 3     // United Kingdom (en-GB)
    }

    /// <summary>
    /// Current language + text lookup. XAML binds to it with
    /// {Binding [Key], Source={x:Static local:Loc.Instance}} and updates live when the language changes.
    /// </summary>
    public sealed class Loc : INotifyPropertyChanged
    {
        public static Loc Instance { get; } = new Loc();
        private Loc() { }

        private static readonly string SettingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FC Optimizer", "language.txt");

        public AppLanguage Language { get; private set; } = AppLanguage.English;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string this[string key] => Strings.Get(key, Language);

        public static string T(string key) => Instance[key];

        public static string T(string key, params object[] args) => string.Format(Instance[key], args);

        public void SetLanguage(AppLanguage language, bool save = true)
        {
            if (language == Language) return;
            Language = language;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            if (save) Save();
        }

        /// <summary>Loads the saved language, or picks one from the Windows language.</summary>
        public void Load()
        {
            try
            {
                if (File.Exists(SettingsFile) &&
                    Enum.TryParse(File.ReadAllText(SettingsFile).Trim(), out AppLanguage saved) &&
                    Enum.IsDefined(saved))
                {
                    SetLanguage(saved, false);
                    return;
                }
            }
            catch { /* fall back to the system language */ }

            SetLanguage(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName switch
            {
                "pt" => AppLanguage.Portuguese,
                "es" => AppLanguage.Spanish,
                "fr" => AppLanguage.French,
                _ => AppLanguage.English
            }, false);
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
                File.WriteAllText(SettingsFile, Language.ToString());
            }
            catch { /* not critical */ }
        }
    }
}
