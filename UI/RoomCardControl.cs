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
                if (!_isAdmin) chkSelectRoom.Checked = value;
            }
        }

        public event EventHandler<bool>? SelectionChanged;
        public event EventHandler? DetailsClicked;
        public event EventHandler? EditRoomClicked;

        public RoomCardControl() : this(new Room
        {
            RoomNumber = "101",
            Floor = 1,
            RoomType = "Standard",
            NightlyRate = 100m,
            MaxCapacity = 2,
            BedType = "Queen",
            Status = "Available",
            Amenities = "Wi-Fi, Air Conditioning, TV"
        }, 1, false)
        {
        }

        public RoomCardControl(Room room, int nights, bool isAdmin = false)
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

            // Allow clicking the card body to select (Front Desk only)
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

            lblRoomTitle.Text = $"Room {RoomData.RoomNumber} — {RoomData.RoomType}";
            lblRoomSpecs.Text = $"Floor {RoomData.Floor}  •  Max {RoomData.MaxCapacity} Guest(s)  •  {RoomData.BedType} Bed";
            lblAmenities.Text = string.IsNullOrWhiteSpace(RoomData.Amenities)
                ? "Amenities: Standard Room Essentials"
                : $"Amenities: {RoomData.Amenities}";

            lblPricePerNight.Text = $"{RoomData.NightlyRate:N2} / night";
            lblTotalStay.Text = $"{totalCost:N2} total ({safeNights} {(safeNights == 1 ? "night" : "nights")})";

            bool isAvailable = RoomData.Status.Equals("Available", StringComparison.OrdinalIgnoreCase);
            lblAvailability.Text = RoomData.Status;
            lblAvailability.ForeColor = RoomData.Status switch
            {
                "Available" => Color.SeaGreen,
                "Booked" => Color.DarkOrange,
                "Occupied" => Color.Firebrick,
                "Needs Housekeeping" => Color.Goldenrod,
                _ => Color.SlateGray
            };

            if (_isAdmin)
            {
                // Repurpose the right-side button for Admin room/rate editing
                chkSelectRoom.Appearance = Appearance.Button;
                chkSelectRoom.Enabled = true;
                chkSelectRoom.Text = "Edit Room / Rate";
                chkSelectRoom.BackColor = Color.SteelBlue;
                chkSelectRoom.ForeColor = Color.White;
                chkSelectRoom.CheckedChanged -= ChkSelectRoom_CheckedChanged;
                chkSelectRoom.Click += (s, e) => EditRoomClicked?.Invoke(this, EventArgs.Empty);
                return;
            }

            chkSelectRoom.Enabled = isAvailable;
            if (!isAvailable)
            {
                chkSelectRoom.Text = RoomData.Status;
                chkSelectRoom.BackColor = Color.Gainsboro;
                chkSelectRoom.ForeColor = Color.DimGray;
            }
            else
            {
                UpdateVisualSelectionState();
            }
        }

        private void ChkSelectRoom_CheckedChanged(object? sender, EventArgs e)
        {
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
            e.Graphics.DrawString(RoomData.BedType + " Bed", typeFont, Brushes.DimGray, new RectangleF(4, 96, picRoom.Width - 8, 28), sf);
        }
    }
}