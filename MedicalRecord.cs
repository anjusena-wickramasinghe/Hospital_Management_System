using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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


        }
        private void RecordData()
        {
            string query = "select * from records";
            string connectionString = "server=localhost;Database=HospitalDB;Uid=root;pwd=Anji#se2003;";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;

                }
            }
        }


        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Input validation
            if (!int.TryParse(textBox1.Text, out int mid))
            {
                MessageBox.Show("Please enter a valid Medical Record ID (numbers only)");
                return;
            }

            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string nurse = textBox4.Text;
            string diagnosis = textBox5.Text;
            string prescription = textBox6.Text;
            string treatment = textBox7.Text;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(patientname) || string.IsNullOrWhiteSpace(doctorname))
            {
                MessageBox.Show("Patient name and Doctor name are required!");
                return;
            }

            string query = "INSERT INTO appointments(mid, patientname, doctorname, nurse, diagnosis, prescription, treatment) " +
                           "VALUES (@mid, @patientname, @doctorname, @nurse, @diagnosis, @prescription, @treatment)";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();

                    // First check if medical ID already exists
                    string checkQuery = "SELECT COUNT(*) FROM records WHERE mid = @mid";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@mid", mid);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Medical Record ID {mid} already exists!");
                            return;
                        }
                    }

                    // Insert new record
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@mid", mid);
                        cmd.Parameters.AddWithValue("@patientname", patientname);
                        cmd.Parameters.AddWithValue("@doctorname", doctorname); // Fixed missing @
                        cmd.Parameters.AddWithValue("@nurse", nurse);
                        cmd.Parameters.AddWithValue("@diagnosis", diagnosis);
                        cmd.Parameters.AddWithValue("@prescription", prescription);
                        cmd.Parameters.AddWithValue("@treatment", treatment); // Fixed typo

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record inserted successfully!");
                            RecordData(); // Refresh your data view
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database error #{ex.Number}: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int mid = int.Parse(textBox1.Text);
            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string nurse = textBox4.Text;
            string diagnosis = textBox5.Text;
            string prescription = textBox6.Text;
            string treatment = textBox7.Text;


            string query = "update appointments set mid=@MID,patientname=@patientname,doctorname=@doctorname,nurse=@nurse,diagnosis=@diagnosis,prescription=@prescription,treatment=@treatment)";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mid", mid);
                    cmd.Parameters.AddWithValue("@patientname", patientname);
                    cmd.Parameters.AddWithValue("doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@nurse", nurse);
                    cmd.Parameters.AddWithValue("@diagnosis", diagnosis);
                    cmd.Parameters.AddWithValue("@prescription", prescription);
                    cmd.Parameters.AddWithValue("@tretment", treatment);



                    cmd.ExecuteNonQuery();
                }

            }
            MessageBox.Show("Record update successfully!");

            RecordData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int mid = int.Parse(textBox1.Text);


            string query = "delete from record where mid= @mid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mid", mid);

                    cmd.ExecuteNonQuery();
                }

            }
            MessageBox.Show("Record deleted successfully!");

            RecordData();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
