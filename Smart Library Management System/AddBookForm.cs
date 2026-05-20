using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
namespace Smart_Library_Management_System
{
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (txtBookID.Text == "" ||
                txtBookTitle.Text == "" ||
                txtAuthor.Text == "")
            {
                MessageBox.Show("Please fill all fields");
            }
            else
            {
                // SQLite database connection
                SQLiteConnection con =
                    new SQLiteConnection(@"Data Source=Database\LibraryDB.db;Version=3;");

                con.Open();

                // Insert query
                string query =
                    "INSERT INTO Books(BookID, BookTitle, AuthorName) " +
                    "VALUES(@id,@title,@author)";

                SQLiteCommand cmd = new SQLiteCommand(query, con);

                // Parameters
                cmd.Parameters.AddWithValue("@id", txtBookID.Text);
                cmd.Parameters.AddWithValue("@title", txtBookTitle.Text);
                cmd.Parameters.AddWithValue("@author", txtAuthor.Text);
               

                // Execute query
                cmd.ExecuteNonQuery();

                con.Close();

                // Success message
                MessageBox.Show("Book Added Successfully");
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all fields
            txtBookID.Clear();
            txtBookTitle.Clear();
            txtAuthor.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close this form
            this.Close();
        }

        private void lblAuthor_Click(object sender, EventArgs e)
        {

        }
    }
}
