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

namespace DesktopApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ListaFrissites();
        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "1234")
            {
                if (cmbInstitution.SelectedIndex == -1 || cmbInstitution.Text.EndsWith("találat"))
                {
                    MessageBox.Show("Intézmény választása kötelező!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MainForm mainForm = new MainForm();
                mainForm.FormClosed += (s, args) => Close();
                this.Hide();
                mainForm.Show();
            } else
                {
                    MessageBox.Show("Hibás felhasználónév vagy jelszó!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        List<string> osszes = new List<string>();
        private void ListaFrissites()
        {
            osszes.Clear();
            osszes.AddRange(cmbInstitution.Items.Cast<string>());
            cmbsearch_TextChanged(null, null);
        }

        private void cmbsearch_TextChanged(object sender, EventArgs e)
        {
            string szoveg = cmbsearch.Text.Trim().ToLower();

            string[] talalatok = szoveg == ""
                ? osszes.ToArray()
                : osszes.Where(x => x.ToLower().Contains(szoveg)).ToArray();

            cmbInstitution.Items.Clear();

            if (talalatok.Length > 0)
            {
                if (szoveg != "")
                    cmbInstitution.Items.Add(talalatok.Length + " találat");

                cmbInstitution.Items.AddRange(talalatok);
                cmbInstitution.DropDownHeight = Math.Min(cmbInstitution.Items.Count, 4) * cmbInstitution.ItemHeight + 2;

                if (szoveg != "")
                    cmbInstitution.SelectedIndex = 0;
            }
            else
            {
                cmbInstitution.DroppedDown = false;
                cmbInstitution.Items.Add("Nincs találat");
                cmbInstitution.DropDownHeight = cmbInstitution.ItemHeight + 2;
                cmbInstitution.SelectedIndex = 0;
            }
        }

        private void lnkMeghivo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (MeghivoForm ablak = new MeghivoForm())
            {
                ablak.ShowDialog(this);
            }
        }

        private void lnkRegisztracio_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisztracioForm ablak = new RegisztracioForm())
            {
                ablak.ShowDialog(this);
            }
        }
    }
}
