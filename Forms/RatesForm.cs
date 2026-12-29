using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class RatesForm : PageForm
    {
        private readonly RateArchive archive;

        public RatesForm(RateArchive archive)
        {
            InitializeComponent();
            this.archive = archive;
            gridRates.AutoGenerateColumns = false;
        }

        public override void LoadData()
        {
            if (archive.IsEmpty)
            {
                cmbDate.Items.Clear();
                gridRates.DataSource = null;
                lblInfo.Text = "لا توجد أسعار، استخدم زر استيراد JSON لإضافة ملف.";
                return;
            }

            FillDates(archive.Latest.Date);
        }

        private void FillDates(DateTime selected)
        {
            cmbDate.Items.Clear();
            foreach (DateTime date in archive.GetDates())
                cmbDate.Items.Add(date);

            cmbDate.SelectedItem = selected;
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDate.SelectedItem == null)
                return;

            DailyRates day = archive.GetDay((DateTime)cmbDate.SelectedItem);
            gridRates.DataSource = day.ToRows();
            lblInfo.Text = "عدد العملات: " + day.Count + "     تاريخ البيانات: \u200E" + day.Date.ToString("dd-MM-yyyy");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
                ImportFiles(openFileDialog.FileNames);
        }

        private void ImportFiles(string[] paths)
        {
            List<string> errors = new List<string>();
            DateTime? lastImported = null;
            int count = 0;

            foreach (string path in paths)
            {
                try
                {
                    DailyRates day = archive.ReadFile(path);
                    string dateText = "\u200E" + day.Date.ToString("dd-MM-yyyy");
                    if (archive.HasDate(day.Date) && !Ask("توجد أسعار محفوظة بتاريخ " + dateText + "، هل تريد استبدالها؟"))
                        continue;

                    archive.Import(path, day);
                    lastImported = day.Date;
                    count++;
                }
                catch (Exception ex)
                {
                    if (!(ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException))
                        throw;
                    errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }

            if (lastImported.HasValue)
                FillDates(lastImported.Value);

            if (errors.Count > 0)
                ShowError("تم استيراد " + count + " ملف.\nملفات لم يتم استيرادها:\n" + string.Join("\n", errors));
            else if (count > 0)
                ShowInfo("تم استيراد " + count + " ملف بنجاح.");
        }
    }
}
