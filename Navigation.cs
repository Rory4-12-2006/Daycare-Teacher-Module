using System.Windows.Forms;

namespace DayCareCenter
{
    // Moves between screens, and ends the program when the last one is closed.
    public static class Navigation
    {
        public static void Open(Form form)
        {
            form.FormClosed += (sender, e) =>
            {
                if (Application.OpenForms.Count == 0)
                    Application.Exit();
            };
            form.Show();
        }

        // The next screen opens before the current one closes, so the program keeps running.
        public static void GoTo(Form current, Form next)
        {
            Open(next);
            current.Close();
        }
    }
}
