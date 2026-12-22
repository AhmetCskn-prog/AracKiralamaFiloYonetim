namespace AracKiralama.UI
{
    partial class RaporSayfasi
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
            btnFilo = new Button();
            btnMusteri = new Button();
            btnKiralama = new Button();
            btnGelir = new Button();
            btnKaydet = new Button();
            txtRapor = new TextBox();
            dosyaKaydet = new SaveFileDialog();

            SuspendLayout();
            // 
            // dosyaKaydet
            // 
            dosyaKaydet.DefaultExt = "txt";
            dosyaKaydet.FileName = "rapor.txt";
            dosyaKaydet.Filter = "Metin dosyası (*.txt)|*.txt";
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(22, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Raporlar";
            lblBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblBaslik.AutoSize = true;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.Location = new Point(25, 50);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "Raporlar ekranda gösterilir, istenirse metin dosyasına kaydedilir";
            lblAltBaslik.ForeColor = Color.FromArgb(100, 116, 139);
            lblAltBaslik.AutoSize = true;
            // 
            // btnFilo
            // 
            btnFilo.Location = new Point(24, 82);
            btnFilo.Name = "btnFilo";
            btnFilo.Size = new Size(140, 36);
            btnFilo.TabIndex = 2;
            btnFilo.BackColor = Color.FromArgb(51, 65, 85);
            btnFilo.Cursor = Cursors.Hand;
            btnFilo.FlatAppearance.BorderSize = 0;
            btnFilo.FlatStyle = FlatStyle.Flat;
            btnFilo.ForeColor = Color.White;
            btnFilo.Text = "Filo Raporu";
            btnFilo.UseVisualStyleBackColor = false;
            btnFilo.Click += btnFilo_Click;
            // 
            // btnMusteri
            // 
            btnMusteri.Location = new Point(172, 82);
            btnMusteri.Name = "btnMusteri";
            btnMusteri.Size = new Size(140, 36);
            btnMusteri.TabIndex = 3;
            btnMusteri.BackColor = Color.FromArgb(51, 65, 85);
            btnMusteri.Cursor = Cursors.Hand;
            btnMusteri.FlatAppearance.BorderSize = 0;
            btnMusteri.FlatStyle = FlatStyle.Flat;
            btnMusteri.ForeColor = Color.White;
            btnMusteri.Text = "Müşteri Raporu";
            btnMusteri.UseVisualStyleBackColor = false;
            btnMusteri.Click += btnMusteri_Click;
            // 
            // btnKiralama
            // 
            btnKiralama.Location = new Point(320, 82);
            btnKiralama.Name = "btnKiralama";
            btnKiralama.Size = new Size(140, 36);
            btnKiralama.TabIndex = 4;
            btnKiralama.BackColor = Color.FromArgb(51, 65, 85);
            btnKiralama.Cursor = Cursors.Hand;
            btnKiralama.FlatAppearance.BorderSize = 0;
            btnKiralama.FlatStyle = FlatStyle.Flat;
            btnKiralama.ForeColor = Color.White;
            btnKiralama.Text = "Kiralama Raporu";
            btnKiralama.UseVisualStyleBackColor = false;
            btnKiralama.Click += btnKiralama_Click;
            // 
            // btnGelir
            // 
            btnGelir.Location = new Point(468, 82);
            btnGelir.Name = "btnGelir";
            btnGelir.Size = new Size(140, 36);
            btnGelir.TabIndex = 5;
            btnGelir.BackColor = Color.FromArgb(51, 65, 85);
            btnGelir.Cursor = Cursors.Hand;
            btnGelir.FlatAppearance.BorderSize = 0;
            btnGelir.FlatStyle = FlatStyle.Flat;
            btnGelir.ForeColor = Color.White;
            btnGelir.Text = "Gelir Raporu";
            btnGelir.UseVisualStyleBackColor = false;
            btnGelir.Click += btnGelir_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(826, 82);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 36);
            btnKaydet.TabIndex = 6;
            btnKaydet.BackColor = Color.FromArgb(22, 163, 74);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Text = "Dosyaya Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtRapor
            // 
            txtRapor.Location = new Point(24, 132);
            txtRapor.Name = "txtRapor";
            txtRapor.Size = new Size(942, 564);
            txtRapor.TabIndex = 7;
            txtRapor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRapor.BackColor = Color.White;
            txtRapor.Font = new Font("Consolas", 9.75F);
            txtRapor.Multiline = true;
            txtRapor.ReadOnly = true;
            txtRapor.ScrollBars = ScrollBars.Both;
            txtRapor.WordWrap = false;
            // 
            // RaporSayfasi
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(btnFilo);
            Controls.Add(btnMusteri);
            Controls.Add(btnKiralama);
            Controls.Add(btnGelir);
            Controls.Add(btnKaydet);
            Controls.Add(txtRapor);
            Font = new Font("Segoe UI", 9.75F);
            Name = "RaporSayfasi";
            Size = new Size(990, 720);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Button btnFilo;
        private Button btnMusteri;
        private Button btnKiralama;
        private Button btnGelir;
        private Button btnKaydet;
        private TextBox txtRapor;
        private SaveFileDialog dosyaKaydet;
    }
}
