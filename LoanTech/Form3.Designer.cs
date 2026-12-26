namespace LoanTech
{
    partial class Form3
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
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
            this.loanInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.databaseDataSet1 = new LoanTech.databaseDataSet1();
            this.loanInfoTableAdapter = new LoanTech.databaseDataSet1TableAdapters.loanInfoTableAdapter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.aprrove = new System.Windows.Forms.Button();
            this.deny = new System.Windows.Forms.Button();
            this.name = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pagename = new System.Windows.Forms.Label();
            this.file = new System.Windows.Forms.Label();
            this.outbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.dataGridView1.DataSource = this.loanInfoBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(13, 254);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1185, 402);
            this.dataGridView1.TabIndex = 0;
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
            // loanInfoBindingSource
            // 
            this.loanInfoBindingSource.DataMember = "loanInfo";
            this.loanInfoBindingSource.DataSource = this.databaseDataSet1;
            // 
            // databaseDataSet1
            // 
            this.databaseDataSet1.DataSetName = "databaseDataSet1";
            this.databaseDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // loanInfoTableAdapter
            // 
            this.loanInfoTableAdapter.ClearBeforeFill = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.aprrove);
            this.groupBox1.Controls.Add(this.deny);
            this.groupBox1.Controls.Add(this.name);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(13, 139);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1185, 100);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // aprrove
            // 
            this.aprrove.BackColor = System.Drawing.Color.Chartreuse;
            this.aprrove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aprrove.Location = new System.Drawing.Point(867, 35);
            this.aprrove.Name = "aprrove";
            this.aprrove.Size = new System.Drawing.Size(209, 39);
            this.aprrove.TabIndex = 3;
            this.aprrove.Text = "APPROVE";
            this.aprrove.UseVisualStyleBackColor = false;
            this.aprrove.Click += new System.EventHandler(this.aprrove_Click);
            // 
            // deny
            // 
            this.deny.BackColor = System.Drawing.Color.Chartreuse;
            this.deny.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deny.Location = new System.Drawing.Point(698, 35);
            this.deny.Name = "deny";
            this.deny.Size = new System.Drawing.Size(145, 39);
            this.deny.TabIndex = 2;
            this.deny.Text = "DENY";
            this.deny.UseVisualStyleBackColor = false;
            this.deny.Click += new System.EventHandler(this.deny_Click);
            // 
            // name
            // 
            this.name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.Location = new System.Drawing.Point(173, 35);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(286, 39);
            this.name.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(49, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Name";
            // 
            // pagename
            // 
            this.pagename.AutoSize = true;
            this.pagename.Font = new System.Drawing.Font("Arial Rounded MT Bold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pagename.ForeColor = System.Drawing.Color.White;
            this.pagename.Location = new System.Drawing.Point(327, 9);
            this.pagename.Name = "pagename";
            this.pagename.Size = new System.Drawing.Size(604, 51);
            this.pagename.TabIndex = 2;
            this.pagename.Text = "Loan Approval/Denial Page";
            // 
            // file
            // 
            this.file.AutoSize = true;
            this.file.BackColor = System.Drawing.Color.PaleTurquoise;
            this.file.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.file.ForeColor = System.Drawing.Color.Black;
            this.file.Location = new System.Drawing.Point(540, 90);
            this.file.Name = "file";
            this.file.Size = new System.Drawing.Size(139, 32);
            this.file.TabIndex = 3;
            this.file.Text = "Loan File";
            this.file.Click += new System.EventHandler(this.file_Click);
            // 
            // outbtn
            // 
            this.outbtn.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.outbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outbtn.Location = new System.Drawing.Point(1053, 9);
            this.outbtn.Name = "outbtn";
            this.outbtn.Size = new System.Drawing.Size(145, 51);
            this.outbtn.TabIndex = 4;
            this.outbtn.Text = "Log Out";
            this.outbtn.UseVisualStyleBackColor = false;
            this.outbtn.Click += new System.EventHandler(this.outbtn_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1210, 668);
            this.Controls.Add(this.outbtn);
            this.Controls.Add(this.file);
            this.Controls.Add(this.pagename);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.databaseDataSet1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private databaseDataSet1 databaseDataSet1;
        private System.Windows.Forms.BindingSource loanInfoBindingSource;
        private databaseDataSet1TableAdapters.loanInfoTableAdapter loanInfoTableAdapter;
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button aprrove;
        private System.Windows.Forms.Button deny;
        private System.Windows.Forms.TextBox name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label pagename;
        private System.Windows.Forms.Label file;
        private System.Windows.Forms.Button outbtn;
    }
}