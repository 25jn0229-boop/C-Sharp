namespace Kadai01
{
    partial class FrmAisatsu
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
            this.textShimei = new System.Windows.Forms.TextBox();
            this.txtAisatsu = new System.Windows.Forms.TextBox();
            this.btnSyoukyo = new System.Windows.Forms.Button();
            this.btnTojiru = new System.Windows.Forms.Button();
            this.btnHyoji = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "氏名";
            // 
            // textShimei
            // 
            this.textShimei.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.textShimei.Location = new System.Drawing.Point(146, 60);
            this.textShimei.Name = "textShimei";
            this.textShimei.Size = new System.Drawing.Size(412, 28);
            this.textShimei.TabIndex = 1;
            this.textShimei.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtAisatsu
            // 
            this.txtAisatsu.Location = new System.Drawing.Point(52, 122);
            this.txtAisatsu.Name = "txtAisatsu";
            this.txtAisatsu.ReadOnly = true;
            this.txtAisatsu.Size = new System.Drawing.Size(506, 28);
            this.txtAisatsu.TabIndex = 2;
            this.txtAisatsu.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // btnSyoukyo
            // 
            this.btnSyoukyo.Location = new System.Drawing.Point(214, 183);
            this.btnSyoukyo.Name = "btnSyoukyo";
            this.btnSyoukyo.Size = new System.Drawing.Size(162, 34);
            this.btnSyoukyo.TabIndex = 4;
            this.btnSyoukyo.Text = "挨拶の消去";
            this.btnSyoukyo.UseVisualStyleBackColor = true;
            this.btnSyoukyo.Click += new System.EventHandler(this.btnSyoukyo_Click);
            // 
            // btnTojiru
            // 
            this.btnTojiru.Location = new System.Drawing.Point(382, 183);
            this.btnTojiru.Name = "btnTojiru";
            this.btnTojiru.Size = new System.Drawing.Size(176, 34);
            this.btnTojiru.TabIndex = 5;
            this.btnTojiru.Text = "フォームを閉じる";
            this.btnTojiru.UseVisualStyleBackColor = true;
            this.btnTojiru.Click += new System.EventHandler(this.btnTojiru_Click);
            // 
            // btnHyoji
            // 
            this.btnHyoji.Location = new System.Drawing.Point(62, 183);
            this.btnHyoji.Name = "btnHyoji";
            this.btnHyoji.Size = new System.Drawing.Size(132, 34);
            this.btnHyoji.TabIndex = 6;
            this.btnHyoji.Text = "挨拶の表示";
            this.btnHyoji.UseVisualStyleBackColor = true;
            this.btnHyoji.Click += new System.EventHandler(this.btnHyoji_Click);
            // 
            // FrmAisatsu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(670, 266);
            this.Controls.Add(this.btnHyoji);
            this.Controls.Add(this.btnTojiru);
            this.Controls.Add(this.btnSyoukyo);
            this.Controls.Add(this.txtAisatsu);
            this.Controls.Add(this.textShimei);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FrmAisatsu";
            this.Text = "あいさつ";
            this.Load += new System.EventHandler(this.FrmAisatsu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textShimei;
        private System.Windows.Forms.TextBox txtAisatsu;
        private System.Windows.Forms.Button btnSyoukyo;
        private System.Windows.Forms.Button btnTojiru;
        private System.Windows.Forms.Button btnHyoji;
    }
}

