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

        public MainForm()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Megnyit(btniranyitopult);
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {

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
            } else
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
                aktivgomb.FillColor = Color.FromArgb(100, 149, 245);
                aktivgomb.ForeColor = Color.White;
            }
            gomb.FillColor = Color.FromArgb(173, 200, 255);
            gomb.ForeColor = Color.FromArgb(27, 35, 56);
            aktivgomb = gomb;

            lblmenupont.Text = "/ " + gomb.Text;
        }
    }
}
