using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public class PageForm : BaseForm
    {
        public virtual void LoadData()
        {
        }

        public void ShowIn(Panel container)
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            container.Controls.Add(this);
            LoadData();
            Show();
        }
    }
}
