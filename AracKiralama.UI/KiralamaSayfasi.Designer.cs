namespace AracKiralama.UI
{
    partial class KiralamaSayfasi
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            btnYeniKiralama = new Button();
            btnTeslimAl = new Button();
            btnOdemeAl = new Button();
            btnIptalEt = new Button();
            chkAcik = new CheckBox();
            dgvKiralamalar = new DataGridView();
            grpDetay = new GroupBox();
            lblDetayBaslik = new Label();
            lblDetayPaket = new Label();
            lblKiraBaslik = new Label();
            lblKira = new Label();
            lblKampanyaBaslik = new Label();
            lblKampanya = new Label();
            lblMusteriIndirimiBaslik = new Label();
            lblMusteriIndirimi = new Label();
            lblKmAsimBaslik = new Label();
            lblKmAsim = new Label();
            lblKaskoBaslik = new Label();
            lblKasko = new Label();
            lblGecikmeBaslik = new Label();
            lblGecikme = new Label();
            lblHasarBaslik = new Label();
            lblHasar = new Label();
            lblKdvBaslik = new Label();
            lblKdv = new Label();
            lblToplamBaslik = new Label();
            lblToplam = new Label();
            lblDetayDurum = new Label();
            colNo = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colPlaka = new DataGridViewTextBoxColumn();
            colGun = new DataGridViewTextBoxColumn();
            colTeslim = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).BeginInit();
            grpDetay.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(22, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Kiralamalar";
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslik.AutoSize = true;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(25, 50);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Kiralama başlatma, teslim alma ve ödeme";
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.AutoSize = true;
            // 
            // btnYeniKiralama
            // 
            btnYeniKiralama.Location = new Point(24, 82);
            btnYeniKiralama.Name = "btnYeniKiralama";
            btnYeniKiralama.Size = new Size(150, 36);
            btnYeniKiralama.TabIndex = 2;
            btnYeniKiralama.BackColor = Color.FromArgb(22, 163, 74);
            btnYeniKiralama.Cursor = Cursors.Hand;
            btnYeniKiralama.FlatAppearance.BorderSize = 0;
            btnYeniKiralama.FlatStyle = FlatStyle.Flat;
            btnYeniKiralama.ForeColor = Color.White;
            btnYeniKiralama.Text = "+ Yeni Kiralama";
            btnYeniKiralama.UseVisualStyleBackColor = false;
            btnYeniKiralama.Click += btnYeniKiralama_Click;
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.Location = new Point(182, 82);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(140, 36);
            btnTeslimAl.TabIndex = 3;
            btnTeslimAl.BackColor = Color.FromArgb(13, 148, 136);
            btnTeslimAl.Cursor = Cursors.Hand;
            btnTeslimAl.FlatAppearance.BorderSize = 0;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.Text = "Aracı Teslim Al";
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.Location = new Point(330, 82);
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.Size = new Size(120, 36);
            btnOdemeAl.TabIndex = 4;
            btnOdemeAl.BackColor = Color.FromArgb(37, 99, 235);
            btnOdemeAl.Cursor = Cursors.Hand;
            btnOdemeAl.FlatAppearance.BorderSize = 0;
            btnOdemeAl.FlatStyle = FlatStyle.Flat;
            btnOdemeAl.ForeColor = Color.White;
            btnOdemeAl.Text = "Ödeme Al";
            btnOdemeAl.UseVisualStyleBackColor = false;
            btnOdemeAl.Click += btnOdemeAl_Click;
            // 
            // btnIptalEt
            // 
            btnIptalEt.Location = new Point(458, 82);
            btnIptalEt.Name = "btnIptalEt";
            btnIptalEt.Size = new Size(110, 36);
            btnIptalEt.TabIndex = 5;
            btnIptalEt.BackColor = Color.FromArgb(220, 38, 38);
            btnIptalEt.Cursor = Cursors.Hand;
            btnIptalEt.FlatAppearance.BorderSize = 0;
            btnIptalEt.FlatStyle = FlatStyle.Flat;
            btnIptalEt.ForeColor = Color.White;
            btnIptalEt.Text = "İptal Et";
            btnIptalEt.UseVisualStyleBackColor = false;
            btnIptalEt.Click += btnIptalEt_Click;
            // 
            // chkAcik
            // 
            chkAcik.Location = new Point(588, 90);
            chkAcik.Name = "chkAcik";
            chkAcik.TabIndex = 6;
            chkAcik.AutoSize = true;
            chkAcik.Text = "Sadece açık kiralamalar";
            chkAcik.CheckedChanged += chkAcik_CheckedChanged;
            // 
            // dgvKiralamalar
            // 
            dgvKiralamalar.Columns.AddRange(new DataGridViewColumn[] { colNo, colMusteri, colPlaka, colGun, colTeslim, colTutar, colDurum });
            dgvKiralamalar.Location = new Point(24, 132);
            dgvKiralamalar.Name = "dgvKiralamalar";
            dgvKiralamalar.Size = new Size(610, 564);
            dgvKiralamalar.TabIndex = 7;
            dgvKiralamalar.AllowUserToAddRows = false;
            dgvKiralamalar.AllowUserToDeleteRows = false;
            dgvKiralamalar.AllowUserToResizeRows = false;
            dgvKiralamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKiralamalar.BackgroundColor = Color.White;
            dgvKiralamalar.BorderStyle = BorderStyle.None;
            dgvKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKiralamalar.MultiSelect = false;
            dgvKiralamalar.ReadOnly = true;
            dgvKiralamalar.RowHeadersVisible = false;
            dgvKiralamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKiralamalar.CurrentCellChanged += dgvKiralamalar_CurrentCellChanged;
            dgvKiralamalar.CellFormatting += dgvKiralamalar_CellFormatting;
            // 
            // colNo
            // 
            colNo.DataPropertyName = "KiralamaNo";
            colNo.FillWeight = 28F;
            colNo.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colNo.HeaderText = "No";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colMusteri
            // 
            colMusteri.DataPropertyName = "MusteriAdi";
            colMusteri.FillWeight = 130F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            // 
            // colPlaka
            // 
            colPlaka.DataPropertyName = "AracPlaka";
            colPlaka.FillWeight = 70F;
            colPlaka.HeaderText = "Plaka";
            colPlaka.Name = "colPlaka";
            colPlaka.ReadOnly = true;
            // 
            // colGun
            // 
            colGun.DataPropertyName = "GunSayisi";
            colGun.FillWeight = 34F;
            colGun.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colGun.HeaderText = "Gün";
            colGun.Name = "colGun";
            colGun.ReadOnly = true;
            colGun.DefaultCellStyle.Format = "N0";
            colGun.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colTeslim
            // 
            colTeslim.DataPropertyName = "PlanlananTeslimTarihi";
            colTeslim.FillWeight = 70F;
            colTeslim.HeaderText = "Plan. Teslim";
            colTeslim.Name = "colTeslim";
            colTeslim.ReadOnly = true;
            colTeslim.DefaultCellStyle.Format = "dd.MM.yyyy";
            // 
            // colTutar
            // 
            colTutar.DataPropertyName = "OdenecekTutar";
            colTutar.FillWeight = 75F;
            colTutar.HeaderText = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.ReadOnly = true;
            colTutar.DefaultCellStyle.Format = "C2";
            colTutar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumMetni";
            colDurum.FillWeight = 85F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // grpDetay
            // 
            grpDetay.Location = new Point(650, 126);
            grpDetay.Name = "grpDetay";
            grpDetay.Size = new Size(316, 412);
            grpDetay.TabIndex = 8;
            grpDetay.Text = "Ücret Detayı";
            grpDetay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpDetay.BackColor = Color.White;
            // 
            // lblDetayBaslik
            // 
            lblDetayBaslik.Location = new Point(14, 28);
            lblDetayBaslik.Name = "lblDetayBaslik";
            lblDetayBaslik.Size = new Size(288, 44);
            lblDetayBaslik.TabIndex = 9;
            lblDetayBaslik.Text = "-";
            lblDetayBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetayBaslik.ForeColor = Color.FromArgb(13, 148, 136);
            // 
            // lblDetayPaket
            // 
            lblDetayPaket.Location = new Point(14, 74);
            lblDetayPaket.Name = "lblDetayPaket";
            lblDetayPaket.Size = new Size(288, 20);
            lblDetayPaket.TabIndex = 10;
            lblDetayPaket.Text = "-";
            lblDetayPaket.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetayPaket.Font = new Font("Segoe UI", 9F);
            lblDetayPaket.AutoEllipsis = true;
            // 
            // lblKiraBaslik
            // 
            lblKiraBaslik.Location = new Point(14, 108);
            lblKiraBaslik.Name = "lblKiraBaslik";
            lblKiraBaslik.TabIndex = 11;
            lblKiraBaslik.Text = "Kira bedeli:";
            lblKiraBaslik.AutoSize = true;
            // 
            // lblKira
            // 
            lblKira.Location = new Point(160, 108);
            lblKira.Name = "lblKira";
            lblKira.Size = new Size(142, 20);
            lblKira.TabIndex = 12;
            lblKira.Text = "-";
            lblKira.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKampanyaBaslik
            // 
            lblKampanyaBaslik.Location = new Point(14, 135);
            lblKampanyaBaslik.Name = "lblKampanyaBaslik";
            lblKampanyaBaslik.TabIndex = 13;
            lblKampanyaBaslik.Text = "Kampanya indirimi:";
            lblKampanyaBaslik.AutoSize = true;
            // 
            // lblKampanya
            // 
            lblKampanya.Location = new Point(160, 135);
            lblKampanya.Name = "lblKampanya";
            lblKampanya.Size = new Size(142, 20);
            lblKampanya.TabIndex = 14;
            lblKampanya.Text = "-";
            lblKampanya.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMusteriIndirimiBaslik
            // 
            lblMusteriIndirimiBaslik.Location = new Point(14, 162);
            lblMusteriIndirimiBaslik.Name = "lblMusteriIndirimiBaslik";
            lblMusteriIndirimiBaslik.TabIndex = 15;
            lblMusteriIndirimiBaslik.Text = "Müşteri indirimi:";
            lblMusteriIndirimiBaslik.AutoSize = true;
            // 
            // lblMusteriIndirimi
            // 
            lblMusteriIndirimi.Location = new Point(160, 162);
            lblMusteriIndirimi.Name = "lblMusteriIndirimi";
            lblMusteriIndirimi.Size = new Size(142, 20);
            lblMusteriIndirimi.TabIndex = 16;
            lblMusteriIndirimi.Text = "-";
            lblMusteriIndirimi.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKmAsimBaslik
            // 
            lblKmAsimBaslik.Location = new Point(14, 189);
            lblKmAsimBaslik.Name = "lblKmAsimBaslik";
            lblKmAsimBaslik.TabIndex = 17;
            lblKmAsimBaslik.Text = "Km aşım bedeli:";
            lblKmAsimBaslik.AutoSize = true;
            // 
            // lblKmAsim
            // 
            lblKmAsim.Location = new Point(160, 189);
            lblKmAsim.Name = "lblKmAsim";
            lblKmAsim.Size = new Size(142, 20);
            lblKmAsim.TabIndex = 18;
            lblKmAsim.Text = "-";
            lblKmAsim.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKaskoBaslik
            // 
            lblKaskoBaslik.Location = new Point(14, 216);
            lblKaskoBaslik.Name = "lblKaskoBaslik";
            lblKaskoBaslik.TabIndex = 19;
            lblKaskoBaslik.Text = "Kasko bedeli:";
            lblKaskoBaslik.AutoSize = true;
            // 
            // lblKasko
            // 
            lblKasko.Location = new Point(160, 216);
            lblKasko.Name = "lblKasko";
            lblKasko.Size = new Size(142, 20);
            lblKasko.TabIndex = 20;
            lblKasko.Text = "-";
            lblKasko.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGecikmeBaslik
            // 
            lblGecikmeBaslik.Location = new Point(14, 243);
            lblGecikmeBaslik.Name = "lblGecikmeBaslik";
            lblGecikmeBaslik.TabIndex = 21;
            lblGecikmeBaslik.Text = "Gecikme bedeli:";
            lblGecikmeBaslik.AutoSize = true;
            // 
            // lblGecikme
            // 
            lblGecikme.Location = new Point(160, 243);
            lblGecikme.Name = "lblGecikme";
            lblGecikme.Size = new Size(142, 20);
            lblGecikme.TabIndex = 22;
            lblGecikme.Text = "-";
            lblGecikme.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblHasarBaslik
            // 
            lblHasarBaslik.Location = new Point(14, 270);
            lblHasarBaslik.Name = "lblHasarBaslik";
            lblHasarBaslik.TabIndex = 23;
            lblHasarBaslik.Text = "Hasar payı:";
            lblHasarBaslik.AutoSize = true;
            // 
            // lblHasar
            // 
            lblHasar.Location = new Point(160, 270);
            lblHasar.Name = "lblHasar";
            lblHasar.Size = new Size(142, 20);
            lblHasar.TabIndex = 24;
            lblHasar.Text = "-";
            lblHasar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKdvBaslik
            // 
            lblKdvBaslik.Location = new Point(14, 297);
            lblKdvBaslik.Name = "lblKdvBaslik";
            lblKdvBaslik.TabIndex = 25;
            lblKdvBaslik.Text = "KDV (%20):";
            lblKdvBaslik.AutoSize = true;
            // 
            // lblKdv
            // 
            lblKdv.Location = new Point(160, 297);
            lblKdv.Name = "lblKdv";
            lblKdv.Size = new Size(142, 20);
            lblKdv.TabIndex = 26;
            lblKdv.Text = "-";
            lblKdv.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.Location = new Point(14, 340);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.TabIndex = 27;
            lblToplamBaslik.Text = "TOPLAM";
            lblToplamBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblToplamBaslik.AutoSize = true;
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(120, 336);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(182, 28);
            lblToplam.TabIndex = 28;
            lblToplam.Text = "-";
            lblToplam.TextAlign = ContentAlignment.MiddleRight;
            lblToplam.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(13, 148, 136);
            // 
            // lblDetayDurum
            // 
            lblDetayDurum.Location = new Point(14, 376);
            lblDetayDurum.Name = "lblDetayDurum";
            lblDetayDurum.Size = new Size(288, 20);
            lblDetayDurum.TabIndex = 29;
            lblDetayDurum.Text = "-";
            lblDetayDurum.ForeColor = Color.FromArgb(100, 116, 139);
            lblDetayDurum.Font = new Font("Segoe UI", 9F);
            grpDetay.Controls.Add(lblDetayBaslik);
            grpDetay.Controls.Add(lblDetayPaket);
            grpDetay.Controls.Add(lblKiraBaslik);
            grpDetay.Controls.Add(lblKira);
            grpDetay.Controls.Add(lblKampanyaBaslik);
            grpDetay.Controls.Add(lblKampanya);
            grpDetay.Controls.Add(lblMusteriIndirimiBaslik);
            grpDetay.Controls.Add(lblMusteriIndirimi);
            grpDetay.Controls.Add(lblKmAsimBaslik);
            grpDetay.Controls.Add(lblKmAsim);
            grpDetay.Controls.Add(lblKaskoBaslik);
            grpDetay.Controls.Add(lblKasko);
            grpDetay.Controls.Add(lblGecikmeBaslik);
            grpDetay.Controls.Add(lblGecikme);
            grpDetay.Controls.Add(lblHasarBaslik);
            grpDetay.Controls.Add(lblHasar);
            grpDetay.Controls.Add(lblKdvBaslik);
            grpDetay.Controls.Add(lblKdv);
            grpDetay.Controls.Add(lblToplamBaslik);
            grpDetay.Controls.Add(lblToplam);
            grpDetay.Controls.Add(lblDetayDurum);
            // 
            // KiralamaSayfasi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(btnYeniKiralama);
            Controls.Add(btnTeslimAl);
            Controls.Add(btnOdemeAl);
            Controls.Add(btnIptalEt);
            Controls.Add(chkAcik);
            Controls.Add(dgvKiralamalar);
            Controls.Add(grpDetay);
            Font = new Font("Segoe UI", 9.75F);
            Name = "KiralamaSayfasi";
            Size = new Size(990, 720);
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).EndInit();
            grpDetay.ResumeLayout(false);
            grpDetay.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnYeniKiralama;
        private Button btnTeslimAl;
        private Button btnOdemeAl;
        private Button btnIptalEt;
        private CheckBox chkAcik;
        private DataGridView dgvKiralamalar;
        private GroupBox grpDetay;
        private Label lblDetayBaslik;
        private Label lblDetayPaket;
        private Label lblKiraBaslik;
        private Label lblKira;
        private Label lblKampanyaBaslik;
        private Label lblKampanya;
        private Label lblMusteriIndirimiBaslik;
        private Label lblMusteriIndirimi;
        private Label lblKmAsimBaslik;
        private Label lblKmAsim;
        private Label lblKaskoBaslik;
        private Label lblKasko;
        private Label lblGecikmeBaslik;
        private Label lblGecikme;
        private Label lblHasarBaslik;
        private Label lblHasar;
        private Label lblKdvBaslik;
        private Label lblKdv;
        private Label lblToplamBaslik;
        private Label lblToplam;
        private Label lblDetayDurum;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colPlaka;
        private DataGridViewTextBoxColumn colGun;
        private DataGridViewTextBoxColumn colTeslim;
        private DataGridViewTextBoxColumn colTutar;
        private DataGridViewTextBoxColumn colDurum;
    }
}
