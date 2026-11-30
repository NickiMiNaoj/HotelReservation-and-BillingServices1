namespace UI
{
    partial class CheckInCheckOutUserControl
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTabBar = new Panel();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            pnlHandlingUC = new Panel();

            pnlTabBar.SuspendLayout();
            SuspendLayout();

            pnlTabBar.BackColor = System.Drawing.Color.White;
            pnlTabBar.Controls.Add(btnCheckIn);
            pnlTabBar.Controls.Add(btnCheckOut);
            pnlTabBar.Dock = DockStyle.Top;
            pnlTabBar.Height = 66;
            pnlTabBar.Padding = new Padding(10);

            btnCheckIn.FlatAppearance.BorderSize = 0;
            btnCheckIn.FlatStyle = FlatStyle.Flat;
            btnCheckIn.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            btnCheckIn.Location = new System.Drawing.Point(10, 10);
            btnCheckIn.Size = new System.Drawing.Size(240, 46);
            btnCheckIn.Text = "Guest Check-In";
            btnCheckIn.Click += btnCheckIn_Click;

            btnCheckOut.FlatAppearance.BorderSize = 0;
            btnCheckOut.FlatStyle = FlatStyle.Flat;
            btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            btnCheckOut.Location = new System.Drawing.Point(260, 10);
            btnCheckOut.Size = new System.Drawing.Size(240, 46);
            btnCheckOut.Text = "Guest Check-Out";
            btnCheckOut.Click += btnCheckOut_Click;

            pnlHandlingUC.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            pnlHandlingUC.Dock = DockStyle.Fill;
            pnlHandlingUC.Padding = new Padding(0, 12, 0, 0);

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(pnlHandlingUC);
            Controls.Add(pnlTabBar);
            Name = "CheckInCheckOutUserControl";
            Padding = new Padding(16);
            MaximumSize = new System.Drawing.Size(1604, 959);
            MinimumSize = new System.Drawing.Size(1604, 959);
            Size = new System.Drawing.Size(1604, 959);
            Load += CheckInCheckOutUserControl_Load;

            pnlTabBar.ResumeLayout(true);
            ResumeLayout(true);
        }

        private Panel pnlTabBar = null!;
        private Button btnCheckIn = null!;
        private Button btnCheckOut = null!;
        private Panel pnlHandlingUC = null!;
    }
}
