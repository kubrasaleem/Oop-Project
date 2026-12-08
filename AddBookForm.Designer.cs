namespace FIRST_Desktop_app
{
    partial class AddBookForm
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
            lblTitle = new Label();
            lblID = new Label();
            txtBookID = new TextBox();
            txtBookName = new TextBox();
            lblName = new Label();
            lblAuthor = new Label();
            lblQuantity = new Label();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            btnAddBook = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(280, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(132, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Book";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(49, 65);
            lblID.Name = "lblID";
            lblID.Size = new Size(87, 25);
            lblID.TabIndex = 1;
            lblID.Text = "Boook ID";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(298, 65);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(150, 31);
            txtBookID.TabIndex = 2;
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(298, 122);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(150, 31);
            txtBookName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(49, 112);
            lblName.Name = "lblName";
            lblName.Size = new Size(105, 25);
            lblName.TabIndex = 4;
            lblName.Text = "Book Name";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(58, 160);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 5;
            lblAuthor.Text = "Author";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(58, 226);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(84, 25);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Quanitity";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(298, 172);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 7;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(298, 226);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 8;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(117, 339);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(135, 34);
            btnAddBook.TabIndex = 9;
            btnAddBook.Text = "AddBook";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(392, 339);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(143, 34);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // AddBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(btnAddBook);
            Controls.Add(txtQuantity);
            Controls.Add(txtAuthor);
            Controls.Add(lblQuantity);
            Controls.Add(lblAuthor);
            Controls.Add(lblName);
            Controls.Add(txtBookName);
            Controls.Add(txtBookID);
            Controls.Add(lblID);
            Controls.Add(lblTitle);
            Name = "AddBookForm";
            Text = "AddBook";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblID;
        private TextBox txtBookID;
        private TextBox txtBookName;
        private Label lblName;
        private Label lblAuthor;
        private Label lblQuantity;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
        private Button btnAddBook;
        private Button btnClear;
    }
}