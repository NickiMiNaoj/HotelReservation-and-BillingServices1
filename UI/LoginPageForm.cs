using System;
using System.Drawing;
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
            ApplyPreviewTheme();
            WireEvents();
        }

        private void ApplyPreviewTheme()
        {
            this.Text = "Hotel Reservation & Billing Management System — Sign In";
            this.BackColor = WinTheme.SilverBg;
            this.MinimumSize = new Size(880, 540);
            this.StartPosition = FormStartPosition.CenterScreen;

            pnlBrand.BackColor = WinTheme.CaptionBlue;
            pnlLogin.BackColor = WinTheme.SilverBg;
            lblTitle.Text = "System Sign In";
            lblTitle.Font = new Font("Georgia", 15f, FontStyle.Bold);
            lblTitle.ForeColor = WinTheme.WinNavy;

            btnLogin.BackColor = WinTheme.SeaGreen;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnLogin.Text = "LOGIN";

            btnExit.BackColor = WinTheme.WinNavy;
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;

            txtPassword.UseSystemPasswordChar = true;
            this.AcceptButton = btnLogin;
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
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password are required.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee? loggedInEmployee = _employeeController.Login(
                txtUsername.Text,
                txtPassword.Text,
                out string message);

            if (loggedInEmployee == null)
            {
                MessageBox.Show(string.IsNullOrEmpty(message) ? "Invalid credentials." : message,
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            LandingPageForm landing = new LandingPageForm(loggedInEmployee);
            this.Hide();
            landing.FormClosed += (s, args) =>
            {
                UserSession.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                chkShowPassword.Checked = false;
                this.Show();
                txtUsername.Focus();
            };
            landing.Show();
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
