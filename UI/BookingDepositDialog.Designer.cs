namespace UI
{
    partial class BookingDepositDialog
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
            pnlSummary = new Panel();
            lblSummary = new Label();
            btn50 = new Button();
            btnFull = new Button();
            lblMethod = new Label();
            cmbMethod = new ComboBox();
            lblApplied = new Label();
            nudApplied = new NumericUpDown();
            pnlCash = new Panel();
            lblTendered = new Label();
            nudTendered = new NumericUpDown();
            lblCashInfo = new Label();
            pnlDigital = new Panel();
            lblRefTitle = new Label();
            lblRefCounter = new Label();
            txtRefNo = new TextBox();
            btnBack = new Button();
            btnConfirm = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlCash.SuspendLayout();
            pnlDigital.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudApplied).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTendered).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 42, 56);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(620, 68);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
            lblHeaderTitle.Text = "Reservation Billing — 50% Deposit or Full Payment";

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
            lblHeaderSub.Location = new System.Drawing.Point(18, 38);

            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(pnlSummary);
            pnlBody.Controls.Add(btn50);
            pnlBody.Controls.Add(btnFull);
            pnlBody.Controls.Add(lblMethod);
            pnlBody.Controls.Add(cmbMethod);
            pnlBody.Controls.Add(lblApplied);
            pnlBody.Controls.Add(nudApplied);
            pnlBody.Controls.Add(pnlCash);
            pnlBody.Controls.Add(pnlDigital);
            pnlBody.Controls.Add(btnBack);
            pnlBody.Controls.Add(btnConfirm);
            pnlBody.Dock = DockStyle.Fill;

            pnlSummary.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Location = new System.Drawing.Point(20, 14);
            pnlSummary.Padding = new Padding(12);
            pnlSummary.Size = new System.Drawing.Size(580, 104);

            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblSummary.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);

            btn50.BackColor = System.Drawing.Color.DarkOrange;
            btn50.FlatAppearance.BorderSize = 0;
            btn50.FlatStyle = FlatStyle.Flat;
            btn50.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btn50.ForeColor = System.Drawing.Color.White;
            btn50.Location = new System.Drawing.Point(20, 130);
            btn50.Size = new System.Drawing.Size(282, 42);
            btn50.UseVisualStyleBackColor = false;

            btnFull.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnFull.FlatAppearance.BorderSize = 0;
            btnFull.FlatStyle = FlatStyle.Flat;
            btnFull.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnFull.ForeColor = System.Drawing.Color.White;
            btnFull.Location = new System.Drawing.Point(318, 130);
            btnFull.Size = new System.Drawing.Size(282, 42);
            btnFull.UseVisualStyleBackColor = false;

            lblMethod.AutoSize = true;
            lblMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblMethod.Location = new System.Drawing.Point(20, 184);
            lblMethod.Text = "Payment Method";

            cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethod.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            cmbMethod.Items.AddRange(new object[] { "Cash", "GCash / E-Wallet", "Credit / Debit Card" });
            cmbMethod.Location = new System.Drawing.Point(20, 208);
            cmbMethod.Size = new System.Drawing.Size(282, 29);

            lblApplied.AutoSize = true;
            lblApplied.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblApplied.Location = new System.Drawing.Point(318, 184);
            lblApplied.Text = "Amount to Apply (Min 50%)";

            nudApplied.DecimalPlaces = 2;
            nudApplied.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            nudApplied.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudApplied.Location = new System.Drawing.Point(318, 208);
            nudApplied.Size = new System.Drawing.Size(282, 29);

            pnlCash.Controls.Add(lblTendered);
            pnlCash.Controls.Add(nudTendered);
            pnlCash.Controls.Add(lblCashInfo);
            pnlCash.Location = new System.Drawing.Point(20, 252);
            pnlCash.Size = new System.Drawing.Size(580, 108);

            lblTendered.AutoSize = true;
            lblTendered.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTendered.Location = new System.Drawing.Point(0, 4);
            lblTendered.Text = "Cash Tendered (₱)";

            nudTendered.DecimalPlaces = 2;
            nudTendered.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            nudTendered.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTendered.Location = new System.Drawing.Point(0, 28);
            nudTendered.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudTendered.Size = new System.Drawing.Size(282, 29);

            lblCashInfo.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            lblCashInfo.BorderStyle = BorderStyle.FixedSingle;
            lblCashInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblCashInfo.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            lblCashInfo.Location = new System.Drawing.Point(298, 18);
            lblCashInfo.Padding = new Padding(8);
            lblCashInfo.Size = new System.Drawing.Size(282, 70);

            pnlDigital.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            pnlDigital.BorderStyle = BorderStyle.FixedSingle;
            pnlDigital.Controls.Add(lblRefTitle);
            pnlDigital.Controls.Add(lblRefCounter);
            pnlDigital.Controls.Add(txtRefNo);
            pnlDigital.Location = new System.Drawing.Point(20, 252);
            pnlDigital.Padding = new Padding(12);
            pnlDigital.Size = new System.Drawing.Size(580, 108);
            pnlDigital.Visible = false;

            lblRefTitle.AutoSize = true;
            lblRefTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblRefTitle.Location = new System.Drawing.Point(12, 10);
            lblRefTitle.Text = "16-Digit Reference Number (Required)";

            lblRefCounter.AutoSize = true;
            lblRefCounter.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblRefCounter.ForeColor = System.Drawing.Color.DarkOrange;
            lblRefCounter.Location = new System.Drawing.Point(452, 10);
            lblRefCounter.Text = "0 / 16 digits";

            txtRefNo.Font = new System.Drawing.Font("Consolas", 13.5F, System.Drawing.FontStyle.Bold);
            txtRefNo.Location = new System.Drawing.Point(12, 38);
            txtRefNo.MaxLength = 16;
            txtRefNo.PlaceholderText = "Enter exact 16-digit E-Wallet / Card reference number...";
            txtRefNo.Size = new System.Drawing.Size(554, 29);

            btnBack.BackColor = System.Drawing.Color.Gainsboro;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnBack.Location = new System.Drawing.Point(180, 382);
            btnBack.Size = new System.Drawing.Size(116, 44);
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = false;

            btnConfirm.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnConfirm.ForeColor = System.Drawing.Color.White;
            btnConfirm.Location = new System.Drawing.Point(308, 382);
            btnConfirm.Size = new System.Drawing.Size(292, 44);
            btnConfirm.Text = "Confirm Payment && Print Receipt";
            btnConfirm.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(620, 514);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookingDepositDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reservation Billing — 50% Deposit or Full Payment";

            pnlHeader.ResumeLayout(true);
            pnlBody.ResumeLayout(true);
            pnlSummary.ResumeLayout(true);
            pnlCash.ResumeLayout(true);
            pnlDigital.ResumeLayout(true);
            ((System.ComponentModel.ISupportInitialize)nudApplied).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTendered).EndInit();
            ResumeLayout(true);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Panel pnlSummary = null!;
        private Label lblSummary = null!;
        private Button btn50 = null!;
        private Button btnFull = null!;
        private Label lblMethod = null!;
        private ComboBox cmbMethod = null!;
        private Label lblApplied = null!;
        private NumericUpDown nudApplied = null!;
        private Panel pnlCash = null!;
        private Label lblTendered = null!;
        private NumericUpDown nudTendered = null!;
        private Label lblCashInfo = null!;
        private Panel pnlDigital = null!;
        private Label lblRefTitle = null!;
        private Label lblRefCounter = null!;
        private TextBox txtRefNo = null!;
        private Button btnBack = null!;
        private Button btnConfirm = null!;
    }
}
