using FIRST_Desktop_app.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace FIRST_Desktop_app
{
    public partial class Returnbookform : Form
    {
        private Admin_service service = new Admin_service();
        public Returnbookform()
        {
            InitializeComponent();
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            string name = txtStudentName.Text;
            string regNo = txtRegistration.Text;
            string bookID = txtBookId.Text;

            if (name == "" || regNo == "" || bookID == "")
            {
                MessageBox.Show("Please enter all fields!");
                return;
            }

            service.ReturnBook(name, regNo, bookID);

            MessageBox.Show("Return Process Completed!");
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtRegistration.Clear();
            txtBookId.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
         private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
