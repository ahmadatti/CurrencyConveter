using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : BaseForm
    {
        private const int WideMenu = 200;
        private const int NarrowMenu = 60;

        private readonly RateArchive archive;
        private readonly ICurrencyConverter converter;
        private readonly FavoritesService favorites;
        private readonly List<string> loadErrors;
        private readonly Dictionary<Button, string> menuTexts = new Dictionary<Button, string>();
        private readonly Color normalColor = Color.FromArgb(23, 58, 94);
        private readonly Color activeColor = Color.FromArgb(36, 107, 160);
        private PageForm currentPage;

        public MainForm(RateArchive archive, ICurrencyConverter converter, FavoritesService favorites, List<string> loadErrors)
        {
            InitializeComponent();
            this.archive = archive;
            this.converter = converter;
            this.favorites = favorites;
            this.loadErrors = loadErrors;

            foreach (Control control in pnlMenu.Controls)
            {
                Button button = control as Button;
                if (button != null)
                    menuTexts.Add(button, button.Text);
            }
        }

        public bool LoggedOut { get; private set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            OpenPage(new HomeForm(), btnHome);
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (loadErrors.Count > 0)
                ShowError("تعذرت قراءة بعض ملفات الأسعار:\n" + string.Join("\n", loadErrors));
        }

        private void OpenPage(PageForm page, Button menuButton)
        {
            PageForm oldPage = currentPage;
            currentPage = page;
            page.ShowIn(pnlContent);
            page.BringToFront();

            if (oldPage != null)
            {
                pnlContent.Controls.Remove(oldPage);
                oldPage.Dispose();
            }

            foreach (Button button in menuTexts.Keys)
                button.BackColor = button == menuButton ? activeColor : normalColor;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            bool collapse = pnlMenu.Width == WideMenu;
            pnlMenu.Width = collapse ? NarrowMenu : WideMenu;

            foreach (KeyValuePair<Button, string> item in menuTexts)
            {
                item.Key.Text = collapse ? item.Key.Tag.ToString() : item.Value;
                item.Key.TextAlign = collapse ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                item.Key.Padding = collapse ? new Padding(0) : new Padding(14, 0, 14, 0);
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenPage(new HomeForm(), btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenPage(new RatesForm(archive), btnRates);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            OpenConverter("USD", "ILS");
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm page = new FavoritesForm(favorites);
            page.PairSelected += FavoritesPage_PairSelected;
            OpenPage(page, btnFavorites);
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            OpenPage(new AnalysisForm(archive), btnAnalysis);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            favorites.Clear();
            LoggedOut = true;
            Close();
        }

        private void FavoritesPage_PairSelected(string from, string to)
        {
            BeginInvoke(new Action<string, string>(OpenConverter), from, to);
        }

        private void OpenConverter(string from, string to)
        {
            OpenPage(new ConverterForm(archive, converter, favorites, from, to), btnConvert);
        }
    }
}
