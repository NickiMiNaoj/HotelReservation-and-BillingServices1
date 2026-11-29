namespace UI
{
    partial class AvailabilityViewUserControl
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
            panelFilterBar = new Panel();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblStatusFilter = new Label();
            cmbStatus = new ComboBox();
            btnAddRoom = new Button();
            lblStatus = new Label();
            flpRooms = new FlowLayoutPanel();
            lblSelectionSummary = new Label();
            btnViewDetails = new Button();
            btnBookSelected = new Button();
            panelFilterBar.SuspendLayout();
            SuspendLayout();
            // 
            // panelFilterBar
            // 
            panelFilterBar.BackColor = Color.SteelBlue;
            panelFilterBar.Controls.Add(lblCheckIn);
            panelFilterBar.Controls.Add(dtpCheckIn);
            panelFilterBar.Controls.Add(lblCheckOut);
            panelFilterBar.Controls.Add(dtpCheckOut);
            panelFilterBar.Controls.Add(lblRoomType);
            panelFilterBar.Controls.Add(cmbRoomType);
            panelFilterBar.Controls.Add(lblStatusFilter);
            panelFilterBar.Controls.Add(cmbStatus);
            panelFilterBar.Controls.Add(btnAddRoom);
            panelFilterBar.Location = new Point(18, 19);
            panelFilterBar.Name = "panelFilterBar";
            panelFilterBar.Size = new Size(1410, 107);
            panelFilterBar.TabIndex = 0;
            // 
            // lblCheckIn
            // 
            lblCheckIn.AutoSize = true;
            lblCheckIn.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblCheckIn.ForeColor = Color.White;
            lblCheckIn.Location = new Point(22, 18);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(82, 25);
            lblCheckIn.TabIndex = 0;
            lblCheckIn.Text = "Check-In";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpCheckIn.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.Location = new Point(22, 50);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(205, 30);
            dtpCheckIn.TabIndex = 1;
            // 
            // lblCheckOut
            // 
            lblCheckOut.AutoSize = true;
            lblCheckOut.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblCheckOut.ForeColor = Color.White;
            lblCheckOut.Location = new Point(248, 18);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(98, 25);
            lblCheckOut.TabIndex = 2;
            lblCheckOut.Text = "Check-Out";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpCheckOut.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.Location = new Point(248, 50);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(205, 30);
            dtpCheckOut.TabIndex = 3;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblRoomType.ForeColor = Color.White;
            lblRoomType.Location = new Point(478, 18);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(105, 25);
            lblRoomType.TabIndex = 4;
            lblRoomType.Text = "Room Type";
            // 
            // cmbRoomType
            // 
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Items.AddRange(new object[] { "All Types", "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cmbRoomType.Location = new Point(478, 50);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(220, 31);
            cmbRoomType.TabIndex = 5;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblStatusFilter.ForeColor = Color.White;
            lblStatusFilter.Location = new Point(722, 18);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(117, 25);
            lblStatusFilter.TabIndex = 6;
            lblStatusFilter.Text = "Room Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Available", "All Statuses", "Booked", "Occupied", "Needs Housekeeping", "Under Maintenance" });
            cmbStatus.Location = new Point(722, 50);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(235, 31);
            cmbStatus.TabIndex = 7;
            // 
            // btnAddRoom
            // 
            btnAddRoom.BackColor = Color.FromArgb(46, 139, 87);
            btnAddRoom.FlatStyle = FlatStyle.Flat;
            btnAddRoom.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Location = new Point(1145, 30);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(240, 50);
            btnAddRoom.TabIndex = 9;
            btnAddRoom.Text = "+ Add Room / Rate";
            btnAddRoom.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(30, 42, 56);
            lblStatus.Location = new Point(18, 146);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(178, 25);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Rooms View: Ready";
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.BackColor = Color.FromArgb(224, 233, 245);
            flpRooms.BorderStyle = BorderStyle.FixedSingle;
            flpRooms.FlowDirection = FlowDirection.TopDown;
            flpRooms.Location = new Point(18, 183);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(6, 8, 6, 8);
            flpRooms.Size = new Size(1410, 684);
            flpRooms.TabIndex = 2;
            flpRooms.WrapContents = false;
            // 
            // lblSelectionSummary
            // 
            lblSelectionSummary.AutoSize = true;
            lblSelectionSummary.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblSelectionSummary.ForeColor = Color.FromArgb(30, 42, 56);
            lblSelectionSummary.Location = new Point(18, 897);
            lblSelectionSummary.Name = "lblSelectionSummary";
            lblSelectionSummary.Size = new Size(177, 25);
            lblSelectionSummary.TabIndex = 4;
            lblSelectionSummary.Text = "No rooms selected.";
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.FromArgb(197, 160, 89);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            btnViewDetails.Location = new Point(924, 883);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(246, 54);
            btnViewDetails.TabIndex = 1;
            btnViewDetails.Text = "View Room Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            // 
            // btnBookSelected
            // 
            btnBookSelected.BackColor = Color.FromArgb(46, 139, 87);
            btnBookSelected.Enabled = false;
            btnBookSelected.FlatStyle = FlatStyle.Flat;
            btnBookSelected.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            btnBookSelected.ForeColor = Color.White;
            btnBookSelected.Location = new Point(1186, 883);
            btnBookSelected.Name = "btnBookSelected";
            btnBookSelected.Size = new Size(241, 54);
            btnBookSelected.TabIndex = 0;
            btnBookSelected.Text = "Book Selected Rooms";
            btnBookSelected.UseVisualStyleBackColor = false;
            // 
            // AvailabilityViewUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            Controls.Add(lblSelectionSummary);
            Controls.Add(btnBookSelected);
            Controls.Add(btnViewDetails);
            Controls.Add(flpRooms);
            Controls.Add(lblStatus);
            Controls.Add(panelFilterBar);
            Name = "AvailabilityViewUserControl";
            Size = new Size(1447, 965);
            panelFilterBar.ResumeLayout(false);
            panelFilterBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelFilterBar;
        private Label lblCheckIn;
        private DateTimePicker dtpCheckIn;
        private Label lblCheckOut;
        private DateTimePicker dtpCheckOut;
        private Label lblRoomType;
        private ComboBox cmbRoomType;
        private Label lblStatusFilter;
        private ComboBox cmbStatus;
        private Button btnAddRoom;
        private Label lblStatus;
        private FlowLayoutPanel flpRooms;
        private Label lblSelectionSummary;
        private Button btnViewDetails;
        private Button btnBookSelected;
    }
}