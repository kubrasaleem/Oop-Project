using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FIRST_Desktop_app
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Viewbookform f = new Viewbookform();
            f.ShowDialog();
        }

        private void btnSearchbook_Click(object sender, EventArgs e)
        {
            Searchbookform f = new Searchbookform();
            f.ShowDialog();
        }

        private void btnRequestissueBook_Click(object sender, EventArgs e)
        {
            Issuebookform f = new Issuebookform();
            f.ShowDialog();
        }

        private void btnReturnBookrequest_Click(object sender, EventArgs e)
        {
            Returnbookform f = new Returnbookform();
            f.ShowDialog();
        }

        private void btnLowstock_Click(object sender, EventArgs e)
        {
            Lowstockbookform f = new Lowstockbookform();
            f.ShowDialog();
        }

        private void btnCheckavailiability_Click(object sender, EventArgs e)
        {
            Availabilityform f = new Availabilityform();
            f.ShowDialog();
        }

        private void btnMyissuedbooks_Click(object sender, EventArgs e)
        {
            Myissuedbookform f = new Myissuedbookform();
            f.ShowDialog();
        }

        private void btnInstructions_Click(object sender, EventArgs e)
        {
            Rulesform f = new Rulesform();
            f.ShowDialog();
        }

        private void btnReservebook_Click(object sender, EventArgs e)
        {
            Reservebookform f = new Reservebookform();
            f.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
             this.Hide();

            Form1 f = new Form1();
            f.Show();
        }
        private void lbluser_Click(object sender, EventArgs e)
        {

        }
    }
}
