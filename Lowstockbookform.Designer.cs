namespace FIRST_Desktop_app
{
    partial class Lowstockbookform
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
            lstBooks = new ListBox();
            btnShow = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(289, 28);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Low Stock Books";
            lblTitle.Click += lblTitle_Click;
            // 
            // lstBooks
            // 
            lstBooks.FormattingEnabled = true;
            lstBooks.Location = new Point(190, 176);
            lstBooks.Name = "lstBooks";
            lstBooks.Size = new Size(337, 179);
            lstBooks.TabIndex = 1;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(34, 103);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(242, 34);
            btnShow.TabIndex = 2;
            btnShow.Text = "Show Low Stock books";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(571, 393);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // Lowstockbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnShow);
            Controls.Add(lstBooks);
            Controls.Add(lblTitle);
            Name = "Lowstockbookform";
            Text = "Lowstockbookform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ListBox lstBooks;
        private Button btnShow;
        private Button btnBack;
    }
}