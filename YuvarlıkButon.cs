using System.Drawing.Drawing2D;

namespace YMH219_SpeechApp
{
    // Köşeleri yumuşak yuvarlatılmış buton (normal Button'dan miras alır)
    public class YuvarlakButon : Button
    {
        public int KoseYaricapi { get; set; } = 14;
        private bool fareUstunde = false;

        public YuvarlakButon()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            fareUstunde = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            fareUstunde = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.White);

            int d = Math.Min(KoseYaricapi * 2, Math.Min(Width, Height) - 1);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = new GraphicsPath())
            {
                yol.AddArc(r.X, r.Y, d, d, 180, 90);
                yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                yol.CloseFigure();

                Color renk = fareUstunde ? ControlPaint.Light(BackColor, 0.15f) : BackColor;
                using (Brush b = new SolidBrush(renk))
                {
                    g.FillPath(b, yol);
                }
            }

            TextFormatFlags hiza = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor, hiza);
        }
    }
}