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
            lblHeaderTitle = new Label();
            lblHeaderSub = new Label();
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

            pnlHeader.BackColor = System.Drawing.Color.FromArgb(67, 56, 202);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new System.Drawing.Size(564, 54);

            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            lblHeaderTitle.Location = new System.Drawing.Point(14, 8);

            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(224, 231, 255);
            lblHeaderSub.Location = new System.Drawing.Point(14, 30);

            pnlBody.AutoScroll = true;
            pnlBody.BackColor = System.Drawing.Color.White;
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
            pnlBody.Padding = new Padding(14);

            lblQty.AutoSize = true;
            lblQty.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            lblQty.Location = new System.Drawing.Point(14, 13);
            lblQty.Text = "Preset Quantity (Min 1):";

            nudQty.Location = new System.Drawing.Point(175, 10);
            nudQty.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQty.Size = new System.Drawing.Size(70, 23);
            nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            flpPresets.Location = new System.Drawing.Point(14, 42);
            flpPresets.Size = new System.Drawing.Size(534, 122);

            pnlOverstay.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            pnlOverstay.BorderStyle = BorderStyle.FixedSingle;
            pnlOverstay.Controls.Add(lblOverstay);
            pnlOverstay.Controls.Add(nudOverstayFee);
            pnlOverstay.Controls.Add(btnAddOverstay);
            pnlOverstay.Location = new System.Drawing.Point(14, 170);
            pnlOverstay.Size = new System.Drawing.Size(528, 60);

            lblOverstay.AutoSize = true;
            lblOverstay.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblOverstay.Location = new System.Drawing.Point(8, 6);
            lblOverstay.Text = "Late Check-Out / Overstay Fee (Optional)";

            nudOverstayFee.DecimalPlaces = 2;
            nudOverstayFee.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudOverstayFee.Location = new System.Drawing.Point(8, 28);
            nudOverstayFee.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            nudOverstayFee.Size = new System.Drawing.Size(140, 23);
            nudOverstayFee.Value = new decimal(new int[] { 500, 0, 0, 0 });

            btnAddOverstay.BackColor = System.Drawing.Color.DarkOrange;
            btnAddOverstay.FlatAppearance.BorderSize = 0;
            btnAddOverstay.FlatStyle = FlatStyle.Flat;
            btnAddOverstay.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnAddOverstay.ForeColor = System.Drawing.Color.White;
            btnAddOverstay.Location = new System.Drawing.Point(378, 15);
            btnAddOverstay.Size = new System.Drawing.Size(138, 28);
            btnAddOverstay.Text = "+ Add Overstay Fee";
            btnAddOverstay.UseVisualStyleBackColor = false;

            pnlDamage.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            pnlDamage.BorderStyle = BorderStyle.FixedSingle;
            pnlDamage.Controls.Add(lblDamage);
            pnlDamage.Controls.Add(txtDamageDesc);
            pnlDamage.Controls.Add(nudDamageFee);
            pnlDamage.Controls.Add(btnAddDamage);
            pnlDamage.Location = new System.Drawing.Point(14, 238);
            pnlDamage.Size = new System.Drawing.Size(528, 62);

            lblDamage.AutoSize = true;
            lblDamage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblDamage.ForeColor = System.Drawing.Color.Firebrick;
            lblDamage.Location = new System.Drawing.Point(8, 6);
            lblDamage.Text = "Room / Property Damage Charge";

            txtDamageDesc.Location = new System.Drawing.Point(8, 28);
            txtDamageDesc.Size = new System.Drawing.Size(225, 23);
            txtDamageDesc.Text = "Property Damage Charge";

            nudDamageFee.DecimalPlaces = 2;
            nudDamageFee.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudDamageFee.Location = new System.Drawing.Point(242, 28);
            nudDamageFee.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudDamageFee.Size = new System.Drawing.Size(126, 23);
            nudDamageFee.Value = new decimal(new int[] { 500, 0, 0, 0 });

            btnAddDamage.BackColor = System.Drawing.Color.Firebrick;
            btnAddDamage.FlatAppearance.BorderSize = 0;
            btnAddDamage.FlatStyle = FlatStyle.Flat;
            btnAddDamage.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnAddDamage.ForeColor = System.Drawing.Color.White;
            btnAddDamage.Location = new System.Drawing.Point(378, 16);
            btnAddDamage.Size = new System.Drawing.Size(138, 28);
            btnAddDamage.Text = "+ Add Damage Fee";
            btnAddDamage.UseVisualStyleBackColor = false;

            lblCurrentTitle.AutoSize = true;
            lblCurrentTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            lblCurrentTitle.ForeColor = System.Drawing.Color.Gray;
            lblCurrentTitle.Location = new System.Drawing.Point(14, 308);
            lblCurrentTitle.Text = "CURRENT STAY ADD-ONS";

            lstCurrent.Font = new System.Drawing.Font("Segoe UI", 9F);
            lstCurrent.Location = new System.Drawing.Point(14, 326);
            lstCurrent.Size = new System.Drawing.Size(430, 96);

            btnRemove.BackColor = System.Drawing.Color.Firebrick;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            btnRemove.ForeColor = System.Drawing.Color.White;
            btnRemove.Location = new System.Drawing.Point(452, 326);
            btnRemove.Size = new System.Drawing.Size(90, 48);
            btnRemove.Text = "Remove\r\nSelected";
            btnRemove.UseVisualStyleBackColor = false;

            btnConfirm.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            btnConfirm.ForeColor = System.Drawing.Color.White;
            btnConfirm.Location = new System.Drawing.Point(352, 434);
            btnConfirm.Size = new System.Drawing.Size(190, 34);
            btnConfirm.Text = "Confirm Add-Ons & Return";
            btnConfirm.UseVisualStyleBackColor = false;

            ClientSize = new System.Drawing.Size(564, 540);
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
