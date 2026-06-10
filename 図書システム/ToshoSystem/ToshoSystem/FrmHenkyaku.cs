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
    public partial class FrmHenkyaku : Form
    {
        public FrmHenkyaku()
        {
            InitializeComponent();
        }

        private void btnKakuninIsbn_Click(object sender, EventArgs e)
        {
            if(txtIsbn.Text != "")
            {
                BookTable bookTable = new BookTable();
                Book book = bookTable.GetBookByIsbn(txtIsbn.Text);

                if (book != null)
                {
                    txtTitle.Text = book.Title;
                    btnHenkyaku.Enabled = true;
                }
                else
                {
                    MessageBox.Show("図書は存在しません",
                        "入力エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("ISBN番号は未入力",
                    "未入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnHenkyaku_Click(object sender, EventArgs e)
        {
            KashidashiTable kashidashiTable = new KashidashiTable();
            bool ret = kashidashiTable.IsKashidashi(txtIsbn.Text);
            if (ret)
            {
                kashidashiTable.Henkyaku(txtIsbn.Text);
                MessageBox.Show("返却しました",
                            "返却確認",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                btnHenkyaku.Enabled = false;

                YoyakuTable yoyakuTable = new YoyakuTable();
                Yoyaku yoyaku = yoyakuTable.GetYoyakuByIsbn(txtIsbn.Text);
                if (yoyaku != null)
                {
                    var message = new MimeKit.MimeMessage();
                    message.From.Add(new MimeKit.MailboxAddress("日本電子専門学校　図書室", "25jn0229@jec.ac.jp"));
                    message.To.Add(new MimeKit.MailboxAddress(yoyaku.GakuName + "様", "25jn0226@jec.ac.jp"));
                    message.Subject = "予約図書の貸し出しが可能になりました";

                    var textPart = new MimeKit.TextPart(MimeKit.Text.TextFormat.Plain);
                    textPart.Text = yoyaku.GakuNo + " " + yoyaku.GakuName + "さん\n\n日本電子専門学校の図書室です\n\n"
                        + yoyaku.GakuName + "さんの予約している以下の図書が予約可能になりました\n図書タイトル：" + yoyaku.Title
                        + "\n\n図書は図書室の受付に取り置いたので、受付担当にお声掛けください。\n本日より一週間経過すると次の予約者に貸し出しますので、ご注意ください";
                    message.Body = textPart;

                    using (var client = new MailKit.Net.Smtp.SmtpClient())
                    {
                        client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                        client.Authenticate("25jn0229@jec.ac.jp", "kiht alhj voae eath");
                        client.Send(message);
                        client.Disconnect(true);
                    }

                }
            }
            else
            {
                MessageBox.Show("図書は貸出しされていません",
                            "入力エラー",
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
    }
}
