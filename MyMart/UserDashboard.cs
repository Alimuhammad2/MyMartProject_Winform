using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyMart
{
    public partial class UserDashboard : Form
    {

        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public UserDashboard()
        {
            InitializeComponent();
            GetProductDetailsInGridView();

        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            SqlDataAdapter da = new SqlDataAdapter("select Id, ProductName from Products", con);
            
            DataTable dt = new DataTable();
            da.Fill(dt);

            ProductsComboBox.DisplayMember = "ProductName"; 
            ProductsComboBox.ValueMember = "Id";            
            ProductsComboBox.DataSource = dt;
            ProductsComboBox.SelectedIndex = -1;

        }

        void GetProductDetailsInGridView()
        {

            SqlConnection con = new SqlConnection(cs);
            string query = "select p.ProductName, p.ProductPrice, l.Username, pd.Quantity, P.Stock, pd.TotalPrice, pd.CreatedOn from ProductDetails pd\r\ninner join Products p\r\non \r\npd.ProductId = p.Id\r\ninner join Login l\r\non\r\npd.UserId = l.Id";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView.DataSource = dt;
        }


        private void ClearFields()
        {
            ProductsComboBox.SelectedIndex = -1;
            ProductPriceTxt.Clear();
            StockTxt.Clear();
            QuantityTxt.Clear();
            TotalPriceTxt.Clear();
        }
       
        private void SellItemBtn_Click(object sender, EventArgs e)
        {

            if (ProductsComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Select product first");
                return;
            }

            if (QuantityTxt.Text == "")
            {
                MessageBox.Show("Enter quantity");
                return;
            }

            int ProductPrice = Convert.ToInt32(ProductPriceTxt.Text);
            int Quantity = Convert.ToInt32(QuantityTxt.Text);

            int TotalPrice = ProductPrice * Quantity;

            SqlConnection con = new SqlConnection(cs);
            string query = "insert into ProductDetails (ProductId, UserId, Quantity, ProductPrice, TotalPrice) values (@ProductId, @UserId, @Quantity, @ProductPrice, @TotalPrice)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@ProductId", ProductsComboBox.SelectedValue);
            cmd.Parameters.AddWithValue("@UserId", 2);
            cmd.Parameters.AddWithValue("@Quantity", Quantity);
            cmd.Parameters.AddWithValue("@ProductPrice", ProductPrice);
            cmd.Parameters.AddWithValue("@TotalPrice", TotalPrice);
            TotalPriceTxt.ReadOnly = true;

            con.Open();
            cmd.ExecuteNonQuery();

            string StockUpdate = "Update products set Stock = Stock - @Quantity where Id = @ProductId";
            SqlCommand UpdateStock = new SqlCommand(StockUpdate, con);

            UpdateStock.Parameters.AddWithValue("@Quantity", Quantity);
            UpdateStock.Parameters.AddWithValue("@ProductId", Convert.ToInt32(ProductsComboBox.SelectedValue));

            UpdateStock.ExecuteNonQuery();

            MessageBox.Show("Item Sell Successfully");
            GetProductDetailsInGridView();
            ClearFields();
        }

        private void QuantityTxt_TextChanged(object sender, EventArgs e)
        {
            if(QuantityTxt.Text == "" || ProductPriceTxt.Text == "")
            return;

            int ProductPrice = Convert.ToInt32(ProductPriceTxt.Text);
            int Quantity = Convert.ToInt32(QuantityTxt.Text);

            TotalPriceTxt.Text = (Quantity * ProductPrice).ToString();
            TotalPriceTxt.ReadOnly = true;
        }

        private void AdminDashboardBtn_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "select pd.Id, p.ProductName, pd.UserId, pd.Quantity, pd.ProductPrice, pd.TotalPrice, pd.CreatedOn from ProductDetails pd \r\ninner join Products p\r\non \r\npd.ProductId = p.Id\r\nwhere p.ProductName like @name";
            //string query = "select p.ProductName, p.ProductPrice, l.Username, pd.Quantity, P.Stock, pd.TotalPrice, pd.CreatedOn from ProductDetails pd\r\ninner join Products p\r\non \r\npd.ProductId = p.Id\r\ninner join Login l\r\non\r\npd.UserId = l.Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", "%" + ProductDetailTxt.Text + "%");

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            dataGridView.DataSource = dt;

        }

        //private void ProductsComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    SqlConnection con = new SqlConnection(cs);

        //    string query = "select ProductPrice, Stock from Products where Id = @Id";
        //    SqlCommand cmd = new SqlCommand(query, con);
        //    cmd.Parameters.AddWithValue("@Id", ProductsComboBox.SelectedValue);

        //    con.Open();
        //    SqlDataReader dr = cmd.ExecuteReader();

        //    if (dr.Read())
        //    {
        //        ProductPriceTxt.Text = dr["ProductPrice"].ToString();
        //        StockTxt.Text = dr["Stock"].ToString();

        //        ProductPriceTxt.ReadOnly = true;
        //        StockTxt.ReadOnly = true;
        //    }
        //}

        private void ProductsComboBox_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);

            string query = "select ProductPrice, Stock from Products where Id = @Id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", ProductsComboBox.SelectedValue);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                ProductPriceTxt.Text = dr["ProductPrice"].ToString();
                StockTxt.Text = dr["Stock"].ToString();

                ProductPriceTxt.ReadOnly = true;
                StockTxt.ReadOnly = true;
            }
        }
    }
}
