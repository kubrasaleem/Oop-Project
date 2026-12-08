using FIRST_Desktop_app.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FIRST_Desktop_app
{
    public partial class Myissuedbookform : Form
    {
        private Admin_service service = new Admin_service();

        public Myissuedbookform()
        {
            InitializeComponent();
        }
        private void txtRegNo_TextChanged(object sender, EventArgs e)
        {
            lstBooks.Items.Clear();

            List<string> books =
                service.GetMyIssuedBooks(txtRegistration.Text);

            if (books.Count == 0)
            {
                lstBooks.Items.Add("No issued books found.");
            }
            else
            {
                foreach (string book in books)
                {
                    lstBooks.Items.Add(book);
                }
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {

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
