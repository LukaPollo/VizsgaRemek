using DesktopApp.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Services
{
    public static class BizonylatNyomtato
    {
        private static CultureInfo magyar = new CultureInfo("hu-HU");

        private static Font cimBetu = new Font("Segoe UI", 12F, FontStyle.Bold);
        private static Font felkover = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static Font alap = new Font("Segoe UI", 9F);
        private static Font kicsi = new Font("Segoe UI", 7.5F);

        private static Brush fekete = new SolidBrush(Color.FromArgb(17, 24, 39));
        private static Brush szurke = new SolidBrush(Color.FromArgb(107, 114, 128));
        private static Brush piros = new SolidBrush(Color.FromArgb(185, 28, 28));
        private static Pen vonal = new Pen(Color.FromArgb(17, 24, 39), 1.5F);
        private static Pen halvany = new Pen(Color.FromArgb(209, 213, 219));

        private static string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        public static void Elonezet(Bizonylat b, IWin32Window szulo)
        {
            using (PrintDocument dokumentum = new PrintDocument())
            using (PrintPreviewDialog elonezet = new PrintPreviewDialog())
            {
                dokumentum.DocumentName = "Bizonylat " + b.Szam;
                dokumentum.DefaultPageSettings.Margins = new Margins(50, 50, 40, 40);
                dokumentum.PrintPage += (s, e) => Rajzol(e.Graphics, b, e.MarginBounds);

                elonezet.Document = dokumentum;
                elonezet.Width = 1000;
                elonezet.Height = 900;
                elonezet.StartPosition = FormStartPosition.CenterParent;
                elonezet.UseAntiAlias = true;
                elonezet.ShowDialog(szulo);
            }
        }

        private static void Rajzol(Graphics g, Bizonylat b, Rectangle ter)
        {
            int fel = ter.Height / 2;

            Peldany(g, b, new Rectangle(ter.Left, ter.Top, ter.Width, fel - 20), "1. példány – befizetőé");

            using (Pen szaggatott = new Pen(Color.FromArgb(156, 163, 175)) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(szaggatott, ter.Left - 30, ter.Top + fel, ter.Right + 30, ter.Top + fel);
            }
            g.DrawString("vágja itt", kicsi, szurke, ter.Left, ter.Top + fel + 2);

            Peldany(g, b, new Rectangle(ter.Left, ter.Top + fel + 20, ter.Width, fel - 20), "2. példány – pénztáré");
        }

        private static void Jobbra(Graphics g, string szoveg, Font betu, Brush ecset, float jobbSzel, float y)
        {
            using (StringFormat forma = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.DrawString(szoveg, betu, ecset, new RectangleF(jobbSzel - 300, y, 300, 20), forma);
            }
        }

        private static void Peldany(Graphics g, Bizonylat b, Rectangle ter, string peldanyNev)
        {
            float x = ter.Left;
            float y = ter.Top;
            float w = ter.Width;
            float jobb = ter.Right;

            bool vanAlapitvany = !string.IsNullOrEmpty(b.Alapitvany);
            string fejlec = vanAlapitvany ? b.Alapitvany : b.Iskola;
            string fejlecAlatt = (vanAlapitvany ? b.Iskola + Environment.NewLine : "")
                + (string.IsNullOrEmpty(b.Cim) ? "" : b.Cim + Environment.NewLine)
                + (string.IsNullOrEmpty(b.Adoszam) ? "" : "Adószám: " + b.Adoszam);

            g.DrawString(fejlec, cimBetu, fekete, new RectangleF(x, y, w * 0.58F, 22));
            g.DrawString(fejlecAlatt, alap, szurke, new RectangleF(x, y + 22, w * 0.58F, 52));

            Jobbra(g, "BEFIZETÉSI BIZONYLAT", cimBetu, fekete, jobb, y);
            Jobbra(g, "Szám: " + b.Szam, felkover, fekete, jobb, y + 22);
            Jobbra(g, "Kelt: " + b.Datum, alap, fekete, jobb, y + 38);
            Jobbra(g, peldanyNev, alap, szurke, jobb, y + 54);

            y += 80;
            g.DrawLine(vonal, x, y, jobb, y);
            y += 10;

            g.DrawString("Befizető: " + b.Diak + " (" + b.Osztaly + ") · diákkód: " + b.Kod, felkover, fekete, x, y);
            y += 26;

            float keszpenzSzel = x + w * 0.66F;
            float utalasSzel = x + w * 0.83F;

            g.DrawString("Tétel", alap, szurke, x, y);
            Jobbra(g, "Készpénz", alap, szurke, keszpenzSzel, y);
            Jobbra(g, "Utalás", alap, szurke, utalasSzel, y);
            Jobbra(g, "Összesen", alap, szurke, jobb, y);
            y += 18;
            g.DrawLine(halvany, x, y, jobb, y);
            y += 4;

            using (StringFormat levag = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                foreach (BizonylatTetel t in b.Tetelek)
                {
                    g.DrawString(t.Cim, alap, fekete, new RectangleF(x, y, w * 0.48F, 18), levag);
                    Jobbra(g, Ft(t.Keszpenz), alap, fekete, keszpenzSzel, y);
                    Jobbra(g, Ft(t.Utalas), alap, fekete, utalasSzel, y);
                    Jobbra(g, Ft(t.Keszpenz + t.Utalas), alap, fekete, jobb, y);
                    y += 18;
                }
            }

            g.DrawLine(halvany, x, y, jobb, y);
            y += 4;
            g.DrawString("Összesen", felkover, fekete, x, y);
            Jobbra(g, Ft(b.Keszpenz), felkover, fekete, keszpenzSzel, y);
            Jobbra(g, Ft(b.Utalas), felkover, fekete, utalasSzel, y);
            Jobbra(g, Ft(b.Osszeg), felkover, fekete, jobb, y);
            y += 26;

            if (b.Forras == "handover")
            {
                g.DrawString("Osztályfőnöki leadásból átvett készpénz (leadás #" + b.LeadasId + ")", alap, szurke, x, y);
                y += 18;
            }
            if (!string.IsNullOrEmpty(b.Megjegyzes))
            {
                g.DrawString("Megjegyzés: " + b.Megjegyzes, alap, fekete, new RectangleF(x, y, w, 32));
                y += 20;
            }
            if (b.Sztornozva != null)
            {
                g.DrawString("SZTORNÓZVA – " + b.Sztornozva + (string.IsNullOrEmpty(b.SztornoOka) ? "" : " · " + b.SztornoOka), felkover, piros, new RectangleF(x, y, w, 32));
            }

            float alairas = ter.Bottom - 46;
            float szelesseg = w * 0.32F;
            g.DrawLine(halvany, x, alairas, x + szelesseg, alairas);
            g.DrawLine(halvany, jobb - szelesseg, alairas, jobb, alairas);
            using (StringFormat kozepre = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString("Befizető aláírása", alap, szurke, new RectangleF(x, alairas + 3, szelesseg, 18), kozepre);
                g.DrawString("Átvette: " + b.Rogzitette, alap, szurke, new RectangleF(jobb - szelesseg, alairas + 3, szelesseg, 18), kozepre);
            }

            g.DrawString("Készült az Oktatási Pénzügykezelő rendszerrel.", kicsi, szurke, x, ter.Bottom - 14);
        }
    }
}
