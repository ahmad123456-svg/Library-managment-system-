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
    public partial class studentAdd : Form
    {
        public studentAdd()
        {
            InitializeComponent();
        }
        private SqlConnection GetConnection()
        {
            string connectionString = "Server=DESKTOP-AQQ82LR;Database=Addstudent;Trusted_Connection=True;TrustServerCertificate=True";
            return new SqlConnection(connectionString);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    string query = @"INSERT INTO addstudent (
                            student_name,
                            enrollment_no,
                            department,
                            student_semester,
                            student_contact,
                            student_email)
                         VALUES (
                            @student_name,
                            @enrollment_no,
                            @department,
                            @student_semester,
                            @student_contact,
                            @student_email)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Assuming these are TextBoxes on your form
                        cmd.Parameters.AddWithValue("@student_name", studentname.Text.Trim());
                        cmd.Parameters.AddWithValue("@enrollment_no", enrollmentno.Text.Trim());
                        cmd.Parameters.AddWithValue("@department", department.Text.Trim());
                        cmd.Parameters.AddWithValue("@student_semester", Convert.ToInt32(txtsemester.Text.Trim()));
                        cmd.Parameters.AddWithValue("@student_contact", txtContact.Text.Trim());
                        cmd.Parameters.AddWithValue("@student_email", txtEmail.Text.Trim());

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Student record added successfully.");
                        }
                        else
                        {
                            MessageBox.Show("Failed to add student.");
                        }
                    }
                }
            }
            catch (FormatException fe)
            {
                MessageBox.Show("Invalid input for semester. Please enter a valid number.");
            }
            catch (SqlException se)
            {
                if (se.Number == 2627) // Unique constraint error (e.g., duplicate enrollment_no)
                {
                    MessageBox.Show("Enrollment number already exists. Please use a unique value.");
                }
                else
                {
                    MessageBox.Show("Database error: " + se.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();
        }
    }
}
