using SpaceInvaders.IntroAssets;
using System;
using System.Windows.Forms;

namespace SpaceInvaders
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AppContext());
        }
    }

    public class AppContext : ApplicationContext
    {
        public AppContext()
        {
            var intro = new IntroForm();

            intro.FormClosed += (s, e) =>
            {
                var login = new LoginForm(); // <-- your real login form name
                login.FormClosed += (s2, e2) => ExitThread(); // app exits when login closes
                login.Show();
            };

            intro.Show();
        }
    }
}