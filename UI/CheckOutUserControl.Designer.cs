namespace UI
{
    partial class CheckOutUserControl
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
            pnlSummaryBox = new Panel();
            lblSummary = new Label();
            pnlStepsBox = new Panel();
            lblSteps = new Label();
            btnStep1AddOns = new Button();
            btnStep2Billing = new Button();
            btnFinalize = new Button();

            layoutMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlLeftHdr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlRight.SuspendLayout();
            pnlSummaryBox.SuspendLayout();
            pnlStepsBox.SuspendLayout();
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
            lblLeftTitle.Text = "Active Occupied Stays";

            lblLeftSub.AutoSize = false;
            lblLeftSub.AutoEllipsis = true;
            lblLeftSub.Dock = DockStyle.Bottom;
            lblLeftSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblLeftSub.ForeColor = System.Drawing.Color.DimGray;
            lblLeftSub.Height = 22;
            lblLeftSub.Text = "Step 1: Add-Ons (Presets / Overstay / Damage) → Step 2: Billing & Invoice → Finalize Check-Out";

            dgv.Dock = DockStyle.Fill;

            pnlRight.BackColor = System.Drawing.Color.White;
            pnlRight.Controls.Add(lblRightTitle);
            pnlRight.Controls.Add(pnlSummaryBox);
            pnlRight.Controls.Add(pnlStepsBox);
            pnlRight.Controls.Add(btnStep1AddOns);
            pnlRight.Controls.Add(btnStep2Billing);
            pnlRight.Controls.Add(btnFinalize);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Padding = new Padding(16);

            lblRightTitle.AutoSize = true;
            lblRightTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblRightTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblRightTitle.Location = new System.Drawing.Point(16, 14);
            lblRightTitle.Text = "Active Stay Add-Ons & Check-Out";

            pnlSummaryBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSummaryBox.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlSummaryBox.BorderStyle = BorderStyle.FixedSingle;
            pnlSummaryBox.Controls.Add(lblSummary);
            pnlSummaryBox.Location = new System.Drawing.Point(16, 48);
            pnlSummaryBox.Padding = new Padding(10);
            pnlSummaryBox.Size = new System.Drawing.Size(344, 142);

            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSummary.Text = "Select an active stay from the left table.";

            pnlStepsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlStepsBox.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            pnlStepsBox.BorderStyle = BorderStyle.FixedSingle;
            pnlStepsBox.Controls.Add(lblSteps);
            pnlStepsBox.Location = new System.Drawing.Point(16, 200);
            pnlStepsBox.Padding = new Padding(8);
            pnlStepsBox.Size = new System.Drawing.Size(344, 86);

            lblSteps.Dock = DockStyle.Fill;
            lblSteps.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblSteps.ForeColor = System.Drawing.Color.FromArgb(120, 53, 15);

            btnStep1AddOns.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
            btnStep1AddOns.Enabled = false;
            btnStep1AddOns.FlatAppearance.BorderSize = 0;
            btnStep1AddOns.FlatStyle = FlatStyle.Flat;
            btnStep1AddOns.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnStep1AddOns.ForeColor = System.Drawing.Color.White;
            btnStep1AddOns.Location = new System.Drawing.Point(16, 298);
            btnStep1AddOns.Size = new System.Drawing.Size(166, 40);
            btnStep1AddOns.Text = "1. Add-Ons Dialog";
            btnStep1AddOns.UseVisualStyleBackColor = false;

            btnStep2Billing.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnStep2Billing.Enabled = false;
            btnStep2Billing.FlatAppearance.BorderSize = 0;
            btnStep2Billing.FlatStyle = FlatStyle.Flat;
            btnStep2Billing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnStep2Billing.ForeColor = System.Drawing.Color.White;
            btnStep2Billing.Location = new System.Drawing.Point(194, 298);
            btnStep2Billing.Size = new System.Drawing.Size(166, 40);
            btnStep2Billing.Text = "2. Billing & Invoice";
            btnStep2Billing.UseVisualStyleBackColor = false;

            btnFinalize.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnFinalize.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnFinalize.Enabled = false;
            btnFinalize.FlatAppearance.BorderSize = 0;
            btnFinalize.FlatStyle = FlatStyle.Flat;
            btnFinalize.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            btnFinalize.ForeColor = System.Drawing.Color.White;
            btnFinalize.Location = new System.Drawing.Point(16, 350);
            btnFinalize.Size = new System.Drawing.Size(344, 44);
            btnFinalize.Text = "Proceed to Check-Out Billing (Set Cleaning)";
            btnFinalize.UseVisualStyleBackColor = false;

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(layoutMain);
            Name = "CheckOutUserControl";
            Size = new System.Drawing.Size(920, 540);

            layoutMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeftHdr.ResumeLayout(false);
            pnlLeftHdr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlSummaryBox.ResumeLayout(false);
            pnlStepsBox.ResumeLayout(false);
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
        private Panel pnlSummaryBox = null!;
        private Label lblSummary = null!;
        private Panel pnlStepsBox = null!;
        private Label lblSteps = null!;
        private Button btnStep1AddOns = null!;
        private Button btnStep2Billing = null!;
        private Button btnFinalize = null!;
    }
}
