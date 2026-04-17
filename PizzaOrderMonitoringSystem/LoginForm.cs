using System;
using System.Windows.Forms;

namespace PizzaOrderMonitoringSystem
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AppSession session = _authService.Authenticate(txtUsername.Text, txtPassword.Text);
            if (session == null)
            {
                MessageBox.Show(this, "Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            DashboardForm dashboard = new DashboardForm(session);
            Hide();
            dashboard.FormClosed += delegate { Close(); };
            dashboard.Show();
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }
    }
}
