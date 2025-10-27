using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Updated connection string to match server and database
        SqlConnection con = new SqlConnection("Server=ANTUMA770;Database=Food;Trusted_Connection=True;");

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ItemForm Item = new ItemForm();
            Item.Show();
        }

        public static string User;

        private void button1_Click(object sender, EventArgs e)
        {
            User = unameTb.Text;

            if (string.IsNullOrEmpty(unameTb.Text) || string.IsNullOrEmpty(PasswordTb.Text))
            {
                MessageBox.Show("Please Enter Username OR Password");
            }
            else
            {
                try
                {
                    con.Open();

                    // Use parameterized query to prevent SQL injection
                    string query = "SELECT COUNT(*) FROM UserTbl WHERE Uname = @Uname AND UPassword = @UPassword";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Uname", unameTb.Text);
                    cmd.Parameters.AddWithValue("@UPassword", PasswordTb.Text);

                    int result = (int)cmd.ExecuteScalar();

                    if (result == 1)
                    {
                        UserOrder Uorder = new UserOrder();
                        Uorder.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Wrong Username OR Password");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void unameTb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
