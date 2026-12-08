namespace FIRST_Desktop_app
{
    partial class Searchbookform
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblBookId = new Label();
            txtBookId = new TextBox();
            btnSearch = new Button();
            lblBookName = new Label();
            toolTip1 = new ToolTip(components);
            txtBookName = new TextBox();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            lblAuthor = new Label();
            lblQuantity = new Label();
            btnClear = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(300, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(110, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Search Book";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(82, 81);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(119, 25);
            lblBookId.TabIndex = 1;
            lblBookId.Text = "Enter Book Id";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(286, 81);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(530, 121);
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
            lblBookName.Location = new Point(89, 154);
            lblBookName.Name = "lblBookName";
            lblBookName.Size = new Size(105, 25);
            lblBookName.TabIndex = 4;
            lblBookName.Text = "Book Name";
            // 
            // txtBookName
            // 
            txtBookName.Location = new Point(277, 154);
            txtBookName.Name = "txtBookName";
            txtBookName.ReadOnly = true;
            txtBookName.Size = new Size(150, 31);
            txtBookName.TabIndex = 5;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(277, 216);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.ReadOnly = true;
            txtAuthor.Size = new Size(150, 31);
            txtAuthor.TabIndex = 6;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(277, 282);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.ReadOnly = true;
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 7;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(99, 216);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(67, 25);
            lblAuthor.TabIndex = 8;
            lblAuthor.Text = "Author";
            lblAuthor.Click += label1_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(89, 282);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 9;
            lblQuantity.Text = "Quantity";
            lblQuantity.Click += lblQuantity_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(82, 345);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(530, 345);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 40);
            btnBack.TabIndex = 11;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // Searchbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(lblQuantity);
            Controls.Add(lblAuthor);
            Controls.Add(txtQuantity);
            Controls.Add(txtAuthor);
            Controls.Add(txtBookName);
            Controls.Add(lblBookName);
            Controls.Add(btnSearch);
            Controls.Add(txtBookId);
            Controls.Add(lblBookId);
            Controls.Add(lblTitle);
            Name = "Searchbookform";
            Text = "Searchbookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblBookId;
        private TextBox txtBookId;
        private Button btnSearch;
        private Label lblBookName;
        private ToolTip toolTip1;
        private TextBox txtBookName;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
        private Label lblAuthor;
        private Label lblQuantity;
        private Button btnClear;
        private Button btnBack;
    }
}