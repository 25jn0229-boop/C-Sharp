namespace ToshoSystem
{
    partial class FrmYoyaku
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
            this.btnYoyaku = new System.Windows.Forms.Button();
            this.btnKakunin = new System.Windows.Forms.Button();
            this.txtGakuName = new System.Windows.Forms.TextBox();
            this.txtGakuNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnKensaku = new System.Windows.Forms.Button();
            this.txtTitleKensaku = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvInfo = new System.Windows.Forms.DataGridView();
            this.isbn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.writer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.publisher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtIsYoyaku = new System.Windows.Forms.TextBox();
            this.txtPublisher = new System.Windows.Forms.TextBox();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtIsbn = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(224, 674);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(187, 43);
            this.btnClose.TabIndex = 77;
            this.btnClose.Text = "閉じる";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnYoyaku
            // 
            this.btnYoyaku.Enabled = false;
            this.btnYoyaku.Location = new System.Drawing.Point(31, 674);
            this.btnYoyaku.Name = "btnYoyaku";
            this.btnYoyaku.Size = new System.Drawing.Size(187, 43);
            this.btnYoyaku.TabIndex = 76;
            this.btnYoyaku.Text = "予約";
            this.btnYoyaku.UseVisualStyleBackColor = true;
            this.btnYoyaku.Click += new System.EventHandler(this.btnYoyaku_Click);
            // 
            // btnKakunin
            // 
            this.btnKakunin.Location = new System.Drawing.Point(566, 580);
            this.btnKakunin.Name = "btnKakunin";
            this.btnKakunin.Size = new System.Drawing.Size(187, 46);
            this.btnKakunin.TabIndex = 75;
            this.btnKakunin.Text = "学生の確認";
            this.btnKakunin.UseVisualStyleBackColor = true;
            this.btnKakunin.Click += new System.EventHandler(this.btnKakunin_Click);
            // 
            // txtGakuName
            // 
            this.txtGakuName.Location = new System.Drawing.Point(157, 624);
            this.txtGakuName.Name = "txtGakuName";
            this.txtGakuName.ReadOnly = true;
            this.txtGakuName.Size = new System.Drawing.Size(403, 32);
            this.txtGakuName.TabIndex = 74;
            // 
            // txtGakuNo
            // 
            this.txtGakuNo.Location = new System.Drawing.Point(157, 580);
            this.txtGakuNo.Name = "txtGakuNo";
            this.txtGakuNo.Size = new System.Drawing.Size(403, 32);
            this.txtGakuNo.TabIndex = 73;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 624);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 26);
            this.label2.TabIndex = 72;
            this.label2.Text = "氏名";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 583);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 26);
            this.label1.TabIndex = 71;
            this.label1.Text = "学生番号";
            // 
            // btnKensaku
            // 
            this.btnKensaku.Location = new System.Drawing.Point(648, 16);
            this.btnKensaku.Name = "btnKensaku";
            this.btnKensaku.Size = new System.Drawing.Size(199, 40);
            this.btnKensaku.TabIndex = 65;
            this.btnKensaku.Text = "検索";
            this.btnKensaku.UseVisualStyleBackColor = true;
            this.btnKensaku.Click += new System.EventHandler(this.btnKensaku_Click);
            // 
            // txtTitleKensaku
            // 
            this.txtTitleKensaku.Location = new System.Drawing.Point(278, 18);
            this.txtTitleKensaku.Name = "txtTitleKensaku";
            this.txtTitleKensaku.Size = new System.Drawing.Size(364, 32);
            this.txtTitleKensaku.TabIndex = 64;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(23, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(197, 26);
            this.label7.TabIndex = 63;
            this.label7.Text = "図書のタイトル(一部)";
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
            this.writer,
            this.publisher});
            this.dgvInfo.Location = new System.Drawing.Point(26, 72);
            this.dgvInfo.Name = "dgvInfo";
            this.dgvInfo.RowHeadersWidth = 51;
            this.dgvInfo.RowTemplate.Height = 21;
            this.dgvInfo.Size = new System.Drawing.Size(821, 257);
            this.dgvInfo.TabIndex = 62;
            this.dgvInfo.Click += new System.EventHandler(this.dgvInfo_Click);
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
            // writer
            // 
            this.writer.DataPropertyName = "writer";
            this.writer.HeaderText = "著者";
            this.writer.MinimumWidth = 6;
            this.writer.Name = "writer";
            // 
            // publisher
            // 
            this.publisher.DataPropertyName = "publisher";
            this.publisher.HeaderText = "出版社";
            this.publisher.MinimumWidth = 6;
            this.publisher.Name = "publisher";
            // 
            // txtIsYoyaku
            // 
            this.txtIsYoyaku.Location = new System.Drawing.Point(27, 525);
            this.txtIsYoyaku.Name = "txtIsYoyaku";
            this.txtIsYoyaku.ReadOnly = true;
            this.txtIsYoyaku.Size = new System.Drawing.Size(560, 32);
            this.txtIsYoyaku.TabIndex = 86;
            // 
            // txtPublisher
            // 
            this.txtPublisher.Location = new System.Drawing.Point(131, 480);
            this.txtPublisher.Name = "txtPublisher";
            this.txtPublisher.ReadOnly = true;
            this.txtPublisher.Size = new System.Drawing.Size(560, 32);
            this.txtPublisher.TabIndex = 85;
            // 
            // txtAuthor
            // 
            this.txtAuthor.Location = new System.Drawing.Point(131, 435);
            this.txtAuthor.Name = "txtAuthor";
            this.txtAuthor.ReadOnly = true;
            this.txtAuthor.Size = new System.Drawing.Size(560, 32);
            this.txtAuthor.TabIndex = 84;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 483);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 26);
            this.label5.TabIndex = 83;
            this.label5.Text = "出版社";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 441);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 26);
            this.label6.TabIndex = 82;
            this.label6.Text = "著者";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(131, 392);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.ReadOnly = true;
            this.txtTitle.Size = new System.Drawing.Size(560, 32);
            this.txtTitle.TabIndex = 81;
            // 
            // txtIsbn
            // 
            this.txtIsbn.Location = new System.Drawing.Point(172, 348);
            this.txtIsbn.Name = "txtIsbn";
            this.txtIsbn.ReadOnly = true;
            this.txtIsbn.Size = new System.Drawing.Size(519, 32);
            this.txtIsbn.TabIndex = 80;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(25, 398);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 26);
            this.label8.TabIndex = 79;
            this.label8.Text = "タイトル";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(25, 348);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 26);
            this.label9.TabIndex = 78;
            this.label9.Text = "ISBNコード";
            // 
            // FrmYoyaku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(859, 727);
            this.Controls.Add(this.txtIsYoyaku);
            this.Controls.Add(this.txtPublisher);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtIsbn);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnYoyaku);
            this.Controls.Add(this.btnKakunin);
            this.Controls.Add(this.txtGakuName);
            this.Controls.Add(this.txtGakuNo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnKensaku);
            this.Controls.Add(this.txtTitleKensaku);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dgvInfo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmYoyaku";
            this.Text = "貸出予約";
            ((System.ComponentModel.ISupportInitialize)(this.dgvInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnYoyaku;
        private System.Windows.Forms.Button btnKakunin;
        private System.Windows.Forms.TextBox txtGakuName;
        private System.Windows.Forms.TextBox txtGakuNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKensaku;
        private System.Windows.Forms.TextBox txtTitleKensaku;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvInfo;
        private System.Windows.Forms.TextBox txtIsYoyaku;
        private System.Windows.Forms.TextBox txtPublisher;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn isbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn title;
        private System.Windows.Forms.DataGridViewTextBoxColumn writer;
        private System.Windows.Forms.DataGridViewTextBoxColumn publisher;
    }
}