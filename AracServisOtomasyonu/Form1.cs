using AracServisOtomasyonu.Database;
using AracServisOtomasyonu.Models;
using AracServisOtomasyonu.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AracServisOtomasyonu
{
    public partial class Form1 : Form
    {
        // Çok Katmanlı Mimari: Formlar sadece Service katmanını çağırır.
        private readonly MusteriService _musteriService;
        private readonly AracService _aracService;
        private readonly ServisKaydiService _servisService;

        public Form1()
        {
            InitializeComponent();

            _musteriService = new MusteriService();
            _aracService = new AracService();
            _servisService = new ServisKaydiService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Veritabanı bağlantı kontrolü
                if (DbBaglanti.BaglantiTestEt(out string hata))
                {
                    lblDbStatus.Text = "✔ MySQL Veritabanı Bağlantısı Başarılı (localhost:3306 - arac_servis_db)";
                    lblDbStatus.ForeColor = Color.FromArgb(16, 120, 80);
                }
                else
                {
                    lblDbStatus.Text = "❌ MySQL Bağlantı Hatası: " + hata;
                    lblDbStatus.ForeColor = Color.FromArgb(200, 30, 30);
                    MessageBox.Show(
                        "MySQL veritabanına bağlanılamadı!\nLütfen XAMPP MySQL servisinin çalıştığından emin olun.\n\nHata: " + hata,
                        "Veritabanı Uyarısı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                // 2. Varsayılan ComboBox ve Tarih ayarları
                if (cmbAracMarka.Items.Count > 0) cmbAracMarka.SelectedIndex = 0;
                if (cmbAracYakit.Items.Count > 0) cmbAracYakit.SelectedIndex = 0;
                if (cmbServisDurum.Items.Count > 0) cmbServisDurum.SelectedIndex = 0;
                if (cmbServisFiltreDurum.Items.Count > 0) cmbServisFiltreDurum.SelectedIndex = 0;

                nudAracYil.Maximum = DateTime.Now.Year + 1;
                nudAracYil.Value = Math.Min(2020, nudAracYil.Maximum);

                dtpServisGiris.Value = DateTime.Now;
                dtpServisCikis.Value = DateTime.Now;

                // 3. Verileri yükleme
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arayüz yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Genel Veri Yükleme ve İstatistikler

        public void VerileriYukle()
        {
            MusterileriYukle();
            AraclariYukle();
            ServisleriYukle();
            IstatistikleriGuncelle();
        }

        private void MusterileriYukle()
        {
            try
            {
                // DataGridView listesini doldur
                dgvMusteriler.DataSource = _musteriService.DataTableGetir();

                // Araç kayıt ComboBox'ını güncelle
                var musteriler = _musteriService.TumunuGetir();
                cmbAracMusteri.DataSource = null;
                cmbAracMusteri.DisplayMember = "AdSoyad";
                cmbAracMusteri.ValueMember = "Id";
                cmbAracMusteri.DataSource = musteriler;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri listesi alınırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AraclariYukle()
        {
            try
            {
                // DataGridView listesini doldur
                dgvAraclar.DataSource = _aracService.DataTableGetir();

                // Servis Kayıt sekmesindeki Araç ComboBox'ını güncelle
                var araclar = _aracService.TumunuGetir();
                cmbServisArac.DataSource = null;
                cmbServisArac.DisplayMember = "AracBilgisi";
                cmbServisArac.ValueMember = "Id";
                cmbServisArac.DataSource = araclar;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç listesi alınırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ServisleriYukle()
        {
            try
            {
                var dt = _servisService.DataTableGetir();
                dgvServisler.DataSource = dt;
                dgvSonServisler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Servis kayıtları alınırken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IstatistikleriGuncelle()
        {
            try
            {
                _servisService.IstatistikleriGetir(out int musteriSayisi, out int aracSayisi, out int aktifServis, out decimal toplamCiro);

                lblStatMusteriVal.Text = musteriSayisi.ToString("N0");
                lblStatAracVal.Text = aracSayisi.ToString("N0");
                lblStatAktifVal.Text = aktifServis.ToString("N0");
                lblStatCiroVal.Text = toplamCiro.ToString("C2");
            }
            catch
            {
                // İstatistik hatası sessizce geçer.
            }
        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            IstatistikleriGuncelle();
        }

        private void btnGenelYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
            MessageBox.Show("Tüm veriler ve istatistikler güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDbTest_Click(object sender, EventArgs e)
        {
            if (DbBaglanti.BaglantiTestEt(out string hata))
            {
                lblDbStatus.Text = "✔ MySQL Veritabanı Bağlantısı Başarılı (localhost:3306 - arac_servis_db)";
                lblDbStatus.ForeColor = Color.FromArgb(16, 120, 80);
                MessageBox.Show("MySQL veritabanı bağlantısı başarılı!\nSunucu: localhost:3306\nVeritabanı: arac_servis_db", "Bağlantı Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblDbStatus.Text = "❌ MySQL Bağlantı Hatası: " + hata;
                lblDbStatus.ForeColor = Color.FromArgb(200, 30, 30);
                MessageBox.Show("MySQL bağlantı hatası:\n" + hata, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Müşteri İşlemleri (UI ➔ Service ➔ Repository)

        private void btnMusteriYeni_Click(object sender, EventArgs e)
        {
            MusteriFormunuTemizle();
        }

        private void MusteriFormunuTemizle()
        {
            txtMusteriId.Clear();
            txtMusteriAd.Clear();
            txtMusteriSoyad.Clear();
            txtMusteriTelefon.Clear();
            txtMusteriEmail.Clear();
            txtMusteriAdres.Clear();
            txtMusteriAd.Focus();
        }

        private void btnMusteriKaydet_Click(object sender, EventArgs e)
        {
            // 1. Form kutularından verileri toplayıp Model nesnesine dolduruyoruz
            var musteri = new Musteri
            {
                Ad = txtMusteriAd.Text.Trim(),
                Soyad = txtMusteriSoyad.Text.Trim(),
                Telefon = txtMusteriTelefon.Text.Trim(),
                Email = txtMusteriEmail.Text.Trim(),
                Adres = txtMusteriAdres.Text.Trim()
            };

            // 2. Modeli kaydetmesi için doğrudan Servis katmanına teslim ediyoruz
            IslemSonucu sonuc = _musteriService.Kaydet(musteri);

            // 3. Sonucu kullanıcıya gösteriyoruz
            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MusteriFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Doğrulama / Kayıt Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriId.Text) || !int.TryParse(txtMusteriId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden güncellenecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var musteri = new Musteri
            {
                Id = id,
                Ad = txtMusteriAd.Text.Trim(),
                Soyad = txtMusteriSoyad.Text.Trim(),
                Telefon = txtMusteriTelefon.Text.Trim(),
                Email = txtMusteriEmail.Text.Trim(),
                Adres = txtMusteriAdres.Text.Trim()
            };

            IslemSonucu sonuc = _musteriService.Guncelle(musteri);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MusteriFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Güncelleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriId.Text) || !int.TryParse(txtMusteriId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden silinecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialog = MessageBox.Show(
                $"'{txtMusteriAd.Text} {txtMusteriSoyad.Text}' adlı müşteriyi silmek istediğinize emin misiniz?\n\n⚠️ Bu müşteriye ait tüm araçlar ve servis kayıtları da kalıcı olarak silinecektir!",
                "Müşteri Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                IslemSonucu sonuc = _musteriService.Sil(id);
                if (sonuc.Basarili)
                {
                    MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MusteriFormunuTemizle();
                    VerileriYukle();
                }
                else
                {
                    MessageBox.Show(sonuc.Mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMusteriler.Rows[e.RowIndex];
            txtMusteriId.Text = row.Cells["Müşteri No"].Value?.ToString();
            txtMusteriAd.Text = row.Cells["Ad"].Value?.ToString();
            txtMusteriSoyad.Text = row.Cells["Soyad"].Value?.ToString();
            txtMusteriTelefon.Text = row.Cells["Telefon"].Value?.ToString();
            txtMusteriEmail.Text = row.Cells["E-Posta"].Value?.ToString();
            txtMusteriAdres.Text = row.Cells["Adres"].Value?.ToString();
        }

        private void txtMusteriArama_TextChanged(object sender, EventArgs e)
        {
            string arama = txtMusteriArama.Text.Trim();
            if (string.IsNullOrWhiteSpace(arama))
            {
                MusterileriYukle();
                return;
            }

            var sonuclar = _musteriService.Ara(arama);
            // DataTable şeklinde gösterebilmek için filtre veya liste bağlama
            var dt = new DataTable();
            dt.Columns.Add("Müşteri No", typeof(int));
            dt.Columns.Add("Ad", typeof(string));
            dt.Columns.Add("Soyad", typeof(string));
            dt.Columns.Add("Telefon", typeof(string));
            dt.Columns.Add("E-Posta", typeof(string));
            dt.Columns.Add("Adres", typeof(string));
            dt.Columns.Add("Kayıt Tarihi", typeof(DateTime));

            foreach (var m in sonuclar)
            {
                dt.Rows.Add(m.Id, m.Ad, m.Soyad, m.Telefon, m.Email, m.Adres, m.KayitTarihi);
            }
            dgvMusteriler.DataSource = dt;
        }

        private void btnMusteriYenile_Click(object sender, EventArgs e)
        {
            txtMusteriArama.Clear();
            MusterileriYukle();
        }

        #endregion

        #region Araç İşlemleri (UI ➔ Service ➔ Repository)

        private void btnAracYeni_Click(object sender, EventArgs e)
        {
            AracFormunuTemizle();
        }

        private void AracFormunuTemizle()
        {
            txtAracId.Clear();
            if (cmbAracMusteri.Items.Count > 0) cmbAracMusteri.SelectedIndex = 0;
            txtAracPlaka.Clear();
            if (cmbAracMarka.Items.Count > 0) cmbAracMarka.SelectedIndex = 0;
            txtAracModel.Clear();
            nudAracYil.Value = Math.Min(2020, nudAracYil.Maximum);
            if (cmbAracYakit.Items.Count > 0) cmbAracYakit.SelectedIndex = 0;
            nudAracKm.Value = 0;
            txtAracSasi.Clear();
            txtAracPlaka.Focus();
        }

        private void btnAracKaydet_Click(object sender, EventArgs e)
        {
            if (cmbAracMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen araca ait bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var arac = new Arac
            {
                MusteriId = Convert.ToInt32(cmbAracMusteri.SelectedValue),
                Plaka = txtAracPlaka.Text.Trim().ToUpper(),
                Marka = cmbAracMarka.Text.Trim(),
                Model = txtAracModel.Text.Trim(),
                Yil = Convert.ToInt32(nudAracYil.Value),
                YakitTuru = cmbAracYakit.SelectedItem?.ToString() ?? "Benzin",
                Kilometre = Convert.ToInt32(nudAracKm.Value),
                SasiNo = txtAracSasi.Text.Trim().ToUpper()
            };

            IslemSonucu sonuc = _aracService.Kaydet(arac);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AracFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Doğrulama / Kayıt Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAracGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAracId.Text) || !int.TryParse(txtAracId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden güncellenecek aracı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbAracMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var arac = new Arac
            {
                Id = id,
                MusteriId = Convert.ToInt32(cmbAracMusteri.SelectedValue),
                Plaka = txtAracPlaka.Text.Trim().ToUpper(),
                Marka = cmbAracMarka.Text.Trim(),
                Model = txtAracModel.Text.Trim(),
                Yil = Convert.ToInt32(nudAracYil.Value),
                YakitTuru = cmbAracYakit.SelectedItem?.ToString() ?? "Benzin",
                Kilometre = Convert.ToInt32(nudAracKm.Value),
                SasiNo = txtAracSasi.Text.Trim().ToUpper()
            };

            IslemSonucu sonuc = _aracService.Guncelle(arac);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AracFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Güncelleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAracSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAracId.Text) || !int.TryParse(txtAracId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden silinecek aracı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialog = MessageBox.Show(
                $"'{txtAracPlaka.Text}' plakalı aracı silmek istediğinize emin misiniz?\n\n⚠️ Araca ait tüm servis kayıtları da silinecektir!",
                "Araç Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                IslemSonucu sonuc = _aracService.Sil(id);
                if (sonuc.Basarili)
                {
                    MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    AracFormunuTemizle();
                    VerileriYukle();
                }
                else
                {
                    MessageBox.Show(sonuc.Mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvAraclar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAraclar.Rows[e.RowIndex];
            if (int.TryParse(row.Cells["Araç No"].Value?.ToString(), out int id))
            {
                var arac = _aracService.GetirById(id);
                if (arac != null)
                {
                    txtAracId.Text = arac.Id.ToString();
                    cmbAracMusteri.SelectedValue = arac.MusteriId;
                    txtAracPlaka.Text = arac.Plaka;
                    cmbAracMarka.Text = arac.Marka;
                    txtAracModel.Text = arac.Model;
                    nudAracYil.Value = Math.Max(nudAracYil.Minimum, Math.Min(nudAracYil.Maximum, arac.Yil));
                    cmbAracYakit.SelectedItem = arac.YakitTuru;
                    nudAracKm.Value = Math.Max(0, arac.Kilometre);
                    txtAracSasi.Text = arac.SasiNo;
                }
            }
        }

        private void txtAracArama_TextChanged(object sender, EventArgs e)
        {
            string arama = txtAracArama.Text.Trim();
            if (string.IsNullOrWhiteSpace(arama))
            {
                AraclariYukle();
                return;
            }

            var sonuclar = _aracService.Ara(arama);
            var dt = new DataTable();
            dt.Columns.Add("Araç No", typeof(int));
            dt.Columns.Add("Plaka", typeof(string));
            dt.Columns.Add("Marka", typeof(string));
            dt.Columns.Add("Model", typeof(string));
            dt.Columns.Add("Yıl", typeof(int));
            dt.Columns.Add("Yakıt Türü", typeof(string));
            dt.Columns.Add("Kilometre", typeof(int));
            dt.Columns.Add("Müşteri", typeof(string));
            dt.Columns.Add("İletişim", typeof(string));

            foreach (var a in sonuclar)
            {
                dt.Rows.Add(a.Id, a.Plaka, a.Marka, a.Model, a.Yil, a.YakitTuru, a.Kilometre, a.MusteriAdSoyad, a.MusteriTelefon);
            }
            dgvAraclar.DataSource = dt;
        }

        private void btnAracYenile_Click(object sender, EventArgs e)
        {
            txtAracArama.Clear();
            AraclariYukle();
        }

        #endregion

        #region Servis Kayıt İşlemleri (UI ➔ Service ➔ Repository)

        private void btnServisYeni_Click(object sender, EventArgs e)
        {
            ServisFormunuTemizle();
        }

        private void ServisFormunuTemizle()
        {
            txtServisId.Clear();
            if (cmbServisArac.Items.Count > 0) cmbServisArac.SelectedIndex = 0;
            dtpServisGiris.Value = DateTime.Now;
            dtpServisCikis.Value = DateTime.Now;
            chkServisCikisVar.Checked = false;
            dtpServisCikis.Enabled = false;
            if (cmbServisDurum.Items.Count > 0) cmbServisDurum.SelectedIndex = 0;
            txtServisSikayet.Clear();
            txtServisYapilan.Clear();
            nudServisIscilik.Value = 0;
            nudServisMalzeme.Value = 0;
            ToplamTutarGuncelle();
            txtServisSikayet.Focus();
        }

        private void chkServisCikisVar_CheckedChanged(object sender, EventArgs e)
        {
            dtpServisCikis.Enabled = chkServisCikisVar.Checked;
        }

        private void nudServisUcret_ValueChanged(object sender, EventArgs e)
        {
            ToplamTutarGuncelle();
        }

        private void ToplamTutarGuncelle()
        {
            decimal toplam = nudServisIscilik.Value + nudServisMalzeme.Value;
            lblServisToplamTutar.Text = $"Toplam Tutar: {toplam:C2}";
        }

        private void btnServisKaydet_Click(object sender, EventArgs e)
        {
            if (cmbServisArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen servis uygulanacak aracı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var servis = new ServisKaydi
            {
                AracId = Convert.ToInt32(cmbServisArac.SelectedValue),
                GirisTarihi = dtpServisGiris.Value,
                CikisTarihi = chkServisCikisVar.Checked ? (DateTime?)dtpServisCikis.Value : null,
                Durum = cmbServisDurum.SelectedItem?.ToString() ?? "Kabul Edildi",
                Sikayet = txtServisSikayet.Text.Trim(),
                YapilanIslemler = txtServisYapilan.Text.Trim(),
                IscilikUcreti = nudServisIscilik.Value,
                MalzemeUcreti = nudServisMalzeme.Value
            };

            IslemSonucu sonuc = _servisService.Kaydet(servis);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ServisFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Doğrulama / Kayıt Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnServisGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServisId.Text) || !int.TryParse(txtServisId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden güncellenecek servis kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbServisArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var servis = new ServisKaydi
            {
                Id = id,
                AracId = Convert.ToInt32(cmbServisArac.SelectedValue),
                GirisTarihi = dtpServisGiris.Value,
                CikisTarihi = chkServisCikisVar.Checked ? (DateTime?)dtpServisCikis.Value : null,
                Durum = cmbServisDurum.SelectedItem?.ToString() ?? "Kabul Edildi",
                Sikayet = txtServisSikayet.Text.Trim(),
                YapilanIslemler = txtServisYapilan.Text.Trim(),
                IscilikUcreti = nudServisIscilik.Value,
                MalzemeUcreti = nudServisMalzeme.Value
            };

            IslemSonucu sonuc = _servisService.Guncelle(servis);

            if (sonuc.Basarili)
            {
                MessageBox.Show(sonuc.Mesaj, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ServisFormunuTemizle();
                VerileriYukle();
            }
            else
            {
                MessageBox.Show(sonuc.Mesaj, "Güncelleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnServisSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServisId.Text) || !int.TryParse(txtServisId.Text, out int id))
            {
                MessageBox.Show("Lütfen listeden silinecek servis kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialog = MessageBox.Show(
                $"#{id} numaralı servis kaydını silmek istediğinize emin misiniz?",
                "Servis Kaydı Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                IslemSonucu sonuc = _servisService.Sil(id);
                if (sonuc.Basarili)
                {
                    MessageBox.Show(sonuc.Mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ServisFormunuTemizle();
                    VerileriYukle();
                }
                else
                {
                    MessageBox.Show(sonuc.Mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvServisler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvServisler.Rows[e.RowIndex];
            if (int.TryParse(row.Cells["Kayıt No"].Value?.ToString(), out int id))
            {
                var servis = _servisService.GetirById(id);
                if (servis != null)
                {
                    txtServisId.Text = servis.Id.ToString();
                    cmbServisArac.SelectedValue = servis.AracId;
                    dtpServisGiris.Value = servis.GirisTarihi;

                    if (servis.CikisTarihi.HasValue)
                    {
                        chkServisCikisVar.Checked = true;
                        dtpServisCikis.Enabled = true;
                        dtpServisCikis.Value = servis.CikisTarihi.Value;
                    }
                    else
                    {
                        chkServisCikisVar.Checked = false;
                        dtpServisCikis.Enabled = false;
                    }

                    cmbServisDurum.SelectedItem = servis.Durum;
                    txtServisSikayet.Text = servis.Sikayet;
                    txtServisYapilan.Text = servis.YapilanIslemler;
                    nudServisIscilik.Value = Math.Max(0, servis.IscilikUcreti);
                    nudServisMalzeme.Value = Math.Max(0, servis.MalzemeUcreti);
                    ToplamTutarGuncelle();
                }
            }
        }

        private void txtServisArama_TextChanged(object sender, EventArgs e)
        {
            ServisAramaVeFiltrele();
        }

        private void cmbServisFiltreDurum_SelectedIndexChanged(object sender, EventArgs e)
        {
            ServisAramaVeFiltrele();
        }

        private void ServisAramaVeFiltrele()
        {
            string arama = txtServisArama.Text.Trim();
            string durumFiltre = cmbServisFiltreDurum.SelectedItem?.ToString() ?? "Tüm Durumlar";

            var sonuclar = _servisService.Ara(arama);

            if (durumFiltre != "Tüm Durumlar")
            {
                sonuclar = sonuclar.FindAll(s => s.Durum.Equals(durumFiltre, StringComparison.OrdinalIgnoreCase));
            }

            var dt = new DataTable();
            dt.Columns.Add("Kayıt No", typeof(int));
            dt.Columns.Add("Plaka", typeof(string));
            dt.Columns.Add("Araç", typeof(string));
            dt.Columns.Add("Müşteri", typeof(string));
            dt.Columns.Add("Telefon", typeof(string));
            dt.Columns.Add("Giriş Tarihi", typeof(DateTime));
            dt.Columns.Add("Çıkış Tarihi", typeof(object));
            dt.Columns.Add("Durum", typeof(string));
            dt.Columns.Add("Şikayet", typeof(string));
            dt.Columns.Add("Yapılan İşlemler", typeof(string));
            dt.Columns.Add("İşçilik (TL)", typeof(decimal));
            dt.Columns.Add("Malzeme (TL)", typeof(decimal));
            dt.Columns.Add("Toplam Tutar (TL)", typeof(decimal));

            foreach (var s in sonuclar)
            {
                dt.Rows.Add(
                    s.Id,
                    s.Plaka,
                    s.MarkaModel,
                    s.MusteriAdSoyad,
                    s.MusteriTelefon,
                    s.GirisTarihi,
                    s.CikisTarihi.HasValue ? (object)s.CikisTarihi.Value : DBNull.Value,
                    s.Durum,
                    s.Sikayet,
                    s.YapilanIslemler,
                    s.IscilikUcreti,
                    s.MalzemeUcreti,
                    s.ToplamTutar);
            }
            dgvServisler.DataSource = dt;
        }

        private void btnServisYenile_Click(object sender, EventArgs e)
        {
            txtServisArama.Clear();
            if (cmbServisFiltreDurum.Items.Count > 0) cmbServisFiltreDurum.SelectedIndex = 0;
            ServisleriYukle();
        }

        #endregion
    }
}
