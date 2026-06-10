using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai01
{
    public partial class FrmSeiseki : Form
    {
        public FrmSeiseki()
        {
            InitializeComponent();
        }

        private void btnShowScore_Click(object sender, EventArgs e)
        {
            if (txtMidTerm.Text != "" && txtFinal.Text != "")
            {
                int midTerm, final;

                bool ret1 = int.TryParse(txtMidTerm.Text, out midTerm);

                bool ret2 = int.TryParse(txtFinal.Text, out final);

                if (ret1 == true && ret2 == true)
                {

                    int total = midTerm + final;
                    txtTotal.Text = total.ToString();

                    double avg = (double)total / 2;
                    txtAverage.Text = avg.ToString();

                    if (avg >= 60)
                    {
                        txtPassFail.Text = "合否";
                    }
                    else
                    {
                        txtPassFail.Text = "不合格";
                    }
                }

                else
                {
                    txtMessage.Text = "点数は整数を入力してください";
                }

            }

            else
            {
                txtMessage.Text = "点数を入力してください";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMidTerm.Text = "";
            txtFinal.Text = "";
            txtTotal.Text = "";
            txtAverage.Text = "";
            txtPassFail.Text = "";
            txtMessage.Text = "";

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
