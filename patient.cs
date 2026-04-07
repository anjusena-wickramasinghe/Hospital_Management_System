using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class patient : Form
    {
        public patient()
        {
            InitializeComponent();
        }

        private void patient_Load(object sender, EventArgs e)
        {
            patientData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void patientData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM patients"
                : "SELECT * FROM patients WHERE patientid LIKE @f OR patientname LIKE @f";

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
            textBox1.Text = row.Cells["patientid"].Value?.ToString();
            textBox3.Text = row.Cells["patientname"].Value?.ToString();
            textBox2.Text = row.Cells["age"].Value?.ToString();
            textBox4.Text = row.Cells["gender"].Value?.ToString();
            textBox5.Text = row.Cells["address"].Value?.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            patientData(txtSearch.Text.Trim());
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int patientid)) { MessageBox.Show("Valid Patient ID required."); return; }
            if (!int.TryParse(textBox2.Text, out int age)) { MessageBox.Show("Valid Age required."); return; }
            string patientname = textBox3.Text.Trim();
            if (string.IsNullOrWhiteSpace(patientname)) { MessageBox.Show("Patient name required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand chk = new MySqlCommand("SELECT COUNT(*) FROM patients WHERE patientid=@id", conn))
                    {
                        chk.Parameters.AddWithValue("@id", patientid);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0) { MessageBox.Show($"Patient ID {patientid} already exists!"); return; }
                    }
                    string query = "INSERT INTO patients(patientid,patientname,age,gender,address) VALUES(@id,@name,@age,@gender,@addr)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", patientid);
                        cmd.Parameters.AddWithValue("@name", patientname);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@addr", textBox5.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                patientData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int patientid)) { MessageBox.Show("Valid Patient ID required."); return; }
            if (!int.TryParse(textBox2.Text, out int age)) { MessageBox.Show("Valid Age required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE patients SET patientname=@name,age=@age,gender=@gender,address=@addr WHERE patientid=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", patientid);
                        cmd.Parameters.AddWithValue("@name", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@addr", textBox5.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No patient found with ID: " + patientid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                patientData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int patientid)) { MessageBox.Show("Valid Patient ID required."); return; }
            if (MessageBox.Show($"Delete patient {patientid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM patients WHERE patientid=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", patientid);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No patient found with ID: " + patientid); return; }
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = textBox5.Text = "";
                patientData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "CSV files|*.csv", FileName = "patients.csv" };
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
    }
}
