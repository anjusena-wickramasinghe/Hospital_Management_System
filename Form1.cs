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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new DatabaseConnection().GetConnection())
                {
                    conn.Open();

                    // Create users table if it doesn't exist and seed default admin
                    string createTable = @"CREATE TABLE IF NOT EXISTS users (
                        userid INT PRIMARY KEY AUTO_INCREMENT,
                        username VARCHAR(50) NOT NULL UNIQUE,
                        password VARCHAR(100) NOT NULL
                    );";
                    using (MySqlCommand createCmd = new MySqlCommand(createTable, conn))
                        createCmd.ExecuteNonQuery();

                    // Seed admin if table is empty
                    using (MySqlCommand countCmd = new MySqlCommand("SELECT COUNT(*) FROM users", conn))
                    {
                        int count = Convert.ToInt32(countCmd.ExecuteScalar());
                        if (count == 0)
                        {
                            using (MySqlCommand seedCmd = new MySqlCommand("INSERT INTO users(username,password) VALUES('admin','1234')", conn))
                                seedCmd.ExecuteNonQuery();
                        }
                    }

                    string query = "SELECT COUNT(*) FROM users WHERE username=@u AND password=@p";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count > 0)
                        {
                            new Main().Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }
    }
}
