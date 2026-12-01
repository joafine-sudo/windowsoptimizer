using System.ComponentModel;
using System.Windows.Media;

namespace WindowsOptimizer
{
    public enum OptimizationCategory
    {
        Performance,
        Gaming,
        Network,
        Cleanup,
        Privacy,
        Advanced
    }

    public enum ItemState
    {
        Idle,
        Running,
        Success,
        Warning
    }

    /// <summary>
    /// One optimization: name, description (shown in the UI) and commands
    /// (run in the background, never shown).
    /// </summary>
    public class OptimizationItem : INotifyPropertyChanged
    {
        private static readonly Brush Muted = Freeze(new SolidColorBrush(Color.FromRgb(0x8B, 0x91, 0xA7)));
        private static readonly Brush Good = Freeze(new SolidColorBrush(Color.FromRgb(0x3D, 0xDC, 0x97)));
        private static readonly Brush Warn = Freeze(new SolidColorBrush(Color.FromRgb(0xFF, 0xB8, 0x4D)));
        private static readonly Brush Accent = Freeze(new SolidColorBrush(Color.FromRgb(0x00, 0xC8, 0xFF)));

        private bool _isSelected;
        private ItemState _state = ItemState.Idle;

        private readonly string _englishDescription;

        /// <summary>English (UK) name from the catalog. Also the lookup key in ItemTranslations.cs.</summary>
        public string Key { get; }

        public string Name => ItemTranslations.GetName(Key, Loc.Instance.Language);
        public string Description => ItemTranslations.GetDescription(Key, _englishDescription, Loc.Instance.Language);
        public OptimizationCategory Category { get; }
        public string[] Commands { get; }
        public bool RequiresRestart { get; }
        public bool IsRisky { get; }

        public OptimizationItem(OptimizationCategory category, string name, string description,
            string[] commands, bool requiresRestart = false, bool isRisky = false)
        {
            Category = category;
            Key = name;
            _englishDescription = description;
            Commands = commands;
            RequiresRestart = requiresRestart;
            IsRisky = isRisky;
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value) return;
                _isSelected = value;
                Raise(nameof(IsSelected));
            }
        }

        public ItemState State
        {
            get => _state;
            set
            {
                _state = value;
                Raise(nameof(State));
                Raise(nameof(StatusText));
                Raise(nameof(StatusBrush));
            }
        }

        public string StatusText => _state switch
        {
            ItemState.Running => Loc.T("Item_Applying"),
            ItemState.Success => Loc.T("Item_Applied"),
            ItemState.Warning => Loc.T("Item_Partial"),
            _ => string.Empty
        };

        /// <summary>Called when the language changes so the card text is refreshed.</summary>
        public void RefreshLanguage()
        {
            Raise(nameof(Name));
            Raise(nameof(Description));
            Raise(nameof(StatusText));
        }

        public Brush StatusBrush => _state switch
        {
            ItemState.Running => Accent,
            ItemState.Success => Good,
            ItemState.Warning => Warn,
            _ => Muted
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        private void Raise(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private static Brush Freeze(SolidColorBrush b) { b.Freeze(); return b; }
    }
}
