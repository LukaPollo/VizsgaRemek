using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class TargyForm : Form
    {
        private Termek termek;
        private string[] meretsor = { "XXS", "XS", "S", "M", "L", "XL", "XXL", "XXXL", "4XL", "5XL", "6XL" };

        public TargyForm(Termek termek)
        {
            InitializeComponent();
            Segedek.Mezo(txtNev, 36);
            Segedek.Mezo(txtKategoria, 36);
            Segedek.Mezo(txtAlapar, 36);
            Segedek.Mezo(txtKaucio, 36);
            txtNev.Top += 4;
            txtKategoria.Top += 4;
            txtAlapar.Top += 4;
            txtKaucio.Top += 4;
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtNev, "pl. Iskolapóló");
            Segedek.Helyorzo(txtKategoria, "pl. Ruházat");
            Segedek.Helyorzo(txtAlapar, "pl. 4500");
            Segedek.Helyorzo(txtKaucio, "pl. 3000");
            this.termek = termek;
        }

        private void TargyForm_Load(object sender, EventArgs e)
        {
            txtKaucio.Enabled = false;
            ActiveControl = txtNev;

            if (termek == null)
            {
                return;
            }

            Text = "Tárgy szerkesztése";
            lblCim.Text = "Tárgy szerkesztése";
            txtNev.Text = termek.Nev;
            txtKategoria.Text = termek.Kategoria;
            txtAlapar.Text = termek.Alapar.ToString();
            chkVisszaadando.Checked = termek.Visszaadando;
            txtKaucio.Text = termek.Visszaadando ? termek.Kaucio.ToString() : "";

            foreach (Valtozat v in termek.Valtozatok)
            {
                int sor = dgvValtozatok.Rows.Add(v.Nev, v.ArKulonbseg.ToString());
                dgvValtozatok.Rows[sor].Tag = v;
            }
            dgvValtozatok.ClearSelection();
        }

        private void chkVisszaadando_CheckedChanged(object sender, EventArgs e)
        {
            txtKaucio.Enabled = chkVisszaadando.Checked;
            if (!chkVisszaadando.Checked)
            {
                txtKaucio.Text = "";
            }
        }

        private void Szamjegy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private bool VanIlyenValtozat(string nev)
        {
            foreach (DataGridViewRow sor in dgvValtozatok.Rows)
            {
                if (!sor.IsNewRow && Convert.ToString(sor.Cells[colVNev.Index].Value).Trim().ToUpper() == nev.ToUpper())
                {
                    return true;
                }
            }
            return false;
        }

        private void btnMeretsor_Click(object sender, EventArgs e)
        {
            foreach (string meret in meretsor)
            {
                if (!VanIlyenValtozat(meret))
                {
                    dgvValtozatok.Rows.Add(meret, "0");
                }
            }
        }

        private int KijeloltSor()
        {
            if (dgvValtozatok.CurrentCell == null || dgvValtozatok.Rows[dgvValtozatok.CurrentCell.RowIndex].IsNewRow)
            {
                return -1;
            }
            return dgvValtozatok.CurrentCell.RowIndex;
        }

        private void SorMozgatasa(int honnan, int hova)
        {
            DataGridViewRow sor = dgvValtozatok.Rows[honnan];
            dgvValtozatok.Rows.RemoveAt(honnan);
            dgvValtozatok.Rows.Insert(hova, sor);
            dgvValtozatok.CurrentCell = dgvValtozatok.Rows[hova].Cells[colVNev.Index];
        }

        private void btnFel_Click(object sender, EventArgs e)
        {
            int i = KijeloltSor();
            if (i > 0)
            {
                SorMozgatasa(i, i - 1);
            }
        }

        private void btnLe_Click(object sender, EventArgs e)
        {
            int i = KijeloltSor();
            if (i >= 0 && i < dgvValtozatok.Rows.Count - 2)
            {
                SorMozgatasa(i, i + 1);
            }
        }

        private void btnSorTorles_Click(object sender, EventArgs e)
        {
            int i = KijeloltSor();
            if (i >= 0)
            {
                dgvValtozatok.Rows.RemoveAt(i);
            }
        }

        private void Hiba(string szoveg)
        {
            lblHiba.Text = szoveg;
            lblHiba.Visible = true;
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Visible = false;
            dgvValtozatok.EndEdit();

            string nev = txtNev.Text.Trim();
            int alapar;
            int kaucio = 0;

            if (nev.Length < 2)
            {
                Hiba("Add meg a tárgy nevét (legalább 2 karakter).");
                return;
            }
            if (!int.TryParse(txtAlapar.Text, out alapar) || alapar < 1 || alapar > 9999999)
            {
                Hiba("Az alapár 1 és 9 999 999 Ft közötti egész szám legyen.");
                return;
            }
            if (chkVisszaadando.Checked && (!int.TryParse(txtKaucio.Text, out kaucio) || kaucio < 1 || kaucio > 9999999))
            {
                Hiba("Visszaadandó tárgynál add meg a kauciót (1 és 9 999 999 Ft között).");
                return;
            }

            List<object> valtozatok = new List<object>();
            foreach (DataGridViewRow sor in dgvValtozatok.Rows)
            {
                if (sor.IsNewRow)
                {
                    continue;
                }

                string valtozatNev = Convert.ToString(sor.Cells[colVNev.Index].Value).Trim();
                string arSzoveg = Convert.ToString(sor.Cells[colVAr.Index].Value).Trim();
                if (valtozatNev == "" && arSzoveg == "")
                {
                    continue;
                }
                if (valtozatNev == "")
                {
                    Hiba("Minden változatnak adj nevet, vagy töröld a sort.");
                    return;
                }

                int ar = 0;
                if (arSzoveg != "" && !int.TryParse(arSzoveg, out ar))
                {
                    Hiba("A(z) " + valtozatNev + " árkülönbözete egész szám legyen (pl. 0, 500 vagy -200).");
                    return;
                }

                Valtozat regi = sor.Tag as Valtozat;
                valtozatok.Add(new { id = regi != null ? regi.Id : 0, nev = valtozatNev, arKulonbseg = ar });
            }

            object adat = new
            {
                nev = nev,
                kategoria = txtKategoria.Text.Trim(),
                alapar = alapar,
                visszaadando = chkVisszaadando.Checked,
                kaucio = kaucio,
                valtozatok = valtozatok
            };

            btnMentes.Enabled = false;
            try
            {
                if (termek == null)
                {
                    await ApiKliens.TermekFelvetele(adat);
                }
                else
                {
                    await ApiKliens.TermekModositasa(termek.Id, adat);
                }
            }
            catch (Exception ex)
            {
                Hiba(ex.Message);
                btnMentes.Enabled = true;
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
