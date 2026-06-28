using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using Microsoft.Data.Sqlite;

namespace RestoranSiparisSistemi
{
    public partial class SiparisFrm : Form
    {
        private int _masaID;
        private int _personelID;
        private int _siparisID;
        private List<SiparisDetayItem> _detayListesi = new List<SiparisDetayItem>();

        public SiparisFrm(int masaID, int personelID, int siparisID)
        {
            InitializeComponent();
            _masaID = masaID;
            _personelID = personelID;
            _siparisID = siparisID;
        }

        private void SiparisFrm_Load(object sender, EventArgs e)
        {
            DetayTablosunuGuncelle();
            TemaUygulaSiparis();
        }


        private void TemaUygulaSiparis()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            foreach (Control kontrol in this.Controls)
            {
                UygulaKontrol(kontrol);
            }
        }

        private void UygulaKontrol(Control kontrol)
        {
            if (kontrol is Button buton)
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

            foreach (Control altKontrol in kontrol.Controls)
            {
                UygulaKontrol(altKontrol);
            }
        }

        private void UrunleriYukle()
        {
            if (cmbKategori.SelectedItem == null) return;

            string secilenKategori = cmbKategori.SelectedItem.ToString();

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = "SELECT UrunID, UrunAdi, Fiyat FROM Urunler WHERE Kategori=@Kategori";
                using (var komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@Kategori", secilenKategori);
                    using (var okuyucu = komut.ExecuteReader())
                    {
                        var tablo = new System.Data.DataTable();
                        tablo.Load(okuyucu);
                        cmbUrun.DataSource = tablo;
                        cmbUrun.DisplayMember = "UrunAdi";
                        cmbUrun.ValueMember = "UrunID";
                    }
                }
            }
        }

        private void DetayTablosunuGuncelle()
        {
            dgvDetay.DataSource = null;
            dgvDetay.DataSource = _detayListesi.Select(d => new
            {
                UrunAdi = d.UrunAdi,
                Adet = d.Adet,
                BirimFiyat = d.BirimFiyat.ToString("C2"),
                Toplam = (d.Adet * d.BirimFiyat).ToString("C2")
            }).ToList();

            double toplam = _detayListesi.Sum(d => d.Adet * d.BirimFiyat);
            lblToplamTutar.Text = $"Toplam Tutar: {toplam:C2}";
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtAdet.Text, out int adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir adet girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seciliSatir = (cmbUrun.SelectedItem as System.Data.DataRowView);
            int urunID = Convert.ToInt32(seciliSatir["UrunID"]);
            string urunAdi = seciliSatir["UrunAdi"].ToString();
            double fiyat = Convert.ToDouble(seciliSatir["Fiyat"]);

            // Aynı ürün zaten ekliyse adedi artır
            var mevcutUrun = _detayListesi.FirstOrDefault(d => d.UrunID == urunID);
            if (mevcutUrun != null)
            {
                mevcutUrun.Adet += adet;
            }
            else
            {
                _detayListesi.Add(new SiparisDetayItem
                {
                    UrunID = urunID,
                    UrunAdi = urunAdi,
                    Adet = adet,
                    BirimFiyat = fiyat
                });
            }

            DetayTablosunuGuncelle();
            txtAdet.Clear();
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (dgvDetay.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliIndex = dgvDetay.SelectedRows[0].Index;
            _detayListesi.RemoveAt(seciliIndex);
            DetayTablosunuGuncelle();
        }

        private void btnSiparisKaydet_Click(object sender, EventArgs e)
        {
            if (_detayListesi.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var baglanti = new SqliteConnection(VeriTabani.BaglantiCumlesi))
            {
                baglanti.Open();

                // Mevcut sipariş yoksa yeni sipariş oluştur
                if (_siparisID == 0)
                {
                    string siparisSorgu = @"INSERT INTO Siparisler 
                (MasaID, PersonelID, SiparisTarihi, Durum) 
                VALUES (@MasaID, @PersonelID, @Tarih, @Durum)";

                    using (var komut = new SqliteCommand(siparisSorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@MasaID", _masaID);
                        komut.Parameters.AddWithValue("@PersonelID", _personelID);
                        komut.Parameters.AddWithValue("@Tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        komut.Parameters.AddWithValue("@Durum", "Hazırlanıyor");
                        komut.ExecuteNonQuery();
                    }

                    using (var komut = new SqliteCommand("SELECT last_insert_rowid()", baglanti))
                    {
                        _siparisID = Convert.ToInt32(komut.ExecuteScalar());
                    }
                }

                // Sipariş detaylarını ekle
                foreach (var detay in _detayListesi)
                {
                    string detaySorgu = @"INSERT INTO SiparisDetay 
                (SiparisID, UrunID, Adet, BirimFiyat) 
                VALUES (@SiparisID, @UrunID, @Adet, @BirimFiyat)";

                    using (var komut = new SqliteCommand(detaySorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@SiparisID", _siparisID);
                        komut.Parameters.AddWithValue("@UrunID", detay.UrunID);
                        komut.Parameters.AddWithValue("@Adet", detay.Adet);
                        komut.Parameters.AddWithValue("@BirimFiyat", detay.BirimFiyat);
                        komut.ExecuteNonQuery();
                    }
                }

                // Masayı Dolu yap
                string masaSorgu = "UPDATE Masalar SET Durum='Dolu' WHERE MasaID=@MasaID";
                using (var masaKomut = new SqliteCommand(masaSorgu, baglanti))
                {
                    masaKomut.Parameters.AddWithValue("@MasaID", _masaID);
                    masaKomut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Sipariş kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            UrunleriYukle();
        }
    }

    // Yardımcı sınıf — sipariş detay satırlarını tutmak için
    public class SiparisDetayItem
    {
        public int UrunID { get; set; }
        public string UrunAdi { get; set; }
        public int Adet { get; set; }
        public double BirimFiyat { get; set; }
    }
}