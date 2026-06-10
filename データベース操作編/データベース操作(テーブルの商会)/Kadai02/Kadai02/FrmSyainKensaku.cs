using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SyainKanriLibrary;

namespace Kadai02
{
    public partial class FrmSyainKensaku : Form
    {
        public FrmSyainKensaku()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            SyainTable syainTable = new SyainTable();
            Syain syain = syainTable.GetSyainBySyainNo(txtNumber.Text);

            if(syain != null)
            {
                txtName.Text = syain.SyainName.ToString();
                txtJoindate.Text = syain.NyusyaDate.ToLongDateString();

                if (syain.Zaisyoku)
                {
                    txtCurrentPos.Text = "在職中";
                }
                else if(!syain.Zaisyoku)
                {
                    txtCurrentPos.Text = "退職";
                }
            }
            else
            {
                MessageBox.Show("該当する社員いません",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
