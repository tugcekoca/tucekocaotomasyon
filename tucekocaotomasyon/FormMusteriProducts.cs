using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace tucekocaotomasyon
{
    public partial class FormMusteriProducts : Form
    {
        MusteriDbContext db = new MusteriDbContext();

        public FormMusteriProducts()
        {
            InitializeComponent();
        }

        private void FormMusteriProducts_Load(object sender, EventArgs e)
        {
          
            try
            {
                // MÜŞTERİLERİ COMBO_MUSTERI'YE YÜKLE
                combo_musteri.DisplayMember = "FullName";
                combo_musteri.ValueMember = "Musteri_Id";
                combo_musteri.DataSource = db.Musteriler
                    .OrderBy(m => m.Musteri_Ad)
                    .Select(m => new
                    {
                        m.Musteri_Id,
                        FullName = m.Musteri_Ad + " " + m.Musteri_Soyad
                    })
                    .ToList();

                // ODA TÜRLERİNİ COMBO_TUR'A YÜKLE
                combo_tur.DisplayMember = "Tur_Ad";
                combo_tur.ValueMember = "Tur_Id";
                combo_tur.DataSource = db.Turler
                    .OrderBy(t => t.Tur_Ad)
                    .ToList();

                // TOPLAM TUTAR VE DURUM ALANLARI SADECE OKUNABİLİR OLSUN
                txtToplamTutar.ReadOnly = true;
                txtDurum.ReadOnly = true;

                // FORM AÇILDIĞINDA HESAPLAMA YAP
                HesaplaVeDurumGoster();

                // SEÇİLİ MÜŞTERİNİN REZERVASYONLARINI GÖSTER
                RezervasyonComboboxDoldur();

                // DATAGRIDVIEW'E TÜM REZERVASYONLARI LİSTELE
                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hata = " + ex.Message +
                    "\nDetay = " + ex.InnerException?.Message +
                    "\nEn Detay = " + ex.InnerException?.InnerException?.Message
                );
            }
            dataGridView1.BackgroundColor = Color.Ivory;
            dataGridView1.GridColor = Color.BurlyWood;
            dataGridView1.BorderStyle = BorderStyle.None;
        }

        private int SeciliTurIdGetir()
        {
            if (combo_tur.SelectedValue is Tur secilenTur)
                return secilenTur.Tur_Id;

            return Convert.ToInt32(combo_tur.SelectedValue);
        }

        private int SeciliMusteriIdGetir()
        {
            if (combo_musteri.SelectedValue == null)
                return 0;

            if (combo_musteri.SelectedValue is int)
                return Convert.ToInt32(combo_musteri.SelectedValue);

            dynamic secilen = combo_musteri.SelectedValue;
            return secilen.Musteri_Id;
        }

        private void HesaplaVeDurumGoster()
        {
            if (combo_tur.SelectedValue == null)
                return;

            int turId = SeciliTurIdGetir();

            DateTime giris = dateTimePickerGiris.Value.Date;
            DateTime cikis = dateTimePickerCikis.Value.Date;

            int gunSayisi = (cikis - giris).Days;

            if (gunSayisi <= 0)
            {
                txtToplamTutar.Text = "0";
                txtDurum.Text = "Tarih hatalı";
                return;
            }

            Tur secilenTur = db.Turler.Find(turId);

            decimal toplamTutar = secilenTur.Tur_Gunlukucret * gunSayisi;
            txtToplamTutar.Text = toplamTutar.ToString();

            var uygunOda = db.Odalar
                .Where(o => o.Tur_Id == turId)
                .Where(o => !db.Rezervasyonlar.Any(r =>
                    r.Oda_Id == o.Oda_Id &&
                    r.RezervasyonDurumu != "İptal" &&
                    giris < r.Cikis_Tarihi &&
                    cikis > r.Giris_Tarihi))
                .FirstOrDefault();

            txtDurum.Text = uygunOda != null ? "Boş" : "Dolu";
        }

        private void RezervasyonComboboxDoldur()
        {
            if (combo_musteri.SelectedValue == null)
                return;

            int musteriId = SeciliMusteriIdGetir();

            combo_rezervasyon.DataSource = db.Rezervasyonlar
                .Include(r => r.Oda)
                .Include(r => r.Oda.Tur)
                .Where(r => r.Musteri_Id == musteriId)
                .OrderByDescending(r => r.Rezervasyon_Id)
                .Select(r => new
                {
                    r.Rezervasyon_Id,
                    RezervasyonBilgi =
                        "Oda: " + r.Oda.Oda_Numarasi +
                        " - Tür: " + r.Oda.Tur.Tur_Ad +
                        " - Giriş: " + r.Giris_Tarihi +
                        " - Çıkış: " + r.Cikis_Tarihi +
                        " - Tutar: " + r.Toplam_Tutar + " TL"
                })
                .ToList();

            combo_rezervasyon.DisplayMember = "RezervasyonBilgi";
            combo_rezervasyon.ValueMember = "Rezervasyon_Id";
        }

        private void combo_musteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            RezervasyonComboboxDoldur();
        }

        private void combo_tur_SelectedIndexChanged(object sender, EventArgs e)
        {
            HesaplaVeDurumGoster();
        }

        private void dateTimePickerGiris_ValueChanged(object sender, EventArgs e)
        {
            HesaplaVeDurumGoster();
        }

        private void dateTimePickerCikis_ValueChanged(object sender, EventArgs e)
        {
            HesaplaVeDurumGoster();
        }

        private void btn_rezervasyonEkle_Click(object sender, EventArgs e)
        {
            try
            {
                int musteriId = SeciliMusteriIdGetir();
                int turId = SeciliTurIdGetir();

                DateTime giris = dateTimePickerGiris.Value.Date;
                DateTime cikis = dateTimePickerCikis.Value.Date;

                if (cikis <= giris)
                {
                    MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
                    return;
                }

                var uygunOda = db.Odalar
                    .Where(o => o.Tur_Id == turId)
                    .Where(o => !db.Rezervasyonlar.Any(r =>
                        r.Oda_Id == o.Oda_Id &&
                        r.RezervasyonDurumu != "İptal" &&
                        giris < r.Cikis_Tarihi &&
                        cikis > r.Giris_Tarihi))
                    .FirstOrDefault();

                if (uygunOda == null)
                {
                    MessageBox.Show("Seçilen tarihlerde bu oda türünde boş oda yok.");
                    txtDurum.Text = "Dolu";
                    return;
                }

                Rezervasyon yeniRezervasyon = new Rezervasyon()
                {
                    Musteri_Id = musteriId,
                    Oda_Id = uygunOda.Oda_Id,
                    Giris_Tarihi = giris,
                    Cikis_Tarihi = cikis,
                    Toplam_Tutar = Convert.ToDecimal(txtToplamTutar.Text),
                    RezervasyonDurumu = "Onaylandı"
                };

                db.Rezervasyonlar.Add(yeniRezervasyon);
                db.SaveChanges();

                MessageBox.Show("Rezervasyon eklendi.");

                HesaplaVeDurumGoster();
                RezervasyonComboboxDoldur();
                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            var list = db.Rezervasyonlar
                .Include(r => r.Musteri)
                .Include(r => r.Oda.Tur)
                .Select(r => new
                {
                    r.Rezervasyon_Id,
                    MusteriAdi = r.Musteri.Musteri_Ad,
                    MusteriSoyadi = r.Musteri.Musteri_Soyad,
                    OdaNumarasi = r.Oda.Oda_Numarasi,
                    OdaTuru = r.Oda.Tur.Tur_Ad,
                    GirisTarihi = r.Giris_Tarihi,
                    CikisTarihi = r.Cikis_Tarihi,
                    ToplamTutar = r.Toplam_Tutar,
                    Durum = r.RezervasyonDurumu
                })
                .ToList();

            dataGridView1.DataSource = list;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ID sütununu gizle
            if (dataGridView1.Columns["Rezervasyon_Id"] != null)
                dataGridView1.Columns["Rezervasyon_Id"].Visible = false;

            // Tarih ve tutar formatları
            dataGridView1.Columns["GirisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dataGridView1.Columns["CikisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dataGridView1.Columns["ToplamTutar"].DefaultCellStyle.Format = "N0";

            // DataGridView görünüm ayarları
            dataGridView1.BackgroundColor = Color.Ivory;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.BurlyWood;

            // Normal satırlar
            dataGridView1.DefaultCellStyle.BackColor = Color.Ivory;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            // Alternatif satırlar
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Ivory;
            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            // Başlıklar
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.BurlyWood;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.EnableHeadersVisualStyles = false;

            // Seçili satır
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.SaddleBrown;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
        }
        private void btn_AnaForm_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void btn_form_musteri_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    DialogResult sonuc = MessageBox.Show(
                        "Seçili rezervasyonu silmek istediğinize emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (sonuc == DialogResult.Yes)
                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Rezervasyon_Id"].Value);

                        Rezervasyon silinecekKayit = db.Rezervasyonlar.Find(selectedId);

                        if (silinecekKayit != null)
                        {
                            db.Rezervasyonlar.Remove(silinecekKayit);
                            db.SaveChanges();

                            MessageBox.Show("Rezervasyon başarıyla silindi.");

                            btn_listele.PerformClick();
                            RezervasyonComboboxDoldur();
                            HesaplaVeDurumGoster();
                        }
                        else
                        {
                            MessageBox.Show("Kayıt bulunamadı.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için bir kayıt seçiniz.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }
        

        private void rd_1_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_1.Checked)
            {
                var sonuc = db.Rezervasyonlar
                    .Include(r => r.Musteri)
                    .Include(r => r.Oda.Tur)
                    .ToList()
                    .Select(r => new
                    {
                        MusteriAdSoyad = r.Musteri.Musteri_Ad + " " + r.Musteri.Musteri_Soyad,
                        OdaTuru = r.Oda.Tur.Tur_Ad,
                        KalinanGun = (r.Cikis_Tarihi - r.Giris_Tarihi).Days
                    })
                    .OrderByDescending(x => x.KalinanGun)
                    .FirstOrDefault();

                if (sonuc != null)
                {
                    lbl_1.Text = "En uzun kalan müşteri: " + sonuc.MusteriAdSoyad +
                                 " | Oda Türü: " + sonuc.OdaTuru +
                                 " | Gün: " + sonuc.KalinanGun;
                }
                else
                {
                    lbl_1.Text = "Kayıt bulunamadı.";
                }
            }
        }

        private void rd_2_CheckedChanged(object sender, EventArgs e)
        {
            if (rd_2.Checked)
            {
                var sonuc = db.Rezervasyonlar
                    .Include(r => r.Musteri)
                    .ToList()
                    .Select(r => new
                    {
                        MusteriAdSoyad = r.Musteri.Musteri_Ad + " " + r.Musteri.Musteri_Soyad,
                        ToplamTutar = r.Toplam_Tutar
                    })
                    .OrderByDescending(x => x.ToplamTutar)
                    .FirstOrDefault();

                if (sonuc != null)
                {
                    lbl_2.Text = "En çok ödeme yapan müşteri: " + sonuc.MusteriAdSoyad +
                                 " | Toplam Ödeme: " + sonuc.ToplamTutar + " TL";
                }
                else
                {
                    lbl_2.Text = "Kayıt bulunamadı.";
                }
            }
        }

        private void btn_form_musteri_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

       
    }
}