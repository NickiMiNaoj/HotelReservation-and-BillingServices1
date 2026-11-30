namespace UI
{
    partial class AddOnsDialog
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
            lblHeaderSub = new Label();
            lblHeaderTitle = new Label();
            pnlBody = new Panel();
            lblQty = new Label();
            nudQty = new NumericUpDown();
            flpPresets = new FlowLayoutPanel();
            pnlOverstay = new Panel();
            lblOverstay = new Label();
            nudOverstayFee = new NumericUpDown();
            btnAddOverstay = new Button();
            pnlDamage = new Panel();
            lblDamage = new Label();
            txtDamageDesc = new TextBox();
            nudDamageFee = new NumericUpDown();
            btnAddDamage = new Button();
            lblCurrentTitle = new Label();
            lstCurrent = new ListBox();
            btnRemove = new Button();
            btnConfirm = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            pnlOverstay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOverstayFee).BeginInit();
            pnlDamage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDamageFee).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(67, 56, 202);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(700, 68);
            pnlHeader.TabIndex = 1;
            // 
            // lblHeaderSub
            // 
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new Font("Segoe UI", 10.5F);
            lblHeaderSub.ForeColor = Color.FromArgb(224, 231, 255);
            lblHeaderSub.Location = new Point(18, 38);
            lblHeaderSub.Name = "lblHeaderSub";
            lblHeaderSub.Size = new Size(0, 19);
            lblHeaderSub.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(18, 10);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(0, 25);
            lblHeaderTitle.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.AutoScroll = true;
            pnlBody.BackColor = Color.White;
            pnlBody.Controls.Add(lblQty);
            pnlBody.Controls.Add(nudQty);
            pnlBody.Controls.Add(flpPresets);
            pnlBody.Controls.Add(pnlOverstay);
            pnlBody.Controls.Add(pnlDamage);
            pnlBody.Controls.Add(lblCurrentTitle);
            pnlBody.Controls.Add(lstCurrent);
            pnlBody.Controls.Add(btnRemove);
            pnlBody.Controls.Add(btnConfirm);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(700, 769);
            pnlBody.TabIndex = 0;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblQty.Location = new Point(20, 16);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(178, 20);
            lblQty.TabIndex = 0;
            lblQty.Text = "Preset Quantity (Min 1):";
            // 
            // nudQty
            // 
            nudQty.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            nudQty.Location = new Point(220, 12);
            nudQty.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(84, 29);
            nudQty.TabIndex = 1;
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // flpPresets
            // 
            flpPresets.Location = new Point(20, 50);
            flpPresets.Name = "flpPresets";
            flpPresets.Size = new Size(660, 308);
            flpPresets.TabIndex = 2;
            // 
            // pnlOverstay
            // 
            pnlOverstay.BackColor = Color.FromArgb(248, 250, 252);
            pnlOverstay.BorderStyle = BorderStyle.FixedSingle;
            pnlOverstay.Controls.Add(lblOverstay);
            pnlOverstay.Controls.Add(nudOverstayFee);
            pnlOverstay.Controls.Add(btnAddOverstay);
            pnlOverstay.Location = new Point(24, 374);
            pnlOverstay.Name = "pnlOverstay";
            pnlOverstay.Size = new Size(656, 72);
            pnlOverstay.TabIndex = 3;
            // 
            // lblOverstay
            // 
            lblOverstay.AutoSize = true;
            lblOverstay.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblOverstay.Location = new Point(10, 6);
            lblOverstay.Name = "lblOverstay";
            lblOverstay.Size = new Size(283, 19);
            lblOverstay.TabIndex = 0;
            lblOverstay.Text = "Late Check-Out / Overstay Fee (Optional)";
            // 
            // nudOverstayFee
            // 
            nudOverstayFee.DecimalPlaces = 2;
            nudOverstayFee.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            nudOverstayFee.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudOverstayFee.Location = new Point(10, 32);
            nudOverstayFee.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            nudOverstayFee.Name = "nudOverstayFee";
            nudOverstayFee.Size = new Size(170, 29);
            nudOverstayFee.TabIndex = 1;
            nudOverstayFee.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // btnAddOverstay
            // 
            btnAddOverstay.BackColor = Color.DarkOrange;
            btnAddOverstay.FlatAppearance.BorderSize = 0;
            btnAddOverstay.FlatStyle = FlatStyle.Flat;
            btnAddOverstay.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAddOverstay.ForeColor = Color.White;
            btnAddOverstay.Location = new Point(466, 20);
            btnAddOverstay.Name = "btnAddOverstay";
            btnAddOverstay.Size = new Size(176, 36);
            btnAddOverstay.TabIndex = 2;
            btnAddOverstay.Text = "+ Add Overstay Fee";
            btnAddOverstay.UseVisualStyleBackColor = false;
            // 
            // pnlDamage
            // 
            pnlDamage.BackColor = Color.FromArgb(254, 242, 242);
            pnlDamage.BorderStyle = BorderStyle.FixedSingle;
            pnlDamage.Controls.Add(lblDamage);
            pnlDamage.Controls.Add(txtDamageDesc);
            pnlDamage.Controls.Add(nudDamageFee);
            pnlDamage.Controls.Add(btnAddDamage);
            pnlDamage.Location = new Point(24, 456);
            pnlDamage.Name = "pnlDamage";
            pnlDamage.Size = new Size(656, 74);
            pnlDamage.TabIndex = 4;
            // 
            // lblDamage
            // 
            lblDamage.AutoSize = true;
            lblDamage.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDamage.ForeColor = Color.Firebrick;
            lblDamage.Location = new Point(10, 6);
            lblDamage.Name = "lblDamage";
            lblDamage.Size = new Size(235, 19);
            lblDamage.TabIndex = 0;
            lblDamage.Text = "Room / Property Damage Charge";
            // 
            // txtDamageDesc
            // 
            txtDamageDesc.Font = new Font("Segoe UI", 11.5F);
            txtDamageDesc.Location = new Point(10, 32);
            txtDamageDesc.Name = "txtDamageDesc";
            txtDamageDesc.Size = new Size(270, 28);
            txtDamageDesc.TabIndex = 1;
            txtDamageDesc.Text = "Property Damage Charge";
            // 
            // nudDamageFee
            // 
            nudDamageFee.DecimalPlaces = 2;
            nudDamageFee.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            nudDamageFee.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudDamageFee.Location = new Point(290, 32);
            nudDamageFee.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudDamageFee.Name = "nudDamageFee";
            nudDamageFee.Size = new Size(160, 29);
            nudDamageFee.TabIndex = 2;
            nudDamageFee.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // btnAddDamage
            // 
            btnAddDamage.BackColor = Color.Firebrick;
            btnAddDamage.FlatAppearance.BorderSize = 0;
            btnAddDamage.FlatStyle = FlatStyle.Flat;
            btnAddDamage.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAddDamage.ForeColor = Color.White;
            btnAddDamage.Location = new Point(466, 22);
            btnAddDamage.Name = "btnAddDamage";
            btnAddDamage.Size = new Size(176, 36);
            btnAddDamage.TabIndex = 3;
            btnAddDamage.Text = "+ Add Damage Fee";
            btnAddDamage.UseVisualStyleBackColor = false;
            // 
            // lblCurrentTitle
            // 
            lblCurrentTitle.AutoSize = true;
            lblCurrentTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCurrentTitle.ForeColor = Color.Gray;
            lblCurrentTitle.Location = new Point(24, 542);
            lblCurrentTitle.Name = "lblCurrentTitle";
            lblCurrentTitle.Size = new Size(179, 19);
            lblCurrentTitle.TabIndex = 5;
            lblCurrentTitle.Text = "CURRENT STAY ADD-ONS";
            // 
            // lstCurrent
            // 
            lstCurrent.Font = new Font("Segoe UI", 11F);
            lstCurrent.Location = new Point(24, 566);
            lstCurrent.Name = "lstCurrent";
            lstCurrent.Size = new Size(530, 104);
            lstCurrent.TabIndex = 6;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.Firebrick;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(566, 566);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(114, 56);
            btnRemove.TabIndex = 7;
            btnRemove.Text = "Remove\r\nSelected";
            btnRemove.UseVisualStyleBackColor = false;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(70, 130, 180);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(440, 700);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(240, 44);
            btnConfirm.TabIndex = 8;
            btnConfirm.Text = "Confirm Add-Ons & Return";
            btnConfirm.UseVisualStyleBackColor = false;
            // 
            // AddOnsDialog
            // 
            ClientSize = new Size(700, 837);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddOnsDialog";
            StartPosition = FormStartPosition.CenterParent;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            pnlOverstay.ResumeLayout(false);
            pnlOverstay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudOverstayFee).EndInit();
            pnlDamage.ResumeLayout(false);
            pnlDamage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDamageFee).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSub = null!;
        private Panel pnlBody = null!;
        private Label lblQty = null!;
        private NumericUpDown nudQty = null!;
        private FlowLayoutPanel flpPresets = null!;
        private Panel pnlOverstay = null!;
        private Label lblOverstay = null!;
        private NumericUpDown nudOverstayFee = null!;
        private Button btnAddOverstay = null!;
        private Panel pnlDamage = null!;
        private Label lblDamage = null!;
        private TextBox txtDamageDesc = null!;
        private NumericUpDown nudDamageFee = null!;
        private Button btnAddDamage = null!;
        private Label lblCurrentTitle = null!;
        private ListBox lstCurrent = null!;
        private Button btnRemove = null!;
        private Button btnConfirm = null!;
    }
}
