using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hospital_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            timerClock.Start();
            timerClock_Tick(null, null);
            RefreshAll();
            AddHoverEffect(cardPatients, Color.FromArgb(0, 180, 160), Color.FromArgb(0, 150, 136));
            AddHoverEffect(cardDoctors, Color.FromArgb(52, 120, 170), Color.FromArgb(33, 97, 140));
            AddHoverEffect(cardNurses, Color.FromArgb(140, 90, 160), Color.FromArgb(118, 68, 138));
            AddHoverEffect(cardAppointments, Color.FromArgb(230, 100, 20), Color.FromArgb(211, 84, 0));
            AddHoverEffect(cardBills, Color.FromArgb(40, 180, 155), Color.FromArgb(23, 160, 134));
            AddHoverEffect(cardRecords, Color.FromArgb(70, 95, 115), Color.FromArgb(52, 73, 94));
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt");
            lblDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        private void RefreshAll()
        {
            try
            {
                lblcount1.Text = GetCount("patients").ToString();
                lblcount2.Text = GetCount("doctors").ToString();
                lblcount3.Text = GetCount("nurse").ToString();
                lblcount4.Text = GetCount("appointment").ToString();
                lblcount5.Text = GetCount("bills").ToString();
                lblcount6.Text = GetCount("records").ToString();
                LoadRecentAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard error: " + ex.Message);
            }
        }

        private int GetCount(string table)
        {
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand($"SELECT COUNT(*) FROM {table}", conn))
                    return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void LoadRecentAppointments()
        {
            lstActivity.Items.Clear();
            string query = "SELECT patientname, doctorname, date_created, status FROM appointment ORDER BY date_created DESC LIMIT 10";
            using (MySqlConnection conn = new DatabaseConnection().GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string status = reader["status"].ToString();
                        string icon = status.ToLower().Contains("complet") ? "✅" :
                                      status.ToLower().Contains("cancel") ? "❌" : "🕐";
                        lstActivity.Items.Add(
                            $"{icon}  {reader["patientname"],-20}  Dr. {reader["doctorname"],-20}  {reader["date_created"]:yyyy-MM-dd}   [{status}]"
                        );
                    }
                }
            }
        }

        private void AddHoverEffect(Panel card, Color hoverColor, Color normalColor)
        {
            card.MouseEnter += (s, e) => { card.BackColor = hoverColor; card.Cursor = Cursors.Hand; };
            card.MouseLeave += (s, e) => card.BackColor = normalColor;
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += (s, e) => { card.BackColor = hoverColor; card.Cursor = Cursors.Hand; };
                c.MouseLeave += (s, e) => card.BackColor = normalColor;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
    }
}
