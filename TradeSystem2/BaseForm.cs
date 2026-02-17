using System;
using System.Drawing;
using System.Windows.Forms;

namespace TradeSystem2
{
    public class BaseForm : Form
    {
        private bool _didFitOnce;

        public BaseForm()
        {
            // يحافظ على شكل التصميم (لا يعمل Stretch غريب)
            this.AutoScaleMode = AutoScaleMode.Font;

            // لو في أجزاء خارج الشاشة تقدر توصل لها بالسكرول
            this.AutoScroll = true;

            // تحسين تجربة الفتح
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // Theme مرة واحدة
            ThemeManager.ApplyToForm(this);

            // Fit-to-screen مرة واحدة
            if (!_didFitOnce)
            {
                _didFitOnce = true;
                FitToWorkingArea();
            }
        }

        private void FitToWorkingArea()
        {
            try
            {
                Rectangle wa = Screen.FromControl(this).WorkingArea;

                // لو الفورم أكبر من مساحة الشاشة: صغّره للـ WorkingArea
                int maxW = wa.Width;
                int maxH = wa.Height;

                // حافظ على الشكل بدون ما تبوّظ الكنترولز: نقلل المقاس ونشغل AutoScroll
                if (this.Width > maxW || this.Height > maxH)
                {
                    this.WindowState = FormWindowState.Normal;

                    int newW = Math.Min(this.Width, maxW);
                    int newH = Math.Min(this.Height, maxH);

                    this.Size = new Size(newW, newH);
                    this.Location = new Point(wa.Left + (maxW - newW) / 2, wa.Top + (maxH - newH) / 2);

                    // لو لسه فيه جزء كبير مخفي، خليها Maximized (اختياري)
                    // this.WindowState = FormWindowState.Maximized;
                }
            }
            catch
            {
                // تجاهل
            }
        }
    }
}