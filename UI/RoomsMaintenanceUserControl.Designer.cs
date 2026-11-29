namespace UI
{
    partial class RoomsMaintenanceUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlForm = new Panel();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            clbAmenities = new CheckedListBox();
            lblAmenities = new Label();
            rtbDescription = new RichTextBox();
            lblDescription = new Label();
            cboBedType = new ComboBox();
            lblBedType = new Label();
            nudMaxCapacity = new NumericUpDown();
            lblMaxCapacity = new Label();
            cboRoomStatus = new ComboBox();
            lblRoomStatus = new Label();
            nudNightlyRate = new NumericUpDown();
            lblNightlyRate = new Label();
            cboRoomType = new ComboBox();
            lblRoomType = new Label();
            txtRoomNumber = new TextBox();
            lblRoomNumber = new Label();
            lblTitle = new Label();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNightlyRate).BeginInit();
            SuspendLayout();
            // 
            // pnlForm
            // 
            pnlForm.BackColor = Color.White;
            pnlForm.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(btnClear);
            pnlForm.Controls.Add(btnDelete);
            pnlForm.Controls.Add(btnUpdate);
            pnlForm.Controls.Add(btnSave);
            pnlForm.Controls.Add(clbAmenities);
            pnlForm.Controls.Add(lblAmenities);
            pnlForm.Controls.Add(rtbDescription);
            pnlForm.Controls.Add(lblDescription);
            pnlForm.Controls.Add(cboBedType);
            pnlForm.Controls.Add(lblBedType);
            pnlForm.Controls.Add(nudMaxCapacity);
            pnlForm.Controls.Add(lblMaxCapacity);
            pnlForm.Controls.Add(cboRoomStatus);
            pnlForm.Controls.Add(lblRoomStatus);
            pnlForm.Controls.Add(nudNightlyRate);
            pnlForm.Controls.Add(lblNightlyRate);
            pnlForm.Controls.Add(cboRoomType);
            pnlForm.Controls.Add(lblRoomType);
            pnlForm.Controls.Add(txtRoomNumber);
            pnlForm.Controls.Add(lblRoomNumber);
            pnlForm.Location = new Point(30, 70);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(620, 790);
            pnlForm.TabIndex = 1;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Calisto MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(455, 705);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(145, 55);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Calisto MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(310, 705);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(135, 55);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Calisto MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(165, 705);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(135, 55);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Calisto MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(20, 705);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(135, 55);
            btnSave.TabIndex = 16;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // clbAmenities
            // 
            clbAmenities.CheckOnClick = true;
            clbAmenities.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clbAmenities.FormattingEnabled = true;
            clbAmenities.Items.AddRange(new object[] { "Wi-Fi", "Air Conditioning", "Television", "Mini Bar", "Safe", "Balcony", "Bathtub", "Coffee Maker" });
            clbAmenities.Location = new Point(20, 455);
            clbAmenities.Name = "clbAmenities";
            clbAmenities.Size = new Size(580, 202);
            clbAmenities.TabIndex = 15;
            // 
            // lblAmenities
            // 
            lblAmenities.AutoSize = true;
            lblAmenities.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmenities.Location = new Point(20, 430);
            lblAmenities.Name = "lblAmenities";
            lblAmenities.Size = new Size(75, 19);
            lblAmenities.TabIndex = 14;
            lblAmenities.Text = "Amenities";
            // 
            // rtbDescription
            // 
            rtbDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbDescription.Location = new Point(20, 285);
            rtbDescription.Name = "rtbDescription";
            rtbDescription.Size = new Size(580, 130);
            rtbDescription.TabIndex = 13;
            rtbDescription.Text = "";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(20, 260);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(129, 19);
            lblDescription.TabIndex = 12;
            lblDescription.Text = "Room Description";
            // 
            // cboBedType
            // 
            cboBedType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBedType.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboBedType.FormattingEnabled = true;
            cboBedType.Items.AddRange(new object[] { "Single", "Twin", "Queen", "King" });
            cboBedType.Location = new Point(320, 205);
            cboBedType.Name = "cboBedType";
            cboBedType.Size = new Size(280, 28);
            cboBedType.TabIndex = 11;
            // 
            // lblBedType
            // 
            lblBedType.AutoSize = true;
            lblBedType.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBedType.Location = new Point(320, 180);
            lblBedType.Name = "lblBedType";
            lblBedType.Size = new Size(71, 19);
            lblBedType.TabIndex = 10;
            lblBedType.Text = "Bed Type";
            // 
            // nudMaxCapacity
            // 
            nudMaxCapacity.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudMaxCapacity.Location = new Point(20, 205);
            nudMaxCapacity.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudMaxCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMaxCapacity.Name = "nudMaxCapacity";
            nudMaxCapacity.Size = new Size(270, 27);
            nudMaxCapacity.TabIndex = 9;
            nudMaxCapacity.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblMaxCapacity
            // 
            lblMaxCapacity.AutoSize = true;
            lblMaxCapacity.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaxCapacity.Location = new Point(20, 180);
            lblMaxCapacity.Name = "lblMaxCapacity";
            lblMaxCapacity.Size = new Size(138, 19);
            lblMaxCapacity.TabIndex = 8;
            lblMaxCapacity.Text = "Maximum Capacity";
            // 
            // cboRoomStatus
            // 
            cboRoomStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoomStatus.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoomStatus.FormattingEnabled = true;
            cboRoomStatus.Items.AddRange(new object[] { "Available", "Occupied", "Needs Housekeeping", "Under Maintenance" });
            cboRoomStatus.Location = new Point(320, 125);
            cboRoomStatus.Name = "cboRoomStatus";
            cboRoomStatus.Size = new Size(280, 28);
            cboRoomStatus.TabIndex = 7;
            // 
            // lblRoomStatus
            // 
            lblRoomStatus.AutoSize = true;
            lblRoomStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomStatus.Location = new Point(320, 100);
            lblRoomStatus.Name = "lblRoomStatus";
            lblRoomStatus.Size = new Size(93, 19);
            lblRoomStatus.TabIndex = 6;
            lblRoomStatus.Text = "Room Status";
            // 
            // nudNightlyRate
            // 
            nudNightlyRate.DecimalPlaces = 2;
            nudNightlyRate.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudNightlyRate.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudNightlyRate.Location = new Point(20, 125);
            nudNightlyRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudNightlyRate.Name = "nudNightlyRate";
            nudNightlyRate.Size = new Size(270, 27);
            nudNightlyRate.TabIndex = 5;
            // 
            // lblNightlyRate
            // 
            lblNightlyRate.AutoSize = true;
            lblNightlyRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNightlyRate.Location = new Point(20, 100);
            lblNightlyRate.Name = "lblNightlyRate";
            lblNightlyRate.Size = new Size(92, 19);
            lblNightlyRate.TabIndex = 4;
            lblNightlyRate.Text = "Nightly Rate";
            // 
            // cboRoomType
            // 
            cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoomType.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRoomType.FormattingEnabled = true;
            cboRoomType.Items.AddRange(new object[] { "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cboRoomType.Location = new Point(320, 45);
            cboRoomType.Name = "cboRoomType";
            cboRoomType.Size = new Size(280, 28);
            cboRoomType.TabIndex = 3;
            // 
            // lblRoomType
            // 
            lblRoomType.AutoSize = true;
            lblRoomType.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomType.Location = new Point(320, 20);
            lblRoomType.Name = "lblRoomType";
            lblRoomType.Size = new Size(85, 19);
            lblRoomType.TabIndex = 2;
            lblRoomType.Text = "Room Type";
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRoomNumber.Location = new Point(20, 45);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(270, 27);
            txtRoomNumber.TabIndex = 1;
            // 
            // lblRoomNumber
            // 
            lblRoomNumber.AutoSize = true;
            lblRoomNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomNumber.Location = new Point(20, 20);
            lblRoomNumber.Name = "lblRoomNumber";
            lblRoomNumber.Size = new Size(108, 19);
            lblRoomNumber.TabIndex = 0;
            lblRoomNumber.Text = "Room Number";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(30, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(278, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Rooms Maintenance";
            // 
            // RoomsMaintenanceUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(pnlForm);
            Controls.Add(lblTitle);
            Name = "RoomsMaintenanceUserControl";
            Size = new Size(680, 885);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaxCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNightlyRate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlForm;
        private Label lblTitle;
        private Label lblRoomNumber;
        private TextBox txtRoomNumber;
        private Label lblRoomType;
        private ComboBox cboRoomType;
        private Label lblNightlyRate;
        private NumericUpDown nudNightlyRate;
        private Label lblRoomStatus;
        private ComboBox cboRoomStatus;
        private Label lblMaxCapacity;
        private NumericUpDown nudMaxCapacity;
        private Label lblBedType;
        private ComboBox cboBedType;
        private Label lblDescription;
        private RichTextBox rtbDescription;
        private Label lblAmenities;
        private CheckedListBox clbAmenities;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
    }
}