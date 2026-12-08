using FIRST_Desktop_app.User;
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
    public partial class Reservebookform : Form
    {
        private User_seervice service = new User_seervice();
        public Reservebookform()
        {
            InitializeComponent();
        }
        private void btnReserve_Click(object sender, EventArgs e)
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

            bool result = service.ReserveBook(regNo,student, bookID);
            if (result)
            {
                MessageBox.Show("Book Reserved Successfully!");
                txtRegistration.Clear();
                txtStudentName.Clear();
                txtBookId.Clear();
            }
            else
            {
                MessageBox.Show("Book not found!");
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
        private void lblReserve_Click(object sender, EventArgs e)
        {

        }
    }
}
