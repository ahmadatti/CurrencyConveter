using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverter.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string folder = Path.Combine(Application.StartupPath, "Data");
            RateArchive archive = new RateArchive(new JsonRateReader(), folder);
            List<string> errors = archive.LoadFolder();
            FavoritesService favorites = new FavoritesService();
            ICurrencyConverter converter = new DollarBasedConverter();
            ILoginService loginService = new LoginService();

            bool loggedOut = true;
            while (loggedOut)
            {
                using (LoginForm login = new LoginForm(loginService))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm main = new MainForm(archive, converter, favorites, errors))
                {
                    main.ShowDialog();
                    loggedOut = main.LoggedOut;
                }
            }
        }
    }
}
