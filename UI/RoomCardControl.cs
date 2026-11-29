using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class RoomCardControl : UserControl
    {
        private readonly bool _isAdmin;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Room RoomData { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsSelected
        {
            get => !_isAdmin && chkSelectRoom.Checked;
            set
            {
                if (!_isAdmin)
                    chkSelectRoom.Checked = value;
            }
        }

        public event EventHandler<bool>? SelectionChanged;
        public event EventHandler? DetailsClicked;
        public event EventHandler? EditRoomClicked;
        public event EventHandler? StatusChangeClicked;

        public RoomCardControl() : this(new Room
        {
            RoomNumber = "101",
            Floor = 1,
            RoomType = "Standard",
            NightlyRate = 100m,
            MaxCapacity = 2,
            BedType = "1 Bed",
            Status = "Available",
            Amenities = "Wi-Fi, Air Conditioning, TV"
        }, 1, false)
        {
        }

        public RoomCardControl(Room room, int nights) : this(room, nights, false)
        {
        }

        public RoomCardControl(Room room, int nights, bool isAdmin)
        {
            InitializeComponent();
            RoomData = room ?? throw new ArgumentNullException(nameof(room));
            _isAdmin = isAdmin;

            WireEvents();
            BindData(nights);
        }

        private void WireEvents()
        {
            chkSelectRoom.CheckedChanged += ChkSelectRoom_CheckedChanged;
            btnCardDetails.Click += (s, e) => DetailsClicked?.Invoke(this, EventArgs.Empty);
            picRoom.Paint += PicRoom_Paint;

            // Allow clicking anywhere on the card surface to toggle selection (Front Desk only)
            this.Click += CardSurface_Click;
            foreach (Control ctrl in new Control[] { picRoom, lblRoomTitle, lblRoomSpecs, lblAmenities, lblAvailability, lblPricePerNight, lblTotalStay })
            {
                ctrl.Click += CardSurface_Click;
            }
        }

        private void CardSurface_Click(object? sender, EventArgs e)
        {
            if (!_isAdmin && chkSelectRoom.Enabled)
            {
                chkSelectRoom.Checked = !chkSelectRoom.Checked;
            }
        }

        private void BindData(int nights)
        {
            int safeNights = Math.Max(1, nights);
            decimal totalCost = RoomData.NightlyRate * safeNights;

            picRoom.SizeMode = PictureBoxSizeMode.Zoom;
            picRoom.Image = RoomImages.GetImageForRoom(RoomData.RoomType, RoomData.BedType);

            string bedLabel = FormatBedLabel(RoomData.BedType);
            lblRoomTitle.Text = $"Room {RoomData.RoomNumber} — {RoomData.RoomType}";
            lblRoomSpecs.Text = $"Floor {RoomData.Floor} • Max {RoomData.MaxCapacity} Guest(s) • {bedLabel}";
            lblAmenities.Text = string.IsNullOrWhiteSpace(RoomData.Amenities)
                ? "Amenities: Standard Room Essentials"
                : $"Amenities: {RoomData.Amenities}";

            lblPricePerNight.Text = $"{RoomData.NightlyRate:N2} / night";
            lblTotalStay.Text = $"{totalCost:N2} total ({safeNights} {(safeNights == 1 ? "night" : "nights")})";

            bool isAvailable = RoomData.Status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            bool isLockedByBooking =
                RoomData.Status.Equals("Occupied", StringComparison.OrdinalIgnoreCase) ||
                RoomData.Status.Equals("Booked", StringComparison.OrdinalIgnoreCase);

            lblAvailability.Text = RoomData.Status;
            lblAvailability.ForeColor = GetStatusColor(RoomData.Status);

            if (!isLockedByBooking)
            {
                lblAvailability.Cursor = Cursors.Hand;
                lblAvailability.Click -= LblAvailability_Click;
                lblAvailability.Click += LblAvailability_Click;
            }

            if (_isAdmin)
            {
                // Admin mode: turn the right button into "Edit Room / Rate"
                chkSelectRoom.Enabled = true;
                chkSelectRoom.Text = "Edit Room / Rate";
                chkSelectRoom.BackColor = Color.SteelBlue;
                chkSelectRoom.ForeColor = Color.White;
            }
            else
            {
                chkSelectRoom.Enabled = isAvailable;
                if (!isAvailable)
                {
                    chkSelectRoom.Text = isLockedByBooking ? RoomData.Status : "Change Status";
                    chkSelectRoom.BackColor = isLockedByBooking ? Color.Gainsboro : Color.FromArgb(245, 240, 225);
                    chkSelectRoom.ForeColor = isLockedByBooking ? Color.DimGray : Color.FromArgb(120, 85, 20);
                    chkSelectRoom.Enabled = !isLockedByBooking;
                }
                else
                {
                    UpdateVisualSelectionState();
                }
            }
        }

        private void LblAvailability_Click(object? sender, EventArgs e)
        {
            StatusChangeClicked?.Invoke(this, EventArgs.Empty);
        }

        private static string FormatBedLabel(string bedType)
        {
            if (string.IsNullOrWhiteSpace(bedType))
                return "1 Bed";

            string trimmed = bedType.Trim();
            if (trimmed.EndsWith("Bed", StringComparison.OrdinalIgnoreCase) ||
                trimmed.EndsWith("Beds", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            return trimmed + " Bed";
        }

        private static Color GetStatusColor(string status)
        {
            if (status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                return Color.SeaGreen;
            if (status.Equals("Occupied", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Booked", StringComparison.OrdinalIgnoreCase))
                return Color.Firebrick;
            if (status.Equals("Needs Housekeeping", StringComparison.OrdinalIgnoreCase))
                return Color.DarkOrange;
            if (status.Equals("Under Maintenance", StringComparison.OrdinalIgnoreCase))
                return Color.SlateGray;

            return Color.Firebrick;
        }

        private void ChkSelectRoom_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isAdmin)
            {
                if (chkSelectRoom.Checked)
                {
                    chkSelectRoom.Checked = false;
                    EditRoomClicked?.Invoke(this, EventArgs.Empty);
                }
                return;
            }

            // If room is Needs Housekeeping / Under Maintenance, clicking the right button opens Status Changer
            if (!RoomData.Status.Equals("Available", StringComparison.OrdinalIgnoreCase))
            {
                if (chkSelectRoom.Checked)
                {
                    chkSelectRoom.Checked = false;
                    StatusChangeClicked?.Invoke(this, EventArgs.Empty);
                }
                return;
            }

            UpdateVisualSelectionState();
            SelectionChanged?.Invoke(this, chkSelectRoom.Checked);
        }

        private void UpdateVisualSelectionState()
        {
            if (chkSelectRoom.Checked)
            {
                this.BackColor = Color.FromArgb(232, 244, 253);
                chkSelectRoom.BackColor = Color.FromArgb(46, 139, 87);
                chkSelectRoom.ForeColor = Color.White;
                chkSelectRoom.Text = "✓ Selected";
            }
            else
            {
                this.BackColor = Color.White;
                chkSelectRoom.BackColor = Color.WhiteSmoke;
                chkSelectRoom.ForeColor = Color.FromArgb(30, 42, 56);
                chkSelectRoom.Text = "Select Room";
            }
        }

        // Fallback badge only if picRoom.Image is null
        private void PicRoom_Paint(object? sender, PaintEventArgs e)
        {
            if (picRoom.Image != null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var headerBrush = new SolidBrush(Color.SteelBlue);
            e.Graphics.FillRectangle(headerBrush, 0, 0, picRoom.Width, 34);

            using var floorFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var roomFont = new Font("Segoe UI", 22F, FontStyle.Bold);
            using var typeFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            e.Graphics.DrawString($"FLOOR {RoomData.Floor}", floorFont, Brushes.White, new RectangleF(0, 0, picRoom.Width, 34), sf);
            e.Graphics.DrawString(RoomData.RoomNumber, roomFont, Brushes.SteelBlue, new RectangleF(0, 36, picRoom.Width, 58), sf);
            e.Graphics.DrawString(FormatBedLabel(RoomData.BedType), typeFont, Brushes.DimGray, new RectangleF(4, 96, picRoom.Width - 8, 28), sf);
        }
    }
}