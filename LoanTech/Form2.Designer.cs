namespace LoanTech
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.details = new System.Windows.Forms.DataGridView();
            this.back = new System.Windows.Forms.Label();
            this.databaseDataSet4 = new LoanTech.databaseDataSet4();
            this.loanInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.loanInfoTableAdapter = new LoanTech.databaseDataSet4TableAdapters.loanInfoTableAdapter();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.interestDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.modeOfPaymentDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.durationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loanStartDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loanEndDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalLoanAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountToPaidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.profitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.details)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanInfoBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(470, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(326, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Borrower\'s Details";
            // 
            // details
            // 
            this.details.AllowUserToAddRows = false;
            this.details.AllowUserToDeleteRows = false;
            this.details.AutoGenerateColumns = false;
            this.details.BackgroundColor = System.Drawing.Color.White;
            this.details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.details.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn,
            this.interestDataGridViewTextBoxColumn,
            this.modeOfPaymentDataGridViewTextBoxColumn,
            this.durationDataGridViewTextBoxColumn,
            this.loanStartDateDataGridViewTextBoxColumn,
            this.loanEndDateDataGridViewTextBoxColumn,
            this.totalLoanAmountDataGridViewTextBoxColumn,
            this.amountToPaidDataGridViewTextBoxColumn,
            this.profitDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn});
            this.details.DataSource = this.loanInfoBindingSource;
            this.details.Location = new System.Drawing.Point(13, 219);
            this.details.Name = "details";
            this.details.ReadOnly = true;
            this.details.RowHeadersWidth = 62;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.details.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.details.RowTemplate.Height = 28;
            this.details.Size = new System.Drawing.Size(1216, 470);
            this.details.TabIndex = 1;
            // 
            // back
            // 
            this.back.AutoSize = true;
            this.back.BackColor = System.Drawing.Color.Firebrick;
            this.back.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.Color.White;
            this.back.Location = new System.Drawing.Point(1195, 9);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(34, 32);
            this.back.TabIndex = 9;
            this.back.Text = "X";
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // databaseDataSet4
            // 
            this.databaseDataSet4.DataSetName = "databaseDataSet4";
            this.databaseDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // loanInfoBindingSource
            // 
            this.loanInfoBindingSource.DataMember = "loanInfo";
            this.loanInfoBindingSource.DataSource = this.databaseDataSet4;
            // 
            // loanInfoTableAdapter
            // 
            this.loanInfoTableAdapter.ClearBeforeFill = true;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            this.nameDataGridViewTextBoxColumn.Width = 150;
            // 
            // amountDataGridViewTextBoxColumn
            // 
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "Amount";
            this.amountDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 150;
            // 
            // interestDataGridViewTextBoxColumn
            // 
            this.interestDataGridViewTextBoxColumn.DataPropertyName = "Interest";
            this.interestDataGridViewTextBoxColumn.HeaderText = "Interest";
            this.interestDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.interestDataGridViewTextBoxColumn.Name = "interestDataGridViewTextBoxColumn";
            this.interestDataGridViewTextBoxColumn.ReadOnly = true;
            this.interestDataGridViewTextBoxColumn.Width = 150;
            // 
            // modeOfPaymentDataGridViewTextBoxColumn
            // 
            this.modeOfPaymentDataGridViewTextBoxColumn.DataPropertyName = "ModeOfPayment";
            this.modeOfPaymentDataGridViewTextBoxColumn.HeaderText = "ModeOfPayment";
            this.modeOfPaymentDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.modeOfPaymentDataGridViewTextBoxColumn.Name = "modeOfPaymentDataGridViewTextBoxColumn";
            this.modeOfPaymentDataGridViewTextBoxColumn.ReadOnly = true;
            this.modeOfPaymentDataGridViewTextBoxColumn.Width = 150;
            // 
            // durationDataGridViewTextBoxColumn
            // 
            this.durationDataGridViewTextBoxColumn.DataPropertyName = "Duration";
            this.durationDataGridViewTextBoxColumn.HeaderText = "Duration";
            this.durationDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.durationDataGridViewTextBoxColumn.Name = "durationDataGridViewTextBoxColumn";
            this.durationDataGridViewTextBoxColumn.ReadOnly = true;
            this.durationDataGridViewTextBoxColumn.Width = 150;
            // 
            // loanStartDateDataGridViewTextBoxColumn
            // 
            this.loanStartDateDataGridViewTextBoxColumn.DataPropertyName = "LoanStartDate";
            this.loanStartDateDataGridViewTextBoxColumn.HeaderText = "LoanStartDate";
            this.loanStartDateDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.loanStartDateDataGridViewTextBoxColumn.Name = "loanStartDateDataGridViewTextBoxColumn";
            this.loanStartDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.loanStartDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // loanEndDateDataGridViewTextBoxColumn
            // 
            this.loanEndDateDataGridViewTextBoxColumn.DataPropertyName = "LoanEndDate";
            this.loanEndDateDataGridViewTextBoxColumn.HeaderText = "LoanEndDate";
            this.loanEndDateDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.loanEndDateDataGridViewTextBoxColumn.Name = "loanEndDateDataGridViewTextBoxColumn";
            this.loanEndDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.loanEndDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // totalLoanAmountDataGridViewTextBoxColumn
            // 
            this.totalLoanAmountDataGridViewTextBoxColumn.DataPropertyName = "TotalLoanAmount";
            this.totalLoanAmountDataGridViewTextBoxColumn.HeaderText = "TotalLoanAmount";
            this.totalLoanAmountDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.totalLoanAmountDataGridViewTextBoxColumn.Name = "totalLoanAmountDataGridViewTextBoxColumn";
            this.totalLoanAmountDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalLoanAmountDataGridViewTextBoxColumn.Width = 150;
            // 
            // amountToPaidDataGridViewTextBoxColumn
            // 
            this.amountToPaidDataGridViewTextBoxColumn.DataPropertyName = "AmountToPaid";
            this.amountToPaidDataGridViewTextBoxColumn.HeaderText = "AmountToPaid";
            this.amountToPaidDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.amountToPaidDataGridViewTextBoxColumn.Name = "amountToPaidDataGridViewTextBoxColumn";
            this.amountToPaidDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountToPaidDataGridViewTextBoxColumn.Width = 150;
            // 
            // profitDataGridViewTextBoxColumn
            // 
            this.profitDataGridViewTextBoxColumn.DataPropertyName = "Profit";
            this.profitDataGridViewTextBoxColumn.HeaderText = "Profit";
            this.profitDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.profitDataGridViewTextBoxColumn.Name = "profitDataGridViewTextBoxColumn";
            this.profitDataGridViewTextBoxColumn.ReadOnly = true;
            this.profitDataGridViewTextBoxColumn.Width = 150;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.ReadOnly = true;
            this.statusDataGridViewTextBoxColumn.Width = 150;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1238, 701);
            this.Controls.Add(this.back);
            this.Controls.Add(this.details);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.details)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanInfoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView details;
        private System.Windows.Forms.Label back;
        private databaseDataSet4 databaseDataSet4;
        private System.Windows.Forms.BindingSource loanInfoBindingSource;
        private databaseDataSet4TableAdapters.loanInfoTableAdapter loanInfoTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn interestDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn modeOfPaymentDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn durationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loanStartDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loanEndDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalLoanAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountToPaidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn profitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
    }
}