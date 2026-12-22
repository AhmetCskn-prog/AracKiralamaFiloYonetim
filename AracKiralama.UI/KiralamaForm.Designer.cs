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
            lblMusteriBilgi = new Label();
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
            lblKiraBaslik = new Label();
            lblKira = new Label();
            lblKampanyaTutarBaslik = new Label();
            lblKampanyaTutar = new Label();
            lblMusteriIndirimiBaslik = new Label();
            lblMusteriIndirimi = new Label();
            lblKmAsimBaslik = new Label();
            lblKmAsim = new Label();
            lblKaskoBaslik = new Label();
            lblKasko = new Label();
            lblKdvBaslik = new Label();
            lblKdv = new Label();
            lblToplamBaslik = new Label();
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
            cmbMusteri.SelectedIndexChanged += SecimDegisti;
            // 
            // lblMusteriBilgi
            // 
            lblMusteriBilgi.Location = new Point(140, 49);
            lblMusteriBilgi.Name = "lblMusteriBilgi";
            lblMusteriBilgi.Size = new Size(330, 18);
            lblMusteriBilgi.TabIndex = 2;
            lblMusteriBilgi.Text = "-";
            lblMusteriBilgi.ForeColor = Color.FromArgb(22, 163, 74);
            lblMusteriBilgi.Font = new Font("Segoe UI", 9F);
            lblMusteriBilgi.AutoEllipsis = true;
            // 
            // lblArac
            // 
            lblArac.Location = new Point(20, 81);
            lblArac.Name = "lblArac";
            lblArac.TabIndex = 3;
            lblArac.Text = "Araç:";
            lblArac.AutoSize = true;
            // 
            // cmbArac
            // 
            cmbArac.Location = new Point(140, 78);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(330, 25);
            cmbArac.TabIndex = 4;
            cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.SelectedIndexChanged += SecimDegisti;
            // 
            // lblKampanya
            // 
            lblKampanya.Location = new Point(140, 107);
            lblKampanya.Name = "lblKampanya";
            lblKampanya.Size = new Size(330, 18);
            lblKampanya.TabIndex = 5;
            lblKampanya.Text = "-";
            lblKampanya.ForeColor = Color.FromArgb(22, 163, 74);
            lblKampanya.Font = new Font("Segoe UI", 9F);
            lblKampanya.AutoEllipsis = true;
            // 
            // lblPaket
            // 
            lblPaket.Location = new Point(20, 139);
            lblPaket.Name = "lblPaket";
            lblPaket.TabIndex = 6;
            lblPaket.Text = "Kiralama paketi:";
            lblPaket.AutoSize = true;
            // 
            // cmbPaket
            // 
            cmbPaket.Location = new Point(140, 136);
            cmbPaket.Name = "cmbPaket";
            cmbPaket.Size = new Size(330, 25);
            cmbPaket.TabIndex = 7;
            cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaket.SelectedIndexChanged += SecimDegisti;
            // 
            // lblPaketAciklama
            // 
            lblPaketAciklama.Location = new Point(140, 165);
            lblPaketAciklama.Name = "lblPaketAciklama";
            lblPaketAciklama.Size = new Size(330, 18);
            lblPaketAciklama.TabIndex = 8;
            lblPaketAciklama.Text = "-";
            lblPaketAciklama.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaketAciklama.Font = new Font("Segoe UI", 9F);
            lblPaketAciklama.AutoEllipsis = true;
            // 
            // lblKaskoSec
            // 
            lblKaskoSec.Location = new Point(20, 197);
            lblKaskoSec.Name = "lblKaskoSec";
            lblKaskoSec.TabIndex = 9;
            lblKaskoSec.Text = "Kasko paketi:";
            lblKaskoSec.AutoSize = true;
            // 
            // cmbKasko
            // 
            cmbKasko.Location = new Point(140, 194);
            cmbKasko.Name = "cmbKasko";
            cmbKasko.Size = new Size(330, 25);
            cmbKasko.TabIndex = 10;
            cmbKasko.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKasko.SelectedIndexChanged += SecimDegisti;
            // 
            // lblKaskoAciklama
            // 
            lblKaskoAciklama.Location = new Point(140, 223);
            lblKaskoAciklama.Name = "lblKaskoAciklama";
            lblKaskoAciklama.Size = new Size(330, 34);
            lblKaskoAciklama.TabIndex = 11;
            lblKaskoAciklama.Text = "-";
            lblKaskoAciklama.ForeColor = Color.FromArgb(100, 116, 139);
            lblKaskoAciklama.Font = new Font("Segoe UI", 9F);
            // 
            // lblGun
            // 
            lblGun.Location = new Point(20, 271);
            lblGun.Name = "lblGun";
            lblGun.TabIndex = 12;
            lblGun.Text = "Gün sayısı:";
            lblGun.AutoSize = true;
            // 
            // nudGun
            // 
            nudGun.Location = new Point(140, 268);
            nudGun.Name = "nudGun";
            nudGun.Size = new Size(120, 25);
            nudGun.TabIndex = 13;
            nudGun.Maximum = new decimal(365);
            nudGun.Minimum = new decimal(1);
            nudGun.Value = new decimal(1);
            nudGun.ValueChanged += SecimDegisti;
            // 
            // lblKm
            // 
            lblKm.Location = new Point(20, 307);
            lblKm.Name = "lblKm";
            lblKm.TabIndex = 14;
            lblKm.Text = "Tahmini km:";
            lblKm.AutoSize = true;
            // 
            // nudKm
            // 
            nudKm.Location = new Point(140, 304);
            nudKm.Name = "nudKm";
            nudKm.Size = new Size(120, 25);
            nudKm.TabIndex = 15;
            nudKm.Maximum = new decimal(200000);
            nudKm.Minimum = new decimal(0);
            nudKm.Value = new decimal(100);
            nudKm.ThousandsSeparator = true;
            nudKm.ValueChanged += SecimDegisti;
            // 
            // grpFiyat
            // 
            grpFiyat.Location = new Point(490, 14);
            grpFiyat.Name = "grpFiyat";
            grpFiyat.Size = new Size(294, 304);
            grpFiyat.TabIndex = 16;
            grpFiyat.Text = "Tahmini Fiyat";
            grpFiyat.BackColor = Color.FromArgb(248, 250, 252);
            // 
            // lblKiraBaslik
            // 
            lblKiraBaslik.Location = new Point(14, 32);
            lblKiraBaslik.Name = "lblKiraBaslik";
            lblKiraBaslik.TabIndex = 17;
            lblKiraBaslik.Text = "Kira bedeli:";
            lblKiraBaslik.AutoSize = true;
            // 
            // lblKira
            // 
            lblKira.Location = new Point(150, 32);
            lblKira.Name = "lblKira";
            lblKira.Size = new Size(130, 20);
            lblKira.TabIndex = 18;
            lblKira.Text = "-";
            lblKira.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKampanyaTutarBaslik
            // 
            lblKampanyaTutarBaslik.Location = new Point(14, 60);
            lblKampanyaTutarBaslik.Name = "lblKampanyaTutarBaslik";
            lblKampanyaTutarBaslik.TabIndex = 19;
            lblKampanyaTutarBaslik.Text = "Kampanya indirimi:";
            lblKampanyaTutarBaslik.AutoSize = true;
            // 
            // lblKampanyaTutar
            // 
            lblKampanyaTutar.Location = new Point(150, 60);
            lblKampanyaTutar.Name = "lblKampanyaTutar";
            lblKampanyaTutar.Size = new Size(130, 20);
            lblKampanyaTutar.TabIndex = 20;
            lblKampanyaTutar.Text = "-";
            lblKampanyaTutar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMusteriIndirimiBaslik
            // 
            lblMusteriIndirimiBaslik.Location = new Point(14, 88);
            lblMusteriIndirimiBaslik.Name = "lblMusteriIndirimiBaslik";
            lblMusteriIndirimiBaslik.TabIndex = 21;
            lblMusteriIndirimiBaslik.Text = "Müşteri indirimi:";
            lblMusteriIndirimiBaslik.AutoSize = true;
            // 
            // lblMusteriIndirimi
            // 
            lblMusteriIndirimi.Location = new Point(150, 88);
            lblMusteriIndirimi.Name = "lblMusteriIndirimi";
            lblMusteriIndirimi.Size = new Size(130, 20);
            lblMusteriIndirimi.TabIndex = 22;
            lblMusteriIndirimi.Text = "-";
            lblMusteriIndirimi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKmAsimBaslik
            // 
            lblKmAsimBaslik.Location = new Point(14, 116);
            lblKmAsimBaslik.Name = "lblKmAsimBaslik";
            lblKmAsimBaslik.TabIndex = 23;
            lblKmAsimBaslik.Text = "Km aşım bedeli:";
            lblKmAsimBaslik.AutoSize = true;
            // 
            // lblKmAsim
            // 
            lblKmAsim.Location = new Point(150, 116);
            lblKmAsim.Name = "lblKmAsim";
            lblKmAsim.Size = new Size(130, 20);
            lblKmAsim.TabIndex = 24;
            lblKmAsim.Text = "-";
            lblKmAsim.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKaskoBaslik
            // 
            lblKaskoBaslik.Location = new Point(14, 144);
            lblKaskoBaslik.Name = "lblKaskoBaslik";
            lblKaskoBaslik.TabIndex = 25;
            lblKaskoBaslik.Text = "Kasko bedeli:";
            lblKaskoBaslik.AutoSize = true;
            // 
            // lblKasko
            // 
            lblKasko.Location = new Point(150, 144);
            lblKasko.Name = "lblKasko";
            lblKasko.Size = new Size(130, 20);
            lblKasko.TabIndex = 26;
            lblKasko.Text = "-";
            lblKasko.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKdvBaslik
            // 
            lblKdvBaslik.Location = new Point(14, 172);
            lblKdvBaslik.Name = "lblKdvBaslik";
            lblKdvBaslik.TabIndex = 27;
            lblKdvBaslik.Text = "KDV (%20):";
            lblKdvBaslik.AutoSize = true;
            // 
            // lblKdv
            // 
            lblKdv.Location = new Point(150, 172);
            lblKdv.Name = "lblKdv";
            lblKdv.Size = new Size(130, 20);
            lblKdv.TabIndex = 28;
            lblKdv.Text = "-";
            lblKdv.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.Location = new Point(14, 210);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.TabIndex = 29;
            lblToplamBaslik.Text = "TOPLAM:";
            lblToplamBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblToplamBaslik.AutoSize = true;
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(110, 208);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(170, 26);
            lblToplam.TabIndex = 30;
            lblToplam.Text = "-";
            lblToplam.TextAlign = ContentAlignment.MiddleRight;
            lblToplam.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(13, 148, 136);
            // 
            // lblNot
            // 
            lblNot.Location = new Point(14, 252);
            lblNot.Name = "lblNot";
            lblNot.TabIndex = 31;
            lblNot.Text = "Kesin tutar, araç teslim alınırken gerçek\nkilometre, gecikme ve hasara göre hesaplanır.";
            lblNot.ForeColor = Color.FromArgb(100, 116, 139);
            lblNot.Font = new Font("Segoe UI", 8.5F);
            lblNot.AutoSize = true;
            // 
            // btnKirala
            // 
            btnKirala.Location = new Point(490, 350);
            btnKirala.Name = "btnKirala";
            btnKirala.Size = new Size(180, 40);
            btnKirala.TabIndex = 32;
            btnKirala.BackColor = Color.FromArgb(22, 163, 74);
            btnKirala.Cursor = Cursors.Hand;
            btnKirala.FlatAppearance.BorderSize = 0;
            btnKirala.FlatStyle = FlatStyle.Flat;
            btnKirala.ForeColor = Color.White;
            btnKirala.Text = "Kiralamayı Başlat";
            btnKirala.UseVisualStyleBackColor = false;
            btnKirala.Click += btnKirala_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(684, 350);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(100, 40);
            btnIptal.TabIndex = 33;
            btnIptal.BackColor = Color.FromArgb(51, 65, 85);
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.ForeColor = Color.White;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            grpFiyat.Controls.Add(lblKiraBaslik);
            grpFiyat.Controls.Add(lblKira);
            grpFiyat.Controls.Add(lblKampanyaTutarBaslik);
            grpFiyat.Controls.Add(lblKampanyaTutar);
            grpFiyat.Controls.Add(lblMusteriIndirimiBaslik);
            grpFiyat.Controls.Add(lblMusteriIndirimi);
            grpFiyat.Controls.Add(lblKmAsimBaslik);
            grpFiyat.Controls.Add(lblKmAsim);
            grpFiyat.Controls.Add(lblKaskoBaslik);
            grpFiyat.Controls.Add(lblKasko);
            grpFiyat.Controls.Add(lblKdvBaslik);
            grpFiyat.Controls.Add(lblKdv);
            grpFiyat.Controls.Add(lblToplamBaslik);
            grpFiyat.Controls.Add(lblToplam);
            grpFiyat.Controls.Add(lblNot);
            // 
            // KiralamaForm
            // 
            AcceptButton = btnKirala;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            BackColor = Color.White;
            ClientSize = new Size(800, 410);
            Controls.Add(lblMusteri);
            Controls.Add(cmbMusteri);
            Controls.Add(lblMusteriBilgi);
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
        private Label lblMusteriBilgi;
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
        private Label lblKiraBaslik;
        private Label lblKira;
        private Label lblKampanyaTutarBaslik;
        private Label lblKampanyaTutar;
        private Label lblMusteriIndirimiBaslik;
        private Label lblMusteriIndirimi;
        private Label lblKmAsimBaslik;
        private Label lblKmAsim;
        private Label lblKaskoBaslik;
        private Label lblKasko;
        private Label lblKdvBaslik;
        private Label lblKdv;
        private Label lblToplamBaslik;
        private Label lblToplam;
        private Label lblNot;
        private Button btnKirala;
        private Button btnIptal;
    }
}
