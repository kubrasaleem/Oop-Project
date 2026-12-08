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

    public partial class AddBookForm : Form
    {
        private Admin_service service = new Admin_service();

        public AddBookForm()
        {
            InitializeComponent();
        }
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (txtBookID.Text == "" ||
                txtBookName.Text == "" ||
                txtAuthor.Text == "" ||
                txtQuantity.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
            }
            else
            {
                Book book = new Book();

                book.Id = txtBookID.Text;
                book.Name = txtBookName.Text;
                book.Author = txtAuthor.Text; book.Quantity = Convert.ToInt32(txtQuantity.Text);

                bool result = service.AddBook(book);

                if (result == true)
                {
                    MessageBox.Show("Book added successfully!"); txtBookID.Clear();
                    txtBookName.Clear();
                    txtAuthor.Clear();
                    txtQuantity.Clear();
                }
                else
                {
                    MessageBox.Show("Book ID already exists!");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookID.Clear();
            txtBookName.Clear(); 
            txtAuthor.Clear();
            txtQuantity.Clear();
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
 
