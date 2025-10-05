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
    public partial class viewstudent : Form
    {
        public viewstudent()
        {
            InitializeComponent();
        }
        private SqlConnection GetConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Addstudent;Trusted_Connection=True;TrustServerCertificate=True";
            return new SqlConnection(connectionString);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                studentname.Text = row.Cells["student_name"].Value.ToString();
                enrollmentno.Text = row.Cells["enrollment_no"].Value.ToString();
                department.Text = row.Cells["department"].Value.ToString(); // department is string, not date
                txtsemester.Text = row.Cells["student_semester"].Value.ToString(); // semester is int
                txtContact.Text = row.Cells["student_contact"].Value.ToString();
                txtEmail.Text = row.Cells["student_email"].Value.ToString();

            }
        }



        private void viewstudent_Load(object sender, EventArgs e)
        {

            string query = "SELECT * FROM addstudent";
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

        private void button2_Click(object sender, EventArgs e)
        {
            // Check if a student is selected in the grid
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a student to update from the table.");
                return;
            }

            // Get student_id from the selected row in the grid
            int studentId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["student_id"].Value);

            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Optional: Check if anything changed before update (similar to your book example)
                    string checkQuery = "SELECT * FROM addstudent WHERE student_id = @Id";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Id", studentId);

                    SqlDataReader reader = checkCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string dbName = reader["student_name"].ToString();
                        string dbEnroll = reader["enrollment_no"].ToString();
                        string dbDept = reader["department"].ToString();
                        string dbSem = reader["student_semester"].ToString();
                        string dbContact = reader["student_contact"].ToString();
                        string dbEmail = reader["student_email"].ToString();

                        reader.Close();

                        if (
                            dbName == studentname.Text.Trim() &&
                            dbEnroll == enrollmentno.Text.Trim() &&
                            dbDept == department.Text.Trim() &&
                            dbSem == txtsemester.Text.Trim() &&
                            dbContact == txtContact.Text.Trim() &&
                            dbEmail == txtEmail.Text.Trim()
                        )
                        {
                            MessageBox.Show("No changes detected.");
                            return;
                        }

                        // Perform update
                        string updateQuery = @"
                    UPDATE addstudent
                    SET 
                        student_name = @student_name,
                        enrollment_no = @enrollment_no,
                        department = @department,
                        student_semester = @student_semester,
                        student_contact = @student_contact,
                        student_email = @student_email
                    WHERE student_id = @student_id";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@student_name", studentname.Text.Trim());
                            cmd.Parameters.AddWithValue("@enrollment_no", enrollmentno.Text.Trim());
                            cmd.Parameters.AddWithValue("@department", department.Text.Trim());
                            cmd.Parameters.AddWithValue("@student_semester", Convert.ToInt32(txtsemester.Text.Trim()));
                            cmd.Parameters.AddWithValue("@student_contact", txtContact.Text.Trim());
                            cmd.Parameters.AddWithValue("@student_email", txtEmail.Text.Trim());
                            cmd.Parameters.AddWithValue("@student_id", studentId);

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                MessageBox.Show("Student record updated successfully.");
                                viewstudent_Load(null, null);  // Refresh grid or reload data
                            }
                            else
                            {
                                MessageBox.Show("Update failed. Student not found.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Student not found.");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for semester.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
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
                    // Get the selected student ID from the selected row
                    int studentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["student_id"].Value);

                    using (SqlConnection cnn = GetConnection())
                    {
                        cnn.Open();

                        string deleteQuery = "DELETE FROM addstudent WHERE student_id = @Id";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, cnn);

                        deleteCmd.Parameters.AddWithValue("@Id", studentId);

                        int result = deleteCmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Student record deleted successfully.");
                            viewstudent_Load(null, null); // Refresh grid or reload data
                        }
                        else
                        {
                            MessageBox.Show("Delete failed. Student not found.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a student to delete.");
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
                string query = @"SELECT * FROM addstudent 
                 WHERE student_name LIKE @search";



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

        private void button4_Click(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();
        }
    }
}

