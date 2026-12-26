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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void registration_Click(object sender, EventArgs e)
        {
            register.Show();
        }

        private void loginnn_Click(object sender, EventArgs e)
        {
            loginn.Show();
            register.Hide();
        }

        private void registerbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(registerUsername.Text))
            {
                MessageBox.Show("Please enter your Username.");
                return;
            }

            if (string.IsNullOrEmpty(registerPassword.Text))
            {
                MessageBox.Show("Please enter your Password.");
                return;
            }

            if (string.IsNullOrEmpty(compass.Text))
            {
                MessageBox.Show("Please comfirm your Password");
                return;
            }

            if (string.IsNullOrEmpty(address.Text))
            {
                MessageBox.Show("Please enter your Address");
                return;
            }
            if (registerPassword.Text != compass.Text)
            {
                MessageBox.Show("Passwords do not match. Please enter matching passwords.");
                return;
            }
            String sql = "Insert into login Values ('" + registerUsername.Text + "','" + registerPassword.Text + "','" + compass.Text + "','" + address.Text + "')";
            conn db = new conn();
            if (db.CMD(sql) > 0)
            {
                MessageBox.Show("Registration successful.");
                registerUsername.Clear();
                registerPassword.Clear();
                compass.Clear();
                address.Clear();
            }
            else
            {
                MessageBox.Show("Registration Error");
            }
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(username.Text))
            {
                MessageBox.Show("Please enter a valid Username.");
                return;
            }

            if (string.IsNullOrEmpty(password.Text))
            {
                MessageBox.Show("Please enter a valid Password.");
                return;
            }
            string query = "SELECT * FROM login WHERE Username = '" + username.Text + "' AND Password = '" + password.Text + "'";
            conn db = new conn();

            DataTable result = db.selectCMD(query);

            if (result.Rows.Count > 0)
            {
                MessageBox.Show("Login successful!");
                this.Hide();
                if (username.Text == "camille" && password.Text == "camille")
                {
                    Form3 adminPage = new Form3();
                    adminPage.Show();
                }
                else
                {
                    home Home = new home();
                    Home.Show();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }
    }
}
