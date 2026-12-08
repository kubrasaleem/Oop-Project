namespace FIRST_Desktop_app
{
    partial class Sortbookform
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
            btnSort = new Button();
            btnClear = new Button();
            btnBack = new Button();
            dgvSortedBooks = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSortedBooks).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(328, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(99, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sort Books";
            lblTitle.Click += lblTitle_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(71, 86);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(112, 34);
            btnSort.TabIndex = 1;
            btnSort.Text = "Sort Books";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(71, 373);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += button2_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(475, 389);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvSoertedBooks
            // 
            dgvSortedBooks.AllowUserToAddRows = false;
            dgvSortedBooks.AllowUserToDeleteRows = false;
            dgvSortedBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSortedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSortedBooks.Location = new Point(227, 86);
            dgvSortedBooks.Name = "dgvSoertedBooks";
            dgvSortedBooks.ReadOnly = true;
            dgvSortedBooks.RowHeadersWidth = 62;
            dgvSortedBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSortedBooks.Size = new Size(360, 225);
            dgvSortedBooks.TabIndex = 4;
            // 
            // Sortbookform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvSortedBooks);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnSort);
            Controls.Add(lblTitle);
            Name = "Sortbookform";
            Text = "Sortbookform";
            ((System.ComponentModel.ISupportInitialize)dgvSortedBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnSort;
        private Button btnClear;
        private Button btnBack;
        private DataGridView dgvSortedBooks;
    }
}