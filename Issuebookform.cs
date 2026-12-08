using FIRST_Desktop_app.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static FIRST_Desktop_app.User.User_model;

namespace FIRST_Desktop_app
{
    public partial class Issuebookform : Form
    {
        private Admin_service service = new Admin_service();

        public Issuebookform()
        {
            InitializeComponent();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            string regNo = txtRegistration.Text;
            string name = txtStudentName.Text;
            string bookID = txtBookId.Text;

            if (regNo == "" || name == "" || bookID == "")
            {
                MessageBox.Show("Please enter all fields!");
                return;
            }

            service.IssueBook(name, regNo, bookID);

            MessageBox.Show("Book Issue Process Completed!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRegistration.Clear();
            txtStudentName.Clear();
            txtBookId.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
                    private void lblRegistration_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lblIssueBook_Click(object sender, EventArgs e)
        {

        }
    }
}
