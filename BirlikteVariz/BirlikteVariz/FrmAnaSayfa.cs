using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BirlikteVariz
{
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnIstatistikler_Click(object sender, EventArgs e)
        {
            FrmIstatistikler istatistikler = new FrmIstatistikler();
            istatistikler.ShowDialog();
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            Form1 kategori = new Form1();
            kategori.ShowDialog();
        }

        private void btnOlaylar_Click(object sender, EventArgs e)
        {
            FrmOlaylar olay = new FrmOlaylar();
            olay.ShowDialog();
        }

        private void btnHaklar_Click(object sender, EventArgs e)
        {
            FrmHaklar haklar = new FrmHaklar();
            haklar.ShowDialog();
        }

        private void btnKuruluslar_Click(object sender, EventArgs e)
        {
            FrmKuruluslar kuruluslar = new FrmKuruluslar();
            kuruluslar.ShowDialog();
        }

        private void btnEtkinlikler_Click(object sender, EventArgs e)
        {
            FrmEtkinlikler etkinlikler = new FrmEtkinlikler();
            etkinlikler.ShowDialog();
        }
    }
}
