using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Library_Management_System
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Open Add Book Form
            AddBookForm f = new AddBookForm();
            f.Show();
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            // Open Issue Form
            IssueForm f = new IssueForm();
            f.Show();
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            // Open Return Form
            ReturnForm f = new ReturnForm();
            f.Show();
        }

        private void btnViewRecord_Click(object sender, EventArgs e)
        {
            // Open Record Form
            RecordForm f = new RecordForm();
            f.Show();
        }

        private void btnAboutSystem_Click(object sender, EventArgs e)
        {
            // Display System Info
            MessageBox.Show("Smart Library Management System for Librarian");
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            // Open Login Form
            LoginForm f = new LoginForm();
            f.Show();
            this.Hide();
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void picBackground_Click(object sender, EventArgs e)
        {

        }
    }
}
