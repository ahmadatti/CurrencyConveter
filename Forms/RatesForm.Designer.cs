namespace CurrencyConverter.Forms
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbDate = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.gridRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.gridRates)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblTitle.Location = new System.Drawing.Point(370, 22);
            this.lblTitle.Size = new System.Drawing.Size(400, 42);
            this.lblTitle.Text = "أسعار العملات اليومية";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.TabIndex = 0;
            this.lblDate.Name = "lblDate";
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblDate.Location = new System.Drawing.Point(690, 80);
            this.lblDate.Size = new System.Drawing.Size(80, 28);
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDate.TabIndex = 1;
            this.cmbDate.Name = "cmbDate";
            this.cmbDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.cmbDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDate.FormatString = "dd-MM-yyyy";
            this.cmbDate.FormattingEnabled = true;
            this.cmbDate.Location = new System.Drawing.Point(480, 80);
            this.cmbDate.Size = new System.Drawing.Size(200, 28);
            this.cmbDate.TabIndex = 2;
            this.cmbDate.SelectedIndexChanged += new System.EventHandler(this.cmbDate_SelectedIndexChanged);
            this.btnImport.Name = "btnImport";
            this.btnImport.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(107)))), ((int)(((byte)(160)))));
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(30, 76);
            this.btnImport.Size = new System.Drawing.Size(190, 36);
            this.btnImport.Text = "استيراد JSON";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.TabIndex = 3;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            this.gridRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colCode, this.colName, this.colRate });
            this.gridRates.Name = "gridRates";
            this.gridRates.AllowUserToAddRows = false;
            this.gridRates.AllowUserToDeleteRows = false;
            this.gridRates.AllowUserToResizeRows = false;
            this.gridRates.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(239)))), ((int)(((byte)(247)))));
            this.gridRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.gridRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridRates.BackgroundColor = System.Drawing.Color.White;
            this.gridRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridRates.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridRates.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(58)))), ((int)(((byte)(94)))));
            this.gridRates.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.gridRates.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(58)))), ((int)(((byte)(94)))));
            this.gridRates.ColumnHeadersHeight = 36;
            this.gridRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridRates.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gridRates.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(226)))), ((int)(((byte)(246)))));
            this.gridRates.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.gridRates.EnableHeadersVisualStyles = false;
            this.gridRates.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(216)))), ((int)(((byte)(224)))));
            this.gridRates.Location = new System.Drawing.Point(30, 122);
            this.gridRates.MultiSelect = false;
            this.gridRates.ReadOnly = true;
            this.gridRates.RowHeadersVisible = false;
            this.gridRates.RowTemplate.Height = 31;
            this.gridRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRates.Size = new System.Drawing.Size(740, 386);
            this.gridRates.TabIndex = 4;
            this.colCode.Name = "colCode";
            this.colCode.DataPropertyName = "Code";
            this.colCode.HeaderText = "الرمز";
            this.colCode.ReadOnly = true;
            this.colCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colName.Name = "colName";
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "العملة";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRate.Name = "colRate";
            this.colRate.DataPropertyName = "Rate";
            this.colRate.HeaderText = "لكل دولار";
            this.colRate.ReadOnly = true;
            this.colRate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRate.DefaultCellStyle.Format = "0.0000";
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblInfo.Location = new System.Drawing.Point(30, 515);
            this.lblInfo.Size = new System.Drawing.Size(740, 30);
            this.lblInfo.Text = "";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInfo.TabIndex = 5;
            this.openFileDialog.Filter = "JSON files (*.json)|*.json";
            this.openFileDialog.Multiselect = true;
            this.openFileDialog.Title = "اختيار ملفات الأسعار";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbDate);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.gridRates);
            this.Controls.Add(this.lblInfo);
            this.Name = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.gridRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbDate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.DataGridView gridRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}
