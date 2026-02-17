using System.Drawing;

namespace TradeSystem2
{
    public enum AppTheme
    {
        Green,
        Blue,
        Orange,
        Red
    }

    public static class UiTheme
    {
        // القيم الافتراضية
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Green;

        // ألوان عامة
        public static Color Primary { get; private set; } = Color.FromArgb(45, 80, 22);
        public static Color Accent { get; private set; } = Color.FromArgb(255, 140, 0);
        public static Color Danger { get; private set; } = Color.FromArgb(220, 53, 69);
        public static Color Success { get; private set; } = Color.FromArgb(40, 167, 69);
        public static Color Bg { get; private set; } = Color.FromArgb(240, 240, 240);
        public static Color Card { get; private set; } = Color.White;

        public static Color HeaderText { get; private set; } = Color.White;
        public static Color TextDark { get; private set; } = Color.FromArgb(30, 30, 30);

        public static void SetTheme(AppTheme theme)
        {
            CurrentTheme = theme;

            switch (theme)
            {
                case AppTheme.Green:
                    Primary = Color.FromArgb(45, 80, 22);
                    Accent = Color.FromArgb(255, 140, 0);
                    break;

                case AppTheme.Blue:
                    Primary = Color.FromArgb(0, 90, 156);
                    Accent = Color.FromArgb(0, 153, 255);
                    break;

                case AppTheme.Orange:
                    Primary = Color.FromArgb(255, 140, 0);
                    Accent = Color.FromArgb(45, 80, 22);
                    break;

                case AppTheme.Red:
                    Primary = Color.FromArgb(176, 0, 32);
                    Accent = Color.FromArgb(255, 140, 0);
                    break;
            }

            // الثوابت
            Danger = Color.FromArgb(220, 53, 69);
            Success = Color.FromArgb(40, 167, 69);
            Bg = Color.FromArgb(240, 240, 240);
            Card = Color.White;

            HeaderText = Color.White;
            TextDark = Color.FromArgb(30, 30, 30);
        }
    }
}