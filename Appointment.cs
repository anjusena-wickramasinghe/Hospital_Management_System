using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        private void Appointment_Load(object sender, EventArgs e)
        {
            AppointmentData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void AppointmentData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM appointment"
                : "SELECT * FROM appointment WHERE aid LIKE @f OR patientname LIKE @f OR doctorname LIKE @f";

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
            textBox1.Text = row.Cells["aid"].Value?.ToString();
            textBox2.Text = row.Cells["patientname"].Value?.ToString();
            textBox3.Text = row.Cells["doctorname"].Value?.ToString();
            textBox4.Text = row.Cells["status"].Value?.ToString();
            if (row.Cells["date_created"].Value != null && DateTime.TryParse(row.Cells["date_created"].Value.ToString(), out DateTime dt))
                dateTimePicker1.Value = dt;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            AppointmentData(txtSearch.Text.Trim());
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid)) { MessageBox.Show("Valid Appointment ID required."); return; }
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            { MessageBox.Show("Patient name and Doctor name are required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand chk = new MySqlCommand("SELECT COUNT(*) FROM appointment WHERE aid=@aid", conn))
                    {
                        chk.Parameters.AddWithValue("@aid", aid);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0) { MessageBox.Show($"Appointment ID {aid} already exists!"); return; }
                    }
                    string query = "INSERT INTO appointment(aid,patientname,doctorname,date_created,status) VALUES(@aid,@pname,@dname,@date,@status)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@dname", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@status", textBox4.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                AppointmentData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid)) { MessageBox.Show("Valid Appointment ID required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE appointment SET patientname=@pname,doctorname=@dname,date_created=@date,status=@status WHERE aid=@aid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        cmd.Parameters.AddWithValue("@pname", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@dname", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@status", textBox4.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No appointment found with ID: " + aid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                AppointmentData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid)) { MessageBox.Show("Valid Appointment ID required."); return; }
            if (MessageBox.Show($"Delete appointment {aid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM appointment WHERE aid=@aid", conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No appointment found with ID: " + aid); return; }
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = "";
                AppointmentData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
