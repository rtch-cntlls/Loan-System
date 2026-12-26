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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet1.loanInfo' table. You can move, or remove it, as needed.
            this.loanInfoTableAdapter.Fill(this.databaseDataSet1.loanInfo);

        }

        private void aprrove_Click(object sender, EventArgs e)
        {
                string Name = name.Text;

                if (!string.IsNullOrEmpty(Name))
                {
                    conn dbConnection = new conn();

                    string updateSql = $"UPDATE loanInfo SET Status = 'Approved' WHERE Name = '{Name}'";
                    int rowsAffected = dbConnection.CMD(updateSql);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Loan status updated to Approved!");
                    }
                    else
                    {
                        MessageBox.Show("Loan not found for the specified name.");
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a name.");
                }    
        }

        private void deny_Click(object sender, EventArgs e)
        {
            string Name = name.Text;

            if (!string.IsNullOrEmpty(Name))
            {
                conn dbConnection = new conn();

                string updateSql = $"UPDATE loanInfo SET Status = 'Denied' WHERE Name = '{Name}'";
                int rowsAffected = dbConnection.CMD(updateSql);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Loan status updated to Approved!");
                }
                else
                {
                    MessageBox.Show("Name not Found.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a name.");
            }
        }

        private void file_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void outbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            login Login = new login();
            Login.Show();
        }
    }
}
