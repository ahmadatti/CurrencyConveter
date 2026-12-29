namespace CurrencyConverter.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblAbout = new System.Windows.Forms.Label();
            this.lblRates = new System.Windows.Forms.Label();
            this.lblConvert = new System.Windows.Forms.Label();
            this.lblFavorites = new System.Windows.Forms.Label();
            this.lblAnalysis = new System.Windows.Forms.Label();
            this.lblChoose = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblTitle.Location = new System.Drawing.Point(270, 45);
            this.lblTitle.Size = new System.Drawing.Size(500, 45);
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.TabIndex = 0;
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblWelcome.Location = new System.Drawing.Point(270, 105);
            this.lblWelcome.Size = new System.Drawing.Size(500, 36);
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWelcome.TabIndex = 1;
            this.lblAbout.Name = "lblAbout";
            this.lblAbout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblAbout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblAbout.Location = new System.Drawing.Point(270, 148);
            this.lblAbout.Size = new System.Drawing.Size(500, 30);
            this.lblAbout.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAbout.TabIndex = 2;
            this.lblRates.Name = "lblRates";
            this.lblRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblRates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblRates.Location = new System.Drawing.Point(170, 205);
            this.lblRates.Size = new System.Drawing.Size(600, 30);
            this.lblRates.Text = "أسعار العملات: عرض الأسعار اليومية حسب التاريخ واستيراد ملفات JSON";
            this.lblRates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRates.TabIndex = 3;
            this.lblConvert.Name = "lblConvert";
            this.lblConvert.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblConvert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblConvert.Location = new System.Drawing.Point(170, 240);
            this.lblConvert.Size = new System.Drawing.Size(600, 30);
            this.lblConvert.Text = "تحويل العملات: تحويل مبلغ بين أي عملتين بأحدث الأسعار";
            this.lblConvert.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConvert.TabIndex = 4;
            this.lblFavorites.Name = "lblFavorites";
            this.lblFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblFavorites.Location = new System.Drawing.Point(170, 275);
            this.lblFavorites.Size = new System.Drawing.Size(600, 30);
            this.lblFavorites.Text = "المفضلة: الأزواج المحفوظة لاستخدامها بسرعة خلال الجلسة";
            this.lblFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFavorites.TabIndex = 5;
            this.lblAnalysis.Name = "lblAnalysis";
            this.lblAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblAnalysis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblAnalysis.Location = new System.Drawing.Point(170, 310);
            this.lblAnalysis.Size = new System.Drawing.Size(600, 30);
            this.lblAnalysis.Text = "التحليل التاريخي: رسم بياني لتغير سعر العملة مقابل الدولار";
            this.lblAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAnalysis.TabIndex = 6;
            this.lblChoose.Name = "lblChoose";
            this.lblChoose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblChoose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChoose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblChoose.Location = new System.Drawing.Point(270, 365);
            this.lblChoose.Size = new System.Drawing.Size(500, 32);
            this.lblChoose.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblChoose.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChoose.TabIndex = 7;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblAbout);
            this.Controls.Add(this.lblRates);
            this.Controls.Add(this.lblConvert);
            this.Controls.Add(this.lblFavorites);
            this.Controls.Add(this.lblAnalysis);
            this.Controls.Add(this.lblChoose);
            this.Name = "HomeForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblAbout;
        private System.Windows.Forms.Label lblRates;
        private System.Windows.Forms.Label lblConvert;
        private System.Windows.Forms.Label lblFavorites;
        private System.Windows.Forms.Label lblAnalysis;
        private System.Windows.Forms.Label lblChoose;
    }
}
