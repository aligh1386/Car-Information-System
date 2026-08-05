namespace CarInforMation.UserControls
{
    partial class Settings
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbSettings = new GroupBox();
            lblSettingPass = new AntdUI.Label();
            buttonShadow1 = new AntdUI.ButtonShadow();
            btnRemove = new AntdUI.ButtonShadow();
            txtNewPass2 = new TextBox();
            lblNewPass2 = new AntdUI.Label();
            txtNewPass = new TextBox();
            lblNewPass = new AntdUI.Label();
            txtCurrentPass = new TextBox();
            lblCurrentPass = new AntdUI.Label();
            gbSettings.SuspendLayout();
            SuspendLayout();
            // 
            // gbSettings
            // 
            gbSettings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbSettings.Controls.Add(lblSettingPass);
            gbSettings.Controls.Add(buttonShadow1);
            gbSettings.Controls.Add(btnRemove);
            gbSettings.Controls.Add(txtNewPass2);
            gbSettings.Controls.Add(lblNewPass2);
            gbSettings.Controls.Add(txtNewPass);
            gbSettings.Controls.Add(lblNewPass);
            gbSettings.Controls.Add(txtCurrentPass);
            gbSettings.Controls.Add(lblCurrentPass);
            gbSettings.Location = new Point(23, 15);
            gbSettings.Name = "gbSettings";
            gbSettings.Size = new Size(933, 571);
            gbSettings.TabIndex = 0;
            gbSettings.TabStop = false;
            gbSettings.Text = "تنظیمات";
            // 
            // lblSettingPass
            // 
            lblSettingPass.ForeColor = Color.FromArgb(242, 27, 12);
            lblSettingPass.Location = new Point(159, 348);
            lblSettingPass.Name = "lblSettingPass";
            lblSettingPass.RightToLeft = RightToLeft.Yes;
            lblSettingPass.Size = new Size(152, 33);
            lblSettingPass.TabIndex = 53;
            lblSettingPass.Text = "رمز خود را دست وارد کنید";
            lblSettingPass.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonShadow1
            // 
            buttonShadow1.Location = new Point(136, 209);
            buttonShadow1.Name = "buttonShadow1";
            buttonShadow1.Size = new Size(201, 51);
            buttonShadow1.TabIndex = 52;
            buttonShadow1.Text = "ذخیره";
            buttonShadow1.Type = AntdUI.TTypeMini.Success;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(136, 266);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(201, 54);
            btnRemove.TabIndex = 51;
            btnRemove.Text = "حذف";
            btnRemove.Type = AntdUI.TTypeMini.Error;
            // 
            // txtNewPass2
            // 
            txtNewPass2.Font = new Font("Segoe UI", 10F);
            txtNewPass2.Location = new Point(141, 152);
            txtNewPass2.Name = "txtNewPass2";
            txtNewPass2.RightToLeft = RightToLeft.Yes;
            txtNewPass2.Size = new Size(196, 30);
            txtNewPass2.TabIndex = 36;
            // 
            // lblNewPass2
            // 
            lblNewPass2.Location = new Point(23, 149);
            lblNewPass2.Name = "lblNewPass2";
            lblNewPass2.RightToLeft = RightToLeft.Yes;
            lblNewPass2.Size = new Size(95, 33);
            lblNewPass2.TabIndex = 35;
            lblNewPass2.Text = "تکرار رمز جدید";
            lblNewPass2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNewPass
            // 
            txtNewPass.Font = new Font("Segoe UI", 10F);
            txtNewPass.Location = new Point(141, 94);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.RightToLeft = RightToLeft.Yes;
            txtNewPass.Size = new Size(196, 30);
            txtNewPass.TabIndex = 34;
            // 
            // lblNewPass
            // 
            lblNewPass.Location = new Point(23, 91);
            lblNewPass.Name = "lblNewPass";
            lblNewPass.RightToLeft = RightToLeft.Yes;
            lblNewPass.Size = new Size(95, 33);
            lblNewPass.TabIndex = 33;
            lblNewPass.Text = "رمز عبور جدید";
            lblNewPass.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCurrentPass
            // 
            txtCurrentPass.Font = new Font("Segoe UI", 10F);
            txtCurrentPass.Location = new Point(141, 45);
            txtCurrentPass.Name = "txtCurrentPass";
            txtCurrentPass.RightToLeft = RightToLeft.Yes;
            txtCurrentPass.Size = new Size(196, 30);
            txtCurrentPass.TabIndex = 32;
            // 
            // lblCurrentPass
            // 
            lblCurrentPass.Location = new Point(23, 42);
            lblCurrentPass.Name = "lblCurrentPass";
            lblCurrentPass.RightToLeft = RightToLeft.Yes;
            lblCurrentPass.Size = new Size(95, 33);
            lblCurrentPass.TabIndex = 31;
            lblCurrentPass.Text = "رمز عبور فعلی";
            lblCurrentPass.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Settings
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(gbSettings);
            Name = "Settings";
            Size = new Size(992, 650);
            gbSettings.ResumeLayout(false);
            gbSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbSettings;
        private TextBox txtNewPass;
        private AntdUI.Label lblNewPass;
        private TextBox txtCurrentPass;
        private AntdUI.Label lblCurrentPass;
        private TextBox txtNewPass2;
        private AntdUI.Label lblNewPass2;
        private AntdUI.Label lblSettingPass;
        private AntdUI.ButtonShadow buttonShadow1;
        private AntdUI.ButtonShadow btnRemove;
    }
}
