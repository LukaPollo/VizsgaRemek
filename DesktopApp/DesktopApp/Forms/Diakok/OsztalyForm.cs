using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class OsztalyForm : Form
    {
        private List<Tanar> tanarok;
        private Osztaly osztaly;

        public OsztalyForm(List<Tanar> tanarok, Osztaly osztaly)
        {
            InitializeComponent();
            this.tanarok = tanarok;
            this.osztaly = osztaly;
        }

        private void OsztalyForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtNev, 36);
            Segedek.Lista(cmbEvfolyam);
            Segedek.Lista(cmbOfo);
            Segedek.Lista(cmbHelyettes);
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtNev, "pl. 9.A, 11.BH vagy 1/9.E");

            Tanar nincs = new Tanar { Id = 0, Nev = "– nincs –" };
            cmbOfo.Items.Add(nincs);
            cmbHelyettes.Items.Add(nincs);
            foreach (Tanar t in tanarok)
            {
                cmbOfo.Items.Add(t);
                cmbHelyettes.Items.Add(t);
            }

            lblHiba.Visible = false;

            if (osztaly == null)
            {
                Text = "Új osztály";
                lblCim.Text = "Új osztály";
                cmbOfo.SelectedIndex = 0;
                cmbHelyettes.SelectedIndex = 0;
            }
            else
            {
                Text = "Osztály szerkesztése";
                lblCim.Text = "Osztály szerkesztése";
                txtNev.Text = osztaly.Nev;
                cmbEvfolyam.SelectedItem = osztaly.Evfolyam.ToString();
                TanarKivalasztasa(cmbOfo, osztaly.OfoId);
                TanarKivalasztasa(cmbHelyettes, osztaly.HelyettesId);
            }
        }

        private void TanarKivalasztasa(ComboBox lista, int tanarId)
        {
            for (int i = 0; i < lista.Items.Count; i++)
            {
                if (((Tanar)lista.Items[i]).Id == tanarId)
                {
                    lista.SelectedIndex = i;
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
                HibaKiirasa("Add meg az osztály nevét.");
                return;
            }
            if (cmbEvfolyam.SelectedItem == null)
            {
                HibaKiirasa("Válassz évfolyamot.");
                return;
            }

            int ofoId = ((Tanar)cmbOfo.SelectedItem).Id;
            int helyettesId = ((Tanar)cmbHelyettes.SelectedItem).Id;
            if (ofoId != 0 && ofoId == helyettesId)
            {
                HibaKiirasa("Az osztályfőnök és a helyettes nem lehet ugyanaz a tanár.");
                return;
            }

            var adatok = new
            {
                nev = txtNev.Text.Trim(),
                evfolyam = int.Parse(cmbEvfolyam.SelectedItem.ToString()),
                ofoId = ofoId,
                helyettesId = helyettesId
            };

            btnMentes.Enabled = false;
            try
            {
                if (osztaly == null)
                {
                    await ApiKliens.OsztalyFelvetele(adatok);
                }
                else
                {
                    await ApiKliens.OsztalyModositasa(osztaly.Id, adatok);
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