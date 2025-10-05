using System;
using System.Collections.Generic;
using System.ComponentModel;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp2.Properties;
using static Azure.Core.HttpHeader;

namespace WinFormsApp2
{
    public partial class complete_book_deatills : Form
    {
        public complete_book_deatills()
        {
            InitializeComponent();
        }
        private SqlConnection GetBookConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Student;Trusted_Connection=True;TrustServerCertificate=True";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }

        // Connection to AddStudent database (for Student table)
        private SqlConnection GetStudentConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=AddStudent;Trusted_Connection=True;TrustServerCertificate=True";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard db = new Dashboard();
            db.Show();
            this.Hide();

        }

        private void complete_book_deatills_Load(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection cnn = GetStudentConnection())
                {
                    string query = "SELECT * FROM IssueBook";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading issue book data: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

