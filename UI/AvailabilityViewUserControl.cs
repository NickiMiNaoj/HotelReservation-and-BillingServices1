using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AvailabilityViewUserControl : UserControl
    {
        private readonly string _userRole;
        private readonly HotelOperationsController _ops = new HotelOperationsController();
        private readonly List<int> _selectedRoomIds = new List<int>();
        private List<Room> _currentRooms = new List<Room>();

        public event Action<List<Room>, DateTime, DateTime>? BookRoomsRequested;

        public AvailabilityViewUserControl() : this(UserSession.CurrentRole) { }

        public AvailabilityViewUserControl(string userRole)
        {
            _userRole = string.IsNullOrWhiteSpace(userRole) ? UserSession.CurrentRole : userRole;
            InitializeComponent();
            InitializeState();
            WireEvents();
            this.Load += (s, e) => RefreshRooms();
        }

        private void InitializeState()
        {
            bool isAdmin = _userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            dtpCheckIn.MinDate = DateTime.Today;
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.MinDate = DateTime.Today.AddDays(1);
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
            cmbType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            btnPrimaryAction.Text = isAdmin ? "+ Add Room" : "Select Room(s) to Book";
            btnPrimaryAction.Enabled = isAdmin;
        }

        private void WireEvents()
        {
            bool isAdmin = _userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            dtpCheckIn.ValueChanged += (s, e) =>
            {
                dtpCheckOut.MinDate = dtpCheckIn.Value.Date.AddDays(1);
                if (dtpCheckOut.Value.Date < dtpCheckOut.MinDate)
                    dtpCheckOut.Value = dtpCheckOut.MinDate;
                _selectedRoomIds.Clear();
                RefreshRooms();
            };

            dtpCheckOut.ValueChanged += (s, e) =>
            {
                _selectedRoomIds.Clear();
                RefreshRooms();
            };

            cmbType.SelectedIndexChanged += (s, e) => RefreshRooms();
            cmbStatus.SelectedIndexChanged += (s, e) =>
            {
                _selectedRoomIds.Clear();
                RefreshRooms();
            };

            btnPrimaryAction.Click += (s, e) =>
            {
                if (isAdmin)
                {
                    using var editor = new RoomEditorDialog(null);
                    if (editor.ShowDialog(this) == DialogResult.OK)
                        RefreshRooms();
                }
                else
                {
                    var selected = _currentRooms.Where(r => _selectedRoomIds.Contains(r.RoomID)).ToList();
                    if (selected.Count > 0)
                        BookRoomsRequested?.Invoke(selected, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date);
                }
            };
        }

        public void RefreshRooms()
        {
            try
            {
                DateTime ci = dtpCheckIn.Value.Date;
                DateTime co = dtpCheckOut.Value.Date;
                int nights = Math.Max(1, (co - ci).Days);
                string type = cmbType.SelectedItem?.ToString() ?? "All Types";
                string status = cmbStatus.SelectedItem?.ToString() ?? "Available";

                _currentRooms = _ops.GetRoomsForAvailability(ci, co, type, status);
                flpCards.Controls.Clear();

                if (_currentRooms.Count == 0)
                {
                    flpCards.Controls.Add(new Label
                    {
                        Text = $"No rooms found matching status \"{status}\" and type \"{type}\".",
                        Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                        ForeColor = Color.DimGray,
                        AutoSize = true,
                        Padding = new Padding(20)
                    });
                }
                else
                {
                    foreach (Room room in _currentRooms)
                        flpCards.Controls.Add(CreateRoomCard(room, nights));
                }

                UpdateSummaryBanner(nights, status);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load rooms: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummaryBanner(int nights, string status)
        {
            bool isAdmin = _userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            var selected = _currentRooms.Where(r => _selectedRoomIds.Contains(r.RoomID)).ToList();

            if (isAdmin)
            {
                lblSummary.Text = $"Showing: {status} ({_currentRooms.Count} room(s) • {dtpCheckIn.Value:MMM dd} → {dtpCheckOut.Value:MMM dd}, {nights} night(s)) • Admin Date Range Filter";
            }
            else if (selected.Count == 0)
            {
                btnPrimaryAction.Enabled = false;
                btnPrimaryAction.Text = "Select Room(s) to Book";
                lblSummary.Text = $"Showing: {status} ({_currentRooms.Count} room(s) • {nights} night(s)) — Select 1 or more available room cards to book.";
            }
            else
            {
                decimal estTotal = selected.Sum(r => r.NightlyRate * nights);
                btnPrimaryAction.Enabled = true;
                btnPrimaryAction.Text = $"Book Selected ({selected.Count}) →";
                lblSummary.Text = $"Selected: Room {string.Join(", ", selected.Select(r => r.RoomNumber))} — Est. Total: {WinTheme.FormatCurrency(estTotal)} ({nights} night(s))";
            }
        }

        private Panel CreateRoomCard(Room room, int nights)
        {
            bool isAdmin = _userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            bool isAvailable = room.LiveStatus.Equals("Available", StringComparison.OrdinalIgnoreCase);
            bool isSelected = _selectedRoomIds.Contains(room.RoomID);

            var card = new Panel
            {
                Width = 368,
                Height = 420,
                Margin = new Padding(10),
                BackColor = isSelected ? ColorTranslator.FromHtml("#ECFDF5") : Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pic = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 164,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = WinTheme.CreateRoomPreviewBitmap(room.RoomType, room.BedCount, 368, 164)
            };

            var (badgeBack, badgeFore) = WinTheme.GetStatusColors(room.LiveStatus);
            pic.Controls.Add(new Label
            {
                Text = room.LiveStatus,
                BackColor = badgeBack,
                ForeColor = badgeFore,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Location = new Point(10, 34)
            });

            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 12) };

            var btnDetails = new Button
            {
                Text = "Details",
                BackColor = WinTheme.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Size = new Size(92, 38),
                Location = new Point(126, 200)
            };
            btnDetails.FlatAppearance.BorderSize = 0;
            btnDetails.Click += (s, e) =>
            {
                using var details = new RoomDetailsDialog(room, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date);
                if (details.ShowDialog(this) == DialogResult.OK)
                    RefreshRooms();
            };

            var btnAction = new Button
            {
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Size = new Size(124, 38),
                Location = new Point(226, 200)
            };
            btnAction.FlatAppearance.BorderSize = 0;

            if (isAdmin)
            {
                btnAction.Text = "Edit Rate";
                btnAction.BackColor = WinTheme.GoldAccent;
                btnAction.ForeColor = Color.White;
                btnAction.Click += (s, e) =>
                {
                    using var editor = new RoomEditorDialog(room);
                    if (editor.ShowDialog(this) == DialogResult.OK)
                        RefreshRooms();
                };
            }
            else
            {
                btnAction.Enabled = isAvailable;
                btnAction.Text = isSelected ? "✓ Selected" : (isAvailable ? "Select" : room.LiveStatus);
                btnAction.BackColor = isSelected ? WinTheme.SeaGreen : (isAvailable ? ColorTranslator.FromHtml("#E2E8F0") : ColorTranslator.FromHtml("#F1F5F9"));
                btnAction.ForeColor = isSelected ? Color.White : (isAvailable ? WinTheme.WinNavy : Color.Gray);
                btnAction.Click += (s, e) =>
                {
                    if (_selectedRoomIds.Contains(room.RoomID))
                        _selectedRoomIds.Remove(room.RoomID);
                    else
                        _selectedRoomIds.Add(room.RoomID);
                    RefreshRooms();
                };
            }

            body.Controls.AddRange(new Control[]
            {
                new Label { Text = $"Room {room.RoomNumber} — {room.RoomType}", Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = WinTheme.WinNavy, Location = new Point(12, 8), Size = new Size(284, 26) },
                new Label { Text = $"Fl {room.Floor}", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = Color.Gray, Location = new Point(300, 10), Size = new Size(54, 22), TextAlign = ContentAlignment.TopRight },
                new Label { Text = $"{room.QueenBedLabel} • Max {room.MaxCapacity} Person(s)", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = WinTheme.SteelBlue, Location = new Point(12, 38), Size = new Size(342, 24) },
                new Label { Text = string.IsNullOrWhiteSpace(room.Amenities) ? "Standard Room Amenities" : room.Amenities, Font = new Font("Segoe UI", 10f), ForeColor = Color.DimGray, Location = new Point(12, 66), Size = new Size(342, 48) },
                new Label { Text = $"{WinTheme.FormatCurrency(room.NightlyRate)} / night", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = WinTheme.WinNavy, Location = new Point(12, 122), Size = new Size(240, 26) },
                new Label { Text = $"{WinTheme.FormatCurrency(room.NightlyRate * nights)} ({nights}n)", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = WinTheme.SeaGreen, Location = new Point(12, 152), Size = new Size(240, 24) },
                btnDetails, btnAction
            });
            card.Controls.Add(body);
            card.Controls.Add(pic);
            return card;
        }
    }
}
