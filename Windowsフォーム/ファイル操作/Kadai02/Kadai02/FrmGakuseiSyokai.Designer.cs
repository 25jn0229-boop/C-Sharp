namespace Kadai02
{
    partial class FrmGakuseiSyokai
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
            this.txtStudentNumber = new System.Windows.Forms.TextBox();
            this.txtHometown = new System.Windows.Forms.TextBox();
            this.txtGender = new System.Windows.Forms.TextBox();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.btnNextStudent = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(84, 65);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "学籍番号";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(84, 124);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "氏名";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(84, 185);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "性別";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(84, 242);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "出身地";
            // 
            // txtStudentNumber
            // 
            this.txtStudentNumber.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtStudentNumber.Location = new System.Drawing.Point(226, 65);
            this.txtStudentNumber.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtStudentNumber.Name = "txtStudentNumber";
            this.txtStudentNumber.ReadOnly = true;
            this.txtStudentNumber.Size = new System.Drawing.Size(199, 31);
            this.txtStudentNumber.TabIndex = 4;
            // 
            // txtHometown
            // 
            this.txtHometown.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtHometown.Location = new System.Drawing.Point(226, 242);
            this.txtHometown.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtHometown.Name = "txtHometown";
            this.txtHometown.ReadOnly = true;
            this.txtHometown.Size = new System.Drawing.Size(199, 31);
            this.txtHometown.TabIndex = 5;
            // 
            // txtGender
            // 
            this.txtGender.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtGender.Location = new System.Drawing.Point(226, 185);
            this.txtGender.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtGender.Name = "txtGender";
            this.txtGender.ReadOnly = true;
            this.txtGender.Size = new System.Drawing.Size(199, 31);
            this.txtGender.TabIndex = 6;
            // 
            // txtStudentName
            // 
            this.txtStudentName.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.txtStudentName.Location = new System.Drawing.Point(226, 124);
            this.txtStudentName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.ReadOnly = true;
            this.txtStudentName.Size = new System.Drawing.Size(199, 31);
            this.txtStudentName.TabIndex = 7;
            // 
            // btnNextStudent
            // 
            this.btnNextStudent.Location = new System.Drawing.Point(150, 305);
            this.btnNextStudent.Name = "btnNextStudent";
            this.btnNextStudent.Size = new System.Drawing.Size(245, 49);
            this.btnNextStudent.TabIndex = 8;
            this.btnNextStudent.Text = "次の学生を表示";
            this.btnNextStudent.UseVisualStyleBackColor = true;
            this.btnNextStudent.Click += new System.EventHandler(this.btnNextStudent_Click);
            // 
            // FrmGakuseiSyokai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(537, 411);
            this.Controls.Add(this.btnNextStudent);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.txtGender);
            this.Controls.Add(this.txtHometown);
            this.Controls.Add(this.txtStudentNumber);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.Name = "FrmGakuseiSyokai";
            this.Text = "学生照会";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmGakuseiSyokai_FormClosing);
            this.Load += new System.EventHandler(this.FrmGakuseiSyokai_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.TextBox txtHometown;
        private System.Windows.Forms.TextBox txtGender;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.Button btnNextStudent;
    }
}

