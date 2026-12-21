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
            pnlUst = new Panel();
            lblBaslik = new Label();
            lblToplam = new Label();
            lblMusait = new Label();
            lblKirada = new Label();
            lblBakimda = new Label();
            lblGelir = new Label();
            lblAra = new Label();
            txtAra = new TextBox();
            chkMusait = new CheckBox();
            dgvAraclar = new DataGridView();
            btnYeniKiralama = new Button();
            btnKiralamalar = new Button();
            btnMusteriler = new Button();
            btnRaporlar = new Button();
            grpArac = new GroupBox();
            btnAracEkle = new Button();
            btnBakimaAl = new Button();
            btnBakimdanCikar = new Button();
            btnAracSil = new Button();
            lblYeniUcret = new Label();
            nudUcret = new NumericUpDown();
            btnUcretGuncelle = new Button();
            colPlaka = new DataGridViewTextBoxColumn();
            colTur = new DataGridViewTextBoxColumn();
            colMarka = new DataGridViewTextBoxColumn();
            colModel = new DataGridViewTextBoxColumn();
            colYil = new DataGridViewTextBoxColumn();
            colKm = new DataGridViewTextBoxColumn();
            colUcret = new DataGridViewTextBoxColumn();
            colOzellik = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            pnlUst.SuspendLayout();
            grpArac.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1100, 58);
            pnlUst.TabIndex = 0;
            pnlUst.BackColor = Color.FromArgb(31, 73, 125);
            pnlUst.Dock = DockStyle.Top;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(12, 14);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "Araç Kiralama ve Filo Yönetim Sistemi";
            lblBaslik.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = true;
            // 
            // lblToplam
            // 
            lblToplam.Location = new Point(14, 74);
            lblToplam.Name = "lblToplam";
            lblToplam.TabIndex = 2;
            lblToplam.Text = "Toplam: 0";
            lblToplam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblToplam.ForeColor = Color.FromArgb(31, 73, 125);
            lblToplam.AutoSize = true;
            // 
            // lblMusait
            // 
            lblMusait.Location = new Point(150, 74);
            lblMusait.Name = "lblMusait";
            lblMusait.TabIndex = 3;
            lblMusait.Text = "Müsait: 0";
            lblMusait.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMusait.ForeColor = Color.FromArgb(31, 73, 125);
            lblMusait.AutoSize = true;
            // 
            // lblKirada
            // 
            lblKirada.Location = new Point(280, 74);
            lblKirada.Name = "lblKirada";
            lblKirada.TabIndex = 4;
            lblKirada.Text = "Kirada: 0";
            lblKirada.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKirada.ForeColor = Color.FromArgb(31, 73, 125);
            lblKirada.AutoSize = true;
            // 
            // lblBakimda
            // 
            lblBakimda.Location = new Point(410, 74);
            lblBakimda.Name = "lblBakimda";
            lblBakimda.TabIndex = 5;
            lblBakimda.Text = "Bakımda: 0";
            lblBakimda.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBakimda.ForeColor = Color.FromArgb(31, 73, 125);
            lblBakimda.AutoSize = true;
            // 
            // lblGelir
            // 
            lblGelir.Location = new Point(550, 74);
            lblGelir.Name = "lblGelir";
            lblGelir.TabIndex = 6;
            lblGelir.Text = "Gelir: 0";
            lblGelir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGelir.ForeColor = Color.FromArgb(31, 73, 125);
            lblGelir.AutoSize = true;
            // 
            // lblAra
            // 
            lblAra.Location = new Point(14, 111);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 7;
            lblAra.Text = "Ara:";
            lblAra.AutoSize = true;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(50, 107);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(260, 25);
            txtAra.TabIndex = 8;
            txtAra.PlaceholderText = "Plaka, marka, model veya tür";
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // chkMusait
            // 
            chkMusait.Location = new Point(330, 110);
            chkMusait.Name = "chkMusait";
            chkMusait.TabIndex = 9;
            chkMusait.AutoSize = true;
            chkMusait.Text = "Sadece müsait araçlar";
            chkMusait.CheckedChanged += chkMusait_CheckedChanged;
            // 
            // dgvAraclar
            // 
            dgvAraclar.Columns.AddRange(new DataGridViewColumn[] { colPlaka, colTur, colMarka, colModel, colYil, colKm, colUcret, colOzellik, colDurum });
            dgvAraclar.Location = new Point(14, 142);
            dgvAraclar.Name = "dgvAraclar";
            dgvAraclar.Size = new Size(876, 484);
            dgvAraclar.TabIndex = 10;
            dgvAraclar.ReadOnly = true;
            dgvAraclar.AllowUserToAddRows = false;
            dgvAraclar.AllowUserToDeleteRows = false;
            dgvAraclar.AllowUserToResizeRows = false;
            dgvAraclar.RowHeadersVisible = false;
            dgvAraclar.MultiSelect = false;
            dgvAraclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAraclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAraclar.BackgroundColor = Color.White;
            dgvAraclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAraclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAraclar.SelectionChanged += dgvAraclar_SelectionChanged;
            // 
            // colPlaka
            // 
            colPlaka.DataPropertyName = "Plaka";
            colPlaka.FillWeight = 85F;
            colPlaka.HeaderText = "Plaka";
            colPlaka.Name = "colPlaka";
            colPlaka.ReadOnly = true;
            // 
            // colTur
            // 
            colTur.DataPropertyName = "TurAdi";
            colTur.FillWeight = 95F;
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.ReadOnly = true;
            // 
            // colMarka
            // 
            colMarka.DataPropertyName = "Marka";
            colMarka.FillWeight = 80F;
            colMarka.HeaderText = "Marka";
            colMarka.Name = "colMarka";
            colMarka.ReadOnly = true;
            // 
            // colModel
            // 
            colModel.DataPropertyName = "Model";
            colModel.FillWeight = 95F;
            colModel.HeaderText = "Model";
            colModel.Name = "colModel";
            colModel.ReadOnly = true;
            // 
            // colYil
            // 
            colYil.DataPropertyName = "Yil";
            colYil.FillWeight = 45F;
            colYil.HeaderText = "Yıl";
            colYil.Name = "colYil";
            colYil.ReadOnly = true;
            // 
            // colKm
            // 
            colKm.DataPropertyName = "Kilometre";
            colKm.FillWeight = 65F;
            colKm.HeaderText = "Km";
            colKm.Name = "colKm";
            colKm.ReadOnly = true;
            colKm.DefaultCellStyle.Format = "N0";
            colKm.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colUcret
            // 
            colUcret.DataPropertyName = "GunlukUcret";
            colUcret.FillWeight = 90F;
            colUcret.HeaderText = "Günlük Ücret";
            colUcret.Name = "colUcret";
            colUcret.ReadOnly = true;
            colUcret.DefaultCellStyle.Format = "C2";
            colUcret.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colOzellik
            // 
            colOzellik.DataPropertyName = "OzellikBilgisi";
            colOzellik.FillWeight = 105F;
            colOzellik.HeaderText = "Özellik";
            colOzellik.Name = "colOzellik";
            colOzellik.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumMetni";
            colDurum.FillWeight = 140F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // btnYeniKiralama
            // 
            btnYeniKiralama.Location = new Point(904, 74);
            btnYeniKiralama.Name = "btnYeniKiralama";
            btnYeniKiralama.Size = new Size(183, 36);
            btnYeniKiralama.TabIndex = 11;
            btnYeniKiralama.Text = "Yeni Kiralama";
            btnYeniKiralama.BackColor = Color.FromArgb(46, 125, 80);
            btnYeniKiralama.ForeColor = Color.White;
            btnYeniKiralama.FlatStyle = FlatStyle.Flat;
            btnYeniKiralama.UseVisualStyleBackColor = false;
            btnYeniKiralama.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnYeniKiralama.Click += btnYeniKiralama_Click;
            // 
            // btnKiralamalar
            // 
            btnKiralamalar.Location = new Point(904, 116);
            btnKiralamalar.Name = "btnKiralamalar";
            btnKiralamalar.Size = new Size(183, 36);
            btnKiralamalar.TabIndex = 12;
            btnKiralamalar.Text = "Kiralamalar / Teslim";
            btnKiralamalar.BackColor = Color.FromArgb(46, 125, 80);
            btnKiralamalar.ForeColor = Color.White;
            btnKiralamalar.FlatStyle = FlatStyle.Flat;
            btnKiralamalar.UseVisualStyleBackColor = false;
            btnKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKiralamalar.Click += btnKiralamalar_Click;
            // 
            // btnMusteriler
            // 
            btnMusteriler.Location = new Point(904, 158);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(183, 36);
            btnMusteriler.TabIndex = 13;
            btnMusteriler.Text = "Müşteriler";
            btnMusteriler.BackColor = Color.FromArgb(46, 125, 80);
            btnMusteriler.ForeColor = Color.White;
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMusteriler.Click += btnMusteriler_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Location = new Point(904, 200);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(183, 36);
            btnRaporlar.TabIndex = 14;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.BackColor = Color.FromArgb(46, 125, 80);
            btnRaporlar.ForeColor = Color.White;
            btnRaporlar.FlatStyle = FlatStyle.Flat;
            btnRaporlar.UseVisualStyleBackColor = false;
            btnRaporlar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // grpArac
            // 
            grpArac.Location = new Point(904, 248);
            grpArac.Name = "grpArac";
            grpArac.Size = new Size(183, 318);
            grpArac.TabIndex = 15;
            grpArac.Text = "Araç İşlemleri";
            grpArac.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            // btnAracEkle
            // 
            btnAracEkle.Location = new Point(10, 26);
            btnAracEkle.Name = "btnAracEkle";
            btnAracEkle.Size = new Size(163, 34);
            btnAracEkle.TabIndex = 16;
            btnAracEkle.Text = "Araç Ekle";
            btnAracEkle.BackColor = Color.FromArgb(31, 73, 125);
            btnAracEkle.ForeColor = Color.White;
            btnAracEkle.FlatStyle = FlatStyle.Flat;
            btnAracEkle.UseVisualStyleBackColor = false;
            btnAracEkle.Click += btnAracEkle_Click;
            // 
            // btnBakimaAl
            // 
            btnBakimaAl.Location = new Point(10, 66);
            btnBakimaAl.Name = "btnBakimaAl";
            btnBakimaAl.Size = new Size(163, 34);
            btnBakimaAl.TabIndex = 17;
            btnBakimaAl.Text = "Bakıma Al";
            btnBakimaAl.BackColor = Color.FromArgb(31, 73, 125);
            btnBakimaAl.ForeColor = Color.White;
            btnBakimaAl.FlatStyle = FlatStyle.Flat;
            btnBakimaAl.UseVisualStyleBackColor = false;
            btnBakimaAl.Click += btnBakimaAl_Click;
            // 
            // btnBakimdanCikar
            // 
            btnBakimdanCikar.Location = new Point(10, 106);
            btnBakimdanCikar.Name = "btnBakimdanCikar";
            btnBakimdanCikar.Size = new Size(163, 34);
            btnBakimdanCikar.TabIndex = 18;
            btnBakimdanCikar.Text = "Bakımdan Çıkar";
            btnBakimdanCikar.BackColor = Color.FromArgb(31, 73, 125);
            btnBakimdanCikar.ForeColor = Color.White;
            btnBakimdanCikar.FlatStyle = FlatStyle.Flat;
            btnBakimdanCikar.UseVisualStyleBackColor = false;
            btnBakimdanCikar.Click += btnBakimdanCikar_Click;
            // 
            // btnAracSil
            // 
            btnAracSil.Location = new Point(10, 146);
            btnAracSil.Name = "btnAracSil";
            btnAracSil.Size = new Size(163, 34);
            btnAracSil.TabIndex = 19;
            btnAracSil.Text = "Aracı Sil";
            btnAracSil.BackColor = Color.FromArgb(178, 58, 58);
            btnAracSil.ForeColor = Color.White;
            btnAracSil.FlatStyle = FlatStyle.Flat;
            btnAracSil.UseVisualStyleBackColor = false;
            btnAracSil.Click += btnAracSil_Click;
            // 
            // lblYeniUcret
            // 
            lblYeniUcret.Location = new Point(10, 200);
            lblYeniUcret.Name = "lblYeniUcret";
            lblYeniUcret.TabIndex = 20;
            lblYeniUcret.Text = "Yeni günlük ücret (TL):";
            lblYeniUcret.AutoSize = true;
            // 
            // nudUcret
            // 
            nudUcret.Location = new Point(10, 224);
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(163, 25);
            nudUcret.TabIndex = 21;
            nudUcret.Minimum = new decimal(0);
            nudUcret.Maximum = new decimal(100000);
            nudUcret.Value = new decimal(0);
            nudUcret.DecimalPlaces = 2;
            nudUcret.ThousandsSeparator = true;
            // 
            // btnUcretGuncelle
            // 
            btnUcretGuncelle.Location = new Point(10, 260);
            btnUcretGuncelle.Name = "btnUcretGuncelle";
            btnUcretGuncelle.Size = new Size(163, 34);
            btnUcretGuncelle.TabIndex = 22;
            btnUcretGuncelle.Text = "Ücreti Güncelle";
            btnUcretGuncelle.BackColor = Color.FromArgb(31, 73, 125);
            btnUcretGuncelle.ForeColor = Color.White;
            btnUcretGuncelle.FlatStyle = FlatStyle.Flat;
            btnUcretGuncelle.UseVisualStyleBackColor = false;
            btnUcretGuncelle.Click += btnUcretGuncelle_Click;
            pnlUst.Controls.Add(lblBaslik);
            grpArac.Controls.Add(btnAracEkle);
            grpArac.Controls.Add(btnBakimaAl);
            grpArac.Controls.Add(btnBakimdanCikar);
            grpArac.Controls.Add(btnAracSil);
            grpArac.Controls.Add(lblYeniUcret);
            grpArac.Controls.Add(nudUcret);
            grpArac.Controls.Add(btnUcretGuncelle);
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnlUst);
            Controls.Add(lblToplam);
            Controls.Add(lblMusait);
            Controls.Add(lblKirada);
            Controls.Add(lblBakimda);
            Controls.Add(lblGelir);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(chkMusait);
            Controls.Add(dgvAraclar);
            Controls.Add(btnYeniKiralama);
            Controls.Add(btnKiralamalar);
            Controls.Add(btnMusteriler);
            Controls.Add(btnRaporlar);
            Controls.Add(grpArac);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1040, 640);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "AnaForm";
            Text = "Araç Kiralama ve Filo Yönetim Sistemi";
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            grpArac.ResumeLayout(false);
            grpArac.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblBaslik;
        private Label lblToplam;
        private Label lblMusait;
        private Label lblKirada;
        private Label lblBakimda;
        private Label lblGelir;
        private Label lblAra;
        private TextBox txtAra;
        private CheckBox chkMusait;
        private DataGridView dgvAraclar;
        private Button btnYeniKiralama;
        private Button btnKiralamalar;
        private Button btnMusteriler;
        private Button btnRaporlar;
        private GroupBox grpArac;
        private Button btnAracEkle;
        private Button btnBakimaAl;
        private Button btnBakimdanCikar;
        private Button btnAracSil;
        private Label lblYeniUcret;
        private NumericUpDown nudUcret;
        private Button btnUcretGuncelle;
        private DataGridViewTextBoxColumn colPlaka;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colMarka;
        private DataGridViewTextBoxColumn colModel;
        private DataGridViewTextBoxColumn colYil;
        private DataGridViewTextBoxColumn colKm;
        private DataGridViewTextBoxColumn colUcret;
        private DataGridViewTextBoxColumn colOzellik;
        private DataGridViewTextBoxColumn colDurum;
    }
}
