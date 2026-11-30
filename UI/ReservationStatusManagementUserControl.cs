using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class ReservationStatusManagementUserControl : UserControl
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private string _statusFilter = "All";

        public event Action<int>? ProceedToCheckInRequested;

        public ReservationStatusManagementUserControl()
        {
            InitializeComponent();
            WinTheme.StyleGrid(dgv);
            lblSub.Text = UserSession.IsAdmin
                ? "Admin View-Only Directory • All reservation records and payment statuses"
                : "Click any \"Reserved\" row to cancel the reservation (forfeits 50% deposit) or proceed to Check-In";

            txtSearch.TextChanged += (s, e) => RefreshGrid();
            dgv.CellClick += Dgv_CellClick;
            this.Load += (s, e) => RefreshGrid();
        }

        private sealed class ResRow
        {
            public int ReservationID { get; init; }
            public string ResID { get; init; } = string.Empty;
            public string GuestName { get; init; } = string.Empty;
            public string Rooms { get; init; } = string.Empty;
            public string CheckIn { get; init; } = string.Empty;
            public string CheckOut { get; init; } = string.Empty;
            public string NetTotal { get; init; } = string.Empty;
            public string Paid { get; init; } = string.Empty;
            public string Balance { get; init; } = string.Empty;
            public string Status { get; init; } = string.Empty;
            public Reservation Source { get; init; } = null!;
        }

        public void RefreshGrid()
        {
            try
            {
                List<Reservation> all = _ops.GetReservations("All", txtSearch.Text);
                BuildFilterPills(all);

                List<Reservation> filtered = _statusFilter == "All"
                    ? all
                    : all.Where(r => r.Status.Equals(_statusFilter, StringComparison.OrdinalIgnoreCase)).ToList();

                dgv.DataSource = filtered.Select(r => new ResRow
                {
                    ReservationID = r.ReservationID,
                    ResID = $"#{r.ReservationID}",
                    GuestName = r.GuestName,
                    Rooms = $"Room {r.RoomNumbersDisplay}",
                    CheckIn = r.CheckInDate.ToString("MMM dd, yyyy"),
                    CheckOut = r.CheckOutDate.ToString("MMM dd, yyyy"),
                    NetTotal = WinTheme.FormatCurrency(r.GrandTotal),
                    Paid = WinTheme.FormatCurrency(r.AmountPaid),
                    Balance = WinTheme.FormatCurrency(r.BalanceDue),
                    Status = r.Status,
                    Source = r
                }).ToList();

                if (dgv.Columns["ReservationID"] != null) dgv.Columns["ReservationID"].Visible = false;
                if (dgv.Columns["Source"] != null) dgv.Columns["Source"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load reservations: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildFilterPills(List<Reservation> all)
        {
            flpPills.Controls.Clear();
            string[] statuses = { "All", "Reserved", "Checked-In", "Checked-Out", "Cancelled" };
            foreach (string st in statuses)
            {
                int count = st == "All"
                    ? all.Count
                    : all.Count(r => r.Status.Equals(st, StringComparison.OrdinalIgnoreCase));
                bool active = _statusFilter == st;
                var btn = new Button
                {
                    Text = $"{st} ({count})",
                    AutoSize = true,
                    Height = 34,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = active ? WinTheme.SteelBlue : ColorTranslator.FromHtml("#F1F5F9"),
                    ForeColor = active ? Color.White : WinTheme.WinNavy,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Margin = new Padding(0, 2, 6, 2)
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = active ? WinTheme.SteelBlueDark : Color.LightGray;
                btn.Click += (s, e) => { _statusFilter = st; RefreshGrid(); };
                flpPills.Controls.Add(btn);
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgv.Rows[e.RowIndex].DataBoundItem is not ResRow row) return;

            Reservation res = row.Source;
            if (UserSession.IsAdmin)
            {
                MessageBox.Show($"Reservation #{res.ReservationID} ({res.Status}) — Admin view-only mode.", "View Only", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!res.Status.Equals("Reserved", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Reservation #{res.ReservationID} is \"{res.Status}\". Only \"Reserved\" bookings can be cancelled or checked in.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowManageReservedDialog(res);
        }

        private void ShowManageReservedDialog(Reservation res)
        {
            using var dlg = new Form
            {
                Text = $"Manage Reserved Booking — #{res.ReservationID}",
                Size = new Size(460, 240),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = WinTheme.SteelBlue };
            hdr.Controls.Add(new Label { Text = dlg.Text, ForeColor = Color.White, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), AutoSize = true, Location = new Point(14, 11) });

            var lbl = new Label
            {
                Text = $"Reservation #{res.ReservationID} for {res.GuestName} (Room {res.RoomNumbersDisplay})\r\n" +
                       $"Stay: {res.CheckInDate:MMM dd, yyyy} → {res.CheckOutDate:MMM dd, yyyy}\r\n\r\n" +
                       "Note: Cancelling forfeits the 50% deposit (counted in revenue) and immediately releases the room(s).",
                Location = new Point(16, 56),
                Size = new Size(415, 84),
                Font = new Font("Segoe UI", 8.5f)
            };

            var btnKeep = new Button { Text = "Keep Reserved", Location = new Point(16, 152), Size = new Size(110, 32), BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
            btnKeep.FlatAppearance.BorderSize = 0;
            btnKeep.Click += (s, e) => dlg.Close();

            var btnCheckIn = new Button { Text = "Proceed to Check-In →", Location = new Point(132, 152), Size = new Size(150, 32), BackColor = WinTheme.SteelBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.Click += (s, e) =>
            {
                dlg.Close();
                ProceedToCheckInRequested?.Invoke(res.ReservationID);
            };

            var btnCancelRes = new Button { Text = "Yes, Cancel Booking", Location = new Point(288, 152), Size = new Size(142, 32), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
            btnCancelRes.FlatAppearance.BorderSize = 0;
            btnCancelRes.Click += (s, e) =>
            {
                if (_ops.CancelReservation(res.ReservationID, out string msg))
                {
                    MessageBox.Show(msg, "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dlg.Close();
                    RefreshGrid();
                }
                else
                {
                    MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.Controls.AddRange(new Control[] { hdr, lbl, btnKeep, btnCheckIn, btnCancelRes });
            dlg.ShowDialog(this);
        }
    }
}
