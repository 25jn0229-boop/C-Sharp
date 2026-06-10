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
    public partial class FrmYoyaku : Form
    {
        bool check = false;
        public FrmYoyaku()
        {
            InitializeComponent();
        }

        private void btnKensaku_Click(object sender, EventArgs e)
        {
            BookTable bookTable = new BookTable();
            DataTable table = bookTable.GetBookByTitle(txtTitleKensaku.Text);

            dgvInfo.AutoGenerateColumns = false;
            dgvInfo.DataSource = table;
        }

        private void dgvInfo_Click(object sender, EventArgs e)
        {
            txtIsbn.Text = dgvInfo.CurrentRow.Cells["isbn"].Value.ToString();
            txtTitle.Text = dgvInfo.CurrentRow.Cells["title"].Value.ToString();
            txtAuthor.Text = dgvInfo.CurrentRow.Cells["writer"].Value.ToString();
            txtPublisher.Text = dgvInfo.CurrentRow.Cells["publisher"].Value.ToString();

            KashidashiTable kashidashiTable = new KashidashiTable();
            bool ret = kashidashiTable.IsKashidashi(txtIsbn.Text);
            if(ret)
            {
                txtIsYoyaku.Text = "貸出中のため予約可能です";
                check = true;
            }
            else
            {
                txtIsYoyaku.Text = "この本は貸し出していないので予約できません";
                check = false;
            }
        }

        private void btnKakunin_Click(object sender, EventArgs e)
        {
            if (txtGakuNo.Text != "")
            {
                GakuseiTable gakuseiTable = new GakuseiTable();
                Gakusei gakusei = gakuseiTable.GetGakuseiByGakuNo(txtGakuNo.Text);
                if (gakusei != null)
                {


                    if (gakusei.Zaiseki)
                    {

                        txtGakuName.Text = gakusei.GakuName;
                        if (check)
                        {
                            btnYoyaku.Enabled = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("学生は在籍しません",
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
                MessageBox.Show("学籍番号は未入力",
                    "未入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnYoyaku_Click(object sender, EventArgs e)
        {
            Yoyaku yoyaku = new Yoyaku();
            yoyaku.Isbn = txtIsbn.Text;
            yoyaku.GakuNo = txtGakuNo.Text;
            yoyaku.Title = txtTitle.Text;
            
            YoyakuTable yoyakuTable = new YoyakuTable();
            int ret = yoyakuTable.Insert(yoyaku);
            if(ret == 1)
            {
                MessageBox.Show("予約しました",
                    "予約完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
