namespace Kadai02
{
    partial class FrmShikakuHenko
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtShikakuNo = new System.Windows.Forms.TextBox();
            this.txtTeate = new System.Windows.Forms.TextBox();
            this.txtShikakuName = new System.Windows.Forms.TextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "資格番号";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "資格名";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 162);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 29);
            this.label3.TabIndex = 2;
            this.label3.Text = "資格手当";
            // 
            // txtShikakuNo
            // 
            this.txtShikakuNo.Location = new System.Drawing.Point(166, 29);
            this.txtShikakuNo.Name = "txtShikakuNo";
            this.txtShikakuNo.Size = new System.Drawing.Size(122, 36);
            this.txtShikakuNo.TabIndex = 3;
            // 
            // txtTeate
            // 
            this.txtTeate.Location = new System.Drawing.Point(166, 162);
            this.txtTeate.Name = "txtTeate";
            this.txtTeate.Size = new System.Drawing.Size(122, 36);
            this.txtTeate.TabIndex = 4;
            // 
            // txtShikakuName
            // 
            this.txtShikakuName.Location = new System.Drawing.Point(166, 94);
            this.txtShikakuName.Name = "txtShikakuName";
            this.txtShikakuName.ReadOnly = true;
            this.txtShikakuName.Size = new System.Drawing.Size(282, 36);
            this.txtShikakuName.TabIndex = 5;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(308, 29);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(122, 36);
            this.btnShow.TabIndex = 6;
            this.btnShow.Text = "表示";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(38, 218);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 36);
            this.button2.TabIndex = 7;
            this.button2.Text = "変更";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FrmShikakuHenko
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 278);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.txtShikakuName);
            this.Controls.Add(this.txtTeate);
            this.Controls.Add(this.txtShikakuNo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.Name = "FrmShikakuHenko";
            this.Text = "資格手当変更";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtShikakuNo;
        private System.Windows.Forms.TextBox txtTeate;
        private System.Windows.Forms.TextBox txtShikakuName;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button button2;
    }
}

