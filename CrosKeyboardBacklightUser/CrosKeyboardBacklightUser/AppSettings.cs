using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    internal enum HotkeyMode
    {
        Single,
        Dual
    }

    internal sealed class AppSettings
    {
        public bool CloseToTray { get; set; }

        public bool StartHiddenToTray { get; set; }

        public HotkeyMode HotkeyMode { get; set; } = HotkeyMode.Single;

        public HotkeyGesture SingleHotkey { get; set; } = new HotkeyGesture(Keys.F8, HotkeyModifiers.None);

        public HotkeyGesture IncreaseHotkey { get; set; } = new HotkeyGesture(Keys.F9, HotkeyModifiers.None);

        public HotkeyGesture DecreaseHotkey { get; set; } = new HotkeyGesture(Keys.F7, HotkeyModifiers.None);

        public int StepPercent { get; set; } = 10;

        public AppSettings Clone()
        {
            return new AppSettings
            {
                CloseToTray = CloseToTray,
                StartHiddenToTray = StartHiddenToTray,
                HotkeyMode = HotkeyMode,
                SingleHotkey = SingleHotkey?.Clone(),
                IncreaseHotkey = IncreaseHotkey?.Clone(),
                DecreaseHotkey = DecreaseHotkey?.Clone(),
                StepPercent = StepPercent
            };
        }
    }
}
