using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai02
{
    public partial class FrmMeiboToroku : Form
    {

        public FrmMeiboToroku()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            FrmKen frmKen = new FrmKen();
            frmKen.ShowDialog();
            txtAddress.Text = frmKen.address;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string gender;

            if(rdoMale.Checked )
            {
                gender = "男";
            }
            else
            {
                gender = "女";
            }

            string line = txtName.Text + "," + gender + "," + txtAddress.Text;

            using(StreamWriter sw = new StreamWriter(@"Z:\WinPro\Lesson06\Kadai02\K02.txt"))
            {
                sw.WriteLine(line);
                MessageBox.Show("登録しました");
            }
        }
    }
}
