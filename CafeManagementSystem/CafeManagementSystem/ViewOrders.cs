using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeManagementSystem
{
    public partial class ViewOrders : Form
    {
        public ViewOrders()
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

        private void ViewOrders_Load(object sender, EventArgs e)
        {
            populateOrders();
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
