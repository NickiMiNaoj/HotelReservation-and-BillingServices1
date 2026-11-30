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
            pnlHeader.Size = new System.Drawing.Size(444, 54);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(14, 8);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblHeaderSub.Location = new System.Drawing.Point(14, 30);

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
            pnlBody.Padding = new Padding(16);

            lblRate.AutoSize = true;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblRate.Location = new System.Drawing.Point(16, 12);

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lblStatus.Location = new System.Drawing.Point(16, 36);

            lblAmenities.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblAmenities.Location = new System.Drawing.Point(16, 60);
            lblAmenities.Size = new System.Drawing.Size(405, 34);

            lblDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblDescription.Location = new System.Drawing.Point(16, 98);
            lblDescription.Size = new System.Drawing.Size(405, 34);

            pnlBookingBox.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            pnlBookingBox.BorderStyle = BorderStyle.FixedSingle;
            pnlBookingBox.Controls.Add(lblBookingInfo);
            pnlBookingBox.Location = new System.Drawing.Point(16, 140);
            pnlBookingBox.Padding = new Padding(8);
            pnlBookingBox.Size = new System.Drawing.Size(405, 115);
            pnlBookingBox.Visible = false;

            lblBookingInfo.Dock = DockStyle.Fill;
            lblBookingInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblBookingInfo.ForeColor = System.Drawing.Color.FromArgb(120, 53, 15);

            pnlAdminStatus.Controls.Add(lblAdminStatus);
            pnlAdminStatus.Controls.Add(cmbAdminStatus);
            pnlAdminStatus.Controls.Add(btnAdminUpdate);
            pnlAdminStatus.Location = new System.Drawing.Point(16, 144);
            pnlAdminStatus.Size = new System.Drawing.Size(405, 34);
            pnlAdminStatus.Visible = false;

            lblAdminStatus.AutoSize = true;
            lblAdminStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblAdminStatus.Location = new System.Drawing.Point(0, 5);
            lblAdminStatus.Text = "Admin Room Status:";

            cmbAdminStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAdminStatus.Items.AddRange(new object[] { "Available", "Needs Housekeeping", "Under Maintenance" });
            cmbAdminStatus.Location = new System.Drawing.Point(134, 2);
            cmbAdminStatus.Size = new System.Drawing.Size(165, 23);

            btnAdminUpdate.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnAdminUpdate.FlatAppearance.BorderSize = 0;
            btnAdminUpdate.FlatStyle = FlatStyle.Flat;
            btnAdminUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnAdminUpdate.ForeColor = System.Drawing.Color.White;
            btnAdminUpdate.Location = new System.Drawing.Point(309, 0);
            btnAdminUpdate.Size = new System.Drawing.Size(90, 28);
            btnAdminUpdate.Text = "Update";
            btnAdminUpdate.UseVisualStyleBackColor = false;

            btnFdToggle.FlatAppearance.BorderSize = 0;
            btnFdToggle.FlatStyle = FlatStyle.Flat;
            btnFdToggle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnFdToggle.ForeColor = System.Drawing.Color.White;
            btnFdToggle.Location = new System.Drawing.Point(16, 144);
            btnFdToggle.Size = new System.Drawing.Size(190, 32);
            btnFdToggle.UseVisualStyleBackColor = false;
            btnFdToggle.Visible = false;

            btnClose.BackColor = System.Drawing.Color.Gainsboro;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new System.Drawing.Point(335, 290);
            btnClose.Size = new System.Drawing.Size(86, 30);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(444, 371);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomDetailsDialog";
            StartPosition = FormStartPosition.CenterParent;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlBookingBox.ResumeLayout(false);
            pnlAdminStatus.ResumeLayout(false);
            pnlAdminStatus.PerformLayout();
            ResumeLayout(false);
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
