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
    public partial class FrmHosgeldiniz : Form
    {
        public FrmHosgeldiniz()
        {
            InitializeComponent();
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            FrmAnaSayfa anaSayfa = new FrmAnaSayfa();
            this.Hide();
            anaSayfa.ShowDialog();
            this.Close();
        }
    }
}
