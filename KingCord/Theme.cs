using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace KingCord
{
    public static class Theme
    {
        public static readonly Color Background = Color.FromArgb(24, 25, 28);
        public static readonly Color Surface = Color.FromArgb(43, 45, 49);
        public static readonly Color SurfaceAlt = Color.FromArgb(49, 51, 56);
        public static readonly Color SurfaceHover = Color.FromArgb(60, 63, 70);
        public static readonly Color Border = Color.FromArgb(68, 71, 78);
        public static readonly Color Text = Color.FromArgb(242, 243, 245);
        public static readonly Color TextMuted = Color.FromArgb(165, 170, 180);
        public static readonly Color Accent = Color.FromArgb(88, 101, 242);
        public static readonly Color AccentHover = Color.FromArgb(106, 118, 255);
        public static readonly Color Success = Color.FromArgb(35, 165, 90);
        public static readonly Color Danger = Color.FromArgb(218, 55, 60);
        public static readonly Color Disabled = Color.FromArgb(55, 58, 64);

        public static readonly Font BaseFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25f, FontStyle.Regular);
        public static readonly Font SmallBold = new Font("Segoe UI", 8.25f, FontStyle.Bold);
        public static readonly Font BoldFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 9f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 14f, FontStyle.Bold);
        public static readonly Font HeadingFont = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
        public static readonly Font TabFont = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string subIdList);

        public static void ApplyDarkTitleBar(Form form)
        {
            try
            {
                if (form == null || !form.IsHandleCreated)
                    return;
                int dark = 1;
                if (DwmSetWindowAttribute(form.Handle, 20, ref dark, sizeof(int)) != 0)
                    DwmSetWindowAttribute(form.Handle, 19, ref dark, sizeof(int));
            }
            catch
            {
            }
        }

        public static void ApplyDarkScrollbars(Control control)
        {
            try
            {
                if (control != null && control.IsHandleCreated)
                    SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
            }
            catch
            {
            }
        }

        public static void SetOnOff(RoundedButton button, bool on)
        {
            if (button == null)
                return;
            if (on)
            {
                button.BackColor = Success;
                button.ForeColor = Color.White;
                button.BorderColor = Color.Empty;
                button.BorderThickness = 0;
            }
            else
            {
                button.BackColor = SurfaceAlt;
                button.ForeColor = Text;
                button.BorderColor = Border;
                button.BorderThickness = 1;
            }
            button.HoverBackColor = Color.Empty;
            button.Invalidate();
        }

        public static void SetDanger(RoundedButton button, bool danger)
        {
            if (button == null)
                return;
            if (danger)
            {
                button.BackColor = Danger;
                button.ForeColor = Color.White;
                button.BorderColor = Color.Empty;
                button.BorderThickness = 0;
            }
            else
            {
                button.BackColor = SurfaceAlt;
                button.ForeColor = Text;
                button.BorderColor = Border;
                button.BorderThickness = 1;
            }
            button.HoverBackColor = Color.Empty;
            button.Invalidate();
        }

        public static void ApplyDialogTheme(Form form)
        {
            if (form == null)
                return;
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = BaseFont;
            ApplyDarkTitleBar(form);
        }

        public static GraphicsPath CreateRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0)
                return path;
            int d = Math.Max(1, radius * 2);
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawTab(TabControl tabControl, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= tabControl.TabPages.Count)
                return;
            Rectangle rect = tabControl.GetTabRect(e.Index);
            bool selected = tabControl.SelectedIndex == e.Index;

            using (var bg = new SolidBrush(selected ? Accent : Surface))
                e.Graphics.FillRectangle(bg, rect);

            if (selected)
            {
                using (var line = new SolidBrush(Color.FromArgb(255, 255, 255)))
                    e.Graphics.FillRectangle(line, rect.Left + 12, rect.Bottom - 3, Math.Max(0, rect.Width - 24), 3);
            }
            else
            {
                using (var line = new Pen(Border))
                    e.Graphics.DrawLine(line, rect.Left + 6, rect.Bottom - 1, rect.Right - 6, rect.Bottom - 1);
            }

            TextRenderer.DrawText(e.Graphics, tabControl.TabPages[e.Index].Text,
                selected ? TabFont : BaseFont, rect,
                selected ? Color.White : TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    public class RoundedButton : Button
    {
        public int CornerRadius { get; set; } = 6;
        public Color HoverBackColor { get; set; } = Color.Empty;
        public Color DownBackColor { get; set; } = Color.Empty;
        public Color BorderColor { get; set; } = Color.Empty;
        public int BorderThickness { get; set; } = 0;

        private bool _hover;
        private bool _down;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            AutoSize = false;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Theme.ButtonFont;
            ForeColor = Theme.Text;
            BackColor = Theme.SurfaceAlt;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            Color outside = Parent != null ? Parent.BackColor : Theme.Background;
            pevent.Graphics.Clear(outside);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _down = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            _down = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _down = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            Color fill;
            if (!Enabled)
                fill = Theme.Disabled;
            else if (_down)
                fill = DownBackColor.IsEmpty ? ControlPaint.Light(BackColor, 0.05f) : DownBackColor;
            else if (_hover)
                fill = HoverBackColor.IsEmpty ? ControlPaint.Light(BackColor, 0.12f) : HoverBackColor;
            else
                fill = BackColor;

            using (GraphicsPath path = Theme.CreateRoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(fill))
                g.FillPath(brush, path);

            if (BorderThickness > 0 && !BorderColor.IsEmpty)
            {
                using (GraphicsPath path = Theme.CreateRoundedRect(rect, CornerRadius))
                using (var pen = new Pen(BorderColor, BorderThickness))
                    g.DrawPath(pen, path);
            }

            Rectangle textRect = new Rectangle(6, 0, Width - 12, Height);
            TextRenderer.DrawText(g, Text, Font, textRect,
                Enabled ? ForeColor : Theme.TextMuted,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }
    }

    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 8;
        public Color BorderColor { get; set; } = Color.Empty;
        public int BorderThickness { get; set; } = 1;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color outside = Parent != null ? Parent.BackColor : Theme.Background;
            using (var outsideBrush = new SolidBrush(outside))
                e.Graphics.FillRectangle(outsideBrush, ClientRectangle);

            if (Width <= 0 || Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Theme.CreateRoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);

            if (BorderThickness > 0 && !BorderColor.IsEmpty)
            {
                using (GraphicsPath path = Theme.CreateRoundedRect(rect, CornerRadius))
                using (var pen = new Pen(BorderColor, BorderThickness))
                    e.Graphics.DrawPath(pen, path);
            }
        }
    }

    public class DarkTabControl : TabControl
    {
        private int _hoverIndex = -1;

        public DarkTabControl()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            DrawMode = TabDrawMode.OwnerDrawFixed;
        }

        private int HitTest(Point point)
        {
            for (int i = 0; i < TabPages.Count; i++)
            {
                if (GetTabRect(i).Contains(point))
                    return i;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = HitTest(e.Location);
            if (hit != _hoverIndex)
            {
                _hoverIndex = hit;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverIndex != -1)
            {
                _hoverIndex = -1;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int hit = HitTest(e.Location);
            if (hit >= 0 && hit != SelectedIndex)
            {
                SelectedIndex = hit;
                Invalidate();
            }
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Background);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Background);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < TabPages.Count; i++)
            {
                Rectangle bounds = GetTabRect(i);
                Rectangle pill = new Rectangle(bounds.X + 2, bounds.Y + 2,
                    Math.Max(1, bounds.Width - 4), Math.Max(1, bounds.Height - 4));
                bool selected = i == SelectedIndex;
                bool hover = i == _hoverIndex;

                Color fill = selected ? Theme.Accent : (hover ? Theme.SurfaceAlt : Theme.Surface);
                using (GraphicsPath path = Theme.CreateRoundedRect(pill, 8))
                using (var brush = new SolidBrush(fill))
                    g.FillPath(brush, path);

                if (!selected && hover)
                {
                    using (GraphicsPath path = Theme.CreateRoundedRect(pill, 8))
                    using (var pen = new Pen(Theme.Border, 1f))
                        g.DrawPath(pen, path);
                }

                TextRenderer.DrawText(g, TabPages[i].Text,
                    selected ? Theme.TabFont : Theme.BaseFont, pill,
                    selected ? Color.White : Theme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis);
            }
        }
    }

    public class ModernSlider : Control
    {
        private int _minimum;
        private int _maximum = 10;
        private int _value;
        private bool _dragging;
        private bool _hover;

        public event EventHandler ValueChanged;

        public int Minimum
        {
            get { return _minimum; }
            set
            {
                _minimum = value;
                if (_maximum < _minimum)
                    _maximum = _minimum;
                if (_value < _minimum)
                    _value = _minimum;
                if (_value > _maximum)
                    _value = _maximum;
                Invalidate();
            }
        }

        public int Maximum
        {
            get { return _maximum; }
            set
            {
                _maximum = value;
                if (_maximum < _minimum)
                    _minimum = _maximum;
                if (_value < _minimum)
                    _value = _minimum;
                if (_value > _maximum)
                    _value = _maximum;
                Invalidate();
            }
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int next = Math.Max(_minimum, Math.Min(_maximum, value));
                if (_value == next)
                    return;
                _value = next;
                Invalidate();
                var handler = ValueChanged;
                if (handler != null)
                    handler(this, EventArgs.Empty);
            }
        }

        public ModernSlider()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);
            BackColor = Theme.Surface;
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                    return true;
                default:
                    return base.IsInputKey(keyData);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trackHeight = 4;
            int padding = 8;
            int cy = Height / 2;
            int trackWidth = Math.Max(1, Width - padding * 2);
            Rectangle track = new Rectangle(padding, cy - trackHeight / 2, trackWidth, trackHeight);

            float ratio = _maximum > _minimum
                ? (float)(_value - _minimum) / (_maximum - _minimum)
                : 0f;
            int thumbSize = 14;
            int thumbX = track.X + (int)Math.Round(track.Width * ratio);

            Color trackColor = Enabled ? Theme.Border : Theme.Disabled;
            using (GraphicsPath path = Theme.CreateRoundedRect(track, 2))
            using (var brush = new SolidBrush(trackColor))
                g.FillPath(brush, path);

            int fillWidth = Math.Max(0, thumbX - track.X);
            if (fillWidth > 0 && Enabled)
            {
                Rectangle fill = new Rectangle(track.X, track.Y, fillWidth, trackHeight);
                using (GraphicsPath path = Theme.CreateRoundedRect(fill, 2))
                using (var brush = new SolidBrush(Theme.Accent))
                    g.FillPath(brush, path);
            }

            var thumb = new Rectangle(thumbX - thumbSize / 2, cy - thumbSize / 2, thumbSize, thumbSize);
            Color thumbFill = Enabled ? Color.White : Theme.TextMuted;
            using (var brush = new SolidBrush(thumbFill))
                g.FillEllipse(brush, thumb);

            if (Enabled)
            {
                Color ring = (_dragging || _hover) ? Theme.AccentHover : Theme.Accent;
                using (var pen = new Pen(ring, 2f))
                    g.DrawEllipse(pen, thumb.X + 1, thumb.Y + 1, thumb.Width - 2, thumb.Height - 2);
            }

            if (Focused)
            {
                using (var pen = new Pen(Color.FromArgb(120, Theme.Accent)))
                    g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        private void SetFromX(int x)
        {
            int usable = Math.Max(1, Width - 16);
            int offset = Math.Max(0, Math.Min(usable, x - 8));
            int range = _maximum - _minimum;
            if (range <= 0)
                return;
            Value = _minimum + (int)Math.Round((double)offset / usable * range);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                Focus();
                _dragging = true;
                Capture = true;
                SetFromX(e.X);
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hover = ClientRectangle.Contains(e.Location);
            if (hover != _hover)
            {
                _hover = hover;
                Invalidate();
            }
            if (_dragging)
                SetFromX(e.X);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hover)
            {
                _hover = false;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                Capture = false;
                Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!Enabled)
                return;
            int range = _maximum - _minimum;
            if (range <= 0)
                return;
            int step = Math.Max(1, range / 20);
            Value = _value + (e.Delta > 0 ? step : -step);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled)
                return;
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down)
            {
                Value = _value - 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up)
            {
                Value = _value + 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Home)
            {
                Value = _minimum;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.End)
            {
                Value = _maximum;
                e.Handled = true;
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }
    }
}
