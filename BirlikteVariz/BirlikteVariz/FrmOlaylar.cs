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
    public partial class FrmOlaylar : Form
    {
        public FrmOlaylar()
        {
            InitializeComponent();
        }
        private void KategorileriGetir()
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

                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = dt;
                cmbKategori.SelectedIndex = -1;
            }
        }
        private void OlayListele()
        {
            SqlBaglanti sql = new SqlBaglanti();

            using (var baglan = sql.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand("OlayListele", baglan);
                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOlaylar.DataSource = dt;
                dgvOlaylar.Columns["OlayID"].HeaderText = "ID";
                dgvOlaylar.Columns["Baslik"].HeaderText = "Olay Başlığı";
                dgvOlaylar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvOlaylar.Columns["Sehir"].HeaderText = "Şehir";
                dgvOlaylar.Columns["OlayTarihi"].HeaderText = "Olay Tarihi";
                dgvOlaylar.Columns["KaynakLinki"].HeaderText = "Kaynak Linki";
                dgvOlaylar.Columns["KategoriID"].HeaderText = "Kategori ID";

                dgvOlaylar.Columns["OlayID"].FillWeight = 30;
                dgvOlaylar.Columns["Baslik"].FillWeight = 150;
                dgvOlaylar.Columns["Aciklama"].FillWeight = 180;
                dgvOlaylar.Columns["Sehir"].FillWeight = 70;
                dgvOlaylar.Columns["OlayTarihi"].FillWeight = 90;
                dgvOlaylar.Columns["KaynakLinki"].FillWeight = 110;
                dgvOlaylar.Columns["KategoriID"].FillWeight = 60;

                dgvOlaylar.Columns["OlayTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvOlaylar.ClearSelection();
            }
        }

        private void dtpOlayTarihi_Click(object sender, EventArgs e)
        {

        }

        private void FrmOlaylar_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
            OlayListele();
        }

        private void btnOlayEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text) ||
    string.IsNullOrWhiteSpace(txtSehir.Text) ||
    string.IsNullOrWhiteSpace(txtAciklama.Text) ||
    string.IsNullOrWhiteSpace(txtKaynakLinki.Text) ||
    cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            try
            {
                SqlBaglanti sql = new SqlBaglanti();

                using (var baglan = sql.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand("OlayEkle", baglan);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@Baslik", txtBaslik.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    komut.Parameters.AddWithValue("@Sehir", txtSehir.Text);
                    komut.Parameters.AddWithValue("@OlayTarihi", dtpOlayTarihi.Value.Date);
                    komut.Parameters.AddWithValue("@KaynakLinki", txtKaynakLinki.Text);
                    komut.Parameters.AddWithValue("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Olay başarıyla eklendi!");

                OlayListele();

                txtBaslik.Clear();
                txtAciklama.Clear();
                txtSehir.Clear();
                txtKaynakLinki.Clear();
                cmbKategori.SelectedIndex = -1;
                dtpOlayTarihi.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvOlaylar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvOlaylar.Rows[e.RowIndex];

                txtBaslik.Text = satir.Cells["Baslik"].Value.ToString();
                txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();
                txtSehir.Text = satir.Cells["Sehir"].Value.ToString();
                txtKaynakLinki.Text = satir.Cells["KaynakLinki"].Value.ToString();

                dtpOlayTarihi.Value = Convert.ToDateTime(satir.Cells["OlayTarihi"].Value);
                cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            }
        }

        private void btnOlayGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOlaylar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir olay seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBaslik.Text) ||
                string.IsNullOrWhiteSpace(txtSehir.Text) ||
                string.IsNullOrWhiteSpace(txtAciklama.Text) ||
                string.IsNullOrWhiteSpace(txtKaynakLinki.Text) ||
                cmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            try
            {
                SqlBaglanti sql = new SqlBaglanti();

                using (var baglan = sql.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand("OlayGuncelle", baglan);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@OlayID",
                        Convert.ToInt32(dgvOlaylar.SelectedRows[0].Cells["OlayID"].Value));

                    komut.Parameters.AddWithValue("@Baslik", txtBaslik.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    komut.Parameters.AddWithValue("@Sehir", txtSehir.Text);
                    komut.Parameters.AddWithValue("@OlayTarihi", dtpOlayTarihi.Value.Date);
                    komut.Parameters.AddWithValue("@KaynakLinki", txtKaynakLinki.Text);
                    komut.Parameters.AddWithValue("@KategoriID",
                        Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Olay başarıyla güncellendi!");
                OlayListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnOlaySil_Click(object sender, EventArgs e)
        {
            if (dgvOlaylar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir olay seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili olayı silmek istediğinize emin misiniz?",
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

                        SqlCommand komut = new SqlCommand("OlaySil", baglan);
                        komut.CommandType = CommandType.StoredProcedure;

                        komut.Parameters.AddWithValue("@OlayID",
                            Convert.ToInt32(dgvOlaylar.SelectedRows[0].Cells["OlayID"].Value));

                        komut.ExecuteNonQuery();
                    }

                    MessageBox.Show("Olay başarıyla silindi!");

                    OlayListele();

                    txtBaslik.Clear();
                    txtAciklama.Clear();
                    txtSehir.Clear();
                    txtKaynakLinki.Clear();
                    cmbKategori.SelectedIndex = -1;
                    dtpOlayTarihi.Value = DateTime.Today;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}
