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
    public partial class Lowstockbookform : Form
    {
        private Admin_service service = new Admin_service();
        public Lowstockbookform()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            List<Book> books = service.GetLowStockBooks();

            lstBooks.Items.Clear();
            if (books.Count == 0)
            {
                MessageBox.Show("No Low Stock Books Found!");
                return;
            }
            foreach (Book book in books)
            {
                lstBooks.Items.Add(
                    book.Name + " | " +
                    book.Id + " | Quantity: " +
                    book.Quantity);
            }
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
