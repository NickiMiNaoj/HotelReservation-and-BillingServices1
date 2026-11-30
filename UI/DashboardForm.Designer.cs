namespace UI
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTopBar = new Panel();
            lblHeader = new Label();
            lblSub = new Label();
            btnRefresh = new Button();
            kpiHost = new TableLayoutPanel();
            subRow = new TableLayoutPanel();
            pnlArrivalsCard = new Panel();
            lblArrivalsTitle = new Label();
            lblArrivalsVal = new Label();
            lblArrivalsBadge = new Label();
            pnlDeparturesCard = new Panel();
            lblDeparturesTitle = new Label();
            lblDeparturesVal = new Label();
            lblDeparturesBadge = new Label();
            pnlGridContainer = new Panel();
            pnlGridHeader = new Panel();
            lblRecent = new Label();
            lnkViewAll = new LinkLabel();
            dgvRecent = new DataGridView();

            pnlTopBar.SuspendLayout();
            subRow.SuspendLayout();
            pnlArrivalsCard.SuspendLayout();
            pnlDeparturesCard.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            pnlGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            SuspendLayout();

            pnlTopBar.BackColor = System.Drawing.Color.Transparent;
            pnlTopBar.Controls.Add(lblHeader);
            pnlTopBar.Controls.Add(lblSub);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Size = new System.Drawing.Size(1568, 68);

            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblHeader.Location = new System.Drawing.Point(0, 0);
            lblHeader.Text = "Executive Hotel Operations Dashboard";

            lblSub.AutoSize = true;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblSub.ForeColor = System.Drawing.Color.DimGray;
            lblSub.Location = new System.Drawing.Point(2, 36);
            lblSub.Text = "Live real-time overview across rooms, reservations, and revenue";

            btnRefresh.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            btnRefresh.ForeColor = System.Drawing.Color.White;
            btnRefresh.Size = new System.Drawing.Size(220, 44);
            btnRefresh.Text = "↻ Refresh Live Stats";
            btnRefresh.UseVisualStyleBackColor = false;

            kpiHost.BackColor = System.Drawing.Color.Transparent;
            kpiHost.ColumnCount = 4;
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.Dock = DockStyle.Top;
            kpiHost.Height = 110;
            kpiHost.Padding = new Padding(0, 6, 0, 8);
            kpiHost.RowCount = 1;

            subRow.BackColor = System.Drawing.Color.Transparent;
            subRow.ColumnCount = 2;
            subRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRow.Controls.Add(pnlArrivalsCard, 0, 0);
            subRow.Controls.Add(pnlDeparturesCard, 1, 0);
            subRow.Dock = DockStyle.Top;
            subRow.Height = 82;
            subRow.Padding = new Padding(0, 0, 0, 10);
            subRow.RowCount = 1;

            pnlArrivalsCard.BackColor = System.Drawing.Color.White;
            pnlArrivalsCard.Controls.Add(lblArrivalsBadge);
            pnlArrivalsCard.Controls.Add(lblArrivalsVal);
            pnlArrivalsCard.Controls.Add(lblArrivalsTitle);
            pnlArrivalsCard.Dock = DockStyle.Fill;
            pnlArrivalsCard.Margin = new Padding(4);
            pnlArrivalsCard.Padding = new Padding(14, 10, 14, 10);

            lblArrivalsTitle.Dock = DockStyle.Top;
            lblArrivalsTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblArrivalsTitle.ForeColor = System.Drawing.Color.Gray;
            lblArrivalsTitle.Height = 18;
            lblArrivalsTitle.Text = "TODAY'S EXPECTED CHECK-INS";

            lblArrivalsVal.Dock = DockStyle.Fill;
            lblArrivalsVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblArrivalsVal.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lblArrivalsVal.Text = "0";

            lblArrivalsBadge.Dock = DockStyle.Right;
            lblArrivalsBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblArrivalsBadge.ForeColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lblArrivalsBadge.Text = "Arrivals";
            lblArrivalsBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblArrivalsBadge.Width = 85;

            pnlDeparturesCard.BackColor = System.Drawing.Color.White;
            pnlDeparturesCard.Controls.Add(lblDeparturesBadge);
            pnlDeparturesCard.Controls.Add(lblDeparturesVal);
            pnlDeparturesCard.Controls.Add(lblDeparturesTitle);
            pnlDeparturesCard.Dock = DockStyle.Fill;
            pnlDeparturesCard.Margin = new Padding(4);
            pnlDeparturesCard.Padding = new Padding(14, 10, 14, 10);

            lblDeparturesTitle.Dock = DockStyle.Top;
            lblDeparturesTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDeparturesTitle.ForeColor = System.Drawing.Color.Gray;
            lblDeparturesTitle.Height = 18;
            lblDeparturesTitle.Text = "TODAY'S EXPECTED CHECK-OUTS";

            lblDeparturesVal.Dock = DockStyle.Fill;
            lblDeparturesVal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblDeparturesVal.ForeColor = System.Drawing.Color.DarkOrange;
            lblDeparturesVal.Text = "0";

            lblDeparturesBadge.Dock = DockStyle.Right;
            lblDeparturesBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblDeparturesBadge.ForeColor = System.Drawing.Color.DarkOrange;
            lblDeparturesBadge.Text = "Departures";
            lblDeparturesBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblDeparturesBadge.Width = 85;

            pnlGridContainer.BackColor = System.Drawing.Color.White;
            pnlGridContainer.Controls.Add(dgvRecent);
            pnlGridContainer.Controls.Add(pnlGridHeader);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Padding = new Padding(12);

            pnlGridHeader.BackColor = System.Drawing.Color.White;
            pnlGridHeader.Controls.Add(lblRecent);
            pnlGridHeader.Controls.Add(lnkViewAll);
            pnlGridHeader.Dock = DockStyle.Top;
            pnlGridHeader.Size = new System.Drawing.Size(1544, 44);

            lblRecent.AutoSize = true;
            lblRecent.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblRecent.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblRecent.Location = new System.Drawing.Point(0, 8);
            lblRecent.Text = "Recent Reservations Activity";

            lnkViewAll.AutoSize = true;
            lnkViewAll.Dock = DockStyle.Right;
            lnkViewAll.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lnkViewAll.LinkColor = System.Drawing.Color.FromArgb(70, 130, 180);
            lnkViewAll.Padding = new Padding(0, 10, 4, 0);
            lnkViewAll.Text = "View All Reservations →";

            dgvRecent.Dock = DockStyle.Fill;

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            ClientSize = new System.Drawing.Size(1604, 959);
            MaximumSize = new System.Drawing.Size(1604, 959);
            MinimumSize = new System.Drawing.Size(1604, 959);
            Size = new System.Drawing.Size(1604, 959);
            Controls.Add(pnlGridContainer);
            Controls.Add(subRow);
            Controls.Add(kpiHost);
            Controls.Add(pnlTopBar);
            Name = "DashboardForm";
            Padding = new Padding(18);
            Text = "Dashboard";

            pnlTopBar.ResumeLayout(true);
            subRow.ResumeLayout(true);
            pnlArrivalsCard.ResumeLayout(true);
            pnlDeparturesCard.ResumeLayout(true);
            pnlGridContainer.ResumeLayout(true);
            pnlGridHeader.ResumeLayout(true);
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            ResumeLayout(true);
        }

        private Panel pnlTopBar = null!;
        private Label lblHeader = null!;
        private Label lblSub = null!;
        private Button btnRefresh = null!;
        private TableLayoutPanel kpiHost = null!;
        private TableLayoutPanel subRow = null!;
        private Panel pnlArrivalsCard = null!;
        private Label lblArrivalsTitle = null!;
        private Label lblArrivalsVal = null!;
        private Label lblArrivalsBadge = null!;
        private Panel pnlDeparturesCard = null!;
        private Label lblDeparturesTitle = null!;
        private Label lblDeparturesVal = null!;
        private Label lblDeparturesBadge = null!;
        private Panel pnlGridContainer = null!;
        private Panel pnlGridHeader = null!;
        private Label lblRecent = null!;
        private LinkLabel lnkViewAll = null!;
        private DataGridView dgvRecent = null!;
    }
}
