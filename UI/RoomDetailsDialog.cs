using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Controller;
using Model;

namespace UI
{
    public partial class RoomDetailsDialog : Form
    {
        private readonly HotelOperationsController _ops = new HotelOperationsController();

        public RoomDetailsDialog(Room room, DateTime checkIn, DateTime checkOut)
        {
            InitializeComponent();
            BindData(room, checkIn, checkOut);
        }

        private void BindData(Room room, DateTime checkIn, DateTime checkOut)
        {
            this.Text = $"Room {room.RoomNumber} — {room.RoomType}";
            lblHeaderTitle.Text = this.Text;
            lblHeaderSub.Text = $"Floor {room.Floor} • {room.QueenBedLabel} • Max {room.MaxCapacity} Person(s)";
            lblRate.Text = $"Nightly Rate: {WinTheme.FormatCurrency(room.NightlyRate)}";
            lblStatus.Text = $"Current Status: {room.LiveStatus}";
            lblAmenities.Text = $"Amenities: {room.Amenities}";
            lblDescription.Text = $"Description: {room.Description}";

            RoomBookingInfo? booking = _ops.GetRoomBookingDetails(room.RoomID, checkIn, checkOut);
            if (booking != null)
            {
                pnlBookingBox.Visible = true;
                lblBookingInfo.Text =
                    $"{booking.OccupancyState.ToUpperInvariant()} — STATUS LOCKED\r\n" +
                    $"Guest: {booking.GuestName}\r\n" +
                    $"Contact: {booking.Phone} | Email: {booking.Email}\r\n" +
                    $"Stay Dates: {booking.CheckInDate:MMM dd, yyyy} → {booking.CheckOutDate:MMM dd, yyyy}\r\n" +
                    $"Max Capacity: {booking.NumAdults} Adult Pax (below 3y.o free)";
            }
            else if (UserSession.IsAdmin)
            {
                pnlAdminStatus.Visible = true;
                cmbAdminStatus.SelectedItem = room.Status;
                btnAdminUpdate.Click += (s, e) =>
                {
                    string next = cmbAdminStatus.SelectedItem?.ToString() ?? "Available";
                    if (_ops.UpdateRoomStatus(room.RoomID, next, checkIn, checkOut, out string msg))
                    {
                        MessageBox.Show(msg, "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
            }
            else
            {
                string nextAllowed = room.LiveStatus == "Available" ? "Under Maintenance" : "Available";
                btnFdToggle.Visible = true;
                btnFdToggle.Text = room.LiveStatus == "Available" ? "Set Under Maintenance" : "Set Available";
                btnFdToggle.BackColor = room.LiveStatus == "Available" ? Color.DarkOrange : WinTheme.SeaGreen;
                btnFdToggle.Click += (s, e) =>
                {
                    if (_ops.UpdateRoomStatus(room.RoomID, nextAllowed, checkIn, checkOut, out string msg))
                    {
                        MessageBox.Show(msg, "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
            }

            btnClose.Click += (s, e) => this.Close();
        }
    }
}
