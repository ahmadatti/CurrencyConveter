using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : BaseForm
    {
        private readonly ILoginService loginService;

        public LoginForm(ILoginService loginService)
        {
            InitializeComponent();
            this.loginService = loginService;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (loginService.Check(txtUser.Text.Trim(), txtPassword.Text))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            ShowError("اسم المستخدم أو كلمة المرور غير صحيحة.");
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
