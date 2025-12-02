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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(txtUsername.Text=="admin"&& txtPassword.Text=="1234")
            {
                Main mn = new Main();
                mn.Show();

            }
            else if(txtUsername.Text != "admin" || txtPassword.Text != "1234")
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }
}
