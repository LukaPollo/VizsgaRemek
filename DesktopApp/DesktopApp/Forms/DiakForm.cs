using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class DiakForm : Form
    {
        private List<Osztaly> osztalyok;
        private Diak diak;
        private int alapOsztalyId;

        public DiakForm(List<Osztaly> osztalyok, Diak diak, int alapOsztalyId)
        {
            InitializeComponent();
            this.osztalyok = osztalyok;
            this.diak = diak;
            this.alapOsztalyId = alapOsztalyId;
        }

        private void DiakForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtNev, 36);
            Segedek.Mezo(txtOm, 36);
            Segedek.Lista(cmbOsztaly);
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtNev, "pl. Kiss Anna");
            Segedek.Helyorzo(txtOm, "11 számjegy");

            foreach (Osztaly o in osztalyok)
            {
                cmbOsztaly.Items.Add(o);
            }

            lblHiba.Visible = false;

            if (diak == null)
            {
                Text = "Új diák";
                lblCim.Text = "Új diák";
                lblKod.Visible = false;
                OsztalyKivalasztasa(alapOsztalyId);
            }
            else
            {
                Text = "Diák szerkesztése";
                lblCim.Text = "Diák szerkesztése";
                txtNev.Text = diak.Nev;
                txtOm.Text = diak.OmAzonosito;
                lblKod.Text = "Belső kód: " + diak.Kod;
                OsztalyKivalasztasa(diak.OsztalyId);
            }
        }

        private void OsztalyKivalasztasa(int osztalyId)
        {
            for (int i = 0; i < cmbOsztaly.Items.Count; i++)
            {
                if (((Osztaly)cmbOsztaly.Items[i]).Id == osztalyId)
                {
                    cmbOsztaly.SelectedIndex = i;
                }
            }
        }

        private void HibaKiirasa(string uzenet)
        {
            lblHiba.Text = uzenet;
            lblHiba.Visible = true;
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Visible = false;

            if (txtNev.Text.Trim() == "")
            {
                HibaKiirasa("Add meg a diák nevét.");
                return;
            }
            if (cmbOsztaly.SelectedItem == null)
            {
                HibaKiirasa("Válassz osztályt.");
                return;
            }

            var adatok = new
            {
                nev = txtNev.Text.Trim(),
                omAzonosito = txtOm.Text.Trim(),
                osztalyId = ((Osztaly)cmbOsztaly.SelectedItem).Id
            };

            btnMentes.Enabled = false;
            try
            {
                if (diak == null)
                {
                    await ApiKliens.DiakFelvetele(adatok);
                }
                else
                {
                    await ApiKliens.DiakModositasa(diak.Id, adatok);
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                HibaKiirasa(ex.Message);
                btnMentes.Enabled = true;
            }
        }
    }
}