using DesktopApp.Forms;
using DesktopApp.Pages;
using DesktopApp.Services;
using Guna.UI2.WinForms;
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
        private Guna2Button aktivgomb;
        private List<Guna2Button> menuGombok = new List<Guna2Button>();

        public MainForm()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            menuGombok.Add(btniranyitopult);
            menuGombok.Add(btnKerelmek);
            menuGombok.Add(btnPenztar);
            menuGombok.Add(btnPenzugyek);
            menuGombok.Add(btnStatisztika);
            menuGombok.Add(btnDiakok);
            menuGombok.Add(btnAdmin);

            foreach (Guna2Button gomb in menuGombok)
            {
                gomb.Click -= btniranyitopult_Click;
                gomb.Click += btniranyitopult_Click;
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
            Megnyit((Guna2Button)sender);
        }

        private void Megnyit(Guna2Button gomb) 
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

        private void Kiemel(Guna2Button gomb)
        {
            if (aktivgomb != null)  
            {
                aktivgomb.FillColor = Color.FromArgb(27, 35, 56);
                aktivgomb.ForeColor = Color.FromArgb(201, 211, 238);
                aktivgomb.HoverState.FillColor = Color.FromArgb(38, 49, 79);
                aktivgomb.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            }

            gomb.FillColor = Color.FromArgb(100, 149, 245);
            gomb.ForeColor = Color.White;
            gomb.HoverState.FillColor = Color.FromArgb(100, 149, 245);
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
