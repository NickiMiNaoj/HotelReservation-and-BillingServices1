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
            pnlHeader.Size = new System.Drawing.Size(760, 68);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(18, 10);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblHeaderSub.Location = new System.Drawing.Point(18, 38);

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

            pnlRoomsBox.AutoScroll = true;
            pnlRoomsBox.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            pnlRoomsBox.BorderStyle = BorderStyle.FixedSingle;
            pnlRoomsBox.Controls.Add(lblRoomsSummary);
            pnlRoomsBox.Location = new System.Drawing.Point(20, 14);
            pnlRoomsBox.Padding = new Padding(12);
            pnlRoomsBox.Size = new System.Drawing.Size(704, 118);

            lblRoomsSummary.AutoSize = true;
            lblRoomsSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblRoomsSummary.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblRoomsSummary.Location = new System.Drawing.Point(12, 10);

            lblCi.AutoSize = true;
            lblCi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCi.Location = new System.Drawing.Point(20, 144);
            lblCi.Text = "Check-In Date (Locked)";

            txtCi.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtCi.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            txtCi.Location = new System.Drawing.Point(20, 166);
            txtCi.ReadOnly = true;
            txtCi.Size = new System.Drawing.Size(340, 28);

            lblCo.AutoSize = true;
            lblCo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCo.Location = new System.Drawing.Point(384, 144);
            lblCo.Text = "Check-Out Date (Locked)";

            txtCo.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            txtCo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            txtCo.Location = new System.Drawing.Point(384, 166);
            txtCo.ReadOnly = true;
            txtCo.Size = new System.Drawing.Size(340, 28);

            lblGuestHdr.AutoSize = true;
            lblGuestHdr.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblGuestHdr.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblGuestHdr.Location = new System.Drawing.Point(20, 212);
            lblGuestHdr.Text = "SEARCH && SELECT GUEST (18+ YEARS OLD)";

            btnQuickAdd.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnQuickAdd.FlatAppearance.BorderSize = 0;
            btnQuickAdd.FlatStyle = FlatStyle.Flat;
            btnQuickAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnQuickAdd.ForeColor = System.Drawing.Color.White;
            btnQuickAdd.Location = new System.Drawing.Point(518, 206);
            btnQuickAdd.Size = new System.Drawing.Size(206, 34);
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
            quickGuestPanel.Location = new System.Drawing.Point(20, 246);
            quickGuestPanel.Padding = new Padding(10);
            quickGuestPanel.Size = new System.Drawing.Size(704, 178);
            quickGuestPanel.Visible = false;

            lblQgFirst.AutoSize = true;
            lblQgFirst.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgFirst.Location = new System.Drawing.Point(12, 8);
            lblQgFirst.Text = "First Name";
            qgFirst.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgFirst.Location = new System.Drawing.Point(12, 28);
            qgFirst.PlaceholderText = "First Name (letters)";
            qgFirst.Size = new System.Drawing.Size(218, 27);

            lblQgLast.AutoSize = true;
            lblQgLast.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgLast.Location = new System.Drawing.Point(242, 8);
            lblQgLast.Text = "Last Name";
            qgLast.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgLast.Location = new System.Drawing.Point(242, 28);
            qgLast.PlaceholderText = "Last Name (letters)";
            qgLast.Size = new System.Drawing.Size(218, 27);

            lblQgDob.AutoSize = true;
            lblQgDob.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgDob.Location = new System.Drawing.Point(472, 8);
            lblQgDob.Text = "Date of Birth (18+)";
            qgDob.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgDob.Format = DateTimePickerFormat.Short;
            qgDob.Location = new System.Drawing.Point(472, 28);
            qgDob.Size = new System.Drawing.Size(218, 27);

            lblQgPhone.AutoSize = true;
            lblQgPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgPhone.Location = new System.Drawing.Point(12, 62);
            lblQgPhone.Text = "Contact No.";
            qgPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgPhone.Location = new System.Drawing.Point(12, 82);
            qgPhone.MaxLength = 11;
            qgPhone.PlaceholderText = "7-11 digits";
            qgPhone.Size = new System.Drawing.Size(218, 27);

            lblQgEmail.AutoSize = true;
            lblQgEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgEmail.Location = new System.Drawing.Point(242, 62);
            lblQgEmail.Text = "Email";
            qgEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgEmail.Location = new System.Drawing.Point(242, 82);
            qgEmail.PlaceholderText = "Email Address";
            qgEmail.Size = new System.Drawing.Size(218, 27);

            lblQgIdType.AutoSize = true;
            lblQgIdType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgIdType.Location = new System.Drawing.Point(472, 62);
            lblQgIdType.Text = "ID Type";
            qgIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            qgIdType.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgIdType.Items.AddRange(new object[] { "Passport", "Driver License", "National ID" });
            qgIdType.Location = new System.Drawing.Point(472, 82);
            qgIdType.Size = new System.Drawing.Size(218, 28);

            lblQgIdNum.AutoSize = true;
            lblQgIdNum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgIdNum.Location = new System.Drawing.Point(12, 116);
            lblQgIdNum.Text = "ID Number";
            qgIdNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgIdNumber.Location = new System.Drawing.Point(12, 136);
            qgIdNumber.PlaceholderText = "Valid ID Number";
            qgIdNumber.Size = new System.Drawing.Size(218, 27);

            lblQgAddress.AutoSize = true;
            lblQgAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblQgAddress.Location = new System.Drawing.Point(242, 116);
            lblQgAddress.Text = "Address";
            qgAddress.Font = new System.Drawing.Font("Segoe UI", 11F);
            qgAddress.Location = new System.Drawing.Point(242, 136);
            qgAddress.PlaceholderText = "Address";
            qgAddress.Size = new System.Drawing.Size(272, 27);

            btnSaveQuick.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnSaveQuick.FlatAppearance.BorderSize = 0;
            btnSaveQuick.FlatStyle = FlatStyle.Flat;
            btnSaveQuick.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSaveQuick.ForeColor = System.Drawing.Color.White;
            btnSaveQuick.Location = new System.Drawing.Point(524, 132);
            btnSaveQuick.Size = new System.Drawing.Size(166, 34);
            btnSaveQuick.Text = "Save & Select";
            btnSaveQuick.UseVisualStyleBackColor = false;

            txtGuestSearch.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            txtGuestSearch.Location = new System.Drawing.Point(20, 248);
            txtGuestSearch.PlaceholderText = "Search active guest by name, contact number, or email...";
            txtGuestSearch.Size = new System.Drawing.Size(580, 28);

            btnSearch.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnSearch.ForeColor = System.Drawing.Color.White;
            btnSearch.Location = new System.Drawing.Point(610, 247);
            btnSearch.Size = new System.Drawing.Size(114, 30);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;

            dgvGuests.Location = new System.Drawing.Point(20, 286);
            dgvGuests.Size = new System.Drawing.Size(704, 150);

            lblSelG.AutoSize = true;
            lblSelG.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblSelG.Location = new System.Drawing.Point(20, 450);
            lblSelG.Text = "Selected Guest:";

            txtSelectedGuest.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            txtSelectedGuest.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            txtSelectedGuest.Location = new System.Drawing.Point(148, 446);
            txtSelectedGuest.PlaceholderText = "Click a guest row above...";
            txtSelectedGuest.ReadOnly = true;
            txtSelectedGuest.Size = new System.Drawing.Size(576, 28);

            lblDisc.AutoSize = true;
            lblDisc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblDisc.Location = new System.Drawing.Point(20, 488);
            lblDisc.Text = "Discount Type && Rate";

            cmbDiscount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDiscount.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            cmbDiscount.Location = new System.Drawing.Point(20, 512);
            cmbDiscount.Size = new System.Drawing.Size(340, 28);

            lblDiscAmt.AutoSize = true;
            lblDiscAmt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblDiscAmt.Location = new System.Drawing.Point(384, 488);
            lblDiscAmt.Text = "Discount Deducted (₱)";

            txtDiscountDisp.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            txtDiscountDisp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            txtDiscountDisp.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            txtDiscountDisp.Location = new System.Drawing.Point(384, 512);
            txtDiscountDisp.ReadOnly = true;
            txtDiscountDisp.Size = new System.Drawing.Size(340, 29);
            txtDiscountDisp.Text = "₱0.00";

            pnlTotals.BackColor = System.Drawing.Color.FromArgb(30, 42, 56);
            pnlTotals.Controls.Add(lblTotals);
            pnlTotals.Location = new System.Drawing.Point(20, 556);
            pnlTotals.Padding = new Padding(14);
            pnlTotals.Size = new System.Drawing.Size(704, 102);

            lblTotals.Dock = DockStyle.Fill;
            lblTotals.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblTotals.ForeColor = System.Drawing.Color.White;

            btnCancel.BackColor = System.Drawing.Color.Gainsboro;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnCancel.Location = new System.Drawing.Point(266, 672);
            btnCancel.Size = new System.Drawing.Size(116, 44);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            btnProceed.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnProceed.FlatAppearance.BorderSize = 0;
            btnProceed.FlatStyle = FlatStyle.Flat;
            btnProceed.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnProceed.ForeColor = System.Drawing.Color.White;
            btnProceed.Location = new System.Drawing.Point(394, 672);
            btnProceed.Size = new System.Drawing.Size(330, 44);
            btnProceed.Text = "Proceed to Deposit Billing (50% / Full) →";
            btnProceed.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(760, 804);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewReservationDialog";
            StartPosition = FormStartPosition.CenterParent;

            pnlHeader.ResumeLayout(true);
            pnlBody.ResumeLayout(true);
            pnlRoomsBox.ResumeLayout(true);
            quickGuestPanel.ResumeLayout(true);
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            pnlTotals.ResumeLayout(true);
            ResumeLayout(true);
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
