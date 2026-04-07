using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class MedicalRecord : Form
    {
        public MedicalRecord()
        {
            InitializeComponent();
        }

        private void MedicalRecord_Load(object sender, EventArgs e)
        {
            RecordData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void RecordData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM records"
                : "SELECT * FROM records WHERE mid LIKE @f OR patientname LIKE @f OR doctorname LIKE @f";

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
            textBox1.Text = row.Cells["mid"].Value?.ToString();
            textBox2.Text = row.Cells["patientname"].Value?.ToString();
            textBox3.Text = row.Cells["doctorname"].Value?.ToString();
            textBox4.Text = row.Cells["nurse"].Value?.ToString();
            textBox5.Text = row.Cells["diagnosis"].Value?.ToString();
            textBox6.Text = row.Cells["prescription"].Value?.ToString();
            textBox7.Text = row.Cells["treatment"].Value?.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RecordData(txtSearch.Text.Trim());
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int mid)) { MessageBox.Show("Valid Medical Record ID required."); return; }
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            { MessageBox.Show("Patient name and Doctor name are required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand chk = new MySqlCommand("SELECT COUNT(*) FROM records WHERE mid=@mid", conn))
                    {
                        chk.Parameters.AddWithValue("@mid", mid);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0) { MessageBox.Show($"Record ID {mid} already exists!"); return; }
                    }
                    string query = "INSERT INTO records(mid,patientname,doctorname,nurse,diagnosis,prescription,treatment) VALUES(@mid,@pname,@dname,@nurse,@diag,@presc,@treat)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@dname", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@nurse", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@diag", textBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@presc", textBox6.Text.Trim());
                        cmd.Parameters.AddWithValue("@treat", textBox7.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                RecordData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int mid)) { MessageBox.Show("Valid Medical Record ID required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE records SET patientname=@pname,doctorname=@dname,nurse=@nurse,diagnosis=@diag,prescription=@presc,treatment=@treat WHERE mid=@mid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@dname", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@nurse", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@diag", textBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@presc", textBox6.Text.Trim());
                        cmd.Parameters.AddWithValue("@treat", textBox7.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No record found with ID: " + mid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                RecordData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int mid)) { MessageBox.Show("Valid Medical Record ID required."); return; }
            if (MessageBox.Show($"Delete record {mid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM records WHERE mid=@mid", conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mid);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = textBox5.Text = textBox6.Text = textBox7.Text = "";
                RecordData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
