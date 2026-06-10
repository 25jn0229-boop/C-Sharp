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
    public partial class FrmNyuuryoku : Form
    {
        public FrmNyuuryoku()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            FrmKakunin form2 = new FrmKakunin();
            form2.strName = txtStudentName.Text;
            form2.strNo = txtStudentNo.Text;
            form2.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmNyuuryoku_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("終了していいですか",
                "終了確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
