using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace DayCareCenter
{
    public class Controller
    {
        DBManager dbMan;

        // 1. STATIC VARIABLE: Stores the ID of the teacher who is currently logged in.
        // We make it 'static' so it is shared across all forms.
        public static int LoggedInTeacherId = 0;

        public Controller()
        {
            dbMan = new DBManager();
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

        // =========================================================================
        //  FUNCTION 1: LOGIN TEACHER
        //  Checks if username/password matches. Returns ID if success, 0 if fail.
        // =========================================================================
        public int LoginTeacher(string username, string password)
        {
            string query = "SELECT TEACHER_ID FROM TEACHER WHERE USER_NAME = '" + username + "' AND PASSWORD = '" + password + "'";
            object result = dbMan.ExecuteScalar(query);

            if (result != null)
                return Convert.ToInt32(result);
            else
                return 0;
        }
        public string GetTeacherName(int teacherId)
        {
            string query = "SELECT F_NAME + ' ' + L_NAME FROM TEACHER WHERE TEACHER_ID = " + teacherId;
            object result = dbMan.ExecuteScalar(query);

            if (result != null)
                return result.ToString();
            else
                return "Teacher";
        }
        public int ChangeTeacherPassword(string username, string oldPassword, string newPassword)
        {
            // We try to update the password ONLY if the username AND old password are correct.
            string query = "UPDATE TEACHER SET PASSWORD = '" + newPassword + "' " +
                           "WHERE USER_NAME = '" + username + "' AND PASSWORD = '" + oldPassword + "'";

            // ExecuteNonQuery returns the number of rows affected.
            // If it returns 1, it worked. If 0, the username or old password was wrong.
            return dbMan.ExecuteNonQuery(query);
        }
        // =========================================================================
        //  FUNCTION 2: GET STUDENTS LIST
        //  Gets all children assigned to the logged-in teacher's classes.
        // =========================================================================
        public DataTable GetStudentsForTeacher(int teacherId)
        {
            string query = @"
                SELECT DISTINCT C.CHILD_ID, C.F_NAME + ' ' + C.L_NAME AS FullName
                FROM TEACHER_CLASS TC
                JOIN CLASS CL ON TC.CLASS_ID = CL.CLASS_ID
                JOIN CHILD_CLASS CC ON CL.CLASS_ID = CC.CLASS_ID
                JOIN CHILD C ON CC.CHILD_ID = C.CHILD_ID
                WHERE TC.TEACHER_ID = " + teacherId;

            return dbMan.ExecuteReader(query);
        }

        // =========================================================================
        //  FUNCTION 3: SAVE ATTENDANCE
        //  Inserts a new record or Updates if one already exists for today.
        // =========================================================================
        public int SaveAttendance(int childId, DateTime date, string checkIn, string checkOut)
        {
            string dateStr = date.ToString("yyyy-MM-dd");

            // Check if a record already exists for this child on this day
            string checkQuery = "SELECT COUNT(*) FROM DAILY_RECORD WHERE CHILD_ID = " + childId + " AND DATE_RECORDED = '" + dateStr + "' AND RECNUM = 1";
            object result = dbMan.ExecuteScalar(checkQuery);
            int count = (result != null) ? Convert.ToInt32(result) : 0;

            string query;
            if (count > 0)
            {
                // Update existing record
                query = "UPDATE DAILY_RECORD SET CHECK_IN_TIME = '" + checkIn + "', CHECK_OUT_TIME = '" + checkOut + "' " +
                        "WHERE CHILD_ID = " + childId + " AND DATE_RECORDED = '" + dateStr + "' AND RECNUM = 1";
            }
            else
            {
                // Insert new record
                query = "INSERT INTO DAILY_RECORD (CHILD_ID, RECNUM, DATE_RECORDED, CHECK_IN_TIME, CHECK_OUT_TIME) " +
                        "VALUES (" + childId + ", 1, '" + dateStr + "', '" + checkIn + "', '" + checkOut + "')";
            }

            return dbMan.ExecuteNonQuery(query);
        }

        // =========================================================================
        //  FUNCTION 4: SAVE DAILY REPORT
        //  Saves food, nap, and mood data.
        // =========================================================================
        //public int SaveDailyReport(int childId, DateTime date, string protein, string carbs, string fruitVeg,
        //                           string napStart, string napEnd, string mood, string notes)
        //{
        //    string dateStr = date.ToString("yyyy-MM-dd");

        //    // Check if record exists
        //    string checkQuery = "SELECT COUNT(*) FROM DAILY_RECORD WHERE CHILD_ID = " + childId + " AND DATE_RECORDED = '" + dateStr + "' AND RECNUM = 1";
        //    object result = dbMan.ExecuteScalar(checkQuery);
        //    int count = (result != null) ? Convert.ToInt32(result) : 0;

        //    string query;
        //    if (count == 0)
        //    {
        //        // Insert new
        //        query = "INSERT INTO DAILY_RECORD (CHILD_ID, RECNUM, DATE_RECORDED, CHECK_IN_TIME, FOOD_PROTEIN, FOOD_CARBS, FOOD_FRUITS_AND_VEGETABLES, NAP_START_TIME, NAP_END_TIME, MOOD, ACTIVITY_NOTES) " +
        //                "VALUES (" + childId + ", 1, '" + dateStr + "', '00:00', '" + protein + "', '" + carbs + "', '" + fruitVeg + "', '" + napStart + "', '" + napEnd + "', '" + mood + "', '" + notes + "')";
        //    }
        //    else
        //    {
        //        // Update existing
        //        query = "UPDATE DAILY_RECORD SET " +
        //                "FOOD_PROTEIN = '" + protein + "', " +
        //                "FOOD_CARBS = '" + carbs + "', " +
        //                "FOOD_FRUITS_AND_VEGETABLES = '" + fruitVeg + "', " +
        //                "NAP_START_TIME = '" + napStart + "', " +
        //                "NAP_END_TIME = '" + napEnd + "', " +
        //                "MOOD = '" + mood + "', " +
        //                "ACTIVITY_NOTES = '" + notes + "' " +
        //                "WHERE CHILD_ID = " + childId + " AND DATE_RECORDED = '" + dateStr + "' AND RECNUM = 1";
        //    }

        //    return dbMan.ExecuteNonQuery(query);
        //}
        // ==========================================
        // UPDATED FUNCTION: Save Daily Report (With Error Debugging)
        // ==========================================
        public int SaveDailyReport(int childId, DateTime date, string protein, string carbs, string fruitVeg, string napStart, string napEnd, string mood, string notes)
        {
            // 1. Clean data
            notes = notes.Replace("'", "");
            string dateStr = date.ToString("yyyy-MM-dd");

            // 2. Setup Connection
            string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DaycareManagement;Integrated Security=True";

            using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // STEP A: Check if a report ALREADY exists for this specific date
                    string checkQuery = "SELECT RECNUM FROM DAILY_RECORD WHERE CHILD_ID = " + childId + " AND DATE_RECORDED = '" + dateStr + "'";
                    System.Data.SqlClient.SqlCommand checkCmd = new System.Data.SqlClient.SqlCommand(checkQuery, conn);
                    object existingRecNum = checkCmd.ExecuteScalar();

                    string query;

                    if (existingRecNum != null)
                    {
                        // === SCENARIO 1: UPDATE EXISTING ===
                        // We found a report for today. Let's just update the details.
                        int recNum = Convert.ToInt32(existingRecNum);

                        query = "UPDATE DAILY_RECORD SET " +
                                "FOOD_PROTEIN = '" + protein + "', " +
                                "FOOD_CARBS = '" + carbs + "', " +
                                "FOOD_FRUITS_AND_VEGETABLES = '" + fruitVeg + "', " +
                                "NAP_START_TIME = '" + napStart + "', " +
                                "NAP_END_TIME = '" + napEnd + "', " +
                                "MOOD = '" + mood + "', " +
                                "ACTIVITY_NOTES = '" + notes + "' " +
                                "WHERE CHILD_ID = " + childId + " AND RECNUM = " + recNum;
                    }
                    else
                    {
                        // === SCENARIO 2: INSERT NEW (WITH HISTORY) ===
                        // No report for today. We need a NEW Record Number (e.g., 1, 2, 3...)
                        // valid for this child so we don't get the "Primary Key" error again.

                        string nextIdQuery = "SELECT ISNULL(MAX(RECNUM), 0) + 1 FROM DAILY_RECORD WHERE CHILD_ID = " + childId;
                        System.Data.SqlClient.SqlCommand nextIdCmd = new System.Data.SqlClient.SqlCommand(nextIdQuery, conn);
                        int newRecNum = Convert.ToInt32(nextIdCmd.ExecuteScalar());

                        query = "INSERT INTO DAILY_RECORD (CHILD_ID, RECNUM, DATE_RECORDED, CHECK_IN_TIME, CHECK_OUT_TIME, NAP_START_TIME, NAP_END_TIME, FOOD_PROTEIN, FOOD_CARBS, FOOD_FRUITS_AND_VEGETABLES, MOOD, ACTIVITY_NOTES) " +
                                "VALUES (" + childId + ", " + newRecNum + ", '" + dateStr + "', '00:00', '00:00', '" + napStart + "', '" + napEnd + "', '" + protein + "', '" + carbs + "', '" + fruitVeg + "', '" + mood + "', '" + notes + "')";
                    }

                    // STEP B: Run the final query
                    System.Data.SqlClient.SqlCommand finalCmd = new System.Data.SqlClient.SqlCommand(query, conn);
                    return finalCmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("CRITICAL ERROR: " + ex.Message);
                    return 0;
                }
            }
        }
    }
}