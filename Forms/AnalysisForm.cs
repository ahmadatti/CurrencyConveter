using System;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class AnalysisForm : PageForm
    {
        private readonly RateArchive archive;

        public AnalysisForm(RateArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
        }

        public override void LoadData()
        {
            if (archive.IsEmpty)
            {
                lblStats.Text = "لا توجد أسعار متاحة، استورد ملف أسعار أولاً.";
                btnShow.Enabled = false;
                return;
            }

            foreach (string code in archive.GetAllCodes())
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            List<DateTime> dates = archive.GetDates();
            dtpFrom.Value = dates[0];
            dtpTo.Value = dates[dates.Count - 1];
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ClearChart();

            if (cmbCurrency.SelectedItem == null)
            {
                ShowError("اختر العملة أولاً.");
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                ShowError("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.");
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString();
            List<RatePoint> points = archive.GetHistory(code, dtpFrom.Value, dtpTo.Value);
            if (points.Count == 0)
            {
                ShowError("لا توجد بيانات للعملة " + code + " في هذه الفترة.");
                return;
            }

            RateStatistics stats = new RateStatistics(points);
            DrawChart(code, points, stats);
            lblStats.Text = "عدد الأيام: " + stats.Count
                + "   |   أدنى: " + stats.Min.ToString("0.0000")
                + "   |   أعلى: " + stats.Max.ToString("0.0000")
                + "   |   المتوسط: " + stats.Average.ToString("0.0000");
        }

        private void ClearChart()
        {
            chartRates.Series["Rates"].Points.Clear();
            chartRates.ChartAreas["Main"].AxisY.Title = "";
            lblStats.Text = "";
        }

        private void DrawChart(string code, List<RatePoint> points, RateStatistics stats)
        {
            Series series = chartRates.Series["Rates"];
            foreach (RatePoint point in points)
            {
                int index = series.Points.AddXY(point.Date, point.Rate);
                series.Points[index].ToolTip = point.Date.ToString("dd-MM-yyyy") + "\n" + point.Rate.ToString("0.0000");
            }

            decimal space = (stats.Max - stats.Min) * 0.2m;
            if (space == 0)
                space = stats.Max * 0.01m;

            ChartArea area = chartRates.ChartAreas["Main"];
            area.AxisY.Minimum = (double)(stats.Min - space);
            area.AxisY.Maximum = (double)(stats.Max + space);
            area.AxisY.Interval = (double)(stats.Max - stats.Min + 2 * space) / 4;
            area.AxisY.Title = code + " لكل دولار";

            DateTime first = points[0].Date;
            DateTime last = points[points.Count - 1].Date;
            area.AxisX.Minimum = first.AddDays(-1).ToOADate();
            area.AxisX.Maximum = last.AddDays(1).ToOADate();
            area.AxisX.Interval = Math.Max(1, Math.Ceiling((last - first).TotalDays / 8));
        }
    }
}
