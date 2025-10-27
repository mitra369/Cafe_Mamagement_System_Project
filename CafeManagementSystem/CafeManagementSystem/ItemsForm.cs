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
    public partial class ItemsForm : Form
    {
        public ItemsForm()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\C# Projects\Cafe Management System Project\CafeManagementSystem\CafeDB.mdf;Integrated Security=True;Connect Timeout=30");
        void populate()
        {
            con.Open();
            string query = "select * from ItemTbl";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            ItemGV.DataSource = ds.Tables[0];
            con.Close();

        }
        private void button2_Click(object sender, EventArgs e)
        {

            this.Hide();
            Form1 Login = new Form1();
            Login.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserOrder uorder = new UserOrder();
            uorder.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            UsersFrom user = new UsersFrom();
            user.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ItemNameTb.Text == "" || ItemNumTb.Text == "" || ItemPrice.Text == "")
            {
                MessageBox.Show("Fill All the Filleds");
            }
            else
            {
                con.Open();
                string query = "insert into ItemTbl values(" + ItemNumTb.Text + ",'" + ItemNameTb.Text + "','" + CatCb.SelectedItem.ToString() + "',"+ItemPrice.Text+")";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Item Successfully Entered");
                con.Close();
                populate();
                reset();
            }
        }

        private void ItemsForm_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void ItemGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ItemNumTb.Text = ItemGV.SelectedRows[0].Cells[0].Value.ToString();
            ItemNameTb.Text = ItemGV.SelectedRows[0].Cells[1].Value.ToString();
            CatCb.SelectedItem = ItemGV.SelectedRows[0].Cells[2].Value.ToString();
            ItemPrice.Text = ItemGV.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "delete from ItemTbl where ItemNum='" + ItemNumTb.Text + "';";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Item Deleted Successfuly");
                con.Close();
                populate();
                reset();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (ItemNumTb.Text == "" || ItemNameTb.Text == "" || ItemPrice.Text == "")
            {
                MessageBox.Show("Fill All the Data");
            }
            else
            {
                con.Open();
                string query = "update ItemTbl set ItemName= '" + ItemNameTb.Text + "',ItemCat='" + CatCb.SelectedItem.ToString() + "',ItemPrice=" + ItemPrice.Text + " where ItemNum="+ItemNumTb.Text+"";
                SqlCommand cmd = new SqlCommand(query, con)using System;
                using System.Collections.Generic;
                using System.Data;
                using System.Data.SqlClient;
                using System.Linq;
                using System.Text;
                using System.Threading.Tasks;
                using System.Windows.Forms;

namespace CafeManagementSystem
    {
        public partial class ItemForm : Form
        {
            public ItemForm()
            {
                InitializeComponent();
            }

            // Updated connection string to match server and database
            SqlConnection con = new SqlConnection("Server=ANTUMA770;Database=Food;Trusted_Connection=True;");

            void populate()
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM ItemTbl";
                    SqlDataAdapter sda = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    ItemGV.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while populating data: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }

            void Filterbycategory()
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM ItemTbl WHERE ItemCat = @ItemCat";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ItemCat", CatCb.SelectedItem.ToString());
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    ItemGV.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while filtering data: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }

            private void label4_Click(object sender, EventArgs e)
            {
                Application.Exit();
            }

            private void button2_Click(object sender, EventArgs e)
            {
                this.Hide();
                Form1 Login = new Form1();
                Login.Show();
            }

            private void ItemForm_Load(object sender, EventArgs e)
            {
                populate();
                tabel.Columns.Add("Num", typeof(int));
                tabel.Columns.Add("Item", typeof(String));
                tabel.Columns.Add("Category", typeof(String));
                tabel.Columns.Add("UnitPrice", typeof(int));
                tabel.Columns.Add("Total", typeof(int));
                OrderGV.DataSource = tabel;
                DateLbl.Text = DateTime.Today.Day.ToString() + "/" + DateTime.Today.Month.ToString() + "/" + DateTime.Today.Year.ToString();
            }

            int num = 0;
            int total, price;
            string item, cat;

            DataTable tabel = new DataTable();
            int flag = 0, sum = 0;

            private void ItemGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
                try
                {
                    item = ItemGV.SelectedRows[0].Cells[1].Value.ToString();
                    cat = ItemGV.SelectedRows[0].Cells[2].Value.ToString();
                    price = Convert.ToInt32(ItemGV.SelectedRows[0].Cells[3].Value.ToString());
                    flag = 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while selecting an item: " + ex.Message);
                }
            }

            private void button3_Click(object sender, EventArgs e)
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO OrdersTbl (OrderNum, OrderDate, SellerName, OrderAmt) VALUES(@OrderNum, @Date, @SellerName, @OrderAmt)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@OrderNum", OrderNumTb.Text);
                    cmd.Parameters.AddWithValue("@Date", DateLbl.Text);
                    cmd.Parameters.AddWithValue("@SellerName", SellernameTb.Text);
                    cmd.Parameters.AddWithValue("@OrderAmt", OrderAmtLbl.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Order Successfully Created");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while creating the order: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }

            private void button1_Click(object sender, EventArgs e)
            {
                if (QtyTb.Text == "Quantity")
                {
                    MessageBox.Show("Please enter the quantity.");
                }
                else if (flag == 0)
                {
                    MessageBox.Show("Select the product to be ordered.");
                }
                else
                {
                    num = num + 1;
                    total = price * Convert.ToInt32(QtyTb.Text);
                    tabel.Rows.Add(num, item, cat, price, total);
                    OrderGV.DataSource = tabel;
                    flag = 0;
                }
                sum = sum + total;
                OrderAmtLbl.Text = "" + sum;
            }

            private void CatCb_SelectionChangeCommitted(object sender, EventArgs e)
            {
                Filterbycategory();
            }

            private void button4_Click(object sender, EventArgs e)
            {
                populate();
            }
        }
    }

    cmd.ExecuteNonQuery();
                MessageBox.Show("Item Successfully Updated");
                con.Close();
                populate();
               reset();
            }
        }
        public void reset()
        {
            ItemNumTb.Text = "";
            ItemNameTb.Text = "";
            CatCb.SelectedItem = "";
            ItemPrice.Text = "";
        }
    }
}
