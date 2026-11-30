namespace UI
{
    partial class NewReservationDialog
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
            pnlRoomsBox = new Panel();
            lblRoomsSummary = new Label();
            lblCi = new Label();
            txtCi = new TextBox();
            lblCo = new Label();
            txtCo = new TextBox();
            lblGuestHdr = new Label();
            btnQuickAdd = new Button();
            quickGuestPanel = new Panel();
            lblQgFirst = new Label();
            qgFirst = new TextBox();
            lblQgLast = new Label();
            qgLast = new TextBox();
            lblQgDob = new Label();
            qgDob = new DateTimePicker();
            lblQgPhone = new Label();
            qgPhone = new TextBox();
            lblQgEmail = new Label();
            qgEmail = new TextBox();
            lblQgIdType = new Label();
            qgIdType = new ComboBox();
            lblQgIdNum = new Label();
            qgIdNumber = new TextBox();
            lblQgAddress = new Label();
            qgAddress = new TextBox();
            btnSaveQuick = new Button();
            txtGuestSearch = new TextBox();
            btnSearch = new Button();
            dgvGuests = new DataGridView();
            lblSelG = new Label();
            txtSelectedGuest = new TextBox();
            lblDisc = new Label();
            cmbDiscount = new ComboBox();
            lblDiscAmt = new Label();
            txtDiscountDisp = new TextBox();
            pnlTotals = new Panel();
            lblTotals = new Label();
            btnCancel = new Button();
            btnProceed = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRoomsBox.SuspendLayout();
            quickGuestPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            pnlTotals.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(624, 54);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(14, 8);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblHeaderSub.Location = new System.Drawing.Point(14, 30);

            pnlBody.AutoScroll = true;
            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(pnlRoomsBox);
            pnlBody.Controls.Add(lblCi);
            pnlBody.Controls.Add(txtCi);
            pnlBody.Controls.Add(lblCo);
            pnlBody.Controls.Add(txtCo);
            pnlBody.Controls.Add(lblGuestHdr);
            pnlBody.Controls.Add(btnQuickAdd);
            pnlBody.Controls.Add(quickGuestPanel);
            pnlBody.Controls.Add(txtGuestSearch);
            pnlBody.Controls.Add(btnSearch);
            pnlBody.Controls.Add(dgvGuests);
            pnlBody.Controls.Add(lblSelG);
            pnlBody.Controls.Add(txtSelectedGuest);
            pnlBody.Controls.Add(lblDisc);
            pnlBody.Controls.Add(cmbDiscount);
            pnlBody.Controls.Add(lblDiscAmt);
            pnlBody.Controls.Add(txtDiscountDisp);
            pnlBody.Controls.Add(pnlTotals);
            pnlBody.Controls.Add(btnCancel);
            pnlBody.Controls.Add(btnProceed);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(14);

            pnlRoomsBox.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            pnlRoomsBox.BorderStyle = BorderStyle.FixedSingle;
            pnlRoomsBox.Controls.Add(lblRoomsSummary);
            pnlRoomsBox.Location = new System.Drawing.Point(14, 10);
            pnlRoomsBox.Padding = new Padding(10);
            pnlRoomsBox.Size = new System.Drawing.Size(585, 76);

            lblRoomsSummary.Dock = DockStyle.Fill;
            lblRoomsSummary.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblRoomsSummary.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);

            lblCi.AutoSize = true;
            lblCi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblCi.Location = new System.Drawing.Point(14, 96);
            lblCi.Text = "Check-In Date (Locked)";

            txtCi.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtCi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            txtCi.Location = new System.Drawing.Point(14, 114);
            txtCi.ReadOnly = true;
            txtCi.Size = new System.Drawing.Size(285, 23);

            lblCo.AutoSize = true;
            lblCo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblCo.Location = new System.Drawing.Point(314, 96);
            lblCo.Text = "Check-Out Date (Locked)";

            txtCo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtCo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            txtCo.Location = new System.Drawing.Point(314, 114);
            txtCo.ReadOnly = true;
            txtCo.Size = new System.Drawing.Size(285, 23);

            lblGuestHdr.AutoSize = true;
            lblGuestHdr.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblGuestHdr.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblGuestHdr.Location = new System.Drawing.Point(14, 152);
            lblGuestHdr.Text = "SEARCH & SELECT GUEST (18+ YEARS OLD)";

            btnQuickAdd.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnQuickAdd.FlatAppearance.BorderSize = 0;
            btnQuickAdd.FlatStyle = FlatStyle.Flat;
            btnQuickAdd.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnQuickAdd.ForeColor = System.Drawing.Color.White;
            btnQuickAdd.Location = new System.Drawing.Point(439, 148);
            btnQuickAdd.Size = new System.Drawing.Size(160, 26);
            btnQuickAdd.Text = "+ Quick Register Guest";
            btnQuickAdd.UseVisualStyleBackColor = false;

            quickGuestPanel.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            quickGuestPanel.BorderStyle = BorderStyle.FixedSingle;
            quickGuestPanel.Controls.Add(lblQgFirst);
            quickGuestPanel.Controls.Add(qgFirst);
            quickGuestPanel.Controls.Add(lblQgLast);
            quickGuestPanel.Controls.Add(qgLast);
            quickGuestPanel.Controls.Add(lblQgDob);
            quickGuestPanel.Controls.Add(qgDob);
            quickGuestPanel.Controls.Add(lblQgPhone);
            quickGuestPanel.Controls.Add(qgPhone);
            quickGuestPanel.Controls.Add(lblQgEmail);
            quickGuestPanel.Controls.Add(qgEmail);
            quickGuestPanel.Controls.Add(lblQgIdType);
            quickGuestPanel.Controls.Add(qgIdType);
            quickGuestPanel.Controls.Add(lblQgIdNum);
            quickGuestPanel.Controls.Add(qgIdNumber);
            quickGuestPanel.Controls.Add(lblQgAddress);
            quickGuestPanel.Controls.Add(qgAddress);
            quickGuestPanel.Controls.Add(btnSaveQuick);
            quickGuestPanel.Location = new System.Drawing.Point(14, 180);
            quickGuestPanel.Padding = new Padding(8);
            quickGuestPanel.Size = new System.Drawing.Size(585, 150);
            quickGuestPanel.Visible = false;

            lblQgFirst.AutoSize = true;
            lblQgFirst.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgFirst.Location = new System.Drawing.Point(10, 6);
            lblQgFirst.Text = "First Name";
            qgFirst.Location = new System.Drawing.Point(10, 22);
            qgFirst.PlaceholderText = "First Name (letters)";
            qgFirst.Size = new System.Drawing.Size(180, 23);

            lblQgLast.AutoSize = true;
            lblQgLast.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgLast.Location = new System.Drawing.Point(200, 6);
            lblQgLast.Text = "Last Name";
            qgLast.Location = new System.Drawing.Point(200, 22);
            qgLast.PlaceholderText = "Last Name (letters)";
            qgLast.Size = new System.Drawing.Size(180, 23);

            lblQgDob.AutoSize = true;
            lblQgDob.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgDob.Location = new System.Drawing.Point(390, 6);
            lblQgDob.Text = "Date of Birth (18+)";
            qgDob.Format = DateTimePickerFormat.Short;
            qgDob.Location = new System.Drawing.Point(390, 22);
            qgDob.Size = new System.Drawing.Size(180, 23);

            lblQgPhone.AutoSize = true;
            lblQgPhone.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgPhone.Location = new System.Drawing.Point(10, 48);
            lblQgPhone.Text = "Contact No.";
            qgPhone.Location = new System.Drawing.Point(10, 64);
            qgPhone.MaxLength = 11;
            qgPhone.PlaceholderText = "7-11 digits";
            qgPhone.Size = new System.Drawing.Size(180, 23);

            lblQgEmail.AutoSize = true;
            lblQgEmail.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgEmail.Location = new System.Drawing.Point(200, 48);
            lblQgEmail.Text = "Email";
            qgEmail.Location = new System.Drawing.Point(200, 64);
            qgEmail.PlaceholderText = "Email Address";
            qgEmail.Size = new System.Drawing.Size(180, 23);

            lblQgIdType.AutoSize = true;
            lblQgIdType.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgIdType.Location = new System.Drawing.Point(390, 48);
            lblQgIdType.Text = "ID Type";
            qgIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            qgIdType.Items.AddRange(new object[] { "Passport", "Driver License", "National ID" });
            qgIdType.Location = new System.Drawing.Point(390, 64);
            qgIdType.Size = new System.Drawing.Size(180, 23);

            lblQgIdNum.AutoSize = true;
            lblQgIdNum.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgIdNum.Location = new System.Drawing.Point(10, 92);
            lblQgIdNum.Text = "ID Number";
            qgIdNumber.Location = new System.Drawing.Point(10, 108);
            qgIdNumber.PlaceholderText = "Valid ID Number";
            qgIdNumber.Size = new System.Drawing.Size(180, 23);

            lblQgAddress.AutoSize = true;
            lblQgAddress.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            lblQgAddress.Location = new System.Drawing.Point(200, 92);
            lblQgAddress.Text = "Address";
            qgAddress.Location = new System.Drawing.Point(200, 108);
            qgAddress.PlaceholderText = "Address";
            qgAddress.Size = new System.Drawing.Size(225, 23);

            btnSaveQuick.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnSaveQuick.FlatAppearance.BorderSize = 0;
            btnSaveQuick.FlatStyle = FlatStyle.Flat;
            btnSaveQuick.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnSaveQuick.ForeColor = System.Drawing.Color.White;
            btnSaveQuick.Location = new System.Drawing.Point(435, 106);
            btnSaveQuick.Size = new System.Drawing.Size(135, 28);
            btnSaveQuick.Text = "Save & Select";
            btnSaveQuick.UseVisualStyleBackColor = false;

            txtGuestSearch.Location = new System.Drawing.Point(14, 180);
            txtGuestSearch.PlaceholderText = "Search active guest by name, contact number, or email...";
            txtGuestSearch.Size = new System.Drawing.Size(485, 23);

            btnSearch.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(507, 179);
            btnSearch.Size = new System.Drawing.Size(92, 25);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;

            dgvGuests.Location = new System.Drawing.Point(14, 210);
            dgvGuests.Size = new System.Drawing.Size(585, 125);

            lblSelG.AutoSize = true;
            lblSelG.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblSelG.Location = new System.Drawing.Point(14, 346);
            lblSelG.Text = "Selected Guest:";

            txtSelectedGuest.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            txtSelectedGuest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            txtSelectedGuest.Location = new System.Drawing.Point(120, 342);
            txtSelectedGuest.PlaceholderText = "Click a guest row above...";
            txtSelectedGuest.ReadOnly = true;
            txtSelectedGuest.Size = new System.Drawing.Size(479, 23);

            lblDisc.AutoSize = true;
            lblDisc.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDisc.Location = new System.Drawing.Point(14, 376);
            lblDisc.Text = "Discount Type & Rate";

            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            cmbDiscount.Location = new System.Drawing.Point(14, 394);
            cmbDiscount.Size = new System.Drawing.Size(285, 23);

            lblDiscAmt.AutoSize = true;
            lblDiscAmt.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDiscAmt.Location = new System.Drawing.Point(314, 376);
            lblDiscAmt.Text = "Discount Deducted (₱)";

            txtDiscountDisp.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            txtDiscountDisp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            txtDiscountDisp.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            txtDiscountDisp.Location = new System.Drawing.Point(314, 394);
            txtDiscountDisp.ReadOnly = true;
            txtDiscountDisp.Size = new System.Drawing.Size(285, 24);
            txtDiscountDisp.Text = "₱0.00";

            pnlTotals.BackColor = System.Drawing.Color.FromArgb(30, 42, 56);
            pnlTotals.Controls.Add(lblTotals);
            pnlTotals.Location = new System.Drawing.Point(14, 430);
            pnlTotals.Padding = new Padding(12);
            pnlTotals.Size = new System.Drawing.Size(585, 86);

            lblTotals.Dock = DockStyle.Fill;
            lblTotals.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTotals.ForeColor = System.Drawing.Color.White;

            btnCancel.BackColor = System.Drawing.Color.Gainsboro;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnCancel.Location = new System.Drawing.Point(280, 526);
            btnCancel.Size = new System.Drawing.Size(95, 34);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            btnProceed.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnProceed.FlatAppearance.BorderSize = 0;
            btnProceed.FlatStyle = FlatStyle.Flat;
            btnProceed.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnProceed.ForeColor = System.Drawing.Color.White;
            btnProceed.Location = new System.Drawing.Point(383, 526);
            btnProceed.Size = new System.Drawing.Size(216, 34);
            btnProceed.Text = "Proceed to Deposit Billing (50% / Full) →";
            btnProceed.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(624, 631);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewReservationDialog";
            StartPosition = FormStartPosition.CenterParent;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlRoomsBox.ResumeLayout(false);
            quickGuestPanel.ResumeLayout(false);
            quickGuestPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            pnlTotals.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Panel pnlRoomsBox = null!;
        private Label lblRoomsSummary = null!;
        private Label lblCi = null!;
        private TextBox txtCi = null!;
        private Label lblCo = null!;
        private TextBox txtCo = null!;
        private Label lblGuestHdr = null!;
        private Button btnQuickAdd = null!;
        private Panel quickGuestPanel = null!;
        private Label lblQgFirst = null!;
        private TextBox qgFirst = null!;
        private Label lblQgLast = null!;
        private TextBox qgLast = null!;
        private Label lblQgDob = null!;
        private DateTimePicker qgDob = null!;
        private Label lblQgPhone = null!;
        private TextBox qgPhone = null!;
        private Label lblQgEmail = null!;
        private TextBox qgEmail = null!;
        private Label lblQgIdType = null!;
        private ComboBox qgIdType = null!;
        private Label lblQgIdNum = null!;
        private TextBox qgIdNumber = null!;
        private Label lblQgAddress = null!;
        private TextBox qgAddress = null!;
        private Button btnSaveQuick = null!;
        private TextBox txtGuestSearch = null!;
        private Button btnSearch = null!;
        private DataGridView dgvGuests = null!;
        private Label lblSelG = null!;
        private TextBox txtSelectedGuest = null!;
        private Label lblDisc = null!;
        private ComboBox cmbDiscount = null!;
        private Label lblDiscAmt = null!;
        private TextBox txtDiscountDisp = null!;
        private Panel pnlTotals = null!;
        private Label lblTotals = null!;
        private Button btnCancel = null!;
        private Button btnProceed = null!;
    }
}
