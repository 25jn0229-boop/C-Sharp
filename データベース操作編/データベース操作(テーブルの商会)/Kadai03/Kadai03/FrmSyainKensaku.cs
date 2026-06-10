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
    public partial class FrmSyainKensaku : Form
    {
        public FrmSyainKensaku()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            SyutokuTable syutokuTable = new SyutokuTable();
            DataTable table = syutokuTable.GetSyutokuByShikakuNo(int.Parse(txtShikakuNo.Text));

            if(table != null )
            {
                dgvSyain.AllowUserToAddRows = false;
                dgvSyain.DataSource = table;
            }
        }
    }
}
