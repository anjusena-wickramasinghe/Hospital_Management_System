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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hospital_Management_System
{
    public partial class Appointment : Form
    {
        public Appointment()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid Appointment ID (numbers only)");
                return;
            }

            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox4.Text;

           
            if (string.IsNullOrWhiteSpace(patientname) || string.IsNullOrWhiteSpace(doctorname))
            {
                MessageBox.Show("Patient name and Doctor name are required!");
                return;
            }

            string query = "INSERT INTO appointment(aid, patientname, doctorname, date_created, status) " +
                           "VALUES (@aid, @patientname, @doctorname, @date_created, @status)";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();

                   
                    string checkQuery = "SELECT COUNT(*) FROM appointment WHERE aid = @aid";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@aid", aid);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Appointment ID {aid} already exists!");
                            return;
                        }
                    }

                   
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        cmd.Parameters.AddWithValue("@patientname", patientname);
                        cmd.Parameters.AddWithValue("@doctorname", doctorname);
                        cmd.Parameters.AddWithValue("@date_created", date_created);
                        cmd.Parameters.AddWithValue("@status", status);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record inserted successfully!");
                            AppointmentData(); 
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
            
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid Appointment ID (numbers only)");
                return;
            }

            string patientname = textBox2.Text;
            string doctorname = textBox3.Text;
            string date_created = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string status = textBox4.Text;

            
            if (string.IsNullOrWhiteSpace(patientname) || string.IsNullOrWhiteSpace(doctorname))
            {
                MessageBox.Show("Patient name and Doctor name are required!");
                return;
            }

            string query = "UPDATE appointments SET patientname=@patientname, doctorname=@doctorname, " +
                           "date_created=@date_created, status=@status WHERE aid=@aid";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);
                        cmd.Parameters.AddWithValue("@patientname", patientname);
                        cmd.Parameters.AddWithValue("@doctorname", doctorname);
                        cmd.Parameters.AddWithValue("@date_created", date_created);
                        cmd.Parameters.AddWithValue("@status", status);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("No appointment found with ID: " + aid);
                        }
                        else
                        {
                            MessageBox.Show("Record updated successfully!");
                            AppointmentData();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int aid))
            {
                MessageBox.Show("Please enter a valid Appointment ID (numbers only)");
                return;
            }

            
            DialogResult result = MessageBox.Show($"Are you sure you want to delete appointment {aid}?",
                                               "Confirm Delete",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string query = "DELETE FROM appointments WHERE aid=@aid";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@aid", aid);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show($"No appointment found with ID: {aid}");
                        }
                        else
                        {
                            MessageBox.Show("Record deleted successfully!");
                            AppointmentData(); 

                            
                            textBox1.Text = "";
                            textBox2.Text = "";
                            textBox3.Text = "";
                            textBox4.Text = "";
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

        private void Appointment_Load(object sender, EventArgs e)
        {
            AppointmentData();


        }
        private void AppointmentData()
        {
            string query = "select * from appointments";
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}
