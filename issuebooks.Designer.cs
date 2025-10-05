namespace WinFormsApp2
{
    partial class issuebooks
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(issuebooks));
            panel1 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            button2 = new Button();
            button1 = new Button();
            txtEnrollment = new TextBox();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            txtDepartment = new TextBox();
            txtEmail = new TextBox();
            label7 = new Label();
            button3 = new Button();
            txtContact = new TextBox();
            label6 = new Label();
            txtSemester = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtName = new TextBox();
            label8 = new Label();
            label3 = new Label();
            dtpIssueDate = new DateTimePicker();
            label9 = new Label();
            label10 = new Label();
            comboBox1 = new ComboBox();
            button4 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(796, 100);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(392, 49);
            label1.Name = "label1";
            label1.Size = new Size(120, 25);
            label1.TabIndex = 1;
            label1.Text = "Isssue Book";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(248, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(114, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(txtEnrollment);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(pictureBox2);
            panel2.Location = new Point(6, 97);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 422);
            panel2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Location = new Point(196, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(597, 416);
            panel3.TabIndex = 2;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.Location = new Point(85, 291);
            button2.Name = "button2";
            button2.Size = new Size(90, 28);
            button2.TabIndex = 5;
            button2.Text = "Exit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(44, 194);
            button1.Name = "button1";
            button1.Size = new Size(115, 32);
            button1.TabIndex = 4;
            button1.Text = "Search student";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtEnrollment
            // 
            txtEnrollment.Location = new Point(35, 138);
            txtEnrollment.Multiline = true;
            txtEnrollment.Name = "txtEnrollment";
            txtEnrollment.Size = new Size(124, 34);
            txtEnrollment.TabIndex = 3;
            txtEnrollment.TextChanged += txtEnrollment_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 110);
            label2.Name = "label2";
            label2.Size = new Size(169, 25);
            label2.TabIndex = 2;
            label2.Text = "Enter Enrollment";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(35, 9);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(101, 85);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(466, 168);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.ReadOnly = true;
            txtDepartment.Size = new Size(194, 23);
            txtDepartment.TabIndex = 40;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(466, 305);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(194, 23);
            txtEmail.TabIndex = 39;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(309, 307);
            label7.Name = "label7";
            label7.Size = new Size(119, 21);
            label7.TabIndex = 38;
            label7.Text = "Student Email";
            // 
            // button3
            // 
            button3.BackColor = Color.CornflowerBlue;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(649, 452);
            button3.Name = "button3";
            button3.Size = new Size(96, 23);
            button3.TabIndex = 37;
            button3.Text = "Issue Book";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(466, 263);
            txtContact.Name = "txtContact";
            txtContact.ReadOnly = true;
            txtContact.Size = new Size(194, 23);
            txtContact.TabIndex = 35;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(309, 265);
            label6.Name = "label6";
            label6.Size = new Size(133, 21);
            label6.TabIndex = 34;
            label6.Text = "Student contact";
            // 
            // txtSemester
            // 
            txtSemester.Location = new Point(466, 218);
            txtSemester.Name = "txtSemester";
            txtSemester.ReadOnly = true;
            txtSemester.Size = new Size(194, 23);
            txtSemester.TabIndex = 33;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(303, 220);
            label5.Name = "label5";
            label5.Size = new Size(147, 21);
            label5.TabIndex = 32;
            label5.Text = "Student semester";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(299, 170);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 31;
            label4.Text = "Department";
            // 
            // txtName
            // 
            txtName.Location = new Point(466, 118);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(194, 23);
            txtName.TabIndex = 28;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(294, 118);
            label8.Name = "label8";
            label8.Size = new Size(119, 21);
            label8.TabIndex = 27;
            label8.Text = "Student name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(315, 362);
            label3.Name = "label3";
            label3.Size = new Size(105, 21);
            label3.TabIndex = 41;
            label3.Text = "Books name";
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Location = new Point(466, 408);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(200, 23);
            dtpIssueDate.TabIndex = 44;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(269, 409);
            label9.Name = "label9";
            label9.Size = new Size(154, 21);
            label9.TabIndex = 43;
            label9.Text = "Books  isssue date";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.CornflowerBlue;
            label10.Font = new Font("Segoe UI", 12F);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(444, 482);
            label10.Name = "label10";
            label10.Size = new Size(324, 21);
            label10.TabIndex = 45;
            label10.Text = "Maximum 1 books can be issued or 1 student";
            label10.Click += label10_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(467, 355);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(193, 23);
            comboBox1.TabIndex = 46;
            // 
            // button4
            // 
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(510, 452);
            button4.Name = "button4";
            button4.Size = new Size(90, 28);
            button4.TabIndex = 47;
            button4.Text = "Cancel";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // issuebooks
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(800, 512);
            Controls.Add(button4);
            Controls.Add(comboBox1);
            Controls.Add(label10);
            Controls.Add(dtpIssueDate);
            Controls.Add(label9);
            Controls.Add(label3);
            Controls.Add(txtDepartment);
            Controls.Add(txtEmail);
            Controls.Add(label7);
            Controls.Add(button3);
            Controls.Add(txtContact);
            Controls.Add(label6);
            Controls.Add(txtSemester);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtName);
            Controls.Add(label8);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "issuebooks";
            Text = "issuebooks";
            Load += issuebooks_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private PictureBox pictureBox2;
        private Panel panel3;
        private Button button2;
        private Button button1;
        private TextBox txtEnrollment;
        private Label label2;
        private TextBox txtDepartment;
        private TextBox txtEmail;
        private Label label7;
        private Button button3;
        private TextBox txtContact;
        private Label label6;
        private TextBox txtSemester;
        private Label label5;
        private Label label4;
        private TextBox txtName;
        private Label label8;
        private Label label3;
        private DateTimePicker dtpIssueDate;
        private Label label9;
        private Label label10;
        private ComboBox comboBox1;
        private Button button4;
    }
}