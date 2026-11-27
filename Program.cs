using BibliothequeITBS.Data;
using BibliothequeITBS.Views;

namespace BibliothequeITBS;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Db.Initialize();
        using var login = new LoginView();
        if (login.ShowDialog() == DialogResult.OK && login.AuthenticatedUser is not null)
            Application.Run(new MainView(login.AuthenticatedUser));
    }
}