 using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp2.Properties;
using static Azure.Core.HttpHeader;

namespace WinFormsApp2
{
    public partial class Add_bookcs : Form
    {
        public Add_bookcs()
        {
            InitializeComponent();
        }
        private SqlConnection GetConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Student;Trusted_Connection=True;  ;
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            //string bname = bookname.Text;
            //string bookauthor = bookauthorname.Text;
            //string bookdate = bookpurchasedate.Text;
            //Int64 bookp = Int64.Parse(bookprice.Text);
            //Int64 bookq = Int64.Parse(bookquality.Text);

            //using (SqlConnection cnn = new SqlConnection("your_connection_string_here"))
            //{
            //    cnn.Open();
            //    string query = "INSERT INTO books (BookName, AuthorName, PurchaseDate, Price, Quantity, Num) " +
            //                   "VALUES (@BookName, @AuthorName, @PurchaseDate, @Price, @Quantity, @Num)";

            //    SqlCommand cmd = new SqlCommand(query, cnn);
            //    cmd.Parameters.AddWithValue("@BookName", bname);
            //    cmd.Parameters.AddWithValue("@AuthorName", bookauthor);
            //    cmd.Parameters.AddWithValue("@PurchaseDate", bookdate);
            //    cmd.Parameters.AddWithValue("@Price", bookp);
            //    cmd.Parameters.AddWithValue("@Quantity", bookq);


            //    int result = cmd.ExecuteNonQuery();

            //    if (result > 0)
            //    {
            //        MessageBox.Show("Book inserted successfully.");
            //    }
            //    else
            //    {
            //        MessageBox.Show("Insert failed.");
            //    }
            //}



            try
            {
                string bname = bookname.Text;
                string bookauthor = bookauthorname.Text;
                string bookdate = bookpurchasedate.Text;
                Int64 bookp = Int64.Parse(bookprice.Text);
                Int64 bookq = Int64.Parse(bookquality.Text);
                //string bname = bookname.Text;
                //string bookauthor = bookauthorname.Text;
                //string bookdate = bookpurchasedate.Text;

                using (SqlConnection cnn = GetConnection())
                {
                    string query = @"
                    INSERT INTO books (book_name, author_name, purchase_date, price, quantity)
                    VALUES (@bname, @bookauthor, @bookdate, @bookp, @bookq)";




                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@bname", bname.Trim());
                        cmd.Parameters.AddWithValue("@bookauthor", bookauthor.Trim());

                        // Validate and parse date
                        if (!DateTime.TryParse(bookdate.Trim(), out DateTime purchaseDate))
                        {
                            MessageBox.Show("Invalid purchase date.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@bookdate", purchaseDate);

                        // Validate and parse price
                        if (!decimal.TryParse(bookprice.Text.Trim(), out decimal price))
                        {
                            MessageBox.Show("Invalid price.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@bookp", price);

                        // Validate and parse quantity
                        if (!int.TryParse(bookquality.Text.Trim(), out int quantity))
                        {
                            MessageBox.Show("Invalid quantity.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@bookq", quantity);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Data saved successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to save data.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void bookname_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();

        }
    }
}   


