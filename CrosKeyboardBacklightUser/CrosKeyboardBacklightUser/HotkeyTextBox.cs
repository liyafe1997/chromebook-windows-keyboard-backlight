using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    internal sealed class HotkeyTextBox : TextBox
    {
        private HotkeyGesture _hotkey;

        public HotkeyTextBox()
        {
            ReadOnly = true;
            ShortcutsEnabled = false;
        }

        public HotkeyGesture Hotkey
        {
            get { return _hotkey; }
            set
            {
                _hotkey = value;
                Text = _hotkey == null ? "Not Set" : _hotkey.ToDisplayString();
            }
        }

        protected override void OnEnter(System.EventArgs e)
        {
            base.OnEnter(e);
            SelectAll();
        }

        protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
        {
            e.IsInputKey = true;
            base.OnPreviewKeyDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                Hotkey = null;
                e.SuppressKeyPress = true;
                return;
            }

            HotkeyGesture hotkey = HotkeyGesture.FromKeyEvent(e.KeyData);
            if (hotkey.IsValid)
            {
                Hotkey = hotkey;
            }

            e.SuppressKeyPress = true;
            base.OnKeyDown(e);
        }
    }
}
