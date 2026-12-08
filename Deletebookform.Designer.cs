namespace FIRST_Desktop_app
{
    partial class Deletebookform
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
            lblBookId = new Label();
            txtBookId = new TextBox();
            btnSearch = new Button();
            lblBookName = new Label();
            lblAuthor = new Label();
            lblQuantity = new Label();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            txtBookName = new TextBox();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(306, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(103, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DeleteBook";
            lblTitle.Click += label1_Click;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(64, 91);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(121, 25);
            lblBookId.TabIndex = 1;
            lblBookId.Text = "Enter Book ID";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(228, 85);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(491, 132);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblBookName
            // 
            lblBookName.AutoSize = true;
            lblBookName.Location = new Point(55, 171);
            lblBookName.Name = "lblBookName";
            lblBookName.Size = new Size(105, 25);
            lblBookName.TabIndex = 4;
            lblBookName.Text = "Book Name";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(55, 228);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 5;
            lblAuthor.Text = "Author";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(55, 279);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Quantity";
            // 
            // btnDelete
            // 
            btnDelete.Enabled =true;
            btnDelete.Location = new Point(491, 294);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(55, 384);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(491, 384);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(228, 171);
            txtBookName.Name = "txtBookName";
            txtBookName.ReadOnly = true;
            txtBookName.Size = new Size(150, 31);
            txtBookName.TabIndex = 10;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(228, 222);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 11;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(228, 279);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.ReadOnly = true;
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 12;
            // 
            // Deletebookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtQuantity);
            Controls.Add(txtAuthor);
            Controls.Add(txtBookName);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(lblQuantity);
            Controls.Add(lblAuthor);
            Controls.Add(lblBookName);
            Controls.Add(btnSearch);
            Controls.Add(txtBookId);
            Controls.Add(lblBookId);
            Controls.Add(lblTitle);
            Name = "Deletebookform";
            Text = "Deletebookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblBookId;
        private TextBox txtBookId;
        private Button btnSearch;
        private Label lblBookName;
        private Label lblAuthor;
        private Label lblQuantity;
        private Button btnDelete;
        private Button btnClear;
        private Button btnBack;
        private TextBox txtBookName;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
    }
}