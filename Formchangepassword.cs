using System;
using System.Windows.Forms;

namespace DayCareCenter
{
    public partial class Formchangepassword : Form
    {
        private readonly Controller controllerObj = new Controller();

        public Formchangepassword()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtOldPassword.Text == "" || txtNewPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("New passwords do not match! Please try again.");
                return;
            }

            if (controllerObj.ChangeTeacherPassword(txtUsername.Text, txtOldPassword.Text, txtNewPassword.Text))
            {
                MessageBox.Show("Password changed successfully!");
                Navigation.GoTo(this, new Form0_teacher());
            }
            else
            {
                MessageBox.Show("Invalid username or old password.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Form0_teacher());
        }
    }
}
