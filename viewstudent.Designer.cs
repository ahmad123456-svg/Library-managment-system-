namespace WinFormsApp2
{
    partial class viewstudent
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(viewstudent));
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            button4 = new Button();
            button2 = new Button();
            button3 = new Button();
            txtEmail = new TextBox();
            label7 = new Label();
            txtContact = new TextBox();
            label6 = new Label();
            txtsemester = new TextBox();
            label5 = new Label();
            department = new TextBox();
            label4 = new Label();
            enrollmentno = new TextBox();
            label3 = new Label();
            studentname = new TextBox();
            label2 = new Label();
            panel3 = new Panel();
            button1 = new Button();
            txtSearch = new TextBox();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(805, 100);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(458, 34);
            label1.Name = "label1";
            label1.Size = new Size(176, 25);
            label1.TabIndex = 1;
            label1.Text = "View student Info";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ButtonHighlight;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(288, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-2, 184);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(802, 207);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 128);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txtContact);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txtsemester);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(department);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(enrollmentno);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(studentname);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(1, 388);
            panel2.Name = "panel2";
            panel2.Size = new Size(802, 251);
            panel2.TabIndex = 2;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 192, 128);
            button4.BackgroundImageLayout = ImageLayout.None;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(337, 199);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 41;
            button4.Text = "Exit";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 192, 128);
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(489, 199);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 40;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(255, 192, 128);
            button3.BackgroundImageLayout = ImageLayout.None;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(618, 199);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 39;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(571, 130);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(194, 23);
            txtEmail.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(414, 132);
            label7.Name = "label7";
            label7.Size = new Size(119, 21);
            label7.TabIndex = 37;
            label7.Text = "Student Email";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(571, 87);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(194, 23);
            txtContact.TabIndex = 36;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(414, 89);
            label6.Name = "label6";
            label6.Size = new Size(133, 21);
            label6.TabIndex = 35;
            label6.Text = "Student contact";
            // 
            // txtsemester
            // 
            txtsemester.Location = new Point(571, 36);
            txtsemester.Name = "txtsemester";
            txtsemester.Size = new Size(194, 23);
            txtsemester.TabIndex = 34;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(414, 38);
            label5.Name = "label5";
            label5.Size = new Size(147, 21);
            label5.TabIndex = 33;
            label5.Text = "Student semester";
            // 
            // department
            // 
            department.Location = new Point(209, 136);
            department.Name = "department";
            department.Size = new Size(194, 23);
            department.TabIndex = 32;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(42, 138);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 31;
            label4.Text = "Department";
            // 
            // enrollmentno
            // 
            enrollmentno.Location = new Point(209, 86);
            enrollmentno.Name = "enrollmentno";
            enrollmentno.Size = new Size(194, 23);
            enrollmentno.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(39, 88);
            label3.Name = "label3";
            label3.Size = new Size(124, 21);
            label3.TabIndex = 29;
            label3.Text = "Enrollment No";
            // 
            // studentname
            // 
            studentname.Location = new Point(209, 36);
            studentname.Name = "studentname";
            studentname.Size = new Size(194, 23);
            studentname.TabIndex = 28;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(37, 36);
            label2.Name = "label2";
            label2.Size = new Size(119, 21);
            label2.TabIndex = 27;
            label2.Text = "Student name";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(255, 192, 128);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(label8);
            panel3.Location = new Point(4, 106);
            panel3.Name = "panel3";
            panel3.Size = new Size(796, 79);
            panel3.TabIndex = 3;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(397, 28);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(264, 28);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(189, 31);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 4;
            label8.Text = "Book Name";
            // 
            // viewstudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 634);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "viewstudent";
            Text = "viewstudent";
            Load += viewstudent_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private TextBox department;
        private Label label4;
        private TextBox enrollmentno;
        private Label label3;
        private TextBox studentname;
        private Label label2;
        private TextBox txtEmail;
        private Label label7;
        private TextBox txtContact;
        private Label label6;
        private TextBox txtsemester;
        private Label label5;
        private Button button2;
        private Button button3;
        private Panel panel3;
        private Button button1;
        private TextBox txtSearch;
        private Label label8;
        private Button button4;
    }
}