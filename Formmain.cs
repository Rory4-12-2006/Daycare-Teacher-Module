using System;
using System.Windows.Forms;

namespace DayCareCenter
{
    public partial class Formmain : Form
    {
        public Formmain()
        {
            InitializeComponent();
        }

        private void btnTeacher_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Form0_teacher());
        }

        // The other three roles were built by my teammates and are not part of this module.
        private void btnNurse_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Nurse screens are not part of this module.");
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Admin screens are not part of this module.");
        }

        private void btnParent_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Parent screens are not part of this module.");
        }
    }
}
