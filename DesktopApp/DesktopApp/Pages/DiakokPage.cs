using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DesktopApp.Forms;
using System.Threading.Tasks;

namespace DesktopApp.Pages
{
    public partial class DiakokPage : UserControl
    {
        private List<Osztaly> osztalyok = new List<Osztaly>();
        private List<Diak> diakok = new List<Diak>();

        private Font felkover = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        private Font cimkeBetu = new Font("Segoe UI", 8.25f, FontStyle.Bold);
        private Color kek = Color.FromArgb(61, 111, 224);
        private Color kekHatter = Color.FromArgb(232, 239, 253);
        private Color sotet = Color.FromArgb(31, 41, 55);
        private CultureInfo magyar = new CultureInfo("hu-HU");

        public DiakokPage()
        {
            InitializeComponent();
        }

        private async void DiakokPage_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtKereses, 36);
            Segedek.Lekerekit(pnlOsztalyok, 10);
            Segedek.Lekerekit(pnlDiakok, 10);
            Segedek.Lekerekit(btnUjDiak, 8);
            Segedek.LetiltottSzin(btnUjDiak, Color.FromArgb(176, 197, 240));
            Segedek.LetiltottSzin(btnFiokok, Color.FromArgb(243, 244, 246));
            Segedek.Helyorzo(txtKereses, "Keresés: név, OM, belső kód");

            colFiok.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colHatralek.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            lblOfo.Text = "";
            btnUjDiak.Enabled = false;

            await AdatokBetoltese();
        }
        private async Task AdatokBetoltese()
        {
            int kijeloltOsztalyId = KijeloltOsztalyId();
            lblDarab.Text = "Betöltés…";
            string tanev;

            try
            {
                osztalyok = await ApiKliens.OsztalyokLekerese();
                diakok = await ApiKliens.DiakokLekerese();
                tanev = await ApiKliens.AktivTanev();
            }
            catch (Exception ex)
            {
                lblDarab.Text = "";
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a diákokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (this.IsDisposed)
            {
                return;
            }

            FaFelepitese();
            lblOsztalyokCim.Text = "Osztályok · " + tanev;

            foreach (TreeNode evfolyam in tvOsztalyok.Nodes)
            {
                foreach (TreeNode osztaly in evfolyam.Nodes)
                {
                    if (((Osztaly)osztaly.Tag).Id == kijeloltOsztalyId)
                    {
                        tvOsztalyok.SelectedNode = osztaly;
                    }
                }
            }

            TablaFrissitese();
        }
        private int KijeloltOsztalyId()
        {
            TreeNode node = tvOsztalyok.SelectedNode;
            return node != null && node.Level == 1 ? ((Osztaly)node.Tag).Id : 0;
        }
        private void FaFelepitese()
        {
            tvOsztalyok.BeginUpdate();
            tvOsztalyok.Nodes.Clear();
            tvOsztalyok.Nodes.Add("Összes diák");

            TreeNode evfolyamNode = null;
            int elozoEvfolyam = 0;

            foreach (Osztaly o in osztalyok)
            {
                if (o.Evfolyam != elozoEvfolyam)
                {
                    evfolyamNode = new TreeNode(o.Evfolyam + ". évfolyam");
                    evfolyamNode.Tag = o.Evfolyam;
                    tvOsztalyok.Nodes.Add(evfolyamNode);
                    elozoEvfolyam = o.Evfolyam;
                }

                TreeNode osztalyNode = new TreeNode(o.Nev + " (" + o.Letszam + ")");
                osztalyNode.Tag = o;
                evfolyamNode.Nodes.Add(osztalyNode);
            }

            tvOsztalyok.ExpandAll();
            tvOsztalyok.EndUpdate();
        }

        private void tvOsztalyok_AfterSelect(object sender, TreeViewEventArgs e)
        {
            tvOsztalyok.Invalidate();
            btnUjDiak.Enabled = e.Node.Level == 1;
            btnFiokok.Enabled = e.Node.Level == 1;
            TablaFrissitese();

            if (e.Node.Level != 1)
            {
                lblOfo.Text = "";
                return;
            }

            Osztaly o = (Osztaly)e.Node.Tag;
            lblOfo.Text = o.Ofo != null ? "Ofő: " + o.Ofo : "Nincsenek tanárok megadva.";
            if (o.Helyettes != null)
            {
                lblOfo.Text += "\nHelyettes: " + o.Helyettes;
            }
        }

        private void tvOsztalyok_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void tvOsztalyok_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if (e.Bounds.Width == 0 || e.Bounds.Height == 0)
            {
                return;
            }

            bool kijelolt = e.Node.IsSelected;
            Font betu = kijelolt ? felkover : tvOsztalyok.Font;
            Color szin = kijelolt ? kek : sotet;

            Size meret = TextRenderer.MeasureText(e.Node.Text, betu);
            Rectangle hely = new Rectangle(e.Bounds.X, e.Bounds.Y + 2, meret.Width + 6, e.Bounds.Height - 4);

            e.Graphics.FillRectangle(Brushes.White, e.Bounds.X, e.Bounds.Y, tvOsztalyok.ClientSize.Width - e.Bounds.X, e.Bounds.Height);

            if (kijelolt)
            {
                using (SolidBrush ecset = new SolidBrush(kekHatter))
                {
                    e.Graphics.FillRectangle(ecset, hely);
                }
            }

            TextRenderer.DrawText(e.Graphics, e.Node.Text, betu, hely, szin,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private bool Benne(Diak d, TreeNode node)
        {
            if (node == null || node.Text == "Összes diák")
            {
                return true;
            }

            if (node.Level == 1)
            {
                return d.OsztalyId == ((Osztaly)node.Tag).Id;
            }

            int evfolyam = (int)node.Tag;
            Osztaly diakOsztalya = osztalyok.Find(o => o.Id == d.OsztalyId);
            return diakOsztalya != null && diakOsztalya.Evfolyam == evfolyam;
        }

        private bool IlliKeresesre(Diak d, string keres)
        {
            if (keres == "")
            {
                return true;
            }

            return d.Nev.ToLower().Contains(keres)
                || d.Kod.ToLower().Contains(keres)
                || (d.OmAzonosito != null && d.OmAzonosito.Contains(keres));
        }

        private void TablaFrissitese()
        {
            TreeNode node = tvOsztalyok.SelectedNode;
            string keres = txtKereses.Text.Trim().ToLower();
            bool osztalyKijelolve = node != null && node.Level == 1;
            int aktivDb = 0;
            int archivalt = 0;

            dgvDiakok.Rows.Clear();

            foreach (Diak d in diakok)
            {
                if (!Benne(d, node))
                {
                    continue;
                }

                if (d.Aktiv)
                {
                    aktivDb++;
                }
                else
                {
                    archivalt++;
                    if (!chkArchivalt.Checked)
                    {
                        continue;
                    }
                }

                if (!IlliKeresesre(d, keres))
                {
                    continue;
                }

                string nev = osztalyKijelolve ? d.Nev : d.Nev + " (" + d.Osztaly + ")";
                if (!d.Aktiv)
                {
                    nev += " (archivált)";
                }
                string email = d.Email != null ? d.Email : "–";
                string fiok = d.Fiok == "aktiv" ? "aktív" : d.Fiok;

                int sor = dgvDiakok.Rows.Add(nev, d.Kod, email, fiok, Ft(d.Hatralek));
                dgvDiakok.Rows[sor].Tag = d;

                if (!d.Aktiv)
                {
                    dgvDiakok.Rows[sor].DefaultCellStyle.ForeColor = Color.FromArgb(156, 163, 175);
                    dgvDiakok.Rows[sor].DefaultCellStyle.SelectionForeColor = Color.FromArgb(156, 163, 175);
                }
            }

            dgvDiakok.ClearSelection();

            lblDarab.Text = aktivDb + " diák";
            if (archivalt > 0)
            {
                lblDarab.Text += chkArchivalt.Checked ? " · " + archivalt + " archivált" : " · " + archivalt + " archivált rejtve";
            }

            lblUres.Text = keres != "" ? "Nincs a keresésnek megfelelő diák." : "Ebben az osztályban még nincs diák.";
            lblUres.Visible = dgvDiakok.Rows.Count == 0;
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private void txtKereses_TextChanged(object sender, EventArgs e)
        {
            TablaFrissitese();
        }

        private void dgvDiakok_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colFiok.Index || e.Value == null)
            {
                return;
            }

            e.PaintBackground(e.CellBounds, true);

            string szoveg = e.Value.ToString();
            bool aktiv = szoveg == "aktív";
            Color hatter = szoveg == "aktív" ? Color.FromArgb(220, 243, 227) : szoveg == "nincs" ? Color.FromArgb(253, 232, 232) : Color.FromArgb(236, 238, 241);
            Color betu = szoveg == "aktív" ? Color.FromArgb(22, 101, 52) : szoveg == "nincs" ? Color.FromArgb(153, 27, 27) : Color.FromArgb(75, 85, 99);

            Size meret = TextRenderer.MeasureText(szoveg, cimkeBetu);
            int szel = meret.Width + 10;
            int mag = 20;
            int x = e.CellBounds.X + (e.CellBounds.Width - szel) / 2;
            int y = e.CellBounds.Y + (e.CellBounds.Height - mag) / 2;
            Rectangle cimke = new Rectangle(x, y, szel, mag);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath ut = Lekerekitett(cimke, 10))
            using (SolidBrush ecset = new SolidBrush(hatter))
            {
                e.Graphics.FillPath(ecset, ut);
            }

            TextRenderer.DrawText(e.Graphics, szoveg, cimkeBetu, cimke, betu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }

        private GraphicsPath Lekerekitett(Rectangle r, int sugar)
        {
            int d = sugar * 2;
            GraphicsPath ut = new GraphicsPath();
            ut.AddArc(r.X, r.Y, d, d, 180, 90);
            ut.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            ut.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            ut.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            ut.CloseFigure();
            return ut;
        }

        private void dgvDiakok_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colHatralek.Index || e.Value == null)
            {
                return;
            }

            bool nincsTartozas = e.Value.ToString() == Ft(0);
            e.CellStyle.ForeColor = nincsTartozas ? Color.FromArgb(156, 163, 175) : Color.FromArgb(220, 38, 38);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        }

        private void chkArchivalt_CheckedChanged(object sender, EventArgs e)
        {
            TablaFrissitese();
        }

        private void btnUjDiak_Click(object sender, EventArgs e)
        {
            DiakSzerkesztese(null);
        }

        private void dgvDiakok_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DiakSzerkesztese((Diak)dgvDiakok.Rows[e.RowIndex].Tag);
            }
        }

        private void dgvDiakok_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvDiakok.ClearSelection();
                dgvDiakok.CurrentCell = dgvDiakok.Rows[e.RowIndex].Cells[0];
                dgvDiakok.Rows[e.RowIndex].Selected = true;
                MenuFrissitese((Diak)dgvDiakok.Rows[e.RowIndex].Tag);
                cmsDiak.Show(Cursor.Position);
            }
        }

        private async void DiakSzerkesztese(Diak d)
        {
            using (DiakForm form = new DiakForm(osztalyok, d, KijeloltOsztalyId()))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await AdatokBetoltese();
                }
            }
        }

        private void tsmiSzerkesztes_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow != null)
            {
                DiakSzerkesztese((Diak)dgvDiakok.CurrentRow.Tag);
            }
        }

        private async void OsztalySzerkesztese(Osztaly o)
        {
            List<Tanar> tanarok;
            try
            {
                tanarok = await ApiKliens.TanarokLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a tanárokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (OsztalyForm form = new OsztalyForm(tanarok, o))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await AdatokBetoltese();
                }
            }
        }

        private void btnUjOsztaly_Click(object sender, EventArgs e)
        {
            OsztalySzerkesztese(null);
        }

        private void tvOsztalyok_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.Node.Level == 1)
            {
                tvOsztalyok.SelectedNode = e.Node;
                cmsOsztaly.Show(Cursor.Position);
            }
        }

        private void tsmiOsztalySzerkesztes_Click(object sender, EventArgs e)
        {
            if (tvOsztalyok.SelectedNode != null && tvOsztalyok.SelectedNode.Level == 1)
            {
                OsztalySzerkesztese((Osztaly)tvOsztalyok.SelectedNode.Tag);
            }
        }
        private void MenuFrissitese(Diak d)
        {
            bool vanFiok = d.Fiok != "nincs";
            bool letiltva = d.Fiok == "letiltva";

            tsmiPenztar.Visible = d.Aktiv;

            tsmiUjJelszo.Visible = vanFiok && d.Aktiv && !letiltva;

            tsmiFiok.Visible = vanFiok && (d.Aktiv || !letiltva);
            tsmiFiok.Text = letiltva ? "Fiók engedélyezése" : "Fiók letiltása";

            tssFiok.Visible = tsmiUjJelszo.Visible || tsmiFiok.Visible;

            tsmiArchivalas.Text = d.Aktiv ? "Archiválás…" : "Visszaállítás";
            tsmiArchivalas.ForeColor = d.Aktiv ? Color.FromArgb(220, 38, 38) : Color.FromArgb(31, 41, 55);

            tsmiTorles.Visible = d.Fiok == "nincs";
        }
        private async void tsmiTorles_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow == null)
            {
                return;
            }
            Diak d = (Diak)dgvDiakok.CurrentRow.Tag;

            DialogResult valasz = MessageBox.Show(
                d.Nev + " (" + d.Osztaly + ") végleg törlődik a rendszerből. Ezt nem lehet visszavonni.\n\n"
                + "Csak akkor töröld, ha tévedésből került be. Ha a diák elment vagy végzett, archiváld helyette.\n\n"
                + "Törlöd?",
                "Diák törlése", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await ApiKliens.DiakTorlese(d.Id);
                await AdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült törölni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private async void tsmiArchivalas_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow == null)
            {
                return;
            }
            Diak d = (Diak)dgvDiakok.CurrentRow.Tag;

            if (d.Aktiv)
            {
                using (ArchivalasForm form = new ArchivalasForm(d))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        await AdatokBetoltese();
                    }
                }
                return;
            }

            DialogResult valasz = MessageBox.Show(d.Nev + " újra aktív diák lesz, és ha van app fiókja, az is újra engedélyezve lesz.\n\nVisszaállítod?", "Diák visszaállítása", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await ApiKliens.DiakStatuszModositasa(d.Id, "active");
                await AdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült visszaállítani", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void tsmiFiok_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow == null)
            {
                return;
            }
            Diak d = (Diak)dgvDiakok.CurrentRow.Tag;
            bool engedelyez = d.Fiok == "letiltva";

            string kerdes = engedelyez
                ? d.Nev + " újra be tud majd lépni a diák appba.\n\nEngedélyezed a fiókot?"
                : d.Nev + " nem tud majd belépni a diák appba, amíg újra nem engedélyezed.\n\nLetiltod a fiókot?";
            DialogResult valasz = MessageBox.Show(kerdes, engedelyez ? "Fiók engedélyezése" : "Fiók letiltása", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await ApiKliens.FiokModositasa(d.Id, engedelyez);
                await AdatokBetoltese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült módosítani a fiókot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void tsmiUjJelszo_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow == null)
            {
                return;
            }
            Diak d = (Diak)dgvDiakok.CurrentRow.Tag;

            DialogResult valasz = MessageBox.Show("Új ideiglenes jelszót generálsz " + d.Nev + " részére. A régi jelszava nem lesz érvényes.\n\nFolytatod?", "Új jelszó", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            string jelszo;
            try
            {
                jelszo = await ApiKliens.UjJelszo(d.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült új jelszót adni", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (UjJelszoForm form = new UjJelszoForm(d.Nev, jelszo))
            {
                form.ShowDialog(this);
            }
        }

        private async void btnCsvImport_Click(object sender, EventArgs e)
        {
            using (CsvImportForm form = new CsvImportForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await AdatokBetoltese();
                }
            }
        }
        private void btnFiokok_Click(object sender, EventArgs e)
        {
            if (tvOsztalyok.SelectedNode == null || tvOsztalyok.SelectedNode.Level != 1)
            {
                return;
            }

            Osztaly o = (Osztaly)tvOsztalyok.SelectedNode.Tag;
            List<Diak> fiokNelkul = diakok.FindAll(d => d.OsztalyId == o.Id && d.Aktiv && d.Fiok == "nincs");

            using (FiokGeneralasForm form = new FiokGeneralasForm(o, fiokNelkul))
            {
                form.ShowDialog(this);
            }
        }
        private async void btnTanevvaltas_Click(object sender, EventArgs e)
        {
            if (osztalyok.Count == 0)
            {
                MessageBox.Show("Az aktív tanévben még nincs osztály.", "Tanévváltás", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (TanevvaltasForm form = new TanevvaltasForm(osztalyok, diakok))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await AdatokBetoltese();
                }
            }
        }

        private void tsmiPenztar_Click(object sender, EventArgs e)
        {
            if (dgvDiakok.CurrentRow != null)
            {
                ((MainForm)FindForm()).PenztarbaDiakkal(((Diak)dgvDiakok.CurrentRow.Tag).Id);
            }
        }
    }
}