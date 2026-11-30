using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class CheckInUserControl : UserControl
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly int? _preselectResId;
        private readonly Action? _onCheckedInSwitchToCheckOut;
        private Reservation? _selectedRes;

        public CheckInUserControl() : this(null, null) { }

        public CheckInUserControl(int? preselectResId, Action? onCheckedInSwitchToCheckOut)
        {
            _preselectResId = preselectResId;
            _onCheckedInSwitchToCheckOut = onCheckedInSwitchToCheckOut;
            InitializeComponent();
            WinTheme.StyleGrid(dgv);
            WireEvents();
            this.Load += (s, e) => RefreshArrivals();
        }

        private void WireEvents()
        {
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is ArrivalRow row)
                    SelectReservation(row.Source);
            };
            btnOpenBilling.Click += (s, e) =>
            {
                if (_selectedRes == null) return;
                using var dlg = new BillingDialog(_selectedRes, BillingDialog.BillingMode.CheckInVerify);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    RefreshArrivals();
            };
        }

        private sealed class ArrivalRow
        {
            public string ResID { get; init; } = string.Empty;
            public string Guest { get; init; } = string.Empty;
            public string Rooms { get; init; } = string.Empty;
            public string Arrival { get; init; } = string.Empty;
            public string Billing { get; init; } = string.Empty;
            public Reservation Source { get; init; } = null!;
        }

        private void RefreshArrivals()
        {
            List<Reservation> arrivals = _ops.GetReservations("Reserved", null);
            dgv.DataSource = arrivals.Select(r => new ArrivalRow
            {
                ResID = $"#{r.ReservationID}",
                Guest = r.GuestName,
                Rooms = $"Room {r.RoomNumbersDisplay}",
                Arrival = r.CheckInDate.ToString("MMM dd, yyyy"),
                Billing = r.PaymentStatus,
                Source = r
            }).ToList();

            if (dgv.Columns["Source"] != null) dgv.Columns["Source"].Visible = false;

            Reservation? target = _preselectResId.HasValue
                ? arrivals.FirstOrDefault(r => r.ReservationID == _preselectResId.Value)
                : arrivals.FirstOrDefault();

            if (target != null)
                SelectReservation(target);
            else
            {
                _selectedRes = null;
                lblDetails.Text = "No reserved arrivals waiting for check-in.";
                btnOpenBilling.Enabled = false;
                btnConfirmCheckIn.Enabled = false;
            }
        }

        private void SelectReservation(Reservation res)
        {
            _selectedRes = res;
            bool isFuture = res.CheckInDate.Date > DateTime.Today;
            lblDetails.Text =
                $"Reservation: #{res.ReservationID} — {res.GuestName}\r\n" +
                $"Room(s): Room {res.RoomNumbersDisplay}\r\n" +
                $"Dates: {res.CheckInDate:MMM dd, yyyy} → {res.CheckOutDate:MMM dd, yyyy}\r\n" +
                $"Invoice: {res.PaymentStatus} ({WinTheme.FormatCurrency(res.AmountPaid)} / {WinTheme.FormatCurrency(res.GrandTotal)})\r\n" +
                (isFuture ? "⚠ Future Arrival — Check-in blocked until scheduled date." : "✓ Ready for Check-In today.");

            txtKeyCardNo.Text = string.IsNullOrWhiteSpace(res.KeyCardNo) ? $"KC-{res.RoomNumbersDisplay.Replace(", ", "-")}" : res.KeyCardNo;
            btnOpenBilling.Enabled = true;
            btnConfirmCheckIn.Enabled = true;
        }

        private void btnConfirmCheckIn_Click(object? sender, EventArgs e)
        {
            if (_selectedRes == null) return;

            if (!chkIdVerified.Checked || !chkKeyIssued.Checked)
            {
                MessageBox.Show("Please verify Guest ID and Key Card issuance first.", "Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKeyCardNo.Text))
            {
                MessageBox.Show("Key Card Number is required.", "Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_selectedRes.CheckInDate.Date > DateTime.Today)
            {
                MessageBox.Show($"Cannot check in a future reservation before its scheduled check-in date ({_selectedRes.CheckInDate:MMM dd, yyyy}).", "Early Check-In Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedRes.BalanceDue > 0)
            {
                using var dlg = new BillingDialog(_selectedRes, BillingDialog.BillingMode.CheckInConfirm, txtKeyCardNo.Text.Trim());
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Guest checked in! Room status is now Occupied.", "Checked In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _onCheckedInSwitchToCheckOut?.Invoke();
                }
                return;
            }

            if (_ops.CompleteCheckIn(_selectedRes, txtKeyCardNo.Text.Trim(), true, true, null, null, 0m, 0m, out string msg))
            {
                MessageBox.Show(msg, "Checked In", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _onCheckedInSwitchToCheckOut?.Invoke();
            }
            else
            {
                MessageBox.Show(msg, "Check-In Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
