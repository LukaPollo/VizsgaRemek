using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DesktopApp.Vezerlok
{
    public static class Rajz
    {
        public static GraphicsPath Lekerekitett(RectangleF r, float sugar)
        {
            GraphicsPath ut = new GraphicsPath();
            float d = Math.Min(sugar * 2, Math.Min(r.Width, r.Height));
            if (d <= 0)
            {
                ut.AddRectangle(r);
                return ut;
            }
            ut.AddArc(r.X, r.Y, d, d, 180, 90);
            ut.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            ut.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            ut.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            ut.CloseFigure();
            return ut;
        }

        public static Color Vagy(Color szin, Color helyette)
        {
            return szin.IsEmpty ? helyette : szin;
        }

        public static Color HatterSzine(Control c)
        {
            while (c != null)
            {
                KerekPanel p = c as KerekPanel;
                if (p != null && p.FillColor.A == 255)
                {
                    return p.FillColor;
                }
                if (c.BackColor.A == 255)
                {
                    return c.BackColor;
                }
                c = c.Parent;
            }
            return Color.White;
        }

        public static void Kitolt(Graphics g, GraphicsPath ut, Color szin)
        {
            if (szin.IsEmpty || szin.A == 0)
            {
                return;
            }
            using (SolidBrush ecset = new SolidBrush(szin))
            {
                g.FillPath(ecset, ut);
            }
        }

        public static void Keretez(Graphics g, GraphicsPath ut, Color szin, float vastagsag)
        {
            if (szin.IsEmpty || szin.A == 0 || vastagsag <= 0)
            {
                return;
            }
            using (Pen toll = new Pen(szin, vastagsag))
            {
                g.DrawPath(toll, ut);
            }
        }

        public static RectangleF KeretHelye(Control c, int vastagsag)
        {
            float f = vastagsag / 2f;
            return new RectangleF(f, f, c.Width - 1 - vastagsag, c.Height - 1 - vastagsag);
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Allapot
    {
        private Color fillColor = Color.Empty;
        private Color borderColor = Color.Empty;
        private Color foreColor = Color.Empty;
        private Color customBorderColor = Color.Empty;
        private Color placeholderForeColor = Color.Empty;
        private Color innerColor = Color.Empty;
        private int borderRadius = 0;
        private int borderThickness = 0;
        private int innerOffset = 0;

        public event EventHandler Valtozott;

        [DefaultValue(typeof(Color), "")]
        public Color FillColor { get { return fillColor; } set { fillColor = value; Jelez(); } }

        [DefaultValue(typeof(Color), "")]
        public Color BorderColor { get { return borderColor; } set { borderColor = value; Jelez(); } }

        [DefaultValue(typeof(Color), "")]
        public Color ForeColor { get { return foreColor; } set { foreColor = value; Jelez(); } }

        [DefaultValue(typeof(Color), "")]
        public Color CustomBorderColor { get { return customBorderColor; } set { customBorderColor = value; Jelez(); } }

        [DefaultValue(typeof(Color), "")]
        public Color PlaceholderForeColor { get { return placeholderForeColor; } set { placeholderForeColor = value; Jelez(); } }

        [DefaultValue(typeof(Color), "")]
        public Color InnerColor { get { return innerColor; } set { innerColor = value; Jelez(); } }

        [DefaultValue(0)]
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Jelez(); } }

        [DefaultValue(0)]
        public int BorderThickness { get { return borderThickness; } set { borderThickness = value; Jelez(); } }

        [DefaultValue(0)]
        public int InnerOffset { get { return innerOffset; } set { innerOffset = value; Jelez(); } }

        private void Jelez()
        {
            if (Valtozott != null)
            {
                Valtozott(this, EventArgs.Empty);
            }
        }

        public override string ToString()
        {
            return "";
        }
    }

    public class KerekGomb : Button
    {
        private Color fillColor = Color.FromArgb(94, 148, 255);
        private Color borderColor = Color.FromArgb(213, 218, 223);
        private int borderThickness = 0;
        private int borderRadius = 0;
        private Color customBorderColor = Color.Empty;
        private Padding customBorderThickness = Padding.Empty;
        private HorizontalAlignment textAlign = HorizontalAlignment.Center;
        private HorizontalAlignment imageAlign = HorizontalAlignment.Center;
        private Size imageSize = new Size(20, 20);
        private Point imageOffset = Point.Empty;
        private Point textOffset = Point.Empty;
        private Allapot disabledState = new Allapot();
        private Allapot hoverState = new Allapot();
        private bool egerFolotte = false;

        public KerekGomb()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9f);
            Size = new Size(180, 45);
            disabledState.FillColor = Color.FromArgb(169, 169, 169);
            disabledState.BorderColor = Color.DarkGray;
            disabledState.ForeColor = Color.FromArgb(141, 141, 141);
            disabledState.Valtozott += (s, e) => Invalidate();
            hoverState.Valtozott += (s, e) => Invalidate();
        }

        public Color FillColor { get { return fillColor; } set { fillColor = value; Invalidate(); } }
        public Color BorderColor { get { return borderColor; } set { borderColor = value; Invalidate(); } }
        public int BorderThickness { get { return borderThickness; } set { borderThickness = value; Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Invalidate(); } }
        public Color CustomBorderColor { get { return customBorderColor; } set { customBorderColor = value; Invalidate(); } }
        public Padding CustomBorderThickness { get { return customBorderThickness; } set { customBorderThickness = value; Invalidate(); } }
        public new HorizontalAlignment TextAlign { get { return textAlign; } set { textAlign = value; Invalidate(); } }
        public new HorizontalAlignment ImageAlign { get { return imageAlign; } set { imageAlign = value; Invalidate(); } }
        public Size ImageSize { get { return imageSize; } set { imageSize = value; Invalidate(); } }
        public Point ImageOffset { get { return imageOffset; } set { imageOffset = value; Invalidate(); } }
        public Point TextOffset { get { return textOffset; } set { textOffset = value; Invalidate(); } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot DisabledState { get { return disabledState; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot HoverState { get { return hoverState; } }

        protected virtual float Sugar()
        {
            return borderRadius;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            egerFolotte = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            egerFolotte = false;
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        private Color Valaszt(Color normal, Color hover, Color tiltott)
        {
            if (!Enabled)
            {
                return Rajz.Vagy(tiltott, normal);
            }
            return egerFolotte ? Rajz.Vagy(hover, normal) : normal;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Rajz.HatterSzine(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color hatter = Valaszt(fillColor, hoverState.FillColor, disabledState.FillColor);
            Color keret = Valaszt(borderColor, hoverState.BorderColor, disabledState.BorderColor);
            Color betu = Valaszt(ForeColor, hoverState.ForeColor, disabledState.ForeColor);

            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0, 0, Width - 1, Height - 1), Sugar()))
            {
                Rajz.Kitolt(g, ut, hatter);
            }
            using (GraphicsPath ut = Rajz.Lekerekitett(Rajz.KeretHelye(this, borderThickness), Sugar()))
            {
                Rajz.Keretez(g, ut, keret, borderThickness);
            }

            Color egyedi = Enabled ? customBorderColor : Rajz.Vagy(disabledState.CustomBorderColor, customBorderColor);
            if (!egyedi.IsEmpty && customBorderThickness != Padding.Empty)
            {
                using (SolidBrush ecset = new SolidBrush(egyedi))
                {
                    g.FillRectangle(ecset, 0, 0, customBorderThickness.Left, Height);
                    g.FillRectangle(ecset, 0, 0, Width, customBorderThickness.Top);
                    g.FillRectangle(ecset, Width - customBorderThickness.Right, 0, customBorderThickness.Right, Height);
                    g.FillRectangle(ecset, 0, Height - customBorderThickness.Bottom, Width, customBorderThickness.Bottom);
                }
            }

            int kepSzel = Image != null ? imageSize.Width : 0;
            int koz = Image != null && Text != "" ? 6 : 0;
            Size szovegMeret = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding);
            int kepX = 10;
            Rectangle szovegHelye = new Rectangle(10, 0, Width - 20, Height);
            HorizontalAlignment igazitas = textAlign;

            if (Image != null && imageAlign == HorizontalAlignment.Center)
            {
                kepX = (Width - kepSzel - koz - szovegMeret.Width) / 2;
                szovegHelye = new Rectangle(kepX + kepSzel + koz, 0, szovegMeret.Width + 4, Height);
                igazitas = HorizontalAlignment.Left;
            }
            else if (Image != null && imageAlign == HorizontalAlignment.Left)
            {
                szovegHelye = new Rectangle(10 + kepSzel + koz, 0, Width - 20 - kepSzel - koz, Height);
            }
            else if (Image != null)
            {
                kepX = Width - 10 - kepSzel;
                szovegHelye = new Rectangle(10, 0, Width - 20 - kepSzel - koz, Height);
            }

            if (Image != null)
            {
                int kepY = (Height - imageSize.Height) / 2 + imageOffset.Y;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(Image, new Rectangle(kepX + imageOffset.X, kepY, imageSize.Width, imageSize.Height));
            }

            szovegHelye.Offset(textOffset);
            TextFormatFlags vizszintes = igazitas == HorizontalAlignment.Left ? TextFormatFlags.Left : igazitas == HorizontalAlignment.Right ? TextFormatFlags.Right : TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, Text, Font, szovegHelye, betu, vizszintes | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    public class KorGomb : KerekGomb
    {
        protected override float Sugar()
        {
            return Math.Min(Width, Height) / 2f;
        }
    }

    public class KerekPanel : Panel
    {
        private Color fillColor = Color.Transparent;
        private Color borderColor = Color.Black;
        private int borderThickness = 0;
        private int borderRadius = 0;

        public KerekPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        }

        public Color FillColor { get { return fillColor; } set { fillColor = value; Invalidate(); } }
        public Color BorderColor { get { return borderColor; } set { borderColor = value; Invalidate(); } }
        public int BorderThickness { get { return borderThickness; } set { borderThickness = value; Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0, 0, Width - 1, Height - 1), borderRadius))
            {
                Rajz.Kitolt(e.Graphics, ut, fillColor);
            }
            using (GraphicsPath ut = Rajz.Lekerekitett(Rajz.KeretHelye(this, borderThickness), borderRadius))
            {
                Rajz.Keretez(e.Graphics, ut, borderColor, borderThickness);
            }
        }
    }

    public class KerekTextBox : Control
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private TextBox doboz = new TextBox();
        private Color fillColor = Color.White;
        private Color borderColor = Color.FromArgb(213, 218, 223);
        private int borderRadius = 0;
        private int borderThickness = 1;
        private string placeholderText = "";
        private Color placeholderForeColor = Color.Gray;
        private Allapot disabledState = new Allapot();
        private Allapot hoverState = new Allapot();
        private Allapot focusedState = new Allapot();
        private bool egerFolotte = false;

        public KerekTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);

            doboz.BorderStyle = BorderStyle.None;
            Controls.Add(doboz);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9f);
            ForeColor = Color.FromArgb(31, 41, 55);
            Size = new Size(200, 36);

            disabledState.FillColor = Color.FromArgb(226, 226, 226);
            disabledState.BorderColor = Color.FromArgb(208, 208, 208);
            disabledState.ForeColor = Color.FromArgb(138, 138, 138);
            focusedState.BorderColor = Color.FromArgb(94, 148, 255);
            hoverState.BorderColor = Color.FromArgb(94, 148, 255);

            disabledState.Valtozott += (s, e) => SzinekFrissitese();
            hoverState.Valtozott += (s, e) => Invalidate();
            focusedState.Valtozott += (s, e) => Invalidate();

            doboz.TextChanged += (s, e) => OnTextChanged(e);
            doboz.KeyDown += (s, e) => OnKeyDown(e);
            doboz.KeyPress += (s, e) => OnKeyPress(e);
            doboz.KeyUp += (s, e) => OnKeyUp(e);
            doboz.Click += (s, e) => OnClick(e);
            doboz.GotFocus += (s, e) => Invalidate();
            doboz.LostFocus += (s, e) => Invalidate();
            doboz.MouseEnter += (s, e) => { egerFolotte = true; Invalidate(); };
            doboz.MouseLeave += (s, e) => { egerFolotte = false; Invalidate(); };
            doboz.HandleCreated += (s, e) => HelyorzoBeallitasa();

            SzinekFrissitese();
        }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text { get { return doboz.Text; } set { doboz.Text = value; } }

        public string DefaultText { get { return doboz.Text; } set { doboz.Text = value; } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedText { get { return doboz.SelectedText; } set { doboz.SelectedText = value; } }

        public string PlaceholderText { get { return placeholderText; } set { placeholderText = value; HelyorzoBeallitasa(); } }
        public Color PlaceholderForeColor { get { return placeholderForeColor; } set { placeholderForeColor = value; } }
        public bool UseSystemPasswordChar { get { return doboz.UseSystemPasswordChar; } set { doboz.UseSystemPasswordChar = value; } }
        public char PasswordChar { get { return doboz.PasswordChar; } set { doboz.PasswordChar = value; } }
        public int MaxLength { get { return doboz.MaxLength; } set { doboz.MaxLength = value; } }
        public bool ReadOnly { get { return doboz.ReadOnly; } set { doboz.ReadOnly = value; } }
        public CharacterCasing CharacterCasing { get { return doboz.CharacterCasing; } set { doboz.CharacterCasing = value; } }
        public HorizontalAlignment TextAlign { get { return doboz.TextAlign; } set { doboz.TextAlign = value; } }

        public Color FillColor { get { return fillColor; } set { fillColor = value; SzinekFrissitese(); } }
        public Color BorderColor { get { return borderColor; } set { borderColor = value; Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Elrendezes(); Invalidate(); } }
        public int BorderThickness { get { return borderThickness; } set { borderThickness = value; Invalidate(); } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot DisabledState { get { return disabledState; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot HoverState { get { return hoverState; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot FocusedState { get { return focusedState; } }

        public void SelectAll()
        {
            doboz.SelectAll();
        }

        public void Clear()
        {
            doboz.Clear();
        }

        private void HelyorzoBeallitasa()
        {
            if (doboz.IsHandleCreated)
            {
                SendMessage(doboz.Handle, 0x1501, (IntPtr)1, placeholderText ?? "");
            }
        }

        private void SzinekFrissitese()
        {
            Color hatter = Enabled ? fillColor : Rajz.Vagy(disabledState.FillColor, fillColor);
            doboz.BackColor = hatter.A == 255 ? hatter : Color.White;
            doboz.ForeColor = Enabled ? ForeColor : Rajz.Vagy(disabledState.ForeColor, ForeColor);
            Invalidate();
        }

        private void Elrendezes()
        {
            int bal = Math.Max(10, borderRadius / 2 + 4);
            doboz.Location = new Point(bal, (Height - doboz.Height) / 2);
            doboz.Width = Math.Max(10, Width - 2 * bal);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Elrendezes();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            doboz.Font = Font;
            Elrendezes();
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);
            SzinekFrissitese();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            SzinekFrissitese();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            doboz.Focus();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            doboz.Focus();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            egerFolotte = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            egerFolotte = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color keret = borderColor;
            if (!Enabled)
            {
                keret = Rajz.Vagy(disabledState.BorderColor, borderColor);
            }
            else if (doboz.Focused)
            {
                keret = Rajz.Vagy(focusedState.BorderColor, borderColor);
            }
            else if (egerFolotte)
            {
                keret = Rajz.Vagy(hoverState.BorderColor, borderColor);
            }

            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0, 0, Width - 1, Height - 1), borderRadius))
            {
                Rajz.Kitolt(g, ut, doboz.BackColor);
            }
            using (GraphicsPath ut = Rajz.Lekerekitett(Rajz.KeretHelye(this, borderThickness), borderRadius))
            {
                Rajz.Keretez(g, ut, keret, borderThickness);
            }
        }
    }

    public class KerekComboBox : ComboBox
    {
        private Color borderColor = Color.FromArgb(213, 218, 223);
        private int borderRadius = 0;
        private Color focusedColor = Color.FromArgb(94, 148, 255);
        private int startIndex = -1;
        private Allapot focusedState = new Allapot();

        public KerekComboBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            ItemHeight = 30;
            Font = new Font("Segoe UI", 10f);
            ForeColor = Color.FromArgb(68, 88, 112);
            BackColor = Color.White;
            focusedState.BorderColor = Color.FromArgb(94, 148, 255);
            focusedState.Valtozott += (s, e) => Invalidate();
        }

        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value.A < 255 ? Color.White : value; }
        }

        public Color BorderColor { get { return borderColor; } set { borderColor = value; Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Invalidate(); } }
        public Color FocusedColor { get { return focusedColor; } set { focusedColor = value; Invalidate(); } }
        public int StartIndex { get { return startIndex; } set { startIndex = value; KezdoBeallitasa(); } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot FocusedState { get { return focusedState; } }

        private void KezdoBeallitasa()
        {
            if (startIndex >= 0 && startIndex < Items.Count)
            {
                SelectedIndex = startIndex;
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            KezdoBeallitasa();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool mezoben = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool kijelolt = (e.State & DrawItemState.Selected) != 0 && !mezoben;

            using (SolidBrush ecset = new SolidBrush(kijelolt ? Color.FromArgb(238, 242, 251) : BackColor))
            {
                e.Graphics.FillRectangle(ecset, e.Bounds);
            }

            if (e.Index >= 0)
            {
                Rectangle hely = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
                Color betu = Enabled ? ForeColor : Color.FromArgb(156, 163, 175);
                TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, hely, betu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            base.OnDrawItem(e);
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

        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x000F)
            {
                using (Graphics g = CreateGraphics())
                {
                    KeretRajzolasa(g);
                }
            }
        }

        private void KeretRajzolasa(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush ecset = new SolidBrush(BackColor))
            {
                g.FillRectangle(ecset, Width - 26, 2, 24, Height - 4);
            }

            float x = Width - 15;
            float y = Height / 2f - 2;
            using (Pen toll = new Pen(Color.FromArgb(107, 114, 128), 1.6f))
            {
                g.DrawLines(toll, new PointF[] { new PointF(x - 4, y), new PointF(x, y + 4), new PointF(x + 4, y) });
            }

            Color keret = Focused || DroppedDown ? Rajz.Vagy(focusedState.BorderColor, focusedColor) : borderColor;
            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), borderRadius))
            {
                using (Region kint = new Region(new Rectangle(0, 0, Width, Height)))
                {
                    kint.Exclude(ut);
                    using (SolidBrush ecset = new SolidBrush(Rajz.HatterSzine(Parent)))
                    {
                        g.FillRegion(ecset, kint);
                    }
                }
                Rajz.Keretez(g, ut, keret, 1);
            }
        }
    }

    public class KerekCheckBox : CheckBox
    {
        private Allapot checkedState = new Allapot();
        private Allapot uncheckedState = new Allapot();
        private Color checkMarkColor = Color.White;

        public KerekCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            checkedState.FillColor = Color.FromArgb(94, 148, 255);
            checkedState.BorderColor = Color.FromArgb(94, 148, 255);
            checkedState.BorderRadius = 2;
            uncheckedState.FillColor = Color.White;
            uncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            uncheckedState.BorderRadius = 2;
            uncheckedState.BorderThickness = 1;
            checkedState.Valtozott += (s, e) => Invalidate();
            uncheckedState.Valtozott += (s, e) => Invalidate();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot CheckedState { get { return checkedState; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot UncheckedState { get { return uncheckedState; } }

        public Color CheckMarkColor { get { return checkMarkColor; } set { checkMarkColor = value; Invalidate(); } }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size s = TextRenderer.MeasureText(Text, Font);
            return new Size(s.Width + 22, Math.Max(20, s.Height + 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Rajz.HatterSzine(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Allapot a = Checked ? checkedState : uncheckedState;
            RectangleF kocka = new RectangleF(1, (Height - 16) / 2f, 15, 15);

            using (GraphicsPath ut = Rajz.Lekerekitett(kocka, a.BorderRadius))
            {
                Rajz.Kitolt(g, ut, a.FillColor);
                Rajz.Keretez(g, ut, a.BorderColor, a.BorderThickness);
            }

            if (Checked)
            {
                using (Pen toll = new Pen(checkMarkColor, 2f))
                {
                    g.DrawLines(toll, new PointF[] {
                        new PointF(kocka.X + 3.5f, kocka.Y + 7.5f),
                        new PointF(kocka.X + 6.5f, kocka.Y + 10.5f),
                        new PointF(kocka.X + 11.5f, kocka.Y + 4.5f) });
                }
            }

            Rectangle hely = new Rectangle(22, 0, Width - 22, Height);
            Color betu = Enabled ? ForeColor : Color.FromArgb(156, 163, 175);
            TextRenderer.DrawText(g, Text, Font, hely, betu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    public class KerekRadioButton : RadioButton
    {
        private Allapot checkedState = new Allapot();
        private Allapot uncheckedState = new Allapot();

        public KerekRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            checkedState.FillColor = Color.White;
            checkedState.BorderColor = Color.FromArgb(94, 148, 255);
            checkedState.BorderThickness = 2;
            checkedState.InnerColor = Color.FromArgb(94, 148, 255);
            checkedState.InnerOffset = -4;
            uncheckedState.FillColor = Color.White;
            uncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            uncheckedState.BorderThickness = 2;
            checkedState.Valtozott += (s, e) => Invalidate();
            uncheckedState.Valtozott += (s, e) => Invalidate();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot CheckedState { get { return checkedState; } }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Allapot UncheckedState { get { return uncheckedState; } }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size s = TextRenderer.MeasureText(Text, Font);
            return new Size(s.Width + 22, Math.Max(20, s.Height + 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Rajz.HatterSzine(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Allapot a = Checked ? checkedState : uncheckedState;
            RectangleF kor = new RectangleF(1, (Height - 16) / 2f, 15, 15);

            if (!a.FillColor.IsEmpty && a.FillColor.A > 0)
            {
                using (SolidBrush ecset = new SolidBrush(a.FillColor))
                {
                    g.FillEllipse(ecset, kor);
                }
            }

            if (a.BorderThickness > 0 && !a.BorderColor.IsEmpty)
            {
                RectangleF keretHelye = kor;
                keretHelye.Inflate(-a.BorderThickness / 2f, -a.BorderThickness / 2f);
                using (Pen toll = new Pen(a.BorderColor, a.BorderThickness))
                {
                    g.DrawEllipse(toll, keretHelye);
                }
            }

            if (!a.InnerColor.IsEmpty && a.InnerColor.A > 0)
            {
                RectangleF belso = kor;
                belso.Inflate(a.InnerOffset, a.InnerOffset);
                using (SolidBrush ecset = new SolidBrush(a.InnerColor))
                {
                    g.FillEllipse(ecset, belso);
                }
            }

            Rectangle hely = new Rectangle(22, 0, Width - 22, Height);
            Color betu = Enabled ? ForeColor : Color.FromArgb(156, 163, 175);
            TextRenderer.DrawText(g, Text, Font, hely, betu, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    public class KerekKep : PictureBox
    {
        private Color fillColor = Color.Transparent;
        private int borderRadius = 0;
        private float imageRotate = 0;

        public KerekKep()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        public Color FillColor { get { return fillColor; } set { fillColor = value; Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Invalidate(); } }
        public float ImageRotate { get { return imageRotate; } set { imageRotate = value; } }

        protected virtual GraphicsPath Forma()
        {
            return Rajz.Lekerekitett(new RectangleF(0, 0, Width - 1, Height - 1), borderRadius);
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;
            g.Clear(Rajz.HatterSzine(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath ut = Forma())
            {
                Rajz.Kitolt(g, ut, fillColor);

                if (Image == null || Width < 1 || Height < 1)
                {
                    return;
                }

                float arany = SizeMode == PictureBoxSizeMode.Zoom ? Math.Min((float)Width / Image.Width, (float)Height / Image.Height) : 1;
                float szel = SizeMode == PictureBoxSizeMode.StretchImage ? Width : Image.Width * arany;
                float mag = SizeMode == PictureBoxSizeMode.StretchImage ? Height : Image.Height * arany;
                float x = SizeMode == PictureBoxSizeMode.Normal ? 0 : (Width - szel) / 2;
                float y = SizeMode == PictureBoxSizeMode.Normal ? 0 : (Height - mag) / 2;

                using (Bitmap kep = new Bitmap(Width, Height))
                {
                    using (Graphics kg = Graphics.FromImage(kep))
                    {
                        kg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        kg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        kg.DrawImage(Image, x, y, szel, mag);
                    }
                    using (TextureBrush ecset = new TextureBrush(kep))
                    {
                        g.FillPath(ecset, ut);
                    }
                }
            }
        }
    }

    public class KorKep : KerekKep
    {
        protected override GraphicsPath Forma()
        {
            GraphicsPath ut = new GraphicsPath();
            ut.AddEllipse(0, 0, Width - 1, Height - 1);
            return ut;
        }
    }

    public class KerekProgressBar : Control
    {
        private int ertek = 0;
        private int maximum = 100;
        private int borderRadius = 0;
        private Color fillColor = Color.FromArgb(224, 224, 224);
        private Color progressColor = Color.FromArgb(94, 148, 255);
        private Color progressColor2 = Color.FromArgb(94, 148, 255);

        public KerekProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(300, 30);
        }

        public int Value { get { return ertek; } set { ertek = Math.Max(0, Math.Min(maximum, value)); Invalidate(); } }
        public int Maximum { get { return maximum; } set { maximum = Math.Max(1, value); Invalidate(); } }
        public int BorderRadius { get { return borderRadius; } set { borderRadius = value; Invalidate(); } }
        public Color FillColor { get { return fillColor; } set { fillColor = value; Invalidate(); } }
        public Color ProgressColor { get { return progressColor; } set { progressColor = value; Invalidate(); } }
        public Color ProgressColor2 { get { return progressColor2; } set { progressColor2 = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0, 0, Width - 1, Height - 1), borderRadius))
            {
                Rajz.Kitolt(g, ut, fillColor);
            }

            float szel = (Width - 1) * ertek / (float)maximum;
            if (szel < 1)
            {
                return;
            }

            using (GraphicsPath ut = Rajz.Lekerekitett(new RectangleF(0, 0, szel, Height - 1), borderRadius))
            using (LinearGradientBrush ecset = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), progressColor, progressColor2, 0f))
            {
                g.FillPath(ecset, ut);
            }
        }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class MenuStilus
    {
        public Color ArrowColor { get; set; } = Color.FromArgb(107, 114, 128);
        public Color BorderColor { get; set; } = Color.Gainsboro;
        public Color SelectionArrowColor { get; set; } = Color.White;
        public Color SelectionBackColor { get; set; } = Color.FromArgb(232, 239, 253);
        public Color SelectionForeColor { get; set; } = Color.FromArgb(31, 41, 55);
        public Color SeparatorColor { get; set; } = Color.Gainsboro;
        public bool RoundedEdges { get; set; } = true;
        public TextRenderingHint TextRenderingHint { get; set; } = TextRenderingHint.SystemDefault;
        public ProfessionalColorTable ColorTable { get; set; }

        public override string ToString()
        {
            return "";
        }
    }

    public class KerekMenu : ContextMenuStrip
    {
        private MenuStilus renderStyle = new MenuStilus();

        public KerekMenu()
        {
            Renderer = new MenuRajzolo(this);
        }

        public KerekMenu(IContainer container) : base(container)
        {
            Renderer = new MenuRajzolo(this);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MenuStilus RenderStyle { get { return renderStyle; } }
    }

    public class MenuRajzolo : ToolStripProfessionalRenderer
    {
        private KerekMenu menu;

        public MenuRajzolo(KerekMenu menu)
        {
            this.menu = menu;
            RoundedEdges = false;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.White);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen toll = new Pen(menu.RenderStyle.BorderColor))
            {
                e.Graphics.DrawRectangle(toll, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected || !e.Item.Enabled)
            {
                return;
            }
            using (SolidBrush ecset = new SolidBrush(menu.RenderStyle.SelectionBackColor))
            {
                e.Graphics.FillRectangle(ecset, 2, 0, e.Item.Width - 4, e.Item.Height);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Selected && e.Item.Enabled)
            {
                e.TextColor = menu.RenderStyle.SelectionForeColor;
            }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen toll = new Pen(menu.RenderStyle.SeparatorColor))
            {
                e.Graphics.DrawLine(toll, 4, y, e.Item.Width - 4, y);
            }
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item != null && e.Item.Selected ? menu.RenderStyle.SelectionArrowColor : menu.RenderStyle.ArrowColor;
            base.OnRenderArrow(e);
        }
    }
}
