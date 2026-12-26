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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'databaseDataSet4.loanInfo' table. You can move, or remove it, as needed.
            this.loanInfoTableAdapter.Fill(this.databaseDataSet4.loanInfo);
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            home Home = new home();
            Home.Show();
        }
    }
}
