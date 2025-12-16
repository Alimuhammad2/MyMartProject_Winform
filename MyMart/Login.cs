using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyMart
{
    public partial class Login : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
        public Login()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from Login where Username = @Username and Password = @Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", UserNameTxt.Text);
            cmd.Parameters.AddWithValue("@Password", PasswordTxt.Text);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows == true)
            {
                MessageBox.Show("Login Successfull");
                //this.Hide();
                UserDashboard ud = new UserDashboard();
                ud.Show();                
            }
            else
            {
                MessageBox.Show("Login Failed");
            }

            con.Close();
        }
    }
}