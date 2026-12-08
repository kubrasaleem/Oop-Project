namespace FIRST_Desktop_app
{
    partial class AdminForm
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
            lblAdminTitle = new Label();
            btnAddBook = new Button();
            btnViewBooks = new Button();
            btnSearchBook = new Button();
            btnUpdateBook = new Button();
            btnDeletebook = new Button();
            btnSortbooks = new Button();
            btnIssuebook = new Button();
            btnReturnbook = new Button();
            btnViewhistory = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblAdminTitle
            // 
            lblAdminTitle.AutoSize = true;
            lblAdminTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminTitle.Location = new Point(199, 49);
            lblAdminTitle.Name = "lblAdminTitle";
            lblAdminTitle.Size = new Size(399, 60);
            lblAdminTitle.TabIndex = 0;
            lblAdminTitle.Text = "Admin Dashboard";
            lblAdminTitle.Click += lblAdminTitle_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBook.Location = new Point(111, 150);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(180, 45);
            btnAddBook.TabIndex = 1;
            btnAddBook.Text = "1.Add Book";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnViewBooks
            // 
            btnViewBooks.FlatStyle = FlatStyle.Flat;
            btnViewBooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewBooks.Location = new Point(525, 150);
            btnViewBooks.Name = "btnViewBooks";
            btnViewBooks.Size = new Size(180, 45);
            btnViewBooks.TabIndex = 2;
            btnViewBooks.Text = "2.View Books";
            btnViewBooks.UseVisualStyleBackColor = true;
            btnViewBooks.Click += btnViewBooks_Click;
            // 
            // btnSearchBook
            // 
            btnSearchBook.FlatStyle = FlatStyle.Flat;
            btnSearchBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchBook.Location = new Point(111, 245);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(225, 45);
            btnSearchBook.TabIndex = 3;
            btnSearchBook.Text = "3.Search Book";
            btnSearchBook.UseVisualStyleBackColor = true;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.FlatStyle = FlatStyle.Flat;
            btnUpdateBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateBook.Location = new Point(525, 235);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(230, 45);
            btnUpdateBook.TabIndex = 4;
            btnUpdateBook.Text = "4.Update Book";
            btnUpdateBook.UseVisualStyleBackColor = true;
            btnUpdateBook.Click += button4_Click;
            // 
            // btnDeletebook
            // 
            btnDeletebook.FlatStyle = FlatStyle.Flat;
            btnDeletebook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeletebook.Location = new Point(111, 334);
            btnDeletebook.Name = "btnDeletebook";
            btnDeletebook.Size = new Size(213, 45);
            btnDeletebook.TabIndex = 5;
            btnDeletebook.Text = "5.Delete Book";
            btnDeletebook.UseVisualStyleBackColor = true;
            btnDeletebook.Click += btnDeletebook_Click;
            // 
            // btnSortbooks
            // 
            btnSortbooks.FlatStyle = FlatStyle.Flat;
            btnSortbooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSortbooks.Location = new Point(525, 323);
            btnSortbooks.Name = "btnSortbooks";
            btnSortbooks.Size = new Size(180, 45);
            btnSortbooks.TabIndex = 6;
            btnSortbooks.Text = "6.Sort Books";
            btnSortbooks.UseVisualStyleBackColor = true;
            btnSortbooks.Click += btnSortbooks_Click;
            // 
            // btnIssuebook
            // 
            btnIssuebook.FlatStyle = FlatStyle.Flat;
            btnIssuebook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIssuebook.Location = new Point(111, 401);
            btnIssuebook.Name = "btnIssuebook";
            btnIssuebook.Size = new Size(180, 45);
            btnIssuebook.TabIndex = 7;
            btnIssuebook.Text = "7.Issue Book";
            btnIssuebook.UseVisualStyleBackColor = true;
            btnIssuebook.Click += btnIssuebook_Click;
            // 
            // btnReturnbook
            // 
            btnReturnbook.FlatStyle = FlatStyle.Flat;
            btnReturnbook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturnbook.Location = new Point(525, 401);
            btnReturnbook.Name = "btnReturnbook";
            btnReturnbook.Size = new Size(230, 45);
            btnReturnbook.TabIndex = 8;
            btnReturnbook.Text = "8.Return book";
            btnReturnbook.UseVisualStyleBackColor = true;
            btnReturnbook.Click += btnReturnbook_Click;
            // 
            // btnViewhistory
            // 
            btnViewhistory.FlatStyle = FlatStyle.Flat;
            btnViewhistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewhistory.Location = new Point(111, 476);
            btnViewhistory.Name = "btnViewhistory";
            btnViewhistory.Size = new Size(202, 45);
            btnViewhistory.TabIndex = 9;
            btnViewhistory.Text = "9.View History";
            btnViewhistory.UseVisualStyleBackColor = true;
            btnViewhistory.Click += btnViewhistory_Click;
            // 
            // btnExit
            // 
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(525, 476);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(180, 45);
            btnExit.TabIndex = 10;
            btnExit.Text = "10.Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(978, 594);
            Controls.Add(btnExit);
            Controls.Add(btnViewhistory);
            Controls.Add(btnReturnbook);
            Controls.Add(btnIssuebook);
            Controls.Add(btnSortbooks);
            Controls.Add(btnDeletebook);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnSearchBook);
            Controls.Add(btnViewBooks);
            Controls.Add(btnAddBook);
            Controls.Add(lblAdminTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management _Admin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdminTitle;
        private Button btnAddBook;
        private Button btnViewBooks;
        private Button btnSearchBook;
        private Button btnUpdateBook;
        private Button btnDeletebook;
        private Button btnSortbooks;
        private Button btnIssuebook;
        private Button btnReturnbook;
        private Button btnViewhistory;
        private Button btnExit;
    }
}