using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    public partial class Form1 : Form
    {
        private const int SingleHotkeyId = 1;
        private const int IncreaseHotkeyId = 2;
        private const int DecreaseHotkeyId = 3;
        private const int DesignClientWidth = 463;
        private const int DesignClientHeight = 116;
        private const float DesignDpi = 96f;

        private readonly IniSettingsService _settingsService;
        private readonly HotkeyWindow _hotkeyWindow;
        private AppSettings _settings;
        private KeyboardBacklightDevice _backlightDevice;
        private bool _updatingFromDevice;
        private bool _isExiting;
        private bool _isInitialized;
        private bool _startupScaleApplied;
        private bool _startHiddenPending;
        private bool _initialVisibilityHandled;

        public Form1()
        {
            _settingsService = new IniSettingsService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.ini"));
            _settings = _settingsService.Load();
            _hotkeyWindow = new HotkeyWindow();
            _hotkeyWindow.HotkeyPressed += hotkeyWindow_HotkeyPressed;

            InitializeComponent();
            AutoScaleMode = AutoScaleMode.Dpi;
            notifyIcon.Icon = SystemIcons.Application;
            _startHiddenPending = _settings.CloseToTray && _settings.StartHiddenToTray;
            InitializeApplicationState();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyStartupScaleIfNeeded();
        }

        private void InitializeApplicationState()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;

            try
            {
                _backlightDevice = new KeyboardBacklightDevice();
                RefreshBrightnessFromDevice();
            }
            catch (Exception ex)
            {
                _updatingFromDevice = false;
                backlightTrackBar.Enabled = false;
                Text = "Chromebook Keyboard Backlight Control - unavailable";
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Keyboard Backlight",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            try
            {
                ApplyHotkeyRegistration();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Hotkeys",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            if (!_initialVisibilityHandled)
            {
                _initialVisibilityHandled = true;

                if (_startHiddenPending)
                {
                    _startHiddenPending = false;
                    notifyIcon.Visible = true;
                    ShowInTaskbar = false;
                    value = false;
                }
            }

            base.SetVisibleCore(value);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_isExiting && _settings.CloseToTray)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            notifyIcon.Visible = false;
            UnregisterAllHotkeys();
            _hotkeyWindow.HotkeyPressed -= hotkeyWindow_HotkeyPressed;
            _hotkeyWindow.Dispose();

            if (_backlightDevice != null)
            {
                _backlightDevice.Dispose();
                _backlightDevice = null;
            }

            base.OnFormClosed(e);
        }

        private void backlightTrackBar_Scroll(object sender, EventArgs e)
        {
            UpdateBrightness(backlightTrackBar.Value, true);
        }

        private void hotkeyWindow_HotkeyPressed(object sender, int hotkeyId)
        {
            HandleHotkeyPressed(hotkeyId);
        }

        private void settingsButton_Click(object sender, EventArgs e)
        {
            using (SettingsForm settingsForm = new SettingsForm(_settings, DeviceDpi))
            {
                if (settingsForm.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                AppSettings previousSettings = _settings;
                _settings = settingsForm.Settings;

                try
                {
                    ApplyHotkeyRegistration();
                    _settingsService.Save(_settings);
                }
                catch (Exception ex)
                {
                    _settings = previousSettings;
                    ApplyHotkeyRegistration();
                    MessageBox.Show(this, ex.Message, "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!_settings.CloseToTray)
                {
                    notifyIcon.Visible = false;
                    ShowInTaskbar = true;
                }
            }
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication();
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            ShowFromTray();
        }

        private void openMenuItem_Click(object sender, EventArgs e)
        {
            ShowFromTray();
        }

        private void HandleHotkeyPressed(int hotkeyId)
        {
            if (_backlightDevice == null || !backlightTrackBar.Enabled)
            {
                return;
            }

            if (hotkeyId == SingleHotkeyId && _settings.HotkeyMode == HotkeyMode.Single)
            {
                int nextValue = backlightTrackBar.Value >= 100
                    ? 0
                    : Math.Min(100, backlightTrackBar.Value + _settings.StepPercent);

                UpdateBrightness(nextValue, true);
                return;
            }

            if (hotkeyId == IncreaseHotkeyId && _settings.HotkeyMode == HotkeyMode.Dual)
            {
                UpdateBrightness(Math.Min(100, backlightTrackBar.Value + _settings.StepPercent), true);
                return;
            }

            if (hotkeyId == DecreaseHotkeyId && _settings.HotkeyMode == HotkeyMode.Dual)
            {
                UpdateBrightness(Math.Max(0, backlightTrackBar.Value - _settings.StepPercent), true);
            }
        }

        private void ApplyHotkeyRegistration()
        {
            UnregisterAllHotkeys();

            if (_settings.HotkeyMode == HotkeyMode.Single)
            {
                RegisterHotkeyIfConfigured(SingleHotkeyId, _settings.SingleHotkey);
                return;
            }

            RegisterHotkeyIfConfigured(IncreaseHotkeyId, _settings.IncreaseHotkey);
            RegisterHotkeyIfConfigured(DecreaseHotkeyId, _settings.DecreaseHotkey);
        }

        private void RegisterHotkeyIfConfigured(int hotkeyId, HotkeyGesture hotkey)
        {
            if (hotkey == null || !hotkey.IsValid)
            {
                return;
            }

            if (!NativeMethods.RegisterHotKey(_hotkeyWindow.Handle, hotkeyId, (uint)hotkey.Modifiers, (uint)hotkey.Key))
            {
                int errorCode = Marshal.GetLastWin32Error();
                throw new Win32Exception(errorCode, "Failed to register hotkey: " + hotkey.ToDisplayString());
            }
        }

        private void UnregisterAllHotkeys()
        {
            if (_hotkeyWindow == null || _hotkeyWindow.Handle == IntPtr.Zero)
            {
                return;
            }

            NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, SingleHotkeyId);
            NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, IncreaseHotkeyId);
            NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, DecreaseHotkeyId);
        }

        private void RefreshBrightnessFromDevice()
        {
            if (_backlightDevice == null)
            {
                return;
            }

            _updatingFromDevice = true;
            backlightTrackBar.Value = ClampBrightness(_backlightDevice.GetBrightness());
            brightnessValueLabel.Text = backlightTrackBar.Value + "%";
            _updatingFromDevice = false;
            UpdateTitle(backlightTrackBar.Value);
        }

        private void UpdateBrightness(int brightness, bool writeToDevice)
        {
            brightness = Math.Max(0, Math.Min(100, brightness));

            if (backlightTrackBar.Value != brightness)
            {
                backlightTrackBar.Value = brightness;
            }

            brightnessValueLabel.Text = brightness + "%";
            UpdateTitle(brightness);

            if (_updatingFromDevice || !writeToDevice || _backlightDevice == null)
            {
                return;
            }

            try
            {
                _backlightDevice.SetBrightness((uint)brightness);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Keyboard Backlight",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HideToTray()
        {
            notifyIcon.Visible = true;
            Hide();
            ShowInTaskbar = false;
        }

        private void ShowFromTray()
        {
            Show();
            ShowInTaskbar = true;
            WindowState = FormWindowState.Normal;
            Activate();
        }

        private void ExitApplication()
        {
            _isExiting = true;
            notifyIcon.Visible = false;
            Close();
        }

        private static int ClampBrightness(uint value)
        {
            return (int)Math.Max(0, Math.Min(100, value));
        }

        private void UpdateTitle(int brightness)
        {
            Text = $"Chromebook Keyboard Backlight Control ({brightness}%)";
        }

        private void ApplyStartupScaleIfNeeded()
        {
            if (_startupScaleApplied)
            {
                return;
            }

            _startupScaleApplied = true;

            float targetScale = DeviceDpi / DesignDpi;
            float currentWidthScale = (float)ClientSize.Width / DesignClientWidth;
            float currentHeightScale = (float)ClientSize.Height / DesignClientHeight;
            float currentScale = Math.Min(currentWidthScale, currentHeightScale);

            if (currentScale >= targetScale * 0.95f)
            {
                return;
            }

            float scaleFactor = targetScale / Math.Max(currentScale, 0.01f);
            SuspendLayout();
            try
            {
                Scale(new SizeF(scaleFactor, scaleFactor));
            }
            finally
            {
                ResumeLayout(true);
            }
        }
    }
}
