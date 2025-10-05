namespace WinFormsApp2
{
    partial class viewsBookscs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(viewsBookscs));
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel3 = new Panel();
            button1 = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            button4 = new Button();
            button2 = new Button();
            button3 = new Button();
            bookquality = new TextBox();
            label6 = new Label();
            bookprice = new TextBox();
            label7 = new Label();
            bookpurchasedate = new DateTimePicker();
            label4 = new Label();
            bookauthorname = new TextBox();
            label3 = new Label();
            bookname = new TextBox();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(1, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(805, 100);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(3, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(802, 48);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Historic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(416, 36);
            label1.Name = "label1";
            label1.Size = new Size(128, 30);
            label1.TabIndex = 1;
            label1.Text = "View Books";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(284, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(255, 192, 128);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(4, 106);
            panel3.Name = "panel3";
            panel3.Size = new Size(799, 49);
            panel3.TabIndex = 1;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(452, 10);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(319, 10);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(244, 13);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 0;
            label2.Text = "Book Name";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(4, 160);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(799, 242);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlDark;
            panel4.Controls.Add(button4);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(button3);
            panel4.Controls.Add(bookquality);
            panel4.Controls.Add(label6);
            panel4.Controls.Add(bookprice);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(bookpurchasedate);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(bookauthorname);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(bookname);
            panel4.Controls.Add(label5);
            panel4.Location = new Point(1, 399);
            panel4.Name = "panel4";
            panel4.Size = new Size(793, 250);
            panel4.TabIndex = 3;
            // 
            // button4
            // 
            button4.FlatStyle = FlatStyle.Popup;
            button4.Location = new Point(642, 189);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 18;
            button4.Text = "Cancel";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlDark;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(361, 189);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 17;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlDark;
            button3.BackgroundImageLayout = ImageLayout.None;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(490, 189);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 16;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // bookquality
            // 
            bookquality.Location = new Point(567, 81);
            bookquality.Name = "bookquality";
            bookquality.Size = new Size(194, 23);
            bookquality.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(410, 83);
            label6.Name = "label6";
            label6.Size = new Size(111, 21);
            label6.TabIndex = 14;
            label6.Text = "Book Quality";
            // 
            // bookprice
            // 
            bookprice.Location = new Point(567, 30);
            bookprice.Name = "bookprice";
            bookprice.Size = new Size(194, 23);
            bookprice.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(410, 32);
            label7.Name = "label7";
            label7.Size = new Size(93, 21);
            label7.TabIndex = 12;
            label7.Text = "Book price";
            // 
            // bookpurchasedate
            // 
            bookpurchasedate.Location = new Point(207, 134);
            bookpurchasedate.Name = "bookpurchasedate";
            bookpurchasedate.Size = new Size(200, 23);
            bookpurchasedate.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(10, 135);
            label4.Name = "label4";
            label4.Size = new Size(182, 21);
            label4.TabIndex = 10;
            label4.Text = "Books  purchase  date";
            // 
            // bookauthorname
            // 
            bookauthorname.Location = new Point(207, 82);
            bookauthorname.Name = "bookauthorname";
            bookauthorname.Size = new Size(194, 23);
            bookauthorname.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(23, 84);
            label3.Name = "label3";
            label3.Size = new Size(169, 21);
            label3.TabIndex = 8;
            label3.Text = "Books  Author name";
            // 
            // bookname
            // 
            bookname.Location = new Point(207, 32);
            bookname.Name = "bookname";
            bookname.Size = new Size(194, 23);
            bookname.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 32);
            label5.Name = "label5";
            label5.Size = new Size(105, 21);
            label5.TabIndex = 6;
            label5.Text = "Books name";
            // 
            // viewsBookscs
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 650);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "viewsBookscs";
            Text = "viewsBookscs";
            Load += viewsBookscs_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel3;
        private Label label2;
        private Button button1;
        private TextBox txtSearch;
        private DataGridView dataGridView1;
        private Panel panel4;
        private DateTimePicker bookpurchasedate;
        private Label label4;
        private TextBox bookauthorname;
        private Label label3;
        private TextBox bookname;
        private Label label5;
        private TextBox bookquality;
        private Label label6;
        private TextBox bookprice;
        private Label label7;
        private Button button2;
        private Button button3;
        private Button button4;
    }
}