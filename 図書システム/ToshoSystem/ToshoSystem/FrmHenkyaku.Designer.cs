namespace ToshoSystem
{
    partial class FrmHenkyaku
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnClose = new System.Windows.Forms.Button();
            this.btnHenkyaku = new System.Windows.Forms.Button();
            this.btnKakuninIsbn = new System.Windows.Forms.Button();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(224, 151);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(199, 45);
            this.btnClose.TabIndex = 26;
            this.btnClose.Text = "閉じる";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnHenkyaku
            // 
            this.btnHenkyaku.Enabled = false;
            this.btnHenkyaku.Location = new System.Drawing.Point(19, 151);
            this.btnHenkyaku.Name = "btnHenkyaku";
            this.btnHenkyaku.Size = new System.Drawing.Size(199, 45);
            this.btnHenkyaku.TabIndex = 25;
            this.btnHenkyaku.Text = "返却";
            this.btnHenkyaku.UseVisualStyleBackColor = true;
            this.btnHenkyaku.Click += new System.EventHandler(this.btnHenkyaku_Click);
            // 
            // btnKakuninIsbn
            // 
            this.btnKakuninIsbn.Location = new System.Drawing.Point(766, 19);
            this.btnKakuninIsbn.Name = "btnKakuninIsbn";
            this.btnKakuninIsbn.Size = new System.Drawing.Size(199, 45);
            this.btnKakuninIsbn.TabIndex = 24;
            this.btnKakuninIsbn.Text = "図書の確認";
            this.btnKakuninIsbn.UseVisualStyleBackColor = true;
            this.btnKakuninIsbn.Click += new System.EventHandler(this.btnKakuninIsbn_Click);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(208, 81);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(595, 37);
            this.txtTitle.TabIndex = 23;
            // 
            // txtIsbn
            // 
            this.txtIsbn.Location = new System.Drawing.Point(208, 19);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.Size = new System.Drawing.Size(530, 37);
            this.txtIsbn.TabIndex = 22;
            this.txtIsbn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIsbn_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 31);
            this.label4.TabIndex = 21;
            this.label4.Text = "タイトル";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 31);
            this.label3.TabIndex = 20;
            this.label3.Text = "ISBNコード";
            // 
            // FrmHenkyaku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1031, 223);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnHenkyaku);
            this.Controls.Add(this.btnKakuninIsbn);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(7);
            this.Name = "FrmHenkyaku";
            this.Text = "図書の返却";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnHenkyaku;
        private System.Windows.Forms.Button btnKakuninIsbn;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
    }
}