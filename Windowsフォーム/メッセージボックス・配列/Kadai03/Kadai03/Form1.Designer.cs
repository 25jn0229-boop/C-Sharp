namespace Kadai03
{
    partial class FrmSeisekiKakunin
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.txtSecond = new System.Windows.Forms.TextBox();
            this.txtThird = new System.Windows.Forms.TextBox();
            this.txtFirstScore = new System.Windows.Forms.TextBox();
            this.txtSecondScore = new System.Windows.Forms.TextBox();
            this.txtThirdScore = new System.Windows.Forms.TextBox();
            this.btnInput = new System.Windows.Forms.Button();
            this.btnScore = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "氏名";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "得点";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "1位";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 21);
            this.label4.TabIndex = 3;
            this.label4.Text = "2位";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "3位";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(97, 28);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(119, 28);
            this.txtName.TabIndex = 5;
            // 
            // txtScore
            // 
            this.txtScore.Location = new System.Drawing.Point(97, 68);
            this.txtScore.Name = "txtScore";
            this.txtScore.Size = new System.Drawing.Size(119, 28);
            this.txtScore.TabIndex = 6;
            // 
            // txtFirst
            // 
            this.txtFirst.Location = new System.Drawing.Point(97, 138);
            this.txtFirst.Name = "txtFirst";
            this.txtFirst.ReadOnly = true;
            this.txtFirst.Size = new System.Drawing.Size(119, 28);
            this.txtFirst.TabIndex = 7;
            // 
            // txtSecond
            // 
            this.txtSecond.Location = new System.Drawing.Point(97, 186);
            this.txtSecond.Name = "txtSecond";
            this.txtSecond.ReadOnly = true;
            this.txtSecond.Size = new System.Drawing.Size(119, 28);
            this.txtSecond.TabIndex = 8;
            // 
            // txtThird
            // 
            this.txtThird.Location = new System.Drawing.Point(97, 227);
            this.txtThird.Name = "txtThird";
            this.txtThird.ReadOnly = true;
            this.txtThird.Size = new System.Drawing.Size(119, 28);
            this.txtThird.TabIndex = 9;
            // 
            // txtFirstScore
            // 
            this.txtFirstScore.Location = new System.Drawing.Point(231, 138);
            this.txtFirstScore.Name = "txtFirstScore";
            this.txtFirstScore.ReadOnly = true;
            this.txtFirstScore.Size = new System.Drawing.Size(98, 28);
            this.txtFirstScore.TabIndex = 10;
            // 
            // txtSecondScore
            // 
            this.txtSecondScore.Location = new System.Drawing.Point(231, 186);
            this.txtSecondScore.Name = "txtSecondScore";
            this.txtSecondScore.ReadOnly = true;
            this.txtSecondScore.Size = new System.Drawing.Size(98, 28);
            this.txtSecondScore.TabIndex = 11;
            // 
            // txtThirdScore
            // 
            this.txtThirdScore.Location = new System.Drawing.Point(231, 227);
            this.txtThirdScore.Name = "txtThirdScore";
            this.txtThirdScore.ReadOnly = true;
            this.txtThirdScore.Size = new System.Drawing.Size(98, 28);
            this.txtThirdScore.TabIndex = 12;
            // 
            // btnInput
            // 
            this.btnInput.Location = new System.Drawing.Point(231, 26);
            this.btnInput.Name = "btnInput";
            this.btnInput.Size = new System.Drawing.Size(98, 30);
            this.btnInput.TabIndex = 13;
            this.btnInput.Text = "入力";
            this.btnInput.UseVisualStyleBackColor = true;
            this.btnInput.Click += new System.EventHandler(this.btnInput_Click);
            // 
            // btnScore
            // 
            this.btnScore.Location = new System.Drawing.Point(231, 66);
            this.btnScore.Name = "btnScore";
            this.btnScore.Size = new System.Drawing.Size(98, 30);
            this.btnScore.TabIndex = 14;
            this.btnScore.Text = "リセット";
            this.btnScore.UseVisualStyleBackColor = true;
            this.btnScore.Click += new System.EventHandler(this.btnScore_Click);
            // 
            // FrmSeisekiKakunin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 293);
            this.Controls.Add(this.btnScore);
            this.Controls.Add(this.btnInput);
            this.Controls.Add(this.txtThirdScore);
            this.Controls.Add(this.txtSecondScore);
            this.Controls.Add(this.txtFirstScore);
            this.Controls.Add(this.txtThird);
            this.Controls.Add(this.txtSecond);
            this.Controls.Add(this.txtFirst);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FrmSeisekiKakunin";
            this.Text = "成績管理";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtScore;
        private System.Windows.Forms.TextBox txtFirst;
        private System.Windows.Forms.TextBox txtSecond;
        private System.Windows.Forms.TextBox txtThird;
        private System.Windows.Forms.TextBox txtFirstScore;
        private System.Windows.Forms.TextBox txtSecondScore;
        private System.Windows.Forms.TextBox txtThirdScore;
        private System.Windows.Forms.Button btnInput;
        private System.Windows.Forms.Button btnScore;
    }
}

