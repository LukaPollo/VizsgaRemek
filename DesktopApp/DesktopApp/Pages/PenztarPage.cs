using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopApp.DTO;


namespace DesktopApp.Forms
{
    public partial class PenztarPage : UserControl
    {
        private List<Diak> diakok = new List<Diak>
        {
            new Diak { Nev = "Szabó Márk",    Osztaly = "9.A",  Kod = "K7Q2M9XA", Ofo = "Fekete Gábor" },
            new Diak { Nev = "Kiss Anna",     Osztaly = "9.A",  Kod = "P3W8D2LK", Ofo = "Fekete Gábor" },
            new Diak { Nev = "Kiss Anna",     Osztaly = "11.C", Kod = "M6R2T9QB", Ofo = "Tóth Ákos" },
            new Diak { Nev = "Nagy Bence",    Osztaly = "9.B",  Kod = "R5T1N6QZ", Ofo = "Varga Edit" },
            new Diak { Nev = "Tóth Lili",     Osztaly = "9.B",  Kod = "H2M9C4XA", Ofo = "Varga Edit" },
            new Diak { Nev = "Horváth Dóra",  Osztaly = "10.A", Kod = "B8K3V7WE", Ofo = "Molnár Péter" }
        };

        private Diak kivalasztottDiak;

        public PenztarPage()
        {
            InitializeComponent();
        }

        // Kiválasztott diák megjelenítése a kártyán
        private void DiakBetoltese(Diak d)
        {
            kivalasztottDiak = d;

            btnDiakMonogram.Text = d.Monogram();
            btnDiakMonogram.Visible = true;
            lblDiakNev.Text = d.Nev;
            lblDiakInfo.Text = d.Osztaly + " · belső kód: " + d.Kod + " · ofő: " + d.Ofo;

            lstTalalatok.Visible = false;
            txtDiakKereses.Text = "";
        }

        // Ha még nincs kiválasztva senki
        private void NincsDiak()
        {
            kivalasztottDiak = null;
            btnDiakMonogram.Visible = false;
            lblDiakNev.Text = "Nincs kiválasztott diák";
            lblDiakInfo.Text = "Keress rá névvel vagy kóddal, vagy olvasd be a QR-kódját.";
        }

        // A lista a kereső alá kerül
        private void ListaElhelyezese()
        {
            Point hely = this.PointToClient(txtDiakKereses.Parent.PointToScreen(txtDiakKereses.Location));

            lstTalalatok.Location = new Point(hely.X, hely.Y + txtDiakKereses.Height + 4);
            lstTalalatok.Width = txtDiakKereses.Width;
            lstTalalatok.Height = Math.Min(lstTalalatok.Items.Count, 8) * lstTalalatok.ItemHeight + 6;
            lstTalalatok.BringToFront();
        }

        private void PenztarPage_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtDiakKereses, 41);
            Segedek.Lekerekit(pnlBefizetes, 10);
            Segedek.Lekerekit(pnlTetelek, 10);
            Segedek.Lekerekit(pnlDiak, 10);
            Segedek.Kor(btnDiakMonogram);
            Segedek.Helyorzo(txtDiakKereses, "Keresés: diák neve vagy kódja…");

            NincsDiak();

            this.MouseDown += (s, ev) => lstTalalatok.Visible = false;   // az oldal üres része
            KattintasFigyelese(this);
        }

        private void txtDiakKereses_TextChanged(object sender, EventArgs e)
        {
            string keres = txtDiakKereses.Text.Trim().ToLower();

            lstTalalatok.BeginUpdate();
            lstTalalatok.Items.Clear();
            if (keres.Length >= 2)
            {
                foreach (Diak d in diakok)
                {
                    if (d.Nev.ToLower().Contains(keres) || d.Kod.ToLower().Contains(keres))
                    {
                        lstTalalatok.Items.Add(d);
                    }
                }
            }
            lstTalalatok.EndUpdate();

            if (lstTalalatok.Items.Count > 0)
            {
                lstTalalatok.SelectedIndex = 0;
                ListaElhelyezese();
                lstTalalatok.Visible = true;
            }
            else
            {
                lstTalalatok.Visible = false;
            }
        }

        private void txtDiakKereses_KeyDown(object sender, KeyEventArgs e)
        {
            if (!lstTalalatok.Visible) { return; }

            if (e.KeyCode == Keys.Down && lstTalalatok.SelectedIndex < lstTalalatok.Items.Count - 1)
            {
                lstTalalatok.SelectedIndex++;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && lstTalalatok.SelectedIndex > 0)
            {
                lstTalalatok.SelectedIndex--;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                DiakBetoltese((Diak)lstTalalatok.SelectedItem);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                lstTalalatok.Visible = false;
            }
        }

        private void lstTalalatok_Click(object sender, EventArgs e)
        {
            if (lstTalalatok.SelectedItem != null)
            {
                DiakBetoltese((Diak)lstTalalatok.SelectedItem);
            }
        }

        private void KattintasFigyelese(Control szulo)
        {
            foreach (Control c in szulo.Controls)
            {
                // a keresőt és a listát (és ami bennük van) kihagyjuk
                if (c == txtDiakKereses || c == lstTalalatok) { continue; }

                c.MouseDown += (s, e) => lstTalalatok.Visible = false;
                KattintasFigyelese(c);   // a benne lévő elemekre is
            }
        }

        private void txtDiakKereses_Leave(object sender, EventArgs e)
        {
            // egy pillanatot vár, hogy kiderüljön, hová került a fókusz;
            // ha a listára kattintottál, ne tűnjön el, különben nem tudnál választani
            BeginInvoke((Action)(() =>
            {
                if (!lstTalalatok.Focused)
                {
                    lstTalalatok.Visible = false;
                }
            }));
        }

        private void txtDiakKereses_Enter(object sender, EventArgs e)
        {
            if (lstTalalatok.Items.Count > 0)
            {
                ListaElhelyezese();
                lstTalalatok.Visible = true;
            }
        }
    }
}
