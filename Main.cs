using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            StyleNavButton(button1, "🧑⚕️  Patients");
            StyleNavButton(button2, "👨⚕️  Doctors");
            StyleNavButton(button3, "👩⚕️  Nurses");
            StyleNavButton(button4, "📅  Appointments");
            StyleNavButton(button5, "📋  Medical Records");
            StyleNavButton(button6, "💰  Bills");
            StyleNavButton(button7, "📊  Dashboard");
            StyleNavButton(btnLogout, "🚪  Logout");
        }

        private void StyleNavButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(22, 160, 133);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(26, 188, 156);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(22, 160, 133);
        }

        private void button1_Click(object sender, EventArgs e) { new patient().Show(); }
        private void button2_Click(object sender, EventArgs e) { new doctor().Show(); }
        private void button3_Click(object sender, EventArgs e) { new Nurse().Show(); }
        private void button4_Click(object sender, EventArgs e) { new Appointment().Show(); }
        private void button5_Click(object sender, EventArgs e) { new MedicalRecord().Show(); }
        private void button6_Click(object sender, EventArgs e) { new Bill().Show(); }
        private void button7_Click(object sender, EventArgs e) { new Dashboard().Show(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new Form1().Show();
                this.Close();
            }
        }
    }
}
