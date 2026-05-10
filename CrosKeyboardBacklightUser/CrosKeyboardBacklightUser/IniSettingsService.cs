using System;
using System.Collections.Generic;
using System.IO;

namespace CrosKeyboardBacklightUser
{
    internal sealed class IniSettingsService
    {
        private readonly string _filePath;

        public IniSettingsService(string filePath)
        {
            _filePath = filePath;
        }

        public AppSettings Load()
        {
            AppSettings settings = new AppSettings();
            if (!File.Exists(_filePath))
            {
                Save(settings);
                return settings;
            }

            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string line in File.ReadAllLines(_filePath))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0 || trimmed.StartsWith(";") || trimmed.StartsWith("#") || trimmed.StartsWith("["))
                {
                    continue;
                }

                int separatorIndex = trimmed.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                string key = trimmed.Substring(0, separatorIndex).Trim();
                string value = trimmed.Substring(separatorIndex + 1).Trim();
                values[key] = value;
            }

            settings.CloseToTray = GetBool(values, "CloseToTray", settings.CloseToTray);
            settings.StartHiddenToTray = GetBool(values, "StartHiddenToTray", settings.StartHiddenToTray);
            settings.HotkeyMode = GetEnum(values, "HotkeyMode", settings.HotkeyMode);
            settings.SingleHotkey = HotkeyGesture.Parse(GetString(values, "SingleHotkey"), settings.SingleHotkey);
            settings.IncreaseHotkey = HotkeyGesture.Parse(GetString(values, "IncreaseHotkey"), settings.IncreaseHotkey);
            settings.DecreaseHotkey = HotkeyGesture.Parse(GetString(values, "DecreaseHotkey"), settings.DecreaseHotkey);
            settings.StepPercent = GetInt(values, "StepPercent", settings.StepPercent, 1, 100);

            if (settings.StartHiddenToTray)
            {
                settings.CloseToTray = true;
            }

            return settings;
        }

        public void Save(AppSettings settings)
        {
            if (settings.StartHiddenToTray)
            {
                settings.CloseToTray = true;
            }

            string[] lines =
            {
                "[General]",
                "CloseToTray=" + settings.CloseToTray,
                "StartHiddenToTray=" + settings.StartHiddenToTray,
                "HotkeyMode=" + settings.HotkeyMode,
                "SingleHotkey=" + (settings.SingleHotkey == null ? string.Empty : settings.SingleHotkey.Serialize()),
                "IncreaseHotkey=" + (settings.IncreaseHotkey == null ? string.Empty : settings.IncreaseHotkey.Serialize()),
                "DecreaseHotkey=" + (settings.DecreaseHotkey == null ? string.Empty : settings.DecreaseHotkey.Serialize()),
                "StepPercent=" + settings.StepPercent
            };

            File.WriteAllLines(_filePath, lines);
        }

        private static string GetString(Dictionary<string, string> values, string key)
        {
            string value;
            return values.TryGetValue(key, out value) ? value : null;
        }

        private static bool GetBool(Dictionary<string, string> values, string key, bool fallback)
        {
            bool result;
            return bool.TryParse(GetString(values, key), out result) ? result : fallback;
        }

        private static int GetInt(Dictionary<string, string> values, string key, int fallback, int min, int max)
        {
            int result;
            if (!int.TryParse(GetString(values, key), out result))
            {
                return fallback;
            }

            return Math.Max(min, Math.Min(max, result));
        }

        private static TEnum GetEnum<TEnum>(Dictionary<string, string> values, string key, TEnum fallback) where TEnum : struct
        {
            TEnum parsed;
            return Enum.TryParse(GetString(values, key), true, out parsed) ? parsed : fallback;
        }
    }
}
