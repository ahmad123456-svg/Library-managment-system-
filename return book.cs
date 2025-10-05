using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using WinFormsApp2.Properties;

namespace WinFormsApp2
{
    public partial class return_book : Form
    {
        public return_book()
        {
            InitializeComponent();
        }

        private SqlConnection GetBookConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Student;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }

        private SqlConnection GetStudentConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=AddStudent;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False";
            SqlConnection cnn = new SqlConnection(connectionString);
            cnn.Open();
            return cnn;
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            return_book issue = new return_book();
            issue.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Dashboard das = new Dashboard();
            das.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string enrollmentNo = txtEnrollment.Text.Trim();

            if (string.IsNullOrEmpty(enrollmentNo))
            {
                MessageBox.Show("Please enter an enrollment number.");
                return;
            }

            try
            {
                using (SqlConnection cnn = GetStudentConnection())
                {
                    string query = "SELECT * FROM IssueBook WHERE EnrollmentNo = @Enroll";

                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@Enroll", enrollmentNo);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = dt;
                        }
                        else
                        {
                            MessageBox.Show("Enrollment not found.");
                            dataGridView1.DataSource = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtName.Text = row.Cells["StudentName"].Value?.ToString();
                txtDepartment.Text = row.Cells["Department"].Value?.ToString();
                txtSemester.Text = row.Cells["Semester"].Value?.ToString();
                txtContact.Text = row.Cells["Contact"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string enrollmentNo = txtEnrollment.Text.Trim();

            if (string.IsNullOrEmpty(enrollmentNo))
            {
                MessageBox.Show("Please enter Enrollment Number.");
                return;
            }

            try
            {
                using (SqlConnection cnn = GetStudentConnection())
                {
                    string query = "DELETE FROM IssueBook WHERE EnrollmentNo = @EnrollNo";

                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@EnrollNo", enrollmentNo);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                if (row.Cells["EnrollmentNo"].Value?.ToString() == enrollmentNo)
                                {
                                    dataGridView1.Rows.Remove(row);
                                    break;
                                }
                            }

                            MessageBox.Show("Book returned successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Enrollment not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
