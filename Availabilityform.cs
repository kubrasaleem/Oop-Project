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
    public partial class Availabilityform : Form
    {
        private Admin_service service = new Admin_service();
        public Availabilityform()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string id = txtBookId
                .Text;

            Book book = service.SearchBook(id);

            if (book != null && book.Id != "")
            {
                if (book.IsAvailable)
                {
                    lblResult.Text = "Book Available";
                }
                else
                {
                    lblResult.Text = "Book Not Available";
                }
            }
            else
            {
                lblResult.Text = "Book Not Found";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookId.Clear();
            lblResult.Text = "";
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
