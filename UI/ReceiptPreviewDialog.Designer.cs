namespace UI
{
    partial class ReceiptPreviewDialog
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
            lblTitle = new Label();
            pnlPad = new Panel();
            txtReceipt = new TextBox();
            pnlFooter = new Panel();
            btnPrint = new Button();
            btnDone = new Button();

            pnlHeader.SuspendLayout();
            pnlPad.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(474, 44);

            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(14, 11);
            lblTitle.Text = "Printable Billing Receipt Preview";

            pnlPad.BackColor = System.Drawing.Color.White;
            pnlPad.Controls.Add(txtReceipt);
            pnlPad.Dock = DockStyle.Fill;
            pnlPad.Padding = new Padding(14);

            txtReceipt.BackColor = System.Drawing.Color.White;
            txtReceipt.BorderStyle = BorderStyle.None;
            txtReceipt.Dock = DockStyle.Fill;
            txtReceipt.Font = new System.Drawing.Font("Consolas", 10.5F);
            txtReceipt.Multiline = true;
            txtReceipt.ReadOnly = true;
            txtReceipt.ScrollBars = ScrollBars.Vertical;

            pnlFooter.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            pnlFooter.Controls.Add(btnPrint);
            pnlFooter.Controls.Add(btnDone);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Size = new System.Drawing.Size(474, 50);

            btnPrint.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnPrint.ForeColor = System.Drawing.Color.White;
            btnPrint.Location = new System.Drawing.Point(248, 9);
            btnPrint.Size = new System.Drawing.Size(125, 32);
            btnPrint.Text = "🖨️ Print Receipt";
            btnPrint.UseVisualStyleBackColor = false;

            btnDone.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnDone.FlatAppearance.BorderSize = 0;
            btnDone.FlatStyle = FlatStyle.Flat;
            btnDone.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnDone.ForeColor = System.Drawing.Color.White;
            btnDone.Location = new System.Drawing.Point(381, 9);
            btnDone.Size = new System.Drawing.Size(80, 32);
            btnDone.Text = "Done";
            btnDone.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(474, 521);
            Controls.Add(pnlPad);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReceiptPreviewDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Printable Billing Receipt Preview";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlPad.ResumeLayout(false);
            pnlPad.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Panel pnlPad = null!;
        private TextBox txtReceipt = null!;
        private Panel pnlFooter = null!;
        private Button btnPrint = null!;
        private Button btnDone = null!;
    }
}
