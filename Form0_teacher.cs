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
    public partial class Form0_teacher : Form
    {
        Controller controllerObj;

        public Form0_teacher()
        {
            InitializeComponent();
            
            controllerObj = new Controller();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }


            int teacherId = controllerObj.LoginTeacher(txtUsername.Text, txtPassword.Text);

            if (teacherId > 0)
            {

                Controller.LoggedInTeacherId = teacherId;

                Form1_teacher dashboard = new Form1_teacher();
                dashboard.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password. Please try again.");
            }

        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            // Create the Change Password form
            Formchangepassword changePass = new Formchangepassword();

            // Show it
            changePass.Show();

            // Hide the Login window so it doesn't stay open in the background
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Formmain mainScreen = new Formmain();
            mainScreen.Show();
            this.Close();
        }




        private void Form0_teacher_Load(object sender, EventArgs e)
        {
        }

        //private void Form0_teacher_Load_1(object sender, EventArgs e)
        //{

        //}
        private void Form0_teacher_FormClosed(object sender, FormClosedEventArgs e)
        {
            // This makes sure that if you click 'X' on the login screen, 
            // the hidden Main Menu also closes.
            Application.Exit();
        }
    }
}