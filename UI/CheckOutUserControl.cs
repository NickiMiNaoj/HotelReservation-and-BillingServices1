using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class CheckOutUserControl : UserControl
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private Reservation? _selectedRes;

        public CheckOutUserControl()
        {
            InitializeComponent();
            WinTheme.StyleGrid(dgv);
            WireEvents();
            this.Load += (s, e) => RefreshActiveStays();
        }

        private void WireEvents()
        {
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is StayRow row)
                    SelectStay(row.Source);
            };
            btnStep1AddOns.Click += (s, e) =>
            {
                if (_selectedRes == null) return;
                using var dlg = new AddOnsDialog(_selectedRes);
                dlg.ShowDialog(this);
                RefreshActiveStays(_selectedRes.ReservationID);
            };
            btnStep2Billing.Click += (s, e) =>
            {
                if (_selectedRes == null) return;
                using var dlg = new BillingDialog(_selectedRes, BillingDialog.BillingMode.CheckOutVerify);
                dlg.ShowDialog(this);
                RefreshActiveStays(_selectedRes.ReservationID);
            };
            btnFinalize.Click += (s, e) =>
            {
                if (_selectedRes == null || !_selectedRes.AddOnsReviewed || !_selectedRes.BillingVerified) return;
                if (_ops.SettleAndCheckOut(_selectedRes.ReservationID, 0m, null, null, 0m, completeStay: true, out string msg))
                {
                    MessageBox.Show(msg, "Checked Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshActiveStays();
                }
                else
                {
                    MessageBox.Show(msg, "Check-Out Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
        }

        private sealed class StayRow
        {
            public string ResID { get; init; } = string.Empty;
            public string GuestName { get; init; } = string.Empty;
            public string Rooms { get; init; } = string.Empty;
            public string AddOns { get; init; } = string.Empty;
            public string BalanceDue { get; init; } = string.Empty;
            public Reservation Source { get; init; } = null!;
        }

        private void RefreshActiveStays(int? keepResId = null)
        {
            List<Reservation> stays = _ops.GetReservations("Checked-In", null);
            dgv.DataSource = stays.Select(r => new StayRow
            {
                ResID = $"#{r.ReservationID}",
                GuestName = r.GuestName,
                Rooms = $"Room {r.RoomNumbersDisplay}",
                AddOns = WinTheme.FormatCurrency(r.AdditionalCharges),
                BalanceDue = WinTheme.FormatCurrency(r.BalanceDue),
                Source = r
            }).ToList();

            if (dgv.Columns["Source"] != null) dgv.Columns["Source"].Visible = false;

            Reservation? target = keepResId.HasValue
                ? stays.FirstOrDefault(r => r.ReservationID == keepResId.Value)
                : stays.FirstOrDefault();

            if (target != null)
                SelectStay(target);
            else
            {
                _selectedRes = null;
                lblSummary.Text = "No active checked-in guests at the moment.";
                lblSteps.Text = "Select an active stay to begin check-out.";
                btnStep1AddOns.Enabled = false;
                btnStep2Billing.Enabled = false;
                btnFinalize.Enabled = false;
            }
        }

        private void SelectStay(Reservation res)
        {
            _selectedRes = res;
            lblSummary.Text =
                $"Guest: {res.GuestName}\r\n" +
                $"Room(s): Room {res.RoomNumbersDisplay}\r\n" +
                $"Room Charges (net of {res.DiscountRate}% disc.): {WinTheme.FormatCurrency(res.NetRoomTotal)}\r\n" +
                $"Add-Ons Total: {WinTheme.FormatCurrency(res.AdditionalCharges)}\r\n" +
                $"12% VAT Included: {WinTheme.FormatCurrency(res.VatAmount)}   |   Balance Due: {WinTheme.FormatCurrency(res.BalanceDue)}";

            lblSteps.Text =
                "Required Steps Before Check-Out:\r\n" +
                $"Step 1: Add-Ons Reviewed / Confirmed — {(res.AddOnsReviewed ? "✓ Completed" : "Pending")}\r\n" +
                $"Step 2: Billing & Invoice Verified — {(res.BillingVerified ? "✓ Completed" : "Pending")}";

            btnStep1AddOns.Text = res.AddOnsReviewed ? "1. Add-Ons Dialog ✓" : "1. Add-Ons Dialog";
            btnStep2Billing.Text = res.BillingVerified ? "2. Billing & Invoice ✓" : "2. Billing & Invoice";

            btnStep1AddOns.Enabled = true;
            btnStep2Billing.Enabled = true;
            btnFinalize.Enabled = res.AddOnsReviewed && res.BillingVerified && res.BalanceDue <= 0m;
        }
    }
}
