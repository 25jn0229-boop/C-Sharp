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

namespace Kadai01
{
    public partial class FrmKakunin : Form
    {
        public string strName;
        public string strNo;
        public FrmKakunin()
        {
            InitializeComponent();
        }

        private void FrmKakunin_Load(object sender, EventArgs e)
        {
            txtStudentName.Text = strName;
            txtStudentNo.Text = strNo;
        }

        private void btnToroku_Click(object sender, EventArgs e)
        {
            using(StreamWriter sw = new StreamWriter(@"Z:\WinPro\Lesson06\Kadai01\K01.txt"))
            {
                string line = strName + "," + strNo;
                sw.WriteLine(line);
                MessageBox.Show("ファイルを書き込みました",
                    "書込み確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
