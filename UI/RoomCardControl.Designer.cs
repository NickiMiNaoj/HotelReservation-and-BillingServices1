using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class RoomCardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picRoom = new PictureBox();
            lblRoomTitle = new Label();
            lblRoomSpecs = new Label();
            lblAmenities = new Label();
            lblAvailability = new Label();
            lblPricePerNight = new Label();
            lblTotalStay = new Label();
            btnCardDetails = new Button();
            chkSelectRoom = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)picRoom).BeginInit();
            SuspendLayout();

            // picRoom
            picRoom.BackColor = Color.FromArgb(230, 238, 248);
            picRoom.BorderStyle = BorderStyle.FixedSingle;
            picRoom.Location = new Point(8, 8);
            picRoom.Name = "picRoom";
            picRoom.Size = new Size(134, 134);
            picRoom.SizeMode = PictureBoxSizeMode.Zoom;
            picRoom.TabIndex = 0;
            picRoom.TabStop = false;

            // lblRoomTitle
            lblRoomTitle.AutoSize = true;
            lblRoomTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRoomTitle.ForeColor = Color.FromArgb(30, 42, 56);
            lblRoomTitle.Location = new Point(160, 14);
            lblRoomTitle.Name = "lblRoomTitle";
            lblRoomTitle.Size = new Size(250, 25);
            lblRoomTitle.TabIndex = 1;
            lblRoomTitle.Text = "Room 101 — Deluxe";

            // lblRoomSpecs
            lblRoomSpecs.AutoSize = true;
            lblRoomSpecs.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblRoomSpecs.ForeColor = Color.FromArgb(64, 64, 64);
            lblRoomSpecs.Location = new Point(162, 48);
            lblRoomSpecs.Name = "lblRoomSpecs";
            lblRoomSpecs.Size = new Size(280, 19);
            lblRoomSpecs.TabIndex = 2;
            lblRoomSpecs.Text = "Floor 1 • Max 2 Guests • King Bed";

            // lblAmenities
            lblAmenities.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
            lblAmenities.ForeColor = Color.DimGray;
            lblAmenities.Location = new Point(162, 78);
            lblAmenities.Name = "lblAmenities";
            lblAmenities.Size = new Size(460, 56);
            lblAmenities.TabIndex = 3;
            lblAmenities.Text = "Amenities: Wi-Fi, Air Conditioning, Smart TV";

            // lblAvailability
            lblAvailability.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAvailability.ForeColor = Color.SeaGreen;
            lblAvailability.Location = new Point(645, 58);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new Size(165, 32);
            lblAvailability.TabIndex = 4;
            lblAvailability.Text = "Available";
            lblAvailability.TextAlign = ContentAlignment.MiddleCenter;

            // lblPricePerNight
            lblPricePerNight.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPricePerNight.ForeColor = Color.FromArgb(30, 42, 56);
            lblPricePerNight.Location = new Point(830, 34);
            lblPricePerNight.Name = "lblPricePerNight";
            lblPricePerNight.Size = new Size(205, 30);
            lblPricePerNight.TabIndex = 5;
            lblPricePerNight.Text = "100.00 / night";
            lblPricePerNight.TextAlign = ContentAlignment.MiddleRight;

            // lblTotalStay
            lblTotalStay.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblTotalStay.ForeColor = Color.DimGray;
            lblTotalStay.Location = new Point(830, 72);
            lblTotalStay.Name = "lblTotalStay";
            lblTotalStay.Size = new Size(205, 25);
            lblTotalStay.TabIndex = 6;
            lblTotalStay.Text = "100.00 total (1 night)";
            lblTotalStay.TextAlign = ContentAlignment.MiddleRight;

            // btnCardDetails
            btnCardDetails.BackColor = Color.FromArgb(197, 160, 89);
            btnCardDetails.FlatStyle = FlatStyle.Flat;
            btnCardDetails.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnCardDetails.ForeColor = Color.Black;
            btnCardDetails.Location = new Point(1065, 48);
            btnCardDetails.Name = "btnCardDetails";
            btnCardDetails.Size = new Size(105, 52);
            btnCardDetails.TabIndex = 7;
            btnCardDetails.Text = "Details";
            btnCardDetails.UseVisualStyleBackColor = false;

            // chkSelectRoom
            chkSelectRoom.Appearance = Appearance.Button;
            chkSelectRoom.BackColor = Color.WhiteSmoke;
            chkSelectRoom.FlatStyle = FlatStyle.Flat;
            chkSelectRoom.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            chkSelectRoom.ForeColor = Color.FromArgb(30, 42, 56);
            chkSelectRoom.Location = new Point(1182, 48);
            chkSelectRoom.Name = "chkSelectRoom";
            chkSelectRoom.Size = new Size(182, 52);
            chkSelectRoom.TabIndex = 8;
            chkSelectRoom.Text = "Select Room";
            chkSelectRoom.TextAlign = ContentAlignment.MiddleCenter;
            chkSelectRoom.UseVisualStyleBackColor = false;

            // RoomCardControl
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(chkSelectRoom);
            Controls.Add(btnCardDetails);
            Controls.Add(lblTotalStay);
            Controls.Add(lblPricePerNight);
            Controls.Add(lblAvailability);
            Controls.Add(lblAmenities);
            Controls.Add(lblRoomSpecs);
            Controls.Add(lblRoomTitle);
            Controls.Add(picRoom);
            Margin = new Padding(0, 0, 0, 12);
            Name = "RoomCardControl";
            Size = new Size(1380, 150);
            ((System.ComponentModel.ISupportInitialize)picRoom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox picRoom;
        private Label lblRoomTitle;
        private Label lblRoomSpecs;
        private Label lblAmenities;
        private Label lblAvailability;
        private Label lblPricePerNight;
        private Label lblTotalStay;
        private Button btnCardDetails;
        private CheckBox chkSelectRoom;
    }
}