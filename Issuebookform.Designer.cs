namespace FIRST_Desktop_app
{
    partial class Issuebookform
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
            lblIssueBook = new Label();
            lblRegistration = new Label();
            lblStudentName = new Label();
            lblBookId = new Label();
            label5 = new Label();
            btnIssue = new Button();
            btnClear = new Button();
            btnBack = new Button();
            txtRegistration = new TextBox();
            txtStudentName = new TextBox();
            txtBookId = new TextBox();
            SuspendLayout();
            // 
            // lblIssueBook
            // 
            lblIssueBook.AutoSize = true;
            lblIssueBook.Location = new Point(299, 22);
            lblIssueBook.Name = "lblIssueBook";
            lblIssueBook.Size = new Size(98, 25);
            lblIssueBook.TabIndex = 0;
            lblIssueBook.Text = "Issue Book";
            lblIssueBook.Click += lblIssueBook_Click;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Location = new Point(27, 83);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(176, 25);
            lblRegistration.TabIndex = 1;
            lblRegistration.Text = "Registration Number";
            lblRegistration.Click += lblRegistration_Click;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(39, 144);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(122, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student name";
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(45, 220);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(76, 25);
            lblBookId.TabIndex = 3;
            lblBookId.Text = "Book ID";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 220);
            label5.Name = "label5";
            label5.Size = new Size(0, 25);
            label5.TabIndex = 4;
            // 
            // btnIssue
            // 
            btnIssue.Location = new Point(439, 304);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(112, 34);
            btnIssue.TabIndex = 7;
            btnIssue.Text = "Issue Book";
            btnIssue.UseVisualStyleBackColor = true;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(49, 381);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(566, 381);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(262, 77);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 10;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(262, 144);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 31);
            txtStudentName.TabIndex = 11;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(262, 220);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 12;
            // 
            // Issuebookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBookId);
            Controls.Add(txtStudentName);
            Controls.Add(txtRegistration);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnIssue);
            Controls.Add(label5);
            Controls.Add(lblBookId);
            Controls.Add(lblStudentName);
            Controls.Add(lblRegistration);
            Controls.Add(lblIssueBook);
            Name = "Issuebookform";
            Text = "Issuebookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIssueBook;
        private Label lblRegistration;
        private Label lblStudentName;
        private Label lblBookId;
        private Label label5;
        private Button btnIssue;
        private Button btnClear;
        private Button btnBack;
        private TextBox txtRegistration;
        private TextBox txtStudentName;
        private TextBox txtBookId;
    }
}