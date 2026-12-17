using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DesktopApp.Services
{
    public static class Segedek
    {
        private static string[] cimek = { "dr", "prof", "ifj", "id", "özv", "phd", "dipl" };

        public static string Monogram(string nev)
        {
            string eredmeny = "";
            foreach (string resz in nev.Split(' '))
            {
                string tiszta = resz.Trim('.', ',').ToLower();
                if (tiszta == "" || Array.IndexOf(cimek, tiszta) >= 0)
                {
                    continue;
                }
                if (eredmeny.Length < 2)
                {
                    eredmeny += char.ToUpper(resz[0]);
                }
            }
            return eredmeny;
        }

        public static void Lekerekit(Control c, int sugar)
        {
            LekerekitettAlak(c, sugar);
            c.Resize += (s, e) => LekerekitettAlak(c, sugar);
        }

        private static void LekerekitettAlak(Control c, int sugar)
        {
            int d = sugar * 2;
            GraphicsPath ut = new GraphicsPath();
            ut.AddArc(0, 0, d, d, 180, 90);
            ut.AddArc(c.Width - d, 0, d, d, 270, 90);
            ut.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            ut.AddArc(0, c.Height - d, d, d, 90, 90);
            ut.CloseFigure();
            c.Region = new Region(ut);
        }

        public static void Kor(Control c)
        {
            GraphicsPath ut = new GraphicsPath();
            ut.AddEllipse(0, 0, c.Width, c.Height);
            c.Region = new Region(ut);
        }

        public static void Helyorzo(TextBox txt, string szoveg)
        {
            Label lbl = new Label();
            lbl.Text = szoveg;
            lbl.ForeColor = Color.Gray;
            lbl.BackColor = txt.BackColor;
            lbl.AutoSize = true;
            lbl.Location = new Point(3, 0);
            lbl.Cursor = Cursors.IBeam;
            txt.Controls.Add(lbl);
            lbl.BackColor = txt.Enabled ? txt.BackColor : SystemColors.Control;

            lbl.Click += (s, e) => txt.Focus();
            txt.TextChanged += (s, e) => lbl.Visible = txt.Text == "";
            txt.EnabledChanged += (s, e) => lbl.BackColor = txt.Enabled ? txt.BackColor : SystemColors.Control;
        }

        public static void Mezo(TextBox txt, int magassag)
        {
            Panel keret = new Panel();
            keret.BackColor = Color.White;
            keret.Location = txt.Location;
            keret.Size = new Size(txt.Width, magassag);
            keret.Anchor = txt.Anchor;
            keret.Margin = txt.Margin;
            keret.TabIndex = txt.TabIndex;
            keret.Paint += (s, e) =>
            {
                Color szin = txt.Focused ? Color.FromArgb(61, 111, 224) : Color.FromArgb(209, 213, 219);
                using (Pen toll = new Pen(szin))
                {
                    e.Graphics.DrawRectangle(toll, 0, 0, keret.Width - 1, keret.Height - 1);
                }
            };

            Control szulo = txt.Parent;
            int hely = szulo.Controls.GetChildIndex(txt);
            szulo.Controls.Add(keret);
            szulo.Controls.SetChildIndex(keret, hely);

            txt.BorderStyle = BorderStyle.None;
            txt.Location = new Point(10, (magassag - txt.Height) / 2);
            txt.Width = keret.Width - 20;
            txt.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            keret.Controls.Add(txt);
            keret.BackColor = txt.Enabled ? Color.White : SystemColors.Control;

            keret.Click += (s, e) => txt.Focus();
            txt.Enter += (s, e) => keret.Invalidate();
            txt.Leave += (s, e) => keret.Invalidate();
            txt.EnabledChanged += (s, e) => keret.BackColor = txt.Enabled ? Color.White : SystemColors.Control;
        }

        public static void Lista(ComboBox cmb)
        {
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 30;
            cmb.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    Rectangle hely = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
                    TextRenderer.DrawText(e.Graphics, cmb.GetItemText(cmb.Items[e.Index]), cmb.Font, hely, e.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
            };
        }

        public static void LetiltottSzin(Button gomb, Color letiltott)
        {
            Color normal = gomb.BackColor;
            gomb.BackColor = gomb.Enabled ? normal : letiltott;
            gomb.EnabledChanged += (s, e) => gomb.BackColor = gomb.Enabled ? normal : letiltott;
        }
    }
}
