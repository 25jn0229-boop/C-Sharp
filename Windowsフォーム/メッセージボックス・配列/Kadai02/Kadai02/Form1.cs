using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai02
{
    public partial class FrmKyuyoKeisan : Form
    {
        private int[] Salary = { 190000, 210000, 230000, 260000, 290000, 320000, 350000, 390000 };
        private int[] OvertimeWage = { 1500, 1700, 1900, 2100, 2400, 2600, 2800, 3000 };
        
        public FrmKyuyoKeisan()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtName.Text != "" && txtSalaryRank.Text != "" && txtOvertimeHours.Text != "")
            {
                bool ret1, ret2;
                int numRank, numOvertimeHours;

                ret1 = int.TryParse(txtSalaryRank.Text, out numRank);
                ret2 = int.TryParse(txtOvertimeHours.Text, out numOvertimeHours);

                if(ret1 == true && ret2 == true)
                {
                    if (numRank >= 0 && numRank <= 7)
                    {
                        txtSalary.Text = Salary[numRank].ToString("c");
                        txtOvertimePay.Text = (OvertimeWage[numRank]*numOvertimeHours).ToString("c");
                        txtMonthSalary.Text = (Salary[numRank] + OvertimeWage[numRank] * numOvertimeHours).ToString("c");
                    }
                    else
                    {
                        MessageBox.Show("給与ランクは0～7を入力してください。",
                   "入力エラー",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error
                   );
                    }
                }
                else
                {
                    MessageBox.Show("給与ランクと残業時間は整数を入力してください",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                }
            }
            else
            {
                MessageBox.Show("未入力の項目があります",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
            }


        }   
    }
}
