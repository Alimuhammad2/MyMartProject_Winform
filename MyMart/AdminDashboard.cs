using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyMart
{
    public partial class AdminDashboard : Form
    {
        
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public AdminDashboard()
        {
            InitializeComponent();
            GetAllProductsInGridView();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void ClearFields()
        {
            ProductNameTxt.Clear();
            StockTxt.Clear();
            ProductPriceTxt.Clear();
        }

        private void AddProductBtn_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(cs);
            
            string query = "insert into Products (ProductName, Stock, ProductPrice) values (@ProductName, @Stock, @ProductPrice)";
            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@ProductName", ProductNameTxt.Text);
            cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(StockTxt.Text));
            cmd.Parameters.AddWithValue("@ProductPrice", Convert.ToInt32(ProductPriceTxt.Text));

            con.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Product Added");
            ClearFields();
            GetAllProductsInGridView();

        }

        void GetAllProductsInGridView()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "Select * from Products";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            ProductsGridview.DataSource = dt;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Products where ProductName like @name";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", "%" + SearchingTxt.Text + "%");

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            ProductsGridview.DataSource = dt;
        }
    }
}
