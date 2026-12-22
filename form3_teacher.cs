using System;
using System.Windows.Forms;

namespace DayCareCenter
{
    // Daily report: meals, nap, mood and notes for one child
    public partial class form3_teacher : Form
    {
        private readonly Controller controllerObj = new Controller();

        public form3_teacher()
        {
            InitializeComponent();
            dtpReportDate.MaxDate = DateTime.Today;
            dtpNapStart.Value = DateTime.Today.AddHours(12);
            dtpNapEnd.Value = DateTime.Today.AddHours(13);
        }

        private void form3_teacher_Load(object sender, EventArgs e)
        {
            // The list shows the name, and keeps the ID for the database.
            cmbChildName.DisplayMember = "FullName";
            cmbChildName.ValueMember = "CHILD_ID";
            cmbChildName.DataSource = controllerObj.GetStudentsForTeacher(Controller.LoggedInTeacherId);

            cmbMood.Items.AddRange(new string[] { "Happy", "Sad", "Cranky", "Energetic", "Sleepy", "Calm" });
            cmbProtein.Items.AddRange(new string[] { "Chicken", "Beef", "Fish", "Eggs", "Beans", "None" });
            cmbCarbs.Items.AddRange(new string[] { "Rice", "Pasta", "Bread", "Potato", "None" });
            cmbFruitsVeg.Items.AddRange(new string[] { "Apple", "Banana", "Carrots", "Peas", "Broccoli", "None" });
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbChildName.SelectedValue == null)
            {
                MessageBox.Show("Please select a child first.");
                return;
            }
            if (cmbMood.Text == "" || cmbProtein.Text == "" || cmbCarbs.Text == "" || cmbFruitsVeg.Text == "")
            {
                MessageBox.Show("Please choose the mood and the meals.");
                return;
            }
            if (dtpNapEnd.Value.TimeOfDay < dtpNapStart.Value.TimeOfDay)
            {
                MessageBox.Show("The nap cannot end before it starts.");
                return;
            }

            bool saved = controllerObj.SaveDailyReport(
                Convert.ToInt32(cmbChildName.SelectedValue),
                dtpReportDate.Value,
                cmbProtein.Text,
                cmbCarbs.Text,
                cmbFruitsVeg.Text,
                dtpNapStart.Value.ToString("HH:mm"),
                dtpNapEnd.Value.ToString("HH:mm"),
                cmbMood.Text,
                txtActivityNotes.Text);

            if (saved)
            {
                MessageBox.Show("Daily report submitted successfully!");
                txtActivityNotes.Clear();
            }
            else
            {
                MessageBox.Show("The report was not saved.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Form1_teacher());
        }
    }
}
