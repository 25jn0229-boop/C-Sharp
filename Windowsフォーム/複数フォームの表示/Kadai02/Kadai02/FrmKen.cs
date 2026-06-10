using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kadai02
{
    public partial class FrmKen : Form
    {
        public string address;
        public FrmKen()
        {
            InitializeComponent();
        }

        private void FrmKen_Load(object sender, EventArgs e)
        {
            using(StreamReader sr = new StreamReader(@"Z:\WinPro\Lesson06\都道府県.txt"))
            {
                while(!sr.EndOfStream)
                {
                    lstAddress.Items.Add(sr.ReadLine());
                }
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if(lstAddress.SelectedItem != null)
            {
                address = lstAddress.SelectedItem.ToString();

                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("都道府県を選択してください。",
                    "選択エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
