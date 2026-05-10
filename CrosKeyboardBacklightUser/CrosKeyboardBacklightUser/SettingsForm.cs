using System;
using System.Windows.Forms;

namespace CrosKeyboardBacklightUser
{
    internal partial class SettingsForm : Form
    {
        public SettingsForm(AppSettings settings, int targetDpi)
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.Dpi;
            Settings = settings.Clone();
            ConfigureResponsiveLayout();
        }

        public AppSettings Settings { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            closeToTrayCheckBox.Checked = Settings.CloseToTray;
            startHiddenCheckBox.Checked = Settings.StartHiddenToTray;
            singleModeRadioButton.Checked = Settings.HotkeyMode == HotkeyMode.Single;
            dualModeRadioButton.Checked = Settings.HotkeyMode == HotkeyMode.Dual;
            singleHotkeyTextBox.Hotkey = Settings.SingleHotkey;
            increaseHotkeyTextBox.Hotkey = Settings.IncreaseHotkey;
            decreaseHotkeyTextBox.Hotkey = Settings.DecreaseHotkey;
            stepNumericUpDown.Value = Settings.StepPercent;
            UpdateHotkeyModeState();
        }

        private void closeToTrayCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!closeToTrayCheckBox.Checked && startHiddenCheckBox.Checked)
            {
                startHiddenCheckBox.Checked = false;
            }
        }

        private void startHiddenCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (startHiddenCheckBox.Checked)
            {
                closeToTrayCheckBox.Checked = true;
            }
        }

        private void hotkeyMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateHotkeyModeState();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (singleModeRadioButton.Checked && (singleHotkeyTextBox.Hotkey == null || !singleHotkeyTextBox.Hotkey.IsValid))
            {
                MessageBox.Show(this, "Please record a hotkey for single-key mode.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                singleHotkeyTextBox.Focus();
                return;
            }

            if (dualModeRadioButton.Checked)
            {
                if (increaseHotkeyTextBox.Hotkey == null || !increaseHotkeyTextBox.Hotkey.IsValid)
                {
                    MessageBox.Show(this, "Please record an Increase hotkey.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    increaseHotkeyTextBox.Focus();
                    return;
                }

                if (decreaseHotkeyTextBox.Hotkey == null || !decreaseHotkeyTextBox.Hotkey.IsValid)
                {
                    MessageBox.Show(this, "Please record a Decrease hotkey.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    decreaseHotkeyTextBox.Focus();
                    return;
                }

                if (increaseHotkeyTextBox.Hotkey.Serialize() == decreaseHotkeyTextBox.Hotkey.Serialize())
                {
                    MessageBox.Show(this, "Increase and Decrease hotkeys must be different.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            Settings.CloseToTray = closeToTrayCheckBox.Checked;
            Settings.StartHiddenToTray = startHiddenCheckBox.Checked;
            Settings.HotkeyMode = singleModeRadioButton.Checked ? HotkeyMode.Single : HotkeyMode.Dual;
            Settings.SingleHotkey = singleHotkeyTextBox.Hotkey;
            Settings.IncreaseHotkey = increaseHotkeyTextBox.Hotkey;
            Settings.DecreaseHotkey = decreaseHotkeyTextBox.Hotkey;
            Settings.StepPercent = (int)stepNumericUpDown.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void UpdateHotkeyModeState()
        {
            singleHotkeyTextBox.Enabled = singleModeRadioButton.Checked;
            increaseHotkeyTextBox.Enabled = dualModeRadioButton.Checked;
            decreaseHotkeyTextBox.Enabled = dualModeRadioButton.Checked;
            singleHintLabel.Enabled = singleModeRadioButton.Checked;
            dualHintLabel.Enabled = dualModeRadioButton.Checked;
        }

        private void ConfigureResponsiveLayout()
        {
            SuspendLayout();
            Controls.Clear();

            closeToTrayCheckBox.AutoSize = true;
            startHiddenCheckBox.AutoSize = true;
            hotkeyGroupBox.AutoSize = true;
            hotkeyGroupBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hotkeyGroupBox.Dock = DockStyle.Top;

            singleHintLabel.AutoSize = true;
            dualHintLabel.AutoSize = true;
            singleHotkeyLabel.AutoSize = true;
            increaseHotkeyLabel.AutoSize = true;
            decreaseHotkeyLabel.AutoSize = true;
            stepLabel.AutoSize = true;

            singleHotkeyTextBox.Dock = DockStyle.Fill;
            increaseHotkeyTextBox.Dock = DockStyle.Fill;
            decreaseHotkeyTextBox.Dock = DockStyle.Fill;
            stepNumericUpDown.Width = 80;

            okButton.AutoSize = true;
            cancelButton.AutoSize = true;

            TableLayoutPanel hotkeyLayout = new TableLayoutPanel();
            hotkeyLayout.AutoSize = true;
            hotkeyLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            hotkeyLayout.ColumnCount = 2;
            hotkeyLayout.Dock = DockStyle.Fill;
            hotkeyLayout.Padding = new Padding(12, 8, 12, 10);
            hotkeyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            hotkeyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            hotkeyLayout.Controls.Add(singleModeRadioButton, 0, 0);
            hotkeyLayout.Controls.Add(singleHintLabel, 1, 0);
            hotkeyLayout.Controls.Add(dualModeRadioButton, 0, 1);
            hotkeyLayout.Controls.Add(dualHintLabel, 1, 1);
            hotkeyLayout.Controls.Add(singleHotkeyLabel, 0, 2);
            hotkeyLayout.Controls.Add(singleHotkeyTextBox, 1, 2);
            hotkeyLayout.Controls.Add(increaseHotkeyLabel, 0, 3);
            hotkeyLayout.Controls.Add(increaseHotkeyTextBox, 1, 3);
            hotkeyLayout.Controls.Add(decreaseHotkeyLabel, 0, 4);
            hotkeyLayout.Controls.Add(decreaseHotkeyTextBox, 1, 4);

            hotkeyGroupBox.Controls.Clear();
            hotkeyGroupBox.Controls.Add(hotkeyLayout);

            FlowLayoutPanel stepPanel = new FlowLayoutPanel();
            stepPanel.AutoSize = true;
            stepPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            stepPanel.Dock = DockStyle.Fill;
            stepPanel.Margin = new Padding(0);
            stepPanel.WrapContents = false;
            stepPanel.Controls.Add(stepLabel);
            stepPanel.Controls.Add(stepNumericUpDown);

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel();
            buttonPanel.AutoSize = true;
            buttonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonPanel.Dock = DockStyle.Right;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.WrapContents = false;
            buttonPanel.Controls.Add(cancelButton);
            buttonPanel.Controls.Add(okButton);

            TableLayoutPanel bottomLayout = new TableLayoutPanel();
            bottomLayout.AutoSize = true;
            bottomLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bottomLayout.ColumnCount = 2;
            bottomLayout.Dock = DockStyle.Fill;
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomLayout.Controls.Add(stepPanel, 0, 0);
            bottomLayout.Controls.Add(buttonPanel, 1, 0);

            TableLayoutPanel rootLayout = new TableLayoutPanel();
            rootLayout.AutoSize = true;
            rootLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rootLayout.ColumnCount = 1;
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Padding = new Padding(16);
            rootLayout.Controls.Add(closeToTrayCheckBox, 0, 0);
            rootLayout.Controls.Add(startHiddenCheckBox, 0, 1);
            rootLayout.Controls.Add(hotkeyGroupBox, 0, 2);
            rootLayout.Controls.Add(bottomLayout, 0, 3);

            Controls.Add(rootLayout);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MinimumSize = Size;

            ResumeLayout(true);
        }
    }
}
