using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FIRST_Desktop_app
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Updatebookform f = new Updatebookform();
            f.ShowDialog();
        }

        private void btnReturnbook_Click(object sender, EventArgs e)
        {
            Returnbookform f = new Returnbookform();
            f.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
           this.Hide();
            Form1 f = new Form1();
            f.ShowDialog();

            this.Close();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddBookForm f = new AddBookForm();
            f.ShowDialog();
        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            Viewbookform f = new Viewbookform();
            f.ShowDialog();
        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            Searchbookform f = new Searchbookform();
            f.ShowDialog();
        }

        private void btnDeletebook_Click(object sender, EventArgs e)
        {
            Deletebookform f = new Deletebookform();
            f.ShowDialog();
        }

        private void btnSortbooks_Click(object sender, EventArgs e)
        {
            Sortbookform f = new Sortbookform();
            f.ShowDialog();
        }

        private void btnIssuebook_Click(object sender, EventArgs e)
        {
            Issuebookform f = new Issuebookform();
            f.ShowDialog();
        }

        private void btnViewhistory_Click(object sender, EventArgs e)
        {
            lblTitle f = new lblTitle();
            f.ShowDialog();
        }
        private void lblAdminTitle_Click(object sender, EventArgs e)
        {

        }
    }
}

