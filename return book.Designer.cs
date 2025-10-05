namespace WinFormsApp2
{
    partial class return_book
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(return_book));
            panel2 = new Panel();
            button2 = new Button();
            button1 = new Button();
            txtEnrollment = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            comboBox1 = new ComboBox();
            txtDepartment = new TextBox();
            dtpIssueDate = new DateTimePicker();
            label9 = new Label();
            txtContact = new TextBox();
            label3 = new Label();
            label6 = new Label();
            txtEmail = new TextBox();
            txtSemester = new TextBox();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtName = new TextBox();
            label8 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonFace;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(txtEnrollment);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(0, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(196, 538);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(81, 400);
            button2.Name = "button2";
            button2.Size = new Size(90, 28);
            button2.TabIndex = 8;
            button2.Text = "Exit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(40, 303);
            button1.Name = "button1";
            button1.Size = new Size(115, 32);
            button1.TabIndex = 7;
            button1.Text = "Search student";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtEnrollment
            // 
            txtEnrollment.Location = new Point(12, 248);
            txtEnrollment.Multiline = true;
            txtEnrollment.Name = "txtEnrollment";
            txtEnrollment.Size = new Size(150, 34);
            txtEnrollment.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(5, 27);
            label1.Name = "label1";
            label1.Size = new Size(162, 20);
            label1.TabIndex = 1;
            label1.Text = "Enter Enrollment No";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 70);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(195, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(199, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(748, 279);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(txtDepartment);
            panel1.Controls.Add(dtpIssueDate);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(txtContact);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(txtSemester);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label8);
            panel1.Location = new Point(202, 275);
            panel1.Name = "panel1";
            panel1.Size = new Size(745, 274);
            panel1.TabIndex = 3;
            // 
            // button4
            // 
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(443, 176);
            button4.Name = "button4";
            button4.Size = new Size(90, 28);
            button4.TabIndex = 54;
            button4.Text = "Cancel";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlDark;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(582, 176);
            button3.Name = "button3";
            button3.Size = new Size(96, 23);
            button3.TabIndex = 53;
            button3.Text = "Return Book";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(532, 63);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(193, 23);
            comboBox1.TabIndex = 52;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(182, 67);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.ReadOnly = true;
            txtDepartment.Size = new Size(194, 23);
            txtDepartment.TabIndex = 48;
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Location = new Point(182, 211);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(200, 23);
            dtpIssueDate.TabIndex = 51;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(3, 213);
            label9.Name = "label9";
            label9.Size = new Size(154, 21);
            label9.TabIndex = 50;
            label9.Text = "Books  isssue date";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(182, 162);
            txtContact.Name = "txtContact";
            txtContact.ReadOnly = true;
            txtContact.Size = new Size(194, 23);
            txtContact.TabIndex = 47;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(380, 70);
            label3.Name = "label3";
            label3.Size = new Size(105, 21);
            label3.TabIndex = 49;
            label3.Text = "Books name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 162);
            label6.Name = "label6";
            label6.Size = new Size(133, 21);
            label6.TabIndex = 46;
            label6.Text = "Student contact";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(532, 17);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(194, 23);
            txtEmail.TabIndex = 48;
            // 
            // txtSemester
            // 
            txtSemester.Location = new Point(182, 117);
            txtSemester.Name = "txtSemester";
            txtSemester.ReadOnly = true;
            txtSemester.Size = new Size(194, 23);
            txtSemester.TabIndex = 45;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(374, 15);
            label7.Name = "label7";
            label7.Size = new Size(119, 21);
            label7.TabIndex = 47;
            label7.Text = "Student Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 117);
            label5.Name = "label5";
            label5.Size = new Size(147, 21);
            label5.TabIndex = 44;
            label5.Text = "Student semester";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(2, 67);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 43;
            label4.Text = "Department";
            // 
            // txtName
            // 
            txtName.Location = new Point(182, 17);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(194, 23);
            txtName.TabIndex = 42;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(-3, 15);
            label8.Name = "label8";
            label8.Size = new Size(119, 21);
            label8.TabIndex = 41;
            label8.Text = "Student name";
            // 
            // return_book
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 541);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Name = "return_book";
            Text = "return_book";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button2;
        private Button button1;
        private TextBox txtEnrollment;
        private DataGridView dataGridView1;
        private Panel panel1;
        private TextBox txtDepartment;
        private TextBox txtContact;
        private Label label6;
        private TextBox txtSemester;
        private Label label5;
        private Label label4;
        private TextBox txtName;
        private Label label8;
        private ComboBox comboBox1;
        private DateTimePicker dtpIssueDate;
        private Label label9;
        private Label label3;
        private TextBox txtEmail;
        private Label label7;
        private Button button4;
        private Button button3;
    }
}