namespace FIRST_Desktop_app
{
    partial class Viewbookform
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
            btnClear = new Button();
            btnBack = new Button();
            lblBookID = new Label();
            lblBookName = new Label();
            lblAuthor = new Label();
            lblQuantity = new Label();
            txtBookID = new TextBox();
            txtBooKName = new TextBox();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            btnView = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(302, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(104, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "View books";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(318, 366);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(580, 366);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;

            // 
            // lblBookID
            // 
            lblBookID.AutoSize = true;
            lblBookID.Location = new Point(147, 91);
            lblBookID.Name = "lblBookID";
            lblBookID.Size = new Size(76, 25);
            lblBookID.TabIndex = 4;
            lblBookID.Text = "Book ID";
            // 
            // lblBookName
            // 
            lblBookName.AutoSize = true;
            lblBookName.Location = new Point(147, 144);
            lblBookName.Name = "lblBookName";
            lblBookName.Size = new Size(105, 25);
            lblBookName.TabIndex = 5;
            lblBookName.Text = "Book Name";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(147, 191);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 6;
            lblAuthor.Text = "Author";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(147, 254);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Quantity";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(302, 85);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(150, 31);
            txtBookID.TabIndex = 8;
            // 
            // txtBooKName
            // 
            txtBooKName.Location = new Point(302, 144);
            txtBooKName.Name = "txtBooKName";
            txtBooKName.Size = new Size(150, 31);
            txtBooKName.TabIndex = 9;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(302, 188);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 10;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(302, 254);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 11;
            // 
            // btnView
            // 
            btnView.Location = new Point(64, 366);
            btnView.Name = "btnView";
            btnView.Size = new Size(112, 34);
            btnView.TabIndex = 12;
            btnView.Text = "View book";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // Viewbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnView);
            Controls.Add(txtQuantity);
            Controls.Add(txtAuthor);
            Controls.Add(txtBooKName);
            Controls.Add(txtBookID);
            Controls.Add(lblQuantity);
            Controls.Add(lblAuthor);
            Controls.Add(lblBookName);
            Controls.Add(lblBookID);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(lblTitle);
            Name = "Viewbookform";
            Text = "ViewBooksform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnClear;
        private Button btnBack;
        private Label lblBookID;
        private Label lblBookName;
        private Label lblAuthor;
        private Label lblQuantity;
        private TextBox txtBookID;
        private TextBox txtBooKName;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
        private Button btnView;
    }
}