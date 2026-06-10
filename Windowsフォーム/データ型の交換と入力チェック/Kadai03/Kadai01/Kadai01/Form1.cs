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
    public partial class FrmSyouhinKensaku : Form
    {
        private string[] ProductName = { "プリンター", "外付HDD", "USBケーブル" , "マウス", "PCケース", "キーボード"};
        public FrmSyouhinKensaku()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if(txtProductCode.Text != "")
            {
                if(txtProductCode.Text between >= 0 && txtProductCode <= 5){

                }
            }
        }
    }
}
