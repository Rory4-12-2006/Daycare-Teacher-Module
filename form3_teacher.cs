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
    public partial class form3_teacher : Form
    {
        Controller controllerObj;

        public form3_teacher()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        // ==========================================
        // FORM LOAD: Fill all the dropdown lists
        // ==========================================
        //private void Form3_teacher_Load(object sender, EventArgs e)
        //{
        //    // 1. Get the list of students from the Controller
        //    // We use the static ID to know which teacher is logged in
        //    DataTable dt = controllerObj.GetStudentsForTeacher(Controller.LoggedInTeacherId);

        //    // 2. Bind the data DIRECTLY to the ComboBox (No helper class needed!)
        //    // "DisplayMember" is what the user sees (Name)
        //    // "ValueMember" is the hidden ID we need for the database
        //    cmbChildName.DataSource = dt;
        //    cmbChildName.DisplayMember = "FullName";
        //    cmbChildName.ValueMember = "CHILD_ID";

        //    // 3. Fill the other dropdowns with options
        //    cmbMood.Items.AddRange(new string[] { "Happy", "Sad", "Cranky", "Energetic", "Sleepy", "Calm" });

        //    cmbProtein.Items.AddRange(new string[] { "Chicken", "Beef", "Fish", "Eggs", "Beans", "None" });
        //    cmbCarbs.Items.AddRange(new string[] { "Rice", "Pasta", "Bread", "Potato", "None" });
        //    cmbFruitsVeg.Items.AddRange(new string[] { "Apple", "Banana", "Carrots", "Peas", "Broccoli", "None" });
        //}

        // ==========================================
        // SUBMIT BUTTON
        // ==========================================
        //private void btnSubmit_Click(object sender, EventArgs e)
        //{
        //    // Validation: Ensure a child is selected
        //    if (cmbChildName.SelectedValue == null)
        //    {
        //        MessageBox.Show("Please select a child first.");
        //        return;
        //    }

        //    try
        //    {
        //        // 1. Get the hidden Child ID directly from the dropdown
        //        int childId = Convert.ToInt32(cmbChildName.SelectedValue);

        //        // 2. Format the Nap Times to strings (e.g., "12:30")
        //        string napStart = dtpNapStart.Value.ToString("HH:mm");
        //        string napEnd = dtpNapEnd.Value.ToString("HH:mm");

        //        // 3. Send all data to the Controller
        //        int result = controllerObj.SaveDailyReport(
        //            childId,
        //            dtpReportDate.Value,
        //            cmbProtein.Text,
        //            cmbCarbs.Text,
        //            cmbFruitsVeg.Text,
        //            napStart,
        //            napEnd,
        //            cmbMood.Text,
        //            txtActivityNotes.Text
        //        );

        //        if (result > 0)
        //        {
        //            MessageBox.Show("Daily Report Submitted Successfully!");
        //            // Optional: Clear notes so you can do the next child
        //            txtActivityNotes.Clear();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Error submitting report.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message);
        //    }
        //}

        // ==========================================
        // BACK BUTTON
        // ==========================================
        //private void btnBack_Click(object sender, EventArgs e)
        //{
        //    // Go back to Dashboard
        //    Form1_teacher dashboard = new Form1_teacher();
        //    dashboard.Show();
        //    this.Close();
        //}

        private void form3_teacher_Load_1(object sender, EventArgs e)
        {
            // 1. Get the list of students from the Controller
            // We use the static ID to know which teacher is logged in
            DataTable dt = controllerObj.GetStudentsForTeacher(Controller.LoggedInTeacherId);

            // 2. Bind the data DIRECTLY to the ComboBox (No helper class needed!)
            // "DisplayMember" is what the user sees (Name)
            // "ValueMember" is the hidden ID we need for the database
            cmbChildName.DataSource = dt;
            cmbChildName.DisplayMember = "FullName";
            cmbChildName.ValueMember = "CHILD_ID";

            // 3. Fill the other dropdowns with options
            cmbMood.Items.AddRange(new string[] { "Happy", "Sad", "Cranky", "Energetic", "Sleepy", "Calm" });

            cmbProtein.Items.AddRange(new string[] { "Chicken", "Beef", "Fish", "Eggs", "Beans", "None" });
            cmbCarbs.Items.AddRange(new string[] { "Rice", "Pasta", "Bread", "Potato", "None" });
            cmbFruitsVeg.Items.AddRange(new string[] { "Apple", "Banana", "Carrots", "Peas", "Broccoli", "None" });
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
        // Validation: Ensure a child is selected
            if (cmbChildName.SelectedValue == null)
            {
                MessageBox.Show("Please select a child first.");
                return;
            }

            try
            {
                // 1. Get the hidden Child ID directly from the dropdown
                int childId = Convert.ToInt32(cmbChildName.SelectedValue);

                // 2. Format the Nap Times to strings (e.g., "12:30")
                string napStart = dtpNapStart.Value.ToString("HH:mm");
                string napEnd = dtpNapEnd.Value.ToString("HH:mm");

                // 3. Send all data to the Controller
                int result = controllerObj.SaveDailyReport(
                    childId,
                    dtpReportDate.Value,
                    cmbProtein.Text,
                    cmbCarbs.Text,
                    cmbFruitsVeg.Text,
                    napStart,
                    napEnd,
                    cmbMood.Text,
                    txtActivityNotes.Text
                );

                if (result > 0)
                {
                    MessageBox.Show("Daily Report Submitted Successfully!");
                    // Optional: Clear notes so you can do the next child
                    txtActivityNotes.Clear();
                }
                else
                {
                    MessageBox.Show("Error submitting report.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Go back to Dashboard
            Form1_teacher dashboard = new Form1_teacher();
            dashboard.Show();
            this.Close();
        }
    }
}