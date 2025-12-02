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
    public partial class doctor : Form
    {
        public doctor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int doctorid = int.Parse(textBox1.Text);
            string doctorname = textBox2.Text;
            string speciality = textBox3.Text;
            string phone = textBox4.Text;
            string department = textBox5.Text;

            string query = "INSERT INTO doctors (doctorid, doctorname, speciality, phone, department) " +
                           "VALUES (@doctorid, @doctorname, @speciality, @phone, @department)";

            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorid", doctorid);
                    cmd.Parameters.AddWithValue("@doctorname", doctorname);
                    cmd.Parameters.AddWithValue("@speciality", speciality); 
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@department", department);

                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Record inserted successfully!");
            DoctorData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                int doctorid = int.Parse(textBox1.Text);
                string doctorname = textBox2.Text;
                string speciality = textBox3.Text;
                string phone = textBox4.Text;
                string department = textBox5.Text;

                string query = "UPDATE doctors SET doctorname=@doctorname, speciality=@speciality, phone=@phone, department=@department WHERE doctorid=@doctorid";

                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@doctorid", doctorid);
                        cmd.Parameters.AddWithValue("@doctorname", doctorname);
                        cmd.Parameters.AddWithValue("@speciality", speciality); 
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@department", department);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            MessageBox.Show("No record found with Doctor ID: " + doctorid);
                            return;
                        }
                    }
                }
                MessageBox.Show("Record updated successfully!");
                DoctorData();
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid Doctor ID. Please enter a valid number.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int doctorid = int.Parse(textBox1.Text);
            

            string query = "delete from doctors where doctorid= @doctorid";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@doctorid", doctorid);
                    
                    cmd.ExecuteNonQuery();
                }

            }
            MessageBox.Show("Record deleted successfully!");
            DoctorData();
        }

        private void doctor_Load(object sender, EventArgs e)
        {

            DoctorData();


        }
        private void DoctorData()
        {
            string query = "select * from doctors";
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
