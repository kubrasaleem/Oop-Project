using FIRST_Desktop_app.User;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static FIRST_Desktop_app.User.User_model;

namespace FIRST_Desktop_app
{
    public partial class Form2 : Form
    {
        private User_seervice service = new User_seervice();
        public Form2()
        {
            InitializeComponent();
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {
           
        }
        private void btnSendRequest_Click(object sender, EventArgs e)
        {
            string regNo = txtRegistration.Text;
            string name = txtStudentName.Text;
            string bookID = txtBookId.Text;

            if (regNo == "" || name == "" || bookID == "")
            {
                MessageBox.Show("Please enter all fields!");
                return;
            }
            Student student = new Student();

            student.RegistrationNumber = regNo;
            student.Name = name;

            bool result = service.RequestIssueBook(student, bookID);

            if (result)
            {
                MessageBox.Show("Issue Request Sent Successfully!");

                txtRegistration.Clear();
                txtStudentName.Clear(); txtBookId.Clear();
            }
            else
            {
                MessageBox.Show("Book not found or book is not available!");
            }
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
    }
}
