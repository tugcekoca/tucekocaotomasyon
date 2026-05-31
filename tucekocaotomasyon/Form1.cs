using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tucekocaotomasyon
{
    public partial class Form1 : Form
    {
        MusteriDbContext db = new MusteriDbContext();

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = db.Musteriler.ToList();

                dataGridView1.Columns["Musteri_Id"].HeaderText = "Müşteri ID";
                dataGridView1.Columns["Musteri_Ad"].HeaderText = "Müşteri Adı";
                dataGridView1.Columns["Musteri_Soyad"].HeaderText = "Müşteri Soyadı";
                dataGridView1.Columns["Musteri_Telefon"].HeaderText = "Telefon";
                dataGridView1.Columns["Musteri_Eposta"].HeaderText = "E-Posta";
                dataGridView1.Columns["Musteri_Tc"].HeaderText = "TC Kimlik No";

                dataGridView1.Columns["Musteri_Id"].Visible = false;
                dataGridView1.Columns["Rezervasyonlar"].Visible = false;

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.Ivory;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.BurlyWood;

            dataGridView1.EnableHeadersVisualStyles = false;
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                Musteri yeniMusteri = new Musteri()
                {
                    Musteri_Ad = txtMusteriAd.Text,
                    Musteri_Soyad = txtMusteriSoyad.Text,
                    Musteri_Telefon = txtMusteriTelefon.Text,
                    Musteri_Eposta = txtMusteriEposta.Text,
                    Musteri_Tc = txtMusteriTc.Text
                };

                db.Musteriler.Add(yeniMusteri);
                db.SaveChanges();

                MessageBox.Show("Yeni Müşteri Eklendi");
                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_guncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Musteri_Id"].Value);
                    Musteri musteri = db.Musteriler.Find(selectedId);

                    if (musteri != null)
                    {
                        musteri.Musteri_Ad = txtMusteriAd.Text;
                        musteri.Musteri_Soyad = txtMusteriSoyad.Text;
                        musteri.Musteri_Telefon = txtMusteriTelefon.Text;
                        musteri.Musteri_Eposta = txtMusteriEposta.Text;
                        musteri.Musteri_Tc = txtMusteriTc.Text;

                        db.SaveChanges();

                        MessageBox.Show("Müşteri Güncellendi");
                        btn_listele.PerformClick();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                    "Silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (sonuc == DialogResult.Yes)
                {
                    if (dataGridView1.CurrentRow != null)
                    {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Musteri_Id"].Value);
                        Musteri musteri = db.Musteriler.Find(selectedId);

                        if (musteri != null)
                        {
                            db.Musteriler.Remove(musteri);
                            db.SaveChanges();

                            MessageBox.Show("Müşteri Silindi!");
                            btn_listele.PerformClick();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata = " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMusteriAd.Text = dataGridView1.Rows[e.RowIndex].Cells["Musteri_Ad"].Value.ToString();
                txtMusteriSoyad.Text = dataGridView1.Rows[e.RowIndex].Cells["Musteri_Soyad"].Value.ToString();
                txtMusteriTelefon.Text = dataGridView1.Rows[e.RowIndex].Cells["Musteri_Telefon"].Value.ToString();
                txtMusteriEposta.Text = dataGridView1.Rows[e.RowIndex].Cells["Musteri_Eposta"].Value.ToString();
                txtMusteriTc.Text = dataGridView1.Rows[e.RowIndex].Cells["Musteri_Tc"].Value.ToString();
            }
        }

        private void btn_form_cp_Click(object sender, EventArgs e)
        {
            FormMusteriProducts form2_cp = new FormMusteriProducts();
            this.Hide();
            form2_cp.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtMusteriEposta_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.BackgroundColor = Color.Ivory;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.BurlyWood;
        }
    }
}