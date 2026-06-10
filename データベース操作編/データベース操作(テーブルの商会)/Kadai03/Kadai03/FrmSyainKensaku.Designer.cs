namespace Kadai03
{
    partial class FrmSyainKensaku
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
            this.txtShikakuNo = new System.Windows.Forms.TextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.dgvSyain = new System.Windows.Forms.DataGridView();
            this.syainNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.syainName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.syutokuDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSyain)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "資格番号";
            // 
            // txtShikakuNo
            // 
            this.txtShikakuNo.Location = new System.Drawing.Point(161, 12);
            this.txtShikakuNo.Name = "txtShikakuNo";
            this.txtShikakuNo.Size = new System.Drawing.Size(212, 39);
            this.txtShikakuNo.TabIndex = 1;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(397, 14);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(125, 37);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "表示";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // dgvSyain
            // 
            this.dgvSyain.AllowUserToAddRows = false;
            this.dgvSyain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSyain.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvSyain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSyain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.syainNo,
            this.syainName,
            this.syutokuDate});
            this.dgvSyain.Location = new System.Drawing.Point(18, 67);
            this.dgvSyain.Name = "dgvSyain";
            this.dgvSyain.RowHeadersWidth = 51;
            this.dgvSyain.RowTemplate.Height = 21;
            this.dgvSyain.Size = new System.Drawing.Size(637, 488);
            this.dgvSyain.TabIndex = 3;
            // 
            // syainNo
            // 
            this.syainNo.DataPropertyName = "syainNo";
            this.syainNo.HeaderText = "社員番号";
            this.syainNo.MinimumWidth = 6;
            this.syainNo.Name = "syainNo";
            // 
            // syainName
            // 
            this.syainName.DataPropertyName = "syainName";
            this.syainName.HeaderText = "社員名";
            this.syainName.MinimumWidth = 6;
            this.syainName.Name = "syainName";
            // 
            // syutokuDate
            // 
            this.syutokuDate.DataPropertyName = "syutokuDate";
            this.syutokuDate.HeaderText = "取得年月日";
            this.syutokuDate.MinimumWidth = 6;
            this.syutokuDate.Name = "syutokuDate";
            // 
            // FrmSyainKensaku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(17F, 33F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(667, 616);
            this.Controls.Add(this.dgvSyain);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.txtShikakuNo);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("MS UI Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Margin = new System.Windows.Forms.Padding(8);
            this.Name = "FrmSyainKensaku";
            this.Text = "資格取得者検索";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSyain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtShikakuNo;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.DataGridView dgvSyain;
        private System.Windows.Forms.DataGridViewTextBoxColumn syainNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn syainName;
        private System.Windows.Forms.DataGridViewTextBoxColumn syutokuDate;
    }
}

