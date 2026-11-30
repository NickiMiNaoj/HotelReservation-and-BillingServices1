using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class BillingDialog : Form
    {
        public enum BillingMode { CheckInVerify, CheckInConfirm, CheckOutVerify }

        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly Reservation _res;
        private readonly BillingMode _mode;
        private readonly string _keyCardNo;
        private readonly string _guestContact;

        public BillingDialog(Reservation res, BillingMode mode, string keyCardNo = "", string guestContact = "")
        {
            _res = res;
            _mode = mode;
            _keyCardNo = keyCardNo;
            _guestContact = guestContact;

            InitializeComponent();
            BindData();
            WireEvents();
            UpdateState();
        }

        private void BindData()
        {
            this.Text = $"Billing & Invoice Dialog — Reservation #{_res.ReservationID}";
            lblHeaderTitle.Text = $"Billing && Invoice Dialog — Reservation #{_res.ReservationID}";
            lblHeaderSub.Text = $"Guest: {_res.GuestName} • Room {_res.RoomNumbersDisplay}";

            lblSummary.ForeColor = _res.BalanceDue > 0 ? Color.Firebrick : WinTheme.SeaGreen;
            lblSummary.Text =
                $"Room Charges Subtotal:  {WinTheme.FormatCurrency(_res.RoomSubtotal)}\r\n" +
                $"Discount ({_res.DiscountRate}%):  -{WinTheme.FormatCurrency(_res.Discount)}\r\n" +
                $"Add-Ons && Services:  +{WinTheme.FormatCurrency(_res.AdditionalCharges)}\r\n" +
                $"VATable Sales:  {WinTheme.FormatCurrency(_res.VatableAmount)}   |   12% VAT:  {WinTheme.FormatCurrency(_res.VatAmount)}\r\n" +
                $"Grand Total (VAT Incl.):  {WinTheme.FormatCurrency(_res.GrandTotal)}\r\n" +
                $"Prior Paid:  -{WinTheme.FormatCurrency(_res.AmountPaid)}   |   BALANCE DUE NOW:  {WinTheme.FormatCurrency(_res.BalanceDue)}";

            bool hasBalance = _res.BalanceDue > 0;
            lblMethod.Visible = hasBalance;
            cmbMethod.Visible = hasBalance;
            pnlCash.Visible = hasBalance;
            pnlDigital.Visible = false;
            lblCleared.Visible = !hasBalance;

            if (hasBalance)
            {
                cmbMethod.SelectedIndex = 0;
                nudTendered.Value = _res.BalanceDue;
            }

            btnSubmit.Text = _mode == BillingMode.CheckInConfirm
                ? "Settle, Print Receipt && Complete Check-In"
                : (_res.BalanceDue > 0 ? "Settle Balance && Print Receipt" : "Verify Invoice && Print Receipt");
        }

        private void WireEvents()
        {
            cmbMethod.SelectedIndexChanged += (s, e) =>
            {
                bool isCash = cmbMethod.SelectedItem?.ToString() == "Cash";
                pnlCash.Visible = isCash;
                pnlDigital.Visible = !isCash;
                UpdateState();
            };

            txtRefNo.TextChanged += (s, e) =>
            {
                txtRefNo.Text = WinTheme.DigitsOnly(txtRefNo.Text, 16);
                txtRefNo.SelectionStart = txtRefNo.Text.Length;
                UpdateState();
            };

            nudTendered.ValueChanged += (s, e) => UpdateState();
            btnClose.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnSubmit.Click += SubmitBilling;
        }

        private void UpdateState()
        {
            if (_res.BalanceDue <= 0)
            {
                btnSubmit.Enabled = true;
                return;
            }

            string method = cmbMethod.SelectedItem?.ToString() ?? "Cash";
            if (method == "Cash")
            {
                decimal change = Math.Max(0m, nudTendered.Value - _res.BalanceDue);
                lblChange.Text = $"Change Due: {WinTheme.FormatCurrency(change)}";
                btnSubmit.Enabled = nudTendered.Value >= _res.BalanceDue;
            }
            else
            {
                string refNo = txtRefNo.Text.Trim();
                lblRefCounter.Text = $"{refNo.Length} / 16 digits";
                lblRefCounter.ForeColor = refNo.Length == 16 ? WinTheme.SeaGreen : Color.DarkOrange;
                btnSubmit.Enabled = Regex.IsMatch(refNo, @"^\d{16}$");
            }
        }

        private void SubmitBilling(object? sender, EventArgs e)
        {
            decimal paidNow = _res.BalanceDue;
            string method = paidNow > 0 ? (cmbMethod.SelectedItem?.ToString() ?? "Cash") : "Settled";
            decimal tendered = paidNow > 0 && method == "Cash" ? nudTendered.Value : paidNow;
            string? refNo = paidNow > 0 && method != "Cash" ? txtRefNo.Text.Trim() : null;

            bool ok;
            string msg;

            if (_mode == BillingMode.CheckInConfirm)
                ok = _ops.CompleteCheckIn(_res, _keyCardNo, true, true, method, refNo, paidNow, tendered, out msg);
            else
                ok = _ops.SettleAndCheckOut(_res.ReservationID, paidNow, method, refNo, tendered, completeStay: false, out msg);

            if (!ok)
            {
                MessageBox.Show(msg, "Billing Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _res.AmountPaid += paidNow;
            List<ReservationAddOn> addOns = _ops.GetAddOns(_res.ReservationID);
            string title = _mode == BillingMode.CheckOutVerify
                ? "OFFICIAL CHECK-OUT INVOICE & RECEIPT"
                : "OFFICIAL CHECK-IN BILLING RECEIPT";

            using var rcpt = new ReceiptPreviewDialog(
                _res, _guestContact, title, method, refNo ?? string.Empty,
                paidNow, tendered, method == "Cash" ? Math.Max(0m, tendered - paidNow) : 0m, addOns);
            rcpt.ShowDialog(this);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
