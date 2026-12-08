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
    public partial class Viewbookform : Form
    {
        private Admin_service service = new Admin_service();
        public Viewbookform()
        {
            InitializeComponent();
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            List<Book> books = service.GetAllBooks();

            if (books.Count == 0)
            {
                MessageBox.Show("No books found!");
                return;
            }
            string result = "";

            foreach (Book book in books)
            {
                result += "Book ID: " + book.Id +
                          "\nBook Name: " + book.Name +
                          "\nAuthor: " + book.Author +
                          "\nQuantity: " + book.Quantity +
                          "\n----------------------\n";
            }

            MessageBox.Show(result, "All Books");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookID.Clear();
            txtBooKName.Clear();
            txtAuthor.Clear();
            txtQuantity.Clear();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}