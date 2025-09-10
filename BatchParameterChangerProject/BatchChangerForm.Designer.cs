namespace BatchParameterChanger
{
    partial class BatchChangerForm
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
            this.dgvParams = new System.Windows.Forms.DataGridView();
            this.colParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNewValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkPerElement = new System.Windows.Forms.CheckBox();
            this.btnApply = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvParams
            // 
            this.dgvParams.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParams.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colParamName,
            this.colNewValue});
            this.dgvParams.Location = new System.Drawing.Point(10, 40);
            this.dgvParams.Name = "dgvParams";
            this.dgvParams.RowHeadersWidth = 51;
            this.dgvParams.RowTemplate.Height = 24;
            this.dgvParams.Size = new System.Drawing.Size(580, 300);
            this.dgvParams.TabIndex = 2;
            this.dgvParams.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvParams_CellContentClick);
            // 
            // colParamName
            // 
            this.colParamName.HeaderText = "Parameter Name";
            this.colParamName.MinimumWidth = 6;
            this.colParamName.Name = "colParamName";
            this.colParamName.Width = 260;
            // 
            // colNewValue
            // 
            this.colNewValue.HeaderText = "New Value";
            this.colNewValue.MinimumWidth = 6;
            this.colNewValue.Name = "colNewValue";
            this.colNewValue.Width = 260;
            // 
            // chkPerElement
            // 
            this.chkPerElement.AutoSize = true;
            this.chkPerElement.Location = new System.Drawing.Point(400, 350);
            this.chkPerElement.Name = "chkPerElement";
            this.chkPerElement.Size = new System.Drawing.Size(177, 19);
            this.chkPerElement.TabIndex = 3;
            this.chkPerElement.Text = "要素ごとにトランザクション";
            this.chkPerElement.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.chkPerElement.UseVisualStyleBackColor = true;
            this.chkPerElement.CheckedChanged += new System.EventHandler(this.chkPerElement_CheckedChanged);
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(27, 350);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 4;
            this.btnApply.Text = "適用";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // BatchChangerForm
            // 
            this.ClientSize = new System.Drawing.Size(582, 374);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.chkPerElement);
            this.Controls.Add(this.dgvParams);
            this.Name = "BatchChangerForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvParams)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtParamName;
        private System.Windows.Forms.TextBox txtNewValue;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.DataGridView dgvParams;
        private System.Windows.Forms.CheckBox chkPerElement;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParamName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNewValue;
       
    }
}