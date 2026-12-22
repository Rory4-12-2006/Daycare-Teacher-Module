using System;
using System.Windows.Forms;

namespace DayCareCenter
{
    // Teacher dashboard
    public partial class Form1_teacher : Form
    {
        private readonly Controller controllerObj = new Controller();

        public Form1_teacher()
        {
            InitializeComponent();
        }

        private void Form1_teacher_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + controllerObj.GetTeacherName(Controller.LoggedInTeacherId) + "!";
        }

        private void btnManageAttendance_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Form2_teacher());
        }

        private void btnDailyReports_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new form3_teacher());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to log out?", "Log Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                Controller.LoggedInTeacherId = 0;
                Navigation.GoTo(this, new Formmain());
            }
        }
    }
}
