namespace AracKiralama.UI
{
    partial class MusteriForm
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
            components = new System.ComponentModel.Container();
            grpYeni = new GroupBox();
            lblTc = new Label();
            txtTc = new TextBox();
            lblAd = new Label();
            txtAd = new TextBox();
            lblTel = new Label();
            txtTel = new TextBox();
            lblEhliyet = new Label();
            dtpEhliyet = new DateTimePicker();
            btnEkle = new Button();
            dgvMusteriler = new DataGridView();
            hataGosterici = new ErrorProvider(components);
            colTc = new DataGridViewTextBoxColumn();
            colAd = new DataGridViewTextBoxColumn();
            colTel = new DataGridViewTextBoxColumn();
            colEhliyet = new DataGridViewTextBoxColumn();
            colEhliyetYil = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            grpYeni.SuspendLayout();
            SuspendLayout();
            // 
            // hataGosterici
            // 
            hataGosterici.ContainerControl = this;
            // 
            // grpYeni
            // 
            grpYeni.Location = new Point(14, 10);
            grpYeni.Name = "grpYeni";
            grpYeni.Size = new Size(672, 148);
            grpYeni.TabIndex = 0;
            grpYeni.Text = "Yeni Müşteri";
            // 
            // lblTc
            // 
            lblTc.Location = new Point(14, 33);
            lblTc.Name = "lblTc";
            lblTc.TabIndex = 1;
            lblTc.Text = "T.C. Kimlik No:";
            lblTc.AutoSize = true;
            // 
            // txtTc
            // 
            txtTc.Location = new Point(130, 30);
            txtTc.Name = "txtTc";
            txtTc.Size = new Size(180, 25);
            txtTc.TabIndex = 2;
            txtTc.MaxLength = 11;
            txtTc.KeyPress += SadeceRakam_KeyPress;
            // 
            // lblAd
            // 
            lblAd.Location = new Point(345, 33);
            lblAd.Name = "lblAd";
            lblAd.TabIndex = 3;
            lblAd.Text = "Ad Soyad:";
            lblAd.AutoSize = true;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(455, 30);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(180, 25);
            txtAd.TabIndex = 4;
            txtAd.MaxLength = 50;
            // 
            // lblTel
            // 
            lblTel.Location = new Point(14, 71);
            lblTel.Name = "lblTel";
            lblTel.TabIndex = 5;
            lblTel.Text = "Telefon:";
            lblTel.AutoSize = true;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(130, 68);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(180, 25);
            txtTel.TabIndex = 6;
            txtTel.MaxLength = 11;
            txtTel.PlaceholderText = "05XXXXXXXXX";
            txtTel.KeyPress += SadeceRakam_KeyPress;
            // 
            // lblEhliyet
            // 
            lblEhliyet.Location = new Point(345, 71);
            lblEhliyet.Name = "lblEhliyet";
            lblEhliyet.TabIndex = 7;
            lblEhliyet.Text = "Ehliyet tarihi:";
            lblEhliyet.AutoSize = true;
            // 
            // dtpEhliyet
            // 
            dtpEhliyet.Location = new Point(455, 68);
            dtpEhliyet.Name = "dtpEhliyet";
            dtpEhliyet.Size = new Size(180, 25);
            dtpEhliyet.TabIndex = 8;
            dtpEhliyet.Format = DateTimePickerFormat.Short;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(455, 104);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(180, 34);
            btnEkle.TabIndex = 9;
            btnEkle.Text = "Müşteri Ekle";
            btnEkle.BackColor = Color.FromArgb(46, 125, 80);
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.Columns.AddRange(new DataGridViewColumn[] { colTc, colAd, colTel, colEhliyet, colEhliyetYil });
            dgvMusteriler.Location = new Point(14, 170);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(672, 286);
            dgvMusteriler.TabIndex = 10;
            dgvMusteriler.ReadOnly = true;
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.AllowUserToDeleteRows = false;
            dgvMusteriler.AllowUserToResizeRows = false;
            dgvMusteriler.RowHeadersVisible = false;
            dgvMusteriler.MultiSelect = false;
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.BackgroundColor = Color.White;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            // 
            // colTc
            // 
            colTc.DataPropertyName = "TcNo";
            colTc.FillWeight = 100F;
            colTc.HeaderText = "T.C. Kimlik No";
            colTc.Name = "colTc";
            colTc.ReadOnly = true;
            // 
            // colAd
            // 
            colAd.DataPropertyName = "AdSoyad";
            colAd.FillWeight = 150F;
            colAd.HeaderText = "Ad Soyad";
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            // 
            // colTel
            // 
            colTel.DataPropertyName = "Telefon";
            colTel.FillWeight = 100F;
            colTel.HeaderText = "Telefon";
            colTel.Name = "colTel";
            colTel.ReadOnly = true;
            // 
            // colEhliyet
            // 
            colEhliyet.DataPropertyName = "EhliyetTarihi";
            colEhliyet.FillWeight = 90F;
            colEhliyet.HeaderText = "Ehliyet Tarihi";
            colEhliyet.Name = "colEhliyet";
            colEhliyet.ReadOnly = true;
            colEhliyet.DefaultCellStyle.Format = "dd.MM.yyyy";
            // 
            // colEhliyetYil
            // 
            colEhliyetYil.DataPropertyName = "EhliyetYili";
            colEhliyetYil.FillWeight = 70F;
            colEhliyetYil.HeaderText = "Ehliyet (Yıl)";
            colEhliyetYil.Name = "colEhliyetYil";
            colEhliyetYil.ReadOnly = true;
            colEhliyetYil.DefaultCellStyle.Format = "N0";
            colEhliyetYil.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grpYeni.Controls.Add(lblTc);
            grpYeni.Controls.Add(txtTc);
            grpYeni.Controls.Add(lblAd);
            grpYeni.Controls.Add(txtAd);
            grpYeni.Controls.Add(lblTel);
            grpYeni.Controls.Add(txtTel);
            grpYeni.Controls.Add(lblEhliyet);
            grpYeni.Controls.Add(dtpEhliyet);
            grpYeni.Controls.Add(btnEkle);
            // 
            // MusteriForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(700, 470);
            Controls.Add(grpYeni);
            Controls.Add(dgvMusteriler);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "MusteriForm";
            Text = "Müşteriler";
            ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            grpYeni.ResumeLayout(false);
            grpYeni.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpYeni;
        private Label lblTc;
        private TextBox txtTc;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblTel;
        private TextBox txtTel;
        private Label lblEhliyet;
        private DateTimePicker dtpEhliyet;
        private Button btnEkle;
        private DataGridView dgvMusteriler;
        private ErrorProvider hataGosterici;
        private DataGridViewTextBoxColumn colTc;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colTel;
        private DataGridViewTextBoxColumn colEhliyet;
        private DataGridViewTextBoxColumn colEhliyetYil;
    }
}
