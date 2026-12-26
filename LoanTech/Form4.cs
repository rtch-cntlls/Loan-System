using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoanTech
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet2.loanInfo' table. You can move, or remove it, as needed.
            this.loanInfoTableAdapter.Fill(this.databaseDataSet2.loanInfo);

        }

        private void penalty_Click(object sender, EventArgs e)
        {
            string Name = name.Text;

            if (!string.IsNullOrEmpty(Name))
            {
                conn db = new conn();

                bool nameFound = false;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["amountDataGridViewTextBoxColumn"].Value != null && row.Cells["totalLoanAmountDataGridViewTextBoxColumn"].Value != null)
                    {
                        double Amount = Convert.ToDouble(row.Cells["amountDataGridViewTextBoxColumn"].Value);
                        double penalty = Amount * 0.05;
                        double totalAmount = Convert.ToDouble(row.Cells["totalLoanAmountDataGridViewTextBoxColumn"].Value);
                        double paid = Convert.ToDouble(row.Cells["amountToPaidDataGridViewTextBoxColumn"].Value);
                        double newLoanAmount = penalty + totalAmount;
                        double newPaid = penalty + paid;

                        string update = $"UPDATE loanInfo SET TotalLoanAmount = '{newLoanAmount}', AmountToPaid = '{newPaid}' WHERE Name = '{Name}'";
                        int rowsAffected = db.CMD(update);

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Successfully Added an Penalty");
                            nameFound = true;
                            break;
                        }
                    }
                }
                if (!nameFound)
                {
                    MessageBox.Show("Name not found.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a name.");
            }

        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 form3 = new Form3();
            form3.Show();
        }
    }
}
