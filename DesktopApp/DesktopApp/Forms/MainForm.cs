using DesktopApp.Forms;
using DesktopApp.Pages;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp
{
    public partial class MainForm : Form
    {
        private Button aktivgomb;
        private List<Button> menuGombok = new List<Button>();

        public MainForm()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(guna2Panel1, 8);
            Segedek.Lekerekit(btnKilepes, 6);
            Segedek.Lekerekit(guna2Button1, 6);
            Segedek.Lekerekit(guna2Button8, 6);
            Segedek.Lekerekit(guna2Button9, 6);
            Segedek.Kor(btnMonogram);

            menuGombok.Add(btniranyitopult);
            menuGombok.Add(btnKerelmek);
            menuGombok.Add(btnPenztar);
            menuGombok.Add(btnPenzugyek);
            menuGombok.Add(btnStatisztika);
            menuGombok.Add(btnDiakok);
            menuGombok.Add(btnAdmin);

            foreach (Button gomb in menuGombok)
            {
                gomb.Click -= btniranyitopult_Click;
                gomb.Click += btniranyitopult_Click;
                Segedek.Lekerekit(gomb, 8);
            }

            lblschool.Text = Munkamenet.Intezmeny.ShortName;
            toolTip1.SetToolTip(lblschool, Munkamenet.Intezmeny.Name);
            lblname.Text = Munkamenet.Felhasznalo.Name;
            lblschool_year.Text = Munkamenet.Tanev;
            lblrole.Text = Munkamenet.Felhasznalo.Role;
            btnMonogram.Text = Segedek.Monogram(Munkamenet.Felhasznalo.Name);

            Megnyit(btniranyitopult);
        }

        private void btniranyitopult_Click(object sender, EventArgs e)
        {
            Megnyit((Button)sender);
        }

        private void Megnyit(Button gomb) 
        {
            if (gomb == aktivgomb) { return; }

            Control oldal;
            if (gomb == btniranyitopult)
            {
                oldal = new IranyitopultPage();
            }
            else if (gomb == btnKerelmek)
            {
                oldal = new KerelmekPage();
            }
            else if (gomb == btnPenztar)
            {
                oldal = new PenztarPage();
            }
            else if (gomb == btnDiakok)
            {
                oldal = new DiakokPage();
            }
            else if (gomb == btnPenzugyek)
            {
                oldal = new PenzugyekPage();
            }
            else
            {
                oldal = new Label { Text = gomb.Text + " – hamarosan", Font = new Font("Segoe UI", 16) };
            }

            while (pnlContent.Controls.Count > 0)
            {
                pnlContent.Controls[0].Dispose();
            }
            oldal.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(oldal);

            Kiemel(gomb);
        }
        public void PenztarbaDiakkal(int diakId)
        {
            Megnyit(btnPenztar);
            PenztarPage penztar = pnlContent.Controls[0] as PenztarPage;
            if (penztar != null)
            {
                penztar.DiakMegnyitasa(diakId);
            }
        }

        private void Kiemel(Button gomb)
        {
            if (aktivgomb != null)  
            {
                aktivgomb.BackColor = Color.FromArgb(27, 35, 56);
                aktivgomb.ForeColor = Color.FromArgb(201, 211, 238);
                aktivgomb.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 49, 79);
                aktivgomb.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            }

            gomb.BackColor = Color.FromArgb(100, 149, 245);
            gomb.ForeColor = Color.White;
            gomb.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 149, 245);
            gomb.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            aktivgomb = gomb;

            lblmenupont.Text = gomb.Text;
        }

        private void btnKilepes_Click(object sender, EventArgs e)
        {
            DialogResult valasz = MessageBox.Show("Biztosan kijelentkezel?", "Kijelentkezés",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (valasz == DialogResult.Yes)
            {
                Munkamenet.Kilepes();
                Close();
            }
        }
    }
}
