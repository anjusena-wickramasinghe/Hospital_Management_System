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
    public partial class Nurse : Form
    {
        public Nurse()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int nurseid))
            {
                MessageBox.Show("Please enter a valid Nurse ID (numbers only)");
                return;
            }

            string nursename = textBox2.Text.Trim();
            string phone = textBox3.Text.Trim();
            string department = textBox4.Text.Trim();

            if (string.IsNullOrWhiteSpace(nursename))
            {
                MessageBox.Show("Nurse name cannot be empty!");
                return;
            }

            string query = "INSERT INTO nurse(nurseid, nursename, phone, department) " +
                           "VALUES (@nurseid, @nursename, @phone, @department)";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();

                    
                    string checkQuery = "SELECT COUNT(*) FROM nurse WHERE nurseid = @nurseid";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@nurseid", nurseid);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show($"Nurse ID {nurseid} already exists!");
                            return;
                        }
                    }

                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nurseid", nurseid);
                        cmd.Parameters.AddWithValue("@nursename", nursename);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@department", department);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record inserted successfully!");
                            NurseData();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"MySQL Error #{ex.Number}:\n{ex.Message}\n\n" +
                              $"Verify your table structure matches:\n" +
                              $"nurseid INT, nursename VARCHAR, phone VARCHAR, department VARCHAR");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (!int.TryParse(textBox1.Text, out int nurseid))
            {
                MessageBox.Show("Please enter a valid Nurse ID (numbers only)");
                return;
            }

            string nursename = textBox2.Text;
            string phone = textBox3.Text;
            string department = textBox4.Text;
            string speciality = ""; 

            if (string.IsNullOrWhiteSpace(nursename))
            {
                MessageBox.Show("Nurse name cannot be empty!");
                return;
            }

            string query = "UPDATE nurse SET nursename=@nursename, speciality=@speciality, phone=@phone, department=@department WHERE nurseid=@nurseid";

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nurseid", nurseid);
                        cmd.Parameters.AddWithValue("@nursename", nursename);
                        cmd.Parameters.AddWithValue("@speciality", speciality); 
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@department", department);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("No nurse found with ID: " + nurseid);
                        }
                        else
                        {
                            MessageBox.Show("Record updated successfully!");
                            NurseData();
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

        private void button3_Click(object sender, EventArgs e)
        {
            int nurseid = int.Parse(textBox1.Text);
            

            string query = "delete from nurse where nurseid= @nurseid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nurseid", nurseid);
                    cmd.ExecuteNonQuery();

                }

            }
            MessageBox.Show("Record deleted successfully!");
            NurseData();
        }

        private void Nurse_Load(object sender, EventArgs e)
        {
            NurseData();


        }
        private void NurseData()
        {
            string query = "select * from nurse";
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}
