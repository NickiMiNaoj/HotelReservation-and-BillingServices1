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
            pnlBrandIcon = new Panel();
            lblBrandIcon = new Label();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            pnlUserPill = new Panel();
            pnlGreenDot = new Panel();
            lblLoggedInUser = new Label();
            btnLogout = new Button();
            pnlSidebar = new Panel();
            pnlNavHeader = new Panel();
            lblNavCaption = new Label();
            lblRolePill = new Label();
            flpSidebar = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnRooms = new Button();
            btnReservationStatus = new Button();
            btnGuestMaintenance = new Button();
            btnCheckInOut = new Button();
            pnlHandlingUC = new Panel();

            pnlHeader.SuspendLayout();
            pnlBrandIcon.SuspendLayout();
            pnlUserPill.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlNavHeader.SuspendLayout();
            flpSidebar.SuspendLayout();
            SuspendLayout();

            // pnlHeader (#B0C4DE, 70px)
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(176, 196, 222);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(pnlBrandIcon);
            pnlHeader.Controls.Add(lblBrandTitle);
            pnlHeader.Controls.Add(lblBrandSub);
            pnlHeader.Controls.Add(pnlUserPill);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(1280, 70);

            pnlBrandIcon.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlBrandIcon.Controls.Add(lblBrandIcon);
            pnlBrandIcon.Location = new System.Drawing.Point(16, 12);
            pnlBrandIcon.Size = new System.Drawing.Size(44, 44);

            lblBrandIcon.Dock = DockStyle.Fill;
            lblBrandIcon.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            lblBrandIcon.ForeColor = System.Drawing.Color.White;
            lblBrandIcon.Text = "H";
            lblBrandIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblBrandTitle.Location = new System.Drawing.Point(72, 10);
            lblBrandTitle.Text = "HOTEL RESERVATION";

            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(45, 62, 80);
            lblBrandSub.Location = new System.Drawing.Point(73, 38);
            lblBrandSub.Text = "& Billing Management System";

            pnlUserPill.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlUserPill.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            pnlUserPill.BorderStyle = BorderStyle.FixedSingle;
            pnlUserPill.Controls.Add(pnlGreenDot);
            pnlUserPill.Controls.Add(lblLoggedInUser);
            pnlUserPill.Location = new System.Drawing.Point(796, 15);
            pnlUserPill.Size = new System.Drawing.Size(356, 38);

            pnlGreenDot.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            pnlGreenDot.Location = new System.Drawing.Point(12, 14);
            pnlGreenDot.Size = new System.Drawing.Size(10, 10);

            lblLoggedInUser.AutoEllipsis = true;
            lblLoggedInUser.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblLoggedInUser.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblLoggedInUser.Location = new System.Drawing.Point(28, 7);
            lblLoggedInUser.Size = new System.Drawing.Size(320, 24);
            lblLoggedInUser.Text = "Signed in: User (Role)";

            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(1162, 15);
            btnLogout.Size = new System.Drawing.Size(100, 38);
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // pnlSidebar (#B0C4DE, 268px)
            pnlSidebar.BackColor = System.Drawing.Color.FromArgb(176, 196, 222);
            pnlSidebar.BorderStyle = BorderStyle.FixedSingle;
            pnlSidebar.Controls.Add(flpSidebar);
            pnlSidebar.Controls.Add(pnlNavHeader);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new System.Drawing.Point(0, 70);
            pnlSidebar.Padding = new Padding(10);
            pnlSidebar.Size = new System.Drawing.Size(268, 650);

            pnlNavHeader.Dock = DockStyle.Top;
            pnlNavHeader.Height = 36;
            pnlNavHeader.Controls.Add(lblNavCaption);
            pnlNavHeader.Controls.Add(lblRolePill);

            lblNavCaption.AutoSize = true;
            lblNavCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblNavCaption.ForeColor = System.Drawing.Color.FromArgb(45, 62, 80);
            lblNavCaption.Location = new System.Drawing.Point(4, 7);
            lblNavCaption.Text = "NAVIGATION";

            lblRolePill.AutoSize = true;
            lblRolePill.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lblRolePill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblRolePill.ForeColor = System.Drawing.Color.White;
            lblRolePill.Location = new System.Drawing.Point(148, 5);
            lblRolePill.Padding = new Padding(8, 3, 8, 3);
            lblRolePill.Text = "Front Desk";

            flpSidebar.Dock = DockStyle.Fill;
            flpSidebar.FlowDirection = FlowDirection.TopDown;
            flpSidebar.WrapContents = false;
            flpSidebar.Padding = new Padding(0, 8, 0, 0);
            flpSidebar.Controls.Add(btnDashboard);
            flpSidebar.Controls.Add(btnRooms);
            flpSidebar.Controls.Add(btnReservationStatus);
            flpSidebar.Controls.Add(btnGuestMaintenance);
            flpSidebar.Controls.Add(btnCheckInOut);

            // btnDashboard
            btnDashboard.AutoSize = false;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnDashboard.Margin = new Padding(0, 0, 0, 8);
            btnDashboard.MinimumSize = new System.Drawing.Size(244, 48);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(14, 0, 8, 0);
            btnDashboard.Size = new System.Drawing.Size(244, 48);
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;

            // btnRooms
            btnRooms.AutoSize = false;
            btnRooms.FlatAppearance.BorderSize = 0;
            btnRooms.FlatStyle = FlatStyle.Flat;
            btnRooms.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnRooms.Margin = new Padding(0, 0, 0, 8);
            btnRooms.MinimumSize = new System.Drawing.Size(244, 48);
            btnRooms.Name = "btnRooms";
            btnRooms.Padding = new Padding(14, 0, 8, 0);
            btnRooms.Size = new System.Drawing.Size(244, 48);
            btnRooms.Text = "Room Availability";
            btnRooms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += btnRooms_Click;

            // btnReservationStatus
            btnReservationStatus.AutoSize = false;
            btnReservationStatus.FlatAppearance.BorderSize = 0;
            btnReservationStatus.FlatStyle = FlatStyle.Flat;
            btnReservationStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnReservationStatus.Margin = new Padding(0, 0, 0, 8);
            btnReservationStatus.MinimumSize = new System.Drawing.Size(244, 48);
            btnReservationStatus.Name = "btnReservationStatus";
            btnReservationStatus.Padding = new Padding(14, 0, 8, 0);
            btnReservationStatus.Size = new System.Drawing.Size(244, 48);
            btnReservationStatus.Text = "Reservations";
            btnReservationStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnReservationStatus.UseVisualStyleBackColor = false;
            btnReservationStatus.Click += btnReservationStatus_Click;

            // btnGuestMaintenance
            btnGuestMaintenance.AutoSize = false;
            btnGuestMaintenance.FlatAppearance.BorderSize = 0;
            btnGuestMaintenance.FlatStyle = FlatStyle.Flat;
            btnGuestMaintenance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnGuestMaintenance.Margin = new Padding(0, 0, 0, 8);
            btnGuestMaintenance.MinimumSize = new System.Drawing.Size(244, 48);
            btnGuestMaintenance.Name = "btnGuestMaintenance";
            btnGuestMaintenance.Padding = new Padding(14, 0, 8, 0);
            btnGuestMaintenance.Size = new System.Drawing.Size(244, 48);
            btnGuestMaintenance.Text = "Guests";
            btnGuestMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnGuestMaintenance.UseVisualStyleBackColor = false;
            btnGuestMaintenance.Click += btnGuestMaintenance_Click;

            // btnCheckInOut
            btnCheckInOut.AutoSize = false;
            btnCheckInOut.FlatAppearance.BorderSize = 0;
            btnCheckInOut.FlatStyle = FlatStyle.Flat;
            btnCheckInOut.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnCheckInOut.Margin = new Padding(0, 0, 0, 8);
            btnCheckInOut.MinimumSize = new System.Drawing.Size(244, 48);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Padding = new Padding(14, 0, 8, 0);
            btnCheckInOut.Size = new System.Drawing.Size(244, 48);
            btnCheckInOut.Text = "Check-In / Check-Out";
            btnCheckInOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnCheckInOut.UseVisualStyleBackColor = false;
            btnCheckInOut.Click += btnCheckInOut_Click;

            // pnlHandlingUC
            pnlHandlingUC.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            pnlHandlingUC.Dock = DockStyle.Fill;
            pnlHandlingUC.Location = new System.Drawing.Point(268, 70);
            pnlHandlingUC.Size = new System.Drawing.Size(1012, 650);

            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1280, 720);
            MinimumSize = new System.Drawing.Size(1024, 680);
            Controls.Add(pnlHandlingUC);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Name = "LandingPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hotel Reservation & Billing Management System";
            WindowState = FormWindowState.Maximized;
            Load += LandingPageForm_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBrandIcon.ResumeLayout(false);
            pnlUserPill.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            pnlNavHeader.ResumeLayout(false);
            pnlNavHeader.PerformLayout();
            flpSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Panel pnlBrandIcon = null!;
        private Label lblBrandIcon = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSub = null!;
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
