namespace AracKiralama.UI
{
    partial class KiralamaForm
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
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblArac = new Label();
            cmbArac = new ComboBox();
            lblKampanya = new Label();
            lblPaket = new Label();
            cmbPaket = new ComboBox();
            lblPaketAciklama = new Label();
            lblKaskoSec = new Label();
            cmbKasko = new ComboBox();
            lblKaskoAciklama = new Label();
            lblGun = new Label();
            nudGun = new NumericUpDown();
            lblKm = new Label();
            nudKm = new NumericUpDown();
            grpFiyat = new GroupBox();
            lblBaslikKira = new Label();
            lblKira = new Label();
            lblBaslikIndirim = new Label();
            lblIndirim = new Label();
            lblBaslikKmAsim = new Label();
            lblKmAsim = new Label();
            lblBaslikKasko = new Label();
            lblKasko = new Label();
            lblBaslikKdv = new Label();
            lblKdv = new Label();
            lblBaslikToplam = new Label();
            lblToplam = new Label();
            lblNot = new Label();
            btnKirala = new Button();
            btnIptal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudGun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).BeginInit();
            grpFiyat.SuspendLayout();
            SuspendLayout();
            // 
            // lblMusteri
            // 
            lblMusteri.Location = new Point(20, 23);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.TabIndex = 0;
            lblMusteri.Text = "Müşteri:";
            lblMusteri.AutoSize = true;
            // 
            // cmbMusteri
            // 
            cmbMusteri.Location = new Point(140, 20);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(330, 25);
            cmbMusteri.TabIndex = 1;
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lblArac
            // 
            lblArac.Location = new Point(20, 63);
            lblArac.Name = "lblArac";
            lblArac.TabIndex = 2;
            lblArac.Text = "Araç:";
            lblArac.AutoSize = true;
            // 
            // cmbArac
            // 
            cmbArac.Location = new Point(140, 60);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(330, 25);
            cmbArac.TabIndex = 3;
            cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.SelectedIndexChanged += SecimDegisti;
            // 
            // lblKampanya
            // 
            lblKampanya.Location = new Point(140, 90);
            lblKampanya.Name = "lblKampanya";
            lblKampanya.Size = new Size(330, 20);
            lblKampanya.TabIndex = 4;
            lblKampanya.Text = "-";
            lblKampanya.ForeColor = Color.FromArgb(46, 125, 80);
            lblKampanya.Font = new Font("Segoe UI", 9F);
            // 
            // lblPaket
            // 
            lblPaket.Location = new Point(20, 123);
            lblPaket.Name = "lblPaket";
            lblPaket.TabIndex = 5;
            lblPaket.Text = "Kiralama paketi:";
            lblPaket.AutoSize = true;
            // 
            // cmbPaket
            // 
            cmbPaket.Location = new Point(140, 120);
            cmbPaket.Name = "cmbPaket";
            cmbPaket.Size = new Size(330, 25);
            cmbPaket.TabIndex = 6;
            cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaket.SelectedIndexChanged += SecimDegisti;
            // 
            // lblPaketAciklama
            // 
            lblPaketAciklama.Location = new Point(140, 150);
            lblPaketAciklama.Name = "lblPaketAciklama";
            lblPaketAciklama.Size = new Size(330, 20);
            lblPaketAciklama.TabIndex = 7;
            lblPaketAciklama.Text = "-";
            lblPaketAciklama.ForeColor = Color.DimGray;
            lblPaketAciklama.Font = new Font("Segoe UI", 9F);
            // 
            // lblKaskoSec
            // 
            lblKaskoSec.Location = new Point(20, 183);
            lblKaskoSec.Name = "lblKaskoSec";
            lblKaskoSec.TabIndex = 8;
            lblKaskoSec.Text = "Kasko paketi:";
            lblKaskoSec.AutoSize = true;
            // 
            // cmbKasko
            // 
            cmbKasko.Location = new Point(140, 180);
            cmbKasko.Name = "cmbKasko";
            cmbKasko.Size = new Size(330, 25);
            cmbKasko.TabIndex = 9;
            cmbKasko.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKasko.SelectedIndexChanged += SecimDegisti;
            // 
            // lblKaskoAciklama
            // 
            lblKaskoAciklama.Location = new Point(140, 210);
            lblKaskoAciklama.Name = "lblKaskoAciklama";
            lblKaskoAciklama.Size = new Size(330, 20);
            lblKaskoAciklama.TabIndex = 10;
            lblKaskoAciklama.Text = "-";
            lblKaskoAciklama.ForeColor = Color.DimGray;
            lblKaskoAciklama.Font = new Font("Segoe UI", 9F);
            // 
            // lblGun
            // 
            lblGun.Location = new Point(20, 246);
            lblGun.Name = "lblGun";
            lblGun.TabIndex = 11;
            lblGun.Text = "Gün sayısı:";
            lblGun.AutoSize = true;
            // 
            // nudGun
            // 
            nudGun.Location = new Point(140, 243);
            nudGun.Name = "nudGun";
            nudGun.Size = new Size(120, 25);
            nudGun.TabIndex = 12;
            nudGun.Minimum = new decimal(1);
            nudGun.Maximum = new decimal(365);
            nudGun.Value = new decimal(1);
            nudGun.ValueChanged += SecimDegisti;
            // 
            // lblKm
            // 
            lblKm.Location = new Point(20, 286);
            lblKm.Name = "lblKm";
            lblKm.TabIndex = 13;
            lblKm.Text = "Tahmini km:";
            lblKm.AutoSize = true;
            // 
            // nudKm
            // 
            nudKm.Location = new Point(140, 283);
            nudKm.Name = "nudKm";
            nudKm.Size = new Size(120, 25);
            nudKm.TabIndex = 14;
            nudKm.Minimum = new decimal(0);
            nudKm.Maximum = new decimal(200000);
            nudKm.Value = new decimal(100);
            nudKm.ThousandsSeparator = true;
            nudKm.ValueChanged += SecimDegisti;
            // 
            // grpFiyat
            // 
            grpFiyat.Location = new Point(490, 14);
            grpFiyat.Name = "grpFiyat";
            grpFiyat.Size = new Size(294, 294);
            grpFiyat.TabIndex = 15;
            grpFiyat.Text = "Tahmini Fiyat";
            grpFiyat.BackColor = Color.FromArgb(243, 246, 250);
            // 
            // lblBaslikKira
            // 
            lblBaslikKira.Location = new Point(14, 32);
            lblBaslikKira.Name = "lblBaslikKira";
            lblBaslikKira.TabIndex = 16;
            lblBaslikKira.Text = "Kira bedeli:";
            lblBaslikKira.AutoSize = true;
            // 
            // lblKira
            // 
            lblKira.Location = new Point(150, 32);
            lblKira.Name = "lblKira";
            lblKira.Size = new Size(130, 20);
            lblKira.TabIndex = 17;
            lblKira.Text = "-";
            lblKira.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBaslikIndirim
            // 
            lblBaslikIndirim.Location = new Point(14, 62);
            lblBaslikIndirim.Name = "lblBaslikIndirim";
            lblBaslikIndirim.TabIndex = 18;
            lblBaslikIndirim.Text = "Kampanya indirimi:";
            lblBaslikIndirim.AutoSize = true;
            // 
            // lblIndirim
            // 
            lblIndirim.Location = new Point(150, 62);
            lblIndirim.Name = "lblIndirim";
            lblIndirim.Size = new Size(130, 20);
            lblIndirim.TabIndex = 19;
            lblIndirim.Text = "-";
            lblIndirim.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBaslikKmAsim
            // 
            lblBaslikKmAsim.Location = new Point(14, 92);
            lblBaslikKmAsim.Name = "lblBaslikKmAsim";
            lblBaslikKmAsim.TabIndex = 20;
            lblBaslikKmAsim.Text = "Km aşım bedeli:";
            lblBaslikKmAsim.AutoSize = true;
            // 
            // lblKmAsim
            // 
            lblKmAsim.Location = new Point(150, 92);
            lblKmAsim.Name = "lblKmAsim";
            lblKmAsim.Size = new Size(130, 20);
            lblKmAsim.TabIndex = 21;
            lblKmAsim.Text = "-";
            lblKmAsim.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBaslikKasko
            // 
            lblBaslikKasko.Location = new Point(14, 122);
            lblBaslikKasko.Name = "lblBaslikKasko";
            lblBaslikKasko.TabIndex = 22;
            lblBaslikKasko.Text = "Kasko bedeli:";
            lblBaslikKasko.AutoSize = true;
            // 
            // lblKasko
            // 
            lblKasko.Location = new Point(150, 122);
            lblKasko.Name = "lblKasko";
            lblKasko.Size = new Size(130, 20);
            lblKasko.TabIndex = 23;
            lblKasko.Text = "-";
            lblKasko.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBaslikKdv
            // 
            lblBaslikKdv.Location = new Point(14, 152);
            lblBaslikKdv.Name = "lblBaslikKdv";
            lblBaslikKdv.TabIndex = 24;
            lblBaslikKdv.Text = "KDV (%20):";
            lblBaslikKdv.AutoSize = true;
            // 
            // lblKdv
            // 
            lblKdv.Location = new Point(150, 152);
            lblKdv.Name = "lblKdv";
            lblKdv.Size = new Size(130, 20);
            lblKdv.TabIndex = 25;
            lblKdv.Text = "-";
            lblKdv.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBaslikToplam
            // 
            lblBaslikToplam.Location = new Point(14, 200);
            lblBaslikToplam.Name = "lblBaslikToplam";
            lblBaslikToplam.TabIndex = 26;
            lblBaslikToplam.Text = "TOPLAM:";
            lblBaslikToplam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslikToplam.AutoSize = true;
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(110, 198);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(170, 26);
            lblToplam.TabIndex = 27;
            lblToplam.Text = "-";
            lblToplam.TextAlign = ContentAlignment.MiddleRight;
            lblToplam.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(31, 73, 125);
            // 
            // lblNot
            // 
            lblNot.Location = new Point(14, 242);
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 28;
            lblNot.Text = "Kesin tutar, araç teslim alınırken\ngerçek kilometreye göre hesaplanır.";
            lblNot.ForeColor = Color.DimGray;
            lblNot.Font = new Font("Segoe UI", 9F);
            lblNot.AutoSize = true;
            // 
            // btnKirala
            // 
            btnKirala.Location = new Point(490, 340);
            btnKirala.Name = "btnKirala";
            btnKirala.Size = new Size(180, 40);
            btnKirala.TabIndex = 29;
            btnKirala.Text = "Kiralamayı Başlat";
            btnKirala.BackColor = Color.FromArgb(46, 125, 80);
            btnKirala.ForeColor = Color.White;
            btnKirala.FlatStyle = FlatStyle.Flat;
            btnKirala.UseVisualStyleBackColor = false;
            btnKirala.Click += btnKirala_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(684, 340);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 40);
            btnIptal.TabIndex = 30;
            btnIptal.Text = "İptal";
            btnIptal.BackColor = Color.FromArgb(178, 58, 58);
            btnIptal.ForeColor = Color.White;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            grpFiyat.Controls.Add(lblBaslikKira);
            grpFiyat.Controls.Add(lblKira);
            grpFiyat.Controls.Add(lblBaslikIndirim);
            grpFiyat.Controls.Add(lblIndirim);
            grpFiyat.Controls.Add(lblBaslikKmAsim);
            grpFiyat.Controls.Add(lblKmAsim);
            grpFiyat.Controls.Add(lblBaslikKasko);
            grpFiyat.Controls.Add(lblKasko);
            grpFiyat.Controls.Add(lblBaslikKdv);
            grpFiyat.Controls.Add(lblKdv);
            grpFiyat.Controls.Add(lblBaslikToplam);
            grpFiyat.Controls.Add(lblToplam);
            grpFiyat.Controls.Add(lblNot);
            // 
            // KiralamaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 400);
            Controls.Add(lblMusteri);
            Controls.Add(cmbMusteri);
            Controls.Add(lblArac);
            Controls.Add(cmbArac);
            Controls.Add(lblKampanya);
            Controls.Add(lblPaket);
            Controls.Add(cmbPaket);
            Controls.Add(lblPaketAciklama);
            Controls.Add(lblKaskoSec);
            Controls.Add(cmbKasko);
            Controls.Add(lblKaskoAciklama);
            Controls.Add(lblGun);
            Controls.Add(nudGun);
            Controls.Add(lblKm);
            Controls.Add(nudKm);
            Controls.Add(grpFiyat);
            Controls.Add(btnKirala);
            Controls.Add(btnIptal);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "KiralamaForm";
            Text = "Yeni Kiralama";
            ((System.ComponentModel.ISupportInitialize)nudGun).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).EndInit();
            grpFiyat.ResumeLayout(false);
            grpFiyat.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblArac;
        private ComboBox cmbArac;
        private Label lblKampanya;
        private Label lblPaket;
        private ComboBox cmbPaket;
        private Label lblPaketAciklama;
        private Label lblKaskoSec;
        private ComboBox cmbKasko;
        private Label lblKaskoAciklama;
        private Label lblGun;
        private NumericUpDown nudGun;
        private Label lblKm;
        private NumericUpDown nudKm;
        private GroupBox grpFiyat;
        private Label lblBaslikKira;
        private Label lblKira;
        private Label lblBaslikIndirim;
        private Label lblIndirim;
        private Label lblBaslikKmAsim;
        private Label lblKmAsim;
        private Label lblBaslikKasko;
        private Label lblKasko;
        private Label lblBaslikKdv;
        private Label lblKdv;
        private Label lblBaslikToplam;
        private Label lblToplam;
        private Label lblNot;
        private Button btnKirala;
        private Button btnIptal;
    }
}
