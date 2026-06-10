namespace ToshoSystem
{
    partial class FrmYoyakuTorikeshi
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
            this.btnYoyakuTorikeshi = new System.Windows.Forms.Button();
            this.dgvInfo = new System.Windows.Forms.DataGridView();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnKakunin = new System.Windows.Forms.Button();
            this.txtGakuName = new System.Windows.Forms.TextBox();
            this.txtGakuNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.isbn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.YoyakuDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(272, 547);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(177, 49);
            this.btnClose.TabIndex = 64;
            this.btnClose.Text = "閉じる";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnYoyakuTorikeshi
            // 
            this.btnYoyakuTorikeshi.Enabled = false;
            this.btnYoyakuTorikeshi.Location = new System.Drawing.Point(17, 547);
            this.btnYoyakuTorikeshi.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnYoyakuTorikeshi.Name = "btnYoyakuTorikeshi";
            this.btnYoyakuTorikeshi.Size = new System.Drawing.Size(173, 49);
            this.btnYoyakuTorikeshi.TabIndex = 63;
            this.btnYoyakuTorikeshi.Text = "予約の取消";
            this.btnYoyakuTorikeshi.UseVisualStyleBackColor = true;
            this.btnYoyakuTorikeshi.Click += new System.EventHandler(this.btnYoyakuTorikeshi_Click);
            // 
            // dgvInfo
            // 
            this.dgvInfo.AllowUserToAddRows = false;
            this.dgvInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInfo.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.isbn,
            this.title,
            this.YoyakuDate});
            this.dgvInfo.Location = new System.Drawing.Point(11, 124);
            this.dgvInfo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 51;
            this.dgvInfo.RowTemplate.Height = 21;
            this.dgvInfo.Size = new System.Drawing.Size(902, 315);
            this.dgvInfo.TabIndex = 62;
            this.dgvInfo.Click += new System.EventHandler(this.dgvInfo_Click);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(202, 500);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(461, 31);
            this.txtTitle.TabIndex = 60;
            // 
            // txtIsbn
            // 
            this.txtIsbn.Location = new System.Drawing.Point(202, 445);
            this.txtIsbn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.ReadOnly = true;
            this.txtIsbn.Size = new System.Drawing.Size(461, 31);
            this.txtIsbn.TabIndex = 59;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 500);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 24);
            this.label4.TabIndex = 58;
            this.label4.Text = "タイトル";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 445);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 24);
            this.label3.TabIndex = 57;
            this.label3.Text = "ISBNコード";
            // 
            // btnKakunin
            // 
            this.btnKakunin.Location = new System.Drawing.Point(416, 13);
            this.btnKakunin.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnKakunin.Name = "btnKakunin";
            this.btnKakunin.Size = new System.Drawing.Size(170, 39);
            this.btnKakunin.TabIndex = 56;
            this.btnKakunin.Text = "予約の確認";
            this.btnKakunin.UseVisualStyleBackColor = true;
            this.btnKakunin.Click += new System.EventHandler(this.btnKakunin_Click);
            // 
            // txtGakuName
            // 
            this.txtGakuName.Location = new System.Drawing.Point(141, 64);
            this.txtGakuName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGakuName.Name = "txtGakuName";
            this.txtGakuName.ReadOnly = true;
            this.txtGakuName.Size = new System.Drawing.Size(244, 31);
            this.txtGakuName.TabIndex = 55;
            // 
            // txtGakuNo
            // 
            this.txtGakuNo.Location = new System.Drawing.Point(141, 11);
            this.txtGakuNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGakuNo.Name = "txtGakuNo";
            this.txtGakuNo.Size = new System.Drawing.Size(244, 31);
            this.txtGakuNo.TabIndex = 54;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 24);
            this.label2.TabIndex = 53;
            this.label2.Text = "氏名";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 13);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 24);
            this.label1.TabIndex = 52;
            this.label1.Text = "学籍番号";
            // 
            // isbn
            // 
            this.isbn.DataPropertyName = "isbn";
            this.isbn.HeaderText = "ISBNコード";
            this.isbn.MinimumWidth = 6;
            this.isbn.Name = "isbn";
            // 
            // title
            // 
            this.title.DataPropertyName = "title";
            this.title.HeaderText = "タイトル";
            this.title.MinimumWidth = 6;
            this.title.Name = "title";
            // 
            // YoyakuDate
            // 
            this.YoyakuDate.DataPropertyName = "yoyakudate";
            this.YoyakuDate.HeaderText = "予約日時";
            this.YoyakuDate.Name = "YoyakuDate";
            // 
            // FrmYoyakuTorikeshi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 623);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnYoyakuTorikeshi);
            this.Controls.Add(this.dgvInfo);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnKakunin);
            this.Controls.Add(this.txtGakuName);
            this.Controls.Add(this.txtGakuNo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "FrmYoyakuTorikeshi";
            this.Text = "貸出予約の取消";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnYoyakuTorikeshi;
        private System.Windows.Forms.DataGridView dgvInfo;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnKakunin;
        private System.Windows.Forms.TextBox txtGakuName;
        private System.Windows.Forms.TextBox txtGakuNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridViewTextBoxColumn isbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn title;
        private System.Windows.Forms.DataGridViewTextBoxColumn YoyakuDate;
    }
}