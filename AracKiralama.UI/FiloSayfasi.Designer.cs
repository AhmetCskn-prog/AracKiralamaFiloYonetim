namespace AracKiralama.UI
{
    partial class FiloSayfasi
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
            pnlKartToplam = new Panel();
            lblToplamBaslik = new Label();
            lblToplamDeger = new Label();
            pnlKartMusait = new Panel();
            lblMusaitBaslik = new Label();
            lblMusaitDeger = new Label();
            pnlKartKirada = new Panel();
            lblKiradaBaslik = new Label();
            lblKiradaDeger = new Label();
            pnlKartBakimda = new Panel();
            lblBakimdaBaslik = new Label();
            lblBakimdaDeger = new Label();
            pnlKartGelir = new Panel();
            lblGelirBaslik = new Label();
            lblGelirDeger = new Label();
            lblAra = new Label();
            txtAra = new TextBox();
            chkMusait = new CheckBox();
            btnAracEkle = new Button();
            btnBakimaAl = new Button();
            btnBakimdanCikar = new Button();
            btnAracSil = new Button();
            dgvAraclar = new DataGridView();
            lblUcret = new Label();
            nudUcret = new NumericUpDown();
            btnUcretGuncelle = new Button();
            lblRenkler = new Label();
            colPlaka = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colMarka = new DataGridViewTextBoxColumn();
            colModel = new DataGridViewTextBoxColumn();
            colYil = new DataGridViewTextBoxColumn();
            colKm = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            colOzellik = new DataGridViewTextBoxColumn();
            colBakim = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            pnlKartToplam.SuspendLayout();
            pnlKartMusait.SuspendLayout();
            pnlKartKirada.SuspendLayout();
            pnlKartBakimda.SuspendLayout();
            pnlKartGelir.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(22, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Filo";
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslik.AutoSize = true;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(25, 50);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Araçların anlık durumu ve bakım takibi";
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.AutoSize = true;
            // 
            // pnlKartToplam
            // 
            pnlKartToplam.Location = new Point(24, 82);
            pnlKartToplam.Name = "pnlKartToplam";
            pnlKartToplam.Size = new Size(178, 76);
            pnlKartToplam.TabIndex = 2;
            pnlKartToplam.BackColor = Color.FromArgb(37, 99, 235);
            // 
            // lblToplamBaslik
            // 
            lblToplamBaslik.Location = new Point(13, 10);
            lblToplamBaslik.Name = "lblToplamBaslik";
            lblToplamBaslik.TabIndex = 3;
            lblToplamBaslik.Text = "Toplam Araç";
            lblToplamBaslik.ForeColor = Color.White;
            lblToplamBaslik.Font = new Font("Segoe UI", 9.5F);
            lblToplamBaslik.AutoSize = true;
            // 
            // lblToplamDeger
            // 
            lblToplamDeger.Location = new Point(11, 32);
            lblToplamDeger.Name = "lblToplamDeger";
            lblToplamDeger.TabIndex = 4;
            lblToplamDeger.Text = "0";
            lblToplamDeger.ForeColor = Color.White;
            lblToplamDeger.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblToplamDeger.AutoSize = true;
            // 
            // pnlKartMusait
            // 
            pnlKartMusait.Location = new Point(215, 82);
            pnlKartMusait.Name = "pnlKartMusait";
            pnlKartMusait.Size = new Size(178, 76);
            pnlKartMusait.TabIndex = 5;
            pnlKartMusait.BackColor = Color.FromArgb(22, 163, 74);
            // 
            // lblMusaitBaslik
            // 
            lblMusaitBaslik.Location = new Point(13, 10);
            lblMusaitBaslik.Name = "lblMusaitBaslik";
            lblMusaitBaslik.TabIndex = 6;
            lblMusaitBaslik.Text = "Müsait";
            lblMusaitBaslik.ForeColor = Color.White;
            lblMusaitBaslik.Font = new Font("Segoe UI", 9.5F);
            lblMusaitBaslik.AutoSize = true;
            // 
            // lblMusaitDeger
            // 
            lblMusaitDeger.Location = new Point(11, 32);
            lblMusaitDeger.Name = "lblMusaitDeger";
            lblMusaitDeger.TabIndex = 7;
            lblMusaitDeger.Text = "0";
            lblMusaitDeger.ForeColor = Color.White;
            lblMusaitDeger.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMusaitDeger.AutoSize = true;
            // 
            // pnlKartKirada
            // 
            pnlKartKirada.Location = new Point(406, 82);
            pnlKartKirada.Name = "pnlKartKirada";
            pnlKartKirada.Size = new Size(178, 76);
            pnlKartKirada.TabIndex = 8;
            pnlKartKirada.BackColor = Color.FromArgb(234, 88, 12);
            // 
            // lblKiradaBaslik
            // 
            lblKiradaBaslik.Location = new Point(13, 10);
            lblKiradaBaslik.Name = "lblKiradaBaslik";
            lblKiradaBaslik.TabIndex = 9;
            lblKiradaBaslik.Text = "Kirada";
            lblKiradaBaslik.ForeColor = Color.White;
            lblKiradaBaslik.Font = new Font("Segoe UI", 9.5F);
            lblKiradaBaslik.AutoSize = true;
            // 
            // lblKiradaDeger
            // 
            lblKiradaDeger.Location = new Point(11, 32);
            lblKiradaDeger.Name = "lblKiradaDeger";
            lblKiradaDeger.TabIndex = 10;
            lblKiradaDeger.Text = "0";
            lblKiradaDeger.ForeColor = Color.White;
            lblKiradaDeger.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblKiradaDeger.AutoSize = true;
            // 
            // pnlKartBakimda
            // 
            pnlKartBakimda.Location = new Point(597, 82);
            pnlKartBakimda.Name = "pnlKartBakimda";
            pnlKartBakimda.Size = new Size(178, 76);
            pnlKartBakimda.TabIndex = 11;
            pnlKartBakimda.BackColor = Color.FromArgb(100, 116, 139);
            // 
            // lblBakimdaBaslik
            // 
            lblBakimdaBaslik.Location = new Point(13, 10);
            lblBakimdaBaslik.Name = "lblBakimdaBaslik";
            lblBakimdaBaslik.TabIndex = 12;
            lblBakimdaBaslik.Text = "Bakımda";
            lblBakimdaBaslik.ForeColor = Color.White;
            lblBakimdaBaslik.Font = new Font("Segoe UI", 9.5F);
            lblBakimdaBaslik.AutoSize = true;
            // 
            // lblBakimdaDeger
            // 
            lblBakimdaDeger.Location = new Point(11, 32);
            lblBakimdaDeger.Name = "lblBakimdaDeger";
            lblBakimdaDeger.TabIndex = 13;
            lblBakimdaDeger.Text = "0";
            lblBakimdaDeger.ForeColor = Color.White;
            lblBakimdaDeger.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblBakimdaDeger.AutoSize = true;
            // 
            // pnlKartGelir
            // 
            pnlKartGelir.Location = new Point(788, 82);
            pnlKartGelir.Name = "pnlKartGelir";
            pnlKartGelir.Size = new Size(178, 76);
            pnlKartGelir.TabIndex = 14;
            pnlKartGelir.BackColor = Color.FromArgb(13, 148, 136);
            // 
            // lblGelirBaslik
            // 
            lblGelirBaslik.Location = new Point(13, 10);
            lblGelirBaslik.Name = "lblGelirBaslik";
            lblGelirBaslik.TabIndex = 15;
            lblGelirBaslik.Text = "Toplam Gelir";
            lblGelirBaslik.ForeColor = Color.White;
            lblGelirBaslik.Font = new Font("Segoe UI", 9.5F);
            lblGelirBaslik.AutoSize = true;
            // 
            // lblGelirDeger
            // 
            lblGelirDeger.Location = new Point(11, 32);
            lblGelirDeger.Name = "lblGelirDeger";
            lblGelirDeger.TabIndex = 16;
            lblGelirDeger.Text = "0";
            lblGelirDeger.ForeColor = Color.White;
            lblGelirDeger.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGelirDeger.AutoSize = true;
            // 
            // lblAra
            // 
            lblAra.Location = new Point(24, 183);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 17;
            lblAra.Text = "Ara:";
            lblAra.AutoSize = true;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(62, 180);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(204, 25);
            txtAra.TabIndex = 18;
            txtAra.PlaceholderText = "Plaka, marka veya model";
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // chkMusait
            // 
            chkMusait.Location = new Point(282, 182);
            chkMusait.Name = "chkMusait";
            chkMusait.TabIndex = 19;
            chkMusait.AutoSize = true;
            chkMusait.Text = "Sadece müsait araçlar";
            chkMusait.CheckedChanged += chkMusait_CheckedChanged;
            // 
            // btnAracEkle
            // 
            btnAracEkle.Location = new Point(560, 174);
            btnAracEkle.Name = "btnAracEkle";
            btnAracEkle.Size = new Size(100, 34);
            btnAracEkle.TabIndex = 20;
            btnAracEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnAracEkle.Cursor = Cursors.Hand;
            btnAracEkle.FlatAppearance.BorderSize = 0;
            btnAracEkle.FlatStyle = FlatStyle.Flat;
            btnAracEkle.ForeColor = Color.White;
            btnAracEkle.Text = "+ Araç Ekle";
            btnAracEkle.UseVisualStyleBackColor = false;
            btnAracEkle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAracEkle.Click += btnAracEkle_Click;
            // 
            // btnBakimaAl
            // 
            btnBakimaAl.Location = new Point(668, 174);
            btnBakimaAl.Name = "btnBakimaAl";
            btnBakimaAl.Size = new Size(96, 34);
            btnBakimaAl.TabIndex = 21;
            btnBakimaAl.BackColor = Color.FromArgb(51, 65, 85);
            btnBakimaAl.Cursor = Cursors.Hand;
            btnBakimaAl.FlatAppearance.BorderSize = 0;
            btnBakimaAl.FlatStyle = FlatStyle.Flat;
            btnBakimaAl.ForeColor = Color.White;
            btnBakimaAl.Text = "Bakıma Al";
            btnBakimaAl.UseVisualStyleBackColor = false;
            btnBakimaAl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBakimaAl.Click += btnBakimaAl_Click;
            // 
            // btnBakimdanCikar
            // 
            btnBakimdanCikar.Location = new Point(772, 174);
            btnBakimdanCikar.Name = "btnBakimdanCikar";
            btnBakimdanCikar.Size = new Size(110, 34);
            btnBakimdanCikar.TabIndex = 22;
            btnBakimdanCikar.BackColor = Color.FromArgb(51, 65, 85);
            btnBakimdanCikar.Cursor = Cursors.Hand;
            btnBakimdanCikar.FlatAppearance.BorderSize = 0;
            btnBakimdanCikar.FlatStyle = FlatStyle.Flat;
            btnBakimdanCikar.ForeColor = Color.White;
            btnBakimdanCikar.Text = "Bakımdan Çıkar";
            btnBakimdanCikar.UseVisualStyleBackColor = false;
            btnBakimdanCikar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBakimdanCikar.Click += btnBakimdanCikar_Click;
            // 
            // btnAracSil
            // 
            btnAracSil.Location = new Point(890, 174);
            btnAracSil.Name = "btnAracSil";
            btnAracSil.Size = new Size(76, 34);
            btnAracSil.TabIndex = 23;
            btnAracSil.BackColor = Color.FromArgb(220, 38, 38);
            btnAracSil.Cursor = Cursors.Hand;
            btnAracSil.FlatAppearance.BorderSize = 0;
            btnAracSil.FlatStyle = FlatStyle.Flat;
            btnAracSil.ForeColor = Color.White;
            btnAracSil.Text = "Sil";
            btnAracSil.UseVisualStyleBackColor = false;
            btnAracSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAracSil.Click += btnAracSil_Click;
            // 
            // dgvAraclar
            // 
            dgvAraclar.Columns.AddRange(new DataGridViewColumn[] { colPlaka, colTur, colMarka, colModel, colYil, colKm, colUcret, colOzellik, colBakim, colDurum });
            dgvAraclar.Location = new Point(24, 222);
            dgvAraclar.Name = "dgvAraclar";
            dgvAraclar.Size = new Size(942, 434);
            dgvAraclar.TabIndex = 24;
            dgvAraclar.AllowUserToAddRows = false;
            dgvAraclar.AllowUserToDeleteRows = false;
            dgvAraclar.AllowUserToResizeRows = false;
            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAraclar.BackgroundColor = Color.White;
            dgvAraclar.BorderStyle = BorderStyle.None;
            dgvAraclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAraclar.MultiSelect = false;
            dgvAraclar.ReadOnly = true;
            dgvAraclar.RowHeadersVisible = false;
            dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAraclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAraclar.CurrentCellChanged += dgvAraclar_CurrentCellChanged;
            dgvAraclar.CellFormatting += dgvAraclar_CellFormatting;
            // 
            // colPlaka
            // 
            colPlaka.DataPropertyName = "Plaka";
            colPlaka.FillWeight = 80F;
            colPlaka.HeaderText = "Plaka";
            colPlaka.Name = "colPlaka";
            colPlaka.ReadOnly = true;
            // 
            // colTur
            // 
            colTur.DataPropertyName = "TurAdi";
            colTur.FillWeight = 90F;
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.ReadOnly = true;
            // 
            // colMarka
            // 
            colMarka.DataPropertyName = "Marka";
            colMarka.FillWeight = 70F;
            colMarka.HeaderText = "Marka";
            colMarka.Name = "colMarka";
            colMarka.ReadOnly = true;
            // 
            // colModel
            // 
            colModel.DataPropertyName = "Model";
            colModel.FillWeight = 85F;
            colModel.HeaderText = "Model";
            colModel.Name = "colModel";
            colModel.ReadOnly = true;
            // 
            // colYil
            // 
            colYil.DataPropertyName = "Yil";
            colYil.FillWeight = 42F;
            colYil.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colYil.HeaderText = "Yıl";
            colYil.Name = "colYil";
            colYil.ReadOnly = true;
            // 
            // colKm
            // 
            colKm.DataPropertyName = "Kilometre";
            colKm.FillWeight = 62F;
            colKm.HeaderText = "Km";
            colKm.Name = "colKm";
            colKm.ReadOnly = true;
            colKm.DefaultCellStyle.Format = "N0";
            colKm.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colUcret
            // 
            colUcret.DataPropertyName = "GunlukUcret";
            colUcret.FillWeight = 82F;
            colUcret.HeaderText = "Günlük Ücret";
            colUcret.Name = "colUcret";
            colUcret.ReadOnly = true;
            colUcret.DefaultCellStyle.Format = "C0";
            colUcret.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colOzellik
            // 
            colOzellik.DataPropertyName = "OzellikBilgisi";
            colOzellik.FillWeight = 95F;
            colOzellik.HeaderText = "Özellik";
            colOzellik.Name = "colOzellik";
            colOzellik.ReadOnly = true;
            // 
            // colBakim
            // 
            colBakim.DataPropertyName = "BakimaKalanKm";
            colBakim.FillWeight = 72F;
            colBakim.HeaderText = "Bakıma Kalan";
            colBakim.Name = "colBakim";
            colBakim.ReadOnly = true;
            colBakim.DefaultCellStyle.Format = "N0";
            colBakim.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumMetni";
            colDurum.FillWeight = 125F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // lblUcret
            // 
            lblUcret.Location = new Point(24, 677);
            lblUcret.Name = "lblUcret";
            lblUcret.TabIndex = 25;
            lblUcret.Text = "Seçili aracın günlük ücreti (TL):";
            lblUcret.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblUcret.AutoSize = true;
            // 
            // nudUcret
            // 
            nudUcret.Location = new Point(240, 673);
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(120, 25);
            nudUcret.TabIndex = 26;
            nudUcret.Maximum = new decimal(100000);
            nudUcret.Minimum = new decimal(0);
            nudUcret.Value = new decimal(0);
            nudUcret.DecimalPlaces = 2;
            nudUcret.ThousandsSeparator = true;
            nudUcret.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            // 
            // btnUcretGuncelle
            // 
            btnUcretGuncelle.Location = new Point(370, 669);
            btnUcretGuncelle.Name = "btnUcretGuncelle";
            btnUcretGuncelle.Size = new Size(130, 33);
            btnUcretGuncelle.TabIndex = 27;
            btnUcretGuncelle.BackColor = Color.FromArgb(13, 148, 136);
            btnUcretGuncelle.Cursor = Cursors.Hand;
            btnUcretGuncelle.FlatAppearance.BorderSize = 0;
            btnUcretGuncelle.FlatStyle = FlatStyle.Flat;
            btnUcretGuncelle.ForeColor = Color.White;
            btnUcretGuncelle.Text = "Ücreti Güncelle";
            btnUcretGuncelle.UseVisualStyleBackColor = false;
            btnUcretGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUcretGuncelle.Click += btnUcretGuncelle_Click;
            // 
            // lblRenkler
            // 
            lblRenkler.Location = new Point(520, 677);
            lblRenkler.Name = "lblRenkler";
            lblRenkler.TabIndex = 28;
            lblRenkler.Text = "Turuncu satır: kirada   ·   Gri satır: bakımda";
            lblRenkler.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRenkler.ForeColor = Color.FromArgb(100, 116, 139);
            lblRenkler.Font = new Font("Segoe UI", 9F);
            lblRenkler.AutoSize = true;
            pnlKartToplam.Controls.Add(lblToplamBaslik);
            pnlKartToplam.Controls.Add(lblToplamDeger);
            pnlKartMusait.Controls.Add(lblMusaitBaslik);
            pnlKartMusait.Controls.Add(lblMusaitDeger);
            pnlKartKirada.Controls.Add(lblKiradaBaslik);
            pnlKartKirada.Controls.Add(lblKiradaDeger);
            pnlKartBakimda.Controls.Add(lblBakimdaBaslik);
            pnlKartBakimda.Controls.Add(lblBakimdaDeger);
            pnlKartGelir.Controls.Add(lblGelirBaslik);
            pnlKartGelir.Controls.Add(lblGelirDeger);
            // 
            // FiloSayfasi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(pnlKartToplam);
            Controls.Add(pnlKartMusait);
            Controls.Add(pnlKartKirada);
            Controls.Add(pnlKartBakimda);
            Controls.Add(pnlKartGelir);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(chkMusait);
            Controls.Add(btnAracEkle);
            Controls.Add(btnBakimaAl);
            Controls.Add(btnBakimdanCikar);
            Controls.Add(btnAracSil);
            Controls.Add(dgvAraclar);
            Controls.Add(lblUcret);
            Controls.Add(nudUcret);
            Controls.Add(btnUcretGuncelle);
            Controls.Add(lblRenkler);
            Font = new Font("Segoe UI", 9.75F);
            Name = "FiloSayfasi";
            Size = new Size(990, 720);
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            pnlKartToplam.ResumeLayout(false);
            pnlKartToplam.PerformLayout();
            pnlKartMusait.ResumeLayout(false);
            pnlKartMusait.PerformLayout();
            pnlKartKirada.ResumeLayout(false);
            pnlKartKirada.PerformLayout();
            pnlKartBakimda.ResumeLayout(false);
            pnlKartBakimda.PerformLayout();
            pnlKartGelir.ResumeLayout(false);
            pnlKartGelir.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Panel pnlKartToplam;
        private Label lblToplamBaslik;
        private Label lblToplamDeger;
        private Panel pnlKartMusait;
        private Label lblMusaitBaslik;
        private Label lblMusaitDeger;
        private Panel pnlKartKirada;
        private Label lblKiradaBaslik;
        private Label lblKiradaDeger;
        private Panel pnlKartBakimda;
        private Label lblBakimdaBaslik;
        private Label lblBakimdaDeger;
        private Panel pnlKartGelir;
        private Label lblGelirBaslik;
        private Label lblGelirDeger;
        private Label lblAra;
        private TextBox txtAra;
        private CheckBox chkMusait;
        private Button btnAracEkle;
        private Button btnBakimaAl;
        private Button btnBakimdanCikar;
        private Button btnAracSil;
        private DataGridView dgvAraclar;
        private Label lblUcret;
        private NumericUpDown nudUcret;
        private Button btnUcretGuncelle;
        private Label lblRenkler;
        private DataGridViewTextBoxColumn colPlaka;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colMarka;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colYil;
        private DataGridViewTextBoxColumn colKm;
        private DataGridViewTextBoxColumn colUcret;
        private DataGridViewTextBoxColumn colOzellik;
        private DataGridViewTextBoxColumn colBakim;
        private DataGridViewTextBoxColumn colDurum;
    }
}
