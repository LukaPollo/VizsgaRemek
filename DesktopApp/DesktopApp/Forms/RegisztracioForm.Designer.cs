namespace DesktopApp.Forms
{
    partial class RegisztracioForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisztracioForm));
            this.lblRegCim = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOm = new DesktopApp.Vezerlok.KerekTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRovidNev = new DesktopApp.Vezerlok.KerekTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtIskolaNev = new DesktopApp.Vezerlok.KerekTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCim = new DesktopApp.Vezerlok.KerekTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtHivatalosEmail = new DesktopApp.Vezerlok.KerekTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtKapcsNev = new DesktopApp.Vezerlok.KerekTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBeosztas = new DesktopApp.Vezerlok.KerekTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtKapcsEmail = new DesktopApp.Vezerlok.KerekTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTelefon = new DesktopApp.Vezerlok.KerekTextBox();
            this.chkFeltetelek = new DesktopApp.Vezerlok.KerekCheckBox();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnKuldes = new DesktopApp.Vezerlok.KerekGomb();
            this.lblRegAlcim = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblRegCim
            // 
            this.lblRegCim.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblRegCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblRegCim.Location = new System.Drawing.Point(24, 20);
            this.lblRegCim.Name = "lblRegCim";
            this.lblRegCim.Size = new System.Drawing.Size(476, 36);
            this.lblRegCim.TabIndex = 0;
            this.lblRegCim.Text = "\tIskola regisztrálása";
            this.lblRegCim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(24, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Az iskola adatai";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(24, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "OM-azonosító";
            // 
            // txtOm
            // 
            this.txtOm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtOm.BorderRadius = 8;
            this.txtOm.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOm.DefaultText = "";
            this.txtOm.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtOm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtOm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtOm.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtOm.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtOm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtOm.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtOm.Location = new System.Drawing.Point(24, 138);
            this.txtOm.Name = "txtOm";
            this.txtOm.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtOm.PlaceholderText = "pl. 203058";
            this.txtOm.SelectedText = "";
            this.txtOm.Size = new System.Drawing.Size(232, 41);
            this.txtOm.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label3.Location = new System.Drawing.Point(268, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Rövid név";
            // 
            // txtRovidNev
            // 
            this.txtRovidNev.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtRovidNev.BorderRadius = 8;
            this.txtRovidNev.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRovidNev.DefaultText = "";
            this.txtRovidNev.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtRovidNev.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtRovidNev.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRovidNev.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtRovidNev.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtRovidNev.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtRovidNev.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtRovidNev.Location = new System.Drawing.Point(268, 138);
            this.txtRovidNev.Name = "txtRovidNev";
            this.txtRovidNev.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtRovidNev.PlaceholderText = "pl. BGSZC LKT";
            this.txtRovidNev.SelectedText = "";
            this.txtRovidNev.Size = new System.Drawing.Size(232, 41);
            this.txtRovidNev.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label4.Location = new System.Drawing.Point(24, 184);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Az iskola teljes neve";
            // 
            // txtIskolaNev
            // 
            this.txtIskolaNev.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtIskolaNev.BorderRadius = 8;
            this.txtIskolaNev.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIskolaNev.DefaultText = "";
            this.txtIskolaNev.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtIskolaNev.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtIskolaNev.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtIskolaNev.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtIskolaNev.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtIskolaNev.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtIskolaNev.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtIskolaNev.Location = new System.Drawing.Point(24, 202);
            this.txtIskolaNev.Name = "txtIskolaNev";
            this.txtIskolaNev.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtIskolaNev.PlaceholderText = "pl. Budapesti Műszaki Technikum";
            this.txtIskolaNev.SelectedText = "";
            this.txtIskolaNev.Size = new System.Drawing.Size(476, 41);
            this.txtIskolaNev.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label5.Location = new System.Drawing.Point(24, 248);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 15);
            this.label5.TabIndex = 8;
            this.label5.Text = "Cím";
            // 
            // txtCim
            // 
            this.txtCim.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtCim.BorderRadius = 8;
            this.txtCim.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCim.DefaultText = "";
            this.txtCim.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCim.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCim.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCim.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCim.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtCim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtCim.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCim.Location = new System.Drawing.Point(24, 266);
            this.txtCim.Name = "txtCim";
            this.txtCim.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtCim.PlaceholderText = "pl. 1139 Budapest, Fő utca 1.";
            this.txtCim.SelectedText = "";
            this.txtCim.Size = new System.Drawing.Size(476, 41);
            this.txtCim.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label6.Location = new System.Drawing.Point(24, 312);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 15);
            this.label6.TabIndex = 10;
            this.label6.Text = "Hivatalos e-mail cím";
            // 
            // txtHivatalosEmail
            // 
            this.txtHivatalosEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtHivatalosEmail.BorderRadius = 8;
            this.txtHivatalosEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHivatalosEmail.DefaultText = "";
            this.txtHivatalosEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtHivatalosEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtHivatalosEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHivatalosEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtHivatalosEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtHivatalosEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtHivatalosEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtHivatalosEmail.Location = new System.Drawing.Point(24, 330);
            this.txtHivatalosEmail.Name = "txtHivatalosEmail";
            this.txtHivatalosEmail.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtHivatalosEmail.PlaceholderText = "pl. titkarsag@iskola.hu";
            this.txtHivatalosEmail.SelectedText = "";
            this.txtHivatalosEmail.Size = new System.Drawing.Size(476, 41);
            this.txtHivatalosEmail.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label7.Location = new System.Drawing.Point(24, 384);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 17);
            this.label7.TabIndex = 12;
            this.label7.Text = "Kapcsolattartó";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label8.Location = new System.Drawing.Point(24, 414);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(28, 15);
            this.label8.TabIndex = 13;
            this.label8.Text = "Név";
            // 
            // txtKapcsNev
            // 
            this.txtKapcsNev.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtKapcsNev.BorderRadius = 8;
            this.txtKapcsNev.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKapcsNev.DefaultText = "";
            this.txtKapcsNev.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtKapcsNev.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtKapcsNev.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKapcsNev.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKapcsNev.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtKapcsNev.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtKapcsNev.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtKapcsNev.Location = new System.Drawing.Point(24, 432);
            this.txtKapcsNev.Name = "txtKapcsNev";
            this.txtKapcsNev.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtKapcsNev.PlaceholderText = "pl. Kovács Éva";
            this.txtKapcsNev.SelectedText = "";
            this.txtKapcsNev.Size = new System.Drawing.Size(232, 41);
            this.txtKapcsNev.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label9.Location = new System.Drawing.Point(268, 414);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 15);
            this.label9.TabIndex = 15;
            this.label9.Text = "Beosztás";
            // 
            // txtBeosztas
            // 
            this.txtBeosztas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtBeosztas.BorderRadius = 8;
            this.txtBeosztas.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBeosztas.DefaultText = "";
            this.txtBeosztas.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBeosztas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBeosztas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBeosztas.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBeosztas.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtBeosztas.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtBeosztas.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtBeosztas.Location = new System.Drawing.Point(268, 432);
            this.txtBeosztas.Name = "txtBeosztas";
            this.txtBeosztas.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtBeosztas.PlaceholderText = "pl. gazdasági vezető";
            this.txtBeosztas.SelectedText = "";
            this.txtBeosztas.Size = new System.Drawing.Size(232, 41);
            this.txtBeosztas.TabIndex = 16;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label10.Location = new System.Drawing.Point(24, 478);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(41, 15);
            this.label10.TabIndex = 17;
            this.label10.Text = "E-mail";
            // 
            // txtKapcsEmail
            // 
            this.txtKapcsEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtKapcsEmail.BorderRadius = 8;
            this.txtKapcsEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKapcsEmail.DefaultText = "";
            this.txtKapcsEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtKapcsEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtKapcsEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKapcsEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKapcsEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtKapcsEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtKapcsEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtKapcsEmail.Location = new System.Drawing.Point(24, 496);
            this.txtKapcsEmail.Name = "txtKapcsEmail";
            this.txtKapcsEmail.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtKapcsEmail.PlaceholderText = "pl. kovacs.eva@iskola.hu";
            this.txtKapcsEmail.SelectedText = "";
            this.txtKapcsEmail.Size = new System.Drawing.Size(232, 41);
            this.txtKapcsEmail.TabIndex = 18;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label11.Location = new System.Drawing.Point(268, 478);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(134, 15);
            this.label11.TabIndex = 19;
            this.label11.Text = "Telefon ( nem kötelező )";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtTelefon.BorderRadius = 8;
            this.txtTelefon.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTelefon.DefaultText = "";
            this.txtTelefon.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTelefon.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTelefon.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelefon.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTelefon.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtTelefon.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTelefon.Location = new System.Drawing.Point(268, 496);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtTelefon.PlaceholderText = "pl. +36 30 123 4567";
            this.txtTelefon.SelectedText = "";
            this.txtTelefon.Size = new System.Drawing.Size(232, 41);
            this.txtTelefon.TabIndex = 20;
            // 
            // chkFeltetelek
            // 
            this.chkFeltetelek.AutoSize = true;
            this.chkFeltetelek.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkFeltetelek.CheckedState.BorderRadius = 3;
            this.chkFeltetelek.CheckedState.BorderThickness = 0;
            this.chkFeltetelek.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkFeltetelek.Location = new System.Drawing.Point(24, 548);
            this.chkFeltetelek.Name = "chkFeltetelek";
            this.chkFeltetelek.Size = new System.Drawing.Size(223, 19);
            this.chkFeltetelek.TabIndex = 21;
            this.chkFeltetelek.Text = "Elfogadom a felhasználási feltételeket";
            this.chkFeltetelek.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.chkFeltetelek.UncheckedState.BorderRadius = 3;
            this.chkFeltetelek.UncheckedState.BorderThickness = 1;
            this.chkFeltetelek.UncheckedState.FillColor = System.Drawing.Color.White;
            // 
            // lblHiba
            // 
            this.lblHiba.AutoSize = true;
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 578);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(0, 15);
            this.lblHiba.TabIndex = 22;
            // 
            // btnKuldes
            // 
            this.btnKuldes.BorderRadius = 8;
            this.btnKuldes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnKuldes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnKuldes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnKuldes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnKuldes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnKuldes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnKuldes.ForeColor = System.Drawing.Color.White;
            this.btnKuldes.Location = new System.Drawing.Point(24, 604);
            this.btnKuldes.Name = "btnKuldes";
            this.btnKuldes.Size = new System.Drawing.Size(476, 44);
            this.btnKuldes.TabIndex = 23;
            this.btnKuldes.Text = "Jelentkezés elküldése";
            this.btnKuldes.Click += new System.EventHandler(this.btnKuldes_Click);
            // 
            // lblRegAlcim
            // 
            this.lblRegAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblRegAlcim.Location = new System.Drawing.Point(24, 56);
            this.lblRegAlcim.Name = "lblRegAlcim";
            this.lblRegAlcim.Size = new System.Drawing.Size(476, 20);
            this.lblRegAlcim.TabIndex = 24;
            this.lblRegAlcim.Text = "Az adatokat ellenőrzés után hagyjuk jóvá";
            this.lblRegAlcim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RegisztracioForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(524, 680);
            this.Controls.Add(this.lblRegAlcim);
            this.Controls.Add(this.btnKuldes);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.chkFeltetelek);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtKapcsEmail);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtBeosztas);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtKapcsNev);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtHivatalosEmail);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCim);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtIskolaNev);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtRovidNev);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblRegCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisztracioForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "\tIskola regisztrálása";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRegCim;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DesktopApp.Vezerlok.KerekTextBox txtOm;
        private System.Windows.Forms.Label label3;
        private DesktopApp.Vezerlok.KerekTextBox txtRovidNev;
        private System.Windows.Forms.Label label4;
        private DesktopApp.Vezerlok.KerekTextBox txtIskolaNev;
        private System.Windows.Forms.Label label5;
        private DesktopApp.Vezerlok.KerekTextBox txtCim;
        private System.Windows.Forms.Label label6;
        private DesktopApp.Vezerlok.KerekTextBox txtHivatalosEmail;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private DesktopApp.Vezerlok.KerekTextBox txtKapcsNev;
        private System.Windows.Forms.Label label9;
        private DesktopApp.Vezerlok.KerekTextBox txtBeosztas;
        private System.Windows.Forms.Label label10;
        private DesktopApp.Vezerlok.KerekTextBox txtKapcsEmail;
        private System.Windows.Forms.Label label11;
        private DesktopApp.Vezerlok.KerekTextBox txtTelefon;
        private DesktopApp.Vezerlok.KerekCheckBox chkFeltetelek;
        private System.Windows.Forms.Label lblHiba;
        private DesktopApp.Vezerlok.KerekGomb btnKuldes;
        private System.Windows.Forms.Label lblRegAlcim;
    }
}