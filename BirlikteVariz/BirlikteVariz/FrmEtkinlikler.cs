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
    public partial class FrmEtkinlikler : Form
    {
        public FrmEtkinlikler()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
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
        private void EtkinlikListele()
        {
            SqlBaglanti bgl = new SqlBaglanti();

            using (SqlConnection baglan = bgl.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand(
                    "EtkinlikListele", baglan);

                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvEtkinlikler.DataSource = dt;
                dgvEtkinlikler.Columns["EtkinlikID"].HeaderText = "ID";
                dgvEtkinlikler.Columns["EtkinlikAdi"].HeaderText = "Etkinlik Adı";
                dgvEtkinlikler.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvEtkinlikler.Columns["EtkinlikTarihi"].HeaderText = "Etkinlik Tarihi";
                dgvEtkinlikler.Columns["Sehir"].HeaderText = "Şehir";
                dgvEtkinlikler.Columns["Konum"].HeaderText = "Konum";
                dgvEtkinlikler.Columns["Duzenleyen"].HeaderText = "Düzenleyen";
                dgvEtkinlikler.Columns["KatilimLinki"].HeaderText = "Katılım Linki";
                dgvEtkinlikler.Columns["KategoriID"].HeaderText = "Kategori ID";

                dgvEtkinlikler.Columns["EtkinlikTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                dgvEtkinlikler.Columns["EtkinlikID"].FillWeight = 35;
                dgvEtkinlikler.Columns["EtkinlikAdi"].FillWeight = 180;
                dgvEtkinlikler.Columns["Aciklama"].FillWeight = 140;
                dgvEtkinlikler.Columns["EtkinlikTarihi"].FillWeight = 130;
                dgvEtkinlikler.Columns["Sehir"].FillWeight = 70;
                dgvEtkinlikler.Columns["Konum"].FillWeight = 100;
                dgvEtkinlikler.Columns["Duzenleyen"].FillWeight = 120;
                dgvEtkinlikler.Columns["KatilimLinki"].FillWeight = 80;
                dgvEtkinlikler.Columns["KategoriID"].FillWeight = 55;
                dgvEtkinlikler.ClearSelection();
                dgvEtkinlikler.Columns["EtkinlikID"].Visible = false;
                dgvEtkinlikler.Columns["KategoriID"].Visible = false;
                dgvEtkinlikler.Columns["Aciklama"].Visible = false;
                dgvEtkinlikler.Columns["KatilimLinki"].Visible = false;
            }
        }
        private void FrmEtkinlikler_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
            EtkinlikListele();
        }

        private void btnEtkinlikEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEtkinlikAdi.Text) ||
    string.IsNullOrWhiteSpace(txtSehir.Text) ||
    string.IsNullOrWhiteSpace(txtDuzenleyen.Text) ||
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
                        "EtkinlikEkle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue(
                        "@EtkinlikAdi", txtEtkinlikAdi.Text);

                    komut.Parameters.AddWithValue(
                        "@EtkinlikTarihi", dtpEtkinlikTarihi.Value);

                    komut.Parameters.AddWithValue(
                        "@Sehir", txtSehir.Text);

                    komut.Parameters.AddWithValue(
                        "@Konum", string.IsNullOrWhiteSpace(txtKonum.Text)
                        ? (object)DBNull.Value : txtKonum.Text);

                    komut.Parameters.AddWithValue(
                        "@Duzenleyen", txtDuzenleyen.Text);

                    komut.Parameters.AddWithValue(
                        "@KatilimLinki", string.IsNullOrWhiteSpace(txtKatilimLinki.Text)
                        ? (object)DBNull.Value : txtKatilimLinki.Text);

                    komut.Parameters.AddWithValue(
                        "@Aciklama", txtAciklama.Text);

                    komut.Parameters.AddWithValue(
                        "@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Etkinlik başarıyla eklendi.");

                EtkinlikListele();

                txtEtkinlikAdi.Clear();
                txtSehir.Clear();
                txtKonum.Clear();
                txtDuzenleyen.Clear();
                txtKatilimLinki.Clear();
                txtAciklama.Clear();
                cmbKategori.SelectedIndex = -1;
                dtpEtkinlikTarihi.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvEtkinlikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvEtkinlikler.Rows[e.RowIndex];

                txtEtkinlikAdi.Text = satir.Cells["EtkinlikAdi"].Value.ToString();

                dtpEtkinlikTarihi.Value = Convert.ToDateTime(
                    satir.Cells["EtkinlikTarihi"].Value);

                txtSehir.Text = satir.Cells["Sehir"].Value.ToString();

                txtKonum.Text = satir.Cells["Konum"].Value.ToString();

                txtDuzenleyen.Text = satir.Cells["Duzenleyen"].Value.ToString();

                txtKatilimLinki.Text = satir.Cells["KatilimLinki"].Value.ToString();

                txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();

                cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            }
        }

        private void btnEtkinlikGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvEtkinlikler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellenecek etkinliği seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEtkinlikAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSehir.Text) ||
                string.IsNullOrWhiteSpace(txtDuzenleyen.Text) ||
                string.IsNullOrWhiteSpace(txtAciklama.Text) ||
                cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz.");
                return;
            }

            try
            {
                int etkinlikID = Convert.ToInt32(
                    dgvEtkinlikler.SelectedRows[0].Cells["EtkinlikID"].Value);

                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        "EtkinlikGuncelle", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@EtkinlikID", etkinlikID);

                    komut.Parameters.AddWithValue(
                        "@EtkinlikAdi", txtEtkinlikAdi.Text);

                    komut.Parameters.AddWithValue(
                        "@EtkinlikTarihi", dtpEtkinlikTarihi.Value);

                    komut.Parameters.AddWithValue(
                        "@Sehir", txtSehir.Text);

                    komut.Parameters.AddWithValue(
                        "@Konum", string.IsNullOrWhiteSpace(txtKonum.Text)
                        ? (object)DBNull.Value : txtKonum.Text);

                    komut.Parameters.AddWithValue(
                        "@Duzenleyen", txtDuzenleyen.Text);

                    komut.Parameters.AddWithValue(
                        "@KatilimLinki", string.IsNullOrWhiteSpace(txtKatilimLinki.Text)
                        ? (object)DBNull.Value : txtKatilimLinki.Text);

                    komut.Parameters.AddWithValue(
                        "@Aciklama", txtAciklama.Text);

                    komut.Parameters.AddWithValue(
                        "@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Etkinlik başarıyla güncellendi.");

                EtkinlikListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnEtkinlikSil_Click(object sender, EventArgs e)
        {
            if (dgvEtkinlikler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek etkinliği seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçilen etkinliği silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int etkinlikID = Convert.ToInt32(
                    dgvEtkinlikler.SelectedRows[0].Cells["EtkinlikID"].Value);

                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        "EtkinlikSil", baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@EtkinlikID", etkinlikID);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Etkinlik başarıyla silindi.");

                EtkinlikListele();

                txtEtkinlikAdi.Clear();
                txtSehir.Clear();
                txtKonum.Clear();
                txtDuzenleyen.Clear();
                txtKatilimLinki.Clear();
                txtAciklama.Clear();
                cmbKategori.SelectedIndex = -1;
                dtpEtkinlikTarihi.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
