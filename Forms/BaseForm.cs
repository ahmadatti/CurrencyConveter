using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public class BaseForm : Form
    {
        public BaseForm()
        {
            BackColor = Color.FromArgb(244, 247, 250);
            Font = new Font("Segoe UI", 11F);
            RightToLeft = RightToLeft.Yes;
        }

        protected void ShowInfo(string text)
        {
            ShowMessage(text, "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected void ShowError(string text)
        {
            ShowMessage(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected bool Ask(string text)
        {
            return ShowMessage(text, "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private DialogResult ShowMessage(string text, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(text, title, buttons, icon, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }
}
