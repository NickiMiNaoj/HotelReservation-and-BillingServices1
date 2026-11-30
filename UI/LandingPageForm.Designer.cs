namespace UI
{
    partial class LandingPageForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            pnlBrandIcon = new Panel();
            lblBrandIcon = new Label();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            pnlHeaderRight = new Panel();
            pnlUserPill = new Panel();
            pnlGreenDot = new Panel();
            lblLoggedInUser = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            flpSidebar = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnRooms = new Button();
            btnReservationStatus = new Button();
            btnGuestMaintenance = new Button();
            btnCheckInOut = new Button();
            pnlNavHeader = new Panel();
            lblNavCaption = new Label();
            lblRolePill = new Label();
            pnlHandlingUC = new Panel();
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlBrandIcon.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlUserPill.SuspendLayout();
            pnlSidebar.SuspendLayout();
            flpSidebar.SuspendLayout();
            pnlNavHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(176, 196, 222);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1904, 82);
            pnlHeader.TabIndex = 2;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(pnlBrandIcon);
            pnlHeaderLeft.Controls.Add(lblBrandTitle);
            pnlHeaderLeft.Controls.Add(lblBrandSub);
            pnlHeaderLeft.Dock = DockStyle.Left;
            pnlHeaderLeft.Location = new Point(0, 0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.Size = new Size(650, 80);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // pnlBrandIcon
            // 
            pnlBrandIcon.BackColor = Color.FromArgb(70, 130, 180);
            pnlBrandIcon.Controls.Add(lblBrandIcon);
            pnlBrandIcon.Location = new Point(18, 15);
            pnlBrandIcon.Name = "pnlBrandIcon";
            pnlBrandIcon.Size = new Size(50, 50);
            pnlBrandIcon.TabIndex = 0;
            // 
            // lblBrandIcon
            // 
            lblBrandIcon.Dock = DockStyle.Fill;
            lblBrandIcon.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblBrandIcon.ForeColor = Color.White;
            lblBrandIcon.Location = new Point(0, 0);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(50, 50);
            lblBrandIcon.TabIndex = 0;
            lblBrandIcon.Text = "H";
            lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Georgia", 17.5F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(30, 42, 56);
            lblBrandTitle.Location = new Point(82, 12);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(301, 29);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "HOTEL RESERVATION";
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBrandSub.ForeColor = Color.FromArgb(45, 62, 80);
            lblBrandSub.Location = new Point(83, 44);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(209, 20);
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Text = "& Billing Management System";
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(pnlUserPill);
            pnlHeaderRight.Controls.Add(btnLogout);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(1342, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Size = new Size(560, 80);
            pnlHeaderRight.TabIndex = 1;
            // 
            // pnlUserPill
            // 
            pnlUserPill.BackColor = Color.FromArgb(245, 248, 252);
            pnlUserPill.BorderStyle = BorderStyle.FixedSingle;
            pnlUserPill.Controls.Add(pnlGreenDot);
            pnlUserPill.Controls.Add(lblLoggedInUser);
            pnlUserPill.Location = new Point(10, 18);
            pnlUserPill.Name = "pnlUserPill";
            pnlUserPill.Size = new Size(410, 44);
            pnlUserPill.TabIndex = 0;
            // 
            // pnlGreenDot
            // 
            pnlGreenDot.BackColor = Color.FromArgb(46, 139, 87);
            pnlGreenDot.Location = new Point(14, 16);
            pnlGreenDot.Name = "pnlGreenDot";
            pnlGreenDot.Size = new Size(12, 12);
            pnlGreenDot.TabIndex = 0;
            // 
            // lblLoggedInUser
            // 
            lblLoggedInUser.AutoEllipsis = true;
            lblLoggedInUser.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblLoggedInUser.ForeColor = Color.FromArgb(30, 42, 56);
            lblLoggedInUser.Location = new Point(34, 9);
            lblLoggedInUser.Name = "lblLoggedInUser";
            lblLoggedInUser.Size = new Size(366, 26);
            lblLoggedInUser.TabIndex = 1;
            lblLoggedInUser.Text = "Signed in: User (Role)";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(70, 130, 180);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(432, 18);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 44);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(176, 196, 222);
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(flpSidebar);
            pnlSidebar.Controls.Add(pnlNavHeader);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 82);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12);
            pnlSidebar.Size = new Size(300, 959);
            pnlSidebar.TabIndex = 1;
            // 
            // flpSidebar
            // 
            flpSidebar.Controls.Add(btnDashboard);
            flpSidebar.Controls.Add(btnRooms);
            flpSidebar.Controls.Add(btnReservationStatus);
            flpSidebar.Controls.Add(btnGuestMaintenance);
            flpSidebar.Controls.Add(btnCheckInOut);
            flpSidebar.Dock = DockStyle.Fill;
            flpSidebar.FlowDirection = FlowDirection.TopDown;
            flpSidebar.Location = new Point(12, 52);
            flpSidebar.Name = "flpSidebar";
            flpSidebar.Padding = new Padding(0, 10, 0, 0);
            flpSidebar.Size = new Size(274, 893);
            flpSidebar.TabIndex = 0;
            flpSidebar.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnDashboard.Location = new Point(0, 10);
            btnDashboard.Margin = new Padding(0, 0, 0, 10);
            btnDashboard.MinimumSize = new Size(272, 54);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(16, 0, 8, 0);
            btnDashboard.Size = new Size(272, 54);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnRooms
            // 
            btnRooms.FlatAppearance.BorderSize = 0;
            btnRooms.FlatStyle = FlatStyle.Flat;
            btnRooms.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnRooms.Location = new Point(0, 74);
            btnRooms.Margin = new Padding(0, 0, 0, 10);
            btnRooms.MinimumSize = new Size(272, 54);
            btnRooms.Name = "btnRooms";
            btnRooms.Padding = new Padding(16, 0, 8, 0);
            btnRooms.Size = new Size(272, 54);
            btnRooms.TabIndex = 1;
            btnRooms.Text = "Room Availability";
            btnRooms.TextAlign = ContentAlignment.MiddleLeft;
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += btnRooms_Click;
            // 
            // btnReservationStatus
            // 
            btnReservationStatus.FlatAppearance.BorderSize = 0;
            btnReservationStatus.FlatStyle = FlatStyle.Flat;
            btnReservationStatus.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnReservationStatus.Location = new Point(0, 138);
            btnReservationStatus.Margin = new Padding(0, 0, 0, 10);
            btnReservationStatus.MinimumSize = new Size(272, 54);
            btnReservationStatus.Name = "btnReservationStatus";
            btnReservationStatus.Padding = new Padding(16, 0, 8, 0);
            btnReservationStatus.Size = new Size(272, 54);
            btnReservationStatus.TabIndex = 2;
            btnReservationStatus.Text = "Reservations";
            btnReservationStatus.TextAlign = ContentAlignment.MiddleLeft;
            btnReservationStatus.UseVisualStyleBackColor = false;
            btnReservationStatus.Click += btnReservationStatus_Click;
            // 
            // btnGuestMaintenance
            // 
            btnGuestMaintenance.FlatAppearance.BorderSize = 0;
            btnGuestMaintenance.FlatStyle = FlatStyle.Flat;
            btnGuestMaintenance.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnGuestMaintenance.Location = new Point(0, 202);
            btnGuestMaintenance.Margin = new Padding(0, 0, 0, 10);
            btnGuestMaintenance.MinimumSize = new Size(272, 54);
            btnGuestMaintenance.Name = "btnGuestMaintenance";
            btnGuestMaintenance.Padding = new Padding(16, 0, 8, 0);
            btnGuestMaintenance.Size = new Size(272, 54);
            btnGuestMaintenance.TabIndex = 3;
            btnGuestMaintenance.Text = "Guests";
            btnGuestMaintenance.TextAlign = ContentAlignment.MiddleLeft;
            btnGuestMaintenance.UseVisualStyleBackColor = false;
            btnGuestMaintenance.Click += btnGuestMaintenance_Click;
            // 
            // btnCheckInOut
            // 
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            btnCheckInOut.Location = new Point(0, 266);
            btnCheckInOut.Margin = new Padding(0, 0, 0, 10);
            btnCheckInOut.MinimumSize = new Size(272, 54);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Padding = new Padding(16, 0, 8, 0);
            btnCheckInOut.Size = new Size(272, 54);
            btnCheckInOut.TabIndex = 4;
            btnCheckInOut.Text = "Check-In / Check-Out";
            btnCheckInOut.TextAlign = ContentAlignment.MiddleLeft;
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;
            // 
            // pnlNavHeader
            // 
            pnlNavHeader.Controls.Add(lblNavCaption);
            pnlNavHeader.Controls.Add(lblRolePill);
            pnlNavHeader.Dock = DockStyle.Top;
            pnlNavHeader.Location = new Point(12, 12);
            pnlNavHeader.Name = "pnlNavHeader";
            pnlNavHeader.Size = new Size(274, 40);
            pnlNavHeader.TabIndex = 1;
            // 
            // lblNavCaption
            // 
            lblNavCaption.AutoSize = true;
            lblNavCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblNavCaption.ForeColor = Color.FromArgb(45, 62, 80);
            lblNavCaption.Location = new Point(4, 8);
            lblNavCaption.Name = "lblNavCaption";
            lblNavCaption.Size = new Size(95, 19);
            lblNavCaption.TabIndex = 0;
            lblNavCaption.Text = "NAVIGATION";
            // 
            // lblRolePill
            // 
            lblRolePill.AutoSize = true;
            lblRolePill.BackColor = Color.FromArgb(70, 130, 180);
            lblRolePill.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRolePill.ForeColor = Color.White;
            lblRolePill.Location = new Point(165, 6);
            lblRolePill.Name = "lblRolePill";
            lblRolePill.Padding = new Padding(8, 3, 8, 3);
            lblRolePill.Size = new Size(96, 25);
            lblRolePill.TabIndex = 1;
            lblRolePill.Text = "Front Desk";
            // 
            // pnlHandlingUC
            // 
            pnlHandlingUC.BackColor = Color.FromArgb(244, 246, 249);
            pnlHandlingUC.Dock = DockStyle.Fill;
            pnlHandlingUC.Location = new Point(300, 82);
            pnlHandlingUC.Name = "pnlHandlingUC";
            pnlHandlingUC.Size = new Size(1604, 959);
            pnlHandlingUC.TabIndex = 0;
            // 
            // LandingPageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlHandlingUC);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(1920, 1080);
            MinimumSize = new Size(1918, 1078);
            Name = "LandingPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Reservation & Billing Management System";
            Load += LandingPageForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderLeft.PerformLayout();
            pnlBrandIcon.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlUserPill.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            flpSidebar.ResumeLayout(false);
            pnlNavHeader.ResumeLayout(false);
            pnlNavHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Panel pnlHeaderLeft = null!;
        private Panel pnlBrandIcon = null!;
        private Label lblBrandIcon = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSub = null!;
        private Panel pnlHeaderRight = null!;
        private Panel pnlUserPill = null!;
        private Panel pnlGreenDot = null!;
        private Label lblLoggedInUser = null!;
        private Button btnLogout = null!;
        private Panel pnlSidebar = null!;
        private Panel pnlNavHeader = null!;
        private Label lblNavCaption = null!;
        private Label lblRolePill = null!;
        private FlowLayoutPanel flpSidebar = null!;
        private Button btnDashboard = null!;
        private Button btnRooms = null!;
        private Button btnReservationStatus = null!;
        private Button btnGuestMaintenance = null!;
        private Button btnCheckInOut = null!;
        private Panel pnlHandlingUC = null!;
    }
}
