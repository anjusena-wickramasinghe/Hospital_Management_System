using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class doctor : Form
    {
        public doctor()
        {
            InitializeComponent();
        }

        private void doctor_Load(object sender, EventArgs e)
        {
            DoctorData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void DoctorData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM doctors"
                : "SELECT * FROM doctors WHERE doctorid LIKE @f OR doctorname LIKE @f";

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
            textBox1.Text = row.Cells["doctorid"].Value?.ToString();
            textBox2.Text = row.Cells["doctorname"].Value?.ToString();
            textBox3.Text = row.Cells["speciality"].Value?.ToString();
            textBox4.Text = row.Cells["phone"].Value?.ToString();
            textBox5.Text = row.Cells["department"].Value?.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            DoctorData(txtSearch.Text.Trim());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int doctorid)) { MessageBox.Show("Valid Doctor ID required."); return; }
            string doctorname = textBox2.Text.Trim();
            if (string.IsNullOrWhiteSpace(doctorname)) { MessageBox.Show("Doctor name required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO doctors(doctorid,doctorname,speciality,phone,department) VALUES(@id,@name,@spec,@phone,@dept)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", doctorid);
                        cmd.Parameters.AddWithValue("@name", doctorname);
                        cmd.Parameters.AddWithValue("@spec", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@dept", textBox5.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                DoctorData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int doctorid)) { MessageBox.Show("Valid Doctor ID required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE doctors SET doctorname=@name,speciality=@spec,phone=@phone,department=@dept WHERE doctorid=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", doctorid);
                        cmd.Parameters.AddWithValue("@name", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@spec", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@dept", textBox5.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No doctor found with ID: " + doctorid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                DoctorData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int doctorid)) { MessageBox.Show("Valid Doctor ID required."); return; }
            if (MessageBox.Show($"Delete doctor {doctorid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM doctors WHERE doctorid=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", doctorid);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = textBox5.Text = "";
                DoctorData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
