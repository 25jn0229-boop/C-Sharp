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

namespace Kadai03
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            using (StreamReader sr = new StreamReader(@"Z:\WinPro\Lesson06\User.txt"))
            {
                bool loginSuccess = false;
                string loginCheck = txtUserId.Text + "," + txtPassword.Text;
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if(line == loginCheck)
                    {
                        this.DialogResult = DialogResult.OK;
                        loginSuccess = true;
                    }
                }
                if (!loginSuccess)
                {
                    MessageBox.Show("ID又はパスワードが間違います",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                }
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
