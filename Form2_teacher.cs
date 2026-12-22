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
    public partial class Form2_teacher : Form
    {
        Controller controllerObj;

        public Form2_teacher()
        {
            InitializeComponent();
            controllerObj = new Controller();
        }

        // ==========================================
        // LOAD: Get Students for this Teacher
        // ==========================================
        private void Form2_teacher_Load(object sender, EventArgs e)
        {
            // 1. Get the list of students from the database
            DataTable dt = controllerObj.GetStudentsForTeacher(Controller.LoggedInTeacherId);

            // 2. Bind the data to the grid
            dgvAttendance.DataSource = dt;

            // 3. Add "Helper Columns" for the interface if they don't exist yet
            // These columns allow the teacher to see the status before saving
            if (!dgvAttendance.Columns.Contains("Status"))
            {
                dgvAttendance.Columns.Add("Status", "Status");
                dgvAttendance.Columns.Add("CheckIn", "In Time");
                dgvAttendance.Columns.Add("CheckOut", "Out Time");
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvAttendance.SelectedRows)
                {
                    row.Cells["Status"].Value = "Present";
                    row.Cells["CheckIn"].Value = DateTime.Now.ToString("HH:mm");
                }
            }
            else
            {
                MessageBox.Show("Please select at least one student.");
            }

        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvAttendance.SelectedRows)
                {
                    // 1. Get the current status safely (handle if it's null)
                    string currentStatus = "";
                    if (row.Cells["Status"].Value != null)
                    {
                        currentStatus = row.Cells["Status"].Value.ToString();
                    }

                    // 2. CHECK: Only allow Check Out if they are currently "Checked In"
                    if (currentStatus == "Checked In")
                    {
                        row.Cells["Status"].Value = "Checked Out";
                        row.Cells["CheckOut"].Value = DateTime.Now.ToString("HH:mm");
                    }
                    else if (currentStatus == "Checked Out")
                    {
                        MessageBox.Show("This student is already checked out.");
                    }
                    else
                    {
                        // If status is "Absent" or empty
                        MessageBox.Show("Cannot Check Out! This student has not Checked In yet.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select at least one student.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1_teacher dashboard = new Form1_teacher();
            dashboard.Show();
            this.Close();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int count = 0;
                foreach (DataGridViewRow row in dgvAttendance.Rows)
                {
                    // Ensure we have a valid Child ID in this row
                    if (row.Cells["CHILD_ID"].Value != null)
                    {
                        int childId = Convert.ToInt32(row.Cells["CHILD_ID"].Value);

                        // Get the time values (handle nulls if they haven't checked in/out)
                        string checkIn = row.Cells["CheckIn"].Value == null ? "" : row.Cells["CheckIn"].Value.ToString();
                        string checkOut = row.Cells["CheckOut"].Value == null ? "" : row.Cells["CheckOut"].Value.ToString();

                        // Only save if there is at least a check-in time
                        if (!string.IsNullOrEmpty(checkIn))
                        {
                            controllerObj.SaveAttendance(childId, dtpAttendanceDate.Value, checkIn, checkOut);
                            count++;
                        }
                    }
                }
                MessageBox.Show("Attendance saved for " + count + " students!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving attendance: " + ex.Message);
            }
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectAll.Checked)
                dgvAttendance.SelectAll();
            else
                dgvAttendance.ClearSelection();
        }
    }
}