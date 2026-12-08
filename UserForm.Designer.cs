namespace FIRST_Desktop_app
{
    partial class UserForm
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
            lbluser = new Label();
            btnViewbooks = new Button();
            btnSearchbook = new Button();
            btnRequestissueBook = new Button();
            btnReturnBookrequest = new Button();
            btnLowstock = new Button();
            btnCheckavailiability = new Button();
            btnMyissuedbooks = new Button();
            btnInstructions = new Button();
            btnReservebook = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lbluser
            // 
            lbluser.AutoSize = true;
            lbluser.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluser.Location = new Point(196, 19);
            lbluser.Name = "lbluser";
            lbluser.Size = new Size(354, 60);
            lbluser.TabIndex = 0;
            lbluser.Text = "User Dashboard";
            lbluser.Click += lbluser_Click;
            // 
            // btnViewbooks
            // 
            btnViewbooks.FlatStyle = FlatStyle.Flat;
            btnViewbooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewbooks.Location = new Point(68, 106);
            btnViewbooks.Name = "btnViewbooks";
            btnViewbooks.Size = new Size(180, 45);
            btnViewbooks.TabIndex = 1;
            btnViewbooks.Text = "1.View books";
            btnViewbooks.UseVisualStyleBackColor = true;
            btnViewbooks.Click += button1_Click;
            // 
            // btnSearchbook
            // 
            btnSearchbook.FlatStyle = FlatStyle.Flat;
            btnSearchbook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchbook.Location = new Point(472, 106);
            btnSearchbook.Name = "btnSearchbook";
            btnSearchbook.Size = new Size(191, 45);
            btnSearchbook.TabIndex = 2;
            btnSearchbook.Text = "2.Search book";
            btnSearchbook.UseVisualStyleBackColor = true;
            btnSearchbook.Click += btnSearchbook_Click;
            // 
            // btnRequestissueBook
            // 
            btnRequestissueBook.FlatStyle = FlatStyle.Flat;
            btnRequestissueBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRequestissueBook.Location = new Point(68, 171);
            btnRequestissueBook.Name = "btnRequestissueBook";
            btnRequestissueBook.Size = new Size(278, 45);
            btnRequestissueBook.TabIndex = 3;
            btnRequestissueBook.Text = "3.Request book issue";
            btnRequestissueBook.UseVisualStyleBackColor = true;
            btnRequestissueBook.Click += btnRequestissueBook_Click;
            // 
            // btnReturnBookrequest
            // 
            btnReturnBookrequest.FlatStyle = FlatStyle.Flat;
            btnReturnBookrequest.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturnBookrequest.Location = new Point(472, 171);
            btnReturnBookrequest.Name = "btnReturnBookrequest";
            btnReturnBookrequest.Size = new Size(287, 45);
            btnReturnBookrequest.TabIndex = 4;
            btnReturnBookrequest.Text = "4.Return book request";
            btnReturnBookrequest.UseVisualStyleBackColor = true;
            btnReturnBookrequest.Click += btnReturnBookrequest_Click;
            // 
            // btnLowstock
            // 
            btnLowstock.FlatStyle = FlatStyle.Flat;
            btnLowstock.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLowstock.Location = new Point(68, 243);
            btnLowstock.Name = "btnLowstock";
            btnLowstock.Size = new Size(278, 45);
            btnLowstock.TabIndex = 5;
            btnLowstock.Text = "5.Low stock books";
            btnLowstock.UseVisualStyleBackColor = true;
            btnLowstock.Click += btnLowstock_Click;
            // 
            // btnCheckavailiability
            // 
            btnCheckavailiability.FlatStyle = FlatStyle.Flat;
            btnCheckavailiability.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCheckavailiability.Location = new Point(472, 243);
            btnCheckavailiability.Name = "btnCheckavailiability";
            btnCheckavailiability.Size = new Size(287, 45);
            btnCheckavailiability.TabIndex = 6;
            btnCheckavailiability.Text = "6.Check Availability";
            btnCheckavailiability.UseVisualStyleBackColor = true;
            btnCheckavailiability.Click += btnCheckavailiability_Click;
            // 
            // btnMyissuedbooks
            // 
            btnMyissuedbooks.FlatStyle = FlatStyle.Flat;
            btnMyissuedbooks.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMyissuedbooks.Location = new Point(68, 308);
            btnMyissuedbooks.Name = "btnMyissuedbooks";
            btnMyissuedbooks.Size = new Size(261, 54);
            btnMyissuedbooks.TabIndex = 7;
            btnMyissuedbooks.Text = "7.My issued Books";
            btnMyissuedbooks.UseVisualStyleBackColor = true;
            btnMyissuedbooks.Click += btnMyissuedbooks_Click;
            // 
            // btnInstructions
            // 
            btnInstructions.FlatStyle = FlatStyle.Flat;
            btnInstructions.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInstructions.Location = new Point(472, 308);
            btnInstructions.Name = "btnInstructions";
            btnInstructions.Size = new Size(287, 74);
            btnInstructions.TabIndex = 8;
            btnInstructions.Text = "8.Instructions and Rules";
            btnInstructions.UseVisualStyleBackColor = true;
            btnInstructions.Click += btnInstructions_Click;
            // 
            // btnReservebook
            // 
            btnReservebook.FlatStyle = FlatStyle.Flat;
            btnReservebook.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservebook.Location = new Point(68, 391);
            btnReservebook.Name = "btnReservebook";
            btnReservebook.Size = new Size(238, 47);
            btnReservebook.TabIndex = 9;
            btnReservebook.Text = "9.Reserve Book";
            btnReservebook.UseVisualStyleBackColor = true;
            btnReservebook.Click += btnReservebook_Click;
            // 
            // btnExit
            // 
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(472, 392);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(118, 46);
            btnExit.TabIndex = 10;
            btnExit.Text = "10.Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnReservebook);
            Controls.Add(btnInstructions);
            Controls.Add(btnMyissuedbooks);
            Controls.Add(btnCheckavailiability);
            Controls.Add(btnLowstock);
            Controls.Add(btnReturnBookrequest);
            Controls.Add(btnRequestissueBook);
            Controls.Add(btnSearchbook);
            Controls.Add(btnViewbooks);
            Controls.Add(lbluser);
            Name = "UserForm";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbluser;
        private Button btnViewbooks;
        private Button btnSearchbook;
        private Button btnRequestissueBook;
        private Button btnReturnBookrequest;
        private Button btnLowstock;
        private Button btnCheckavailiability;
        private Button btnMyissuedbooks;
        private Button btnInstructions;
        private Button btnReservebook;
        private Button btnExit;
    }
}