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

        int max = -1;
        String maxName;

        public FrmSeisekiKakunin()
        {
            InitializeComponent();
        }

        private void FrmSeisekiKakunin_Load(object sender, EventArgs e)
        {

        }

        private void btnInput_Click(object sender, EventArgs e)
        {
            if(txtName.Text != "" && txtScore.Text != "")
            {
                int score;
                bool ret1 = int.TryParse(txtScore.Text, out score);

                if (ret1 == true)
                {
                    if (score >= 0 && score <= 100)
                    {
                        if (score > max)
                        {
                            max = score;
                            maxName = txtName.Text;
                        }
                    }
                    else
                    {
                        txtMessage.Text = "得点は、0～100を入力してください";
                    }
                }
                else
                {
                    txtMessage.Text = "得点は整数を入力してください";
                }

                txtNameTop.Text = maxName;
                txtScoreTop.Text = max.ToString();
            }
            else
            {
                txtMessage.Text = "氏名と得点を入力してください";
            }
            if (max == -1)
            {
                txtScoreTop.Text = "";
                txtNameTop.Text = "";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtScore.Text = "";
            txtMessage.Text = "";
            txtNameTop.Text = "";
            txtScoreTop.Text = "";

            max = -1;

            if (max == -1)
            {
                txtScoreTop.Text = "";
                txtNameTop.Text = "";
            }

        }
    }
}
