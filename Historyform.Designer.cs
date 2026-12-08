namespace FIRST_Desktop_app
{
    partial class lblTitle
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
            lblHistory = new Label();
            lblBookId = new Label();
            btnSearch = new Button();
            btnShowall = new Button();
            btnBack = new Button();
            txtBookId = new TextBox();
            SuspendLayout();
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(303, 36);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(111, 25);
            lblHistory.TabIndex = 0;
            lblHistory.Text = "View History";
            lblHistory.Click += lblHistory_Click;
            // 
            // lblBookId
            // 
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(74, 127);
            lblBookId.Name = "lblBookId";
            lblBookId.Size = new Size(131, 25);
            lblBookId.TabIndex = 1;
            lblBookId.Text = "Search Book Id";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(494, 207);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowall
            // 
            btnShowall.Location = new Point(494, 281);
            btnShowall.Name = "btnShowall";
            btnShowall.Size = new Size(112, 34);
            btnShowall.TabIndex = 3;
            btnShowall.Text = "Show all";
            btnShowall.UseVisualStyleBackColor = true;
            btnShowall.Click += btnShowAll_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(494, 367);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(287, 141);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(150, 31);
            txtBookId.TabIndex = 5;
            // 
            // lblTitle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtBookId);
            Controls.Add(btnBack);
            Controls.Add(btnShowall);
            Controls.Add(btnSearch);
            Controls.Add(lblBookId);
            Controls.Add(lblHistory);
            Name = "lblTitle";
            Text = "View History";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHistory;
        private Label lblBookId;
        private Button btnSearch;
        private Button btnShowall;
        private Button btnBack;
        private TextBox txtBookId;
    }
}