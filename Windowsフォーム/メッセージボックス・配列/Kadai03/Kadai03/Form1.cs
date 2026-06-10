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
    public partial class FrmSeisekiKakunin : Form
    {
        private string[] StudentName = new string[4];
        private int[] StudentScore = { -1, -1, -1, -1 };
        
        public FrmSeisekiKakunin()
        {
            InitializeComponent();
            
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            
            if (txtName.Text != "" && txtScore.Text != "")
            {
                int Score;
                
                bool ret = int.TryParse(txtScore.Text, out Score);

                if (ret == true)
                {
                    if (Score >= 0 && Score <= 100)
                    {
                        for (int i = 0; i < StudentScore.Length - 1; i++)
                        {
                            if (Score >= StudentScore[i])
                            {
                                for (int j = StudentScore.Length - 1; j > i; j--)
                                {
                                    StudentScore[j] = StudentScore[j - 1];
                                    StudentName[j] = StudentName[j - 1];
                                }
                                StudentScore[i] = Score;
                                StudentName[i] = txtName.Text;
                                break;
                            }

                        }
                        if (StudentScore[0] != -1)
                        {
                            txtFirst.Text = StudentName[0];
                            txtFirstScore.Text = StudentScore[0].ToString();
                        }
                        else
                        {
                            txtFirst.Text = "";
                            txtFirstScore.Text = "";
                        }

                        if (StudentScore[1] != -1)
                        {
                            txtSecond.Text = StudentName[1];
                            txtSecondScore.Text = StudentScore[1].ToString();
                        }
                        else
                        {
                            txtSecond.Text = "";
                            txtSecondScore.Text = "";
                        }

                        if (StudentScore[2] != -1)
                        {
                            txtThird.Text = StudentName[2];
                            txtThirdScore.Text = StudentScore[2].ToString();
                        }
                        else
                        {
                            txtThird.Text = "";
                            txtThirdScore.Text = "";
                        }
                    }
                    else
                    {
                        MessageBox.Show("得点は0～100を入力してください",
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("得点は整数を入力してください",
                   "入力エラー",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("氏名と得点を入力してください。",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }   
        }

        private void btnScore_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("今までのデータを消去していいですか?",
                "リセットの確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                for (int i = 0; i < StudentName.Length; i++)
                {
                    StudentName[i] = null;
                    StudentScore[i] = -1;

                    txtName.Text = "";
                    txtScore.Text = "";
                    txtFirst.Text = "";
                    txtFirstScore.Text = "";
                    txtSecond.Text = "";
                    txtSecondScore.Text = "";
                    txtThird.Text = "";
                    txtThirdScore.Text = "";
                }
            }
        }
    }
    }

