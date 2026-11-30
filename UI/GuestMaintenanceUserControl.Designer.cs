namespace UI
{
    partial class GuestMaintenanceUserControl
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
            pnlLeftCard = new Panel();
            lblFormTitle = new Label();
            lblDeletedWarning = new Label();
            lblFirst = new Label();
            txtFirst = new TextBox();
            lblLast = new Label();
            txtLast = new TextBox();
            lblDob = new Label();
            dtpDob = new DateTimePicker();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblIdType = new Label();
            cmbIdType = new ComboBox();
            lblIdNum = new Label();
            txtIdNumber = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnSaveOrUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            pnlRightCard = new Panel();
            pnlRightTop = new Panel();
            lblSearchTitle = new Label();
            lblSearchSub = new Label();
            txtSearch = new TextBox();
            flpAdminFilters = new FlowLayoutPanel();
            dgv = new DataGridView();

            layoutMain.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            pnlRightCard.SuspendLayout();
            pnlRightTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            layoutMain.BackColor = System.Drawing.Color.Transparent;
            layoutMain.ColumnCount = 2;
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            layoutMain.Controls.Add(pnlLeftCard, 0, 0);
            layoutMain.Controls.Add(pnlRightCard, 1, 0);
            layoutMain.Dock = DockStyle.Fill;
            layoutMain.RowCount = 1;
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlLeftCard.AutoScroll = true;
            pnlLeftCard.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            pnlLeftCard.Controls.Add(lblFormTitle);
            pnlLeftCard.Controls.Add(lblDeletedWarning);
            pnlLeftCard.Controls.Add(lblFirst);
            pnlLeftCard.Controls.Add(txtFirst);
            pnlLeftCard.Controls.Add(lblLast);
            pnlLeftCard.Controls.Add(txtLast);
            pnlLeftCard.Controls.Add(lblDob);
            pnlLeftCard.Controls.Add(dtpDob);
            pnlLeftCard.Controls.Add(lblPhone);
            pnlLeftCard.Controls.Add(txtPhone);
            pnlLeftCard.Controls.Add(lblEmail);
            pnlLeftCard.Controls.Add(txtEmail);
            pnlLeftCard.Controls.Add(lblIdType);
            pnlLeftCard.Controls.Add(cmbIdType);
            pnlLeftCard.Controls.Add(lblIdNum);
            pnlLeftCard.Controls.Add(txtIdNumber);
            pnlLeftCard.Controls.Add(lblAddress);
            pnlLeftCard.Controls.Add(txtAddress);
            pnlLeftCard.Controls.Add(btnSaveOrUpdate);
            pnlLeftCard.Controls.Add(btnDelete);
            pnlLeftCard.Controls.Add(btnClear);
            pnlLeftCard.Dock = DockStyle.Fill;
            pnlLeftCard.Margin = new Padding(0, 0, 12, 0);
            pnlLeftCard.Padding = new Padding(14);

            lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblFormTitle.ForeColor = System.Drawing.Color.White;
            lblFormTitle.Location = new System.Drawing.Point(14, 12);
            lblFormTitle.Size = new System.Drawing.Size(340, 26);
            lblFormTitle.Text = "Guest Maintenance — Add New Guest";

            lblDeletedWarning.BackColor = System.Drawing.Color.DarkRed;
            lblDeletedWarning.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDeletedWarning.ForeColor = System.Drawing.Color.White;
            lblDeletedWarning.Location = new System.Drawing.Point(14, 42);
            lblDeletedWarning.Padding = new Padding(6, 4, 6, 4);
            lblDeletedWarning.Size = new System.Drawing.Size(330, 38);
            lblDeletedWarning.Text = "This guest was permanently soft-deleted and cannot be restored or edited.";
            lblDeletedWarning.Visible = false;

            lblFirst.AutoSize = true;
            lblFirst.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblFirst.ForeColor = System.Drawing.Color.White;
            lblFirst.Location = new System.Drawing.Point(14, 84);
            lblFirst.Text = "First Name (Letters Only)";

            txtFirst.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtFirst.Location = new System.Drawing.Point(14, 104);
            txtFirst.PlaceholderText = "Letters only";
            txtFirst.Width = 158;

            lblLast.AutoSize = true;
            lblLast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblLast.ForeColor = System.Drawing.Color.White;
            lblLast.Location = new System.Drawing.Point(182, 84);
            lblLast.Text = "Last Name (Letters Only)";

            txtLast.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtLast.Location = new System.Drawing.Point(182, 104);
            txtLast.PlaceholderText = "Letters only";
            txtLast.Width = 162;

            lblDob.AutoSize = true;
            lblDob.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblDob.ForeColor = System.Drawing.Color.White;
            lblDob.Location = new System.Drawing.Point(14, 142);
            lblDob.Text = "Date of Birth (18+ Only)";

            dtpDob.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dtpDob.Format = DateTimePickerFormat.Short;
            dtpDob.Location = new System.Drawing.Point(14, 162);
            dtpDob.Width = 158;

            lblPhone.AutoSize = true;
            lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPhone.ForeColor = System.Drawing.Color.White;
            lblPhone.Location = new System.Drawing.Point(182, 142);
            lblPhone.Text = "Contact No. (7-11 digits)";

            txtPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtPhone.Location = new System.Drawing.Point(182, 162);
            txtPhone.MaxLength = 11;
            txtPhone.PlaceholderText = "7-11 digits";
            txtPhone.Width = 162;

            lblEmail.AutoSize = true;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblEmail.ForeColor = System.Drawing.Color.White;
            lblEmail.Location = new System.Drawing.Point(14, 200);
            lblEmail.Text = "Email Address";

            txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtEmail.Location = new System.Drawing.Point(14, 220);
            txtEmail.PlaceholderText = "guest@email.com";
            txtEmail.Width = 330;

            lblIdType.AutoSize = true;
            lblIdType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblIdType.ForeColor = System.Drawing.Color.White;
            lblIdType.Location = new System.Drawing.Point(14, 258);
            lblIdType.Text = "ID Type";

            cmbIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdType.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cmbIdType.Items.AddRange(new object[] { "Passport", "Driver License", "National ID" });
            cmbIdType.Location = new System.Drawing.Point(14, 278);
            cmbIdType.Width = 158;

            lblIdNum.AutoSize = true;
            lblIdNum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblIdNum.ForeColor = System.Drawing.Color.White;
            lblIdNum.Location = new System.Drawing.Point(182, 258);
            lblIdNum.Text = "ID Number";

            txtIdNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtIdNumber.Location = new System.Drawing.Point(182, 278);
            txtIdNumber.PlaceholderText = "Valid ID Number";
            txtIdNumber.Width = 162;

            lblAddress.AutoSize = true;
            lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblAddress.ForeColor = System.Drawing.Color.White;
            lblAddress.Location = new System.Drawing.Point(14, 316);
            lblAddress.Text = "Address";

            txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtAddress.Location = new System.Drawing.Point(14, 336);
            txtAddress.PlaceholderText = "Full Address";
            txtAddress.Width = 330;

            btnSaveOrUpdate.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            btnSaveOrUpdate.FlatAppearance.BorderSize = 0;
            btnSaveOrUpdate.FlatStyle = FlatStyle.Flat;
            btnSaveOrUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSaveOrUpdate.ForeColor = System.Drawing.Color.White;
            btnSaveOrUpdate.Location = new System.Drawing.Point(14, 382);
            btnSaveOrUpdate.Size = new System.Drawing.Size(106, 38);
            btnSaveOrUpdate.Text = "Add Guest";
            btnSaveOrUpdate.UseVisualStyleBackColor = false;

            btnDelete.BackColor = System.Drawing.Color.Firebrick;
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnDelete.ForeColor = System.Drawing.Color.White;
            btnDelete.Location = new System.Drawing.Point(126, 382);
            btnDelete.Size = new System.Drawing.Size(106, 38);
            btnDelete.Text = "Delete Guest";
            btnDelete.UseVisualStyleBackColor = false;

            btnClear.BackColor = System.Drawing.Color.FromArgb(54, 100, 139);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnClear.ForeColor = System.Drawing.Color.White;
            btnClear.Location = new System.Drawing.Point(238, 382);
            btnClear.Size = new System.Drawing.Size(106, 38);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;

            pnlRightCard.BackColor = System.Drawing.Color.White;
            pnlRightCard.Controls.Add(dgv);
            pnlRightCard.Controls.Add(pnlRightTop);
            pnlRightCard.Dock = DockStyle.Fill;
            pnlRightCard.Padding = new Padding(14);

            pnlRightTop.BackColor = System.Drawing.Color.White;
            pnlRightTop.Controls.Add(lblSearchTitle);
            pnlRightTop.Controls.Add(lblSearchSub);
            pnlRightTop.Controls.Add(txtSearch);
            pnlRightTop.Controls.Add(flpAdminFilters);
            pnlRightTop.Dock = DockStyle.Top;
            pnlRightTop.Height = 84;

            lblSearchTitle.AutoSize = true;
            lblSearchTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(30, 42, 56);
            lblSearchTitle.Location = new System.Drawing.Point(0, 2);
            lblSearchTitle.Text = "Search Guests & Stay History";

            lblSearchSub.AutoSize = true;
            lblSearchSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSearchSub.ForeColor = System.Drawing.Color.DimGray;
            lblSearchSub.Location = new System.Drawing.Point(2, 28);

            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtSearch.Location = new System.Drawing.Point(290, 6);
            txtSearch.PlaceholderText = "Search name, phone, email...";
            txtSearch.Width = 250;

            flpAdminFilters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpAdminFilters.Location = new System.Drawing.Point(0, 48);
            flpAdminFilters.Size = new System.Drawing.Size(540, 32);

            dgv.Dock = DockStyle.Fill;

            BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
            Controls.Add(layoutMain);
            Name = "GuestMaintenanceUserControl";
            Padding = new Padding(16);
            Size = new System.Drawing.Size(960, 640);

            layoutMain.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            pnlRightTop.ResumeLayout(false);
            pnlRightTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layoutMain = null!;
        private Panel pnlLeftCard = null!;
        private Label lblFormTitle = null!;
        private Label lblDeletedWarning = null!;
        private Label lblFirst = null!;
        private TextBox txtFirst = null!;
        private Label lblLast = null!;
        private TextBox txtLast = null!;
        private Label lblDob = null!;
        private DateTimePicker dtpDob = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblIdType = null!;
        private ComboBox cmbIdType = null!;
        private Label lblIdNum = null!;
        private TextBox txtIdNumber = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Button btnSaveOrUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Panel pnlRightCard = null!;
        private Panel pnlRightTop = null!;
        private Label lblSearchTitle = null!;
        private Label lblSearchSub = null!;
        private TextBox txtSearch = null!;
        private FlowLayoutPanel flpAdminFilters = null!;
        private DataGridView dgv = null!;
    }
}
