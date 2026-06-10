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
    public partial class FrmGakuseiSyokai : Form
    {
        private StreamReader sr = null;
        public FrmGakuseiSyokai()
        {
            InitializeComponent();
        }

        private void FrmGakuseiSyokai_Load(object sender, EventArgs e)
        {
            sr = new StreamReader(@"Z:\WinPro\Lesson04\From.txt");
            if (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                string[] fields = line.Split(',');

                txtStudentNumber.Text = fields[0];
                txtStudentName.Text = fields[1];
                txtGender.Text = fields[2];
                txtHometown.Text = fields[3];
            }
            else
            {
                btnNextStudent.Enabled = false;
            }
        }

        private void btnNextStudent_Click(object sender, EventArgs e)
        {
            string line = sr.ReadLine();

            if(line != null)
            {
                string[] fields = line.Split(',');
                txtStudentNumber.Text = fields[0];
                txtStudentName.Text = fields[1];
                txtGender.Text = fields[2];
                txtHometown.Text= fields[3];
            }
            else
            {
                btnNextStudent.Enabled=false;
                MessageBox.Show(
                    "データの終わりです",
                    "EOF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
            }
        }

        private void FrmGakuseiSyokai_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(sr != null)
            {
                sr.Close();
            }
        }
    }
}
