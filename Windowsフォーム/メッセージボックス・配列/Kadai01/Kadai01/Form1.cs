using System;
using System.Windows.Forms;

namespace Kadai01
{
    public partial class Kadai01 : Form
    {
        private new string[] ProductName = { "プリンター", "外付HDD", "USBケーブル", "マウス", "PCケース", "キーボード" };
        public Kadai01()
        {
            InitializeComponent();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (txtProductCode.Text != "")
            {
                int num;
                bool ret = int.TryParse(txtProductCode.Text, out num);
                {
                    if (ret == true)
                    {
                        if (num >= 0 && num <= 5)
                        {
                            txtProductName.Text = ProductName[num];
                        }
                        else
                        {
                            MessageBox.Show("該当商品なし",
                                "入力エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("商品番号は整数を入力してください",
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }


                }

            }
            else
            {
                MessageBox.Show("商品番号を入力してください",
                           "入力エラー",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Error);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("終了していいですか", "終了確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
