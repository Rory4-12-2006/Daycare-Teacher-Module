using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace DayCareCenter
{

    public partial class Formchangepassword : Form
    {
        Controller controllerObj;
        public Formchangepassword()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Formchangepassword_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1.Validation: Check for empty boxes
            if (txtUsername.Text == "" || txtOldPassword.Text == "" || txtNewPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // 2. Validation: Check if New Password and Confirm Password match
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("New passwords do not match! Please try again.");
                return;
            }

            // 3. Call Controller to try and update
            int result = controllerObj.ChangeTeacherPassword(txtUsername.Text, txtOldPassword.Text, txtNewPassword.Text);

            if (result > 0)
            {
                MessageBox.Show("Password changed successfully!");

                // Go back to login
                Form0_teacher login = new Form0_teacher();
                login.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Invalid Username or Old Password.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form0_teacher login = new Form0_teacher();
            login.Show();
            this.Close();

        }
        // Prevent app from getting stuck if closed via X
        private void Form_ChangePassword_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}


