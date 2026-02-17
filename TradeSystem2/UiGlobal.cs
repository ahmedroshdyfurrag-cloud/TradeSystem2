using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TradeSystem2
{
    public static class UiGlobal
    {
        private static Timer _timer;
        private static readonly HashSet<IntPtr> _patched = new HashSet<IntPtr>();

        // عدّل الألوان هنا (Global Theme)
        public static Theme Theme = Theme.Green();

        public static void Start()
        {
            // تايمر بسيط يراقب الفورمز المفتوحة ويطبق عليها Patch مرة واحدة
            _timer = new Timer { Interval = 400 };
            _timer.Tick += (s, e) => PatchOpenForms();
            _timer.Start();

            // أول Run
            PatchOpenForms();
        }

        private static void PatchOpenForms()
        {
            if (Application.OpenForms == null || Application.OpenForms.Count == 0) return;

            foreach (Form f in Application.OpenForms)
            {
                if (f == null || f.IsDisposed) continue;

                // تجنب التكرار
                if (_patched.Contains(f.Handle)) continue;

                try
                {
                    PatchForm(f);
                    ApplyTheme(f);
                    _patched.Add(f.Handle);
                }
                catch
                {
                    // لا تكسر البرنامج لو فورم معيّنة فيها مشكلة
                }
            }
        }

        private static void PatchForm(Form f)
        {
            // ✅ Scaling/DPI
            // (على .NET Framework أفضل الاعتماد على Manifest + AutoScaleMode)
            f.AutoScaleMode = AutoScaleMode.Font;

            // ✅ ظهور داخل الشاشة حتى لو دقة صغيرة
            var wa = Screen.FromControl(f).WorkingArea;

            // Minimum Size منطقي
            int minW = Math.Min(wa.Width, 1100);
            int minH = Math.Min(wa.Height, 700);
            if (f.MinimumSize.Width < 400) // فقط لو مش متحدد عندك
                f.MinimumSize = new Size(Math.Min(minW, wa.Width), Math.Min(minH, wa.Height));

            // ✅ منع اختفاء أجزاء من الفورم
            // لو محتوى أكبر من الشاشة: يسمح Scroll بدل ما يختفي
            f.AutoScroll = true;

            // ✅ Maximize في الشاشات اللي “ترفض”
            // لو الفورم FixedSingle/FixedDialog غالباً بتمنع Maximize أو بتطلع شكل سيء
            bool isLikelyDialog =
                f.FormBorderStyle == FormBorderStyle.FixedDialog ||
                f.FormBorderStyle == FormBorderStyle.SizableToolWindow ||
                !f.ShowInTaskbar;

            bool isLogin =
                f.Name.IndexOf("login", StringComparison.OrdinalIgnoreCase) >= 0 ||
                f.Text.IndexOf("login", StringComparison.OrdinalIgnoreCase) >= 0 ||
                f.Name.IndexOf("frmlogin", StringComparison.OrdinalIgnoreCase) >= 0;

            if (!isLikelyDialog && !isLogin)
            {
                // خليها قابلة للتكبير
                if (f.FormBorderStyle == FormBorderStyle.FixedSingle ||
                    f.FormBorderStyle == FormBorderStyle.Fixed3D ||
                    f.FormBorderStyle == FormBorderStyle.FixedDialog)
                {
                    f.FormBorderStyle = FormBorderStyle.Sizable;
                }

                f.MaximizeBox = true;

                // أفضل تجربة: Full Screen للـ Hub/Main forms
                // (لو عندك فورمز صغيرة تفضل Normal عدّل الشرط)
                if (f.WindowState != FormWindowState.Maximized)
                    f.WindowState = FormWindowState.Maximized;
            }
            else
            {
                // Login/Dialog: خليها Normal ومتمركزة
                if (f.StartPosition == FormStartPosition.WindowsDefaultLocation)
                    f.StartPosition = FormStartPosition.CenterScreen;

                // ضمان إنها داخل الشاشة
                if (f.Width > wa.Width) f.Width = wa.Width;
                if (f.Height > wa.Height) f.Height = wa.Height;
            }

            // ✅ تحسين Dock/Anchor تلقائيًا للفورم اللي محتواها Panel رئيسي
            // لو عندك Panel كبير اسمه pnlMain أو mainPanel أو containerPanel بيختفي جزء منه:
            TryDockMainContainer(f);
        }

        private static void TryDockMainContainer(Form f)
        {
            // ابحث عن أكبر Panel/TabControl داخل الفورم واعمِله Dock=Fill (بدون تخريب التصميم غالباً)
            Control best = null;
            int bestArea = 0;

            foreach (Control c in GetAllControls(f))
            {
                if (c is Panel || c is TabControl || c is SplitContainer)
                {
                    int area = c.Width * c.Height;
                    if (area > bestArea)
                    {
                        bestArea = area;
                        best = c;
                    }
                }
            }

            if (best != null)
            {
                // لا تغيّر لو معمول Dock أصلاً
                if (best.Dock == DockStyle.None)
                    best.Dock = DockStyle.Fill;
            }
        }

        private static IEnumerable<Control> GetAllControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var child in GetAllControls(c))
                    yield return child;
            }
        }

        // ===================== GLOBAL THEME =====================
        private static void ApplyTheme(Form f)
        {
            // لا نغير BackgroundImage عشان ما “نبهدل” التصميم القديم
            // نطبّق ألوان أساسية على الهيدر/الأزرار/الجريد
            foreach (Control c in GetAllControls(f))
            {
                if (c is Panel p)
                {
                    // Panels اللي لونها قريب من الهيدر (اختياري)
                    // لو عندك pnlHeader استخدم الاسم
                    if (p.Name.IndexOf("header", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        p.Name.IndexOf("top", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        p.BackColor = Theme.Primary;
                    }
                }
                else if (c is Button b)
                {
                    // الأزرار الرئيسية فقط (لو FlatStyle Flat)
                    if (b.FlatStyle == FlatStyle.Flat || b.Name.IndexOf("Save", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        b.BackColor = Theme.Primary;
                        b.ForeColor = Color.White;
                        b.FlatAppearance.BorderSize = 0;
                    }
                }
                else if (c is DataGridView g)
                {
                    g.EnableHeadersVisualStyles = false;
                    g.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    g.DefaultCellStyle.SelectionBackColor = Theme.Accent;
                    g.DefaultCellStyle.SelectionForeColor = Color.White;
                    g.BackgroundColor = Color.White;
                }
                else if (c is GroupBox gb)
                {
                    gb.ForeColor = Theme.Primary;
                }
                else if (c is Label lbl)
                {
                    // لا تغيّر كل الليبلز (عشان التصميم)، بس العناوين
                    if (lbl.Font.Bold || lbl.Name.IndexOf("title", StringComparison.OrdinalIgnoreCase) >= 0)
                        lbl.ForeColor = Theme.Primary;
                }
            }
        }
    }

    public class Theme
    {
        public Color Primary { get; set; }
        public Color Accent { get; set; }

        public static Theme Green()
        {
            return new Theme
            {
                Primary = Color.FromArgb(45, 80, 22),
                Accent = Color.FromArgb(255, 140, 0)
            };
        }

        public static Theme Blue()
        {
            return new Theme
            {
                Primary = Color.FromArgb(0, 84, 166),
                Accent = Color.FromArgb(255, 140, 0)
            };
        }

        public static Theme Orange()
        {
            return new Theme
            {
                Primary = Color.FromArgb(255, 140, 0),
                Accent = Color.FromArgb(45, 80, 22)
            };
        }
    }
}