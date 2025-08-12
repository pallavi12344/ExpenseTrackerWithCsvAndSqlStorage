using System;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTrackerWithCsvAndSqlStorage
{

    public partial class Form1 : Form
    {
        
        string connstr;
        public Form1()
        {
            InitializeComponent();
            connstr = ConfigurationManager.ConnectionStrings["StudentDB"].ConnectionString;
            
        }

        private void loadexpenses()
        {
            using (SqlConnection con = new SqlConnection(connstr))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from expenses", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvExpense.DataSource = dt;

            }

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }
       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDescription.Text))
            {
                MessageBox.Show("Expense description is empty");
                return;
            }
            else
            using (SqlConnection con = new SqlConnection(connstr))
            {
                string query = $"insert into expenses (Date,Description,Amount) values (@date,@description,@amount)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@date", dtpDate.Text);
                cmd.Parameters.AddWithValue("@description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@amount", numAmount.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            loadexpenses();
        }

        private void SaveDataTableToCSV(DataTable dt, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Write headers
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    writer.Write(dt.Columns[i].ColumnName);
                    if (i < dt.Columns.Count - 1)
                        writer.Write(",");
                }
                writer.WriteLine();

                // Write rows
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        var cell = row[i].ToString().Replace(",", " "); // Avoid breaking CSV
                        writer.Write(cell);
                        if (i < dt.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();
                }
            }

            MessageBox.Show("Data exported to CSV successfully!");
        }


        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            using (SqlConnection con= new SqlConnection(connstr))
            {
                SqlDataAdapter da = new SqlDataAdapter("select * from expenses", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                //Save To CSV
                SaveDataTableToCSV(dt, "Expenses.csv");
            }
            
        }


        private void btnLoad_Click(object sender, EventArgs e)
        {
            loadexpenses();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpense.SelectedRows.Count>0)
            {
                int id = Convert.ToInt32(dgvExpense.SelectedRows[0].Cells["Id"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete the selected record","confirm delete",MessageBoxButtons.YesNoCancel);

                if (result==DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connstr))
                    {
                        con.Open();
                        string query = "delete from expenses where id in (@id)";
                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();


                    }
                    MessageBox.Show("Record deleted succesfully!");
                    loadexpenses();  
                }
                else
                {
                    MessageBox.Show("please select the record to be deleted");
                }
            }
        }
    }
}
