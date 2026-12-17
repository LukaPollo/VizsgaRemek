using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class LoginForm : Form
    {
        private List<Intezmeny> intezmenyek = new List<Intezmeny>();

        public LoginForm()
        {
            InitializeComponent();
        }

        private async void LoginForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(cmbsearch, 20);
            Segedek.Lekerekit(btnLogin, 10);
            Segedek.Helyorzo(cmbsearch, "Keresés...");

            await IntezmenyekBetoltese();
        }

        private async Task IntezmenyekBetoltese()
        {
            cmbInstitution.Enabled = false;
            cmbsearch.Enabled = false;
            try
            {
                intezmenyek = await ApiKliens.IntezmenyekLekerese();
                IntezmenyekSzurese();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült elérni a szervert.\n\n" + ex.Message,
                    "Kapcsolódási hiba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                cmbInstitution.Enabled = true;
                cmbsearch.Enabled = true;
            }
        }

        private void IntezmenyekSzurese()
        {
            string keres = cmbsearch.Text.Trim().ToLower();

            cmbInstitution.BeginUpdate();
            cmbInstitution.Items.Clear();
            foreach (Intezmeny i in intezmenyek)
            {
                if (i.ShortName.ToLower().Contains(keres) || i.Name.ToLower().Contains(keres))
                {
                    cmbInstitution.Items.Add(i);
                }
            }
            cmbInstitution.EndUpdate();

            if (cmbInstitution.Items.Count == 1)
            {
                cmbInstitution.SelectedIndex = 0;
            }
        }

        private void cmbsearch_TextChanged(object sender, EventArgs e)
        {
            IntezmenyekSzurese();
        }

        private async void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (cmbInstitution.SelectedItem == null)
            {
                MessageBox.Show("Intézmény választása kötelező!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Add meg az e-mail címed és a jelszavad!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Intezmeny valasztott = (Intezmeny)cmbInstitution.SelectedItem;

            var adatok = new
            {
                institutionCode = valasztott.Code,
                email = txtUsername.Text.Trim(),
                password = txtPassword.Text,
                client = "desktop"
            };

            btnLogin.Enabled = false;

            try
            {
                BelepesValasz valasz = await ApiKliens.Bejelentkezes(adatok);
                Munkamenet.Belepes(valasz);

                txtPassword.Text = "";
                MainForm mainForm = new MainForm();
                mainForm.FormClosed += (s, args) =>
                {
                    if (Munkamenet.Token == null)
                    {
                        txtPassword.Text = "";
                        Show();
                    }
                    else
                    {
                        Close();
                    }
                };
                Hide();
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sikertelen belépés", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private async void lnkMeghivo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult eredmeny;
            using (MeghivoForm ablak = new MeghivoForm())
            {
                eredmeny = ablak.ShowDialog(this);
            }

            if (eredmeny == DialogResult.OK)
            {
                await IntezmenyekBetoltese();
            }
        }

        private void lnkRegisztracio_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisztracioForm ablak = new RegisztracioForm())
            {
                ablak.ShowDialog(this);
            }
        }

        // ez itt meg Ai, atkell nezni
        private void cmbInstitution_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) { return; }

            Intezmeny i = (Intezmeny)cmbInstitution.Items[e.Index];
            bool mezoben = (e.State & DrawItemState.ComboBoxEdit) != 0;      // a zárt mező
            bool kijelolt = (e.State & DrawItemState.Selected) != 0 && !mezoben;

            // háttér: a kijelölt sor halványkék
            Color hatter = kijelolt ? Color.FromArgb(238, 242, 251) : Color.White;
            using (SolidBrush ecset = new SolidBrush(hatter))
            {
                e.Graphics.FillRectangle(ecset, e.Bounds);
            }

            // szöveg két sorba tördelve; a zárt mezőben hely marad a nyílnak
            Rectangle hely = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 2, e.Bounds.Width - 16 - (mezoben ? 24 : 0), e.Bounds.Height - 4);

            TextRenderer.DrawText(e.Graphics, i.Name, cmbInstitution.Font, hely, Color.FromArgb(17, 24, 39), TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void lnkJelszo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (cmbInstitution.SelectedItem == null)
            {
                MessageBox.Show("Előbb válaszd ki az intézményt!", "Elfelejtett jelszó", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Intezmeny valasztott = (Intezmeny)cmbInstitution.SelectedItem;

            using (JelszoForm ablak = new JelszoForm(valasztott))
            {
                if (ablak.ShowDialog(this) == DialogResult.OK)
                {
                    txtPassword.Text = "";
                    txtPassword.Focus();
                }
            }
        }
    }
}