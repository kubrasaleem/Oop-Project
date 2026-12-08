using FIRST_Desktop_app.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static FIRST_Desktop_app.Admin.Admin_model;

namespace FIRST_Desktop_app
{

    public partial class Searchbookform : Form
    {
        private Admin_service service = new Admin_service();
        public Searchbookform()
        {
            InitializeComponent();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtBookId.Text.Trim();

            if (id == "")
            {
                MessageBox.Show("Please enter Book ID.");
                ClearDetails();
                return;
            }
            Book book = service.SearchBook(id);

            if (book != null && !string.IsNullOrEmpty(book.Id))
            {
               
                txtBookName.Text = book.Name;
                txtAuthor.Text = book.Author; 
                txtQuantity.Text = book.Quantity.ToString();
                MessageBox.Show("Book Found Successfully!");
            }
            else
            {
                ClearDetails();
                MessageBox.Show("Book Not Found!");
            }
        }
        private void ClearDetails()
        {
            txtBookName.Clear();
            txtAuthor.Clear();
            txtQuantity.Clear();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookId.Clear();
            ClearDetails();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblQuantity_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
