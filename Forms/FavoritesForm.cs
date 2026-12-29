using System;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : PageForm
    {
        private readonly FavoritesService favorites;

        public FavoritesForm(FavoritesService favorites)
        {
            InitializeComponent();
            this.favorites = favorites;
            gridFavorites.AutoGenerateColumns = false;
        }

        public event Action<string, string> PairSelected;

        public override void LoadData()
        {
            gridFavorites.DataSource = favorites.GetAll();
            lblHint.Text = gridFavorites.Rows.Count == 0
                ? "لا توجد أزواج محفوظة، أضف زوجاً من شاشة تحويل العملات."
                : "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (gridFavorites.CurrentRow == null)
            {
                ShowError("اختر زوجاً من الجدول أولاً.");
                return null;
            }

            return (Tuple<string, string>)gridFavorites.CurrentRow.DataBoundItem;
        }

        private void UseSelectedPair()
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair != null && PairSelected != null)
                PairSelected(pair.Item1, pair.Item2);
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void gridFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            UseSelectedPair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
                return;

            favorites.Remove(pair);
            LoadData();
        }
    }
}
