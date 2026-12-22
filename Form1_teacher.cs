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
    public partial class Form1_teacher : Form
    {
        Controller controllerObj;
        public Form1_teacher()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        // ==========================================
        // FORM LOAD: Set the Welcome Message
        // ==========================================
        private void Form1_teacher_Load(object sender, EventArgs e)
        {
            // Display the ID of the teacher who just logged in
            // We get this ID from the static variable in Controller.cs
            //lblWelcome.Text = "Welcome Teacher! (ID: " + Controller.LoggedInTeacherId + ")";
            // 3. Get the name from the database using the static ID
            string teacherName = controllerObj.GetTeacherName(Controller.LoggedInTeacherId);

            // 4. Display it
            lblWelcome.Text = "Welcome, " + teacherName + "!";
        }

        // ==========================================
        // MANAGE ATTENDANCE BUTTON
        // ==========================================
        //private void btnManageAttendance_Click(object sender, EventArgs e)
        //{
        //    // Open Form 2
        //    Form2_teacher attendanceForm = new Form2_teacher();
        //    attendanceForm.Show();

        //    // Hide this dashboard
        //    this.Hide();
        //}

        //// ==========================================
        //// DAILY REPORTS BUTTON
        //// ==========================================
        //private void btnDailyReports_Click(object sender, EventArgs e)
        //{
        //    // Open Form 3
        //    form3_teacher reportForm = new form3_teacher();
        //    reportForm.Show();

        //    // Hide this dashboard
        //    this.Hide();
        //}

        // ==========================================
        // LOG OUT BUTTON
        // ==========================================
        //private void btnLogout_Click(object sender, EventArgs e)
        //{
        //    DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //    if (result == DialogResult.Yes)
        //    {
        //        // Reset the logged-in ID
        //        Controller.LoggedInTeacherId = 0;

        //        // Go back to the Main Role Selection Screen
        //        Formmain mainScreen = new Formmain();
        //        mainScreen.Show();

        //        // Close this dashboard
        //        this.Close();
        //    }
        //}

        // Optional: Ensure app closes if X is clicked (prevents hidden windows)
        private void Form1_teacher_FormClosing(object sender, FormClosingEventArgs e)
        {
            // If the user is just navigating to another form, we don't want to exit the app.
            // But if they are closing the dashboard via 'X' without logging out, we should probably stop the app 
            // or go back to main. For simplicity, we usually let the default behavior handle it or map it to logout.
            // You can leave this empty for now.
        }

        private void btnManageAttendance_Click(object sender, EventArgs e)
        {
            // Open Form 2
            Form2_teacher attendanceForm = new Form2_teacher();
            attendanceForm.Show();

            // Hide this dashboard
            this.Hide();
        }

        private void btnDailyReports_Click(object sender, EventArgs e)
        {
           // Open Form 3
             form3_teacher reportForm = new form3_teacher();
            reportForm.Show();

            // Hide this dashboard
            this.Hide();

        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Reset the logged-in ID
                Controller.LoggedInTeacherId = 0;

                // Go back to the Main Role Selection Screen
                Formmain mainScreen = new Formmain();
                mainScreen.Show();

                // Close this dashboard
                this.Close();
            }

        }
        private void Form1_teacher_FormClosed(object sender, FormClosedEventArgs e)
        {
            // If the teacher closes the dashboard, kill the entire app 
            // so it doesn't get stuck in the background.
            Application.Exit();
        }
    }
}