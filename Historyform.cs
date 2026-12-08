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
    public partial class lblTitle : Form
    {
        private Admin_service service = new Admin_service();
        public lblTitle()
        {
            InitializeComponent();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string bookID = txtBookId.Text;

            if (bookID == "")
            {
                MessageBox.Show("Please enter Book ID!");
                return;
            }

            List<HistoryRecord> history = service.GetHistory();

            string result = "";

            foreach (HistoryRecord record in history)
            {
                if (record.BookId == bookID)
                {
                    result += "Action: " + record.Action + "\n";
                    result += "Book Name: " + record.BookName + "\n";
                    result += "Book ID: " + record.BookId + "\n";
                    result += "Author: " + record.Author + "\n";
                    result += "Quantity: " + record.Quantity + "\n";
                    result += "----------------------\n";
                }
            }
            if (result != "")
            {
                MessageBox.Show(result, "Book History");
            }
            else
            {
                MessageBox.Show("No history found!");
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            List<HistoryRecord> history = service.GetHistory(); 
            string result = "";

            foreach (HistoryRecord record in history)
            {
                result += "Action: " + record.Action + "\n";
                result += "Book Name: " + record.BookName + "\n";
                result += "Book ID: " + record.BookId + "\n";
                result += "Author: " + record.Author + "\n";
                result += "Quantity: " + record.Quantity + "\n";
                result += "----------------------\n";
            }

            if (result != "")
            {
                MessageBox.Show(result, "Complete History");
            }
            else
            {
                MessageBox.Show("No history found!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblHistory_Click(object sender, EventArgs e)
        {

        }
    }
}
