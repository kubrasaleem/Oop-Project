namespace FIRST_Desktop_app
{
    partial class Updatebookform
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
            txtBookName = new TextBox();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            btnUpdate = new Button();
            btnClear = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(284, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(116, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Update Book";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(80, 77);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(119, 25);
            lblBookId.TabIndex = 1;
            lblBookId.Text = "Enter Book Id";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(246, 86);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(490, 127);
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
            lblBookName.Location = new Point(80, 172);
            lblBookName.Name = "lblBookName";
            lblBookName.Size = new Size(105, 25);
            lblBookName.TabIndex = 4;
            lblBookName.Text = "Book Name";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(80, 222);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 5;
            lblAuthor.Text = "Author";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(80, 275);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Quantity";
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(246, 172);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(150, 31);
            txtBookName.TabIndex = 7;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(246, 232);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 8;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(246, 292);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 9;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(490, 292);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(80, 404);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click_1;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(490, 404);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 12;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click_1;
            btnBack.Click += btnBack_Click;
            // 
            // Updatebookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(txtQuantity);
            Controls.Add(txtAuthor);
            Controls.Add(txtBookName);
            Controls.Add(lblQuantity);
            Controls.Add(lblAuthor);
            Controls.Add(lblBookName);
            Controls.Add(btnSearch);
            Controls.Add(txtBookId);
            Controls.Add(lblBookId);
            Controls.Add(lblTitle);
            Name = "Updatebookform";
            Text = "Updatebookform";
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
        private TextBox txtBookName;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnBack;
    }
}