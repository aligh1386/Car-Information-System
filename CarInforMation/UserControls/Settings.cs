using CarInforMation.DataBase;
using System;
using System.Windows.Forms;

namespace CarInforMation.UserControls
{
    public partial class Settings : UserControl
    {
        public Settings()
        {
            InitializeComponent();
            lblSettingPass.Visible = false;

            buttonShadow1.Click += BtnSave_Click;
            btnRemove.Click += BtnResetToDefault_Click;
        }

        private void ShowMessage(string text)
        {
            lblSettingPass.Text = text;
            lblSettingPass.Visible = true;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            lblSettingPass.Visible = false;

            if (string.IsNullOrWhiteSpace(txtCurrentPass.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass.Text) ||
                string.IsNullOrWhiteSpace(txtNewPass2.Text))
            {
                ShowMessage("لطفاً همه فیلدها را پر کنید.");
                return;
            }

            if (!AppSettingsRepository.VerifyPassword(txtCurrentPass.Text))
            {
                ShowMessage("رمز عبور فعلی اشتباه است.");
                return;
            }

            if (txtNewPass.Text != txtNewPass2.Text)
            {
                ShowMessage("رمز جدید و تکرار آن یکسان نیستند.");
                return;
            }

            if (txtNewPass.Text.Length < 4)
            {
                ShowMessage("رمز جدید باید حداقل ۴ کاراکتر باشد.");
                return;
            }

            AppSettingsRepository.SetPassword(txtNewPass.Text);
            ReportLogger.Log("update", "رمز عبور برنامه تغییر کرد.");

            MessageBox.Show("رمز عبور با موفقیت تغییر کرد.");
            ClearForm();
        }

        private void BtnResetToDefault_Click(object? sender, EventArgs e)
        {
            lblSettingPass.Visible = false;

            if (string.IsNullOrWhiteSpace(txtCurrentPass.Text))
            {
                ShowMessage("برای بازنشانی رمز، ابتدا رمز فعلی را وارد کنید.");
                return;
            }

            if (!AppSettingsRepository.VerifyPassword(txtCurrentPass.Text))
            {
                ShowMessage("رمز عبور فعلی اشتباه است.");
                return;
            }

            var confirm = MessageBox.Show(
                "رمز عبور به حالت پیش‌فرض (1234) بازگردانی شود؟",
                "تایید بازنشانی",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            AppSettingsRepository.SetPassword("1234");
            ReportLogger.Log("update", "رمز عبور برنامه به حالت پیش‌فرض بازگردانی شد.");

            MessageBox.Show("رمز عبور به حالت پیش‌فرض بازگردانی شد.");
            ClearForm();
        }

        private void ClearForm()
        {
            txtCurrentPass.Text = "";
            txtNewPass.Text = "";
            txtNewPass2.Text = "";
        }
    }
}