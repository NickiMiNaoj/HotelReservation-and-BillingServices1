using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class AvailabilityViewUserControl : UserControl
    {
        private readonly RoomAvailabilityController _controller = new RoomAvailabilityController();
        private readonly RoomController _roomController = new RoomController();
        private readonly List<Room> _selectedRooms = new List<Room>();
        private readonly string _userRole;
        private bool _isInitializing = true;

        private bool IsAdmin => _userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        public event Action<int, DateTime, DateTime>? BookRoomRequested;
        public event Action<List<Room>, DateTime, DateTime>? BookRoomsRequested;

        public AvailabilityViewUserControl() : this("Front Desk")
        {
        }

        public AvailabilityViewUserControl(string userRole)
        {
            InitializeComponent();
            _userRole = string.IsNullOrWhiteSpace(userRole) ? "Front Desk" : userRole.Trim();

            ApplyRoleUI();
            WireEvents();
        }

        private void ApplyRoleUI()
        {
            btnAddRoom.Visible = IsAdmin;
            btnBookSelected.Visible = !IsAdmin;
            btnViewDetails.Visible = !IsAdmin;
            lblSelectionSummary.Visible = !IsAdmin;
        }

        private void WireEvents()
        {
            this.Load += AvailabilityViewUserControl_Load;
            btnAddRoom.Click += btnAddRoom_Click;
            btnViewDetails.Click += btnViewRoomDetails_Click;
            btnBookSelected.Click += btnBookSelectedRoom_Click;

            // Auto-refresh FlowLayoutPanel when status, room type, or dates change
            cmbStatus.SelectedIndexChanged += FilterChanged;
            cmbRoomType.SelectedIndexChanged += FilterChanged;
            dtpCheckIn.ValueChanged += DateFilterChanged;
            dtpCheckOut.ValueChanged += FilterChanged;
        }

        private void AvailabilityViewUserControl_Load(object? sender, EventArgs e)
        {
            _isInitializing = true;

            DateTime today = DateTime.Today;
            dtpCheckIn.MinDate = today;
            dtpCheckIn.Value = today.AddHours(12); // 12:00 PM Check-In

            dtpCheckOut.MinDate = today.AddDays(1);
            dtpCheckOut.Value = today.AddDays(1).AddHours(10); // 10:00 AM Check-Out (2-hour cleaning gap)

            LoadRoomTypes();
            cmbStatus.SelectedIndex = 0; // Default to "Available"

            _isInitializing = false;
            LoadRoomCards();
        }

        private void DateFilterChanged(object? sender, EventArgs e)
        {
            if (_isInitializing) return;

            _isInitializing = true;

            dtpCheckIn.Value = dtpCheckIn.Value.Date.AddHours(12);

            DateTime minCheckOut = dtpCheckIn.Value.Date.AddDays(1);
            dtpCheckOut.MinDate = minCheckOut;

            if (dtpCheckOut.Value.Date < minCheckOut)
                dtpCheckOut.Value = minCheckOut.AddHours(10); // 10:00 AM Check-Out
            else
                dtpCheckOut.Value = dtpCheckOut.Value.Date.AddHours(10);

            _isInitializing = false;
            LoadRoomCards();
        }

        private void FilterChanged(object? sender, EventArgs e)
        {
            if (!_isInitializing)
                LoadRoomCards();
        }

        private void LoadRoomTypes()
        {
            cmbRoomType.Items.Clear();
            cmbRoomType.Items.Add("All Types");

            DataTable types = _controller.GetRoomTypes();
            foreach (DataRow row in types.Rows)
            {
                string typeName = row["RoomType"]?.ToString() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(typeName) && !cmbRoomType.Items.Contains(typeName))
                    cmbRoomType.Items.Add(typeName);
            }

            cmbRoomType.SelectedIndex = 0;
        }

        private int CalculateNights()
        {
            int nights = (dtpCheckOut.Value.Date - dtpCheckIn.Value.Date).Days;
            return Math.Max(1, nights);
        }

        private void LoadRoomCards()
        {
            try
            {
                string selectedType = cmbRoomType.SelectedItem?.ToString() ?? "All Types";
                string selectedStatus = cmbStatus.SelectedItem?.ToString() ?? "Available";

                DataTable dt = _controller.SearchRooms(
                    dtpCheckIn.Value,
                    dtpCheckOut.Value,
                    selectedType,
                    selectedStatus);

                int nights = CalculateNights();

                flpRooms.SuspendLayout();
                foreach (Control oldCard in flpRooms.Controls)
                {
                    oldCard.Dispose();
                }
                flpRooms.Controls.Clear();
                _selectedRooms.Clear();

                if (dt.Rows.Count == 0)
                {
                    Label lblEmpty = new Label
                    {
                        Text = $"No rooms found with status '{selectedStatus}' for the selected filter.",
                        Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                        ForeColor = Color.DimGray,
                        Size = new Size(1380, 120),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    flpRooms.Controls.Add(lblEmpty);
                }
                else
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        Room room = MapRowToRoom(row);
                        var card = new RoomCardControl(room, nights, IsAdmin);

                        card.SelectionChanged += (s, isSelected) =>
                        {
                            if (isSelected)
                            {
                                if (!_selectedRooms.Any(r => r.RoomID == room.RoomID))
                                    _selectedRooms.Add(room);
                            }
                            else
                            {
                                _selectedRooms.RemoveAll(r => r.RoomID == room.RoomID);
                            }

                            UpdateSelectionSummary();
                        };

                        card.DetailsClicked += (s, e) => ShowRoomDetails(room);
                        card.EditRoomClicked += (s, e) => OpenRoomEditor(room);
                        card.StatusChangeClicked += (s, e) => OpenStatusChanger(room);

                        flpRooms.Controls.Add(card);
                    }
                }

                flpRooms.ResumeLayout();
                UpdateSelectionSummary();

                lblStatus.Text = $"Showing: {selectedStatus} ({dt.Rows.Count} room(s))";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Rooms View: Error";
                MessageBox.Show(ex.Message, "Rooms Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static Room MapRowToRoom(DataRow row)
        {
            return new Room
            {
                RoomID = Convert.ToInt32(row["RoomID"]),
                RoomNumber = row["Room No."]?.ToString() ?? string.Empty,
                RoomType = row["Type"]?.ToString() ?? string.Empty,
                NightlyRate = Convert.ToDecimal(row["Rate"]),
                Floor = Convert.ToInt32(row["Floor"]),
                MaxCapacity = Convert.ToInt32(row["Max Capacity"]),
                BedType = row.Table.Columns.Contains("BedType") ? row["BedType"]?.ToString() ?? "1 Bed" : "1 Bed",
                Description = row.Table.Columns.Contains("Description") ? row["Description"]?.ToString() ?? string.Empty : string.Empty,
                Amenities = row.Table.Columns.Contains("Amenities") ? row["Amenities"]?.ToString() ?? string.Empty : string.Empty,
                Status = row["Status"]?.ToString() ?? "Available"
            };
        }

        private void UpdateSelectionSummary()
        {
            int count = _selectedRooms.Count;
            int nights = CalculateNights();
            decimal grandTotal = _selectedRooms.Sum(r => r.NightlyRate * nights);

            btnBookSelected.Enabled = count > 0;
            btnBookSelected.Text = count == 1
                ? "Book Selected Room (1)"
                : $"Book Selected Rooms ({count})";

            if (count == 0)
            {
                lblSelectionSummary.Text = "No rooms selected.";
            }
            else
            {
                string roomNumbers = string.Join(", ", _selectedRooms.Select(r => r.RoomNumber));
                lblSelectionSummary.Text = $"Selected: {count} Room(s) [{roomNumbers}] — Grand Total: {grandTotal:N2}";
            }
        }

        // Front Desk & Admin: Change Room Status (Available, Needs Housekeeping, Under Maintenance)
        private void OpenStatusChanger(Room room)
        {
            if (room.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase) ||
                room.Status.Equals("Booked", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"Room {room.RoomNumber} is currently {room.Status} and its status cannot be changed manually.",
                    "Status Locked",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using Form dlg = new Form
            {
                Text = $"Update Status — Room {room.RoomNumber}",
                Size = new Size(390, 220),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblInfo = new Label
            {
                Text = $"Current Status: {room.Status}\nSelect new status for Room {room.RoomNumber}:",
                Location = new Point(22, 18),
                Size = new Size(330, 42)
            };

            ComboBox cboNewStatus = new ComboBox
            {
                Location = new Point(22, 68),
                Width = 325,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboNewStatus.Items.AddRange(new object[] { "Available", "Needs Housekeeping", "Under Maintenance" });
            cboNewStatus.SelectedItem = cboNewStatus.Items.Contains(room.Status) ? room.Status : "Available";

            Button btnSave = new Button
            {
                Text = "Update Status",
                Location = new Point(125, 118),
                Size = new Size(115, 36),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(250, 118),
                Size = new Size(97, 36)
            };

            btnCancel.Click += (s, e) => dlg.Close();
            btnSave.Click += (s, e) =>
            {
                string chosen = cboNewStatus.SelectedItem?.ToString() ?? "Available";
                if (!_roomController.ChangeRoomStatus(room.RoomID, room.Status, chosen, dtpCheckIn.Value, dtpCheckOut.Value, out string msg))
                {
                    MessageBox.Show(msg, "Cannot Change Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(msg, "Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };

            dlg.Controls.AddRange(new Control[] { lblInfo, cboNewStatus, btnSave, btnCancel });

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadRoomCards();
            }
        }

        // Admin: Add New Room Dialog
        private void btnAddRoom_Click(object? sender, EventArgs e)
        {
            OpenRoomEditor(null);
        }

        // Admin: Add or Edit Room & Rate Modal Dialog
        private void OpenRoomEditor(Room? existingRoom)
        {
            bool isEdit = existingRoom != null;
            bool isLockedByBooking = isEdit &&
                (existingRoom!.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase) ||
                 existingRoom!.Status.Equals("Booked", StringComparison.OrdinalIgnoreCase));

            using Form dlg = new Form
            {
                Text = isEdit ? $"Edit Room {existingRoom!.RoomNumber}" : "Add New Room",
                Size = new Size(440, 470),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblNo = new Label { Text = "Room Number:", Location = new Point(25, 22), AutoSize = true };
            TextBox txtNo = new TextBox { Location = new Point(160, 19), Width = 230, Text = existingRoom?.RoomNumber ?? "" };

            Label lblType = new Label { Text = "Room Type:", Location = new Point(25, 62), AutoSize = true };
            ComboBox cboType = new ComboBox { Location = new Point(160, 59), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cboType.Items.AddRange(new object[] { "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cboType.SelectedItem = existingRoom?.RoomType ?? "Standard";
            if (cboType.SelectedIndex < 0) cboType.SelectedIndex = 0;

            Label lblRate = new Label { Text = "Nightly Rate:", Location = new Point(25, 102), AutoSize = true };
            NumericUpDown nudRate = new NumericUpDown { Location = new Point(160, 99), Width = 230, Maximum = 100000, DecimalPlaces = 2, Value = existingRoom?.NightlyRate > 0 ? existingRoom.NightlyRate : 100m };

            Label lblCap = new Label { Text = "Max Capacity:", Location = new Point(25, 142), AutoSize = true };
            NumericUpDown nudCap = new NumericUpDown { Location = new Point(160, 139), Width = 230, Minimum = 1, Maximum = 10, Value = existingRoom?.MaxCapacity > 0 ? existingRoom.MaxCapacity : 2 };

            Label lblBed = new Label { Text = "Beds (Max 3):", Location = new Point(25, 182), AutoSize = true };
            ComboBox cboBed = new ComboBox { Location = new Point(160, 179), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cboBed.Items.AddRange(new object[] { "1 Bed", "2 Beds", "3 Beds" });
            cboBed.SelectedItem = cboBed.Items.Contains(existingRoom?.BedType) ? existingRoom!.BedType : "1 Bed";

            Label lblStat = new Label { Text = "Room Status:", Location = new Point(25, 222), AutoSize = true };
            ComboBox cboStat = new ComboBox { Location = new Point(160, 219), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            cboStat.Items.AddRange(new object[] { "Available", "Needs Housekeeping", "Under Maintenance" });
            if (isLockedByBooking)
            {
                cboStat.Items.Insert(0, existingRoom!.Status);
                cboStat.SelectedIndex = 0;
                cboStat.Enabled = false; // Prevent changing status while Occupied or Booked
            }
            else
            {
                cboStat.SelectedItem = cboStat.Items.Contains(existingRoom?.Status) ? existingRoom!.Status : "Available";
            }

            Label lblAmen = new Label { Text = "Amenities:", Location = new Point(25, 262), AutoSize = true };
            TextBox txtAmen = new TextBox { Location = new Point(160, 259), Width = 230, Text = existingRoom?.Amenities ?? "Wi-Fi, Air Conditioning, TV" };

            Label lblDesc = new Label { Text = "Description:", Location = new Point(25, 302), AutoSize = true };
            TextBox txtDesc = new TextBox { Location = new Point(160, 299), Width = 230, Height = 55, Multiline = true, Text = existingRoom?.Description ?? "" };

            Button btnSaveDlg = new Button { Text = isEdit ? "Update Room" : "Save Room", Location = new Point(160, 375), Size = new Size(115, 36), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelDlg = new Button { Text = "Cancel", Location = new Point(285, 375), Size = new Size(105, 36) };

            btnCancelDlg.Click += (s, e) => dlg.Close();
            btnSaveDlg.Click += (s, e) =>
            {
                Room model = new Room
                {
                    RoomID = existingRoom?.RoomID ?? 0,
                    RoomNumber = txtNo.Text.Trim(),
                    Floor = existingRoom?.Floor ?? 0,
                    RoomType = cboType.SelectedItem?.ToString() ?? "Standard",
                    NightlyRate = nudRate.Value,
                    MaxCapacity = (int)nudCap.Value,
                    BedType = cboBed.SelectedItem?.ToString() ?? "1 Bed",
                    Status = cboStat.SelectedItem?.ToString() ?? "Available",
                    Amenities = txtAmen.Text.Trim(),
                    Description = txtDesc.Text.Trim()
                };

                bool ok = isEdit
                    ? _roomController.UpdateRoom(model, out string msg)
                    : _roomController.AddRoom(model, out msg);

                if (!ok)
                {
                    MessageBox.Show(msg, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };

            dlg.Controls.AddRange(new Control[] { lblNo, txtNo, lblType, cboType, lblRate, nudRate, lblCap, nudCap, lblBed, cboBed, lblStat, cboStat, lblAmen, txtAmen, lblDesc, txtDesc, btnSaveDlg, btnCancelDlg });

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadRoomTypes();
                LoadRoomCards();
            }
        }

        private void btnViewRoomDetails_Click(object? sender, EventArgs e)
        {
            if (_selectedRooms.Count == 0)
            {
                MessageBox.Show("Select a room card first, or click 'Details' on any room card.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedRooms.Count > 1)
            {
                MessageBox.Show("Multiple rooms are selected. Click 'Details' directly on the room card you want to inspect.", "Multiple Rooms Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowRoomDetails(_selectedRooms[0]);
        }

        private void ShowRoomDetails(Room room)
        {
            string details =
                $"Room No.: {room.RoomNumber}\n" +
                $"Type: {room.RoomType}\n" +
                $"Beds: {room.BedType}\n" +
                $"Floor: {room.Floor}\n" +
                $"Max Capacity: {room.MaxCapacity}\n" +
                $"Nightly Rate: {room.NightlyRate:N2}\n" +
                $"Status: {room.Status}\n" +
                $"Amenities: {(string.IsNullOrWhiteSpace(room.Amenities) ? "-" : room.Amenities)}\n" +
                $"Description: {(string.IsNullOrWhiteSpace(room.Description) ? "-" : room.Description)}";

            // Show current occupant or booking info when Occupied or Booked
            RoomBookingInfo? booking = _roomController.GetRoomBookingDetails(room.RoomID, dtpCheckIn.Value, dtpCheckOut.Value);
            if (booking != null)
            {
                details +=
                    "\n\n--- Current Occupancy / Reservation Info ---\n" +
                    $"State: {booking.OccupancyState} ({booking.ReservationStatus})\n" +
                    $"Reservation ID: #{booking.ReservationID}\n" +
                    $"Guest Name: {booking.GuestName}\n" +
                    $"Contact No.: {(string.IsNullOrWhiteSpace(booking.Phone) ? "-" : booking.Phone)}\n" +
                    $"Email: {(string.IsNullOrWhiteSpace(booking.Email) ? "-" : booking.Email)}\n" +
                    $"Check-In: {booking.CheckInDate:MMM dd, yyyy}\n" +
                    $"Check-Out: {booking.CheckOutDate:MMM dd, yyyy}\n" +
                    $"Guests: {booking.NumAdults} Adult(s), {booking.NumChildren} Child(ren)";

                if (!string.IsNullOrWhiteSpace(booking.SpecialRequests))
                    details += $"\nSpecial Requests: {booking.SpecialRequests}";
            }

            MessageBox.Show(details, $"Room {room.RoomNumber} Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBookSelectedRoom_Click(object? sender, EventArgs e)
        {
            if (_selectedRooms.Count == 0)
            {
                MessageBox.Show("Please select at least one available room first.", "No Room Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Room? unavailable = _selectedRooms.FirstOrDefault(r => !r.Status.Equals("Available", StringComparison.OrdinalIgnoreCase));
            if (unavailable != null)
            {
                MessageBox.Show($"Room {unavailable.RoomNumber} is currently '{unavailable.Status}' and cannot be booked.", "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (BookRoomsRequested != null)
            {
                BookRoomsRequested.Invoke(new List<Room>(_selectedRooms), dtpCheckIn.Value, dtpCheckOut.Value);
                return;
            }

            if (BookRoomRequested != null)
            {
                BookRoomRequested.Invoke(_selectedRooms[0].RoomID, dtpCheckIn.Value, dtpCheckOut.Value);
            }
        }
    }
}