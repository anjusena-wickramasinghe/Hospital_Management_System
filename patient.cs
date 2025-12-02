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
    public partial class patient : Form
    {
        public patient()
        {
            InitializeComponent();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(textBox1.Text, out int patientid))
            {
                MessageBox.Show("Please enter a valid Patient ID (numbers only).");
                return;
            }

            if (!int.TryParse(textBox2.Text, out int age))
            {
                MessageBox.Show("Please enter a valid Age (numbers only).");
                return;
            }

            string patientname = textBox3.Text.Trim();
            string gender = textBox4.Text.Trim();
            string address = textBox5.Text.Trim();

            
            if (string.IsNullOrWhiteSpace(patientname))
            {
                MessageBox.Show("Patient name cannot be empty!");
                return;
            }

            string query = "INSERT INTO patients(patientid, patientname, age, gender, address) " +
                           "VALUES (@patientid, @patientname, @age, @gender, @address)";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM patients WHERE patientid = @patientid";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@patientid", patientid);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Patient ID {patientid} already exists!");
                            return;
                        }
                    }

                   
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@patientid", patientid);
                        cmd.Parameters.AddWithValue("@patientname", patientname);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@address", address);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record inserted successfully!");
                            patientData(); 
                        }
                        else
                        {
                            MessageBox.Show("No records were inserted.");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
               
                switch (ex.Number)
                {
                    case 1062: 
                        MessageBox.Show($"Patient ID {patientid} already exists!");
                        break;
                    case 1406: 
                        MessageBox.Show("One of the values is too long for the database field.");
                        break;
                    default:
                        MessageBox.Show($"MySQL Error {ex.Number}: {ex.Message}");
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}");
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(textBox1.Text, out int patientid))
            {
                MessageBox.Show("Please enter a valid Patient ID (numbers only)");
                return;
            }

            if (!int.TryParse(textBox3.Text, out int age))
            {
                MessageBox.Show("Please enter a valid Age (numbers only)");
                return;
            }

            string patientname = textBox2.Text;
            string gender = textBox4.Text;
            string address = textBox5.Text;

           
            string query = "UPDATE patients SET patientname=@patientname, age=@age, gender=@gender, address=@address WHERE patientid=@patientid";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@patientid", patientid);
                        cmd.Parameters.AddWithValue("@patientname", patientname);
                        cmd.Parameters.AddWithValue("@age", age);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@address", address);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("No patient found with ID: " + patientid);
                        }
                        else
                        {
                            MessageBox.Show("Record updated successfully");
                            patientData();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(textBox1.Text, out int patientid))
            {
                MessageBox.Show("Please enter a valid Patient ID (numbers only)");
                return;
            }

           
            DialogResult result = MessageBox.Show($"Are you sure you want to delete patient with ID {patientid}?",
                                               "Confirm Delete",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string query = "DELETE FROM patients WHERE patientid=@patientid";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@patientid", patientid);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show($"No patient found with ID: {patientid}");
                        }
                        else
                        {
                            MessageBox.Show("Record deleted successfully");
                            patientData(); 

                            
                            textBox1.Text = "";
                            textBox2.Text = "";
                            textBox3.Text = "";
                            textBox4.Text = "";
                            textBox5.Text = "";
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void patient_Load(object sender, EventArgs e)
        {
            try
            {
                patientData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patient data: {ex.Message}");
            }
        }
        private void patientData()
        {
            string query = "select * from patients";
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
    }
}
