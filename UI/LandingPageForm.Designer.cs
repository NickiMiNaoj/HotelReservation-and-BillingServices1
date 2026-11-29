namespace UI
{
    partial class LandingPageForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LandingPageForm));
            btnLogout = new Button();
            panel1 = new Panel();
            lblLoggedInUser = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            flpSidebar = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnRooms = new Button();
            btnRoomsMaintenance = new Button();
            btnGuestMaintenance = new Button();
            btnSearchGuest = new Button();
            btnRoomReservation = new Button();
            btnReservationStatus = new Button();
            btnCheckInOut = new Button();
            pnlHandlingUC = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            flpSidebar.SuspendLayout();
            SuspendLayout();

            //
            // panel1 (Top Header)
            //
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblLoggedInUser);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnLogout);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1923, 104);
            panel1.TabIndex = 1;

            //
            // pictureBox1
            //
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(24, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(118, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;

            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Felix Titling", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(171, 8);
            label1.Name = "label1";
            label1.Size = new Size(416, 44);
            label1.TabIndex = 3;
            label1.Text = "HOTEL RESERVATION";

            //
            // label2
            //
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(318, 52);
            label2.Name = "label2";
            label2.Size = new Size(240, 32);
            label2.TabIndex = 4;
            label2.Text = "Management System";

            //
            // lblLoggedInUser
            //
            lblLoggedInUser.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoggedInUser.ForeColor = Color.FromArgb(30, 42, 56);
            lblLoggedInUser.Location = new Point(1250, 32);
            lblLoggedInUser.Name = "lblLoggedInUser";
            lblLoggedInUser.Size = new Size(445, 30);
            lblLoggedInUser.TabIndex = 5;
            lblLoggedInUser.Text = "Signed in: Administrator (Admin)";
            lblLoggedInUser.TextAlign = ContentAlignment.MiddleRight;

            //
            // btnLogout
            //
            btnLogout.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(1715, 26);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 41);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            //
            // panel2 (Sidebar Container)
            //
            panel2.BackColor = SystemColors.GradientActiveCaption;
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(flpSidebar);
            panel2.Location = new Point(0, 104);
            panel2.Name = "panel2";
            panel2.Size = new Size(468, 975);
            panel2.TabIndex = 2;

            //
            // flpSidebar
            //
            flpSidebar.AutoScroll = true;
            flpSidebar.Dock = DockStyle.Fill;
            flpSidebar.FlowDirection = FlowDirection.TopDown;
            flpSidebar.Location = new Point(0, 0);
            flpSidebar.Name = "flpSidebar";
            flpSidebar.Padding = new Padding(56, 20, 0, 20);
            flpSidebar.Size = new Size(466, 973);
            flpSidebar.TabIndex = 0;
            flpSidebar.WrapContents = false;
            flpSidebar.Controls.Add(btnDashboard);
            flpSidebar.Controls.Add(btnRooms);
            flpSidebar.Controls.Add(btnRoomsMaintenance);
            flpSidebar.Controls.Add(btnGuestMaintenance);
            flpSidebar.Controls.Add(btnSearchGuest);
            flpSidebar.Controls.Add(btnRoomReservation);
            flpSidebar.Controls.Add(btnReservationStatus);
            flpSidebar.Controls.Add(btnCheckInOut);

            //
            // btnDashboard
            //
            btnDashboard.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.Location = new Point(56, 20);
            btnDashboard.Margin = new Padding(0, 0, 0, 22);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(306, 66);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;

            //
            // btnRooms
            //
            btnRooms.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRooms.Location = new Point(56, 108);
            btnRooms.Margin = new Padding(0, 0, 0, 22);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(306, 66);
            btnRooms.TabIndex = 1;
            btnRooms.Text = "Rooms";
            btnRooms.UseVisualStyleBackColor = true;
            btnRooms.Click += btnRooms_Click;

            //
            // btnRoomsMaintenance
            //
            btnRoomsMaintenance.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomsMaintenance.Location = new Point(56, 196);
            btnRoomsMaintenance.Margin = new Padding(0, 0, 0, 22);
            btnRoomsMaintenance.Name = "btnRoomsMaintenance";
            btnRoomsMaintenance.Size = new Size(306, 66);
            btnRoomsMaintenance.TabIndex = 2;
            btnRoomsMaintenance.Text = "Rooms Maintenance";
            btnRoomsMaintenance.UseVisualStyleBackColor = true;
            btnRoomsMaintenance.Click += btnRoomsMaintenance_Click;

            //
            // btnGuestMaintenance
            //
            btnGuestMaintenance.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuestMaintenance.Location = new Point(56, 284);
            btnGuestMaintenance.Margin = new Padding(0, 0, 0, 22);
            btnGuestMaintenance.Name = "btnGuestMaintenance";
            btnGuestMaintenance.Size = new Size(306, 66);
            btnGuestMaintenance.TabIndex = 3;
            btnGuestMaintenance.Text = "Guests";
            btnGuestMaintenance.UseVisualStyleBackColor = true;
            btnGuestMaintenance.Click += btnGuestMaintenance_Click;

            //
            // btnSearchGuest
            //
            btnSearchGuest.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchGuest.Location = new Point(56, 372);
            btnSearchGuest.Margin = new Padding(0, 0, 0, 22);
            btnSearchGuest.Name = "btnSearchGuest";
            btnSearchGuest.Size = new Size(306, 66);
            btnSearchGuest.TabIndex = 4;
            btnSearchGuest.Text = "Search Guest";
            btnSearchGuest.UseVisualStyleBackColor = true;
            btnSearchGuest.Click += btnSearchGuest_Click;

            //
            // btnRoomReservation
            //
            btnRoomReservation.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomReservation.Location = new Point(56, 460);
            btnRoomReservation.Margin = new Padding(0, 0, 0, 22);
            btnRoomReservation.Name = "btnRoomReservation";
            btnRoomReservation.Size = new Size(306, 66);
            btnRoomReservation.TabIndex = 5;
            btnRoomReservation.Text = "Reservation";
            btnRoomReservation.UseVisualStyleBackColor = true;
            btnRoomReservation.Click += btnRoomReservation_Click;

            //
            // btnReservationStatus
            //
            btnReservationStatus.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservationStatus.Location = new Point(56, 548);
            btnReservationStatus.Margin = new Padding(0, 0, 0, 22);
            btnReservationStatus.Name = "btnReservationStatus";
            btnReservationStatus.Size = new Size(306, 66);
            btnReservationStatus.TabIndex = 6;
            btnReservationStatus.Text = "Reservation Status";
            btnReservationStatus.UseVisualStyleBackColor = true;
            btnReservationStatus.Click += btnReservationStatus_Click;

            //
            // btnCheckInOut
            //
            btnCheckInOut.Font = new Font("Calisto MT", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckInOut.Location = new Point(56, 636);
            btnCheckInOut.Margin = new Padding(0, 0, 0, 22);
            btnCheckInOut.Name = "btnCheckInOut";
            btnCheckInOut.Size = new Size(306, 66);
            btnCheckInOut.TabIndex = 7;
            btnCheckInOut.Text = "Check-in/Check-out";
            btnCheckInOut.UseVisualStyleBackColor = true;
            btnCheckInOut.Click += btnCheckInOut_Click;

            //
            // pnlHandlingUC
            //
            pnlHandlingUC.BackgroundImageLayout = ImageLayout.Stretch;
            pnlHandlingUC.BorderStyle = BorderStyle.FixedSingle;
            pnlHandlingUC.Location = new Point(470, 110);
            pnlHandlingUC.Name = "pnlHandlingUC";
            pnlHandlingUC.Size = new Size(1447, 965);
            pnlHandlingUC.TabIndex = 3;

            //
            // LandingPageForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1080);
            Controls.Add(pnlHandlingUC);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LandingPageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LandingPageForm";
            Load += LandingPageForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            flpSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Button btnLogout;
        private Panel panel1;
        private Panel panel2;
        private FlowLayoutPanel flpSidebar;
        private Label label1;
        private Label label2;
        private Label lblLoggedInUser;
        private Button btnDashboard;
        private Button btnRooms;
        private Button btnRoomsMaintenance;
        private Button btnGuestMaintenance;
        private Button btnSearchGuest;
        private Button btnRoomReservation;
        private Button btnReservationStatus;
        private Button btnCheckInOut;
        private PictureBox pictureBox1;
        private Panel pnlHandlingUC;
    }
}