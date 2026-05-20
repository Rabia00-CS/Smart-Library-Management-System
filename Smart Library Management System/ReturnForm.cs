using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
namespace Smart_Library_Management_System
{
    public partial class ReturnForm : Form
    {
        public ReturnForm()
        {
            InitializeComponent();
        }

        private void dtReturnDate_ValueChanged(object sender, EventArgs e)
        {
            // Calculate difference in dayes between return date and issue date
            int totalDays = (dtReturnDate.Value.Date - dtIssueDate.Value.Date).Days;
            // Prevent negative days if user mistakenly select  return date before issue date
            if (totalDays < 0)
            {
                totalDays = 0;
            }
            // Display calculated total days
            txtTotalDays.Text = totalDays.ToString();

            int fine = 0;
            // Check if book is kept for more than 7 days
            if (totalDays > 7)
            {
                // Calculate fine of Rs 20 for each additional day
                fine = (totalDays - 7) * 20;
            }
            txtFine.Text = fine.ToString();
        }
        // runs when this form is loaded

        private void ReturnForm_Load(object sender, EventArgs e)
        {

            // Set return date to current date by default
            dtReturnDate.Value = DateTime.Today;

            txtFine.Text = "0";

            // Database connection
            SQLiteConnection con =
                new SQLiteConnection(@"Data Source=Database\LibraryDB.db;Version=3;");

            con.Open();

            // Get BookIDs from IssueBooks
            string query = "SELECT BookID FROM IssuedBooks";

            SQLiteCommand cmd = new SQLiteCommand(query, con);

            SQLiteDataReader dr = cmd.ExecuteReader();

            cmbBookID.Items.Clear();

            // Add IDs in ComboBox
            while (dr.Read())
            {
                cmbBookID.Items.Add(dr["BookID"].ToString());
            }

            con.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            SQLiteConnection con = new SQLiteConnection(@"Data Source=Database\LibraryDB.db;Version=3;");

            con.Open();

            string query =
            "INSERT INTO ReturnedBooks " +
            "(BookID, StudentName, Fine) " +
            "VALUES(@id,@student,@fine)";

            SQLiteCommand cmd =
            new SQLiteCommand(query, con);

            cmd.Parameters.AddWithValue("@id",
            cmbBookID.Text);

            cmd.Parameters.AddWithValue("@student",
            txtStudentName.Text);

            cmd.Parameters.AddWithValue("@fine",
            txtFine.Text);

            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Book Returned Successfully");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all fields
            txtBookTitle.Clear();
            txtStudentName.Clear();
            txtFine.Clear();
            cmbBookID.SelectedIndex = -1;
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close this Form
            this.Close();
        }

        private void cmbBookID_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Database connection
            SQLiteConnection con = new SQLiteConnection(@"Data Source=Database\LibraryDB.db;Version=3;");

            con.Open();

            // 🔥 FIRST: Book title Books table se lo
            string q1 = "SELECT BookTitle FROM Books WHERE BookID=@id";

            SQLiteCommand cmd1 = new SQLiteCommand(q1, con);

            cmd1.Parameters.AddWithValue("@id", cmbBookID.Text);

            SQLiteDataReader dr1 = cmd1.ExecuteReader();

            if (dr1.Read())
            {
                txtBookTitle.Text = dr1["BookTitle"].ToString();
            }

            dr1.Close();

            // 🔥 SECOND: Student & dates IssueBooks se lo
            string q2 =
                "SELECT StudentName, IssueDate, DueDate " +
                "FROM IssuedBooks WHERE BookID=@id";

            SQLiteCommand cmd2 = new SQLiteCommand(q2, con);

            cmd2.Parameters.AddWithValue("@id", cmbBookID.Text);

            SQLiteDataReader dr2 = cmd2.ExecuteReader();

            if (dr2.Read())
            {
                txtStudentName.Text = dr2["StudentName"].ToString();

                dtIssueDate.Text = dr2["IssueDate"].ToString();

                dtReturnDate.Text = dr2["DueDate"].ToString();
            }

            dr2.Close();

            con.Close();
        }
    }
};                        