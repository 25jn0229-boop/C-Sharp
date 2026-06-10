using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToshoLibrary;

namespace ToshoSystem
{
    public partial class FrmYoyakuTorikeshi : Form
    {
        public FrmYoyakuTorikeshi()
        {
            InitializeComponent();
        }

        private void btnKakunin_Click(object sender, EventArgs e)
        {
            if(txtGakuNo.Text != "")
            {
                GakuseiTable gakuseiTable = new GakuseiTable();
                Gakusei gakusei = gakuseiTable.GetGakuseiByGakuNo(txtGakuNo.Text);
                if(gakusei != null )
                {
                    if (gakusei.Zaiseki)
                    {
                        txtGakuName.Text = gakusei.GakuName.ToString();

                        YoyakuTable yoyakuTable = new YoyakuTable();
                        DataTable table = yoyakuTable.GetYoyakuByGakuNo(txtGakuNo.Text);

                        dgvInfo.AutoGenerateColumns = false;
                        dgvInfo.DataSource = table;
                    }
                    else
                    {
                        MessageBox.Show("学生は在籍していません",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("学生は存在しません",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("学生の名前は未入力です",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvInfo_Click(object sender, EventArgs e)
        {
            txtIsbn.Text = dgvInfo.CurrentRow.Cells["isbn"].Value.ToString();
            txtTitle.Text = dgvInfo.CurrentRow.Cells["title"].Value.ToString();
            btnYoyakuTorikeshi.Enabled = true;
        }

        private void btnYoyakuTorikeshi_Click(object sender, EventArgs e)
        {
            YoyakuTable yoyakuTable = new YoyakuTable();
            int ret = yoyakuTable.Delete(txtIsbn.Text, txtGakuNo.Text);

            if(ret != 0)
            {
                MessageBox.Show("予約は取消しました",
                    "取消確認",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DataTable table = yoyakuTable.GetYoyakuByGakuNo(txtGakuNo.Text);
                dgvInfo.AutoGenerateColumns = false;
                dgvInfo.DataSource = table;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
