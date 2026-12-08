namespace FIRST_Desktop_app
{
    partial class Availabilityform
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
            this.btnCheck = new Button();
            this.btnBack = new Button();
            this.btnClear = new Button();
            lblResult = new Label();
            txtBookId = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(299, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(145, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Check Availabilty";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(52, 100);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(74, 25);
            lblBookId.TabIndex = 1;
            lblBookId.Text = "Book Id";
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new Point(489, 170);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new Size(112, 34);
            this.btnCheck.TabIndex = 3;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += btnCheck_Click;
            // 
            // btnBack
            // 
            this.btnBack.Location = new Point(489, 232);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(112, 34);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += btnBack_Click;
            // 
            // btnClear
            // 
            this.btnClear.Location = new Point(489, 293);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(112, 34);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += btnClear_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(84, 366);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(150, 25);
            lblResult.TabIndex = 6;
            lblResult.Text = "Availability Status";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(314, 94);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 7;
            // 
            // Availabilityform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBookId);
            Controls.Add(lblResult);
            Controls.Add(this.btnClear);
            Controls.Add(this.btnBack);
            Controls.Add(this.btnCheck);
            Controls.Add(lblBookId);
            Controls.Add(lblTitle);
            Name = "Availabilityform";
            Text = "Availabilityform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblBookId;
        private ListBox listBox1;
        private Button btnCheck;
        private Button btnClear;
        private Button btnBack;
        private Label lblResult;
        private TextBox txtBookId;
    }
}