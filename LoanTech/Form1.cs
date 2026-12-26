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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void submit_Click(object sender, EventArgs e)
        {
            DateTime loanStartDate = dateStart.Value;
            int Duration = Convert.ToInt32(duration.Text);
            DateTime loanEndDate = loanStartDate.AddMonths(Duration);
            string formattedLoanEndDate = loanEndDate.ToString("yyyy-MM-dd");
            string end = formattedLoanEndDate;

            double profit = 0;
            double TotalLoanAmount = 0;
            double Amount = Convert.ToInt32(amount.Text);
            string interestText = interest.Text.Replace("%", "");
            double Interest = Convert.ToDouble(interestText);

            profit = Amount * Interest / 100;
            TotalLoanAmount = Amount + profit;

            double amountpaid = 0;
            string selectedPaymentMode = modeOfpayment.SelectedItem.ToString();

            if (selectedPaymentMode == "Daily")
            {
                amountpaid = TotalLoanAmount / (Duration * 30);
            }
            else if (selectedPaymentMode == "Weekly")
            {
                amountpaid = TotalLoanAmount / (Duration * 4);
            }
            else
            {
                amountpaid = TotalLoanAmount / Duration;
            }
            string status = "Pending";
            string loan = "Insert into loanInfo Values ('" + name.Text + "','" + amount.Text + "','"
                + interest.Text.ToString() + "','" + modeOfpayment.Text.ToString() + "','" + duration.Text.ToString() + "','" + dateStart.Value.ToString() + "', '"+end+"','"+ TotalLoanAmount.ToString() + "','"+ amountpaid.ToString() + "','"+profit+"','"+status+"')";

            conn db = new conn();
            if (db.CMD(loan) > 0)
            {
                MessageBox.Show("Submitted Successfully");
                name.Clear();
            amount.Clear();
            interest.ResetText();
            modeOfpayment.ResetText();
            duration.ResetText();
            dateStart.ResetText();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            name.Clear();
            amount.Clear();
            interest.ResetText();
            modeOfpayment.ResetText();
            duration.ResetText();
            dateStart.ResetText();
        }

        private void amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            home Home = new home();
            Home.Show();
        }
    }
}
