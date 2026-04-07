using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class Nurse : Form
    {
        public Nurse()
        {
            InitializeComponent();
        }

        private void Nurse_Load(object sender, EventArgs e)
        {
            NurseData();
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void NurseData(string filter = "")
        {
            string query = string.IsNullOrWhiteSpace(filter)
                ? "SELECT * FROM nurse"
                : "SELECT * FROM nurse WHERE nurseid LIKE @f OR nursename LIKE @f";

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
            textBox1.Text = row.Cells["nurseid"].Value?.ToString();
            textBox2.Text = row.Cells["nursename"].Value?.ToString();
            textBox3.Text = row.Cells["phone"].Value?.ToString();
            textBox4.Text = row.Cells["department"].Value?.ToString();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            NurseData(txtSearch.Text.Trim());
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int nurseid)) { MessageBox.Show("Valid Nurse ID required."); return; }
            string nursename = textBox2.Text.Trim();
            if (string.IsNullOrWhiteSpace(nursename)) { MessageBox.Show("Nurse name required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand chk = new MySqlCommand("SELECT COUNT(*) FROM nurse WHERE nurseid=@id", conn))
                    {
                        chk.Parameters.AddWithValue("@id", nurseid);
                        if (Convert.ToInt32(chk.ExecuteScalar()) > 0) { MessageBox.Show($"Nurse ID {nurseid} already exists!"); return; }
                    }
                    string query = "INSERT INTO nurse(nurseid,nursename,phone,department) VALUES(@id,@name,@phone,@dept)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", nurseid);
                        cmd.Parameters.AddWithValue("@name", nursename);
                        cmd.Parameters.AddWithValue("@phone", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@dept", textBox4.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record inserted successfully!");
                NurseData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int nurseid)) { MessageBox.Show("Valid Nurse ID required."); return; }
            string nursename = textBox2.Text.Trim();
            if (string.IsNullOrWhiteSpace(nursename)) { MessageBox.Show("Nurse name required."); return; }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    string query = "UPDATE nurse SET nursename=@name,phone=@phone,department=@dept WHERE nurseid=@id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", nurseid);
                        cmd.Parameters.AddWithValue("@name", nursename);
                        cmd.Parameters.AddWithValue("@phone", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@dept", textBox4.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        if (rows == 0) { MessageBox.Show("No nurse found with ID: " + nurseid); return; }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                NurseData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int nurseid)) { MessageBox.Show("Valid Nurse ID required."); return; }
            if (MessageBox.Show($"Delete nurse {nurseid}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM nurse WHERE nurseid=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", nurseid);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Record deleted successfully!");
                textBox1.Text = textBox2.Text = textBox3.Text = textBox4.Text = "";
                NurseData();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
