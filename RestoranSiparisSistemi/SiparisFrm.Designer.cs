namespace RestoranSiparisSistemi
{
    partial class SiparisFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            label1 = new Label();
            cmbUrun = new ComboBox();
            label2 = new Label();
            txtAdet = new TextBox();
            btnUrunEkle = new Button();
            btnUrunSil = new Button();
            dgvDetay = new DataGridView();
            lblToplamTutar = new Label();
            btnSiparisKaydet = new Button();
            label3 = new Label();
            cmbKategori = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvDetay).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(12, 62);
            label1.Name = "label1";
            label1.Size = new Size(43, 20);
            label1.TabIndex = 0;
            label1.Text = "Ürün:";
            // 
            // cmbUrun
            // 
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(87, 62);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(223, 23);
            cmbUrun.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(12, 99);
            label2.Name = "label2";
            label2.Size = new Size(44, 20);
            label2.TabIndex = 0;
            label2.Text = "Adet:";
            // 
            // txtAdet
            // 
            txtAdet.Location = new Point(87, 96);
            txtAdet.Name = "txtAdet";
            txtAdet.Size = new Size(100, 23);
            txtAdet.TabIndex = 2;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.Font = new Font("Segoe UI", 10F);
            btnUrunEkle.Location = new Point(54, 150);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(123, 45);
            btnUrunEkle.TabIndex = 3;
            btnUrunEkle.Text = "Ürün Ekle";
            btnUrunEkle.UseVisualStyleBackColor = true;
            btnUrunEkle.Click += btnUrunEkle_Click;
            // 
            // btnUrunSil
            // 
            btnUrunSil.Font = new Font("Segoe UI", 10F);
            btnUrunSil.Location = new Point(199, 150);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(123, 45);
            btnUrunSil.TabIndex = 3;
            btnUrunSil.Text = "Ürün Sil";
            btnUrunSil.UseVisualStyleBackColor = true;
            btnUrunSil.Click += btnUrunSil_Click;
            // 
            // dgvDetay
            // 
            dgvDetay.AllowUserToAddRows = false;
            dgvDetay.AllowUserToDeleteRows = false;
            dgvDetay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetay.Location = new Point(12, 224);
            dgvDetay.Name = "dgvDetay";
            dgvDetay.ReadOnly = true;
            dgvDetay.Size = new Size(605, 178);
            dgvDetay.TabIndex = 4;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamTutar.Location = new Point(244, 422);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(135, 17);
            lblToplamTutar.TabIndex = 5;
            lblToplamTutar.Text = "Toplam Tutar: 0,00 ₺";
            // 
            // btnSiparisKaydet
            // 
            btnSiparisKaydet.Font = new Font("Segoe UI", 10F);
            btnSiparisKaydet.Location = new Point(54, 408);
            btnSiparisKaydet.Name = "btnSiparisKaydet";
            btnSiparisKaydet.Size = new Size(123, 45);
            btnSiparisKaydet.TabIndex = 6;
            btnSiparisKaydet.Text = "Siparişi Kaydet";
            btnSiparisKaydet.UseVisualStyleBackColor = true;
            btnSiparisKaydet.Click += btnSiparisKaydet_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(12, 23);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 0;
            label3.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Yemek", "İçecek", "Tatlı" });
            cmbKategori.Location = new Point(87, 24);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(223, 23);
            cmbKategori.TabIndex = 1;
            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;
            // 
            // SiparisFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 511);
            Controls.Add(btnSiparisKaydet);
            Controls.Add(lblToplamTutar);
            Controls.Add(dgvDetay);
            Controls.Add(btnUrunSil);
            Controls.Add(btnUrunEkle);
            Controls.Add(txtAdet);
            Controls.Add(cmbKategori);
            Controls.Add(cmbUrun);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "SiparisFrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sipariş Detayı";
            Load += SiparisFrm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbUrun;
        private Label label2;
        private TextBox txtAdet;
        private Button btnUrunEkle;
        private Button btnUrunSil;
        private DataGridView dgvDetay;
        private Label lblToplamTutar;
        private Button btnSiparisKaydet;
        private Label label3;
        private ComboBox cmbKategori;
    }
}