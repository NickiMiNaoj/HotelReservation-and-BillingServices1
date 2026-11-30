namespace UI
{
    partial class CheckInUserControl
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layoutMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            pnlLeftHdr = new Panel();
            lblLeftTitle = new Label();
            lblLeftSub = new Label();
            dgv = new DataGridView();
            pnlRight = new Panel();
            lblRightTitle = new Label();
            pnlInfoBox = new Panel();
            lblDetails = new Label();
            btnOpenBilling = new Button();
            chkIdVerified = new CheckBox();
            chkKeyIssued = new CheckBox();
            lblKey = new Label();
            txtKeyCardNo = new TextBox();
            btnConfirmCheckIn = new Button();

            layoutMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlLeftHdr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlRight.SuspendLayout();
            pnlInfoBox.SuspendLayout();
            SuspendLayout();

            layoutMain.BackColor = System.Drawing.Color.Transparent;
            layoutMain.ColumnCount = 2;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            layoutMain.Controls.Add(pnlLeft, 0, 0);
            layoutMain.Controls.Add(pnlRight, 1, 0);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.RowCount = 1;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlLeft.BackColor = System.Drawing.Color.White;
            pnlLeft.Controls.Add(dgv);
            pnlLeft.Controls.Add(pnlLeftHdr);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Margin = new Padding(0, 0, 10, 0);
            pnlLeft.Padding = new Padding(12);

            pnlLeftHdr.BackColor = System.Drawing.Color.White;
            pnlLeftHdr.Controls.Add(lblLeftTitle);
            pnlLeftHdr.Controls.Add(lblLeftSub);
            pnlLeftHdr.Dock = DockStyle.Top;
            pnlLeftHdr.Height = 46;

            lblLeftTitle.AutoSize = true;
            lblLeftTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblLeftTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblLeftTitle.Location = new System.Drawing.Point(0, 0);
            lblLeftTitle.Text = "Reserved Arrivals";

            lblLeftSub.AutoSize = false;
            lblLeftSub.AutoEllipsis = true;
            lblLeftSub.Dock = DockStyle.Bottom;
            lblLeftSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblLeftSub.ForeColor = System.Drawing.Color.DimGray;
            lblLeftSub.Height = 22;
            lblLeftSub.Text = "Walk-ins (today) allowed; future arrivals blocked until scheduled check-in date";

            dgv.Dock = DockStyle.Fill;

            pnlRight.BackColor = System.Drawing.Color.White;
            pnlRight.Controls.Add(lblRightTitle);
            pnlRight.Controls.Add(pnlInfoBox);
            pnlRight.Controls.Add(btnOpenBilling);
            pnlRight.Controls.Add(chkIdVerified);
            pnlRight.Controls.Add(chkKeyIssued);
            pnlRight.Controls.Add(lblKey);
            pnlRight.Controls.Add(txtKeyCardNo);
            pnlRight.Controls.Add(btnConfirmCheckIn);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Padding = new Padding(16);

            lblRightTitle.AutoSize = true;
            lblRightTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblRightTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblRightTitle.Location = new System.Drawing.Point(16, 14);
            lblRightTitle.Text = "Check-In & Billing Verification";

            pnlInfoBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlInfoBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlInfoBox.BorderStyle = BorderStyle.FixedSingle;
            pnlInfoBox.Controls.Add(lblDetails);
            pnlInfoBox.Location = new System.Drawing.Point(16, 48);
            pnlInfoBox.Padding = new Padding(10);
            pnlInfoBox.Size = new System.Drawing.Size(344, 140);

            lblDetails.Dock = DockStyle.Fill;
            lblDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblDetails.Text = "Select a reservation from the left list.";

            btnOpenBilling.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnOpenBilling.Enabled = false;
            btnOpenBilling.FlatAppearance.BorderSize = 0;
            btnOpenBilling.FlatStyle = FlatStyle.Flat;
            btnOpenBilling.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnOpenBilling.ForeColor = System.Drawing.Color.White;
            btnOpenBilling.Location = new System.Drawing.Point(16, 198);
            btnOpenBilling.Size = new System.Drawing.Size(185, 36);
            btnOpenBilling.Text = "Open Billing Dialog";
            btnOpenBilling.UseVisualStyleBackColor = false;

            chkIdVerified.AutoSize = true;
            chkIdVerified.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            chkIdVerified.Location = new System.Drawing.Point(16, 246);
            chkIdVerified.Text = "Government ID Verified";

            chkKeyIssued.AutoSize = true;
            chkKeyIssued.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            chkKeyIssued.Location = new System.Drawing.Point(16, 278);
            chkKeyIssued.Text = "Room Key Card Encoded & Issued";

            lblKey.AutoSize = true;
            lblKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblKey.ForeColor = System.Drawing.Color.DimGray;
            lblKey.Location = new System.Drawing.Point(16, 316);
            lblKey.Text = "Key Card Number (Required)";

            txtKeyCardNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyCardNo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            txtKeyCardNo.Location = new System.Drawing.Point(16, 338);
            txtKeyCardNo.PlaceholderText = "e.g. KC-204";
            txtKeyCardNo.Width = 344;

            btnConfirmCheckIn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnConfirmCheckIn.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnConfirmCheckIn.Enabled = false;
            btnConfirmCheckIn.FlatAppearance.BorderSize = 0;
            btnConfirmCheckIn.FlatStyle = FlatStyle.Flat;
            btnConfirmCheckIn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnConfirmCheckIn.ForeColor = System.Drawing.Color.White;
            btnConfirmCheckIn.Location = new System.Drawing.Point(16, 388);
            btnConfirmCheckIn.Size = new System.Drawing.Size(344, 44);
            btnConfirmCheckIn.Text = "Confirm Check-In (Set Room Occupied)";
            btnConfirmCheckIn.UseVisualStyleBackColor = false;
            btnConfirmCheckIn.Click += btnConfirmCheckIn_Click;

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(layoutMain);
            Name = "CheckInUserControl";
            Size = new System.Drawing.Size(920, 540);

            layoutMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeftHdr.ResumeLayout(false);
            pnlLeftHdr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlInfoBox.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutMain = null!;
        private Panel pnlLeft = null!;
        private Panel pnlLeftHdr = null!;
        private Label lblLeftTitle = null!;
        private Label lblLeftSub = null!;
        private DataGridView dgv = null!;
        private Panel pnlRight = null!;
        private Label lblRightTitle = null!;
        private Panel pnlInfoBox = null!;
        private Label lblDetails = null!;
        private Button btnOpenBilling = null!;
        private CheckBox chkIdVerified = null!;
        private CheckBox chkKeyIssued = null!;
        private Label lblKey = null!;
        private TextBox txtKeyCardNo = null!;
        private Button btnConfirmCheckIn = null!;
    }
}
