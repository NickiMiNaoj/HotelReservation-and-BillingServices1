using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class LandingPageForm : Form
    {
        private readonly string _userRole;
        private readonly string _fullName;
        private Button? _activeButton;

        private readonly Color _activeBackColor = WinTheme.SteelBlue;
        private readonly Color _activeForeColor = Color.White;
        private readonly Color _defaultBackColor = Color.FromArgb(235, 242, 249);
        private readonly Color _defaultForeColor = WinTheme.WinNavy;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Employee? CurrentEmployee { get; private set; }

        public LandingPageForm()
            : this(UserSession.CurrentUser ?? new Employee { EmployeeID = 1, FullName = "System Administrator", Role = "Admin" })
        {
        }

        public LandingPageForm(Employee employee)
            : this(employee?.Role ?? "Front Desk", employee?.FullName ?? "User", employee?.EmployeeID ?? 1)
        {
            CurrentEmployee = employee;
            if (employee != null && !UserSession.IsAuthenticated)
                UserSession.SetUser(employee);
        }

        public LandingPageForm(string role, string fullName, int employeeId = 1)
        {
            InitializeComponent();

            _userRole = string.IsNullOrWhiteSpace(role) ? "Front Desk" : role.Trim();
            _fullName = string.IsNullOrWhiteSpace(fullName) ? "User" : fullName.Trim();

            lblLoggedInUser.Text = $"Signed in: {_fullName} ({_userRole})";
            lblRolePill.Text = _userRole;
            ApplyRolePermissions();
        }

        private void LandingPageForm_Load(object? sender, EventArgs e)
        {
            if (_userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                btnDashboard.PerformClick();
            else
                btnRooms.PerformClick();
        }

        private void ApplyRolePermissions()
        {
            foreach (Control ctrl in flpSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.Visible = false;
                    ResetButtonStyle(btn);
                }
            }

            if (_userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDashboard.Visible = true;
                btnRooms.Visible = true;
                btnReservationStatus.Visible = true;
                btnGuestMaintenance.Visible = true;
            }
            else if (_userRole.Equals("Front Desk", StringComparison.OrdinalIgnoreCase))
            {
                btnRooms.Visible = true;
                btnReservationStatus.Visible = true;
                btnGuestMaintenance.Visible = true;
                btnCheckInOut.Visible = true;
            }
        }

        private void ResetButtonStyle(Button btn)
        {
            btn.BackColor = _defaultBackColor;
            btn.ForeColor = _defaultForeColor;
        }

        private bool ActivateMenuButton(Button clickedButton)
        {
            if (_activeButton == clickedButton)
                return false;

            if (_activeButton != null)
                ResetButtonStyle(_activeButton);

            _activeButton = clickedButton;
            _activeButton.BackColor = _activeBackColor;
            _activeButton.ForeColor = _activeForeColor;
            return true;
        }

        private void ClearContentPanel()
        {
            foreach (Control ctrl in pnlHandlingUC.Controls)
                ctrl.Dispose();
            pnlHandlingUC.Controls.Clear();
        }

        private void LoadUserControl(UserControl uc)
        {
            ClearContentPanel();
            uc.Dock = DockStyle.Fill;
            pnlHandlingUC.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Access Denied: Dashboard is restricted to Administrators.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ActivateMenuButton(btnDashboard)) return;

            ClearContentPanel();
            DashboardForm dashboardForm = new DashboardForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            dashboardForm.NavigateToReservationsRequested += () => btnReservationStatus.PerformClick();
            pnlHandlingUC.Controls.Add(dashboardForm);
            dashboardForm.Show();
        }

        private void btnRooms_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnRooms)) return;

            var roomsControl = new AvailabilityViewUserControl(_userRole);
            roomsControl.BookRoomsRequested += (selectedRooms, checkIn, checkOut) =>
            {
                if (!UserSession.IsFrontDesk) return;
                using var dlg = new NewReservationDialog(selectedRooms, checkIn, checkOut);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    roomsControl.RefreshRooms();
            };
            LoadUserControl(roomsControl);
        }

        private void btnReservationStatus_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnReservationStatus)) return;
            var resCtrl = new ReservationStatusManagementUserControl();
            resCtrl.ProceedToCheckInRequested += reservationId =>
            {
                if (!UserSession.IsFrontDesk) return;
                ActivateMenuButton(btnCheckInOut);
                LoadUserControl(new CheckInCheckOutUserControl(reservationId));
            };
            LoadUserControl(resCtrl);
        }

        private void btnGuestMaintenance_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnGuestMaintenance)) return;
            LoadUserControl(new GuestMaintenanceUserControl());
        }

        private void btnCheckInOut_Click(object? sender, EventArgs e)
        {
            if (!UserSession.IsFrontDesk)
            {
                MessageBox.Show("Access Denied: Check-In / Check-Out is restricted to Front Desk.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ActivateMenuButton(btnCheckInOut)) return;
            LoadUserControl(new CheckInCheckOutUserControl());
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            bool hasOpenModal = Application.OpenForms.Count > 2;
            string prompt = hasOpenModal
                ? "A reservation or payment dialog is currently open. Are you sure you want to log out?"
                : "Are you sure you want to log out?";

            if (MessageBox.Show(prompt, "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserSession.Clear();
                this.Close();
            }
        }
    }
}
