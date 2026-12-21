namespace AracKiralama.UI
{
    partial class KiralamaListesiForm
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
            dgvKiralamalar = new DataGridView();
            btnTeslimAl = new Button();
            btnOdemeAl = new Button();
            btnKapat = new Button();
            colNo = new DataGridViewTextBoxColumn();
            colMusteri = new DataGridViewTextBoxColumn();
            colArac = new DataGridViewTextBoxColumn();
            colPaket = new DataGridViewTextBoxColumn();
            colKasko = new DataGridViewTextBoxColumn();
            colBaslangic = new DataGridViewTextBoxColumn();
            colTeslim = new DataGridViewTextBoxColumn();
            colGidilen = new DataGridViewTextBoxColumn();
            colTutar = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).BeginInit();
            SuspendLayout();
            // 
            // dgvKiralamalar
            // 
            dgvKiralamalar.Columns.AddRange(new DataGridViewColumn[] { colNo, colMusteri, colArac, colPaket, colKasko, colBaslangic, colTeslim, colGidilen, colTutar, colDurum });
            dgvKiralamalar.Location = new Point(14, 14);
            dgvKiralamalar.Name = "dgvKiralamalar";
            dgvKiralamalar.Size = new Size(1012, 398);
            dgvKiralamalar.TabIndex = 0;
            dgvKiralamalar.ReadOnly = true;
            dgvKiralamalar.AllowUserToAddRows = false;
            dgvKiralamalar.AllowUserToDeleteRows = false;
            dgvKiralamalar.AllowUserToResizeRows = false;
            dgvKiralamalar.RowHeadersVisible = false;
            dgvKiralamalar.MultiSelect = false;
            dgvKiralamalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKiralamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKiralamalar.BackgroundColor = Color.White;
            dgvKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            // 
            // colNo
            // 
            colNo.DataPropertyName = "KiralamaNo";
            colNo.FillWeight = 30F;
            colNo.HeaderText = "No";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colMusteri
            // 
            colMusteri.DataPropertyName = "MusteriAdi";
            colMusteri.FillWeight = 115F;
            colMusteri.HeaderText = "Müşteri";
            colMusteri.Name = "colMusteri";
            colMusteri.ReadOnly = true;
            // 
            // colArac
            // 
            colArac.DataPropertyName = "AracBilgisi";
            colArac.FillWeight = 235F;
            colArac.HeaderText = "Araç";
            colArac.Name = "colArac";
            colArac.ReadOnly = true;
            // 
            // colPaket
            // 
            colPaket.DataPropertyName = "PaketAdi";
            colPaket.FillWeight = 95F;
            colPaket.HeaderText = "Paket";
            colPaket.Name = "colPaket";
            colPaket.ReadOnly = true;
            // 
            // colKasko
            // 
            colKasko.DataPropertyName = "KaskoAdi";
            colKasko.FillWeight = 75F;
            colKasko.HeaderText = "Kasko";
            colKasko.Name = "colKasko";
            colKasko.ReadOnly = true;
            // 
            // colBaslangic
            // 
            colBaslangic.DataPropertyName = "BaslangicTarihi";
            colBaslangic.FillWeight = 70F;
            colBaslangic.HeaderText = "Başlangıç";
            colBaslangic.Name = "colBaslangic";
            colBaslangic.ReadOnly = true;
            colBaslangic.DefaultCellStyle.Format = "dd.MM.yyyy";
            // 
            // colTeslim
            // 
            colTeslim.DataPropertyName = "PlanlananTeslimTarihi";
            colTeslim.FillWeight = 75F;
            colTeslim.HeaderText = "Plan. Teslim";
            colTeslim.Name = "colTeslim";
            colTeslim.ReadOnly = true;
            colTeslim.DefaultCellStyle.Format = "dd.MM.yyyy";
            // 
            // colGidilen
            // 
            colGidilen.DataPropertyName = "GidilenKm";
            colGidilen.FillWeight = 65F;
            colGidilen.HeaderText = "Gidilen Km";
            colGidilen.Name = "colGidilen";
            colGidilen.ReadOnly = true;
            colGidilen.DefaultCellStyle.Format = "N0";
            colGidilen.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colTutar
            // 
            colTutar.DataPropertyName = "OdenecekTutar";
            colTutar.FillWeight = 85F;
            colTutar.HeaderText = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.ReadOnly = true;
            colTutar.DefaultCellStyle.Format = "C2";
            colTutar.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // 
            // colDurum
            // 
            colDurum.DataPropertyName = "DurumMetni";
            colDurum.FillWeight = 90F;
            colDurum.HeaderText = "Durum";
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // btnTeslimAl
            // 
            btnTeslimAl.Location = new Point(14, 426);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(180, 40);
            btnTeslimAl.TabIndex = 1;
            btnTeslimAl.Text = "Aracı Teslim Al";
            btnTeslimAl.BackColor = Color.FromArgb(31, 73, 125);
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;
            // 
            // btnOdemeAl
            // 
            btnOdemeAl.Location = new Point(204, 426);
            btnOdemeAl.Name = "btnOdemeAl";
            btnOdemeAl.Size = new Size(180, 40);
            btnOdemeAl.TabIndex = 2;
            btnOdemeAl.Text = "Ödeme Al";
            btnOdemeAl.BackColor = Color.FromArgb(46, 125, 80);
            btnOdemeAl.ForeColor = Color.White;
            btnOdemeAl.FlatStyle = FlatStyle.Flat;
            btnOdemeAl.UseVisualStyleBackColor = false;
            btnOdemeAl.Click += btnOdemeAl_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(926, 426);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(100, 40);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.BackColor = Color.FromArgb(178, 58, 58);
            btnKapat.ForeColor = Color.White;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // KiralamaListesiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1040, 480);
            Controls.Add(dgvKiralamalar);
            Controls.Add(btnTeslimAl);
            Controls.Add(btnOdemeAl);
            Controls.Add(btnKapat);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "KiralamaListesiForm";
            Text = "Kiralamalar";
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKiralamalar;
        private Button btnTeslimAl;
        private Button btnOdemeAl;
        private Button btnKapat;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colMusteri;
        private DataGridViewTextBoxColumn colArac;
        private DataGridViewTextBoxColumn colPaket;
        private DataGridViewTextBoxColumn colKasko;
        private DataGridViewTextBoxColumn colBaslangic;
        private DataGridViewTextBoxColumn colTeslim;
        private DataGridViewTextBoxColumn colGidilen;
        private DataGridViewTextBoxColumn colTutar;
        private DataGridViewTextBoxColumn colDurum;
    }
}
