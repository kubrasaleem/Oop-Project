namespace FIRST_Desktop_app
{
    partial class Form2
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
            lblStudentName = new Label();
            lblBookId = new Label();
            txtRegistration = new TextBox();
            txtStudentName = new TextBox();
            txtBookId = new TextBox();
            btnRequest = new Button();
            btnClear = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(287, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Request Book Issue";
            lblTitle.Click += this.lblTitle_Click;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Location = new Point(39, 83);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(173, 25);
            lblRegistration.TabIndex = 1;
            lblRegistration.Text = "Registration number";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(39, 134);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(125, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student Name";
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(39, 178);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(76, 25);
            lblBookId.TabIndex = 3;
            lblBookId.Text = "Book ID";
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(261, 83);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 4;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(261, 134);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 31);
            txtStudentName.TabIndex = 5;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(261, 192);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 6;
            // 
            // btnRequest
            // 
            btnRequest.Location = new Point(508, 267);
            btnRequest.Name = "btnRequest";
            btnRequest.Size = new Size(165, 34);
            btnRequest.TabIndex = 7;
            btnRequest.Text = "Send Request";
            btnRequest.UseVisualStyleBackColor = true;
            btnRequest.Click += btnSendRequest_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(39, 364);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(628, 373);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnRequest);
            Controls.Add(txtBookId);
            Controls.Add(txtStudentName);
            Controls.Add(txtRegistration);
            Controls.Add(lblBookId);
            Controls.Add(lblStudentName);
            Controls.Add(lblRegistration);
            Controls.Add(lblTitle);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRegistration;
        private Label lblStudentName;
        private Label lblBookId;
        private TextBox txtRegistration;
        private TextBox txtStudentName;
        private TextBox txtBookId;
        private Button btnRequest;
        private Button btnClear;
        private Button btnBack;
    }
}