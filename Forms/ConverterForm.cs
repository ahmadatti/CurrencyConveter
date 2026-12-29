using System;
using System.Globalization;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class ConverterForm : PageForm
    {
        private readonly RateArchive archive;
        private readonly ICurrencyConverter converter;
        private readonly FavoritesService favorites;
        private readonly string startFrom;
        private readonly string startTo;
        private DailyRates day;

        public ConverterForm(RateArchive archive, ICurrencyConverter converter, FavoritesService favorites, string from, string to)
        {
            InitializeComponent();
            this.archive = archive;
            this.converter = converter;
            this.favorites = favorites;
            startFrom = from;
            startTo = to;
        }

        public override void LoadData()
        {
            day = archive.Latest;
            if (day == null)
            {
                lblDate.Text = "لا توجد أسعار متاحة، استورد ملف أسعار أولاً.";
                btnConvert.Enabled = false;
                btnSwap.Enabled = false;
                btnFavorite.Enabled = false;
                return;
            }

            lblDate.Text = "أحدث تاريخ للأسعار: \u200E" + day.Date.ToString("yyyy-MM-dd");
            foreach (string code in day.GetCodes())
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = startFrom;
            cmbTo.SelectedItem = startTo;
            Calculate(false);
        }

        private void Calculate(bool showErrors)
        {
            txtResult.Clear();
            lblRate.Text = "";

            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                if (showErrors)
                    ShowError("اختر العملتين أولاً.");
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            decimal rate = converter.GetExchangeRate(day, from, to);
            lblRate.Text = "\u200E1 " + from + " = " + rate.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to;

            decimal amount;
            if (!TryReadAmount(out amount))
            {
                if (showErrors)
                {
                    ShowError("أدخل مبلغاً رقمياً صحيحاً غير سالب.");
                    txtAmount.Focus();
                }
                return;
            }

            try
            {
                decimal result = converter.Convert(day, from, to, amount);
                txtResult.Text = "\u200E" + result.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (OverflowException)
            {
                if (showErrors)
                    ShowError("المبلغ كبير جداً ولا يمكن حسابه.");
            }
        }

        private bool TryReadAmount(out decimal amount)
        {
            return decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            Calculate(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            Calculate(true);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
            Calculate(true);
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                ShowError("اختر العملتين أولاً.");
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (from == to)
                ShowError("اختر عملتين مختلفتين.");
            else if (favorites.Add(from, to))
                ShowInfo("تمت إضافة الزوج إلى المفضلة.");
            else
                ShowInfo("هذا الزوج موجود في المفضلة من قبل.");
        }
    }
}
