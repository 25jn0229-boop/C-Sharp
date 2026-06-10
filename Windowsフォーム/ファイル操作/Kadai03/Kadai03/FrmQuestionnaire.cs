using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.SymbolStore;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai03
{
    public partial class FrmQuestionnaire : Form
    {
        private StreamReader srSyoku = null;
        private StreamReader srSyumi = null;
        private StreamWriter swSyoku = null;
        private StreamWriter swSyumi = null;

        int[] syoku = new int[10];
        int[] syumi = new int[10];

        public FrmQuestionnaire()
        {
            InitializeComponent();
        }

        private void FrmQuestionnaire_Load(object sender, EventArgs e)
        {
            srSyoku = new StreamReader(@"Z:\WinPro\Lesson04\syoku.txt");
            srSyumi = new StreamReader(@"Z:\WinPro\Lesson04\syumi.txt");

            int ind1 = 0, ind2 = 0;

            while (!srSyoku.EndOfStream && ind1 < syoku.Length)
            {
                string lineSyoku = srSyoku.ReadLine();
                string[] fieldsSyoku = lineSyoku.Split(',');
                syoku[ind1] = int.Parse(fieldsSyoku[0]);
                ind1 ++;
            }
            while (!srSyumi.EndOfStream && ind2 < syumi.Length)
            {
                string lineSyumi = srSyumi.ReadLine();
                string[] fieldsSyumi = lineSyumi.Split(',');
                syumi[ind2] = int.Parse(fieldsSyumi[0]);
                ind2++;
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtGender.Text != "" && txtHobby.Text != "" && txtOccupation.Text != "")
            {
                if(txtGender.Text ==　"男" || txtGender.Text == "女")
                {
                    int userOccupation;
                    bool ret1 = int.TryParse(txtOccupation.Text, out userOccupation);
                    if (ret1 == true && syoku.Contains(userOccupation))
                    {
                        int userHobby;
                        bool ret2 = int.TryParse(txtHobby.Text, out userHobby);
                        if(ret2 == true && syumi.Contains(userHobby))
                        {
                            using(StreamWriter sw = new StreamWriter(@"Z:\WinPro\Lesson04\k03.txt", true))
                            {
                                sw.WriteLine(txtGender.Text + "\t" + txtOccupation.Text + "\t" + txtHobby.Text);
                                MessageBox.Show(
                               "入力しました",
                               "入力",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show(
                                "趣味コードが違います",
                                "入力エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error );
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "職業コードが違います",
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error );
                    }
                }
                else
                {
                    MessageBox.Show(
                        "性別が異なります",
                        "入力エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error );
                }
            }
            else
            {
                MessageBox.Show(
                    "未入力の項目があります",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtGender.Text = "";
            txtHobby.Text = "";
            txtOccupation.Text = "";
        }
    }
}
