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

namespace Kadai03
{
    public partial class FrmShikakuSyutokuToroku : Form
    {
        public FrmShikakuSyutokuToroku()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SyainTable syainTable = new SyainTable();
            Syain syain = syainTable.GetSyainBySyainNo(txtSyainNo.Text);

            if (syain != null)
            {
                txtSyainName.Text = syain.SyainName;
            }
            else
            {
                MessageBox.Show("社員存在しません",
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SyutokuTable syutokuTable = new SyutokuTable();

            Syutoku syutokuCheck = new Syutoku();
            syutokuCheck.SyainNo = txtSyainNo.Text;
            syutokuCheck.ShikakuNo = (int)comboBox1.SelectedValue;
            syutokuCheck.SyutokuDate = dateTimePicker1.Value;

            Syutoku syutoku = syutokuTable.GetSyutoku(syutokuCheck);
            if(syutoku == null)
            {
                int ret = syutokuTable.InsertSyutoku(syutokuCheck);
                if(ret != 0)
                {
                    MessageBox.Show("登録しました");
                }
            }
            else
            {
                MessageBox.Show("既に登録済みの資格です",
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FrmShikakuSyutokuToroku_Load(object sender, EventArgs e)
        {
            ShikakuTable shikakuTable = new ShikakuTable();
            DataTable table = shikakuTable.GetShikaku();

            comboBox1.DisplayMember = "shikakuname";
            comboBox1.ValueMember = "shikakuno";
            comboBox1.DataSource = table;
        }
    }
}
