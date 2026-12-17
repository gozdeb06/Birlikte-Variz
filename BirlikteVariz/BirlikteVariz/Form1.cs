using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BirlikteVariz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnbaglantitest_Click(object sender, EventArgs e)
        {
            try
            {
                SqlBaglanti sql = new SqlBaglanti();

                using (var baglan = sql.Baglanti())
                {
                    baglan.Open();
                    MessageBox.Show("SQL bağlantısı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private void btnKategoriListele_Click(object sender, EventArgs e)
        {
            
                KategoriListele();
            }
            private void KategoriListele()
        {
            SqlBaglanti sql = new SqlBaglanti();

            using (var baglan = sql.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand("KategoriListele", baglan);

                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvKategoriler.DataSource = dt;
                dgvKategoriler.Columns["KategoriID"].HeaderText = "ID";
                dgvKategoriler.Columns["KategoriAdi"].HeaderText = "Kategori Adı";
                dgvKategoriler.Columns["Aciklama"].HeaderText = "Açıklama";

                dgvKategoriler.Columns["KategoriID"].FillWeight = 10;
                dgvKategoriler.Columns["KategoriAdi"].FillWeight = 30;
                dgvKategoriler.Columns["Aciklama"].FillWeight = 60;

                dgvKategoriler.ClearSelection();
            }
        }
        

        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını giriniz.");
                return;
            }

            try
            {
                SqlBaglanti sql = new SqlBaglanti();

                using (var baglan = sql.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand("KategoriEkle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);

                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kategori başarıyla eklendi!");
                    KategoriListele();

                    txtKategoriAdi.Clear();
                    txtAciklama.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtKategoriAdi.Text = dgvKategoriler.Rows[e.RowIndex]
                    .Cells["KategoriAdi"].Value.ToString();

                txtAciklama.Text = dgvKategoriler.Rows[e.RowIndex]
                    .Cells["Aciklama"].Value.ToString();
            }
        }

        private void btnKategoriGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını giriniz.");
                return;
            }

            try
            {
                SqlBaglanti sql = new SqlBaglanti();

                using (var baglan = sql.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand("KategoriGuncelle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KategoriID",
                        Convert.ToInt32(dgvKategoriler.SelectedRows[0]
                        .Cells["KategoriID"].Value));

                    komut.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);

                    komut.ExecuteNonQuery();

                    MessageBox.Show("Kategori başarıyla güncellendi!");
                    KategoriListele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKategoriSil_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kategori seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili kategoriyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    SqlBaglanti sql = new SqlBaglanti();

                    using (var baglan = sql.Baglanti())
                    {
                        baglan.Open();

                        SqlCommand komut = new SqlCommand("KategoriSil", baglan);

                        komut.CommandType = CommandType.StoredProcedure;

                        komut.Parameters.AddWithValue("@KategoriID",
                            Convert.ToInt32(dgvKategoriler.SelectedRows[0]
                            .Cells["KategoriID"].Value));

                        komut.ExecuteNonQuery();

                        MessageBox.Show("Kategori başarıyla silindi!");
                        KategoriListele();

                        txtKategoriAdi.Clear();
                        txtAciklama.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KategoriListele();
        }

        private void dgvKategoriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
