using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TradeSystem2
{
    public static class ThemeManager
    {
        private static readonly string cs =
            @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        public struct ThemeColors
        {
            public Color Primary;
            public Color Accent;
            public Color Background;
            public Color Foreground;
            public Color HeaderText;
            public Color ButtonText;
        }

        public static string CurrentThemeName { get; private set; } = "Green";
        public static ThemeColors Current { get; private set; } = BuildTheme("Green");

        public static void LoadThemeFromDb()
        {
            try
            {
                using (var con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT SettingValue FROM SystemSettings WHERE SettingKey='Theme'", con))
                    {
                        var v = cmd.ExecuteScalar()?.ToString();
                        if (!string.IsNullOrWhiteSpace(v))
                            SetTheme(v.Trim());
                    }
                }
            }
            catch
            {
                // لو الجدول مش موجود/أي خطأ، نفضل على الافتراضي
            }
        }

        public static void SetTheme(string themeName)
        {
            CurrentThemeName = string.IsNullOrWhiteSpace(themeName) ? "Green" : themeName;
            Current = BuildTheme(CurrentThemeName);
        }

        private static ThemeColors BuildTheme(string name)
        {
            name = (name ?? "").Trim().ToLowerInvariant();

            // نفس أسلوب ألوانك الموجود
            if (name == "blue")
            {
                return new ThemeColors
                {
                    Primary = Color.FromArgb(13, 110, 253),
                    Accent = Color.FromArgb(255, 140, 0),
                    Background = Color.FromArgb(245, 246, 248),
                    Foreground = Color.FromArgb(33, 37, 41),
                    HeaderText = Color.White,
                    ButtonText = Color.White
                };
            }
            if (name == "orange")
            {
                return new ThemeColors
                {
                    Primary = Color.FromArgb(255, 140, 0),
                    Accent = Color.FromArgb(45, 80, 22),
                    Background = Color.FromArgb(248, 248, 248),
                    Foreground = Color.FromArgb(33, 37, 41),
                    HeaderText = Color.White,
                    ButtonText = Color.White
                };
            }
            if (name == "red")
            {
                return new ThemeColors
                {
                    Primary = Color.FromArgb(220, 53, 69),
                    Accent = Color.FromArgb(45, 80, 22),
                    Background = Color.FromArgb(248, 248, 248),
                    Foreground = Color.FromArgb(33, 37, 41),
                    HeaderText = Color.White,
                    ButtonText = Color.White
                };
            }

            // Green (default)
            return new ThemeColors
            {
                Primary = Color.FromArgb(45, 80, 22),
                Accent = Color.FromArgb(255, 140, 0),
                Background = Color.FromArgb(240, 240, 240),
                Foreground = Color.FromArgb(33, 37, 41),
                HeaderText = Color.White,
                ButtonText = Color.White
            };
        }

        public static void ApplyToForm(Form form)
        {
            if (form == null) return;

            form.BackColor = Current.Background;
            form.ForeColor = Current.Foreground;

            ApplyToControlTree(form);
        }

        private static void ApplyToControlTree(Control root)
        {
            foreach (Control c in root.Controls)
            {
                ApplyControlStyle(c);

                if (c.HasChildren)
                    ApplyToControlTree(c);
            }
        }

        private static void ApplyControlStyle(Control c)
        {
            // Panels / GroupBoxes
            if (c is GroupBox gb)
            {
                gb.ForeColor = Current.Primary;
                return;
            }

            // Header Panels: لو اسمها فيه Header أو pnlHeader
            if (c is Panel p && (p.Name.ToLowerInvariant().Contains("header") || p.Name.ToLowerInvariant().Contains("pnlheader")))
            {
                p.BackColor = Current.Primary;
                return;
            }

            // Labels داخل الهيدر
            if (c is Label lbl && lbl.Parent is Panel parentPanel &&
                (parentPanel.Name.ToLowerInvariant().Contains("header") || parentPanel.Name.ToLowerInvariant().Contains("pnlheader")))
            {
                lbl.ForeColor = Current.HeaderText;
                return;
            }

            // Buttons
            if (c is Button b)
            {
                // لو زر حذف/خطر سيبه زي ما هو
                string n = (b.Name ?? "").ToLowerInvariant();
                if (n.Contains("delete") || n.Contains("remove") || n.Contains("danger"))
                    return;

                // لو زر أكشن أساسي: Save/Add/New/Print... نخليه Primary
                if (n.Contains("save") || n.Contains("add") || n.Contains("new") || n.Contains("print") || n.Contains("backup"))
                {
                    b.BackColor = Current.Primary;
                    b.ForeColor = Current.ButtonText;
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                }
                else
                {
                    // غير كده Accent خفيف
                    b.BackColor = Current.Accent;
                    b.ForeColor = Color.White;
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                }
                return;
            }

            // DataGridView Header style (اختياري)
            if (c is DataGridView dgv)
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Current.Primary;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Current.HeaderText;
                return;
            }
        }
    }
}