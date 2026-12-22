using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DayCareCenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ShowError(e.Exception);

            Navigation.Open(new Formmain());
            Application.Run();
        }

        private static void ShowError(Exception error)
        {
            string message = error is SqlException
                ? "There is a problem with the database. Check that it was created with database\\setup.sql."
                : "Something went wrong.";
            MessageBox.Show(message + "\n\nDetails: " + error.Message, "DayCare System",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
