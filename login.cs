using System;
using Microsoft.Data.SqlClient;

using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp2.Properties;

namespace WinFormsApp2
{

    public partial class login : Form
    {

        public login()
        {
            InitializeComponent();
        }
        private SqlConnection GetConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=AddStudent;Trusted_Connection=True;TrustServerCertificate=True";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = GetConnection()) // Already opened in GetConnection()
                {
                    string query = "SELECT * FROM login WHERE email = @Email AND password = @Password";
                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@Email", emailbox.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", passwordbox.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        MessageBox.Show("Login successful");

                        // Open Dashboard if user found
                        Dashboard db = new Dashboard();
                        db.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("User not found in database");
                    }

                    reader.Close(); // ✅ Always close reader
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void passwordbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 from = new Form1();
            from.Show();
            this.Hide();

        }
    }
}

