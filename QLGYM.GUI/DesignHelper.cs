using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLGYM.GUI
{
    public static class DesignHelper
    {
        // Color Palette
        public static Color PrimaryColor = ColorTranlator.FromHtml("#2E5AAC"); // Navy Blue
        public static Color SecondaryColor = ColorTranlator.FromHtml("#F5F7FA"); // Light Gray
        public static Color ActionColor = ColorTranlator.FromHtml("#FF6F31"); // Orange
        public static Color DangerColor = ColorTranlator.FromHtml("#FF4D4F"); // Red
        public static Color SuccessColor = ColorTranlator.FromHtml("#52C41A"); // Green
        
        // Font
        // Note: In WinForms, we usually set Font in Designer, but we can have a helper here
        public static Font TitleFont = new Font("Segoe UI Semibold", 14);
        public static Font NormalFont = new Font("Segoe UI", 10);

        // Utility to round corners
        public static void SetRoundedCorners(Control control, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(control.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, control.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            control.Region = new Region(path);
        }

        // Helper for custom Shadow (basic implementation)
        public static void ApplyShadow(Form form)
        {
            // WinForms shadow is tricky without Guna/ReaLTaiizor. 
            // We can rely on FormBorderStyle = None + CS_DROPSHADOW param if feasible, 
            // or just ensure the design is clean.
        }
    }
    
    // Fix for ColorTranslator typo if needed, but System.Drawing.ColorTranslator is standard.
    public static class ColorTranlator
    {
        public static Color FromHtml(string hex)
        {
            return System.Drawing.ColorTranslator.FromHtml(hex);
        }
    }
}
