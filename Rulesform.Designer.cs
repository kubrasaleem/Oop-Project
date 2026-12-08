namespace FIRST_Desktop_app
{
    partial class Rulesform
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
            lblRules = new Label();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(238, 41);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(247, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Library Rules And Instructions";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblRules
            // 
            lblRules.Location = new Point(50, 100);
            lblRules.Name = "lblRules";
            lblRules.Size = new Size(700, 300);
            lblRules.TabIndex = 1;
            lblRules.AutoSize = false;
            lblRules.Text = "Rules and Instructions";
            lblRules.Click += lblRules_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(578, 430);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // Rulesform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(btnBack);
            Controls.Add(lblRules);
            Controls.Add(lblTitle);
            Name = "Rulesform";
            Text = "Rulesform";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblRules;
        private Button btnBack;
    }
}