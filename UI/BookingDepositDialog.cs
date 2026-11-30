using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class BookingDepositDialog : Form
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly Guest _guest;
        private readonly List<Room> _rooms;
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _nights;
        private readonly int _maxPax;
        private readonly int _discountRate;
        private readonly string _discountLabel;
        private readonly decimal _roomSubtotal;
        private readonly decimal _discountAmount;
        private readonly decimal _netTotal;
        private readonly decimal _minDeposit50;

        public BookingDepositDialog(
            Guest guest,
            List<Room> rooms,
            DateTime checkIn,
            DateTime checkOut,
            int nights,
            int maxPax,
            int discountRate,
            string discountLabel,
            decimal roomSubtotal,
            decimal discountAmount,
            decimal netTotal,
            decimal minDeposit50)
        {
            _guest = guest;
            _rooms = rooms;
            _checkIn = checkIn;
            _checkOut = checkOut;
            _nights = nights;
            _maxPax = maxPax;
            _discountRate = discountRate;
            _discountLabel = discountLabel;
            _roomSubtotal = roomSubtotal;
            _discountAmount = discountAmount;
            _netTotal = netTotal;
            _minDeposit50 = minDeposit50;

            InitializeComponent();
            BindData();
            WireEvents();
            UpdateState();
        }

        private void BindData()
        {
            string roomNums = string.Join(", ", _rooms.Select(r => r.RoomNumber));
            lblHeaderSub.Text = $"Guest: {_guest.FullName} • Room {roomNums}";
            lblSummary.Text =
                $"Room Subtotal ({_nights}n): {WinTheme.FormatCurrency(_roomSubtotal)}   |   Discount ({_discountRate}%): -{WinTheme.FormatCurrency(_discountAmount)}\r\n" +
                $"Net Total Amount Due: {WinTheme.FormatCurrency(_netTotal)}\r\n" +
                $"Minimum Required Deposit (50%): {WinTheme.FormatCurrency(_minDeposit50)}";

            btn50.Text = $"50% Deposit ({WinTheme.FormatCurrency(_minDeposit50)})";
            btnFull.Text = $"Full Payment ({WinTheme.FormatCurrency(_netTotal)})";

            cmbMethod.SelectedIndex = 0;
            nudApplied.Minimum = _minDeposit50;
            nudApplied.Maximum = Math.Max(_minDeposit50, _netTotal);
            nudApplied.Value = _minDeposit50;
            nudTendered.Value = _minDeposit50;
        }

        private void WireEvents()
        {
            btn50.Click += (s, e) => { nudApplied.Value = _minDeposit50; nudTendered.Value = _minDeposit50; UpdateState(); };
            btnFull.Click += (s, e) => { nudApplied.Value = _netTotal; nudTendered.Value = _netTotal; UpdateState(); };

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

            nudApplied.ValueChanged += (s, e) => UpdateState();
            nudTendered.ValueChanged += (s, e) => UpdateState();
            btnBack.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnConfirm.Click += ConfirmPayment;
        }

        private void UpdateState()
        {
            string method = cmbMethod.SelectedItem?.ToString() ?? "Cash";
            decimal applied = nudApplied.Value;
            decimal remaining = Math.Max(0m, _netTotal - applied);

            if (method == "Cash")
            {
                decimal tendered = nudTendered.Value;
                decimal change = Math.Max(0m, tendered - applied);
                lblCashInfo.Text = $"Change Due: {WinTheme.FormatCurrency(change)}\r\nBalance at Check-In: {WinTheme.FormatCurrency(remaining)}";
                btnConfirm.Enabled = applied >= _minDeposit50 && applied <= _netTotal && tendered >= applied;
            }
            else
            {
                string refNo = txtRefNo.Text.Trim();
                lblRefCounter.Text = $"{refNo.Length} / 16 digits";
                lblRefCounter.ForeColor = refNo.Length == 16 ? WinTheme.SeaGreen : Color.DarkOrange;
                btnConfirm.Enabled = applied >= _minDeposit50 && applied <= _netTotal && Regex.IsMatch(refNo, @"^\d{16}$");
            }
        }

        private void ConfirmPayment(object? sender, EventArgs e)
        {
            string method = cmbMethod.SelectedItem?.ToString() ?? "Cash";
            decimal applied = nudApplied.Value;
            decimal tendered = method == "Cash" ? nudTendered.Value : applied;
            string? refNo = method == "Cash" ? null : txtRefNo.Text.Trim();

            if (_ops.CreateReservationWithDeposit(
                _guest.GuestID,
                _rooms.Select(r => r.RoomID).ToList(),
                _checkIn, _checkOut, _maxPax,
                _discountRate, _discountLabel,
                method, refNo, applied, tendered, _minDeposit50, _netTotal,
                out int newResId, out string msg))
            {
                var created = new Reservation
                {
                    ReservationID = newResId,
                    GuestID = _guest.GuestID,
                    GuestName = _guest.FullName,
                    RoomNumbersDisplay = string.Join(", ", _rooms.Select(r => $"{r.RoomNumber} ({r.RoomType})")),
                    CheckInDate = _checkIn,
                    CheckOutDate = _checkOut,
                    RoomSubtotal = _roomSubtotal,
                    DiscountRate = _discountRate,
                    DiscountLabel = _discountLabel,
                    Discount = _discountAmount,
                    AmountPaid = applied
                };

                string title = applied >= _netTotal
                    ? "OFFICIAL RESERVATION RECEIPT (FULL PAYMENT)"
                    : "OFFICIAL RESERVATION DEPOSIT RECEIPT (50%+)";

                using var rcpt = new ReceiptPreviewDialog(
                    created, _guest.ContactNumber, title, method, refNo ?? string.Empty,
                    applied, tendered, Math.Max(0m, tendered - applied), new List<ReservationAddOn>());
                rcpt.ShowDialog(this);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Booking Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
