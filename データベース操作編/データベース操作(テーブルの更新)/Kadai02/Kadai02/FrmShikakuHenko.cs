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
    public partial class FrmShikakuHenko : Form
    {
        public FrmShikakuHenko()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShikakuTable shikakuTable = new ShikakuTable(); 
            Shikaku shikaku = shikakuTable.GetShikakuByShikakuNo(int.Parse(txtShikakuNo.Text));
            if (shikaku != null)
            {
                txtShikakuName.Text = shikaku.ShikakuName.ToString();
                txtTeate.Text = shikaku.Teate.ToString();
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShikakuTable shikakuTable = new ShikakuTable();
            int ret = shikakuTable.UpdateShikaku(int.Parse(txtShikakuNo.Text), int.Parse(txtTeate.Text));

            if (ret != 0)
            {
                MessageBox.Show("変更しました",
                    "SUCCESS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
