using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FIRST_Desktop_app
{
    public partial class Rulesform : Form
    {
        public Rulesform()
        {
            InitializeComponent();
            lblTitle.Text = "LIBRARY RULES\n\n";
            lblRules.Text =
          "1. Every student must carry their library card.\n\n" +
           "2. Books must be returned on time.\n\n" +
           "3. Students can borrow books for a limited period.\n\n" +
           "4. Books must be kept clean and safe.\n\n" ;
           
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
        private void lblRules_Click(object sender, EventArgs e)
        {

        }
    }
}
