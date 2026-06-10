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

namespace Kadai03
{
    public partial class FrmMeibo : Form
    {
        StreamReader sr = null;
        public FrmMeibo()
        {
            InitializeComponent();
        }

        private void FrmMeibo_Load(object sender, EventArgs e)
        {
            FrmLogin form2 = new FrmLogin();
            DialogResult result = form2.ShowDialog();
            if (result == DialogResult.OK)
            {
                sr = new StreamReader(@"Z:\WinPro\Lesson06\Meibo.txt");
                if (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] fields = line.Split(',');

                    txtName.Text = fields[0];
                    txtGender.Text = fields[1];
                    txtAddress.Text = fields[2];
                }
                
            }
            else
            {
                this.Close();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                string[] fields = line.Split(',');

                txtName.Text = fields[0];
                txtGender.Text = fields[1];
                txtAddress.Text = fields[2];
            }
            else
            {
                MessageBox.Show("これ以上レコードがありません");
                sr.Close();
                sr = null;
            }
        }
    }
}
