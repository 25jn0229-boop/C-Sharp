using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai02
{
    public partial class FrmSeisekiSyukei : Form
    {
        private int score, total = 0, count = 1;
        public FrmSeisekiSyukei()
        {
            InitializeComponent();

           

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInput_Click(object sender, EventArgs e)
        {
           

           if(txtScore.Text != "")
            {
                bool ret = int.TryParse(txtScore.Text, out score);

                if (ret == true)
                {
                    total += score;
                    count++;
                    labelCount.Text = count.ToString() + "人目の得点";
                    
                }
                else
                {
                    txtMessage.Text = "得点は整数を入力してください";
                }
            }
            else
            {
                txtMessage.Text = "得点を入力してください";
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            txtScore.Text = "";
            double average = (double)total/(count - 1);
            txtAverage.Text = average.ToString("#0.00");
            
        }
    }
}
