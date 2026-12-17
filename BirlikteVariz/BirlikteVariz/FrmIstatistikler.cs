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
    public partial class FrmIstatistikler : Form
    {
        public FrmIstatistikler()
        {
            InitializeComponent();
        }

        private void dgvIstatistikler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void IstatistikleriGetir()
        {
            SqlBaglanti bgl = new SqlBaglanti();

            using (SqlConnection baglan = bgl.Baglanti())
            {
                baglan.Open();

                SqlCommand komut = new SqlCommand(
                    "IstatistikOzet", baglan);

                komut.CommandType = CommandType.StoredProcedure;

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        lblOlaySayisi.Text = dr["OlaySayisi"].ToString();

                        lblKurulusSayisi.Text = dr["KurulusSayisi"].ToString();

                        lblEtkinlikSayisi.Text = dr["EtkinlikSayisi"].ToString();
                    }
                }
            }
        }
        private void AnalizGetir(string prosedurAdi, string baslik)
        {
            try
            {
                SqlBaglanti bgl = new SqlBaglanti();

                using (SqlConnection baglan = bgl.Baglanti())
                {
                    baglan.Open();

                    SqlCommand komut = new SqlCommand(
                        prosedurAdi, baglan);

                    komut.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvIstatistikler.DataSource = dt;
                    foreach (DataGridViewColumn sutun in dgvIstatistikler.Columns)
                    {
                        switch (sutun.Name)
                        {
                            case "Sehir":
                                sutun.HeaderText = "Şehir";
                                break;

                            case "OlaySayisi":
                                sutun.HeaderText = "Olay Sayısı";
                                break;

                            case "KurulusSayisi":
                                sutun.HeaderText = "Kuruluş Sayısı";
                                break;

                            case "EtkinlikAdi":
                                sutun.HeaderText = "Etkinlik Adı";
                                break;

                            case "EtkinlikTarihi":
                                sutun.HeaderText = "Etkinlik Tarihi";
                                sutun.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                                break;

                            case "Duzenleyen":
                                sutun.HeaderText = "Düzenleyen";
                                break;

                            case "KategoriAdi":
                                sutun.HeaderText = "Kategori Adı";
                                break;

                            case "EtkinlikSayisi":
                                sutun.HeaderText = "Etkinlik Sayısı";
                                break;

                            case "Yil":
                                sutun.HeaderText = "Yıl";
                                break;

                            case "Ay":
                                sutun.HeaderText = "Ay";
                                break;
                        }
                    }
                    dgvIstatistikler.ClearSelection();

                    lblAnalizSonucu.Text = baslik;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        private void FrmIstatistikler_Load(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }

        private void btnEnFazlaOlay_Click(object sender, EventArgs e)
        {
            AnalizGetir("EnFazlaOlayKaydiOlanSehir", "En Fazla Olay Kaydı Olan Şehir");
        }

        private void btnSehirKurulus_Click(object sender, EventArgs e)
        {
            AnalizGetir("SehirlereGoreDestekKuruluslari", "Şehirlere Göre Destek Kuruluşları");
        }

        private void btnYaklasanEtkinlikler_Click(object sender, EventArgs e)
        {
            AnalizGetir("YaklasanEtkinlikler", "Yaklaşan Etkinlikler");
        }

        private void btnKategoriDagilimi_Click(object sender, EventArgs e)
        {
            AnalizGetir("KategorilereGoreOlayDagilimi", "Kategorilere Göre Olay Dağılımı");
        }

        private void btnEnFazlaDuzenleyen_Click(object sender, EventArgs e)
        {
            AnalizGetir("EnFazlaEtkinlikDuzenleyen", "En Çok Etkinlik Düzenleyen Kuruluş");
        }

        private void btnAylikOlaylar_Click(object sender, EventArgs e)
        {
            AnalizGetir("AylaraGoreOlaySayilari", "Aylara Göre Olay Sayıları");
        }
    }
}
