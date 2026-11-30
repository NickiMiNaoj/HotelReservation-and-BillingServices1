namespace UI
{
    partial class ReservationStatusManagementUserControl
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            dgv = new DataGridView();
            pnlTop = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            txtSearch = new TextBox();
            flpPills = new FlowLayoutPanel();
            pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(dgv);
            pnlCard.Controls.Add(pnlTop);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(16, 16);
            pnlCard.Name = "pnlCard";
            pnlCard.Padding = new Padding(14);
            pnlCard.Size = new Size(1572, 927);
            pnlCard.TabIndex = 0;
            // 
            // dgv
            // 
            dgv.Dock = DockStyle.Fill;
            dgv.Location = new Point(14, 126);
            dgv.Name = "dgv";
            dgv.Size = new Size(1544, 787);
            dgv.TabIndex = 0;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(flpPills);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(14, 14);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1544, 112);
            pnlTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 42, 56);
            lblTitle.Location = new Point(0, 2);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(407, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Reservations Directory & Status Tracker";
            // 
            // lblSub
            // 
            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 11F);
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(2, 34);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(0, 20);
            lblSub.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Right;
            txtSearch.Font = new Font("Segoe UI", 11.5F);
            txtSearch.Location = new Point(1184, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Res. ID, guest name, or room #...";
            txtSearch.Size = new Size(360, 28);
            txtSearch.TabIndex = 2;
            // 
            // flpPills
            // 
            flpPills.BackColor = Color.White;
            flpPills.Dock = DockStyle.Bottom;
            flpPills.Location = new Point(0, 68);
            flpPills.Name = "flpPills";
            flpPills.Size = new Size(1544, 44);
            flpPills.TabIndex = 3;
            // 
            // ReservationStatusManagementUserControl
            // 
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(pnlCard);
            MaximumSize = new Size(1604, 959);
            MinimumSize = new Size(1604, 959);
            Name = "ReservationStatusManagementUserControl";
            Padding = new Padding(16);
            Size = new Size(1604, 959);
            pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlCard = null!;
        private Panel pnlTop = null!;
        private Label lblTitle = null!;
        private Label lblSub = null!;
        private TextBox txtSearch = null!;
        private FlowLayoutPanel flpPills = null!;
        private DataGridView dgv = null!;
    }
}
