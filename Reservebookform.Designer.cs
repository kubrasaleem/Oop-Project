namespace FIRST_Desktop_app
{
    partial class Reservebookform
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
            lblReserve = new Label();
            lblRegistration = new Label();
            lblStudentName = new Label();
            lblBookId = new Label();
            txtRegistration = new TextBox();
            txtStudentName = new TextBox();
            txtBookId = new TextBox();
            btnReserve = new Button();
            btnBack = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblReserve
            // 
            lblReserve.AutoSize = true;
            lblReserve.Location = new Point(287, 18);
            lblReserve.Name = "lblReserve";
            lblReserve.Size = new Size(118, 25);
            lblReserve.TabIndex = 0;
            lblReserve.Text = "Reserve Book";
            lblReserve.Click += lblReserve_Click;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Location = new Point(58, 103);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(173, 25);
            lblRegistration.TabIndex = 1;
            lblRegistration.Text = "Registration number";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(58, 155);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(125, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student Name";
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(58, 221);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(74, 25);
            lblBookId.TabIndex = 3;
            lblBookId.Text = "Book Id";
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(313, 97);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 4;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(313, 149);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 31);
            txtStudentName.TabIndex = 5;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(313, 215);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 6;
            // 
            // btnReserve
            // 
            btnReserve.Location = new Point(538, 261);
            btnReserve.Name = "btnReserve";
            btnReserve.Size = new Size(112, 34);
            btnReserve.TabIndex = 7;
            btnReserve.Text = "Reserve";
            btnReserve.UseVisualStyleBackColor = true;
            btnReserve.Click += btnReserve_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(58, 375);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 8;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(591, 386);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Reservebookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(btnBack);
            Controls.Add(btnReserve);
            Controls.Add(txtBookId);
            Controls.Add(txtStudentName);
            Controls.Add(txtRegistration);
            Controls.Add(lblBookId);
            Controls.Add(lblStudentName);
            Controls.Add(lblRegistration);
            Controls.Add(lblReserve);
            Name = "Reservebookform";
            Text = "Reservebookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReserve;
        private Label lblRegistration;
        private Label lblStudentName;
        private Label lblBookId;
        private TextBox txtRegistration;
        private TextBox txtStudentName;
        private TextBox txtBookId;
        private Button btnReserve;
        private Button btnBack;
        private Button btnClear;
    }
}