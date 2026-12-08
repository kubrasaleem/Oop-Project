namespace FIRST_Desktop_app
{
    partial class Returnbookform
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
            lblRegistraion = new Label();
            lblStudentName = new Label();
            lblBookId = new Label();
            btnReturn = new Button();
            btnClear = new Button();
            btnBack = new Button();
            txtRegistration = new TextBox();
            txtStudentName = new TextBox();
            txtBookId = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(283, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(109, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Return Book";
            lblTitle.Click += label1_Click;
            // 
            // lblRegistraion
            // 
            lblRegistraion.AutoSize = true;
            lblRegistraion.Location = new Point(82, 77);
            lblRegistraion.Name = "lblRegistraion";
            lblRegistraion.Size = new Size(173, 25);
            lblRegistraion.TabIndex = 1;
            lblRegistraion.Text = "Registration number";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(82, 154);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(125, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student Name";
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(82, 227);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(76, 25);
            lblBookId.TabIndex = 3;
            lblBookId.Text = "Book ID";
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(320, 324);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 4;
            btnReturn.Text = "Return ";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(48, 389);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(594, 389);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(320, 77);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 7;
            txtRegistration.TextChanged += textBox1_TextChanged;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(320, 154);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 31);
            txtStudentName.TabIndex = 8;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(320, 240);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 9;
            // 
            // Returnbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBookId);
            Controls.Add(txtStudentName);
            Controls.Add(txtRegistration);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnReturn);
            Controls.Add(lblBookId);
            Controls.Add(lblStudentName);
            Controls.Add(lblRegistraion);
            Controls.Add(lblTitle);
            Name = "Returnbookform";
            Text = "Returnbookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRegistraion;
        private Label lblStudentName;
        private Label lblBookId;
        private Button btnReturn;
        private Button btnClear;
        private Button btnBack;
        private TextBox txtRegistration;
        private TextBox txtStudentName;
        private TextBox txtBookId;
    }
}