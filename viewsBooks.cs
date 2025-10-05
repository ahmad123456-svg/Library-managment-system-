using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp2.Properties;
using static Azure.Core.HttpHeader;
using System.Data;
using System.Net;

namespace WinFormsApp2
{
    public partial class viewsBookscs: Form
    {
        public viewsBookscs()
        {
            InitializeComponent();
        }
        private SqlConnection GetConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Student;Trusted_Connection=True;TrustServerCertificate=True";
            return new SqlConnection(connectionString);
        }


        private void viewsBookscs_Load(object sender, EventArgs e)
        {

            string query = "SELECT * FROM books";
            using (SqlConnection cnn = GetConnection())
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }



        private void button4_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM books";

            using (SqlConnection cnn = GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, cnn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                bookname.Text = row.Cells["book_name"].Value.ToString();
                bookauthorname.Text = row.Cells["author_name"].Value.ToString();
                bookpurchasedate.Text = Convert.ToDateTime(row.Cells["purchase_date"].Value).ToString("yyyy-MM-dd");
                bookprice.Text = row.Cells["price"].Value.ToString();
                bookquality.Text = row.Cells["quantity"].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a book to update from the table.");
                return;
            }

            int bookId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["book_id"].Value);

            try
            {
                using (SqlConnection cnn = GetConnection())
                {
                    cnn.Open();

                    // Check if anything changed
                    string checkQuery = "SELECT * FROM books WHERE book_id = @Id";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, cnn);
                    checkCmd.Parameters.AddWithValue("@Id", bookId);

                    SqlDataReader reader = checkCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string dbName = reader["book_name"].ToString();
                        string dbAuthor = reader["author_name"].ToString();
                        string dbDate = Convert.ToDateTime(reader["purchase_date"]).ToString("yyyy-MM-dd");
                        string dbPrice = reader["price"].ToString();
                        string dbQty = reader["quantity"].ToString();

                        reader.Close();

                        if (
                            dbName == bookname.Text.Trim() &&
                            dbAuthor == bookauthorname.Text.Trim() &&
                            dbDate == bookpurchasedate.Text.Trim() &&
                            dbPrice == bookprice.Text.Trim() &&
                            dbQty == bookquality.Text.Trim()
                        )
                        {
                            MessageBox.Show("No changes detected.");
                            return;
                        }

                        // Perform update
                        string updateQuery = @"
                UPDATE books SET 
                    book_name = @BookName,
                    author_name = @Author,
                    purchase_date = @PurchaseDate,
                    price = @Price,
                    quantity = @Quantity
                WHERE book_id = @Id";

                        SqlCommand updateCmd = new SqlCommand(updateQuery, cnn);
                        updateCmd.Parameters.AddWithValue("@BookName", bookname.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@Author", bookauthorname.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@PurchaseDate", DateTime.Parse(bookpurchasedate.Text.Trim()));
                        updateCmd.Parameters.AddWithValue("@Price", decimal.Parse(bookprice.Text.Trim()));
                        updateCmd.Parameters.AddWithValue("@Quantity", int.Parse(bookquality.Text.Trim()));
                        updateCmd.Parameters.AddWithValue("@Id", bookId);

                        int result = updateCmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Book updated successfully.");
                            button4_Click(null, null); // Refresh grid
                        }
                        else
                        {
                            MessageBox.Show("Update failed.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Book not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Make sure a row is selected
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    // Get the selected book ID from the selected row
                    int bookId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["book_id"].Value);

                    using (SqlConnection cnn = GetConnection())
                    {
                        cnn.Open();

                        string deleteQuery = "DELETE FROM books WHERE book_id = @Id";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, cnn);

                        deleteCmd.Parameters.AddWithValue("@Id", bookId);

                        int result = deleteCmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Book deleted successfully.");
                            button4_Click(null, null); // Refresh grid
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Book not found.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a book to delete.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            using (SqlConnection conn = GetConnection())
            {
                string query = @"SELECT * FROM books 
                 WHERE book_name LIKE @search";



                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();
        }
    }
}




