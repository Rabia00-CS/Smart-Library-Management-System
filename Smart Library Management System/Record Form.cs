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
    public partial class RecordForm : Form
    {
        private string connectionString = @"Data Source=Database\LibraryDB.db;Version=3;";

        public RecordForm()
        {
            InitializeComponent();
        }

        private void RecordForm_Load(object sender, EventArgs e)
        {
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            string query = "";

            if (cmbRecords.Text == "All Records")
                query = "SELECT * FROM Books";
            else if (cmbRecords.Text == "Issued Books")
                query = "SELECT * FROM IssuedBooks";
            else if (cmbRecords.Text == "Returned Books")
                query = "SELECT * FROM ReturnedBooks";
            else if (cmbRecords.Text == "Late Returns")
                query = "SELECT * FROM ReturnedBooks WHERE Fine > 0";

            if (query == "")
            {
                MessageBox.Show("Please select a record type");
                return;
            }

            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();

                using (SQLiteDataAdapter da = new SQLiteDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // ✅ These 3 lines fix the duplicate columns
                    dgvRecords.DataSource = null;
                    dgvRecords.Columns.Clear();
                    dgvRecords.DataSource = dt;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // ✅ Actually refresh the grid
            dgvRecords.DataSource = null;
            dgvRecords.Columns.Clear();
            btnShow_Click(sender, e); // reuse show logic
        }

        private void btnViewAllRecords_Click(object sender, EventArgs e)
        {
            // ✅ Auto select All Records and show
            cmbRecords.Text = "All Records";
            btnShow_Click(sender, e);
        }
    }
}