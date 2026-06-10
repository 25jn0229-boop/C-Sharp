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
    public partial class FrmKashidashi : Form
    {
        public FrmKashidashi()
        {
            InitializeComponent();
        }

        private void btnKakunin_Click(object sender, EventArgs e)
        {
            if (txtGakuNo.Text != "")
            {
                GakuseiTable gakuseiTable = new GakuseiTable();
                Gakusei gakusei = gakuseiTable.GetGakuseiByGakuNo(txtGakuNo.Text);
                if(gakusei != null)
                {
                   

                    if (gakusei.Zaiseki==true)
                    {
                        txtGakuName.Text = gakusei.GakuName;
                        KashidashiTable kashidashiTable = new KashidashiTable();
                        DataTable table = kashidashiTable.GetKashidashiByGakuNo(txtGakuNo.Text);

                        dgvInfo.AutoGenerateColumns = false;
                        dgvInfo.DataSource = table;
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

        private void btnKakuninIsbn_Click(object sender, EventArgs e)
        {
            if(txtIsbn.Text != "")
            {
                BookTable bookTable = new BookTable();
                Book book = bookTable.GetBookByIsbn(txtIsbn.Text);

                if(book != null)
                {
                    KashidashiTable kashidashiTable = new KashidashiTable();
                    bool ret = kashidashiTable.IsKashidashi(txtIsbn.Text);

                    if (ret == false)
                    {
                        txtTitle.Text = book.Title;
                    }
                    else
                    {
                        MessageBox.Show("図書は貸し出し中",
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("図書は存在しません",
                    "未入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("ISBNコードが未入力",
                    "未入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKashiDashi_Click(object sender, EventArgs e)
        {
            Kashidashi kashidashi = new Kashidashi();

            kashidashi.GakuNo = txtGakuNo.Text;
            kashidashi.Isbn = txtIsbn.Text;
            kashidashi.KashiDate = DateTime.Now;
            kashidashi.YoteiDate = DateTime.Today.AddDays(14);

            KashidashiTable kashidashiTable = new KashidashiTable();
            if (txtGakuNo.Text != "" && txtIsbn.Text != "")
            {
                int tmp = kashidashiTable.Insert(kashidashi);
                if (tmp == 1)
                {
                    MessageBox.Show("貸出テーブルに書き込みました",
                   "貸出確定",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);

                    btnKashiDashi.Enabled = false;
                    
                    YoyakuTable yoyakuTable = new YoyakuTable();
                    bool ret = yoyakuTable.IsYoyaku(txtIsbn.Text, txtGakuNo.Text);
                    if (ret)
                    {
                        int cnt = yoyakuTable.Delete(txtIsbn.Text, txtGakuNo.Text);
                        if(cnt != 0)
                        {
                            MessageBox.Show("図書を貸出しました。予約は取消しました",
                   "貸出確認",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information);
                        }
                    }
                    DataTable table = kashidashiTable.GetKashidashiByGakuNo(txtGakuNo.Text);
                    dgvInfo.AutoGenerateColumns = false;
                    dgvInfo.DataSource = table;

                }
                else
                {
                    MessageBox.Show("書き込みできませんでした",
                   "貸出エラー",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("未入力の項目があります",
                   "未入力エラー",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtIsbn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnKakuninIsbn.PerformClick();
            }
        }

        private void dgvInfo_AllowUserToAddRowsChanged(object sender, EventArgs e)
        {

        }
    }
}
