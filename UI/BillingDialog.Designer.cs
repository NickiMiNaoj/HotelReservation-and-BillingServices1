namespace UI
{
    partial class BillingDialog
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
            lblMethod = new Label();
            cmbMethod = new ComboBox();
            pnlCash = new Panel();
            lblTendered = new Label();
            nudTendered = new NumericUpDown();
            lblChange = new Label();
            pnlDigital = new Panel();
            lblRefTitle = new Label();
            lblRefCounter = new Label();
            txtRefNo = new TextBox();
            lblCleared = new Label();
            btnClose = new Button();
            btnSubmit = new Button();

            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlCash.SuspendLayout();
            pnlDigital.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTendered).BeginInit();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(30, 42, 56);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(494, 54);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(14, 8);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(191, 219, 254);
            lblHeaderSub.Location = new System.Drawing.Point(14, 30);

            pnlBody.BackColor = System.Drawing.Color.White;
            pnlBody.Controls.Add(pnlSummary);
            pnlBody.Controls.Add(lblMethod);
            pnlBody.Controls.Add(cmbMethod);
            pnlBody.Controls.Add(pnlCash);
            pnlBody.Controls.Add(pnlDigital);
            pnlBody.Controls.Add(lblCleared);
            pnlBody.Controls.Add(btnClose);
            pnlBody.Controls.Add(btnSubmit);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Padding = new Padding(16);

            pnlSummary.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblSummary);
            pnlSummary.Location = new System.Drawing.Point(16, 12);
            pnlSummary.Padding = new Padding(10);
            pnlSummary.Size = new System.Drawing.Size(460, 148);

            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);

            lblMethod.AutoSize = true;
            lblMethod.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblMethod.Location = new System.Drawing.Point(16, 172);
            lblMethod.Text = "Payment Method";

            cmbMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            cmbMethod.Items.AddRange(new object[] { "Cash", "GCash / E-Wallet", "Credit / Debit Card" });
            cmbMethod.Location = new System.Drawing.Point(16, 190);
            cmbMethod.Size = new System.Drawing.Size(460, 23);

            pnlCash.Controls.Add(lblTendered);
            pnlCash.Controls.Add(nudTendered);
            pnlCash.Controls.Add(lblChange);
            pnlCash.Location = new System.Drawing.Point(16, 224);
            pnlCash.Size = new System.Drawing.Size(460, 92);

            lblTendered.AutoSize = true;
            lblTendered.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblTendered.Location = new System.Drawing.Point(0, 2);
            lblTendered.Text = "Cash Tendered (₱)";

            nudTendered.DecimalPlaces = 2;
            nudTendered.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            nudTendered.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudTendered.Location = new System.Drawing.Point(0, 20);
            nudTendered.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudTendered.Size = new System.Drawing.Size(220, 24);

            lblChange.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            lblChange.BorderStyle = BorderStyle.FixedSingle;
            lblChange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblChange.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            lblChange.Location = new System.Drawing.Point(234, 16);
            lblChange.Padding = new Padding(6);
            lblChange.Size = new System.Drawing.Size(226, 40);

            pnlDigital.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            pnlDigital.BorderStyle = BorderStyle.FixedSingle;
            pnlDigital.Controls.Add(lblRefTitle);
            pnlDigital.Controls.Add(lblRefCounter);
            pnlDigital.Controls.Add(txtRefNo);
            pnlDigital.Location = new System.Drawing.Point(16, 224);
            pnlDigital.Padding = new Padding(10);
            pnlDigital.Size = new System.Drawing.Size(460, 92);
            pnlDigital.Visible = false;

            lblRefTitle.AutoSize = true;
            lblRefTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblRefTitle.Location = new System.Drawing.Point(10, 8);
            lblRefTitle.Text = "16-Digit Reference Number (Required)";

            lblRefCounter.AutoSize = true;
            lblRefCounter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblRefCounter.ForeColor = System.Drawing.Color.DarkOrange;
            lblRefCounter.Location = new System.Drawing.Point(360, 8);
            lblRefCounter.Text = "0 / 16 digits";

            txtRefNo.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            txtRefNo.Location = new System.Drawing.Point(10, 30);
            txtRefNo.MaxLength = 16;
            txtRefNo.PlaceholderText = "Enter exact 16-digit E-Wallet / Card reference number...";
            txtRefNo.Size = new System.Drawing.Size(438, 25);

            lblCleared.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            lblCleared.BorderStyle = BorderStyle.FixedSingle;
            lblCleared.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblCleared.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            lblCleared.Location = new System.Drawing.Point(16, 192);
            lblCleared.Size = new System.Drawing.Size(460, 42);
            lblCleared.Text = "✓ Invoice is CLEARED (₱0.00 Balance Due)";
            lblCleared.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblCleared.Visible = false;

            btnClose.BackColor = System.Drawing.Color.Gainsboro;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnClose.Location = new System.Drawing.Point(150, 355);
            btnClose.Size = new System.Drawing.Size(86, 34);
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;

            btnSubmit.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnSubmit.ForeColor = System.Drawing.Color.White;
            btnSubmit.Location = new System.Drawing.Point(244, 355);
            btnSubmit.Size = new System.Drawing.Size(232, 34);
            btnSubmit.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(494, 461);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BillingDialog";
            StartPosition = FormStartPosition.CenterParent;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlSummary.ResumeLayout(false);
            pnlCash.ResumeLayout(false);
            pnlCash.PerformLayout();
            pnlDigital.ResumeLayout(false);
            pnlDigital.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTendered).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Panel pnlSummary = null!;
        private Label lblSummary = null!;
        private Label lblMethod = null!;
        private ComboBox cmbMethod = null!;
        private Panel pnlCash = null!;
        private Label lblTendered = null!;
        private NumericUpDown nudTendered = null!;
        private Label lblChange = null!;
        private Panel pnlDigital = null!;
        private Label lblRefTitle = null!;
        private Label lblRefCounter = null!;
        private TextBox txtRefNo = null!;
        private Label lblCleared = null!;
        private Button btnClose = null!;
        private Button btnSubmit = null!;
    }
}
