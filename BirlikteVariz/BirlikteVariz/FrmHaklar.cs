using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BirlikteVariz
{
    public partial class FrmHaklar : Form
    {
        public FrmHaklar()
        {
            InitializeComponent();
        }
        private void HakListele()
        {
            SqlBaglanti sql = new SqlBaglanti();

            using (var baglan = sql.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand("HakListele", baglan);
                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHaklar.DataSource = dt;
                dgvHaklar.Columns["HakID"].HeaderText = "ID";
                dgvHaklar.Columns["HakBasligi"].HeaderText = "Hak Başlığı";
                dgvHaklar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvHaklar.Columns["YasalDayanak"].HeaderText = "Yasal Dayanak";
                dgvHaklar.Columns["KaynakLinki"].HeaderText = "Kaynak Linki";
                dgvHaklar.Columns["KategoriID"].HeaderText = "Kategori ID";

                dgvHaklar.Columns["HakID"].FillWeight = 30;
                dgvHaklar.Columns["HakBasligi"].FillWeight = 150;
                dgvHaklar.Columns["Aciklama"].FillWeight = 180;
                dgvHaklar.Columns["YasalDayanak"].FillWeight = 130;
                dgvHaklar.Columns["KaynakLinki"].FillWeight = 110;
                dgvHaklar.Columns["KategoriID"].FillWeight = 60;
                dgvHaklar.ClearSelection();
            }
        }
        private void FrmHaklar_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
            HakListele();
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

        private void btnHakEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHakBasligi.Text) ||
    string.IsNullOrWhiteSpace(txtYasalDayanak.Text) ||
    string.IsNullOrWhiteSpace(txtKaynakLinki.Text) ||
    string.IsNullOrWhiteSpace(txtAciklama.Text) ||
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

                    SqlCommand komut = new SqlCommand("HakEkle", baglan);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@HakBasligi", txtHakBasligi.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    komut.Parameters.AddWithValue("@YasalDayanak", txtYasalDayanak.Text);
                    komut.Parameters.AddWithValue("@KaynakLinki", txtKaynakLinki.Text);
                    komut.Parameters.AddWithValue("@KategoriID",
                        Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kadın hakkı başarıyla eklendi!");

                HakListele();

                txtHakBasligi.Clear();
                txtAciklama.Clear();
                txtYasalDayanak.Clear();
                txtKaynakLinki.Clear();
                cmbKategori.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvHaklar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvHaklar.Rows[e.RowIndex];

                txtHakBasligi.Text = satir.Cells["HakBasligi"].Value.ToString();

                txtAciklama.Text = satir.Cells["Aciklama"].Value.ToString();

                txtYasalDayanak.Text = satir.Cells["YasalDayanak"].Value.ToString();

                txtKaynakLinki.Text = satir.Cells["KaynakLinki"].Value.ToString();

                cmbKategori.SelectedValue = satir.Cells["KategoriID"].Value;
            }
        }

        private void btnHakGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvHaklar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir hak seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHakBasligi.Text) ||
                string.IsNullOrWhiteSpace(txtYasalDayanak.Text) ||
                string.IsNullOrWhiteSpace(txtKaynakLinki.Text) ||
                string.IsNullOrWhiteSpace(txtAciklama.Text) ||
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

                    SqlCommand komut = new SqlCommand("HakGuncelle", baglan);
                    komut.CommandType = CommandType.StoredProcedure;

                    komut.Parameters.AddWithValue("@HakID",
                        Convert.ToInt32(dgvHaklar.SelectedRows[0].Cells["HakID"].Value));

                    komut.Parameters.AddWithValue("@HakBasligi", txtHakBasligi.Text);
                    komut.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    komut.Parameters.AddWithValue("@YasalDayanak", txtYasalDayanak.Text);
                    komut.Parameters.AddWithValue("@KaynakLinki", txtKaynakLinki.Text);
                    komut.Parameters.AddWithValue("@KategoriID",
                        Convert.ToInt32(cmbKategori.SelectedValue));

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kadın hakkı başarıyla güncellendi!");

                HakListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnHakSil_Click(object sender, EventArgs e)
        {
            if (dgvHaklar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir hak seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili kaydı silmek istediğinize emin misiniz?",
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

                        SqlCommand komut = new SqlCommand("HakSil", baglan);
                        komut.CommandType = CommandType.StoredProcedure;

                        komut.Parameters.AddWithValue("@HakID",
                            Convert.ToInt32(dgvHaklar.SelectedRows[0].Cells["HakID"].Value));

                        komut.ExecuteNonQuery();
                    }

                    MessageBox.Show("Kayıt başarıyla silindi!");

                    HakListele();

                    txtHakBasligi.Clear();
                    txtAciklama.Clear();
                    txtYasalDayanak.Clear();
                    txtKaynakLinki.Clear();
                    cmbKategori.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }
    }
}