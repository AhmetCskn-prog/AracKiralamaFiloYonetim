namespace AracKiralama.UI
{
    partial class TeslimForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblArac = new Label();
            lblCikisKm = new Label();
            lblKasko = new Label();
            lblDonusKm = new Label();
            nudDonusKm = new NumericUpDown();
            lblGecikme = new Label();
            nudGecikme = new NumericUpDown();
            lblHasar = new Label();
            nudHasar = new NumericUpDown();
            btnTeslimAl = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudDonusKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGecikme).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHasar).BeginInit();
            SuspendLayout();
            // 
            // lblArac
            // 
            lblArac.Location = new Point(20, 16);
            lblArac.Name = "lblArac";
            lblArac.Size = new Size(400, 22);
            lblArac.TabIndex = 0;
            lblArac.Text = "-";
            lblArac.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArac.ForeColor = Color.FromArgb(13, 148, 136);
            lblArac.AutoEllipsis = true;
            // 
            // lblCikisKm
            // 
            lblCikisKm.Location = new Point(20, 42);
            lblCikisKm.Name = "lblCikisKm";
            lblCikisKm.Size = new Size(400, 20);
            lblCikisKm.TabIndex = 1;
            lblCikisKm.Text = "-";
            // 
            // lblKasko
            // 
            lblKasko.Location = new Point(20, 64);
            lblKasko.Name = "lblKasko";
            lblKasko.Size = new Size(400, 20);
            lblKasko.TabIndex = 2;
            lblKasko.Text = "-";
            lblKasko.ForeColor = Color.FromArgb(100, 116, 139);
            lblKasko.Font = new Font("Segoe UI", 9F);
            lblKasko.AutoEllipsis = true;
            // 
            // lblDonusKm
            // 
            lblDonusKm.Location = new Point(20, 105);
            lblDonusKm.Name = "lblDonusKm";
            lblDonusKm.TabIndex = 3;
            lblDonusKm.Text = "Dönüş kilometresi:";
            lblDonusKm.AutoSize = true;
            // 
            // nudDonusKm
            // 
            nudDonusKm.Location = new Point(230, 102);
            nudDonusKm.Name = "nudDonusKm";
            nudDonusKm.Size = new Size(190, 25);
            nudDonusKm.TabIndex = 4;
            nudDonusKm.Maximum = new decimal(3000000);
            nudDonusKm.Minimum = new decimal(0);
            nudDonusKm.Value = new decimal(0);
            nudDonusKm.ThousandsSeparator = true;
            // 
            // lblGecikme
            // 
            lblGecikme.Location = new Point(20, 143);
            lblGecikme.Name = "lblGecikme";
            lblGecikme.TabIndex = 5;
            lblGecikme.Text = "Gecikme (gün):";
            lblGecikme.AutoSize = true;
            // 
            // nudGecikme
            // 
            nudGecikme.Location = new Point(230, 140);
            nudGecikme.Name = "nudGecikme";
            nudGecikme.Size = new Size(190, 25);
            nudGecikme.TabIndex = 6;
            nudGecikme.Maximum = new decimal(365);
            nudGecikme.Minimum = new decimal(0);
            nudGecikme.Value = new decimal(0);
            // 
            // lblHasar
            // 
            lblHasar.Location = new Point(20, 181);
            lblHasar.Name = "lblHasar";
            lblHasar.TabIndex = 7;
            lblHasar.Text = "Hasar tutarı (TL):";
            lblHasar.AutoSize = true;
            // 
            // nudHasar
            // 
            nudHasar.Location = new Point(230, 178);
            nudHasar.Name = "nudHasar";
            nudHasar.Size = new Size(190, 25);
            nudHasar.TabIndex = 8;
            nudHasar.Maximum = new decimal(2000000);
            nudHasar.Minimum = new decimal(0);
            nudHasar.Value = new decimal(0);
            nudHasar.DecimalPlaces = 2;
            nudHasar.ThousandsSeparator = true;
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.Location = new Point(230, 232);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(110, 38);
            btnTeslimAl.TabIndex = 9;
            btnTeslimAl.BackColor = Color.FromArgb(22, 163, 74);
            btnTeslimAl.Cursor = Cursors.Hand;
            btnTeslimAl.FlatAppearance.BorderSize = 0;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.Text = "Teslim Al";
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(346, 232);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(74, 38);
            btnIptal.TabIndex = 10;
            btnIptal.BackColor = Color.FromArgb(51, 65, 85);
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.ForeColor = Color.White;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // TeslimForm
            // 
            AcceptButton = btnTeslimAl;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            BackColor = Color.White;
            ClientSize = new Size(440, 290);
            Controls.Add(lblArac);
            Controls.Add(lblCikisKm);
            Controls.Add(lblKasko);
            Controls.Add(lblDonusKm);
            Controls.Add(nudDonusKm);
            Controls.Add(lblGecikme);
            Controls.Add(nudGecikme);
            Controls.Add(lblHasar);
            Controls.Add(nudHasar);
            Controls.Add(btnTeslimAl);
            Controls.Add(btnIptal);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "TeslimForm";
            Text = "Araç Teslim Al";
            ((System.ComponentModel.ISupportInitialize)nudDonusKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGecikme).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHasar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblArac;
        private Label lblCikisKm;
        private Label lblKasko;
        private Label lblDonusKm;
        private NumericUpDown nudDonusKm;
        private Label lblGecikme;
        private NumericUpDown nudGecikme;
        private Label lblHasar;
        private NumericUpDown nudHasar;
        private Button btnTeslimAl;
        private Button btnIptal;
    }
}
