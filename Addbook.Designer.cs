namespace WinFormsApp2
{
    partial class Add_book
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Add_book));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            button2 = new Button();
            button1 = new Button();
            bookquality = new TextBox();
            label6 = new Label();
            bookprice = new TextBox();
            label5 = new Label();
            bookpurchasedate = new DateTimePicker();
            label4 = new Label();
            bookauthorname = new TextBox();
            label3 = new Label();
            bookname = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(2, 87);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(205, 338);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.BurlyWood;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(2, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(675, 77);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(329, 25);
            label1.Name = "label1";
            label1.Size = new Size(101, 25);
            label1.TabIndex = 1;
            label1.Text = "Add book";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.BurlyWood;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(209, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(105, 74);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 128);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(bookquality);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(bookprice);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(bookpurchasedate);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(bookauthorname);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(bookname);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(211, 87);
            panel2.Name = "panel2";
            panel2.Size = new Size(466, 338);
            panel2.TabIndex = 2;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 192, 128);
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(168, 282);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 11;
            button2.Text = "Save";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(255, 192, 128);
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(297, 282);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 10;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // bookquality
            // 
            bookquality.Location = new Point(197, 235);
            bookquality.Name = "bookquality";
            bookquality.Size = new Size(194, 23);
            bookquality.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(40, 237);
            label6.Name = "label6";
            label6.Size = new Size(111, 21);
            label6.TabIndex = 8;
            label6.Text = "Book Quality";
            // 
            // bookprice
            // 
            bookprice.Location = new Point(197, 184);
            bookprice.Name = "bookprice";
            bookprice.Size = new Size(194, 23);
            bookprice.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(40, 186);
            label5.Name = "label5";
            label5.Size = new Size(93, 21);
            label5.TabIndex = 6;
            label5.Text = "Book price";
            // 
            // bookpurchasedate
            // 
            bookpurchasedate.Location = new Point(197, 134);
            bookpurchasedate.Name = "bookpurchasedate";
            bookpurchasedate.Size = new Size(200, 23);
            bookpurchasedate.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(0, 135);
            label4.Name = "label4";
            label4.Size = new Size(182, 21);
            label4.TabIndex = 4;
            label4.Text = "Books  purchase  date";
            // 
            // bookauthorname
            // 
            bookauthorname.Location = new Point(197, 82);
            bookauthorname.Name = "bookauthorname";
            bookauthorname.Size = new Size(194, 23);
            bookauthorname.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 84);
            label3.Name = "label3";
            label3.Size = new Size(169, 21);
            label3.TabIndex = 2;
            label3.Text = "Books  Author name";
            // 
            // bookname
            // 
            bookname.Location = new Point(197, 32);
            bookname.Name = "bookname";
            bookname.Size = new Size(194, 23);
            bookname.TabIndex = 1;
            bookname.TextChanged += bookname_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(46, 34);
            label2.Name = "label2";
            label2.Size = new Size(105, 21);
            label2.TabIndex = 0;
            label2.Text = "Books name";
            // 
            // Add_book
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 428);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "Add_book";
            Text = "Add_book";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label1;
        private Panel panel2;
        private TextBox bookname;
        private Label label2;
        private Label label4;
        private TextBox bookauthorname;
        private Label label3;
        private Button button2;
        private Button button1;
        private TextBox bookquality;
        private Label label6;
        private TextBox bookprice;
        private Label label5;
        private DateTimePicker bookpurchasedate;
    }
}