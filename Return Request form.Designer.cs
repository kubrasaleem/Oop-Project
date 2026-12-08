namespace FIRST_Desktop_app
{
    partial class Return_Request_form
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
            btnReturnRequest = new Button();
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
            lblTitle.Location = new Point(327, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(174, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Return book request";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Location = new Point(35, 88);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(173, 25);
            lblRegistration.TabIndex = 1;
            lblRegistration.Text = "Registration number";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(35, 145);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(125, 25);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student Name";
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(35, 211);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(74, 25);
            lblBookId.TabIndex = 3;
            lblBookId.Text = "Book Id";
            // 
            // btnReturnRequest
            // 
            btnReturnRequest.Location = new Point(545, 264);
            btnReturnRequest.Name = "btnReturnRequest";
            btnReturnRequest.Size = new Size(167, 34);
            btnReturnRequest.TabIndex = 4;
            btnReturnRequest.Text = "Send Request";
            btnReturnRequest.UseVisualStyleBackColor = true;
            btnReturnRequest.Click += btnSendRequest_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(48, 371);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(565, 371);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtRegistration
            // 
            txtRegistration.Location = new Point(339, 82);
            txtRegistration.Name = "txtRegistration";
            txtRegistration.Size = new Size(150, 31);
            txtRegistration.TabIndex = 7;
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(339, 139);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(150, 31);
            txtStudentName.TabIndex = 8;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(339, 205);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 9;
            // 
            // Return_Request_form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBookId);
            Controls.Add(txtStudentName);
            Controls.Add(txtRegistration);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnReturnRequest);
            Controls.Add(lblBookId);
            Controls.Add(lblStudentName);
            Controls.Add(lblRegistration);
            Controls.Add(lblTitle);
            Name = "Return_Request_form";
            Text = "Return_Request_form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRegistration;
        private Label lblStudentName;
        private Label lblBookId;
        private Button btnReturnRequest;
        private Button btnClear;
        private Button btnBack;
        private TextBox txtRegistration;
        private TextBox txtStudentName;
        private TextBox txtBookId;
    }
}