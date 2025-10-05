namespace WinFormsApp2
{
    partial class studentAdd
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(studentAdd));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            button2 = new Button();
            button1 = new Button();
            txtContact = new TextBox();
            label6 = new Label();
            txtsemester = new TextBox();
            label5 = new Label();
            label4 = new Label();
            enrollmentno = new TextBox();
            label3 = new Label();
            studentname = new TextBox();
            label2 = new Label();
            txtEmail = new TextBox();
            label7 = new Label();
            department = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(4, 83);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(204, 353);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(681, 87);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Location = new Point(206, 83);
            panel2.Name = "panel2";
            panel2.Size = new Size(475, 343);
            panel2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(367, 35);
            label1.Name = "label1";
            label1.Size = new Size(138, 30);
            label1.TabIndex = 1;
            label1.Text = "Add student";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(226, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(117, 97);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // button2
            // 
            button2.BackColor = Color.CornflowerBlue;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(390, 393);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 23;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(512, 393);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 22;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(406, 309);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(194, 23);
            txtContact.TabIndex = 21;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(249, 311);
            label6.Name = "label6";
            label6.Size = new Size(133, 21);
            label6.TabIndex = 20;
            label6.Text = "Student contact";
            // 
            // txtsemester
            // 
            txtsemester.Location = new Point(406, 258);
            txtsemester.Name = "txtsemester";
            txtsemester.Size = new Size(194, 23);
            txtsemester.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(249, 260);
            label5.Name = "label5";
            label5.Size = new Size(147, 21);
            label5.TabIndex = 18;
            label5.Text = "Student semester";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(239, 208);
            label4.Name = "label4";
            label4.Size = new Size(103, 21);
            label4.TabIndex = 16;
            label4.Text = "Department";
            // 
            // enrollmentno
            // 
            enrollmentno.Location = new Point(406, 156);
            enrollmentno.Name = "enrollmentno";
            enrollmentno.Size = new Size(194, 23);
            enrollmentno.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(236, 158);
            label3.Name = "label3";
            label3.Size = new Size(124, 21);
            label3.TabIndex = 14;
            label3.Text = "Enrollment No";
            // 
            // studentname
            // 
            studentname.Location = new Point(406, 106);
            studentname.Name = "studentname";
            studentname.Size = new Size(194, 23);
            studentname.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(234, 106);
            label2.Name = "label2";
            label2.Size = new Size(119, 21);
            label2.TabIndex = 12;
            label2.Text = "Student name";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(406, 352);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(194, 23);
            txtEmail.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(249, 354);
            label7.Name = "label7";
            label7.Size = new Size(119, 21);
            label7.TabIndex = 24;
            label7.Text = "Student Email";
            // 
            // department
            // 
            department.Location = new Point(406, 206);
            department.Name = "department";
            department.Size = new Size(194, 23);
            department.TabIndex = 26;
            // 
            // studentAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(682, 428);
            Controls.Add(department);
            Controls.Add(txtEmail);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtContact);
            Controls.Add(label6);
            Controls.Add(txtsemester);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(enrollmentno);
            Controls.Add(label3);
            Controls.Add(studentname);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "studentAdd";
            Text = "studentAdd";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Label label1;
        private Button button2;
        private Button button1;
        private TextBox txtContact;
        private Label label6;
        private TextBox txtsemester;
        private Label label5;
        private Label label4;
        private TextBox enrollmentno;
        private Label label3;
        private TextBox studentname;
        private Label label2;
        private TextBox txtEmail;
        private Label label7;
        private TextBox department;
    }
}