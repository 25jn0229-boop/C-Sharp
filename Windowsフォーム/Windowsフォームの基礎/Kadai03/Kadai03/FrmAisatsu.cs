using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai03
{
    public partial class FrmAisatsu : Form
    {
        public FrmAisatsu()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            if(txtAmPm.Text == "AM")
            {
                txtShow.Text = "おはようございます" + txtName.Text + "さん";
            }
            else if(txtAmPm.Text == "PM")
            {
                txtShow.Text = "こんにちは" + txtName.Text + "さん";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAmPm.Text = "";
            txtName.Text = "";
            txtShow.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
