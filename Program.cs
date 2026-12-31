namespace Student_Record_Management_System;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Show LoginForm first; open MainForm only if login succeeds
        using (LoginForm login = new LoginForm())
        {
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
        }
    }
}
