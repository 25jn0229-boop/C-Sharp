namespace Ensyu01
{
    partial class FrmName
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
            this.txtMyouji = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.btnHyoji = new System.Windows.Forms.Button();
            this.btnSyoukyo = new System.Windows.Forms.Button();
            this.btnTojiru = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "名字";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(52, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "名前";
            // 
            // txtMyouji
            // 
            this.txtMyouji.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtMyouji.Location = new System.Drawing.Point(139, 35);
            this.txtMyouji.Name = "txtMyouji";
            this.txtMyouji.Size = new System.Drawing.Size(169, 28);
            this.txtMyouji.TabIndex = 2;
            this.txtMyouji.TextChanged += new System.EventHandler(this.txtMyouji_TextChanged);
            // 
            // txtName
            // 
            this.txtName.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtName.Location = new System.Drawing.Point(139, 83);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(169, 28);
            this.txtName.TabIndex = 3;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(56, 141);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.ReadOnly = true;
            this.txtFullName.Size = new System.Drawing.Size(448, 28);
            this.txtFullName.TabIndex = 4;
            // 
            // btnHyoji
            // 
            this.btnHyoji.Location = new System.Drawing.Point(27, 197);
            this.btnHyoji.Name = "btnHyoji";
            this.btnHyoji.Size = new System.Drawing.Size(169, 50);
            this.btnHyoji.TabIndex = 5;
            this.btnHyoji.Text = "フルネームの表示";
            this.btnHyoji.UseVisualStyleBackColor = true;
            this.btnHyoji.Click += new System.EventHandler(this.btnHyoji_Click);
            // 
            // btnSyoukyo
            // 
            this.btnSyoukyo.Location = new System.Drawing.Point(222, 197);
            this.btnSyoukyo.Name = "btnSyoukyo";
            this.btnSyoukyo.Size = new System.Drawing.Size(169, 50);
            this.btnSyoukyo.TabIndex = 6;
            this.btnSyoukyo.Text = "すべて消去";
            this.btnSyoukyo.UseVisualStyleBackColor = true;
            this.btnSyoukyo.Click += new System.EventHandler(this.btnSyoukyo_Click);
            // 
            // btnTojiru
            // 
            this.btnTojiru.Location = new System.Drawing.Point(408, 197);
            this.btnTojiru.Name = "btnTojiru";
            this.btnTojiru.Size = new System.Drawing.Size(169, 50);
            this.btnTojiru.TabIndex = 7;
            this.btnTojiru.Text = "フォームを閉じる";
            this.btnTojiru.UseVisualStyleBackColor = true;
            this.btnTojiru.Click += new System.EventHandler(this.btnTojiru_Click);
            // 
            // FrmName
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 259);
            this.Controls.Add(this.btnTojiru);
            this.Controls.Add(this.btnSyoukyo);
            this.Controls.Add(this.btnHyoji);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtMyouji);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FrmName";
            this.Text = "名雨の入力と表示";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMyouji;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Button btnHyoji;
        private System.Windows.Forms.Button btnSyoukyo;
        private System.Windows.Forms.Button btnTojiru;
    }
}

