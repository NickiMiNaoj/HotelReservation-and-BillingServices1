using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class NewReservationDialog : Form
    {
        private readonly GuestController _guestController = new GuestController();
        private readonly List<Room> _selectedRooms;
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _nights;
        private readonly int _totalMaxPax;
        private readonly decimal _roomSubtotal;
        private Guest? _selectedGuest;

        private static readonly (string Label, int Rate)[] DiscountOptions =
        {
            ("Regular / No Discount — 0%", 0),
            ("Senior Citizen / PWD — 20%", 20),
            ("Corporate / Partner Rate — 30%", 30),
            ("VIP / Management Promo — 50%", 50)
        };

        public NewReservationDialog(List<Room> selectedRooms, DateTime checkIn, DateTime checkOut)
        {
            _selectedRooms = selectedRooms;
            _checkIn = checkIn.Date;
            _checkOut = checkOut.Date;
            _nights = Math.Max(1, (_checkOut - _checkIn).Days);
            _totalMaxPax = selectedRooms.Sum(r => r.MaxCapacity);
            _roomSubtotal = selectedRooms.Sum(r => r.NightlyRate * _nights);

            InitializeComponent();
            WinTheme.StyleGrid(dgvGuests);
            BindData();
            WireEvents();
            LoadGuestList(string.Empty);
            RecalcTotals();
        }

        private void BindData()
        {
            bool isWalkIn = _checkIn == DateTime.Today;
            this.Text = $"New Room Reservation ({_selectedRooms.Count})";
            lblHeaderTitle.Text = this.Text;
            lblHeaderSub.Text = $"{(isWalkIn ? "Walk-In Booking" : "Advance Reservation")} • 50% Deposit or Full Payment Required";

            string roomsText = string.Join("\r\n", _selectedRooms.Select(r =>
                $"Room {r.RoomNumber} — {r.RoomType} ({r.QueenBedLabel}, Max {r.MaxCapacity})  |  {WinTheme.FormatCurrency(r.NightlyRate)}/night"));
            lblRoomsSummary.Text = $"{roomsText}\r\n\r\n{_totalMaxPax} Adult Pax count  •  below 3y.o was free.";

            txtCi.Text = _checkIn.ToString("MMM dd, yyyy");
            txtCo.Text = _checkOut.ToString("MMM dd, yyyy");

            qgDob.MaxDate = DateTime.Today;
            qgDob.Value = DateTime.Today.AddYears(-25);
            qgIdType.SelectedIndex = 2;

            cmbDiscount.Items.Clear();
            foreach (var opt in DiscountOptions) cmbDiscount.Items.Add(opt.Label);
            cmbDiscount.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            qgFirst.TextChanged += (s, e) => { qgFirst.Text = WinTheme.LettersOnly(qgFirst.Text); qgFirst.SelectionStart = qgFirst.Text.Length; };
            qgLast.TextChanged += (s, e) => { qgLast.Text = WinTheme.LettersOnly(qgLast.Text); qgLast.SelectionStart = qgLast.Text.Length; };
            qgPhone.TextChanged += (s, e) => { qgPhone.Text = WinTheme.DigitsOnly(qgPhone.Text, 11); qgPhone.SelectionStart = qgPhone.Text.Length; };

            btnQuickAdd.Click += (s, e) =>
            {
                bool show = !quickGuestPanel.Visible;
                quickGuestPanel.Visible = show;
                int delta = show ? 158 : -158;
                foreach (Control ctrl in new Control[] { txtGuestSearch, btnSearch, dgvGuests, lblSelG, txtSelectedGuest, lblDisc, cmbDiscount, lblDiscAmt, txtDiscountDisp, pnlTotals, btnCancel, btnProceed })
                    ctrl.Top += delta;
            };

            btnSaveQuick.Click += (s, e) =>
            {
                var g = new Guest
                {
                    FirstName = qgFirst.Text.Trim(),
                    LastName = qgLast.Text.Trim(),
                    DateOfBirth = qgDob.Value.Date,
                    ContactNumber = qgPhone.Text.Trim(),
                    EmailAddress = qgEmail.Text.Trim(),
                    IDType = qgIdType.SelectedItem?.ToString() ?? "National ID",
                    IDNumber = qgIdNumber.Text.Trim(),
                    Address = qgAddress.Text.Trim()
                };
                if (_guestController.AddGuest(g, out string msg))
                {
                    if (quickGuestPanel.Visible)
                    {
                        quickGuestPanel.Visible = false;
                        foreach (Control ctrl in new Control[] { txtGuestSearch, btnSearch, dgvGuests, lblSelG, txtSelectedGuest, lblDisc, cmbDiscount, lblDiscAmt, txtDiscountDisp, pnlTotals, btnCancel, btnProceed })
                            ctrl.Top -= 158;
                    }
                    _selectedGuest = g;
                    txtSelectedGuest.Text = $"#{g.GuestID} — {g.FullName} ({g.ContactNumber})";
                    LoadGuestList(txtGuestSearch.Text);
                    MessageBox.Show(msg, "Guest Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            txtGuestSearch.TextChanged += (s, e) => LoadGuestList(txtGuestSearch.Text);
            btnSearch.Click += (s, e) => LoadGuestList(txtGuestSearch.Text);

            dgvGuests.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvGuests.Rows[e.RowIndex].DataBoundItem is GuestRow row)
                {
                    _selectedGuest = row.Source;
                    txtSelectedGuest.Text = $"#{row.Source.GuestID} — {row.Source.FullName} ({row.Source.ContactNumber})";
                }
            };

            cmbDiscount.SelectedIndexChanged += (s, e) => RecalcTotals();
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            btnProceed.Click += (s, e) =>
            {
                if (_selectedGuest == null)
                {
                    MessageBox.Show("Please search and click a guest row first.", "Guest Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var opt = DiscountOptions[cmbDiscount.SelectedIndex];
                decimal discAmt = Math.Round(_roomSubtotal * opt.Rate / 100m, 0, MidpointRounding.AwayFromZero);
                decimal netTotal = Math.Max(0m, _roomSubtotal - discAmt);
                decimal minDeposit = Math.Ceiling(netTotal * 0.5m);

                using var depDlg = new BookingDepositDialog(
                    _selectedGuest, _selectedRooms, _checkIn, _checkOut, _nights,
                    _totalMaxPax, opt.Rate, opt.Label.Split('—')[0].Trim(),
                    _roomSubtotal, discAmt, netTotal, minDeposit);

                if (depDlg.ShowDialog(this) == DialogResult.OK)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
        }

        private sealed class GuestRow
        {
            public int ID { get; init; }
            public string FullName { get; init; } = string.Empty;
            public string ContactNo { get; init; } = string.Empty;
            public string IDType { get; init; } = string.Empty;
            public Guest Source { get; init; } = null!;
        }

        private void LoadGuestList(string query)
        {
            var guests = _guestController.GetAllGuests(includeDeleted: false, searchQuery: query);
            dgvGuests.DataSource = guests.Select(g => new GuestRow
            {
                ID = g.GuestID,
                FullName = g.FullName,
                ContactNo = g.ContactNumber,
                IDType = g.IDType,
                Source = g
            }).ToList();

            if (dgvGuests.Columns["Source"] != null)
                dgvGuests.Columns["Source"].Visible = false;
        }

        private void RecalcTotals()
        {
            var opt = DiscountOptions[Math.Max(0, cmbDiscount.SelectedIndex)];
            decimal discAmt = Math.Round(_roomSubtotal * opt.Rate / 100m, 0, MidpointRounding.AwayFromZero);
            decimal netTotal = Math.Max(0m, _roomSubtotal - discAmt);
            decimal minDeposit = Math.Ceiling(netTotal * 0.5m);

            txtDiscountDisp.Text = WinTheme.FormatCurrency(discAmt);
            lblTotals.Text =
                $"Room Subtotal ({_nights} night(s)):  {WinTheme.FormatCurrency(_roomSubtotal)}\r\n" +
                $"Discount Applied ({opt.Rate}%):  -{WinTheme.FormatCurrency(discAmt)}\r\n" +
                $"Net Total Due:  {WinTheme.FormatCurrency(netTotal)}    |    Required Minimum Deposit (50%):  {WinTheme.FormatCurrency(minDeposit)}";
        }
    }
}
