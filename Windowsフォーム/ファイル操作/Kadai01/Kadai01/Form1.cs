using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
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
        private const string STUDENTRECORD = @"Z:\WinPro\Lesson04\From.txt";
        public FrmGakuseiToroku()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if(txtStudentName.Text != "" && txtStudentGender.Text != "" &&
                txtStudentHometown.Text!= "" && txtStudentNumber.Text != "")

            {
                using (StreamWriter sw = new StreamWriter(STUDENTRECORD, true))
                {
                    sw.WriteLine(txtStudentNumber.Text + "," 
                        + txtStudentName.Text + ","
                        + txtStudentGender.Text + ","
                        +  txtStudentHometown.Text);

                    MessageBox.Show("1件のデータを" + STUDENTRECORD + "に追加しました。",
                        "出力確認",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("未入力の項目があります",
                    "入力エラー",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        } 
    }
}
