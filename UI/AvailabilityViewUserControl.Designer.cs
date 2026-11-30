namespace UI
{
    partial class AvailabilityViewUserControl
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlFilterBar = new Panel();
            lblCi = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCo = new Label();
            dtpCheckOut = new DateTimePicker();
            lblType = new Label();
            cmbType = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            btnPrimaryAction = new Button();
            lblSummary = new Label();
            flpCards = new FlowLayoutPanel();

            pnlFilterBar.SuspendLayout();
            SuspendLayout();

            pnlFilterBar.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlFilterBar.Controls.Add(lblCi);
            pnlFilterBar.Controls.Add(dtpCheckIn);
            pnlFilterBar.Controls.Add(lblCo);
            pnlFilterBar.Controls.Add(dtpCheckOut);
            pnlFilterBar.Controls.Add(lblType);
            pnlFilterBar.Controls.Add(cmbType);
            pnlFilterBar.Controls.Add(lblStatus);
            pnlFilterBar.Controls.Add(cmbStatus);
            pnlFilterBar.Controls.Add(btnPrimaryAction);
            pnlFilterBar.Controls.Add(lblSummary);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Height = 120;
            pnlFilterBar.Padding = new Padding(16, 10, 16, 10);

            lblCi.AutoSize = true;
            lblCi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblCi.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblCi.Location = new System.Drawing.Point(16, 10);
            lblCi.Text = "CHECK-IN DATE";

            dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new System.Drawing.Point(16, 32);
            dtpCheckIn.Width = 148;

            lblCo.AutoSize = true;
            lblCo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblCo.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblCo.Location = new System.Drawing.Point(176, 10);
            lblCo.Text = "CHECK-OUT DATE";

            dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new System.Drawing.Point(176, 32);
            dtpCheckOut.Width = 148;

            lblType.AutoSize = true;
            lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblType.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblType.Location = new System.Drawing.Point(336, 10);
            lblType.Text = "ROOM TYPE";

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            cmbType.Items.AddRange(new object[] { "All Types", "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cmbType.Location = new System.Drawing.Point(336, 32);
            cmbType.Width = 170;

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblStatus.Location = new System.Drawing.Point(518, 10);
            lblStatus.Text = "ROOM STATUS";

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            cmbStatus.Items.AddRange(new object[] { "Available", "All Statuses", "Booked", "Occupied", "Needs Housekeeping", "Under Maintenance" });
            cmbStatus.Location = new System.Drawing.Point(518, 32);
            cmbStatus.Width = 180;

            btnPrimaryAction.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrimaryAction.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnPrimaryAction.FlatAppearance.BorderSize = 0;
            btnPrimaryAction.FlatStyle = FlatStyle.Flat;
            btnPrimaryAction.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnPrimaryAction.ForeColor = System.Drawing.Color.White;
            btnPrimaryAction.Location = new System.Drawing.Point(716, 26);
            btnPrimaryAction.Size = new System.Drawing.Size(228, 40);
            btnPrimaryAction.UseVisualStyleBackColor = false;

            lblSummary.AutoSize = false;
            lblSummary.AutoEllipsis = true;
            lblSummary.Dock = DockStyle.Bottom;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblSummary.ForeColor = System.Drawing.Color.White;
            lblSummary.Height = 26;

            flpCards.AutoScroll = true;
            flpCards.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            flpCards.Dock = DockStyle.Fill;
            flpCards.Padding = new Padding(0, 12, 0, 12);

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(flpCards);
            Controls.Add(pnlFilterBar);
            Name = "AvailabilityViewUserControl";
            Padding = new Padding(16);
            Size = new System.Drawing.Size(960, 640);

            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlFilterBar = null!;
        private Label lblCi = null!;
        private DateTimePicker dtpCheckIn = null!;
        private Label lblCo = null!;
        private DateTimePicker dtpCheckOut = null!;
        private Label lblType = null!;
        private ComboBox cmbType = null!;
        private Label lblStatus = null!;
        private ComboBox cmbStatus = null!;
        private Button btnPrimaryAction = null!;
        private Label lblSummary = null!;
        private FlowLayoutPanel flpCards = null!;
    }
}
