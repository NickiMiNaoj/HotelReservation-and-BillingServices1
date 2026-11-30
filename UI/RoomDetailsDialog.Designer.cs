namespace UI
{
    partial class RoomDetailsDialog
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
            lblHeaderTitle = new Label();
            lblHeaderSub = new Label();
            pnlBody = new Panel();
            lblRate = new Label();
            lblStatus = new Label();
            lblAmenities = new Label();
            lblDescription = new Label();
            pnlBookingBox = new Panel();
            lblBookingInfo = new Label();
            pnlAdminStatus = new Panel();
            lblAdminStatus = new Label();
            cmbAdminStatus = new ComboBox();
            btnAdminUpdate = new Button();
            btnFdToggle = new Button();
            btnClose = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlBookingBox.SuspendLayout();
            pnlAdminStatus.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(580, 68);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(18, 10);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblHeaderSub.Location = new System.Drawing.Point(18, 38);

            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(lblRate);
            pnlBody.Controls.Add(lblStatus);
            pnlBody.Controls.Add(lblAmenities);
            pnlBody.Controls.Add(lblDescription);
            pnlBody.Controls.Add(pnlBookingBox);
            pnlBody.Controls.Add(pnlAdminStatus);
            pnlBody.Controls.Add(btnFdToggle);
            pnlBody.Controls.Add(btnClose);
            pnlBody.Dock = DockStyle.Fill;

            lblRate.AutoSize = true;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblRate.Location = new System.Drawing.Point(20, 16);

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lblStatus.Location = new System.Drawing.Point(20, 46);

            lblAmenities.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblAmenities.Location = new System.Drawing.Point(20, 78);
            lblAmenities.Size = new System.Drawing.Size(540, 44);

            lblDescription.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblDescription.Location = new System.Drawing.Point(20, 128);
            lblDescription.Size = new System.Drawing.Size(540, 44);

            pnlBookingBox.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            pnlBookingBox.BorderStyle = BorderStyle.FixedSingle;
            pnlBookingBox.Controls.Add(lblBookingInfo);
            pnlBookingBox.Location = new System.Drawing.Point(20, 182);
            pnlBookingBox.Padding = new Padding(12);
            pnlBookingBox.Size = new System.Drawing.Size(540, 150);
            pnlBookingBox.Visible = false;

            lblBookingInfo.Dock = DockStyle.Fill;
            lblBookingInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblBookingInfo.ForeColor = System.Drawing.Color.FromArgb(120, 53, 15);

            pnlAdminStatus.Controls.Add(lblAdminStatus);
            pnlAdminStatus.Controls.Add(cmbAdminStatus);
            pnlAdminStatus.Controls.Add(btnAdminUpdate);
            pnlAdminStatus.Location = new System.Drawing.Point(20, 186);
            pnlAdminStatus.Size = new System.Drawing.Size(540, 46);
            pnlAdminStatus.Visible = false;

            lblAdminStatus.AutoSize = true;
            lblAdminStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblAdminStatus.Location = new System.Drawing.Point(0, 10);
            lblAdminStatus.Text = "Admin Room Status:";

            cmbAdminStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdminStatus.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            cmbAdminStatus.Items.AddRange(new object[] { "Available", "Needs Housekeeping", "Under Maintenance" });
            cmbAdminStatus.Location = new System.Drawing.Point(175, 6);
            cmbAdminStatus.Size = new System.Drawing.Size(220, 28);

            btnAdminUpdate.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnAdminUpdate.FlatAppearance.BorderSize = 0;
            btnAdminUpdate.FlatStyle = FlatStyle.Flat;
            btnAdminUpdate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnAdminUpdate.ForeColor = System.Drawing.Color.White;
            btnAdminUpdate.Location = new System.Drawing.Point(408, 4);
            btnAdminUpdate.Size = new System.Drawing.Size(128, 36);
            btnAdminUpdate.Text = "Update";
            btnAdminUpdate.UseVisualStyleBackColor = false;

            btnFdToggle.FlatAppearance.BorderSize = 0;
            btnFdToggle.FlatStyle = FlatStyle.Flat;
            btnFdToggle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnFdToggle.ForeColor = System.Drawing.Color.White;
            btnFdToggle.Location = new System.Drawing.Point(20, 188);
            btnFdToggle.Size = new System.Drawing.Size(260, 44);
            btnFdToggle.UseVisualStyleBackColor = false;
            btnFdToggle.Visible = false;

            btnClose.BackColor = System.Drawing.Color.Gainsboro;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnClose.Location = new System.Drawing.Point(440, 352);
            btnClose.Size = new System.Drawing.Size(120, 40);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(580, 480);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomDetailsDialog";
            StartPosition = FormStartPosition.CenterParent;

            pnlHeader.ResumeLayout(true);
            pnlBody.ResumeLayout(true);
            pnlBookingBox.ResumeLayout(true);
            pnlAdminStatus.ResumeLayout(true);
            ResumeLayout(true);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Label lblRate = null!;
        private Label lblStatus = null!;
        private Label lblAmenities = null!;
        private Label lblDescription = null!;
        private Panel pnlBookingBox = null!;
        private Label lblBookingInfo = null!;
        private Panel pnlAdminStatus = null!;
        private Label lblAdminStatus = null!;
        private ComboBox cmbAdminStatus = null!;
        private Button btnAdminUpdate = null!;
        private Button btnFdToggle = null!;
        private Button btnClose = null!;
    }
}
