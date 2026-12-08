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
    public partial class Sortbookform : Form
    {
        private Admin_service service = new Admin_service();

        public Sortbookform()
        {
            InitializeComponent();
        }
        private void btnSort_Click(object sender, EventArgs e)
        {
            dgvSortedBooks.Rows.Clear();

            List<Book> books = service.GetAllBooks();

            if (books.Count == 0)
            {
                MessageBox.Show("No books found!"); return;
            }

            var sortedBooks = books.OrderBy(b => b.Name).ToList();

            dgvSortedBooks.DataSource = sortedBooks;

            MessageBox.Show("Books Sorted Successfully!");
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvSortedBooks.DataSource = null;
            dgvSortedBooks.Rows.Clear();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
