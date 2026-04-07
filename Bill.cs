using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        private void Bill_Load(object sender, EventArgs e)
        {
            BillData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void BillData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM bills"
                : "SELECT * FROM bills WHERE bid LIKE @f OR patientname LIKE @f";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (!string.IsNullOrWhiteSpace(filter))
                        cmd.Parameters.AddWithValue("@f", "%" + filter + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            textBox1.Text = row.Cells["bid"].Value?.ToString();
            textBox2.Text = row.Cells["patientname"].Value?.ToString();
            textBox3.Text = row.Cells["amount"].Value?.ToString();
            textBox4.Text = row.Cells["status"].Value?.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BillData(txtSearch.Text.Trim());
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int bid)) { MessageBox.Show("Valid Bill ID required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO bills(bid,patientname,amount,status) VALUES(@bid,@pname,@amount,@status)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bid", bid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@amount", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", textBox4.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                BillData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int bid)) { MessageBox.Show("Valid Bill ID required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE bills SET patientname=@pname,amount=@amount,status=@status WHERE bid=@bid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@bid", bid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@amount", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", textBox4.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No bill found with ID: " + bid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                BillData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int bid)) { MessageBox.Show("Valid Bill ID required."); return; }
            if (MessageBox.Show($"Delete bill {bid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM bills WHERE bid=@bid", conn))
                    {
                        cmd.Parameters.AddWithValue("@bid", bid);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = "";
                BillData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDischarge_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int bid)) { MessageBox.Show("Valid Bill ID required."); return; }
            if (MessageBox.Show($"Mark bill {bid} as Paid/Discharged?", "Confirm Discharge", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("UPDATE bills SET status='Paid/Discharged' WHERE bid=@bid", conn))
                    {
                        cmd.Parameters.AddWithValue("@bid", bid);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No bill found with ID: " + bid); return; }
                    }
                }
                MessageBox.Show("Patient discharged successfully!");
                BillData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "bills.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            DataTable dt = dataGridView1.DataSource as DataTable;
            if (dt == null) return;

            using (StreamWriter sw = new StreamWriter(dlg.FileName))
            {
                sw.WriteLine(string.Join(",", dt.Columns.OfType<DataColumn>().Select(c => c.ColumnName).ToArray()));
                foreach (DataRow row in dt.Rows)
                    sw.WriteLine(string.Join(",", row.ItemArray.Select(v => "\"" + v?.ToString() + "\"").ToArray()));
            }
            MessageBox.Show("Exported successfully!");
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
