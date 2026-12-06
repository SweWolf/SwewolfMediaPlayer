// A TabControl that paints itself, so it follows the dark color mode.
// The native tab control ignores the dark mode of the window: it draws light tab buttons and a light frame
// around the page, which looks like a mix of light and black. This one draws everything itself, with colors
// taken from the control and from the system colors (which follow Application.SetColorMode).
//
// Self-contained: copy the file to another app and change the namespace.
//
// History:
//   2026-12-06  First version (Settings window of SweWolf Media Player).
//   2026-12-06  A tab with a disabled page cannot be chosen and is drawn grey.
//   2026-12-06  Looks like the tabs of SweWolf File Explorer: accent line on the selected tab, bold text, rounded corners, gaps, hover.

using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SwewolfMediaPlayer
{
    internal class DarkTabControl : TabControl
    {
        public DarkTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        // The color of the pages: the tab pages should have the same BackColor.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PageColor { get; set; } = SystemColors.Control;

        // A tab whose page is disabled (TabPage.Enabled = false) cannot be chosen, and its name is grey.
        protected override void OnSelecting(TabControlCancelEventArgs e)
        {
            if (e.TabPage is { Enabled: false })
            {
                e.Cancel = true;
            }
            base.OnSelecting(e);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        // The tab under the pointer (lights up a little).
        private int _hot = -1;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hot = -1;
            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                {
                    hot = i;
                    break;
                }
            }
            if (hot != _hot)
            {
                _hot = hot;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hot != -1)
            {
                _hot = -1;
                Invalidate();
            }
        }

        // The look of the tabs in SweWolf File Explorer: a 3 px line in the Windows accent color on top of the selected tab, bold text,
        // rounded top corners, and a small gap between the tabs. The other tabs are darker than the page, so the selected one stands out.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color page = PageColor;
            Color border = ControlPaint.Light(page, 0.35f);
            Color idle = ControlPaint.Dark(page, 0.3f);
            Color hover = ControlPaint.Light(page, 0.25f);
            Color text = SystemColors.ControlText;
            Color accent = AccentColor();

            g.Clear(Parent?.BackColor ?? page);
            if (TabCount == 0)
            {
                return;
            }

            // The frame of the page: from the bottom of the tab buttons to the bottom of the control.
            int top = GetTabRect(0).Bottom - 1;
            using var pen = new Pen(border);
            using (var pageBrush = new SolidBrush(page))
            {
                g.FillRectangle(pageBrush, 0, top, Width, Height - top);
            }
            g.DrawRectangle(pen, 0, top, Width - 1, Height - 1 - top);

            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var bold = new Font(Font, FontStyle.Bold);
            int radius = Math.Max(4, LogicalToDeviceUnits(6));
            int line = Math.Max(2, LogicalToDeviceUnits(3));
            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                bool selected = i == SelectedIndex;
                bool enabled = TabPages[i].Enabled;
                r.Inflate(-1, 0);   // a gap of 2 px between the tabs
                if (selected)
                {
                    r.Height += 1;   // covers the frame line under the tab: it joins the page
                }
                using GraphicsPath shape = TopRounded(r, radius);
                Color fill = selected ? page : (i == _hot && enabled ? hover : idle);
                using (var brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, shape);
                }
                if (selected)
                {
                    GraphicsState state = g.Save();
                    g.SetClip(shape, System.Drawing.Drawing2D.CombineMode.Intersect);
                    using var accentBrush = new SolidBrush(accent);
                    g.FillRectangle(accentBrush, r.X, r.Y, r.Width, line);
                    g.Restore(state);
                }
                else
                {
                    g.DrawPath(pen, shape);
                }
                Rectangle label = r;
                label.Y += line / 2;
                TextRenderer.DrawText(g, TabPages[i].Text, selected ? bold : Font, label, enabled ? text : SystemColors.GrayText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                if (selected && Focused && ShowFocusCues)
                {
                    Rectangle focus = label;
                    focus.Inflate(-4, -4);
                    ControlPaint.DrawFocusRectangle(g, focus, text, page);
                }
            }
        }

        // The Windows accent color (Settings > Personalization > Colors); the highlight color when it cannot be read.
        private static Color AccentColor()
        {
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
                if (key?.GetValue("AccentColor") is int abgr)
                {
                    return Color.FromArgb(255, abgr & 0xFF, (abgr >> 8) & 0xFF, (abgr >> 16) & 0xFF);
                }
            }
            catch
            {
                // fall through
            }
            return SystemColors.Highlight;
        }

        // A rectangle with rounded top corners.
        private static System.Drawing.Drawing2D.GraphicsPath TopRounded(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d - 1, r.Top, d, d, 270, 90);
            path.AddLine(r.Right - 1, r.Top + radius, r.Right - 1, r.Bottom);
            path.AddLine(r.Right - 1, r.Bottom, r.Left, r.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
