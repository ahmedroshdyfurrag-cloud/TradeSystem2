using System;
using System.Runtime.InteropServices;

namespace TradeSystem2
{
    internal static class AppBootstrap
    {
        // Windows 8.1+ (أفضل)
        private enum ProcessDpiAwareness
        {
            ProcessDpiUnaware = 0,
            ProcessSystemDpiAware = 1,
            ProcessPerMonitorDpiAware = 2
        }

        [DllImport("Shcore.dll")]
        private static extern int SetProcessDpiAwareness(ProcessDpiAwareness value);

        // Vista+ (Fallback)
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        public static void EnableDpiAwareness()
        {
            try
            {
                // Per-monitor DPI (لو Shcore موجودة)
                if (Environment.OSVersion.Version.Major >= 6) // Vista+
                {
                    try { SetProcessDpiAwareness(ProcessDpiAwareness.ProcessPerMonitorDpiAware); }
                    catch { SetProcessDPIAware(); }
                }
            }
            catch
            {
                // تجاهل – نترك ويندوز يديرها
            }
        }
    }
}