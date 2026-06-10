using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ensyu01
{
    public partial class FrmName : Form
    {
        public FrmName()
        {
            InitializeComponent();
        }
        //[フルネームの表示]ボタンをクリックしたとき
        private void btnHyoji_Click(object sender, EventArgs e)
        {
            txtFullName.Text = "私の名前は" + txtMyouji.Text + txtName.Text + "です";
        }
        //[すべて消去] ボタンをクリックしたとき
        private void btnSyoukyo_Click(object sender, EventArgs e)
        {

            txtName.Text = "";
            txtMyouji.Text = "";
            txtFullName.Text = "";

        }
        //[フォームを閉じる] ボタンをクリックしたとき
        private void btnTojiru_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMyouji_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
