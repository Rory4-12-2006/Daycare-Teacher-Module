using System;
using System.Data;
using System.Windows.Forms;

namespace DayCareCenter
{
    // Attendance: check children in and out, then save
    public partial class Form2_teacher : Form
    {
        private readonly Controller controllerObj = new Controller();

        public Form2_teacher()
        {
            InitializeComponent();
            dgvAttendance.ReadOnly = true;
            dtpAttendanceDate.MaxDate = DateTime.Today;
        }

        private void Form2_teacher_Load(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        private void dtpAttendanceDate_ValueChanged(object sender, EventArgs e)
        {
            LoadAttendance();
        }

        // Shows the children with what is already saved for the chosen day.
        private void LoadAttendance()
        {
            DataTable students = controllerObj.GetAttendance(Controller.LoggedInTeacherId, dtpAttendanceDate.Value);

            dgvAttendance.DataSource = students;
            dgvAttendance.Columns["CHILD_ID"].HeaderText = "ID";
            dgvAttendance.Columns["FullName"].HeaderText = "Name";
            dgvAttendance.Columns["CHECK_IN_TIME"].HeaderText = "In Time";
            dgvAttendance.Columns["CHECK_OUT_TIME"].HeaderText = "Out Time";
            chkSelectAll.Checked = false;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (!HasSelection())
                return;

            int skipped = 0;
            foreach (DataGridViewRow row in dgvAttendance.SelectedRows)
            {
                if (CellText(row, "CHECK_IN_TIME") == "")
                    row.Cells["CHECK_IN_TIME"].Value = DateTime.Now.ToString("HH:mm");
                else
                    skipped++;
            }

            if (skipped > 0)
                MessageBox.Show(skipped + " student(s) already checked in.");
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (!HasSelection())
                return;

            int skipped = 0;
            foreach (DataGridViewRow row in dgvAttendance.SelectedRows)
            {
                // A child can only check out after checking in, and only once.
                if (CellText(row, "CHECK_IN_TIME") != "" && CellText(row, "CHECK_OUT_TIME") == "")
                    row.Cells["CHECK_OUT_TIME"].Value = DateTime.Now.ToString("HH:mm");
                else
                    skipped++;
            }

            if (skipped > 0)
                MessageBox.Show(skipped + " student(s) have not checked in yet, or already checked out.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int saved = 0;
            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                string checkIn = CellText(row, "CHECK_IN_TIME");
                if (checkIn == "")
                    continue;

                int childId = Convert.ToInt32(row.Cells["CHILD_ID"].Value);
                if (controllerObj.SaveAttendance(childId, dtpAttendanceDate.Value, checkIn, CellText(row, "CHECK_OUT_TIME")))
                    saved++;
            }
            MessageBox.Show("Attendance saved for " + saved + " student(s).");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Navigation.GoTo(this, new Form1_teacher());
        }

        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSelectAll.Checked)
                dgvAttendance.SelectAll();
            else
                dgvAttendance.ClearSelection();
        }

        private bool HasSelection()
        {
            if (dgvAttendance.SelectedRows.Count > 0)
                return true;

            MessageBox.Show("Please select at least one student.");
            return false;
        }

        private static string CellText(DataGridViewRow row, string column)
        {
            return Convert.ToString(row.Cells[column].Value);
        }
    }
}
