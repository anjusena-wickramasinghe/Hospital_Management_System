using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Management_System
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            patient pt = new patient();
            pt.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            doctor dr = new doctor();
            dr.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Nurse ne = new Nurse();
            ne.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Appointment at = new Appointment();
            at.Show();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            MedicalRecord md = new MedicalRecord();
            md.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Bill bl = new Bill();
            bl.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Dashboard bb = new Dashboard();
            bb.Show();
        }
    }
}
