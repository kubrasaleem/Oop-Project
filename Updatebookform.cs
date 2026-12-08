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
    public partial class Updatebookform : Form
    {
        private Admin_service service = new Admin_service();
        public Updatebookform()
        {
            InitializeComponent();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string id = txtBookId.Text.Trim();

            if (id == "")
            {
                MessageBox.Show("Please enter Book ID.");
                return;
            }
            Book book = service.SearchBook(id);

            if (book != null && !string.IsNullOrEmpty(book.Id))
            {
                txtBookName.Text = book.Name;
                txtAuthor.Text = book.Author;
                txtQuantity.Text = book.Quantity.ToString();

                txtBookId.ReadOnly = true;

                MessageBox.Show("Book Found Successfully!");
            }
            else
            {
                ClearDetails();
                MessageBox.Show("Book Not Found!");
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Book book = new Book();

            book.Id = txtBookId.Text;
            book.Name = txtBookName.Text;
            book.Author = txtAuthor.Text;
            book.Quantity = Convert.ToInt32(txtQuantity.Text);

            service.UpdateBook(book);

            MessageBox.Show("Book Updated Successfully!");

            ClearDetails();
        }
        private void ClearDetails()
        {
            txtBookId.Clear();
            txtBookName.Clear();
            txtAuthor.Clear();
            txtQuantity.Clear();

            txtBookId.ReadOnly = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDetails();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {

        }
    }
}
