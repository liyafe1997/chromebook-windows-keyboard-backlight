using System;
using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    internal sealed class HotkeyWindow : NativeWindow, IDisposable
    {
        private const int WmHotkey = 0x0312;

        public HotkeyWindow()
        {
            CreateHandle(new CreateParams());
        }

        public event EventHandler<int> HotkeyPressed;

        public void Dispose()
        {
            if (Handle != IntPtr.Zero)
            {
                DestroyHandle();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmHotkey)
            {
                EventHandler<int> handler = HotkeyPressed;
                if (handler != null)
                {
                    handler(this, m.WParam.ToInt32());
                }
            }

            base.WndProc(ref m);
        }
    }
}
