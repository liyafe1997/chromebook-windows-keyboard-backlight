namespace CrosKeyboardBacklightUser
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.closeToTrayCheckBox = new System.Windows.Forms.CheckBox();
            this.startHiddenCheckBox = new System.Windows.Forms.CheckBox();
            this.hotkeyGroupBox = new System.Windows.Forms.GroupBox();
            this.dualHintLabel = new System.Windows.Forms.Label();
            this.singleHintLabel = new System.Windows.Forms.Label();
            this.decreaseHotkeyLabel = new System.Windows.Forms.Label();
            this.increaseHotkeyLabel = new System.Windows.Forms.Label();
            this.singleHotkeyLabel = new System.Windows.Forms.Label();
            this.dualModeRadioButton = new System.Windows.Forms.RadioButton();
            this.singleModeRadioButton = new System.Windows.Forms.RadioButton();
            this.stepLabel = new System.Windows.Forms.Label();
            this.stepNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.decreaseHotkeyTextBox = new CrosKeyboardBacklightUser.HotkeyTextBox();
            this.increaseHotkeyTextBox = new CrosKeyboardBacklightUser.HotkeyTextBox();
            this.singleHotkeyTextBox = new CrosKeyboardBacklightUser.HotkeyTextBox();
            this.hotkeyGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stepNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // closeToTrayCheckBox
            // 
            this.closeToTrayCheckBox.AutoSize = true;
            this.closeToTrayCheckBox.Location = new System.Drawing.Point(19, 17);
            this.closeToTrayCheckBox.Name = "closeToTrayCheckBox";
            this.closeToTrayCheckBox.Size = new System.Drawing.Size(133, 19);
            this.closeToTrayCheckBox.TabIndex = 0;
            this.closeToTrayCheckBox.Text = "Close to tray";
            this.closeToTrayCheckBox.UseVisualStyleBackColor = true;
            this.closeToTrayCheckBox.CheckedChanged += new System.EventHandler(this.closeToTrayCheckBox_CheckedChanged);
            // 
            // startHiddenCheckBox
            // 
            this.startHiddenCheckBox.AutoSize = true;
            this.startHiddenCheckBox.Location = new System.Drawing.Point(19, 39);
            this.startHiddenCheckBox.Name = "startHiddenCheckBox";
            this.startHiddenCheckBox.Size = new System.Drawing.Size(189, 19);
            this.startHiddenCheckBox.TabIndex = 1;
            this.startHiddenCheckBox.Text = "Start hidden in tray";
            this.startHiddenCheckBox.UseVisualStyleBackColor = true;
            this.startHiddenCheckBox.CheckedChanged += new System.EventHandler(this.startHiddenCheckBox_CheckedChanged);
            // 
            // hotkeyGroupBox
            // 
            this.hotkeyGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.hotkeyGroupBox.Controls.Add(this.dualHintLabel);
            this.hotkeyGroupBox.Controls.Add(this.singleHintLabel);
            this.hotkeyGroupBox.Controls.Add(this.decreaseHotkeyTextBox);
            this.hotkeyGroupBox.Controls.Add(this.increaseHotkeyTextBox);
            this.hotkeyGroupBox.Controls.Add(this.singleHotkeyTextBox);
            this.hotkeyGroupBox.Controls.Add(this.decreaseHotkeyLabel);
            this.hotkeyGroupBox.Controls.Add(this.increaseHotkeyLabel);
            this.hotkeyGroupBox.Controls.Add(this.singleHotkeyLabel);
            this.hotkeyGroupBox.Controls.Add(this.dualModeRadioButton);
            this.hotkeyGroupBox.Controls.Add(this.singleModeRadioButton);
            this.hotkeyGroupBox.Location = new System.Drawing.Point(19, 70);
            this.hotkeyGroupBox.Name = "hotkeyGroupBox";
            this.hotkeyGroupBox.Size = new System.Drawing.Size(463, 176);
            this.hotkeyGroupBox.TabIndex = 2;
            this.hotkeyGroupBox.TabStop = false;
            this.hotkeyGroupBox.Text = "Hotkeys";
            // 
            // dualHintLabel
            // 
            this.dualHintLabel.AutoSize = true;
            this.dualHintLabel.Location = new System.Drawing.Point(168, 46);
            this.dualHintLabel.Name = "dualHintLabel";
            this.dualHintLabel.Size = new System.Drawing.Size(287, 15);
            this.dualHintLabel.TabIndex = 9;
            this.dualHintLabel.Text = "Use separate Increase/Decrease keys";
            // 
            // singleHintLabel
            // 
            this.singleHintLabel.AutoSize = true;
            this.singleHintLabel.Location = new System.Drawing.Point(168, 22);
            this.singleHintLabel.Name = "singleHintLabel";
            this.singleHintLabel.Size = new System.Drawing.Size(311, 15);
            this.singleHintLabel.TabIndex = 8;
            this.singleHintLabel.Text = "Press again at 100% to jump back to 0%";
            // 
            // decreaseHotkeyLabel
            // 
            this.decreaseHotkeyLabel.AutoSize = true;
            this.decreaseHotkeyLabel.Location = new System.Drawing.Point(26, 142);
            this.decreaseHotkeyLabel.Name = "decreaseHotkeyLabel";
            this.decreaseHotkeyLabel.Size = new System.Drawing.Size(71, 15);
            this.decreaseHotkeyLabel.TabIndex = 4;
            this.decreaseHotkeyLabel.Text = "Decrease";
            // 
            // increaseHotkeyLabel
            // 
            this.increaseHotkeyLabel.AutoSize = true;
            this.increaseHotkeyLabel.Location = new System.Drawing.Point(26, 110);
            this.increaseHotkeyLabel.Name = "increaseHotkeyLabel";
            this.increaseHotkeyLabel.Size = new System.Drawing.Size(71, 15);
            this.increaseHotkeyLabel.TabIndex = 3;
            this.increaseHotkeyLabel.Text = "Increase";
            // 
            // singleHotkeyLabel
            // 
            this.singleHotkeyLabel.AutoSize = true;
            this.singleHotkeyLabel.Location = new System.Drawing.Point(26, 78);
            this.singleHotkeyLabel.Name = "singleHotkeyLabel";
            this.singleHotkeyLabel.Size = new System.Drawing.Size(111, 15);
            this.singleHotkeyLabel.TabIndex = 2;
            this.singleHotkeyLabel.Text = "Single hotkey";
            // 
            // dualModeRadioButton
            // 
            this.dualModeRadioButton.AutoSize = true;
            this.dualModeRadioButton.Location = new System.Drawing.Point(22, 44);
            this.dualModeRadioButton.Name = "dualModeRadioButton";
            this.dualModeRadioButton.Size = new System.Drawing.Size(92, 19);
            this.dualModeRadioButton.TabIndex = 1;
            this.dualModeRadioButton.TabStop = true;
            this.dualModeRadioButton.Text = "Dual-key";
            this.dualModeRadioButton.UseVisualStyleBackColor = true;
            this.dualModeRadioButton.CheckedChanged += new System.EventHandler(this.hotkeyMode_CheckedChanged);
            // 
            // singleModeRadioButton
            // 
            this.singleModeRadioButton.AutoSize = true;
            this.singleModeRadioButton.Location = new System.Drawing.Point(22, 21);
            this.singleModeRadioButton.Name = "singleModeRadioButton";
            this.singleModeRadioButton.Size = new System.Drawing.Size(108, 19);
            this.singleModeRadioButton.TabIndex = 0;
            this.singleModeRadioButton.TabStop = true;
            this.singleModeRadioButton.Text = "Single-key";
            this.singleModeRadioButton.UseVisualStyleBackColor = true;
            this.singleModeRadioButton.CheckedChanged += new System.EventHandler(this.hotkeyMode_CheckedChanged);
            // 
            // stepLabel
            // 
            this.stepLabel.AutoSize = true;
            this.stepLabel.Location = new System.Drawing.Point(19, 260);
            this.stepLabel.Name = "stepLabel";
            this.stepLabel.Size = new System.Drawing.Size(135, 15);
            this.stepLabel.TabIndex = 3;
            this.stepLabel.Text = "Step percent (%)";
            // 
            // stepNumericUpDown
            // 
            this.stepNumericUpDown.Location = new System.Drawing.Point(133, 257);
            this.stepNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.stepNumericUpDown.Name = "stepNumericUpDown";
            this.stepNumericUpDown.Size = new System.Drawing.Size(74, 25);
            this.stepNumericUpDown.TabIndex = 4;
            this.stepNumericUpDown.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // okButton
            // 
            this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.okButton.Location = new System.Drawing.Point(334, 305);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(70, 25);
            this.okButton.TabIndex = 5;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(413, 305);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(70, 25);
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // decreaseHotkeyTextBox
            // 
            this.decreaseHotkeyTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.decreaseHotkeyTextBox.Hotkey = null;
            this.decreaseHotkeyTextBox.Location = new System.Drawing.Point(122, 138);
            this.decreaseHotkeyTextBox.Name = "decreaseHotkeyTextBox";
            this.decreaseHotkeyTextBox.ReadOnly = true;
            this.decreaseHotkeyTextBox.ShortcutsEnabled = false;
            this.decreaseHotkeyTextBox.Size = new System.Drawing.Size(218, 25);
            this.decreaseHotkeyTextBox.TabIndex = 7;
            this.decreaseHotkeyTextBox.Text = "Not Set";
            // 
            // increaseHotkeyTextBox
            // 
            this.increaseHotkeyTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.increaseHotkeyTextBox.Hotkey = null;
            this.increaseHotkeyTextBox.Location = new System.Drawing.Point(122, 106);
            this.increaseHotkeyTextBox.Name = "increaseHotkeyTextBox";
            this.increaseHotkeyTextBox.ReadOnly = true;
            this.increaseHotkeyTextBox.ShortcutsEnabled = false;
            this.increaseHotkeyTextBox.Size = new System.Drawing.Size(218, 25);
            this.increaseHotkeyTextBox.TabIndex = 6;
            this.increaseHotkeyTextBox.Text = "Not Set";
            // 
            // singleHotkeyTextBox
            // 
            this.singleHotkeyTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.singleHotkeyTextBox.Hotkey = null;
            this.singleHotkeyTextBox.Location = new System.Drawing.Point(122, 75);
            this.singleHotkeyTextBox.Name = "singleHotkeyTextBox";
            this.singleHotkeyTextBox.ReadOnly = true;
            this.singleHotkeyTextBox.ShortcutsEnabled = false;
            this.singleHotkeyTextBox.Size = new System.Drawing.Size(218, 25);
            this.singleHotkeyTextBox.TabIndex = 5;
            this.singleHotkeyTextBox.Text = "Not Set";
            // 
            // SettingsForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(500, 339);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.stepNumericUpDown);
            this.Controls.Add(this.stepLabel);
            this.Controls.Add(this.hotkeyGroupBox);
            this.Controls.Add(this.startHiddenCheckBox);
            this.Controls.Add(this.closeToTrayCheckBox);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.hotkeyGroupBox.ResumeLayout(false);
            this.hotkeyGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stepNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox closeToTrayCheckBox;
        private System.Windows.Forms.CheckBox startHiddenCheckBox;
        private System.Windows.Forms.GroupBox hotkeyGroupBox;
        private System.Windows.Forms.RadioButton dualModeRadioButton;
        private System.Windows.Forms.RadioButton singleModeRadioButton;
        private System.Windows.Forms.Label singleHotkeyLabel;
        private System.Windows.Forms.Label decreaseHotkeyLabel;
        private System.Windows.Forms.Label increaseHotkeyLabel;
        private HotkeyTextBox singleHotkeyTextBox;
        private HotkeyTextBox decreaseHotkeyTextBox;
        private HotkeyTextBox increaseHotkeyTextBox;
        private System.Windows.Forms.Label stepLabel;
        private System.Windows.Forms.NumericUpDown stepNumericUpDown;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label dualHintLabel;
        private System.Windows.Forms.Label singleHintLabel;
    }
}
