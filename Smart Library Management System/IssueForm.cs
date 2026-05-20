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
    public partial class IssueForm : Form
    {
        //  One connection string, used everywhere
        private string connectionString = @"Data Source=Database\LibraryDB.db;Version=3;";

        public IssueForm()
        {
            InitializeComponent();
        }

        private void IssueForm_Load(object sender, EventArgs e)
        {
            //  using block — auto closes connection
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string query = "SELECT BookID FROM Books";
                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                using (SQLiteDataReader dr = cmd.ExecuteReader())
                {
                    cmbBookID.Items.Clear();
                    while (dr.Read())
                    {
                        cmbBookID.Items.Add(dr["BookID"].ToString());
                    }
                } //  reader and command auto closed
            } //  connection auto closed

            dtDueDate.Value = DateTime.Now.AddDays(7);
        }

        private void cmbBookID_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbBookID.Text == "") return;

            //  Fixed: was closing connection BEFORE reading — now read first, then auto close
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string query = "SELECT BookTitle FROM Books WHERE BookID=@id";
                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", cmbBookID.Text);
                    using (SQLiteDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            //  Show book title if you have a label for it
                            // lblBookTitle.Text = dr["BookTitle"].ToString();
                        }
                    }
                }
            } //  connection auto closed AFTER reading
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (txtStudentName.Text == "" || cmbBookID.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            // Clean using block — no manual open/close needed
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                string query =
                    "INSERT INTO IssuedBooks(BookID, StudentName, IssueDate, DueDate) " +
                    "VALUES(@bid, @sname, @idate, @ddate)";

                using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@bid", cmbBookID.Text);
                    cmd.Parameters.AddWithValue("@sname", txtStudentName.Text);
                    cmd.Parameters.AddWithValue("@idate", dtIssueDate.Text);
                    cmd.Parameters.AddWithValue("@ddate", dtDueDate.Text);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Book Issued Successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Clear fields after success
                        txtStudentName.Clear();
                        cmbBookID.SelectedIndex = -1;
                    }
                    catch (SQLiteException ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } // command auto closed
            } // connection auto closed
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            //CLear fields
            txtStudentName.Clear();
            cmbBookID.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            //Close the form
            this.Close();
        }

        private void dtDueDate_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}