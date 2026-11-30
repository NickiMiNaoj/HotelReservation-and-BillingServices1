using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class GuestMaintenanceUserControl : UserControl
    {
        private readonly GuestController _controller = new GuestController();
        private Guest? _editingGuest;
        private string _adminFilter = "All";

        public GuestMaintenanceUserControl()
        {
            InitializeComponent();
            WinTheme.StyleGrid(dgv);
            InitializeState();
            WireEvents();
            this.Load += (s, e) => RefreshGuestList();
        }

        private void InitializeState()
        {
            dtpDob.MaxDate = DateTime.Today;
            dtpDob.Value = DateTime.Today.AddYears(-25);
            cmbIdType.SelectedIndex = 2;

            pnlRightTop.Height = UserSession.IsAdmin ? 84 : 52;
            flpAdminFilters.Visible = UserSession.IsAdmin;
            lblSearchSub.Text = UserSession.IsAdmin
                ? "Admin POV: Includes permanently soft-deleted guests (hidden from Front Desk)"
                : "Click any active guest row to update or soft-delete";
        }

        private void WireEvents()
        {
            txtFirst.TextChanged += (s, e) => { txtFirst.Text = WinTheme.LettersOnly(txtFirst.Text); txtFirst.SelectionStart = txtFirst.Text.Length; };
            txtLast.TextChanged += (s, e) => { txtLast.Text = WinTheme.LettersOnly(txtLast.Text); txtLast.SelectionStart = txtLast.Text.Length; };
            txtPhone.TextChanged += (s, e) => { txtPhone.Text = WinTheme.DigitsOnly(txtPhone.Text, 11); txtPhone.SelectionStart = txtPhone.Text.Length; };

            btnSaveOrUpdate.Click += BtnSaveOrUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearForm();

            txtSearch.TextChanged += (s, e) => RefreshGuestList();
            dgv.CellClick += Dgv_CellClick;
        }

        private sealed class GuestGridRow
        {
            public int ID { get; init; }
            public string FullName { get; init; } = string.Empty;
            public string ContactNo { get; init; } = string.Empty;
            public string Email { get; init; } = string.Empty;
            public string RecordState { get; init; } = string.Empty;
            public string Reservations { get; init; } = string.Empty;
            public Guest Source { get; init; } = null!;
        }

        private void RefreshGuestList()
        {
            try
            {
                List<Guest> all = _controller.GetAllGuests(includeDeleted: UserSession.IsAdmin, searchQuery: txtSearch.Text);

                if (UserSession.IsAdmin)
                {
                    flpAdminFilters.Controls.Clear();
                    var filters = new[]
                    {
                        ("All", $"All Records ({all.Count})"),
                        ("Active", $"Active Guests ({all.Count(g => !g.IsDeleted)})"),
                        ("Deleted", $"Soft-Deleted Only ({all.Count(g => g.IsDeleted)})")
                    };
                    foreach (var (id, label) in filters)
                    {
                        bool active = _adminFilter == id;
                        var btn = new Button
                        {
                            Text = label,
                            AutoSize = true,
                            Height = 26,
                            FlatStyle = FlatStyle.Flat,
                            BackColor = active ? WinTheme.SteelBlue : ColorTranslator.FromHtml("#F1F5F9"),
                            ForeColor = active ? Color.White : WinTheme.WinNavy,
                            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
                            Margin = new Padding(0, 2, 6, 2)
                        };
                        btn.FlatAppearance.BorderSize = 1;
                        btn.Click += (s, e) => { _adminFilter = id; RefreshGuestList(); };
                        flpAdminFilters.Controls.Add(btn);
                    }
                }

                IEnumerable<Guest> filtered = all;
                if (UserSession.IsAdmin)
                {
                    if (_adminFilter == "Active") filtered = all.Where(g => !g.IsDeleted);
                    else if (_adminFilter == "Deleted") filtered = all.Where(g => g.IsDeleted);
                }

                dgv.DataSource = filtered.Select(g => new GuestGridRow
                {
                    ID = g.GuestID,
                    FullName = g.FullName,
                    ContactNo = g.ContactNumber,
                    Email = g.EmailAddress,
                    RecordState = g.IsDeleted ? $"Soft-Deleted ({g.DeletedBy})" : "Active",
                    Reservations = g.ReservationsSummary,
                    Source = g
                }).ToList();

                if (dgv.Columns["Source"] != null) dgv.Columns["Source"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load guests: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not GuestGridRow row) return;

            _editingGuest = row.Source;
            bool isDeleted = _editingGuest.IsDeleted;

            lblFormTitle.Text = isDeleted
                ? $"Guest #{_editingGuest.GuestID} (Soft-Deleted)"
                : $"Guest #{_editingGuest.GuestID} — Edit Profile";
            lblDeletedWarning.Visible = isDeleted;

            txtFirst.Text = _editingGuest.FirstName;
            txtLast.Text = _editingGuest.LastName;
            dtpDob.Value = _editingGuest.DateOfBirth ?? DateTime.Today.AddYears(-25);
            txtPhone.Text = _editingGuest.ContactNumber;
            txtEmail.Text = _editingGuest.EmailAddress;
            cmbIdType.SelectedItem = cmbIdType.Items.Contains(_editingGuest.IDType) ? _editingGuest.IDType : "National ID";
            txtIdNumber.Text = _editingGuest.IDNumber;
            txtAddress.Text = _editingGuest.Address;

            SetFieldsReadOnly(isDeleted);
            btnSaveOrUpdate.Text = "Update Guest";
            btnSaveOrUpdate.Enabled = !isDeleted;
            btnDelete.Enabled = !isDeleted;
        }

        private void SetFieldsReadOnly(bool readOnly)
        {
            txtFirst.ReadOnly = readOnly;
            txtLast.ReadOnly = readOnly;
            dtpDob.Enabled = !readOnly;
            txtPhone.ReadOnly = readOnly;
            txtEmail.ReadOnly = readOnly;
            cmbIdType.Enabled = !readOnly;
            txtIdNumber.ReadOnly = readOnly;
            txtAddress.ReadOnly = readOnly;
        }

        private void ClearForm()
        {
            _editingGuest = null;
            lblFormTitle.Text = "Guest Maintenance — Add New Guest";
            lblDeletedWarning.Visible = false;
            txtFirst.Clear();
            txtLast.Clear();
            dtpDob.Value = DateTime.Today.AddYears(-25);
            txtPhone.Clear();
            txtEmail.Clear();
            cmbIdType.SelectedIndex = 2;
            txtIdNumber.Clear();
            txtAddress.Clear();
            SetFieldsReadOnly(false);
            btnSaveOrUpdate.Text = "Add Guest";
            btnSaveOrUpdate.Enabled = true;
            btnDelete.Enabled = false;
        }

        private void BtnSaveOrUpdate_Click(object? sender, EventArgs e)
        {
            var g = new Guest
            {
                GuestID = _editingGuest?.GuestID ?? 0,
                FirstName = txtFirst.Text.Trim(),
                LastName = txtLast.Text.Trim(),
                DateOfBirth = dtpDob.Value.Date,
                ContactNumber = txtPhone.Text.Trim(),
                EmailAddress = txtEmail.Text.Trim(),
                IDType = cmbIdType.SelectedItem?.ToString() ?? "National ID",
                IDNumber = txtIdNumber.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };

            bool ok = _editingGuest == null
                ? _controller.AddGuest(g, out string msg)
                : _controller.UpdateGuest(g, out msg);

            if (ok)
            {
                MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                RefreshGuestList();
            }
            else
            {
                MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_editingGuest == null || _editingGuest.IsDeleted) return;

            var confirm = MessageBox.Show(
                $"Are you sure you want to permanently soft-delete {_editingGuest.FullName}?\r\n\r\n" +
                "• This guest will be permanently hidden from Front Desk screens and booking search.\r\n" +
                "• Only Administrators can view archived records, and they cannot be restored.\r\n" +
                "• Soft-delete is blocked if the guest has an active Reserved or Checked-In stay.",
                $"Permanent Soft Delete — Guest #{_editingGuest.GuestID}",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (_controller.SoftDeleteGuest(_editingGuest.GuestID, out string msg))
            {
                MessageBox.Show(msg, "Soft-Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                RefreshGuestList();
            }
            else
            {
                MessageBox.Show(msg, "Cannot Soft-Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
