using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class GuestOrder : Form
    {
        public GuestOrder()
        {
            InitializeComponent();
        }

        // Updated connection string
        SqlConnection con = new SqlConnection("Server=ANTUMA770;Database=Food;Trusted_Connection=True;");

        private void populateOrders()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM OrdersTbl";
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                OrdersGV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching orders: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void GuestOrder_Load(object sender, EventArgs e)
        {
            populateOrders();
        }

        private void placeOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO OrdersTbl (OrderNum, OrderDate, SellerName, OrderAmt) VALUES (@OrderNum, @OrderDate, @SellerName, @OrderAmt)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderNum", OrderNumTextBox.Text);
                cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@SellerName", SellerNameTextBox.Text);
                cmd.Parameters.AddWithValue("@OrderAmt", OrderAmtTextBox.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order placed successfully");
                populateOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while placing the order: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void deleteOrderButton_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "DELETE FROM OrdersTbl WHERE OrderNum = @OrderNum";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderNum", OrderNumTextBox.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order deleted successfully");
                populateOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while deleting the order: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
