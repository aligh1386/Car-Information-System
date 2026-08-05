using CarInforMation.DataBase;
using CarInforMation.Design;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarInforMation
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.Font = FontManager.GetFont(FontType.Bold, 10);
            AcceptButton = btnLogin;
            txtPassword.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "لطفاً رمز عبور را وارد کنید.";
                lblError.Visible = true;
                return;
            }

            if (AppSettingsRepository.VerifyPassword(txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "رمز عبور اشتباه است.";
                lblError.Visible = true;
                txtPassword.Text = "";
                txtPassword.Focus();
            }
        }
    }
}
