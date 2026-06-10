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
    public partial class FrmQuestionnaire : Form
    {
        private const string ADDRESSFILE = @"Z:\WinPro\Lesson05\都道府県.txt";
        private const string OUTFILE = @"Z:\WinPro\Lesson05\K02.txt";

        private void ResetForm()
        {
            rdoMale.Checked = true;
            lstAddress.SelectedIndex = 12;
            chkMovie.Checked = false;
            chkMusic.Checked = false;
            chkTravel.Checked = false;
            chkShopping.Checked = false;
            chkReading.Checked = false;
            chkSports.Checked = false;
            cmbOccupation.SelectedIndex = -1;
        }

        public FrmQuestionnaire()
        {
            InitializeComponent();
        }

        private void FrmQuestionnaire_Load(object sender, EventArgs e)
        {
            using (StreamReader sr = new StreamReader(ADDRESSFILE))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    lstAddress.Items.Add(line);
                }

            }
            ResetForm();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string line = "";
            if(rdoMale.Checked)
            {
                line += "男\t";
            }

            else
            {
                line += "女\t";
            }
            line += lstAddress.Text + "\t";

            line += cmbOccupation.Text + "\t";

            string chkString = "";
            if (chkMusic.Checked) { chkString += chkMusic.Text + ":"; }
            if (chkMovie.Checked) { chkString += chkMovie.Text + ":"; }
            if (chkTravel.Checked) { chkString += chkTravel.Text + ":";  }
            if (chkShopping.Checked) { chkString += chkShopping.Text + ":"; }
            if(chkReading.Checked) { chkString += chkReading.Text + ":"; }
            if(chkSports.Checked) { chkString += chkSports.Text + ":"; }

            if (chkString.EndsWith(":"))
            {
                chkString = chkString.Substring(0, chkString.Length - 1);
            }

            line +=  chkString;

            using(StreamWriter sw = new StreamWriter(OUTFILE, true))
            {
                sw.WriteLine(line);
            }
            MessageBox.Show("情報登録しました。",
                "登録確認",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information );

            ResetForm();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
           ResetForm();
        }
    }
}
