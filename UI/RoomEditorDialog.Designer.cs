namespace UI
{
    partial class RoomEditorDialog
    {
        private System.ComponentModel.IContainer? components = null;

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
            pnlHeader = new Panel();
            lblHeaderSub = new Label();
            lblHeaderTitle = new Label();
            pnlBody = new Panel();
            lblFloor = new Label();
            cmbFloor = new ComboBox();
            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();
            lblRoomType = new Label();
            cmbRoomType = new ComboBox();
            lblRate = new Label();
            nudRate = new NumericUpDown();
            lblBeds = new Label();
            cmbBeds = new ComboBox();
            lblCap = new Label();
            txtCapDisplay = new TextBox();
            lblAmenities = new Label();
            txtAmenities = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRate).BeginInit();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(14, 8, 14, 8);
            pnlHeader.Size = new System.Drawing.Size(444, 52);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(14, 8);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Text = "Add New Room (Auto Room Number)";

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblHeaderSub.Location = new System.Drawing.Point(14, 30);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Text = "Read-only auto Room # & Bed-driven Max Capacity (Queen Beds)";

            // pnlBody
            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(lblFloor);
            pnlBody.Controls.Add(cmbFloor);
            pnlBody.Controls.Add(lblRoomNumber);
            pnlBody.Controls.Add(txtRoomNumber);
            pnlBody.Controls.Add(lblRoomType);
            pnlBody.Controls.Add(cmbRoomType);
            pnlBody.Controls.Add(lblRate);
            pnlBody.Controls.Add(nudRate);
            pnlBody.Controls.Add(lblBeds);
            pnlBody.Controls.Add(cmbBeds);
            pnlBody.Controls.Add(lblCap);
            pnlBody.Controls.Add(txtCapDisplay);
            pnlBody.Controls.Add(lblAmenities);
            pnlBody.Controls.Add(txtAmenities);
            pnlBody.Controls.Add(lblDescription);
            pnlBody.Controls.Add(txtDescription);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnSave);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new System.Drawing.Point(0, 52);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16);
            pnlBody.Size = new System.Drawing.Size(444, 349);

            lblFloor.AutoSize = true;
            lblFloor.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblFloor.Location = new System.Drawing.Point(16, 14);
            lblFloor.Text = "Floor Level";

            cmbFloor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFloor.Items.AddRange(new object[] { "Floor 1", "Floor 2", "Floor 3", "Floor 4", "Floor 5" });
            cmbFloor.Location = new System.Drawing.Point(16, 32);
            cmbFloor.Size = new System.Drawing.Size(190, 23);

            lblRoomNumber.AutoSize = true;
            lblRoomNumber.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblRoomNumber.Location = new System.Drawing.Point(224, 14);
            lblRoomNumber.Text = "Room Number (Auto)";

            txtRoomNumber.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtRoomNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            txtRoomNumber.Location = new System.Drawing.Point(224, 32);
            txtRoomNumber.ReadOnly = true;
            txtRoomNumber.Size = new System.Drawing.Size(195, 24);

            lblRoomType.AutoSize = true;
            lblRoomType.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblRoomType.Location = new System.Drawing.Point(16, 68);
            lblRoomType.Text = "Room Type";

            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.Items.AddRange(new object[] { "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cmbRoomType.Location = new System.Drawing.Point(16, 86);
            cmbRoomType.Size = new System.Drawing.Size(190, 23);

            lblRate.AutoSize = true;
            lblRate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblRate.Location = new System.Drawing.Point(224, 68);
            lblRate.Text = "Nightly Rate (₱)";

            nudRate.DecimalPlaces = 2;
            nudRate.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudRate.Location = new System.Drawing.Point(224, 86);
            nudRate.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudRate.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudRate.Size = new System.Drawing.Size(195, 23);
            nudRate.Value = new decimal(new int[] { 1500, 0, 0, 0 });

            lblBeds.AutoSize = true;
            lblBeds.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblBeds.Location = new System.Drawing.Point(16, 122);
            lblBeds.Text = "Bed Count (Queen, Max 3)";

            cmbBeds.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBeds.Items.AddRange(new object[] { "1 Queen Bed", "2 Queen Beds", "3 Queen Beds" });
            cmbBeds.Location = new System.Drawing.Point(16, 140);
            cmbBeds.Size = new System.Drawing.Size(190, 23);

            lblCap.AutoSize = true;
            lblCap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblCap.Location = new System.Drawing.Point(224, 122);
            lblCap.Text = "Max Capacity (Auto)";

            txtCapDisplay.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtCapDisplay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            txtCapDisplay.Location = new System.Drawing.Point(224, 140);
            txtCapDisplay.ReadOnly = true;
            txtCapDisplay.Size = new System.Drawing.Size(195, 24);

            lblAmenities.AutoSize = true;
            lblAmenities.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblAmenities.Location = new System.Drawing.Point(16, 176);
            lblAmenities.Text = "Amenities";

            txtAmenities.Location = new System.Drawing.Point(16, 194);
            txtAmenities.Size = new System.Drawing.Size(403, 23);

            lblDescription.AutoSize = true;
            lblDescription.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDescription.Location = new System.Drawing.Point(16, 230);
            lblDescription.Text = "Description";

            txtDescription.Location = new System.Drawing.Point(16, 248);
            txtDescription.Size = new System.Drawing.Size(403, 23);

            btnCancel.BackColor = System.Drawing.Color.Gainsboro;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new System.Drawing.Point(224, 296);
            btnCancel.Size = new System.Drawing.Size(90, 34);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            btnSave.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnSave.ForeColor = System.Drawing.Color.White;
            btnSave.Location = new System.Drawing.Point(322, 296);
            btnSave.Size = new System.Drawing.Size(97, 34);
            btnSave.Text = "Save New Room";
            btnSave.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(444, 401);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomEditorDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Room Editor";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRate).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Label lblFloor = null!;
        private ComboBox cmbFloor = null!;
        private Label lblRoomNumber = null!;
        private TextBox txtRoomNumber = null!;
        private Label lblRoomType = null!;
        private ComboBox cmbRoomType = null!;
        private Label lblRate = null!;
        private NumericUpDown nudRate = null!;
        private Label lblBeds = null!;
        private ComboBox cmbBeds = null!;
        private Label lblCap = null!;
        private TextBox txtCapDisplay = null!;
        private Label lblAmenities = null!;
        private TextBox txtAmenities = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private Button btnCancel = null!;
        private Button btnSave = null!;
    }
}
