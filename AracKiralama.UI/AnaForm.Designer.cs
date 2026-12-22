namespace AracKiralama.UI
{
    partial class AnaForm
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
            pnlIcerik = new Panel();
            pnlMenu = new Panel();
            lblLogo = new Label();
            lblAltLogo = new Label();
            btnFilo = new Button();
            btnMusteriler = new Button();
            btnKiralamalar = new Button();
            btnRaporlar = new Button();
            lblTarih = new Label();
            pnlIcerik.SuspendLayout();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlIcerik
            // 
            pnlIcerik.Location = new Point(210, 0);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Size = new Size(990, 720);
            pnlIcerik.TabIndex = 0;
            pnlIcerik.BackColor = Color.FromArgb(248, 250, 252);
            pnlIcerik.Dock = DockStyle.Fill;
            // 
            // pnlMenu
            // 
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(210, 720);
            pnlMenu.TabIndex = 1;
            pnlMenu.BackColor = Color.FromArgb(30, 41, 59);
            pnlMenu.Dock = DockStyle.Left;
            // 
            // lblLogo
            // 
            lblLogo.Location = new Point(18, 24);
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 2;
            lblLogo.Text = "CY Oto Kiralama";
            lblLogo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.AutoSize = true;
            // 
            // lblAltLogo
            // 
            lblAltLogo.Location = new Point(21, 56);
            lblAltLogo.Name = "lblAltLogo";
            lblAltLogo.TabIndex = 3;
            lblAltLogo.Text = "Filo Yönetim Sistemi";
            lblAltLogo.ForeColor = Color.FromArgb(148, 163, 184);
            lblAltLogo.Font = new Font("Segoe UI", 9F);
            lblAltLogo.AutoSize = true;
            // 
            // btnFilo
            // 
            btnFilo.Location = new Point(0, 110);
            btnFilo.Name = "btnFilo";
            btnFilo.Size = new Size(210, 46);
            btnFilo.TabIndex = 4;
            btnFilo.BackColor = Color.FromArgb(30, 41, 59);
            btnFilo.Cursor = Cursors.Hand;
            btnFilo.FlatAppearance.BorderSize = 0;
            btnFilo.FlatStyle = FlatStyle.Flat;
            btnFilo.ForeColor = Color.White;
            btnFilo.Text = "Filo";
            btnFilo.UseVisualStyleBackColor = false;
            btnFilo.Font = new Font("Segoe UI", 10.5F);
            btnFilo.Padding = new Padding(22, 0, 0, 0);
            btnFilo.TextAlign = ContentAlignment.MiddleLeft;
            btnFilo.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnFilo.Click += MenuButonu_Click;
            // 
            // btnMusteriler
            // 
            btnMusteriler.Location = new Point(0, 156);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(210, 46);
            btnMusteriler.TabIndex = 5;
            btnMusteriler.BackColor = Color.FromArgb(30, 41, 59);
            btnMusteriler.Cursor = Cursors.Hand;
            btnMusteriler.FlatAppearance.BorderSize = 0;
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.ForeColor = Color.White;
            btnMusteriler.Text = "Müşteriler";
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Font = new Font("Segoe UI", 10.5F);
            btnMusteriler.Padding = new Padding(22, 0, 0, 0);
            btnMusteriler.TextAlign = ContentAlignment.MiddleLeft;
            btnMusteriler.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnMusteriler.Click += MenuButonu_Click;
            // 
            // btnKiralamalar
            // 
            btnKiralamalar.Location = new Point(0, 202);
            btnKiralamalar.Name = "btnKiralamalar";
            btnKiralamalar.Size = new Size(210, 46);
            btnKiralamalar.TabIndex = 6;
            btnKiralamalar.BackColor = Color.FromArgb(30, 41, 59);
            btnKiralamalar.Cursor = Cursors.Hand;
            btnKiralamalar.FlatAppearance.BorderSize = 0;
            btnKiralamalar.FlatStyle = FlatStyle.Flat;
            btnKiralamalar.ForeColor = Color.White;
            btnKiralamalar.Text = "Kiralamalar";
            btnKiralamalar.UseVisualStyleBackColor = false;
            btnKiralamalar.Font = new Font("Segoe UI", 10.5F);
            btnKiralamalar.Padding = new Padding(22, 0, 0, 0);
            btnKiralamalar.TextAlign = ContentAlignment.MiddleLeft;
            btnKiralamalar.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnKiralamalar.Click += MenuButonu_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Location = new Point(0, 248);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(210, 46);
            btnRaporlar.TabIndex = 7;
            btnRaporlar.BackColor = Color.FromArgb(30, 41, 59);
            btnRaporlar.Cursor = Cursors.Hand;
            btnRaporlar.FlatAppearance.BorderSize = 0;
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.ForeColor = Color.White;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Font = new Font("Segoe UI", 10.5F);
            btnRaporlar.Padding = new Padding(22, 0, 0, 0);
            btnRaporlar.TextAlign = ContentAlignment.MiddleLeft;
            btnRaporlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnRaporlar.Click += MenuButonu_Click;
            // 
            // lblTarih
            // 
            lblTarih.Location = new Point(21, 684);
            lblTarih.Name = "lblTarih";
            lblTarih.TabIndex = 8;
            lblTarih.Text = "-";
            lblTarih.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTarih.ForeColor = Color.FromArgb(148, 163, 184);
            lblTarih.Font = new Font("Segoe UI", 9F);
            lblTarih.AutoSize = true;
            pnlMenu.Controls.Add(lblLogo);
            pnlMenu.Controls.Add(lblAltLogo);
            pnlMenu.Controls.Add(btnFilo);
            pnlMenu.Controls.Add(btnMusteriler);
            pnlMenu.Controls.Add(btnKiralamalar);
            pnlMenu.Controls.Add(btnRaporlar);
            pnlMenu.Controls.Add(lblTarih);
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 720);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlMenu);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1120, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "AnaForm";
            Text = "CY Oto Kiralama - Filo Yönetim Sistemi";
            pnlIcerik.ResumeLayout(false);
            pnlIcerik.PerformLayout();
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlIcerik;
        private Panel pnlMenu;
        private Label lblLogo;
        private Label lblAltLogo;
        private Button btnFilo;
        private Button btnMusteriler;
        private Button btnKiralamalar;
        private Button btnRaporlar;
        private Label lblTarih;
    }
}
