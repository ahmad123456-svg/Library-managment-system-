using System;
using System.Collections.Generic;
using System.ComponentModel;
using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp2.Properties;
using static Azure.Core.HttpHeader;
namespace WinFormsApp2
{
    public partial class issuebooks : Form
    {
        public issuebooks()
        {
            InitializeComponent();
        }
        // Connection to Student database (for Book table)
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


        private void issuebooks_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection cnn = GetBookConnection())
                {
                    string query = "SELECT book_name FROM books";
                    SqlCommand cmd = new SqlCommand(query, cnn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        comboBox1.Items.Add(reader["book_name"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            issuebooks issue = new issuebooks();
            issue.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {



            string enrollment = txtEnrollment.Text.Trim();

            if (string.IsNullOrEmpty(enrollment))
            {
                MessageBox.Show("Please enter an enrollment number.");
                return;
            }

            try
            {
                using (SqlConnection cnn = GetStudentConnection())
                {
                    string query = "SELECT student_name, department, student_semester, student_contact, student_email FROM addstudent WHERE enrollment_no = @Enroll";
                    SqlCommand cmd = new SqlCommand(query, cnn);
                    cmd.Parameters.AddWithValue("@Enroll", enrollment);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtName.Text = reader["student_name"].ToString();
                        txtDepartment.Text = reader["Department"].ToString();
                        txtSemester.Text = reader["student_semester"].ToString();
                        txtContact.Text = reader["student_contact"].ToString();
                        txtEmail.Text = reader["student_email"].ToString();

                        MessageBox.Show("Student found and loaded.");
                    }
                    else
                    {
                        MessageBox.Show("Enrollment number NOT found.");
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                using (SqlConnection cnn = GetStudentConnection())
                {
                    string query = @"
                INSERT INTO IssueBook 
                (EnrollmentNo, StudentName, Department, Semester, Contact, Email, BookName, IssueDate)
                VALUES 
                (@EnrollmentNo, @StudentName, @Department, @Semester, @Contact, @Email, @BookName, @IssueDate)";

                    using (SqlCommand cmd = new SqlCommand(query, cnn))
                    {
                        cmd.Parameters.AddWithValue("@EnrollmentNo", txtEnrollment.Text.Trim());
                        cmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Department", txtDepartment.Text.Trim());
                        cmd.Parameters.AddWithValue("@Semester", txtSemester.Text.Trim());
                        cmd.Parameters.AddWithValue("@Contact", txtContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@BookName", comboBox1.SelectedItem?.ToString());
                        cmd.Parameters.AddWithValue("@IssueDate", dtpIssueDate.Value.Date);

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Book issued successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to issue book.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtEnrollment_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}




