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

namespace Kadai01
{
    public partial class FrmShikakuToroku : Form
    {
        public FrmShikakuToroku()
        {
            InitializeComponent();
        }

        private void btnToroku_Click(object sender, EventArgs e)
        {
            ShikakuTable shikakuTable = new ShikakuTable();
            Shikaku shikaku = shikakuTable.GetShikakuByShikakuNo(int.Parse(txtShikakuNo.Text));

            if(shikaku == null)
            {
                shikaku = new Shikaku();
                shikaku.ShikakuNo = int.Parse(txtShikakuNo.Text);
                shikaku.ShikakuName = txtShikakuName.Text;
                shikaku.Teate = int.Parse(txtTeate.Text);

                int ret = shikakuTable.Insert(shikaku);
                if(ret == 1)
                {
                    MessageBox.Show("追加しました",
                        "SUCCESS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("既に登録済みの資格番号です",
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
    }
}
