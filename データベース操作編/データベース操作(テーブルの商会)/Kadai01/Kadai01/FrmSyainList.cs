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
    public partial class FrmSyainList : Form
    {
        public FrmSyainList()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            dgvSyain.DataSource = null;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            SyainTable syainTable = new SyainTable();
            DataTable table = syainTable.GetSyain();
            dgvSyain.AutoGenerateColumns = false;
            dgvSyain.DataSource = table;
        }
    }
}
