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
            lblDonusKm = new Label();
            nudDonusKm = new NumericUpDown();
            lblGecikme = new Label();
            nudGecikme = new NumericUpDown();
            btnTeslimAl = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudDonusKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGecikme).BeginInit();
            SuspendLayout();
            // 
            // lblArac
            // 
            lblArac.Location = new Point(20, 18);
            lblArac.Name = "lblArac";
            lblArac.Size = new Size(380, 22);
            lblArac.TabIndex = 0;
            lblArac.Text = "-";
            lblArac.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArac.ForeColor = Color.FromArgb(31, 73, 125);
            // 
            // lblCikisKm
            // 
            lblCikisKm.Location = new Point(20, 46);
            lblCikisKm.Name = "lblCikisKm";
            lblCikisKm.Size = new Size(380, 20);
            lblCikisKm.TabIndex = 1;
            lblCikisKm.Text = "-";
            // 
            // lblDonusKm
            // 
            lblDonusKm.Location = new Point(20, 87);
            lblDonusKm.Name = "lblDonusKm";
            lblDonusKm.TabIndex = 2;
            lblDonusKm.Text = "Dönüş kilometresi:";
            lblDonusKm.AutoSize = true;
            // 
            // nudDonusKm
            // 
            nudDonusKm.Location = new Point(210, 84);
            nudDonusKm.Name = "nudDonusKm";
            nudDonusKm.Size = new Size(180, 25);
            nudDonusKm.TabIndex = 3;
            nudDonusKm.Minimum = new decimal(0);
            nudDonusKm.Maximum = new decimal(3000000);
            nudDonusKm.Value = new decimal(0);
            nudDonusKm.ThousandsSeparator = true;
            // 
            // lblGecikme
            // 
            lblGecikme.Location = new Point(20, 127);
            lblGecikme.Name = "lblGecikme";
            lblGecikme.TabIndex = 4;
            lblGecikme.Text = "Gecikme (gün):";
            lblGecikme.AutoSize = true;
            // 
            // nudGecikme
            // 
            nudGecikme.Location = new Point(210, 124);
            nudGecikme.Name = "nudGecikme";
            nudGecikme.Size = new Size(180, 25);
            nudGecikme.TabIndex = 5;
            nudGecikme.Minimum = new decimal(0);
            nudGecikme.Maximum = new decimal(365);
            nudGecikme.Value = new decimal(0);
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.Location = new Point(210, 176);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(100, 38);
            btnTeslimAl.TabIndex = 6;
            btnTeslimAl.Text = "Teslim Al";
            btnTeslimAl.BackColor = Color.FromArgb(46, 125, 80);
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(316, 176);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(74, 38);
            btnIptal.TabIndex = 7;
            btnIptal.Text = "İptal";
            btnIptal.BackColor = Color.FromArgb(178, 58, 58);
            btnIptal.ForeColor = Color.White;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // TeslimForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 232);
            Controls.Add(lblArac);
            Controls.Add(lblCikisKm);
            Controls.Add(lblDonusKm);
            Controls.Add(nudDonusKm);
            Controls.Add(lblGecikme);
            Controls.Add(nudGecikme);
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblArac;
        private Label lblCikisKm;
        private Label lblDonusKm;
        private NumericUpDown nudDonusKm;
        private Label lblGecikme;
        private NumericUpDown nudGecikme;
        private Button btnTeslimAl;
        private Button btnIptal;
    }
}
