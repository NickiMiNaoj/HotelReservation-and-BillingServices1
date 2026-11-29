using System;
using System.Collections.Generic;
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
        private readonly int _employeeId;
        private Button? _activeButton;

        private readonly Color _activeBackColor = Color.SteelBlue;
        private readonly Color _activeForeColor = Color.White;
        private readonly Color _defaultBackColor = SystemColors.Control;
        private readonly Color _defaultForeColor = SystemColors.ControlText;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Employee? CurrentEmployee { get; private set; }

        public LandingPageForm() : this("Admin", "Administrator", 1)
        {
        }

        public LandingPageForm(Employee employee)
            : this(
                employee?.Role ?? "Front Desk",
                employee?.FullName ?? "User",
                employee?.EmployeeID ?? 1)
        {
            CurrentEmployee = employee;
        }

        public LandingPageForm(string role, string fullName, int employeeId = 1)
        {
            InitializeComponent();

            _userRole = string.IsNullOrWhiteSpace(role) ? "Front Desk" : role.Trim();
            _fullName = string.IsNullOrWhiteSpace(fullName) ? "User" : fullName.Trim();
            _employeeId = employeeId > 0 ? employeeId : 1;

            lblLoggedInUser.Text = $"Signed in: {_fullName} ({_userRole})";
            ApplyRolePermissions();
        }

        private void LandingPageForm_Load(object? sender, EventArgs e)
        {
            btnDashboard.PerformClick();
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
                btnSearchGuest.Visible = true;
                btnReservationStatus.Visible = true;
            }
            else if (_userRole.Equals("Front Desk", StringComparison.OrdinalIgnoreCase))
            {
                btnDashboard.Visible = true;
                btnRooms.Visible = true;
                btnRoomsMaintenance.Visible = true;
                btnGuestMaintenance.Visible = true;
                btnSearchGuest.Visible = true;
                btnRoomReservation.Visible = true;
                btnCheckInOut.Visible = true;
            }
            else
            {
                btnDashboard.Visible = true;
            }
        }

        private void ResetButtonStyle(Button btn)
        {
            btn.BackColor = _defaultBackColor;
            btn.ForeColor = _defaultForeColor;
            btn.UseVisualStyleBackColor = true;
        }

        private bool ActivateMenuButton(Button clickedButton)
        {
            if (_activeButton == clickedButton)
                return false;

            if (_activeButton != null)
                ResetButtonStyle(_activeButton);

            _activeButton = clickedButton;
            _activeButton.UseVisualStyleBackColor = false;
            _activeButton.BackColor = _activeBackColor;
            _activeButton.ForeColor = _activeForeColor;

            return true;
        }

        private void ClearContentPanel()
        {
            foreach (Control ctrl in pnlHandlingUC.Controls)
            {
                ctrl.Dispose();
            }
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
            if (!ActivateMenuButton(btnDashboard)) return;

            ClearContentPanel();
            DashboardForm dashboardForm = new DashboardForm
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            pnlHandlingUC.Controls.Add(dashboardForm);
            dashboardForm.Show();
        }

        private void btnRooms_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnRooms)) return;

            var roomsControl = new AvailabilityViewUserControl(_userRole);

            // Multi-room (or single-room) booking handoff from Rooms cards -> Reservation
            roomsControl.BookRoomsRequested += (selectedRooms, checkIn, checkOut) =>
            {
                OpenReservationWithRooms(selectedRooms, checkIn, checkOut);
            };

            LoadUserControl(roomsControl);
        }

        private void OpenReservationWithRooms(List<Room> selectedRooms, DateTime checkIn, DateTime checkOut)
        {
            if (!btnRoomReservation.Visible) return;

            ActivateMenuButton(btnRoomReservation);

            var reservationControl = new RoomReservationUserControl
            {
                CurrentEmployeeID = _employeeId
            };
            LoadUserControl(reservationControl);
             
            reservationControl.PreloadRooms(selectedRooms, checkIn, checkOut);
        }

        private void btnRoomsMaintenance_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnRoomsMaintenance)) return;

            LoadUserControl(new RoomsMaintenanceUserControl());
        }

        private void btnGuestMaintenance_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnGuestMaintenance)) return;

            LoadUserControl(new GuestMaintenanceUserControl());
        }

        private void btnSearchGuest_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnSearchGuest)) return;

            LoadUserControl(new SearchGuestInfoUserControl());
        }

        private void btnRoomReservation_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnRoomReservation)) return;

            var reservationControl = new RoomReservationUserControl
            {
                CurrentEmployeeID = _employeeId
            };
            LoadUserControl(reservationControl);
        }

        private void btnReservationStatus_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnReservationStatus)) return;

            LoadUserControl(new ReservationStatusManagementUserControl());
        }

        private void btnCheckInOut_Click(object? sender, EventArgs e)
        {
            if (!ActivateMenuButton(btnCheckInOut)) return;

            LoadUserControl(new CheckInCheckOutUserControl());
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}