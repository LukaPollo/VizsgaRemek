using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class ArchivalasForm : Form
    {
        private Diak diak;

        public ArchivalasForm(Diak diak)
        {
            InitializeComponent();
            this.diak = diak;
        }

        private void ArchivalasForm_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(btnArchivalas, 8);

            lblDiak.Text = diak.Nev + " · " + diak.Osztaly;
            rbVegzett.Checked = true;

            lblFigyelmeztetes.Visible = diak.Hatralek > 0;
            lblFigyelmeztetes.Text = "Figyelem: a diáknak " + diak.Hatralek.ToString("N0") + " Ft hátraléka van.";

            lblFiokInfo.Visible = diak.Fiok != "nincs";
        }

        private async void btnArchivalas_Click(object sender, EventArgs e)
        {
            string statusz = rbVegzett.Checked ? "graduated" : "left";

            btnArchivalas.Enabled = false;
            try
            {
                await ApiKliens.DiakStatuszModositasa(diak.Id, statusz);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült archiválni", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnArchivalas.Enabled = true;
            }
        }
    }
}