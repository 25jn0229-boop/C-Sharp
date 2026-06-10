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
    public partial class FrmGakuseiSyokai : Form
    {
        public FrmGakuseiSyokai()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmGakuseiSyokai_Load(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader(@"Z:\WinPro\Lesson05\Seiseki.txt"))
            {
                while (!sr.EndOfStream)
                {
                    lstSeiseki.Items.Add(sr.ReadLine());
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtStudentName.Text != "" &&  txtStudentNumber.Text != "")
            {
                string line = txtStudentNumber.Text + "," + txtStudentName.Text + "," + numScore.Text;
                lstSeiseki.Items.Add(line);
                MessageBox.Show("追加しました",
                    "追加確認",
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

        private void lstSeiseki_SelectedIndexChanged(object sender, EventArgs e)
        {
           if(lstSeiseki.SelectedIndex >= 0)
            {
                string line = lstSeiseki.SelectedItem.ToString();
                string[] fields = line.Split(',');

                txtStudentNumber.Text = fields[0];
                txtStudentName.Text = fields[1];
                numScore.Text = fields[2];
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if(lstSeiseki.SelectedIndex >= 0)
            {
                int idx = lstSeiseki.SelectedIndex;
                string line = txtStudentNumber.Text + "," + txtStudentName.Text + "," + numScore.Text;
                lstSeiseki.Items[idx] = line;

                MessageBox.Show("変更しました",
                    "変更確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("変更する学生を選択してください",
                    "選択エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(lstSeiseki.SelectedIndex >= 0)
            {
             DialogResult result =  MessageBox.Show("削除していいですか",
                    "削除確認",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if(result == DialogResult.Yes)
                {
                    int idx = lstSeiseki.SelectedIndex;
                    lstSeiseki.Items.RemoveAt(idx);

                    MessageBox.Show("削除しました",
                    "削除確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Question);
                }
                
            }
            else
            {
                MessageBox.Show("削除する学生を選択してください",
                    "選択エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOutput_Click(object sender, EventArgs e)
        {
            using(StreamWriter sw = new StreamWriter(@"Z:\WinPro\Lesson05\OutSeiseki.txt", true)){

                for(int i = 0; i < lstSeiseki.Items.Count; i++)
                {
                    sw.WriteLine(lstSeiseki.Items[i].ToString());
                }
            }
            MessageBox.Show("ファイルに出力しました",
                "出力確認",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
