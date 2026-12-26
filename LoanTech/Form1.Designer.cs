namespace LoanTech
{
    partial class Form1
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
            this.username = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.loanForm = new System.Windows.Forms.GroupBox();
            this.clear = new System.Windows.Forms.Button();
            this.dateStart = new System.Windows.Forms.DateTimePicker();
            this.duration = new System.Windows.Forms.ComboBox();
            this.modeOfpayment = new System.Windows.Forms.ComboBox();
            this.interest = new System.Windows.Forms.ComboBox();
            this.name = new System.Windows.Forms.TextBox();
            this.amount = new System.Windows.Forms.TextBox();
            this.submit = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Label();
            this.loanForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // username
            // 
            this.username.AutoSize = true;
            this.username.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username.Location = new System.Drawing.Point(34, 40);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(93, 32);
            this.username.TabIndex = 0;
            this.username.Text = "Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 204);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Interest";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 32);
            this.label2.TabIndex = 2;
            this.label2.Text = "Amount";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(36, 289);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(250, 32);
            this.label3.TabIndex = 3;
            this.label3.Text = "Mode of Payment";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(34, 371);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(258, 32);
            this.label4.TabIndex = 4;
            this.label4.Text = "Duration(Month/s)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(36, 455);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(227, 32);
            this.label5.TabIndex = 5;
            this.label5.Text = "Loan Start Date";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(22, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(252, 51);
            this.label6.TabIndex = 6;
            this.label6.Text = "Loan Form";
            // 
            // loanForm
            // 
            this.loanForm.BackColor = System.Drawing.Color.OldLace;
            this.loanForm.Controls.Add(this.clear);
            this.loanForm.Controls.Add(this.dateStart);
            this.loanForm.Controls.Add(this.duration);
            this.loanForm.Controls.Add(this.modeOfpayment);
            this.loanForm.Controls.Add(this.interest);
            this.loanForm.Controls.Add(this.name);
            this.loanForm.Controls.Add(this.amount);
            this.loanForm.Controls.Add(this.submit);
            this.loanForm.Controls.Add(this.username);
            this.loanForm.Controls.Add(this.label2);
            this.loanForm.Controls.Add(this.label5);
            this.loanForm.Controls.Add(this.label1);
            this.loanForm.Controls.Add(this.label4);
            this.loanForm.Controls.Add(this.label3);
            this.loanForm.Location = new System.Drawing.Point(12, 94);
            this.loanForm.Name = "loanForm";
            this.loanForm.Size = new System.Drawing.Size(720, 596);
            this.loanForm.TabIndex = 7;
            this.loanForm.TabStop = false;
            // 
            // clear
            // 
            this.clear.BackColor = System.Drawing.Color.Cyan;
            this.clear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear.Location = new System.Drawing.Point(370, 526);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(188, 46);
            this.clear.TabIndex = 15;
            this.clear.Text = "Clear";
            this.clear.UseVisualStyleBackColor = false;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // dateStart
            // 
            this.dateStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateStart.Location = new System.Drawing.Point(298, 450);
            this.dateStart.Name = "dateStart";
            this.dateStart.Size = new System.Drawing.Size(381, 39);
            this.dateStart.TabIndex = 8;
            // 
            // duration
            // 
            this.duration.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.duration.FormattingEnabled = true;
            this.duration.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.duration.Location = new System.Drawing.Point(298, 368);
            this.duration.Name = "duration";
            this.duration.Size = new System.Drawing.Size(381, 40);
            this.duration.TabIndex = 14;
            // 
            // modeOfpayment
            // 
            this.modeOfpayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modeOfpayment.FormattingEnabled = true;
            this.modeOfpayment.Items.AddRange(new object[] {
            "Daily",
            "Weekly",
            "Monthly"});
            this.modeOfpayment.Location = new System.Drawing.Point(298, 286);
            this.modeOfpayment.Name = "modeOfpayment";
            this.modeOfpayment.Size = new System.Drawing.Size(381, 40);
            this.modeOfpayment.TabIndex = 13;
            // 
            // interest
            // 
            this.interest.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.interest.FormattingEnabled = true;
            this.interest.Items.AddRange(new object[] {
            "1%",
            "2%",
            "3%",
            "4%",
            "5%",
            "6%",
            "7%",
            "8%",
            "9%",
            "10%",
            "11%",
            "12%",
            "13%",
            "14%",
            "15%",
            "16%",
            "17%",
            "18%",
            "19%",
            "20%",
            "21%",
            "22%",
            "23%",
            "24%",
            "25%",
            "26%",
            "27%",
            "28%",
            "29%",
            "30%",
            "31%",
            "32%",
            "33%",
            "34%",
            "35%",
            "36%",
            "37%",
            "38%",
            "39%",
            "40%",
            "41%",
            "42%",
            "43%",
            "44%",
            "45%",
            "46%",
            "47%",
            "48%",
            "49%",
            "50%",
            "51%",
            "52%",
            "53%",
            "54%",
            "55%",
            "56%",
            "57%",
            "58%",
            "59%",
            "60%",
            "61%",
            "62%",
            "63%",
            "64%",
            "65%",
            "66%",
            "67%",
            "68%",
            "69%",
            "70%",
            "72%",
            "73%",
            "74%",
            "75%",
            "77%",
            "78%",
            "79%",
            "80%",
            "81%",
            "82%",
            "83%",
            "84%",
            "85%",
            "86%",
            "88%",
            "89%",
            "90%",
            "91%",
            "92%",
            "93%",
            "94%",
            "95%",
            "96%",
            "97%",
            "98%",
            "99%",
            "100%"});
            this.interest.Location = new System.Drawing.Point(298, 201);
            this.interest.Name = "interest";
            this.interest.Size = new System.Drawing.Size(381, 40);
            this.interest.TabIndex = 8;
            // 
            // name
            // 
            this.name.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name.Location = new System.Drawing.Point(298, 37);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(381, 39);
            this.name.TabIndex = 12;
            // 
            // amount
            // 
            this.amount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount.Location = new System.Drawing.Point(298, 124);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(381, 39);
            this.amount.TabIndex = 11;
            this.amount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount_KeyPress);
            // 
            // submit
            // 
            this.submit.BackColor = System.Drawing.Color.LightGreen;
            this.submit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.submit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.submit.Location = new System.Drawing.Point(136, 526);
            this.submit.Name = "submit";
            this.submit.Size = new System.Drawing.Size(228, 46);
            this.submit.TabIndex = 6;
            this.submit.Text = "Submit Form";
            this.submit.UseVisualStyleBackColor = false;
            this.submit.Click += new System.EventHandler(this.submit_Click);
            // 
            // back
            // 
            this.back.AutoSize = true;
            this.back.BackColor = System.Drawing.Color.Firebrick;
            this.back.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.ForeColor = System.Drawing.Color.White;
            this.back.Location = new System.Drawing.Point(698, 9);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(34, 32);
            this.back.TabIndex = 8;
            this.back.Text = "X";
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(744, 702);
            this.Controls.Add(this.back);
            this.Controls.Add(this.loanForm);
            this.Controls.Add(this.label6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.loanForm.ResumeLayout(false);
            this.loanForm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label username;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox loanForm;
        private System.Windows.Forms.TextBox name;
        private System.Windows.Forms.TextBox amount;
        private System.Windows.Forms.Button submit;
        private System.Windows.Forms.ComboBox duration;
        private System.Windows.Forms.ComboBox modeOfpayment;
        private System.Windows.Forms.ComboBox interest;
        private System.Windows.Forms.DateTimePicker dateStart;
        private System.Windows.Forms.Label back;
        private System.Windows.Forms.Button clear;
    }
}

