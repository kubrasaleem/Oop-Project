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
    public partial class Deletebookform : Form
    {
        private Admin_service service = new Admin_service();

        public Deletebookform()
        {
            InitializeComponent();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtBookId.Text;

            Book book = service.SearchBook(id);

            if (book.Id != "")
            {
                txtBookName.Text = book.Name;
                txtAuthor.Text = book.Author;
                txtQuantity.Text = book.Quantity.ToString();
            }
            else
            {
                MessageBox.Show("Book Not Found!");
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string id = txtBookId.Text;
            DialogResult result = MessageBox.Show(
              "Are you sure you want to delete this book?",
              "Delete Book",
              MessageBoxButtons.YesNo
          );
         if (result == DialogResult.Yes)
            {
                service.DeleteBook(id);

                MessageBox.Show("Book Deleted Successfully!");

                ClearDetails();
            }
        }

        private void ClearDetails()
        {
            txtBookId.Clear();
            txtBookName.Clear();
            txtAuthor.Clear(); 
            txtQuantity.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDetails();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
                private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
