using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DayCareCenter
{
    public partial class Formmain : Form
    {
        public Formmain()
        {
            InitializeComponent();
        }

       
        private void Formmain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void Formmain_Load(object sender, EventArgs e)
        {

        }

        private void btnTeacher_Click(object sender, EventArgs e)
        {
            Form0_teacher loginForm = new Form0_teacher();

            loginForm.Show();

            this.Hide();

        }

        private void btnNurse_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nurse Login is not implemented yet.");
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Admin Login is not implemented yet.");
        }

        private void btnParent_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Parent Login is not implemented yet.");
        }
    }
}
