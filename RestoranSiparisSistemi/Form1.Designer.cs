namespace RestoranSiparisSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label14 = new Label();
            dgvMasalar = new DataGridView();
            btnMasaTemizle = new Button();
            btnMasaSil = new Button();
            btnMasaGuncelle = new Button();
            btnMasaEkle = new Button();
            cmbDurum = new ComboBox();
            label3 = new Label();
            txtKapasite = new TextBox();
            label2 = new Label();
            txtMasaNo = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            label15 = new Label();
            dgvPersonel = new DataGridView();
            btnPersonelTemizle = new Button();
            btnPersonelSil = new Button();
            btnPersonelGuncelle = new Button();
            btnPersonelEkle = new Button();
            button1 = new Button();
            txtAdSoyad = new TextBox();
            label4 = new Label();
            tabPage3 = new TabPage();
            label16 = new Label();
            dgvUrunler = new DataGridView();
            btnUrunTemizle = new Button();
            btnUrunSil = new Button();
            btnUrunGuncelle = new Button();
            btnUrunEkle = new Button();
            txtFiyat = new TextBox();
            label7 = new Label();
            cmbKategori = new ComboBox();
            label6 = new Label();
            txtUrunAdi = new TextBox();
            label5 = new Label();
            tabPage4 = new TabPage();
            label17 = new Label();
            dgvSiparisler = new DataGridView();
            btnSiparisDurumGuncelle = new Button();
            btnSiparisTemizle = new Button();
            btnSiparisSil = new Button();
            btnSiparisDetay = new Button();
            btnYeniSiparis = new Button();
            label10 = new Label();
            label9 = new Label();
            cmbSiparisDurum = new ComboBox();
            cmbPersonel = new ComboBox();
            cmbMasa = new ComboBox();
            label8 = new Label();
            tabPage5 = new TabPage();
            label18 = new Label();
            dgvRapor = new DataGridView();
            btnExcelAktar = new Button();
            btnPersonelPerformans = new Button();
            btnZRaporu = new Button();
            btnCiroHesapla = new Button();
            dtpBitis = new DateTimePicker();
            dtpBaslangic = new DateTimePicker();
            label12 = new Label();
            label13 = new Label();
            label11 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasalar).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1184, 761);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label14);
            tabPage1.Controls.Add(dgvMasalar);
            tabPage1.Controls.Add(btnMasaTemizle);
            tabPage1.Controls.Add(btnMasaSil);
            tabPage1.Controls.Add(btnMasaGuncelle);
            tabPage1.Controls.Add(btnMasaEkle);
            tabPage1.Controls.Add(cmbDurum);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(txtKapasite);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtMasaNo);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1176, 733);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Masalar";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label14.Location = new Point(467, 54);
            label14.Name = "label14";
            label14.Size = new Size(140, 21);
            label14.TabIndex = 8;
            label14.Text = "Masa Giriş Ekranı";
            // 
            // dgvMasalar
            // 
            dgvMasalar.AllowUserToAddRows = false;
            dgvMasalar.AllowUserToDeleteRows = false;
            dgvMasalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMasalar.Location = new Point(3, 319);
            dgvMasalar.Name = "dgvMasalar";
            dgvMasalar.ReadOnly = true;
            dgvMasalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMasalar.Size = new Size(1170, 418);
            dgvMasalar.TabIndex = 7;
            dgvMasalar.CellClick += dgvMasalar_CellClick;
            // 
            // btnMasaTemizle
            // 
            btnMasaTemizle.Font = new Font("Segoe UI", 10F);
            btnMasaTemizle.Location = new Point(824, 240);
            btnMasaTemizle.Name = "btnMasaTemizle";
            btnMasaTemizle.Size = new Size(123, 45);
            btnMasaTemizle.TabIndex = 6;
            btnMasaTemizle.Text = "Temizle";
            btnMasaTemizle.UseVisualStyleBackColor = true;
            btnMasaTemizle.Click += btnMasaTemizle_Click;
            // 
            // btnMasaSil
            // 
            btnMasaSil.Font = new Font("Segoe UI", 10F);
            btnMasaSil.Location = new Point(677, 240);
            btnMasaSil.Name = "btnMasaSil";
            btnMasaSil.Size = new Size(123, 45);
            btnMasaSil.TabIndex = 6;
            btnMasaSil.Text = "Sil";
            btnMasaSil.UseVisualStyleBackColor = true;
            btnMasaSil.Click += btnMasaSil_Click;
            // 
            // btnMasaGuncelle
            // 
            btnMasaGuncelle.Font = new Font("Segoe UI", 10F);
            btnMasaGuncelle.Location = new Point(527, 240);
            btnMasaGuncelle.Name = "btnMasaGuncelle";
            btnMasaGuncelle.Size = new Size(123, 45);
            btnMasaGuncelle.TabIndex = 6;
            btnMasaGuncelle.Text = "Güncelle";
            btnMasaGuncelle.UseVisualStyleBackColor = true;
            btnMasaGuncelle.Click += btnMasaGuncelle_Click;
            // 
            // btnMasaEkle
            // 
            btnMasaEkle.Font = new Font("Segoe UI", 10F);
            btnMasaEkle.Location = new Point(379, 240);
            btnMasaEkle.Name = "btnMasaEkle";
            btnMasaEkle.Size = new Size(123, 45);
            btnMasaEkle.TabIndex = 6;
            btnMasaEkle.Text = "Ekle";
            btnMasaEkle.UseVisualStyleBackColor = true;
            btnMasaEkle.Click += btnMasaEkle_Click;
            // 
            // cmbDurum
            // 
            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Items.AddRange(new object[] { "Dolu", "Boş" });
            cmbDurum.Location = new Point(467, 181);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(121, 23);
            cmbDurum.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(383, 184);
            label3.Name = "label3";
            label3.Size = new Size(55, 19);
            label3.TabIndex = 4;
            label3.Text = "Durum:";
            // 
            // txtKapasite
            // 
            txtKapasite.Location = new Point(467, 143);
            txtKapasite.Name = "txtKapasite";
            txtKapasite.Size = new Size(121, 23);
            txtKapasite.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(383, 146);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 2;
            label2.Text = "Kapasite:";
            // 
            // txtMasaNo
            // 
            txtMasaNo.Location = new Point(467, 110);
            txtMasaNo.Name = "txtMasaNo";
            txtMasaNo.Size = new Size(121, 23);
            txtMasaNo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(383, 111);
            label1.Name = "label1";
            label1.Size = new Size(67, 19);
            label1.TabIndex = 0;
            label1.Text = "Masa No:";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label15);
            tabPage2.Controls.Add(dgvPersonel);
            tabPage2.Controls.Add(btnPersonelTemizle);
            tabPage2.Controls.Add(btnPersonelSil);
            tabPage2.Controls.Add(btnPersonelGuncelle);
            tabPage2.Controls.Add(btnPersonelEkle);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(txtAdSoyad);
            tabPage2.Controls.Add(label4);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1176, 733);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Personel";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label15.Location = new Point(426, 87);
            label15.Name = "label15";
            label15.Size = new Size(166, 21);
            label15.TabIndex = 5;
            label15.Text = "Personel Giriş Ekranı";
            // 
            // dgvPersonel
            // 
            dgvPersonel.AllowUserToAddRows = false;
            dgvPersonel.AllowUserToDeleteRows = false;
            dgvPersonel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonel.Location = new Point(3, 289);
            dgvPersonel.Name = "dgvPersonel";
            dgvPersonel.ReadOnly = true;
            dgvPersonel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonel.Size = new Size(1170, 448);
            dgvPersonel.TabIndex = 4;
            dgvPersonel.CellClick += dgvPersonel_CellClick;
            // 
            // btnPersonelTemizle
            // 
            btnPersonelTemizle.Font = new Font("Segoe UI", 10F);
            btnPersonelTemizle.Location = new Point(787, 211);
            btnPersonelTemizle.Name = "btnPersonelTemizle";
            btnPersonelTemizle.Size = new Size(123, 45);
            btnPersonelTemizle.TabIndex = 3;
            btnPersonelTemizle.Text = "Temizle";
            btnPersonelTemizle.UseVisualStyleBackColor = true;
            btnPersonelTemizle.Click += btnPersonelTemizle_Click;
            // 
            // btnPersonelSil
            // 
            btnPersonelSil.Font = new Font("Segoe UI", 10F);
            btnPersonelSil.Location = new Point(640, 211);
            btnPersonelSil.Name = "btnPersonelSil";
            btnPersonelSil.Size = new Size(123, 45);
            btnPersonelSil.TabIndex = 3;
            btnPersonelSil.Text = "Sil";
            btnPersonelSil.UseVisualStyleBackColor = true;
            btnPersonelSil.Click += btnPersonelSil_Click;
            // 
            // btnPersonelGuncelle
            // 
            btnPersonelGuncelle.Font = new Font("Segoe UI", 10F);
            btnPersonelGuncelle.Location = new Point(497, 211);
            btnPersonelGuncelle.Name = "btnPersonelGuncelle";
            btnPersonelGuncelle.Size = new Size(123, 45);
            btnPersonelGuncelle.TabIndex = 3;
            btnPersonelGuncelle.Text = "Güncelle";
            btnPersonelGuncelle.UseVisualStyleBackColor = true;
            btnPersonelGuncelle.Click += btnPersonelGuncelle_Click;
            // 
            // btnPersonelEkle
            // 
            btnPersonelEkle.Font = new Font("Segoe UI", 10F);
            btnPersonelEkle.Location = new Point(349, 211);
            btnPersonelEkle.Name = "btnPersonelEkle";
            btnPersonelEkle.Size = new Size(123, 45);
            btnPersonelEkle.TabIndex = 3;
            btnPersonelEkle.Text = "Ekle";
            btnPersonelEkle.UseVisualStyleBackColor = true;
            btnPersonelEkle.Click += btnPersonelEkle_Click;
            // 
            // button1
            // 
            button1.Location = new Point(684, 229);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(426, 153);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(155, 23);
            txtAdSoyad.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(348, 153);
            label4.Name = "label4";
            label4.Size = new Size(72, 19);
            label4.TabIndex = 0;
            label4.Text = "Ad-Soyad:";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(label16);
            tabPage3.Controls.Add(dgvUrunler);
            tabPage3.Controls.Add(btnUrunTemizle);
            tabPage3.Controls.Add(btnUrunSil);
            tabPage3.Controls.Add(btnUrunGuncelle);
            tabPage3.Controls.Add(btnUrunEkle);
            tabPage3.Controls.Add(txtFiyat);
            tabPage3.Controls.Add(label7);
            tabPage3.Controls.Add(cmbKategori);
            tabPage3.Controls.Add(label6);
            tabPage3.Controls.Add(txtUrunAdi);
            tabPage3.Controls.Add(label5);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1176, 733);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Ürünler";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label16.Location = new Point(419, 100);
            label16.Name = "label16";
            label16.Size = new Size(138, 21);
            label16.TabIndex = 8;
            label16.Text = "Ürün Giriş Ekranı";
            // 
            // dgvUrunler
            // 
            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.AllowUserToDeleteRows = false;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(3, 376);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.ReadOnly = true;
            dgvUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUrunler.Size = new Size(1170, 349);
            dgvUrunler.TabIndex = 7;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            // 
            // btnUrunTemizle
            // 
            btnUrunTemizle.Font = new Font("Segoe UI", 10F);
            btnUrunTemizle.Location = new Point(779, 305);
            btnUrunTemizle.Name = "btnUrunTemizle";
            btnUrunTemizle.Size = new Size(123, 45);
            btnUrunTemizle.TabIndex = 6;
            btnUrunTemizle.Text = "Temizle";
            btnUrunTemizle.UseVisualStyleBackColor = true;
            btnUrunTemizle.Click += btnUrunTemizle_Click;
            // 
            // btnUrunSil
            // 
            btnUrunSil.Font = new Font("Segoe UI", 10F);
            btnUrunSil.Location = new Point(634, 305);
            btnUrunSil.Name = "btnUrunSil";
            btnUrunSil.Size = new Size(123, 45);
            btnUrunSil.TabIndex = 6;
            btnUrunSil.Text = "Sil";
            btnUrunSil.UseVisualStyleBackColor = true;
            btnUrunSil.Click += btnUrunSil_Click;
            // 
            // btnUrunGuncelle
            // 
            btnUrunGuncelle.Font = new Font("Segoe UI", 10F);
            btnUrunGuncelle.Location = new Point(490, 305);
            btnUrunGuncelle.Name = "btnUrunGuncelle";
            btnUrunGuncelle.Size = new Size(123, 45);
            btnUrunGuncelle.TabIndex = 6;
            btnUrunGuncelle.Text = "Güncelle";
            btnUrunGuncelle.UseVisualStyleBackColor = true;
            btnUrunGuncelle.Click += btnUrunGuncelle_Click;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.Font = new Font("Segoe UI", 10F);
            btnUrunEkle.Location = new Point(346, 305);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(123, 45);
            btnUrunEkle.TabIndex = 6;
            btnUrunEkle.Text = "Ekle";
            btnUrunEkle.UseVisualStyleBackColor = true;
            btnUrunEkle.Click += btnUrunEkle_Click;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(419, 256);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(128, 23);
            txtFiyat.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(346, 256);
            label7.Name = "label7";
            label7.Size = new Size(41, 19);
            label7.TabIndex = 4;
            label7.Text = "Fiyat:";
            // 
            // cmbKategori
            // 
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Yemek", "İçecek", "Tatlı" });
            cmbKategori.Location = new Point(419, 208);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(240, 23);
            cmbKategori.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(346, 209);
            label6.Name = "label6";
            label6.Size = new Size(63, 19);
            label6.TabIndex = 2;
            label6.Text = "Kategori:";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(419, 161);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(337, 23);
            txtUrunAdi.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(346, 165);
            label5.Name = "label5";
            label5.Size = new Size(67, 19);
            label5.TabIndex = 0;
            label5.Text = "Ürün Adı:";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(label17);
            tabPage4.Controls.Add(dgvSiparisler);
            tabPage4.Controls.Add(btnSiparisDurumGuncelle);
            tabPage4.Controls.Add(btnSiparisTemizle);
            tabPage4.Controls.Add(btnSiparisSil);
            tabPage4.Controls.Add(btnSiparisDetay);
            tabPage4.Controls.Add(btnYeniSiparis);
            tabPage4.Controls.Add(label10);
            tabPage4.Controls.Add(label9);
            tabPage4.Controls.Add(cmbSiparisDurum);
            tabPage4.Controls.Add(cmbPersonel);
            tabPage4.Controls.Add(cmbMasa);
            tabPage4.Controls.Add(label8);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1176, 733);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Siparişler";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label17.Location = new Point(420, 18);
            label17.Name = "label17";
            label17.Size = new Size(156, 21);
            label17.TabIndex = 5;
            label17.Text = "Sipariş Giriş Eklranı";
            // 
            // dgvSiparisler
            // 
            dgvSiparisler.AllowUserToAddRows = false;
            dgvSiparisler.AllowUserToDeleteRows = false;
            dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparisler.Location = new Point(8, 304);
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.ReadOnly = true;
            dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSiparisler.Size = new Size(1172, 433);
            dgvSiparisler.TabIndex = 4;
            dgvSiparisler.CellClick += dgvSiparisler_CellClick;
            // 
            // btnSiparisDurumGuncelle
            // 
            btnSiparisDurumGuncelle.Font = new Font("Segoe UI", 10F);
            btnSiparisDurumGuncelle.Location = new Point(638, 134);
            btnSiparisDurumGuncelle.Name = "btnSiparisDurumGuncelle";
            btnSiparisDurumGuncelle.Size = new Size(138, 40);
            btnSiparisDurumGuncelle.TabIndex = 3;
            btnSiparisDurumGuncelle.Text = " Durumu Güncelle";
            btnSiparisDurumGuncelle.UseVisualStyleBackColor = true;
            btnSiparisDurumGuncelle.Click += btnSiparisDurumGuncelle_Click;
            // 
            // btnSiparisTemizle
            // 
            btnSiparisTemizle.Font = new Font("Segoe UI", 10F);
            btnSiparisTemizle.Location = new Point(705, 219);
            btnSiparisTemizle.Name = "btnSiparisTemizle";
            btnSiparisTemizle.Size = new Size(123, 45);
            btnSiparisTemizle.TabIndex = 3;
            btnSiparisTemizle.Text = "Temizle";
            btnSiparisTemizle.UseVisualStyleBackColor = true;
            btnSiparisTemizle.Click += btnSiparisTemizle_Click;
            // 
            // btnSiparisSil
            // 
            btnSiparisSil.Font = new Font("Segoe UI", 10F);
            btnSiparisSil.Location = new Point(563, 219);
            btnSiparisSil.Name = "btnSiparisSil";
            btnSiparisSil.Size = new Size(123, 45);
            btnSiparisSil.TabIndex = 3;
            btnSiparisSil.Text = "Sil";
            btnSiparisSil.UseVisualStyleBackColor = true;
            btnSiparisSil.Click += btnSiparisSil_Click;
            // 
            // btnSiparisDetay
            // 
            btnSiparisDetay.Font = new Font("Segoe UI", 10F);
            btnSiparisDetay.Location = new Point(420, 219);
            btnSiparisDetay.Name = "btnSiparisDetay";
            btnSiparisDetay.Size = new Size(123, 45);
            btnSiparisDetay.TabIndex = 3;
            btnSiparisDetay.Text = "Sipariş Detayları";
            btnSiparisDetay.UseVisualStyleBackColor = true;
            btnSiparisDetay.Click += btnSiparisDetay_Click;
            // 
            // btnYeniSiparis
            // 
            btnYeniSiparis.Font = new Font("Segoe UI", 10F);
            btnYeniSiparis.Location = new Point(281, 219);
            btnYeniSiparis.Name = "btnYeniSiparis";
            btnYeniSiparis.Size = new Size(123, 45);
            btnYeniSiparis.TabIndex = 3;
            btnYeniSiparis.Text = "Yeni Sipariş Aç";
            btnYeniSiparis.UseVisualStyleBackColor = true;
            btnYeniSiparis.Click += btnYeniSiparis_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(291, 144);
            label10.Name = "label10";
            label10.Size = new Size(106, 19);
            label10.TabIndex = 2;
            label10.Text = "Sipariş Durumu:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(291, 106);
            label9.Name = "label9";
            label9.Size = new Size(63, 19);
            label9.TabIndex = 2;
            label9.Text = "Personel:";
            // 
            // cmbSiparisDurum
            // 
            cmbSiparisDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSiparisDurum.FormattingEnabled = true;
            cmbSiparisDurum.IntegralHeight = false;
            cmbSiparisDurum.ItemHeight = 15;
            cmbSiparisDurum.Items.AddRange(new object[] { "Hazırlanıyor", "Teslim Edildi", "Ödeme Alındı", "İptal" });
            cmbSiparisDurum.Location = new Point(420, 145);
            cmbSiparisDurum.Name = "cmbSiparisDurum";
            cmbSiparisDurum.Size = new Size(197, 23);
            cmbSiparisDurum.TabIndex = 1;
            // 
            // cmbPersonel
            // 
            cmbPersonel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonel.FormattingEnabled = true;
            cmbPersonel.IntegralHeight = false;
            cmbPersonel.ItemHeight = 15;
            cmbPersonel.Location = new Point(420, 103);
            cmbPersonel.Name = "cmbPersonel";
            cmbPersonel.Size = new Size(197, 23);
            cmbPersonel.TabIndex = 1;
            // 
            // cmbMasa
            // 
            cmbMasa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMasa.FormattingEnabled = true;
            cmbMasa.IntegralHeight = false;
            cmbMasa.ItemHeight = 15;
            cmbMasa.Location = new Point(420, 61);
            cmbMasa.Name = "cmbMasa";
            cmbMasa.Size = new Size(197, 23);
            cmbMasa.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(291, 64);
            label8.Name = "label8";
            label8.Size = new Size(45, 19);
            label8.TabIndex = 0;
            label8.Text = "Masa:";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(label18);
            tabPage5.Controls.Add(dgvRapor);
            tabPage5.Controls.Add(btnExcelAktar);
            tabPage5.Controls.Add(btnPersonelPerformans);
            tabPage5.Controls.Add(btnZRaporu);
            tabPage5.Controls.Add(btnCiroHesapla);
            tabPage5.Controls.Add(dtpBitis);
            tabPage5.Controls.Add(dtpBaslangic);
            tabPage5.Controls.Add(label12);
            tabPage5.Controls.Add(label13);
            tabPage5.Controls.Add(label11);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(1176, 733);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Raporlar";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label18.Location = new Point(322, 22);
            label18.Name = "label18";
            label18.Size = new Size(151, 21);
            label18.TabIndex = 4;
            label18.Text = "Rapor Alma Ekranı";
            // 
            // dgvRapor
            // 
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.AllowUserToDeleteRows = false;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Location = new Point(317, 294);
            dgvRapor.Name = "dgvRapor";
            dgvRapor.ReadOnly = true;
            dgvRapor.Size = new Size(420, 431);
            dgvRapor.TabIndex = 3;
            // 
            // btnExcelAktar
            // 
            btnExcelAktar.Font = new Font("Segoe UI", 10F);
            btnExcelAktar.Location = new Point(789, 390);
            btnExcelAktar.Name = "btnExcelAktar";
            btnExcelAktar.Size = new Size(123, 45);
            btnExcelAktar.TabIndex = 2;
            btnExcelAktar.Text = "Excel'e Aktar";
            btnExcelAktar.UseVisualStyleBackColor = true;
            btnExcelAktar.Click += btnExcelAktar_Click;
            // 
            // btnPersonelPerformans
            // 
            btnPersonelPerformans.Font = new Font("Segoe UI", 10F);
            btnPersonelPerformans.Location = new Point(614, 197);
            btnPersonelPerformans.Name = "btnPersonelPerformans";
            btnPersonelPerformans.Size = new Size(123, 50);
            btnPersonelPerformans.TabIndex = 2;
            btnPersonelPerformans.Text = "Personel Performansı";
            btnPersonelPerformans.UseVisualStyleBackColor = true;
            btnPersonelPerformans.Click += btnPersonelPerformans_Click;
            // 
            // btnZRaporu
            // 
            btnZRaporu.Font = new Font("Segoe UI", 10F);
            btnZRaporu.Location = new Point(469, 197);
            btnZRaporu.Name = "btnZRaporu";
            btnZRaporu.Size = new Size(123, 50);
            btnZRaporu.TabIndex = 2;
            btnZRaporu.Text = "Z Raporu Al";
            btnZRaporu.UseVisualStyleBackColor = true;
            btnZRaporu.Click += btnZRaporu_Click;
            // 
            // btnCiroHesapla
            // 
            btnCiroHesapla.Font = new Font("Segoe UI", 10F);
            btnCiroHesapla.Location = new Point(317, 197);
            btnCiroHesapla.Name = "btnCiroHesapla";
            btnCiroHesapla.Size = new Size(123, 50);
            btnCiroHesapla.TabIndex = 2;
            btnCiroHesapla.Text = "Ciro Hesapla";
            btnCiroHesapla.UseVisualStyleBackColor = true;
            btnCiroHesapla.Click += btnCiroHesapla_Click;
            // 
            // dtpBitis
            // 
            dtpBitis.Font = new Font("Segoe UI", 10F);
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(430, 133);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(141, 25);
            dtpBitis.TabIndex = 1;
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Font = new Font("Segoe UI", 10F);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(430, 90);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(141, 25);
            dtpBaslangic.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(322, 137);
            label12.Name = "label12";
            label12.Size = new Size(72, 19);
            label12.TabIndex = 0;
            label12.Text = "Bitiş Tarihi:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F);
            label13.Location = new Point(322, 57);
            label13.Name = "label13";
            label13.Size = new Size(163, 19);
            label13.TabIndex = 0;
            label13.Text = "Lütfen tarih aralığı giriniz:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(322, 96);
            label11.Name = "label11";
            label11.Size = new Size(103, 19);
            label11.TabIndex = 0;
            label11.Text = "Başlangıç Tarihi:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 761);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restoran Sipariş Sistemi";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMasalar).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonel).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label1;
        private ComboBox cmbDurum;
        private Label label3;
        private TextBox txtKapasite;
        private Label label2;
        private TextBox txtMasaNo;
        private Button btnMasaTemizle;
        private Button btnMasaSil;
        private Button btnMasaGuncelle;
        private Button btnMasaEkle;
        private DataGridView dgvMasalar;
        private TextBox txtAdSoyad;
        private Label label4;
        private Button btnPersonelEkle;
        private Button button1;
        private Button btnPersonelTemizle;
        private Button btnPersonelSil;
        private Button btnPersonelGuncelle;
        private DataGridView dgvPersonel;
        private Label label7;
        private ComboBox cmbKategori;
        private Label label6;
        private TextBox txtUrunAdi;
        private Label label5;
        private DataGridView dgvUrunler;
        private Button btnUrunTemizle;
        private Button btnUrunSil;
        private Button btnUrunGuncelle;
        private Button btnUrunEkle;
        private TextBox txtFiyat;
        private ComboBox cmbMasa;
        private Label label8;
        private Label label10;
        private Label label9;
        private ComboBox cmbSiparisDurum;
        private ComboBox cmbPersonel;
        private Button btnSiparisTemizle;
        private Button btnSiparisSil;
        private Button btnYeniSiparis;
        private DataGridView dgvSiparisler;
        private Button btnSiparisDurumGuncelle;
        private TabPage tabPage5;
        private DateTimePicker dtpBaslangic;
        private Label label11;
        private DateTimePicker dtpBitis;
        private Label label12;
        private Label label13;
        private Button btnExcelAktar;
        private Button btnCiroHesapla;
        private DataGridView dgvRapor;
        private Button btnPersonelPerformans;
        private Button btnZRaporu;
        private Button btnSiparisDetay;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
    }
}
