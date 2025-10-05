using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp2;

namespace WinFormsApp2.Properties
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to close the dasboard", "confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                login log = new login();
                log.Show();
                this.Hide();
            }
        }

        private void addBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add_book Add = new Add_book();
            Add.Show();
            this.Hide();
        }

        private void viewBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewsBookscs view = new viewsBookscs(); // Create an instance of the form
            view.Show();                        // Show the viewsBooks form
            this.Hide();                        // Hide the current form (optional)

        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            studentAdd adds = new studentAdd(); // Create an instance of the form
            adds.Show();                        // Show the viewsBooks form
            this.Hide();
        }

        private void viewStudentInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            viewstudent views = new viewstudent(); // Create an instance of the form
            views.Show();                        // Show the viewsBooks form
            this.Hide();
        }

        private void issueBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            issuebooks issue = new issuebooks(); // Create an instance of the form
            issue.Show();                        // Show the viewsBooks form
            this.Hide();
        }

        private void returnBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            return_book book = new return_book();
            book.Show();
            this.Hide();
        }

        private void completeBookDeatillsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            complete_book_deatills cbd = new complete_book_deatills();
            cbd.Show();
            this.Hide();
        }
    }


}

