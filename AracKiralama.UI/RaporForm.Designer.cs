namespace AracKiralama.UI
{
    partial class RaporForm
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
            // btnFilo
            // 
            btnFilo.Location = new Point(14, 14);
            btnFilo.Name = "btnFilo";
            btnFilo.Size = new Size(150, 36);
            btnFilo.TabIndex = 0;
            btnFilo.Text = "Filo Raporu";
            btnFilo.BackColor = Color.FromArgb(31, 73, 125);
            btnFilo.ForeColor = Color.White;
            btnFilo.FlatStyle = FlatStyle.Flat;
            btnFilo.UseVisualStyleBackColor = false;
            btnFilo.Click += btnFilo_Click;
            // 
            // btnMusteri
            // 
            btnMusteri.Location = new Point(172, 14);
            btnMusteri.Name = "btnMusteri";
            btnMusteri.Size = new Size(150, 36);
            btnMusteri.TabIndex = 1;
            btnMusteri.Text = "Müşteri Raporu";
            btnMusteri.BackColor = Color.FromArgb(31, 73, 125);
            btnMusteri.ForeColor = Color.White;
            btnMusteri.FlatStyle = FlatStyle.Flat;
            btnMusteri.UseVisualStyleBackColor = false;
            btnMusteri.Click += btnMusteri_Click;
            // 
            // btnKiralama
            // 
            btnKiralama.Location = new Point(330, 14);
            btnKiralama.Name = "btnKiralama";
            btnKiralama.Size = new Size(150, 36);
            btnKiralama.TabIndex = 2;
            btnKiralama.Text = "Kiralama Raporu";
            btnKiralama.BackColor = Color.FromArgb(31, 73, 125);
            btnKiralama.ForeColor = Color.White;
            btnKiralama.FlatStyle = FlatStyle.Flat;
            btnKiralama.UseVisualStyleBackColor = false;
            btnKiralama.Click += btnKiralama_Click;
            // 
            // btnGelir
            // 
            btnGelir.Location = new Point(488, 14);
            btnGelir.Name = "btnGelir";
            btnGelir.Size = new Size(150, 36);
            btnGelir.TabIndex = 3;
            btnGelir.Text = "Gelir Raporu";
            btnGelir.BackColor = Color.FromArgb(31, 73, 125);
            btnGelir.ForeColor = Color.White;
            btnGelir.FlatStyle = FlatStyle.Flat;
            btnGelir.UseVisualStyleBackColor = false;
            btnGelir.Click += btnGelir_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(776, 14);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 36);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Dosyaya Kaydet";
            btnKaydet.BackColor = Color.FromArgb(46, 125, 80);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // txtRapor
            // 
            txtRapor.Location = new Point(14, 62);
            txtRapor.Name = "txtRapor";
            txtRapor.Size = new Size(912, 444);
            txtRapor.TabIndex = 5;
            txtRapor.Multiline = true;
            txtRapor.ReadOnly = true;
            txtRapor.ScrollBars = ScrollBars.Both;
            txtRapor.WordWrap = false;
            txtRapor.BackColor = Color.White;
            txtRapor.Font = new Font("Consolas", 9.75F);
            // 
            // RaporForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(940, 520);
            Controls.Add(btnFilo);
            Controls.Add(btnMusteri);
            Controls.Add(btnKiralama);
            Controls.Add(btnGelir);
            Controls.Add(btnKaydet);
            Controls.Add(txtRapor);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "RaporForm";
            Text = "Raporlar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFilo;
        private Button btnMusteri;
        private Button btnKiralama;
        private Button btnGelir;
        private Button btnKaydet;
        private TextBox txtRapor;
        private SaveFileDialog dosyaKaydet;
    }
}
