namespace CompanyProductsApi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Add = new Button();
            Delete = new Button();
            Update = new Button();
            ShowAll = new Button();
            ShowByID = new Button();
            id = new TextBox();
            name = new TextBox();
            price = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            DeleteAll = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 229);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(776, 209);
            dataGridView1.TabIndex = 0;
            // 
            // Add
            // 
            Add.Cursor = Cursors.Hand;
            Add.Location = new Point(15, 182);
            Add.Name = "Add";
            Add.Size = new Size(94, 29);
            Add.TabIndex = 1;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // Delete
            // 
            Delete.Cursor = Cursors.Hand;
            Delete.Location = new Point(155, 182);
            Delete.Name = "Delete";
            Delete.Size = new Size(94, 29);
            Delete.TabIndex = 2;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            Delete.Click += Delete_Click;
            // 
            // Update
            // 
            Update.Cursor = Cursors.Hand;
            Update.Location = new Point(387, 182);
            Update.Name = "Update";
            Update.Size = new Size(94, 29);
            Update.TabIndex = 3;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            Update.Click += Update_Click;
            // 
            // ShowAll
            // 
            ShowAll.Cursor = Cursors.Hand;
            ShowAll.Location = new Point(520, 182);
            ShowAll.Name = "ShowAll";
            ShowAll.Size = new Size(94, 29);
            ShowAll.TabIndex = 4;
            ShowAll.Text = "Show All";
            ShowAll.UseVisualStyleBackColor = true;
            ShowAll.Click += ShowAll_Click;
            // 
            // ShowByID
            // 
            ShowByID.Cursor = Cursors.Hand;
            ShowByID.Location = new Point(647, 182);
            ShowByID.Name = "ShowByID";
            ShowByID.Size = new Size(94, 29);
            ShowByID.TabIndex = 5;
            ShowByID.Text = "ShowByID";
            ShowByID.UseVisualStyleBackColor = true;
            ShowByID.Click += ShowByID_Click;
            // 
            // id
            // 
            id.Location = new Point(77, 39);
            id.Name = "id";
            id.Size = new Size(172, 27);
            id.TabIndex = 6;
            // 
            // name
            // 
            name.Location = new Point(77, 83);
            name.Name = "name";
            name.Size = new Size(172, 27);
            name.TabIndex = 7;
            // 
            // price
            // 
            price.Location = new Point(77, 128);
            price.Name = "price";
            price.Size = new Size(172, 27);
            price.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 42);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 9;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 88);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 10;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 132);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 11;
            label3.Text = "Price";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sans Serif Collection", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(279, 9);
            label4.Name = "label4";
            label4.Size = new Size(372, 78);
            label4.TabIndex = 12;
            label4.Text = "Product Management System";
            // 
            // DeleteAll
            // 
            DeleteAll.Cursor = Cursors.Hand;
            DeleteAll.Location = new Point(272, 182);
            DeleteAll.Name = "DeleteAll";
            DeleteAll.Size = new Size(94, 29);
            DeleteAll.TabIndex = 13;
            DeleteAll.Text = "Delete All";
            DeleteAll.UseVisualStyleBackColor = true;
            DeleteAll.Click += DeleteAll_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DeleteAll);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(price);
            Controls.Add(name);
            Controls.Add(id);
            Controls.Add(ShowByID);
            Controls.Add(ShowAll);
            Controls.Add(Update);
            Controls.Add(Delete);
            Controls.Add(Add);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Add;
        private Button Delete;
        private Button Update;
        private Button ShowAll;
        private Button ShowByID;
        private TextBox id;
        private TextBox name;
        private TextBox price;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button DeleteAll;
    }
}
