using System;
using System.Data;
using System.Data.SqlClient;

namespace DayCareCenter
{
    public class Controller
    {
        private readonly DBManager dbMan = new DBManager();

        // The teacher who is logged in now. Static, so all the forms share it.
        public static int LoggedInTeacherId = 0;

        // Returns the teacher's ID, or 0 if the username or password is wrong.
        public int LoginTeacher(string username, string password)
        {
            DataTable result = dbMan.ExecuteReader(
                "SELECT TEACHER_ID, PASSWORD FROM TEACHER WHERE USER_NAME = @username",
                new SqlParameter("@username", username));

            if (result.Rows.Count == 0)
                return 0;

            DataRow teacher = result.Rows[0];
            if (!PasswordHasher.Verify(password, teacher["PASSWORD"].ToString()))
                return 0;

            return Convert.ToInt32(teacher["TEACHER_ID"]);
        }

        public string GetTeacherName(int teacherId)
        {
            object result = dbMan.ExecuteScalar(
                "SELECT F_NAME + ' ' + L_NAME FROM TEACHER WHERE TEACHER_ID = @teacherId",
                new SqlParameter("@teacherId", teacherId));

            return result == null ? "Teacher" : result.ToString();
        }

        // Changes the password only if the username and the old password are correct.
        public bool ChangeTeacherPassword(string username, string oldPassword, string newPassword)
        {
            int teacherId = LoginTeacher(username, oldPassword);
            if (teacherId == 0)
                return false;

            return dbMan.ExecuteNonQuery(
                "UPDATE TEACHER SET PASSWORD = @password WHERE TEACHER_ID = @teacherId",
                new SqlParameter("@password", PasswordHasher.Hash(newPassword)),
                new SqlParameter("@teacherId", teacherId)) > 0;
        }

        // All the children in the teacher's classes.
        public DataTable GetStudentsForTeacher(int teacherId)
        {
            return dbMan.ExecuteReader(@"
                SELECT DISTINCT C.CHILD_ID, C.F_NAME + ' ' + C.L_NAME AS FullName
                FROM TEACHER_CLASS TC
                JOIN CHILD_CLASS CC ON TC.CLASS_ID = CC.CLASS_ID
                JOIN CHILD C ON CC.CHILD_ID = C.CHILD_ID
                WHERE TC.TEACHER_ID = @teacherId
                ORDER BY FullName",
                new SqlParameter("@teacherId", teacherId));
        }

        // The same children, with the attendance already saved for the given day.
        public DataTable GetAttendance(int teacherId, DateTime date)
        {
            return dbMan.ExecuteReader(@"
                SELECT DISTINCT C.CHILD_ID, C.F_NAME + ' ' + C.L_NAME AS FullName,
                       D.CHECK_IN_TIME, D.CHECK_OUT_TIME
                FROM TEACHER_CLASS TC
                JOIN CHILD_CLASS CC ON TC.CLASS_ID = CC.CLASS_ID
                JOIN CHILD C ON CC.CHILD_ID = C.CHILD_ID
                LEFT JOIN DAILY_RECORD D ON D.CHILD_ID = C.CHILD_ID AND D.DATE_RECORDED = @date
                WHERE TC.TEACHER_ID = @teacherId
                ORDER BY FullName",
                new SqlParameter("@teacherId", teacherId),
                new SqlParameter("@date", date.Date));
        }

        // Each child has one record per day. Attendance and the daily report share it,
        // so each function updates only its own columns.
        public bool SaveAttendance(int childId, DateTime date, string checkIn, string checkOut)
        {
            return SaveDailyRecord(childId, date,
                "CHECK_IN_TIME = @checkIn, CHECK_OUT_TIME = @checkOut",
                new SqlParameter("@checkIn", ValueOrNull(checkIn)),
                new SqlParameter("@checkOut", ValueOrNull(checkOut)));
        }

        public bool SaveDailyReport(int childId, DateTime date, string protein, string carbs, string fruitVeg,
                                    string napStart, string napEnd, string mood, string notes)
        {
            return SaveDailyRecord(childId, date,
                @"FOOD_PROTEIN = @protein, FOOD_CARBS = @carbs, FOOD_FRUITS_AND_VEGETABLES = @fruitVeg,
                  NAP_START_TIME = @napStart, NAP_END_TIME = @napEnd, MOOD = @mood, ACTIVITY_NOTES = @notes",
                new SqlParameter("@protein", protein),
                new SqlParameter("@carbs", carbs),
                new SqlParameter("@fruitVeg", fruitVeg),
                new SqlParameter("@napStart", napStart),
                new SqlParameter("@napEnd", napEnd),
                new SqlParameter("@mood", mood),
                new SqlParameter("@notes", ValueOrNull(notes)));
        }

        // Creates the child's record for that day if it is missing, then fills in the given columns.
        // 'columns' is always fixed text from this class, never something the user typed.
        private bool SaveDailyRecord(int childId, DateTime date, string columns, params SqlParameter[] values)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                IF NOT EXISTS (SELECT 1 FROM DAILY_RECORD WITH (UPDLOCK, HOLDLOCK)
                               WHERE CHILD_ID = @childId AND DATE_RECORDED = @date)
                    INSERT INTO DAILY_RECORD (CHILD_ID, RECNUM, DATE_RECORDED)
                    SELECT @childId, ISNULL(MAX(RECNUM), 0) + 1, @date
                    FROM DAILY_RECORD WHERE CHILD_ID = @childId;

                UPDATE DAILY_RECORD SET " + columns + @"
                WHERE CHILD_ID = @childId AND DATE_RECORDED = @date;

                COMMIT;";

            SqlParameter[] parameters = new SqlParameter[values.Length + 2];
            values.CopyTo(parameters, 0);
            parameters[values.Length] = new SqlParameter("@childId", childId);
            parameters[values.Length + 1] = new SqlParameter("@date", date.Date);

            return dbMan.ExecuteNonQuery(query, parameters) > 0;
        }

        private static object ValueOrNull(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? (object)DBNull.Value : text;
        }
    }
}
