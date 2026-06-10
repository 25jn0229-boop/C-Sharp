using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai01
{
    public partial class FrmAisatsu : Form
    {
        public FrmAisatsu()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }


        private void FrmAisatsu_Load(object sender, EventArgs e)
        {

        }

        private void btnSyoukyo_Click(object sender, EventArgs e)
        {
            textShimei.Text = "";
            txtAisatsu.Text = "";
        }

        private void btnTojiru_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHyoji_Click(object sender, EventArgs e)
        {
            txtAisatsu.Text = "こんにちは" + textShimei.Text + "さん";
        }
    }
}
