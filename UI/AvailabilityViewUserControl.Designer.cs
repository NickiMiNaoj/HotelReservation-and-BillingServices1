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
            pnlFilterTop = new Panel();
            pnlFilterInputs = new Panel();
            lblCi = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCo = new Label();
            dtpCheckOut = new DateTimePicker();
            lblType = new Label();
            cmbType = new ComboBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            pnlFilterAction = new Panel();
            btnPrimaryAction = new Button();
            lblSummary = new Label();
            flpCards = new FlowLayoutPanel();

            pnlFilterBar.SuspendLayout();
            pnlFilterTop.SuspendLayout();
            pnlFilterInputs.SuspendLayout();
            pnlFilterAction.SuspendLayout();
            SuspendLayout();

            // pnlFilterBar
            pnlFilterBar.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlFilterBar.Controls.Add(pnlFilterTop);
            pnlFilterBar.Controls.Add(lblSummary);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Padding = new Padding(18, 12, 18, 10);
            pnlFilterBar.Size = new System.Drawing.Size(1572, 136);

            // pnlFilterTop
            pnlFilterTop.Controls.Add(pnlFilterInputs);
            pnlFilterTop.Controls.Add(pnlFilterAction);
            pnlFilterTop.Dock = DockStyle.Fill;

            // pnlFilterInputs
            pnlFilterInputs.Controls.Add(lblCi);
            pnlFilterInputs.Controls.Add(dtpCheckIn);
            pnlFilterInputs.Controls.Add(lblCo);
            pnlFilterInputs.Controls.Add(dtpCheckOut);
            pnlFilterInputs.Controls.Add(lblType);
            pnlFilterInputs.Controls.Add(cmbType);
            pnlFilterInputs.Controls.Add(lblStatus);
            pnlFilterInputs.Controls.Add(cmbStatus);
            pnlFilterInputs.Dock = DockStyle.Fill;

            lblCi.AutoSize = true;
            lblCi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCi.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblCi.Location = new System.Drawing.Point(0, 4);
            lblCi.Text = "CHECK-IN DATE";

            dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            dtpCheckIn.Format = DateTimePickerFormat.Short;
            dtpCheckIn.Location = new System.Drawing.Point(0, 28);
            dtpCheckIn.Width = 165;

            lblCo.AutoSize = true;
            lblCo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCo.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblCo.Location = new System.Drawing.Point(180, 4);
            lblCo.Text = "CHECK-OUT DATE";

            dtpCheckOut.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            dtpCheckOut.Format = DateTimePickerFormat.Short;
            dtpCheckOut.Location = new System.Drawing.Point(180, 28);
            dtpCheckOut.Width = 165;

            lblType.AutoSize = true;
            lblType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblType.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblType.Location = new System.Drawing.Point(360, 4);
            lblType.Text = "ROOM TYPE";

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            cmbType.Items.AddRange(new object[] { "All Types", "Standard", "Deluxe", "Junior Suite", "Executive Suite", "Presidential Suite" });
            cmbType.Location = new System.Drawing.Point(360, 28);
            cmbType.Width = 195;

            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            lblStatus.Location = new System.Drawing.Point(570, 4);
            lblStatus.Text = "ROOM STATUS";

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            cmbStatus.Items.AddRange(new object[] { "Available", "All Statuses", "Booked", "Occupied", "Needs Housekeeping", "Under Maintenance" });
            cmbStatus.Location = new System.Drawing.Point(570, 28);
            cmbStatus.Width = 210;

            // pnlFilterAction (Dock = Right so button NEVER goes off-screen)
            pnlFilterAction.Controls.Add(btnPrimaryAction);
            pnlFilterAction.Dock = DockStyle.Right;
            pnlFilterAction.Padding = new Padding(12, 14, 0, 14);
            pnlFilterAction.Width = 280;

            btnPrimaryAction.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnPrimaryAction.Dock = DockStyle.Fill;
            btnPrimaryAction.FlatAppearance.BorderSize = 0;
            btnPrimaryAction.FlatStyle = FlatStyle.Flat;
            btnPrimaryAction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnPrimaryAction.ForeColor = System.Drawing.Color.White;
            btnPrimaryAction.UseVisualStyleBackColor = false;

            // lblSummary
            lblSummary.AutoSize = false;
            lblSummary.AutoEllipsis = true;
            lblSummary.Dock = DockStyle.Bottom;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblSummary.ForeColor = System.Drawing.Color.White;
            lblSummary.Height = 30;

            // flpCards
            flpCards.AutoScroll = true;
            flpCards.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            flpCards.Dock = DockStyle.Fill;
            flpCards.Padding = new Padding(0, 14, 0, 14);

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(flpCards);
            Controls.Add(pnlFilterBar);
            Name = "AvailabilityViewUserControl";
            Padding = new Padding(16);
            MaximumSize = new System.Drawing.Size(1604, 959);
            MinimumSize = new System.Drawing.Size(1604, 959);
            Size = new System.Drawing.Size(1604, 959);

            pnlFilterBar.ResumeLayout(true);
            pnlFilterTop.ResumeLayout(true);
            pnlFilterInputs.ResumeLayout(true);
            pnlFilterAction.ResumeLayout(true);
            ResumeLayout(true);
        }

        private Panel pnlFilterBar = null!;
        private Panel pnlFilterTop = null!;
        private Panel pnlFilterInputs = null!;
        private Label lblCi = null!;
        private DateTimePicker dtpCheckIn = null!;
        private Label lblCo = null!;
        private DateTimePicker dtpCheckOut = null!;
        private Label lblType = null!;
        private ComboBox cmbType = null!;
        private Label lblStatus = null!;
        private ComboBox cmbStatus = null!;
        private Panel pnlFilterAction = null!;
        private Button btnPrimaryAction = null!;
        private Label lblSummary = null!;
        private FlowLayoutPanel flpCards = null!;
    }
}
