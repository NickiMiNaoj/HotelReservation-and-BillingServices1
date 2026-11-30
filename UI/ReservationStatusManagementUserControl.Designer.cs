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
            pnlTop = new Panel();
            lblTitle = new Label();
            lblSub = new Label();
            txtSearch = new TextBox();
            flpPills = new FlowLayoutPanel();
            dgv = new DataGridView();

            pnlCard.SuspendLayout();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            pnlCard.BackColor = System.Drawing.Color.White;
            pnlCard.Controls.Add(dgv);
            pnlCard.Controls.Add(pnlTop);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Padding = new Padding(14);

            pnlTop.BackColor = System.Drawing.Color.White;
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblSub);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(flpPills);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 100;

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblTitle.Location = new System.Drawing.Point(0, 2);
            lblTitle.Text = "Reservations Directory & Status Tracker";

            lblSub.AutoSize = true;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblSub.ForeColor = System.Drawing.Color.DimGray;
            lblSub.Location = new System.Drawing.Point(2, 30);

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtSearch.Location = new System.Drawing.Point(595, 8);
            txtSearch.PlaceholderText = "Search Res. ID, guest name, or room #...";
            txtSearch.Width = 300;

            flpPills.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpPills.BackColor = System.Drawing.Color.White;
            flpPills.Location = new System.Drawing.Point(0, 58);
            flpPills.Size = new System.Drawing.Size(900, 38);

            dgv.Dock = DockStyle.Fill;

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(pnlCard);
            Name = "ReservationStatusManagementUserControl";
            Padding = new Padding(16);
            Size = new System.Drawing.Size(960, 640);

            pnlCard.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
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
