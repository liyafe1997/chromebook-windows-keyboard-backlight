using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    [Flags]
    internal enum HotkeyModifiers
    {
        None = 0x0000,
        Alt = 0x0001,
        Control = 0x0002,
        Shift = 0x0004,
        Win = 0x0008
    }

    internal sealed class HotkeyGesture
    {
        public HotkeyGesture(Keys key, HotkeyModifiers modifiers)
        {
            Key = key & Keys.KeyCode;
            Modifiers = modifiers;
        }

        public Keys Key { get; }

        public HotkeyModifiers Modifiers { get; }

        public bool IsValid
        {
            get { return Key != Keys.None; }
        }

        public HotkeyGesture Clone()
        {
            return new HotkeyGesture(Key, Modifiers);
        }

        public string Serialize()
        {
            return ((int)Key).ToString() + "," + ((int)Modifiers).ToString();
        }

        public string ToDisplayString()
        {
            if (!IsValid)
            {
                return "Not Set";
            }

            List<string> parts = new List<string>();

            if ((Modifiers & HotkeyModifiers.Control) == HotkeyModifiers.Control)
            {
                parts.Add("Ctrl");
            }

            if ((Modifiers & HotkeyModifiers.Alt) == HotkeyModifiers.Alt)
            {
                parts.Add("Alt");
            }

            if ((Modifiers & HotkeyModifiers.Shift) == HotkeyModifiers.Shift)
            {
                parts.Add("Shift");
            }

            if ((Modifiers & HotkeyModifiers.Win) == HotkeyModifiers.Win)
            {
                parts.Add("Win");
            }

            parts.Add(Key.ToString());
            return string.Join(" + ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
        }

        public override string ToString()
        {
            return ToDisplayString();
        }

        public static HotkeyGesture Parse(string value, HotkeyGesture fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback?.Clone();
            }

            string[] parts = value.Split(',');
            if (parts.Length != 2)
            {
                return fallback?.Clone();
            }

            int keyValue;
            int modifierValue;
            if (!int.TryParse(parts[0], out keyValue) || !int.TryParse(parts[1], out modifierValue))
            {
                return fallback?.Clone();
            }

            return new HotkeyGesture((Keys)keyValue, (HotkeyModifiers)modifierValue);
        }

        public static HotkeyGesture FromKeyEvent(Keys keyData)
        {
            Keys keyCode = keyData & Keys.KeyCode;
            if (keyCode == Keys.ControlKey || keyCode == Keys.ShiftKey || keyCode == Keys.Menu)
            {
                keyCode = Keys.None;
            }

            HotkeyModifiers modifiers = HotkeyModifiers.None;
            if ((keyData & Keys.Control) == Keys.Control)
            {
                modifiers |= HotkeyModifiers.Control;
            }

            if ((keyData & Keys.Alt) == Keys.Alt)
            {
                modifiers |= HotkeyModifiers.Alt;
            }

            if ((keyData & Keys.Shift) == Keys.Shift)
            {
                modifiers |= HotkeyModifiers.Shift;
            }

            return new HotkeyGesture(keyCode, modifiers);
        }
    }
}
