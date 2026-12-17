using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BirlikteVariz
{
    public partial class FrmKuruluslar : Form
    {
        public FrmKuruluslar()
        {
            InitializeComponent();
        }

        private void lblBaslik_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void KategorileriGetir()
        {
            SqlBaglanti bgl = new SqlBaglanti();

            using (SqlConnection baglan = bgl.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand(
                    "KategoriListele", baglan);

                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = dt;
                cmbKategori.SelectedIndex = -1;
            }
        }
        private void KurulusListele()
        {
            SqlBaglanti bgl = new SqlBaglanti();

            using (SqlConnection baglan = bgl.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand(
                    "KurulusListele", baglan);

                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKuruluslar.DataSource = dt;
                dgvKuruluslar.Columns["KurulusID"].HeaderText = "ID";
                dgvKuruluslar.Columns["KurulusAdi"].HeaderText = "Kuruluş Adı";
                dgvKuruluslar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvKuruluslar.Columns["Sehir"].HeaderText = "Şehir";
                dgvKuruluslar.Columns["Telefon"].HeaderText = "Telefon";
                dgvKuruluslar.Columns["Adres"].HeaderText = "Adres";
                dgvKuruluslar.Columns["WebSitesi"].HeaderText = "Web Sitesi";
                dgvKuruluslar.Columns["KategoriID"].HeaderText = "Kategori ID";

                dgvKuruluslar.Columns["KurulusID"].Visible = false;
                dgvKuruluslar.Columns["KategoriID"].Visible = false;
                dgvKuruluslar.Columns["Aciklama"].Visible = false;

                dgvKuruluslar.Columns["KurulusAdi"].FillWeight = 180;
                dgvKuruluslar.Columns["Sehir"].FillWeight = 65;
                dgvKuruluslar.Columns["Telefon"].FillWeight = 100;
                dgvKuruluslar.Columns["Adres"].FillWeight = 150;
                dgvKuruluslar.Columns["WebSitesi"].FillWeight = 100;
                dgvKuruluslar.Columns["KurulusID"].HeaderText = "ID";
                dgvKuruluslar.Columns["KurulusAdi"].HeaderText = "Kuruluş Adı";
                dgvKuruluslar.Columns["Sehir"].HeaderText = "Şehir";
                dgvKuruluslar.Columns["Telefon"].HeaderText = "Telefon";
                dgvKuruluslar.Columns["Adres"].HeaderText = "Adres";
                dgvKuruluslar.Columns["WebSitesi"].HeaderText = "Web Sitesi";
                dgvKuruluslar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvKuruluslar.Columns["KategoriID"].HeaderText = "Kategori ID";

                dgvKuruluslar.Columns["KurulusID"].FillWeight = 30;
                dgvKuruluslar.Columns["KategoriID"].Visible = false;
                dgvKuruluslar.ClearSelection();
            }
        }
        private void FrmKuruluslar_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
            KurulusListele();
        }

        private void btnKurulusEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKurulusAdi.Text) ||
    string.IsNullOrWhiteSpace(txtSehir.Text) ||
    string.IsNullOrWhiteSpace(txtAciklama.Text) ||
    cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz.");
                return;
            }

            try
            {
                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        "KurulusEkle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue(
                        "@KurulusAdi", txtKurulusAdi.Text);

                    komut.Parameters.AddWithValue(
                        "@Sehir", txtSehir.Text);

                    komut.Parameters.AddWithValue(
                        "@Telefon", string.IsNullOrWhiteSpace(txtTelefon.Text)
                        ? (object)DBNull.Value : txtTelefon.Text);

                    komut.Parameters.AddWithValue(
                        "@Adres", string.IsNullOrWhiteSpace(txtAdres.Text)
                        ? (object)DBNull.Value : txtAdres.Text);

                    komut.Parameters.AddWithValue(
                        "@WebSitesi", string.IsNullOrWhiteSpace(txtWebSitesi.Text)
                        ? (object)DBNull.Value : txtWebSitesi.Text);

                    komut.Parameters.AddWithValue(
                        "@Aciklama", txtAciklama.Text);

                    komut.Parameters.AddWithValue(
                        "@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Destek kuruluşu başarıyla eklendi.");

                KurulusListele();

                txtKurulusAdi.Clear();
                txtSehir.Clear();
                txtTelefon.Clear();
                txtAdres.Clear();
                txtWebSitesi.Clear();
                txtAciklama.Clear();
                cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvKuruluslar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKuruluslar.Rows[e.RowIndex];

                txtKurulusAdi.Text = satir.Cells["KurulusAdi"].Value.ToString();
                txtSehir.Text = satir.Cells["Sehir"].Value.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
                txtAdres.Text = satir.Cells["Adres"].Value.ToString();
                txtWebSitesi.Text = satir.Cells["WebSitesi"].Value.ToString();
                txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();

                cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            }
        }

        private void btnKurulusGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKuruluslar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek kuruluşu seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKurulusAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSehir.Text) ||
                string.IsNullOrWhiteSpace(txtAciklama.Text) ||
                cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz.");
                return;
            }

            try
            {
                int kurulusID = Convert.ToInt32(
                    dgvKuruluslar.SelectedRows[0].Cells["KurulusID"].Value);

                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        "KurulusGuncelle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KurulusID", kurulusID);

                    komut.Parameters.AddWithValue(
                        "@KurulusAdi", txtKurulusAdi.Text);

                    komut.Parameters.AddWithValue(
                        "@Sehir", txtSehir.Text);

                    komut.Parameters.AddWithValue(
                        "@Telefon", string.IsNullOrWhiteSpace(txtTelefon.Text)
                        ? (object)DBNull.Value : txtTelefon.Text);

                    komut.Parameters.AddWithValue(
                        "@Adres", string.IsNullOrWhiteSpace(txtAdres.Text)
                        ? (object)DBNull.Value : txtAdres.Text);

                    komut.Parameters.AddWithValue(
                        "@WebSitesi", string.IsNullOrWhiteSpace(txtWebSitesi.Text)
                        ? (object)DBNull.Value : txtWebSitesi.Text);

                    komut.Parameters.AddWithValue(
                        "@Aciklama", txtAciklama.Text);

                    komut.Parameters.AddWithValue(
                        "@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Destek kuruluşu başarıyla güncellendi.");

                KurulusListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnKurulusSil_Click(object sender, EventArgs e)
        {
            if (dgvKuruluslar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek kuruluşu seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçilen destek kuruluşunu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int kurulusID = Convert.ToInt32(
                    dgvKuruluslar.SelectedRows[0].Cells["KurulusID"].Value);

                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        "KurulusSil", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@KurulusID", kurulusID);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Destek kuruluşu başarıyla silindi.");

                KurulusListele();

                txtKurulusAdi.Clear();
                txtSehir.Clear();
                txtTelefon.Clear();
                txtAdres.Clear();
                txtWebSitesi.Clear();
                txtAciklama.Clear();
                cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
