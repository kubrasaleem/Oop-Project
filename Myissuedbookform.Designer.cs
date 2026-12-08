namespace FIRST_Desktop_app
{
    partial class Myissuedbookform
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
            lblRegistration = new Label();
            txtRegistration = new TextBox();
            btnSearch = new Button();
            btnBack = new Button();
            lstBooks = new ListBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(287, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MyIssuedBooks";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Location = new Point(53, 81);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(173, 25);
            lblRegistration.TabIndex = 1;
            lblRegistration.Text = "Registration number";
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(287, 81);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(53, 183);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(173, 34);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Show my Books";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(554, 383);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lstBooks
            // 
            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(287, 183);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(281, 179);
            lstBooks.TabIndex = 5;
            // 
            // Myissuedbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstBooks);
            Controls.Add(btnBack);
            Controls.Add(btnSearch);
            Controls.Add(txtRegistration);
            Controls.Add(lblRegistration);
            Controls.Add(lblTitle);
            Name = "Myissuedbookform";
            Text = "Myissuedbookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRegistration;
        private TextBox txtRegistration;
        private Button btnSearch;
        private Button btnBack;
        private ListBox lstBooks;
    }
}