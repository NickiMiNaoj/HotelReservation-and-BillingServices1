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
            lblArrivalsBadge = new Label();
            lblArrivalsVal = new Label();
            lblArrivalsTitle = new Label();
            pnlDeparturesCard = new Panel();
            lblDeparturesBadge = new Label();
            lblDeparturesVal = new Label();
            lblDeparturesTitle = new Label();
            pnlGridContainer = new Panel();
            dgvRecent = new DataGridView();
            pnlGridHeader = new Panel();
            lblRecent = new Label();
            lnkViewAll = new LinkLabel();
            pnlTopBar.SuspendLayout();
            subRow.SuspendLayout();
            pnlArrivalsCard.SuspendLayout();
            pnlDeparturesCard.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            pnlGridHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.Transparent;
            pnlTopBar.Controls.Add(lblHeader);
            pnlTopBar.Controls.Add(lblSub);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(18, 18);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1552, 68);
            pnlTopBar.TabIndex = 3;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(30, 42, 56);
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(455, 32);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Executive Hotel Operations Dashboard";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 11F);
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(2, 36);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(428, 20);
            lblSub.TabIndex = 1;
            lblSub.Text = "Live real-time overview across rooms, reservations, and revenue";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(70, 130, 180);
            btnRefresh.Dock = DockStyle.Right;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1332, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(220, 68);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "↻ Refresh Live Stats";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // kpiHost
            // 
            kpiHost.BackColor = Color.Transparent;
            kpiHost.ColumnCount = 4;
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiHost.Dock = DockStyle.Top;
            kpiHost.Location = new Point(18, 86);
            kpiHost.Name = "kpiHost";
            kpiHost.Padding = new Padding(0, 6, 0, 8);
            kpiHost.RowCount = 1;
            kpiHost.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            kpiHost.Size = new Size(1552, 146);
            kpiHost.TabIndex = 2;
            // 
            // subRow
            // 
            subRow.BackColor = Color.Transparent;
            subRow.ColumnCount = 2;
            subRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            subRow.Controls.Add(pnlArrivalsCard, 0, 0);
            subRow.Controls.Add(pnlDeparturesCard, 1, 0);
            subRow.Dock = DockStyle.Top;
            subRow.Location = new Point(18, 232);
            subRow.Name = "subRow";
            subRow.Padding = new Padding(0, 0, 0, 10);
            subRow.RowCount = 1;
            subRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            subRow.Size = new Size(1552, 82);
            subRow.TabIndex = 1;
            // 
            // pnlArrivalsCard
            // 
            pnlArrivalsCard.BackColor = Color.White;
            pnlArrivalsCard.Controls.Add(lblArrivalsBadge);
            pnlArrivalsCard.Controls.Add(lblArrivalsVal);
            pnlArrivalsCard.Controls.Add(lblArrivalsTitle);
            pnlArrivalsCard.Dock = DockStyle.Fill;
            pnlArrivalsCard.Location = new Point(4, 4);
            pnlArrivalsCard.Margin = new Padding(4);
            pnlArrivalsCard.Name = "pnlArrivalsCard";
            pnlArrivalsCard.Padding = new Padding(14, 10, 14, 10);
            pnlArrivalsCard.Size = new Size(768, 64);
            pnlArrivalsCard.TabIndex = 0;
            // 
            // lblArrivalsBadge
            // 
            lblArrivalsBadge.Dock = DockStyle.Right;
            lblArrivalsBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblArrivalsBadge.ForeColor = Color.FromArgb(70, 130, 180);
            lblArrivalsBadge.Location = new Point(669, 28);
            lblArrivalsBadge.Name = "lblArrivalsBadge";
            lblArrivalsBadge.Size = new Size(85, 26);
            lblArrivalsBadge.TabIndex = 0;
            lblArrivalsBadge.Text = "Arrivals";
            lblArrivalsBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblArrivalsVal
            // 
            lblArrivalsVal.Dock = DockStyle.Fill;
            lblArrivalsVal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblArrivalsVal.ForeColor = Color.FromArgb(70, 130, 180);
            lblArrivalsVal.Location = new Point(14, 28);
            lblArrivalsVal.Name = "lblArrivalsVal";
            lblArrivalsVal.Size = new Size(740, 26);
            lblArrivalsVal.TabIndex = 1;
            lblArrivalsVal.Text = "0";
            // 
            // lblArrivalsTitle
            // 
            lblArrivalsTitle.Dock = DockStyle.Top;
            lblArrivalsTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblArrivalsTitle.ForeColor = Color.Gray;
            lblArrivalsTitle.Location = new Point(14, 10);
            lblArrivalsTitle.Name = "lblArrivalsTitle";
            lblArrivalsTitle.Size = new Size(740, 18);
            lblArrivalsTitle.TabIndex = 2;
            lblArrivalsTitle.Text = "TODAY'S EXPECTED CHECK-INS";
            // 
            // pnlDeparturesCard
            // 
            pnlDeparturesCard.BackColor = Color.White;
            pnlDeparturesCard.Controls.Add(lblDeparturesBadge);
            pnlDeparturesCard.Controls.Add(lblDeparturesVal);
            pnlDeparturesCard.Controls.Add(lblDeparturesTitle);
            pnlDeparturesCard.Dock = DockStyle.Fill;
            pnlDeparturesCard.Location = new Point(780, 4);
            pnlDeparturesCard.Margin = new Padding(4);
            pnlDeparturesCard.Name = "pnlDeparturesCard";
            pnlDeparturesCard.Padding = new Padding(14, 10, 14, 10);
            pnlDeparturesCard.Size = new Size(768, 64);
            pnlDeparturesCard.TabIndex = 1;
            // 
            // lblDeparturesBadge
            // 
            lblDeparturesBadge.Dock = DockStyle.Right;
            lblDeparturesBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDeparturesBadge.ForeColor = Color.DarkOrange;
            lblDeparturesBadge.Location = new Point(669, 28);
            lblDeparturesBadge.Name = "lblDeparturesBadge";
            lblDeparturesBadge.Size = new Size(85, 26);
            lblDeparturesBadge.TabIndex = 0;
            lblDeparturesBadge.Text = "Departures";
            lblDeparturesBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDeparturesVal
            // 
            lblDeparturesVal.Dock = DockStyle.Fill;
            lblDeparturesVal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDeparturesVal.ForeColor = Color.DarkOrange;
            lblDeparturesVal.Location = new Point(14, 28);
            lblDeparturesVal.Name = "lblDeparturesVal";
            lblDeparturesVal.Size = new Size(740, 26);
            lblDeparturesVal.TabIndex = 1;
            lblDeparturesVal.Text = "0";
            // 
            // lblDeparturesTitle
            // 
            lblDeparturesTitle.Dock = DockStyle.Top;
            lblDeparturesTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblDeparturesTitle.ForeColor = Color.Gray;
            lblDeparturesTitle.Location = new Point(14, 10);
            lblDeparturesTitle.Name = "lblDeparturesTitle";
            lblDeparturesTitle.Size = new Size(740, 18);
            lblDeparturesTitle.TabIndex = 2;
            lblDeparturesTitle.Text = "TODAY'S EXPECTED CHECK-OUTS";
            // 
            // pnlGridContainer
            // 
            pnlGridContainer.BackColor = Color.White;
            pnlGridContainer.Controls.Add(dgvRecent);
            pnlGridContainer.Controls.Add(pnlGridHeader);
            pnlGridContainer.Dock = DockStyle.Fill;
            pnlGridContainer.Location = new Point(18, 314);
            pnlGridContainer.Name = "pnlGridContainer";
            pnlGridContainer.Padding = new Padding(12);
            pnlGridContainer.Size = new Size(1552, 588);
            pnlGridContainer.TabIndex = 0;
            // 
            // dgvRecent
            // 
            dgvRecent.Dock = DockStyle.Fill;
            dgvRecent.Location = new Point(12, 56);
            dgvRecent.Name = "dgvRecent";
            dgvRecent.Size = new Size(1528, 520);
            dgvRecent.TabIndex = 0;
            // 
            // pnlGridHeader
            // 
            pnlGridHeader.BackColor = Color.White;
            pnlGridHeader.Controls.Add(lblRecent);
            pnlGridHeader.Controls.Add(lnkViewAll);
            pnlGridHeader.Dock = DockStyle.Top;
            pnlGridHeader.Location = new Point(12, 12);
            pnlGridHeader.Name = "pnlGridHeader";
            pnlGridHeader.Size = new Size(1528, 44);
            pnlGridHeader.TabIndex = 1;
            // 
            // lblRecent
            // 
            lblRecent.AutoSize = true;
            lblRecent.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(30, 42, 56);
            lblRecent.Location = new Point(0, 8);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(257, 25);
            lblRecent.TabIndex = 0;
            lblRecent.Text = "Recent Reservations Activity";
            // 
            // lnkViewAll
            // 
            lnkViewAll.AutoSize = true;
            lnkViewAll.Dock = DockStyle.Right;
            lnkViewAll.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lnkViewAll.LinkColor = Color.FromArgb(70, 130, 180);
            lnkViewAll.Location = new Point(1346, 0);
            lnkViewAll.Name = "lnkViewAll";
            lnkViewAll.Padding = new Padding(0, 10, 4, 0);
            lnkViewAll.Size = new Size(182, 30);
            lnkViewAll.TabIndex = 1;
            lnkViewAll.TabStop = true;
            lnkViewAll.Text = "View All Reservations →";
            // 
            // DashboardForm
            // 
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1588, 920);
            Controls.Add(pnlGridContainer);
            Controls.Add(subRow);
            Controls.Add(kpiHost);
            Controls.Add(pnlTopBar);
            MaximumSize = new Size(1604, 959);
            MinimumSize = new Size(1604, 959);
            Name = "DashboardForm";
            Padding = new Padding(18);
            Text = "Dashboard";
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            subRow.ResumeLayout(false);
            pnlArrivalsCard.ResumeLayout(false);
            pnlDeparturesCard.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            pnlGridHeader.ResumeLayout(false);
            pnlGridHeader.PerformLayout();
            ResumeLayout(false);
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
