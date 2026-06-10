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
    public partial class FrmGakuseiToroku : Form
    {

        private const string ADDRESSFILE = @"Z:\WinPro\Lesson05\地方.txt";
        private const string OUTFILE = @"Z:\WinPro\Lesson05\Gakusei.txt";
        int count = 0;
        public FrmGakuseiToroku()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if(txtStudentName.Text != "" &&  txtStudentNo.Text != "")
            {
                string line = txtStudentNo.Text + "," + txtStudentName.Text + ",";

                if(rdoMale.Checked)
                {
                    line += "男,";
                }
                else
                {
                    line += "女,";
                }

                line += cmbHometown.Text;

                using(StreamWriter sw = new StreamWriter(OUTFILE, true))
                {
                    sw.WriteLine(line);
                }

                MessageBox.Show("1件のデータをファイルに追加しました",
                    "出力確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("未入力の項目があります", 
                    "入力エラー", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }

        }

        private void FrmGakuseiToroku_Load(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader(ADDRESSFILE))
            {
               while(!sr.EndOfStream)
                {
                    string line = sr.ReadLine();

                    cmbHometown.Items.Add(line);
                }
            }
        }
    }
}
