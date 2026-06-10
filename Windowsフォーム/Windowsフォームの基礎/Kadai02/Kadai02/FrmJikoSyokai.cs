using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai02
{
    public partial class FrmJikoSyokai : Form
    {
        public FrmJikoSyokai()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            txtShow.Text = txtNameLast.Text + txtNameFirst.Text + "は" +
            txtAddress.Text + "に住んでいます";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNameLast.Text = "";
            txtNameFirst.Text = "";
            txtAddress.Text = "";
            txtShow.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
