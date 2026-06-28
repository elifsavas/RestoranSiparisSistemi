using Microsoft.Data.Sqlite;

namespace RestoranSiparisSistemi
{
    public partial class Form1 : Form
    {

        private void Form1_Load(object sender, EventArgs e)
        {
            MasalariYukle();
            PersonelYukle();
            UrunleriYukle();
            SiparisleriYukle();
            MasaComboYukle();
            PersonelComboYukle();
            TemaUygula();
        }

        private void TemaUygula()
        {
            // Ana form
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            // Tüm kontrollere temayı uygula
            TemaKontrollereUygula(this.Controls);
        }

        private void TemaKontrollereUygula(Control.ControlCollection kontroller)
        {
            foreach (Control kontrol in kontroller)
            {
                if (kontrol is TabControl tab)
                {
                    tab.BackColor = Color.FromArgb(30, 30, 30);
                    tab.ForeColor = Color.White;
                }
                else if (kontrol is TabPage tabPage)
                {
                    tabPage.BackColor = Color.FromArgb(40, 40, 40);
                    tabPage.ForeColor = Color.White;
                }
                else if (kontrol is Button buton)
                {
                    buton.BackColor = Color.FromArgb(230, 100, 20);
                    buton.ForeColor = Color.White;
                    buton.FlatStyle = FlatStyle.Flat;
                    buton.FlatAppearance.BorderColor = Color.FromArgb(255, 130, 50);
                    buton.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (kontrol is TextBox textBox)
                {
                    textBox.BackColor = Color.FromArgb(55, 55, 55);
                    textBox.ForeColor = Color.White;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (kontrol is ComboBox comboBox)
                {
                    comboBox.BackColor = Color.FromArgb(55, 55, 55);
                    comboBox.ForeColor = Color.White;
                    comboBox.FlatStyle = FlatStyle.Flat;
                }
                else if (kontrol is Label label)
                {
                    label.ForeColor = Color.White;
                    label.BackColor = Color.Transparent;
                }
                else if (kontrol is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(40, 40, 40);
                    dgv.ForeColor = Color.White;
                    dgv.GridColor = Color.FromArgb(70, 70, 70);
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 100, 20);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 100, 20);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.RowHeadersVisible = false;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                else if (kontrol is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(40, 40, 40);
                    dtp.CalendarForeColor = Color.White;
                }
                else if (kontrol is GroupBox groupBox)
                {
                    groupBox.ForeColor = Color.FromArgb(230, 100, 20);
                }

                // Alt kontrollere de uygula
                if (kontrol.Controls.Count > 0)
                {
                    TemaKontrollereUygula(kontrol.Controls);
                }
            }
        }


        public Form1() => InitializeComponent();
        // ==================== MASALAR ====================

        private void MasalariYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Masalar";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    dgvMasalar.DataSource = tablo;
                }
            }
        }

        private void btnMasaEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMasaNo.Text) || string.IsNullOrWhiteSpace(txtKapasite.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMasaNo.Text, out int masaNo) || masaNo <= 0)
            {
                MessageBox.Show("Masa No geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKapasite.Text, out int kapasite) || kapasite <= 0)
            {
                MessageBox.Show("Kapasite geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Masalar (MasaNo, Kapasite, Durum) VALUES (@MasaNo, @Kapasite, @Durum)";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaNo", txtMasaNo.Text);
                    komut.Parameters.AddWithValue("@Kapasite", txtKapasite.Text);
                    komut.Parameters.AddWithValue("@Durum", cmbDurum.SelectedItem?.ToString() ?? "Boş");
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Masa eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MasalariYukle();
            MasaComboYukle();
            btnMasaTemizle_Click(sender, e);
        }

        private void btnMasaGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMasalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek masayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMasaNo.Text, out int masaNo) || masaNo <= 0)
            {
                MessageBox.Show("Masa No geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtKapasite.Text, out int kapasite) || kapasite <= 0)
            {
                MessageBox.Show("Kapasite geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masaID = Convert.ToInt32(dgvMasalar.SelectedRows[0].Cells["MasaID"].Value);

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "UPDATE Masalar SET MasaNo=@MasaNo, Kapasite=@Kapasite, Durum=@Durum WHERE MasaID=@MasaID";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaNo", txtMasaNo.Text);
                    komut.Parameters.AddWithValue("@Kapasite", txtKapasite.Text);
                    komut.Parameters.AddWithValue("@Durum", cmbDurum.SelectedItem?.ToString() ?? "Boş");
                    komut.Parameters.AddWithValue("@MasaID", masaID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Masa güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MasalariYukle();
            MasaComboYukle();
            btnMasaTemizle_Click(sender, e);
        }

        private void btnMasaSil_Click(object sender, EventArgs e)
        {
            if (dgvMasalar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek masayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masaID = Convert.ToInt32(dgvMasalar.SelectedRows[0].Cells["MasaID"].Value);

            var onay = MessageBox.Show("Bu masayı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.No) return;

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();

                // Önce sipariş detaylarını sil
                string detaySil = @"DELETE FROM SiparisDetay WHERE SiparisID IN 
                        (SELECT SiparisID FROM Siparisler WHERE MasaID=@MasaID)";
                using (var komut = new SqliteCommand(detaySil, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaID", masaID);
                    komut.ExecuteNonQuery();
                }

                // Sonra siparişleri sil
                string siparisSil = "DELETE FROM Siparisler WHERE MasaID=@MasaID";
                using (var komut = new SqliteCommand(siparisSil, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaID", masaID);
                    komut.ExecuteNonQuery();
                }

                // Son olarak masayı sil
                string masaSil = "DELETE FROM Masalar WHERE MasaID=@MasaID";
                using (var komut = new SqliteCommand(masaSil, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaID", masaID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Masa silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            MasalariYukle();
            MasaComboYukle();
        }

        private void btnMasaTemizle_Click(object sender, EventArgs e)
        {
            txtMasaNo.Clear();
            txtKapasite.Clear();
            cmbDurum.SelectedIndex = -1;
        }

       
        // ==================== PERSONEL ====================

        private void PersonelYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Personel";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    dgvPersonel.DataSource = tablo;
                }
            }
        }

        private void btnPersonelEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen ad soyad girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Personel (AdSoyad) VALUES (@AdSoyad)";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@AdSoyad", txtAdSoyad.Text);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Personel eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PersonelYukle();
            btnPersonelTemizle_Click(sender, e);
            PersonelComboYukle();
        }

        private void btnPersonelGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek personeli seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int personelID = Convert.ToInt32(dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value);

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "UPDATE Personel SET AdSoyad=@AdSoyad WHERE PersonelID=@PersonelID";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@AdSoyad", txtAdSoyad.Text);
                    komut.Parameters.AddWithValue("@PersonelID", personelID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Personel güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PersonelYukle();
            PersonelComboYukle();
            btnPersonelTemizle_Click(sender, e);
        }

        private void btnPersonelSil_Click(object sender, EventArgs e)
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek personeli seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int personelID = Convert.ToInt32(dgvPersonel.SelectedRows[0].Cells["PersonelID"].Value);

            var onay = MessageBox.Show("Bu personeli silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.No) return;

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();

                // Aktif sipariş var mı kontrol et
                string kontrolSorgu = @"SELECT COUNT(*) FROM Siparisler 
                            WHERE PersonelID=@PersonelID 
                            AND Durum != 'Ödeme Alındı' 
                            AND Durum != 'İptal'";
                using (var komut = new SqliteCommand(kontrolSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@PersonelID", personelID);
                    int aktifSiparis = Convert.ToInt32(komut.ExecuteScalar());

                    if (aktifSiparis > 0)
                    {
                        MessageBox.Show("Bu personele ait aktif siparişler var, silinemez!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string personelSil = "DELETE FROM Personel WHERE PersonelID=@PersonelID";
                using (var komut = new SqliteCommand(personelSil, baglanti))
                {
                    komut.Parameters.AddWithValue("@PersonelID", personelID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Personel silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PersonelYukle();
            PersonelComboYukle();
        }

        private void btnPersonelTemizle_Click(object sender, EventArgs e)
        {
            txtAdSoyad.Clear();
        }

        // ==================== ÜRÜNLER ====================

        private void UrunleriYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Urunler";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    dgvUrunler.DataSource = tablo;
                }
            }
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text) || string.IsNullOrWhiteSpace(txtFiyat.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtFiyat.Text, out double fiyat) || fiyat <= 0)
            {
                MessageBox.Show("Fiyat geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "INSERT INTO Urunler (UrunAdi, Kategori, Fiyat) VALUES (@UrunAdi, @Kategori, @Fiyat)";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
                    komut.Parameters.AddWithValue("@Kategori", cmbKategori.SelectedItem?.ToString() ?? "");
                    komut.Parameters.AddWithValue("@Fiyat", Convert.ToDouble(txtFiyat.Text));
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UrunleriYukle();
            btnUrunTemizle_Click(sender, e);
        }

        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtFiyat.Text, out double fiyat) || fiyat <= 0)
            {
                MessageBox.Show("Fiyat geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunID = Convert.ToInt32(dgvUrunler.SelectedRows[0].Cells["UrunID"].Value);

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "UPDATE Urunler SET UrunAdi=@UrunAdi, Kategori=@Kategori, Fiyat=@Fiyat WHERE UrunID=@UrunID";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@UrunAdi", txtUrunAdi.Text);
                    komut.Parameters.AddWithValue("@Kategori", cmbKategori.SelectedItem?.ToString() ?? "");
                    komut.Parameters.AddWithValue("@Fiyat", Convert.ToDouble(txtFiyat.Text));
                    komut.Parameters.AddWithValue("@UrunID", urunID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UrunleriYukle();
            btnUrunTemizle_Click(sender, e);
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunID = Convert.ToInt32(dgvUrunler.SelectedRows[0].Cells["UrunID"].Value);

            var onay = MessageBox.Show("Bu ürünü silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.No) return;

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();

                // Aktif siparişte bu ürün var mı kontrol et
                string kontrolSorgu = @"SELECT COUNT(*) FROM SiparisDetay sd
                            JOIN Siparisler s ON sd.SiparisID = s.SiparisID
                            WHERE sd.UrunID=@UrunID 
                            AND s.Durum != 'Ödeme Alındı' 
                            AND s.Durum != 'İptal'";
                using (var komut = new SqliteCommand(kontrolSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@UrunID", urunID);
                    int aktifSiparis = Convert.ToInt32(komut.ExecuteScalar());

                    if (aktifSiparis > 0)
                    {
                        MessageBox.Show("Bu ürün aktif siparişlerde kullanılıyor, silinemez!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string urunSil = "DELETE FROM Urunler WHERE UrunID=@UrunID";
                using (var komut = new SqliteCommand(urunSil, baglanti))
                {
                    komut.Parameters.AddWithValue("@UrunID", urunID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            UrunleriYukle();
        }

        private void btnUrunTemizle_Click(object sender, EventArgs e)
        {
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            cmbKategori.SelectedIndex = -1;
        }

        // ==================== SİPARİŞLER ====================

        private void SiparisleriYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT s.SiparisID, s.MasaID, m.MasaNo, p.AdSoyad, 
                 s.SiparisTarihi, s.Durum 
                 FROM Siparisler s
                 JOIN Masalar m ON s.MasaID = m.MasaID
                 JOIN Personel p ON s.PersonelID = p.PersonelID
                 WHERE DATE(s.SiparisTarihi) = DATE('now')
                 ORDER BY s.SiparisID DESC";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())


                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    dgvSiparisler.DataSource = tablo;
                }
            }
        }

        private void MasaComboYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT MasaID, MasaNo FROM Masalar";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    cmbMasa.DataSource = tablo;
                    cmbMasa.DisplayMember = "MasaNo";
                    cmbMasa.ValueMember = "MasaID";
                }
            }
        }

        private void PersonelComboYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT PersonelID, AdSoyad FROM Personel";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                    cmbPersonel.DataSource = tablo;
                    cmbPersonel.DisplayMember = "AdSoyad";
                    cmbPersonel.ValueMember = "PersonelID";
                }
            }
        }

        private void btnYeniSiparis_Click(object sender, EventArgs e)
        {
            if (cmbMasa.SelectedValue == null || cmbPersonel.SelectedValue == null)
            {
                MessageBox.Show("Lütfen masa ve personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int masaID = Convert.ToInt32(cmbMasa.SelectedValue);
            int personelID = Convert.ToInt32(cmbPersonel.SelectedValue);

            // Bu masada aktif sipariş var mı kontrol et
            int mevcutSiparisID = 0;
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string kontrolSorgu = @"SELECT SiparisID FROM Siparisler 
                                WHERE MasaID=@MasaID 
                                AND Durum != 'Ödeme Alındı' 
                                AND Durum != 'İptal'
                                ORDER BY SiparisID DESC LIMIT 1";
                using (var komut = new SqliteCommand(kontrolSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@MasaID", masaID);
                    var sonuc = komut.ExecuteScalar();
                    if (sonuc != null)
                    {
                        mevcutSiparisID = Convert.ToInt32(sonuc);
                    }
                }
            }

            SiparisFrm frm = new SiparisFrm(masaID, personelID, mevcutSiparisID);
            frm.ShowDialog();
            SiparisleriYukle();
            MasalariYukle();
            MasaComboYukle();
        }

        private void btnSiparisSil_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek siparişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int siparisID = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["SiparisID"].Value);

            var onay = MessageBox.Show("Bu siparişi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.No) return;

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();

                string detaySil = "DELETE FROM SiparisDetay WHERE SiparisID=@SiparisID";
                using (var komut = new SqliteCommand(detaySil, baglanti))
                {
                    komut.Parameters.AddWithValue("@SiparisID", siparisID);
                    komut.ExecuteNonQuery();
                }

                string siparisSil = "DELETE FROM Siparisler WHERE SiparisID=@SiparisID";
                using (var komut = new SqliteCommand(siparisSil, baglanti))
                {
                    komut.Parameters.AddWithValue("@SiparisID", siparisID);
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Sipariş silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SiparisleriYukle();
        }

        private void btnSiparisTemizle_Click(object sender, EventArgs e)
        {
            cmbMasa.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvMasalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvMasalar.Rows[e.RowIndex];
            txtMasaNo.Text = satir.Cells["MasaNo"].Value?.ToString();
            txtKapasite.Text = satir.Cells["Kapasite"].Value?.ToString();
            cmbDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString();
        }

        private void dgvPersonel_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvPersonel.Rows[e.RowIndex];
            txtAdSoyad.Text = satir.Cells["AdSoyad"].Value?.ToString();
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];
            txtUrunAdi.Text = satir.Cells["UrunAdi"].Value?.ToString();
            txtFiyat.Text = satir.Cells["Fiyat"].Value?.ToString();
            cmbKategori.SelectedItem = satir.Cells["Kategori"].Value?.ToString();
        }

        private void dgvSiparisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvSiparisler.Rows[e.RowIndex];
            cmbSiparisDurum.SelectedItem = satir.Cells["Durum"].Value?.ToString();
        }

        private void btnSiparisDurumGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek siparişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSiparisDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen durum seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int siparisID = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["SiparisID"].Value);

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "UPDATE Siparisler SET Durum=@Durum WHERE SiparisID=@SiparisID";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Durum", cmbSiparisDurum.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@SiparisID", siparisID);
                    komut.ExecuteNonQuery();
                }

                if (cmbSiparisDurum.SelectedItem.ToString() == "Ödeme Alındı")
                {
                    int masaID = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["MasaID"].Value);
                    string masaSorgu = "UPDATE Masalar SET Durum='Boş' WHERE MasaID=@MasaID";
                    using (var masaKomut = new SqliteCommand(masaSorgu, baglanti))
                    {
                        masaKomut.Parameters.AddWithValue("@MasaID", masaID);
                        masaKomut.ExecuteNonQuery();
                    }
                    MasalariYukle();
                    MasaComboYukle();
                }
            }

            MessageBox.Show("Sipariş durumu güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SiparisleriYukle();
        }

        // ==================== RAPORLAR ====================

        private void RaporPersonelYukle()
        {
            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT PersonelID, AdSoyad FROM Personel";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    var tablo = new System.Data.DataTable();
                    tablo.Load(okuyucu);
                }
            }
        }

        private void btnCiroHesapla_Click(object sender, EventArgs e)
        {
            string baslangic = dtpBaslangic.Value.ToString("yyyy-MM-dd");
            string bitis = dtpBitis.Value.ToString("yyyy-MM-dd");

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT u.UrunAdi, 
                         SUM(sd.Adet) AS ToplamAdet,
                         u.Fiyat AS BirimFiyat,
                         SUM(sd.Adet * sd.BirimFiyat) AS ToplamFiyat
                         FROM SiparisDetay sd
                         JOIN Urunler u ON sd.UrunID = u.UrunID
                         JOIN Siparisler s ON sd.SiparisID = s.SiparisID
                         WHERE DATE(s.SiparisTarihi) BETWEEN @Baslangic AND @Bitis
                         AND s.Durum = 'Ödeme Alındı'
                         GROUP BY u.UrunID";

                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Baslangic", baslangic);
                    komut.Parameters.AddWithValue("@Bitis", bitis);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        var tablo = new System.Data.DataTable();
                        tablo.Load(okuyucu);

                        // Toplam satırı için extra sütun ekle
                        double genelToplam = 0;
                        foreach (System.Data.DataRow satir in tablo.Rows)
                        {
                            genelToplam += Convert.ToDouble(satir["ToplamFiyat"]);
                        }

                        // Toplam satırını ekle
                        tablo.Columns["UrunAdi"].AllowDBNull = true;
                        tablo.Columns["ToplamAdet"].AllowDBNull = true;
                        tablo.Columns["BirimFiyat"].AllowDBNull = true;

                        System.Data.DataRow toplamSatir = tablo.NewRow();
                        toplamSatir["UrunAdi"] = "GENEL TOPLAM";
                        toplamSatir["ToplamAdet"] = DBNull.Value;
                        toplamSatir["BirimFiyat"] = DBNull.Value;
                        toplamSatir["ToplamFiyat"] = genelToplam;
                        tablo.Rows.Add(toplamSatir);

                        dgvRapor.DataSource = null;
                        dgvRapor.DataSource = tablo;
                    }
                }
            }
        }

        private void btnZRaporu_Click(object sender, EventArgs e)
        {
            string baslangic = dtpBaslangic.Value.ToString("yyyy-MM-dd");
            string bitis = dtpBitis.Value.ToString("yyyy-MM-dd");

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT s.Durum,
                         COUNT(s.SiparisID) AS SiparisSayisi,
                         SUM(sd.Adet * sd.BirimFiyat) AS ToplamTutar
                         FROM Siparisler s
                         JOIN SiparisDetay sd ON s.SiparisID = sd.SiparisID
                         WHERE DATE(s.SiparisTarihi) BETWEEN @Baslangic AND @Bitis
                         GROUP BY s.Durum";

                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Baslangic", baslangic);
                    komut.Parameters.AddWithValue("@Bitis", bitis);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        var tablo = new System.Data.DataTable();
                        tablo.Load(okuyucu);
                        dgvRapor.DataSource = tablo;
                    }
                }
            }
        }

        private void btnPersonelPerformans_Click(object sender, EventArgs e)
        {
            string baslangic = dtpBaslangic.Value.ToString("yyyy-MM-dd");
            string bitis = dtpBitis.Value.ToString("yyyy-MM-dd");

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT p.AdSoyad,
                         SUM(sd.Adet * sd.BirimFiyat) AS ToplamSatis
                         FROM Siparisler s
                         JOIN Personel p ON s.PersonelID = p.PersonelID
                         JOIN SiparisDetay sd ON s.SiparisID = sd.SiparisID
                         WHERE DATE(s.SiparisTarihi) BETWEEN @Baslangic AND @Bitis
                         GROUP BY p.PersonelID";

                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Baslangic", baslangic);
                    komut.Parameters.AddWithValue("@Bitis", bitis);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        var tablo = new System.Data.DataTable();
                        tablo.Load(okuyucu);
                        dgvRapor.DataSource = tablo;
                    }
                }
            }
        }
        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog kayitDiyalog = new SaveFileDialog();
            kayitDiyalog.Filter = "CSV Dosyası (*.csv)|*.csv";
            kayitDiyalog.FileName = $"Rapor_{DateTime.Now:yyyy-MM-dd}";

            if (kayitDiyalog.ShowDialog() == DialogResult.OK)
            {
                using (var writer = new System.IO.StreamWriter(kayitDiyalog.FileName, false, System.Text.Encoding.UTF8))
                {
                    // Sütun başlıklarını yaz
                    var basliklar = new List<string>();
                    foreach (DataGridViewColumn sutun in dgvRapor.Columns)
                    {
                        basliklar.Add(sutun.HeaderText);
                    }
                    writer.WriteLine(string.Join(";", basliklar));

                    // Satırları yaz
                    foreach (DataGridViewRow satir in dgvRapor.Rows)
                    {
                        var degerler = new List<string>();
                        foreach (DataGridViewCell hucre in satir.Cells)
                        {
                            degerler.Add(hucre.Value?.ToString() ?? "");
                        }
                        writer.WriteLine(string.Join(";", degerler));
                    }
                }

                MessageBox.Show("Rapor Excel'e aktarıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSiparisDetay_Click(object sender, EventArgs e)
        {
            if (dgvSiparisler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir sipariş seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int siparisID = Convert.ToInt32(dgvSiparisler.SelectedRows[0].Cells["SiparisID"].Value);

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT u.UrunAdi, sd.Adet, sd.BirimFiyat,
                         (sd.Adet * sd.BirimFiyat) AS Toplam
                         FROM SiparisDetay sd
                         JOIN Urunler u ON sd.UrunID = u.UrunID
                         WHERE sd.SiparisID = @SiparisID";

                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@SiparisID", siparisID);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        var tablo = new System.Data.DataTable();
                        tablo.Load(okuyucu);

                        // Toplam satırı ekle
                        double genelToplam = 0;
                        foreach (System.Data.DataRow satir in tablo.Rows)
                        {
                            genelToplam += Convert.ToDouble(satir["Toplam"]);
                        }

                        tablo.Columns["UrunAdi"].AllowDBNull = true;
                        tablo.Columns["Adet"].AllowDBNull = true;
                        tablo.Columns["BirimFiyat"].AllowDBNull = true;

                        System.Data.DataRow toplamSatir = tablo.NewRow();
                        toplamSatir["UrunAdi"] = "TOPLAM";
                        toplamSatir["Adet"] = DBNull.Value;
                        toplamSatir["BirimFiyat"] = DBNull.Value;
                        toplamSatir["Toplam"] = genelToplam;
                        tablo.Rows.Add(toplamSatir);

                        // Yeni bir form açıp göster
                        Form detayForm = new Form();
                        detayForm.Text = $"Sipariş #{siparisID} Detayları";
                        detayForm.Size = new Size(500, 400);
                        detayForm.StartPosition = FormStartPosition.CenterScreen;

                        DataGridView dgv = new DataGridView();
                        dgv.Dock = DockStyle.Fill;
                        dgv.DataSource = tablo;
                        dgv.AllowUserToAddRows = false;
                        dgv.AllowUserToDeleteRows = false;
                        dgv.ReadOnly = true;

                        detayForm.Controls.Add(dgv);
                        detayForm.ShowDialog();
                    }
                }
            }
        }

    }

}

