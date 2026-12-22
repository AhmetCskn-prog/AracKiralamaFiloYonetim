namespace AracKiralama.UI
{
    partial class AracEkleForm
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
            lblTur = new Label();
            cmbTur = new ComboBox();
            lblPlaka = new Label();
            txtPlaka = new TextBox();
            lblMarka = new Label();
            txtMarka = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblYil = new Label();
            nudYil = new NumericUpDown();
            lblUcret = new Label();
            nudUcret = new NumericUpDown();
            lblKm = new Label();
            nudKm = new NumericUpDown();
            lblOzel = new Label();
            nudOzel = new NumericUpDown();
            btnKaydet = new Button();
            btnIptal = new Button();
            hataGosterici = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)hataGosterici).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOzel).BeginInit();
            SuspendLayout();
            // 
            // hataGosterici
            // 
            hataGosterici.ContainerControl = this;
            // 
            // lblTur
            // 
            lblTur.Location = new Point(20, 23);
            lblTur.Name = "lblTur";
            lblTur.TabIndex = 0;
            lblTur.Text = "Araç türü:";
            lblTur.AutoSize = true;
            // 
            // cmbTur
            // 
            cmbTur.Location = new Point(180, 20);
            cmbTur.Name = "cmbTur";
            cmbTur.Size = new Size(195, 25);
            cmbTur.TabIndex = 1;
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.SelectedIndexChanged += cmbTur_SelectedIndexChanged;
            // 
            // lblPlaka
            // 
            lblPlaka.Location = new Point(20, 61);
            lblPlaka.Name = "lblPlaka";
            lblPlaka.TabIndex = 2;
            lblPlaka.Text = "Plaka:";
            lblPlaka.AutoSize = true;
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(180, 58);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(195, 25);
            txtPlaka.TabIndex = 3;
            txtPlaka.MaxLength = 12;
            txtPlaka.PlaceholderText = "34 ABC 123";
            // 
            // lblMarka
            // 
            lblMarka.Location = new Point(20, 99);
            lblMarka.Name = "lblMarka";
            lblMarka.TabIndex = 4;
            lblMarka.Text = "Marka:";
            lblMarka.AutoSize = true;
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(180, 96);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(195, 25);
            txtMarka.TabIndex = 5;
            txtMarka.MaxLength = 30;
            // 
            // lblModel
            // 
            lblModel.Location = new Point(20, 137);
            lblModel.Name = "lblModel";
            lblModel.TabIndex = 6;
            lblModel.Text = "Model:";
            lblModel.AutoSize = true;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(180, 134);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(195, 25);
            txtModel.TabIndex = 7;
            txtModel.MaxLength = 30;
            // 
            // lblYil
            // 
            lblYil.Location = new Point(20, 175);
            lblYil.Name = "lblYil";
            lblYil.TabIndex = 8;
            lblYil.Text = "Model yılı:";
            lblYil.AutoSize = true;
            // 
            // nudYil
            // 
            nudYil.Location = new Point(180, 172);
            nudYil.Name = "nudYil";
            nudYil.Size = new Size(195, 25);
            nudYil.TabIndex = 9;
            nudYil.Maximum = new decimal(2100);
            nudYil.Minimum = new decimal(1900);
            nudYil.Value = new decimal(2022);
            // 
            // lblUcret
            // 
            lblUcret.Location = new Point(20, 213);
            lblUcret.Name = "lblUcret";
            lblUcret.TabIndex = 10;
            lblUcret.Text = "Günlük ücret (TL):";
            lblUcret.AutoSize = true;
            // 
            // nudUcret
            // 
            nudUcret.Location = new Point(180, 210);
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(195, 25);
            nudUcret.TabIndex = 11;
            nudUcret.Maximum = new decimal(100000);
            nudUcret.Minimum = new decimal(0);
            nudUcret.Value = new decimal(1500);
            nudUcret.DecimalPlaces = 2;
            nudUcret.ThousandsSeparator = true;
            // 
            // lblKm
            // 
            lblKm.Location = new Point(20, 251);
            lblKm.Name = "lblKm";
            lblKm.TabIndex = 12;
            lblKm.Text = "Kilometre:";
            lblKm.AutoSize = true;
            // 
            // nudKm
            // 
            nudKm.Location = new Point(180, 248);
            nudKm.Name = "nudKm";
            nudKm.Size = new Size(195, 25);
            nudKm.TabIndex = 13;
            nudKm.Maximum = new decimal(2000000);
            nudKm.Minimum = new decimal(0);
            nudKm.Value = new decimal(0);
            nudKm.ThousandsSeparator = true;
            // 
            // lblOzel
            // 
            lblOzel.Location = new Point(20, 289);
            lblOzel.Name = "lblOzel";
            lblOzel.TabIndex = 14;
            lblOzel.Text = "Özellik:";
            lblOzel.AutoSize = true;
            // 
            // nudOzel
            // 
            nudOzel.Location = new Point(180, 286);
            nudOzel.Name = "nudOzel";
            nudOzel.Size = new Size(195, 25);
            nudOzel.TabIndex = 15;
            nudOzel.Maximum = new decimal(10000);
            nudOzel.Minimum = new decimal(0);
            nudOzel.Value = new decimal(0);
            nudOzel.ThousandsSeparator = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(180, 335);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(95, 36);
            btnKaydet.TabIndex = 16;
            btnKaydet.BackColor = Color.FromArgb(22, 163, 74);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.Location = new Point(281, 335);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(94, 36);
            btnIptal.TabIndex = 17;
            btnIptal.BackColor = Color.FromArgb(51, 65, 85);
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.ForeColor = Color.White;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // AracEkleForm
            // 
            AcceptButton = btnKaydet;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnIptal;
            BackColor = Color.White;
            ClientSize = new Size(400, 390);
            Controls.Add(lblTur);
            Controls.Add(cmbTur);
            Controls.Add(lblPlaka);
            Controls.Add(txtPlaka);
            Controls.Add(lblMarka);
            Controls.Add(txtMarka);
            Controls.Add(lblModel);
            Controls.Add(txtModel);
            Controls.Add(lblYil);
            Controls.Add(nudYil);
            Controls.Add(lblUcret);
            Controls.Add(nudUcret);
            Controls.Add(lblKm);
            Controls.Add(nudKm);
            Controls.Add(lblOzel);
            Controls.Add(nudOzel);
            Controls.Add(btnKaydet);
            Controls.Add(btnIptal);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "AracEkleForm";
            Text = "Araç Ekle";
            ((System.ComponentModel.ISupportInitialize)hataGosterici).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOzel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTur;
        private ComboBox cmbTur;
        private Label lblPlaka;
        private TextBox txtPlaka;
        private Label lblMarka;
        private TextBox txtMarka;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblYil;
        private NumericUpDown nudYil;
        private Label lblUcret;
        private NumericUpDown nudUcret;
        private Label lblKm;
        private NumericUpDown nudKm;
        private Label lblOzel;
        private NumericUpDown nudOzel;
        private Button btnKaydet;
        private Button btnIptal;
        private ErrorProvider hataGosterici;
    }
}
