using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToshoSystem
{
    public partial class FrmMainMenu : Form
    {
        public FrmMainMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmKashidashi form = new FrmKashidashi();
            form.ShowDialog();
        }

        private void btnHenkyaku_Click(object sender, EventArgs e)
        {
            FrmHenkyaku form = new FrmHenkyaku();
            form.ShowDialog();
        }

        private void btnYoyaku_Click(object sender, EventArgs e)
        {
            FrmYoyaku form = new FrmYoyaku();
            form.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FrmYoyakuTorikeshi form = new FrmYoyakuTorikeshi();
            form.ShowDialog();
        }
    }
}
