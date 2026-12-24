namespace AracKiralama.UI
{
    partial class MusteriSayfasi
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
            components = new System.ComponentModel.Container();
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            grpYeni = new GroupBox();
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblKimlik = new Label();
            txtKimlik = new TextBox();
            lblAd = new Label();
            txtAd = new TextBox();
            lblTel = new Label();
            txtTel = new TextBox();
            lblEhliyet = new Label();
            dtpEhliyet = new DateTimePicker();
            lblFirma = new Label();
            txtFirma = new TextBox();
            btnEkle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnSil = new Button();
            dgvMusteriler = new DataGridView();
            hataGosterici = new ErrorProvider(components);
            colTur = new DataGridViewTextBoxColumn();
            colKimlik = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colTel = new DataGridViewTextBoxColumn();
            colEhliyet = new DataGridViewTextBoxColumn();
            colTamamlanan = new DataGridViewTextBoxColumn();
            colIndirim = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            grpYeni.SuspendLayout();
            SuspendLayout();
            // 
            // hataGosterici
            // 
            hataGosterici.ContainerControl = this;
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(22, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Müşteriler";
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslik.AutoSize = true;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(25, 50);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Bireysel ve kurumsal müşteri kayıtları";
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.AutoSize = true;
            // 
            // grpYeni
            // 
            grpYeni.Location = new Point(24, 82);
            grpYeni.Name = "grpYeni";
            grpYeni.Size = new Size(942, 152);
            grpYeni.TabIndex = 2;
            grpYeni.Text = "Yeni Müşteri";
            grpYeni.BackColor = Color.White;
            // 
            // lblTur
            // 
            lblTur.Location = new Point(16, 35);
            lblTur.Name = "lblTur";
            lblTur.TabIndex = 3;
            lblTur.Text = "Müşteri türü:";
            lblTur.AutoSize = true;
            // 
            // cmbTur
            // 
            cmbTur.Location = new Point(130, 32);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(180, 25);
            cmbTur.TabIndex = 4;
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // lblKimlik
            // 
            lblKimlik.Location = new Point(330, 35);
            lblKimlik.Name = "lblKimlik";
            lblKimlik.TabIndex = 5;
            lblKimlik.Text = "T.C. Kimlik No:";
            lblKimlik.AutoSize = true;
            // 
            // txtKimlik
            // 
            txtKimlik.Location = new Point(450, 32);
            txtKimlik.Name = "txtKimlik";
            txtKimlik.Size = new Size(170, 25);
            txtKimlik.TabIndex = 6;
            txtKimlik.MaxLength = 11;
            txtKimlik.KeyPress += SadeceRakam_KeyPress;
            // 
            // lblAd
            // 
            lblAd.Location = new Point(640, 35);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 7;
            lblAd.Text = "Ad soyad:";
            lblAd.AutoSize = true;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(750, 32);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(175, 25);
            txtAd.TabIndex = 8;
            txtAd.MaxLength = 50;
            // 
            // lblTel
            // 
            lblTel.Location = new Point(16, 73);
            lblTel.Name = "lblTel";
            lblTel.TabIndex = 9;
            lblTel.Text = "Telefon:";
            lblTel.AutoSize = true;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(130, 70);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(180, 25);
            txtTel.TabIndex = 10;
            txtTel.MaxLength = 11;
            txtTel.PlaceholderText = "05XXXXXXXXX";
            txtTel.KeyPress += SadeceRakam_KeyPress;
            // 
            // lblEhliyet
            // 
            lblEhliyet.Location = new Point(330, 73);
            lblEhliyet.Name = "lblEhliyet";
            lblEhliyet.TabIndex = 11;
            lblEhliyet.Text = "Ehliyet tarihi:";
            lblEhliyet.AutoSize = true;
            // 
            // dtpEhliyet
            // 
            dtpEhliyet.Location = new Point(450, 70);
            dtpEhliyet.Name = "dtpEhliyet";
            dtpEhliyet.Size = new Size(170, 25);
            dtpEhliyet.TabIndex = 12;
            dtpEhliyet.Format = DateTimePickerFormat.Short;
            // 
            // lblFirma
            // 
            lblFirma.Location = new Point(640, 73);
            lblFirma.Name = "lblFirma";
            lblFirma.TabIndex = 13;
            lblFirma.Text = "Firma adı:";
            lblFirma.AutoSize = true;
            // 
            // txtFirma
            // 
            txtFirma.Location = new Point(750, 70);
            txtFirma.Name = "txtFirma";
            txtFirma.Size = new Size(175, 25);
            txtFirma.TabIndex = 14;
            txtFirma.MaxLength = 60;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(750, 106);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(175, 34);
            btnEkle.TabIndex = 15;
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.ForeColor = Color.White;
            btnEkle.Text = "Müşteri Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // lblAra
            // 
            lblAra.Location = new Point(24, 255);
            lblAra.Name = "lblAra";
            lblAra.TabIndex = 16;
            lblAra.Text = "Ara:";
            lblAra.AutoSize = true;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(62, 252);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(260, 25);
            txtAra.TabIndex = 17;
            txtAra.PlaceholderText = "Ad, firma veya kimlik no";
            txtAra.TextChanged += txtAra_TextChanged;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(826, 246);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(140, 34);
            btnSil.TabIndex = 18;
            btnSil.BackColor = Color.FromArgb(220, 38, 38);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.ForeColor = Color.White;
            btnSil.Text = "Müşteriyi Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSil.Click += btnSil_Click;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.Columns.AddRange(new DataGridViewColumn[] { colTur, colKimlik, colAd, colTel, colEhliyet, colTamamlanan, colIndirim });
            dgvMusteriler.Location = new Point(24, 290);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(942, 406);
            dgvMusteriler.TabIndex = 19;
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToDeleteRows = false;
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = Color.White;
            dgvMusteriler.BorderStyle = BorderStyle.None;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // colTur
            // 
            colTur.DataPropertyName = "MusteriTuru";
            colTur.FillWeight = 60F;
            colTur.HeaderText = "Tür";
            colTur.Name = "colTur";
            colTur.ReadOnly = true;
            // 
            // colKimlik
            // 
            colKimlik.DataPropertyName = "KimlikNo";
            colKimlik.FillWeight = 85F;
            colKimlik.HeaderText = "Kimlik / Vergi No";
            colKimlik.Name = "colKimlik";
            colKimlik.ReadOnly = true;
            // 
            // colAd
            // 
            colAd.DataPropertyName = "GorunenAd";
            colAd.FillWeight = 170F;
            colAd.HeaderText = "Müşteri";
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            // 
            // colTel
            // 
            colTel.DataPropertyName = "Telefon";
            colTel.FillWeight = 80F;
            colTel.HeaderText = "Telefon";
            colTel.Name = "colTel";
            colTel.ReadOnly = true;
            // 
            // colEhliyet
            // 
            colEhliyet.DataPropertyName = "EhliyetYili";
            colEhliyet.FillWeight = 55F;
            colEhliyet.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colEhliyet.HeaderText = "Ehliyet (Yıl)";
            colEhliyet.Name = "colEhliyet";
            colEhliyet.ReadOnly = true;
            colEhliyet.DefaultCellStyle.Format = "N0";
            colEhliyet.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colTamamlanan
            // 
            colTamamlanan.DataPropertyName = "TamamlananKiralama";
            colTamamlanan.FillWeight = 60F;
            colTamamlanan.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colTamamlanan.HeaderText = "Tamamlanan";
            colTamamlanan.Name = "colTamamlanan";
            colTamamlanan.ReadOnly = true;
            colTamamlanan.DefaultCellStyle.Format = "N0";
            colTamamlanan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colIndirim
            // 
            colIndirim.DataPropertyName = "IndirimAciklamasi";
            colIndirim.FillWeight = 150F;
            colIndirim.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colIndirim.HeaderText = "İndirim Durumu";
            colIndirim.Name = "colIndirim";
            colIndirim.ReadOnly = true;
            grpYeni.Controls.Add(lblTur);
            grpYeni.Controls.Add(cmbTur);
            grpYeni.Controls.Add(lblKimlik);
            grpYeni.Controls.Add(txtKimlik);
            grpYeni.Controls.Add(lblAd);
            grpYeni.Controls.Add(txtAd);
            grpYeni.Controls.Add(lblTel);
            grpYeni.Controls.Add(txtTel);
            grpYeni.Controls.Add(lblEhliyet);
            grpYeni.Controls.Add(dtpEhliyet);
            grpYeni.Controls.Add(lblFirma);
            grpYeni.Controls.Add(txtFirma);
            grpYeni.Controls.Add(btnEkle);
            // 
            // MusteriSayfasi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(grpYeni);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(btnSil);
            Controls.Add(dgvMusteriler);
            Font = new Font("Segoe UI", 9.75F);
            Name = "MusteriSayfasi";
            Size = new Size(990, 720);
            ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            grpYeni.ResumeLayout(false);
            grpYeni.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private GroupBox grpYeni;
        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblKimlik;
        private TextBox txtKimlik;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTel;
        private TextBox txtTel;
        private Label lblEhliyet;
        private DateTimePicker dtpEhliyet;
        private Label lblFirma;
        private TextBox txtFirma;
        private Button btnEkle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnSil;
        private DataGridView dgvMusteriler;
        private ErrorProvider hataGosterici;
        private DataGridViewTextBoxColumn colTur;
        private DataGridViewTextBoxColumn colKimlik;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colTel;
        private DataGridViewTextBoxColumn colEhliyet;
        private DataGridViewTextBoxColumn colTamamlanan;
        private DataGridViewTextBoxColumn colIndirim;
    }
}
