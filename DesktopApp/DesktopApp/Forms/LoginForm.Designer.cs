namespace DesktopApp.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.cmbsearch = new DesktopApp.Vezerlok.KerekTextBox();
            this.cmbInstitution = new DesktopApp.Vezerlok.KerekComboBox();
            this.lblInstitution = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new DesktopApp.Vezerlok.KerekGomb();
            this.lnkRegisztracio = new System.Windows.Forms.LinkLabel();
            this.lnkMeghivo = new System.Windows.Forms.LinkLabel();
            this.lnkJelszo = new System.Windows.Forms.LinkLabel();
            this.pnlLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(58)))));
            this.pnlLeft.Controls.Add(this.cmbsearch);
            this.pnlLeft.Controls.Add(this.cmbInstitution);
            this.pnlLeft.Controls.Add(this.lblInstitution);
            this.pnlLeft.Controls.Add(this.lblVersion);
            this.pnlLeft.Controls.Add(this.lblDescription);
            this.pnlLeft.Controls.Add(this.lblBrand);
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(420, 450);
            this.pnlLeft.TabIndex = 0;
            // 
            // cmbsearch
            // 
            this.cmbsearch.BorderRadius = 5;
            this.cmbsearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.cmbsearch.DefaultText = "";
            this.cmbsearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.cmbsearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.cmbsearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.cmbsearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.cmbsearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbsearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbsearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbsearch.Location = new System.Drawing.Point(212, 205);
            this.cmbsearch.Name = "cmbsearch";
            this.cmbsearch.PlaceholderText = "Keresés....";
            this.cmbsearch.SelectedText = "";
            this.cmbsearch.Size = new System.Drawing.Size(158, 20);
            this.cmbsearch.TabIndex = 7;
            this.cmbsearch.TextChanged += new System.EventHandler(this.cmbsearch_TextChanged);
            // 
            // cmbInstitution
            // 
            this.cmbInstitution.BackColor = System.Drawing.Color.Transparent;
            this.cmbInstitution.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(110)))));
            this.cmbInstitution.BorderRadius = 8;
            this.cmbInstitution.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbInstitution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstitution.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbInstitution.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbInstitution.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbInstitution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(70)))));
            this.cmbInstitution.IntegralHeight = false;
            this.cmbInstitution.ItemHeight = 40;
            this.cmbInstitution.Location = new System.Drawing.Point(50, 228);
            this.cmbInstitution.MaxDropDownItems = 4;
            this.cmbInstitution.Name = "cmbInstitution";
            this.cmbInstitution.Size = new System.Drawing.Size(320, 46);
            this.cmbInstitution.TabIndex = 5;
            this.cmbInstitution.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cmbInstitution_DrawItem);
            // 
            // lblInstitution
            // 
            this.lblInstitution.AutoSize = true;
            this.lblInstitution.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblInstitution.ForeColor = System.Drawing.Color.White;
            this.lblInstitution.Location = new System.Drawing.Point(47, 205);
            this.lblInstitution.Name = "lblInstitution";
            this.lblInstitution.Size = new System.Drawing.Size(159, 20);
            this.lblInstitution.TabIndex = 4;
            this.lblInstitution.Text = "Intézmény kiválasztása";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblVersion.ForeColor = System.Drawing.Color.LightGray;
            this.lblVersion.Location = new System.Drawing.Point(47, 389);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(65, 15);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "Verzió 1.0.0";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDescription.ForeColor = System.Drawing.Color.LightGray;
            this.lblDescription.Location = new System.Drawing.Point(45, 115);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(360, 25);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Modern Oktatási Pénzügykezelő Program";
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(45, 65);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(163, 45);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "PÉNZTÁR";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(35)))), ((int)(((byte)(58)))));
            this.lblWelcome.Location = new System.Drawing.Point(512, 65);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 45);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Üdvözöljük!";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(515, 110);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(173, 17);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Jelentkezz be a folytatáshoz.";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(515, 180);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(56, 13);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "E-mail cím";
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtUsername.Location = new System.Drawing.Point(518, 202);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(200, 27);
            this.txtUsername.TabIndex = 4;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(515, 265);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(36, 13);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Jelszó";
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtPassword.Location = new System.Drawing.Point(518, 281);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(200, 27);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BorderRadius = 10;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(110)))), ((int)(((byte)(230)))));
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(518, 374);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(200, 30);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Bejelentkezés";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click_1);
            // 
            // lnkRegisztracio
            // 
            this.lnkRegisztracio.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkRegisztracio.AutoSize = true;
            this.lnkRegisztracio.BackColor = System.Drawing.Color.Transparent;
            this.lnkRegisztracio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lnkRegisztracio.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkRegisztracio.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkRegisztracio.Location = new System.Drawing.Point(470, 417);
            this.lnkRegisztracio.Name = "lnkRegisztracio";
            this.lnkRegisztracio.Size = new System.Drawing.Size(104, 15);
            this.lnkRegisztracio.TabIndex = 7;
            this.lnkRegisztracio.TabStop = true;
            this.lnkRegisztracio.Text = "Iskola regisztrálása";
            this.lnkRegisztracio.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkRegisztracio.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegisztracio_LinkClicked);
            // 
            // lnkMeghivo
            // 
            this.lnkMeghivo.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkMeghivo.AutoSize = true;
            this.lnkMeghivo.BackColor = System.Drawing.Color.Transparent;
            this.lnkMeghivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lnkMeghivo.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkMeghivo.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkMeghivo.Location = new System.Drawing.Point(650, 417);
            this.lnkMeghivo.Name = "lnkMeghivo";
            this.lnkMeghivo.Size = new System.Drawing.Size(114, 15);
            this.lnkMeghivo.TabIndex = 8;
            this.lnkMeghivo.TabStop = true;
            this.lnkMeghivo.Text = "Van meghívókódom";
            this.lnkMeghivo.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkMeghivo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkMeghivo_LinkClicked);
            // 
            // lnkJelszo
            // 
            this.lnkJelszo.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(94)))), ((int)(((byte)(200)))));
            this.lnkJelszo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkJelszo.AutoSize = true;
            this.lnkJelszo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lnkJelszo.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkJelszo.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkJelszo.Location = new System.Drawing.Point(625, 311);
            this.lnkJelszo.Name = "lnkJelszo";
            this.lnkJelszo.Size = new System.Drawing.Size(93, 15);
            this.lnkJelszo.TabIndex = 9;
            this.lnkJelszo.TabStop = true;
            this.lnkJelszo.Text = "Elfelejtett jelszó?";
            this.lnkJelszo.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lnkJelszo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkJelszo_LinkClicked);
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lnkJelszo);
            this.Controls.Add(this.lnkMeghivo);
            this.Controls.Add(this.lnkRegisztracio);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oktatási Pénzügykezelő";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblInstitution;
        private DesktopApp.Vezerlok.KerekComboBox cmbInstitution;
        private DesktopApp.Vezerlok.KerekGomb btnLogin;
        private DesktopApp.Vezerlok.KerekTextBox cmbsearch;
        private System.Windows.Forms.LinkLabel lnkRegisztracio;
        private System.Windows.Forms.LinkLabel lnkMeghivo;
        private System.Windows.Forms.LinkLabel lnkJelszo;
    }
}