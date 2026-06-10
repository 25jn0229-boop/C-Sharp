namespace ToshoSystem
{
    partial class FrmKashidashi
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnKashiDashi = new System.Windows.Forms.Button();
            this.dgvInfo = new System.Windows.Forms.DataGridView();
            this.isbn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kashiDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yoteiDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnKakuninIsbn = new System.Windows.Forms.Button();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnKakunin = new System.Windows.Forms.Button();
            this.txtGakuName = new System.Windows.Forms.TextBox();
            this.txtGakuNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(190, 555);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(163, 49);
            this.btnClose.TabIndex = 51;
            this.btnClose.Text = "閉じる";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnKashiDashi
            // 
            this.btnKashiDashi.Location = new System.Drawing.Point(17, 555);
            this.btnKashiDashi.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnKashiDashi.Name = "btnKashiDashi";
            this.btnKashiDashi.Size = new System.Drawing.Size(144, 49);
            this.btnKashiDashi.TabIndex = 50;
            this.btnKashiDashi.Text = "貸出";
            this.btnKashiDashi.UseVisualStyleBackColor = true;
            this.btnKashiDashi.Click += new System.EventHandler(this.btnKashiDashi_Click);
            // 
            // dgvInfo
            // 
            this.dgvInfo.AllowUserToAddRows = false;
            this.dgvInfo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.isbn,
            this.title,
            this.kashiDate,
            this.yoteiDate});
            this.dgvInfo.Location = new System.Drawing.Point(11, 132);
            this.dgvInfo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 51;
            this.dgvInfo.RowTemplate.Height = 21;
            this.dgvInfo.Size = new System.Drawing.Size(902, 315);
            this.dgvInfo.TabIndex = 49;
            this.dgvInfo.AllowUserToAddRowsChanged += new System.EventHandler(this.dgvInfo_AllowUserToAddRowsChanged);
            // 
            // isbn
            // 
            this.isbn.DataPropertyName = "isbn";
            this.isbn.HeaderText = "ISBNコード";
            this.isbn.MinimumWidth = 6;
            this.isbn.Name = "isbn";
            this.isbn.Width = 148;
            // 
            // title
            // 
            this.title.DataPropertyName = "title";
            this.title.HeaderText = "タイトル";
            this.title.MinimumWidth = 6;
            this.title.Name = "title";
            this.title.Width = 109;
            // 
            // kashiDate
            // 
            this.kashiDate.DataPropertyName = "kashiDate";
            dataGridViewCellStyle1.Format = "d";
            dataGridViewCellStyle1.NullValue = null;
            this.kashiDate.DefaultCellStyle = dataGridViewCellStyle1;
            this.kashiDate.HeaderText = "貸出年月日";
            this.kashiDate.MinimumWidth = 6;
            this.kashiDate.Name = "kashiDate";
            this.kashiDate.Width = 158;
            // 
            // yoteiDate
            // 
            this.yoteiDate.DataPropertyName = "yoteiDate";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            this.yoteiDate.DefaultCellStyle = dataGridViewCellStyle2;
            this.yoteiDate.HeaderText = "返却予定日";
            this.yoteiDate.MinimumWidth = 6;
            this.yoteiDate.Name = "yoteiDate";
            this.yoteiDate.Width = 158;
            // 
            // btnKakuninIsbn
            // 
            this.btnKakuninIsbn.Location = new System.Drawing.Point(685, 454);
            this.btnKakuninIsbn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnKakuninIsbn.Name = "btnKakuninIsbn";
            this.btnKakuninIsbn.Size = new System.Drawing.Size(170, 41);
            this.btnKakuninIsbn.TabIndex = 48;
            this.btnKakuninIsbn.Text = "図書の確認";
            this.btnKakuninIsbn.UseVisualStyleBackColor = true;
            this.btnKakuninIsbn.Click += new System.EventHandler(this.btnKakuninIsbn_Click);
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(202, 508);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(461, 35);
            this.txtTitle.TabIndex = 47;
            // 
            // txtIsbn
            // 
            this.txtIsbn.Location = new System.Drawing.Point(202, 453);
            this.txtIsbn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.Size = new System.Drawing.Size(461, 35);
            this.txtIsbn.TabIndex = 46;
            this.txtIsbn.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIsbn_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 508);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 29);
            this.label4.TabIndex = 45;
            this.label4.Text = "タイトル";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 453);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 29);
            this.label3.TabIndex = 44;
            this.label3.Text = "ISBNコード";
            // 
            // btnKakunin
            // 
            this.btnKakunin.Location = new System.Drawing.Point(416, 21);
            this.btnKakunin.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnKakunin.Name = "btnKakunin";
            this.btnKakunin.Size = new System.Drawing.Size(170, 39);
            this.btnKakunin.TabIndex = 43;
            this.btnKakunin.Text = "学生の確認";
            this.btnKakunin.UseVisualStyleBackColor = true;
            this.btnKakunin.Click += new System.EventHandler(this.btnKakunin_Click);
            // 
            // txtGakuName
            // 
            this.txtGakuName.Location = new System.Drawing.Point(141, 72);
            this.txtGakuName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGakuName.Name = "txtGakuName";
            this.txtGakuName.ReadOnly = true;
            this.txtGakuName.Size = new System.Drawing.Size(244, 35);
            this.txtGakuName.TabIndex = 42;
            // 
            // txtGakuNo
            // 
            this.txtGakuNo.Location = new System.Drawing.Point(141, 19);
            this.txtGakuNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtGakuNo.Name = "txtGakuNo";
            this.txtGakuNo.Size = new System.Drawing.Size(244, 35);
            this.txtGakuNo.TabIndex = 41;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 72);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 29);
            this.label2.TabIndex = 40;
            this.label2.Text = "氏名";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 29);
            this.label1.TabIndex = 39;
            this.label1.Text = "学籍番号";
            // 
            // FrmKashidashi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 616);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnKashiDashi);
            this.Controls.Add(this.dgvInfo);
            this.Controls.Add(this.btnKakuninIsbn);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnKakunin);
            this.Controls.Add(this.txtGakuName);
            this.Controls.Add(this.txtGakuNo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 7, 6, 7);
            this.Name = "FrmKashidashi";
            this.Text = "図書の貸出";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnKashiDashi;
        private System.Windows.Forms.DataGridView dgvInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn isbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn title;
        private System.Windows.Forms.DataGridViewTextBoxColumn kashiDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn yoteiDate;
        private System.Windows.Forms.Button btnKakuninIsbn;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnKakunin;
        private System.Windows.Forms.TextBox txtGakuName;
        private System.Windows.Forms.TextBox txtGakuNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}