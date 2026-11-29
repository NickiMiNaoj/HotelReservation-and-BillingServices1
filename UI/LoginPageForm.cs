using System;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class LoginPageForm : Form
    {
        private readonly EmployeeController _employeeController = new EmployeeController();

        public LoginPageForm()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += LoginPageForm_Load;
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }

        private void LoginPageForm_Load(object? sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            Employee? loggedInEmployee = _employeeController.Login(
                txtUsername.Text,
                txtPassword.Text,
                out string message);

            if (loggedInEmployee == null)
            {
                MessageBox.Show(message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            LandingPageForm landing = new LandingPageForm(loggedInEmployee.Role, loggedInEmployee.FullName);
            this.Hide();
            landing.FormClosed += (s, args) => this.Show();
            landing.Show();

            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}