using System;
using System.Windows.Forms;

namespace DayCareCenter
{
    // Teacher login
    public partial class Form0_teacher : Form
    {
        private readonly Controller controllerObj = new Controller();

        public Form0_teacher()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            int teacherId = controllerObj.LoginTeacher(txtUsername.Text, txtPassword.Text);
            if (teacherId == 0)
            {
                MessageBox.Show("Invalid username or password. Please try again.");
                return;
            }

            Controller.LoggedInTeacherId = teacherId;
            Navigation.GoTo(this, new Form1_teacher());
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Formchangepassword());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Formmain());
        }
    }
}
