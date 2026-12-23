namespace DesktopApp.Forms
{
    partial class NapiZarasForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCim = new System.Windows.Forms.Label();
            this.lblAlcim = new System.Windows.Forms.Label();
            this.dtpNap = new System.Windows.Forms.DateTimePicker();
            this.lblUres = new System.Windows.Forms.Label();
            this.dgvBizonylatok = new System.Windows.Forms.DataGridView();
            this.colNSzam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNIdo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNDiak = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNForras = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNKeszpenz = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNUtalas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOsszesitoCim = new System.Windows.Forms.Label();
            this.lblNevek = new System.Windows.Forms.Label();
            this.lblErtekek = new System.Windows.Forms.Label();
            this.lblKeszpenzCim = new System.Windows.Forms.Label();
            this.lblKeszpenz = new System.Windows.Forms.Label();
            this.lblDarab = new System.Windows.Forms.Label();
            this.lblZarasCim = new System.Windows.Forms.Label();
            this.lblVartCim = new System.Windows.Forms.Label();
            this.lblVart = new System.Windows.Forms.Label();
            this.lblSzamoltCim = new System.Windows.Forms.Label();
            this.txtSzamolt = new System.Windows.Forms.TextBox();
            this.lblElteres = new System.Windows.Forms.Label();
            this.lblMegjegyzesCim = new System.Windows.Forms.Label();
            this.txtMegjegyzes = new System.Windows.Forms.TextBox();
            this.btnLezaras = new System.Windows.Forms.Button();
            this.lblZarasAllapot = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBizonylatok)).BeginInit();
            this.SuspendLayout();
            //
            // lblCim
            //
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(22, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(226, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Napi forgalom és zárás";
            //
            // lblAlcim
            //
            this.lblAlcim.AutoSize = true;
            this.lblAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAlcim.Location = new System.Drawing.Point(24, 52);
            this.lblAlcim.Name = "lblAlcim";
            this.lblAlcim.Size = new System.Drawing.Size(300, 15);
            this.lblAlcim.TabIndex = 1;
            this.lblAlcim.Text = "A nap bizonylatai, a kassza összevetése és lezárása.";
            //
            // dtpNap
            //
            this.dtpNap.CustomFormat = "yyyy. MM. dd.";
            this.dtpNap.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpNap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNap.Location = new System.Drawing.Point(836, 24);
            this.dtpNap.Name = "dtpNap";
            this.dtpNap.Size = new System.Drawing.Size(140, 25);
            this.dtpNap.TabIndex = 2;
            this.dtpNap.ValueChanged += new System.EventHandler(this.dtpNap_ValueChanged);
            //
            // lblUres
            //
            this.lblUres.BackColor = System.Drawing.Color.White;
            this.lblUres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUres.Location = new System.Drawing.Point(30, 140);
            this.lblUres.Name = "lblUres";
            this.lblUres.Size = new System.Drawing.Size(568, 40);
            this.lblUres.TabIndex = 4;
            this.lblUres.Text = "Ezen a napon nem készült bizonylat.";
            this.lblUres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUres.Visible = false;
            //
            // dgvBizonylatok
            //
            this.dgvBizonylatok.AllowUserToAddRows = false;
            this.dgvBizonylatok.AllowUserToDeleteRows = false;
            this.dgvBizonylatok.AllowUserToResizeRows = false;
            this.dgvBizonylatok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBizonylatok.BackgroundColor = System.Drawing.Color.White;
            this.dgvBizonylatok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvBizonylatok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBizonylatok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.dgvBizonylatok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBizonylatok.ColumnHeadersHeight = 36;
            this.dgvBizonylatok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBizonylatok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNSzam,
            this.colNIdo,
            this.colNDiak,
            this.colNForras,
            this.colNKeszpenz,
            this.colNUtalas});
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.dgvBizonylatok.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBizonylatok.EnableHeadersVisualStyles = false;
            this.dgvBizonylatok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvBizonylatok.Location = new System.Drawing.Point(24, 90);
            this.dgvBizonylatok.MultiSelect = false;
            this.dgvBizonylatok.Name = "dgvBizonylatok";
            this.dgvBizonylatok.ReadOnly = true;
            this.dgvBizonylatok.RowHeadersVisible = false;
            this.dgvBizonylatok.RowTemplate.Height = 32;
            this.dgvBizonylatok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBizonylatok.Size = new System.Drawing.Size(580, 526);
            this.dgvBizonylatok.TabIndex = 3;
            this.dgvBizonylatok.TabStop = false;
            //
            // colNSzam
            //
            this.colNSzam.FillWeight = 95F;
            this.colNSzam.HeaderText = "Szám";
            this.colNSzam.Name = "colNSzam";
            this.colNSzam.ReadOnly = true;
            //
            // colNIdo
            //
            this.colNIdo.FillWeight = 45F;
            this.colNIdo.HeaderText = "Idő";
            this.colNIdo.Name = "colNIdo";
            this.colNIdo.ReadOnly = true;
            //
            // colNDiak
            //
            this.colNDiak.FillWeight = 130F;
            this.colNDiak.HeaderText = "Diák";
            this.colNDiak.Name = "colNDiak";
            this.colNDiak.ReadOnly = true;
            //
            // colNForras
            //
            this.colNForras.FillWeight = 80F;
            this.colNForras.HeaderText = "Forrás";
            this.colNForras.Name = "colNForras";
            this.colNForras.ReadOnly = true;
            //
            // colNKeszpenz
            //
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNKeszpenz.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNKeszpenz.FillWeight = 75F;
            this.colNKeszpenz.HeaderText = "Készpénz";
            this.colNKeszpenz.Name = "colNKeszpenz";
            this.colNKeszpenz.ReadOnly = true;
            //
            // colNUtalas
            //
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNUtalas.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNUtalas.FillWeight = 75F;
            this.colNUtalas.HeaderText = "Utalás";
            this.colNUtalas.Name = "colNUtalas";
            this.colNUtalas.ReadOnly = true;
            //
            // lblOsszesitoCim
            //
            this.lblOsszesitoCim.AutoSize = true;
            this.lblOsszesitoCim.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblOsszesitoCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblOsszesitoCim.Location = new System.Drawing.Point(626, 88);
            this.lblOsszesitoCim.Name = "lblOsszesitoCim";
            this.lblOsszesitoCim.Size = new System.Drawing.Size(82, 20);
            this.lblOsszesitoCim.TabIndex = 5;
            this.lblOsszesitoCim.Text = "Összesítő";
            //
            // lblNevek
            //
            this.lblNevek.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblNevek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNevek.Location = new System.Drawing.Point(628, 118);
            this.lblNevek.Name = "lblNevek";
            this.lblNevek.Size = new System.Drawing.Size(200, 60);
            this.lblNevek.TabIndex = 6;
            this.lblNevek.Text = "Pénztár – készpénz\r\nPénztár – utalás\r\nOfői leadásból – készpénz";
            //
            // lblErtekek
            //
            this.lblErtekek.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblErtekek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblErtekek.Location = new System.Drawing.Point(826, 118);
            this.lblErtekek.Name = "lblErtekek";
            this.lblErtekek.Size = new System.Drawing.Size(150, 60);
            this.lblErtekek.TabIndex = 7;
            this.lblErtekek.Text = "0 Ft\r\n0 Ft\r\n0 Ft";
            this.lblErtekek.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblKeszpenzCim
            //
            this.lblKeszpenzCim.AutoSize = true;
            this.lblKeszpenzCim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblKeszpenzCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblKeszpenzCim.Location = new System.Drawing.Point(628, 186);
            this.lblKeszpenzCim.Name = "lblKeszpenzCim";
            this.lblKeszpenzCim.Size = new System.Drawing.Size(115, 17);
            this.lblKeszpenzCim.TabIndex = 8;
            this.lblKeszpenzCim.Text = "Összes készpénz";
            //
            // lblKeszpenz
            //
            this.lblKeszpenz.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblKeszpenz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblKeszpenz.Location = new System.Drawing.Point(826, 186);
            this.lblKeszpenz.Name = "lblKeszpenz";
            this.lblKeszpenz.Size = new System.Drawing.Size(150, 18);
            this.lblKeszpenz.TabIndex = 9;
            this.lblKeszpenz.Text = "0 Ft";
            this.lblKeszpenz.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // lblDarab
            //
            this.lblDarab.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDarab.Location = new System.Drawing.Point(628, 212);
            this.lblDarab.Name = "lblDarab";
            this.lblDarab.Size = new System.Drawing.Size(348, 18);
            this.lblDarab.TabIndex = 10;
            this.lblDarab.Text = "0 bizonylat";
            //
            // lblZarasCim
            //
            this.lblZarasCim.AutoSize = true;
            this.lblZarasCim.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblZarasCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblZarasCim.Location = new System.Drawing.Point(626, 252);
            this.lblZarasCim.Name = "lblZarasCim";
            this.lblZarasCim.Size = new System.Drawing.Size(52, 20);
            this.lblZarasCim.TabIndex = 11;
            this.lblZarasCim.Text = "Zárás";
            //
            // lblVartCim
            //
            this.lblVartCim.AutoSize = true;
            this.lblVartCim.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblVartCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblVartCim.Location = new System.Drawing.Point(628, 286);
            this.lblVartCim.Name = "lblVartCim";
            this.lblVartCim.Size = new System.Drawing.Size(169, 17);
            this.lblVartCim.TabIndex = 12;
            this.lblVartCim.Text = "Várt készpénz a kasszában";
            //
            // lblVart
            //
            this.lblVart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblVart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblVart.Location = new System.Drawing.Point(806, 281);
            this.lblVart.Name = "lblVart";
            this.lblVart.Size = new System.Drawing.Size(170, 26);
            this.lblVart.TabIndex = 13;
            this.lblVart.Text = "0 Ft";
            this.lblVart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblSzamoltCim
            //
            this.lblSzamoltCim.AutoSize = true;
            this.lblSzamoltCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSzamoltCim.Location = new System.Drawing.Point(626, 322);
            this.lblSzamoltCim.Name = "lblSzamoltCim";
            this.lblSzamoltCim.Size = new System.Drawing.Size(149, 15);
            this.lblSzamoltCim.TabIndex = 14;
            this.lblSzamoltCim.Text = "Megszámolt készpénz (Ft)";
            //
            // txtSzamolt
            //
            this.txtSzamolt.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtSzamolt.Location = new System.Drawing.Point(628, 342);
            this.txtSzamolt.Name = "txtSzamolt";
            this.txtSzamolt.Size = new System.Drawing.Size(348, 27);
            this.txtSzamolt.TabIndex = 15;
            this.txtSzamolt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSzamolt.TextChanged += new System.EventHandler(this.txtSzamolt_TextChanged);
            //
            // lblElteres
            //
            this.lblElteres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblElteres.Location = new System.Drawing.Point(626, 386);
            this.lblElteres.Name = "lblElteres";
            this.lblElteres.Size = new System.Drawing.Size(350, 34);
            this.lblElteres.TabIndex = 16;
            this.lblElteres.Text = "Számold meg a kasszát, és írd be az összeget.";
            //
            // lblMegjegyzesCim
            //
            this.lblMegjegyzesCim.AutoSize = true;
            this.lblMegjegyzesCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMegjegyzesCim.Location = new System.Drawing.Point(626, 424);
            this.lblMegjegyzesCim.Name = "lblMegjegyzesCim";
            this.lblMegjegyzesCim.Size = new System.Drawing.Size(220, 15);
            this.lblMegjegyzesCim.TabIndex = 17;
            this.lblMegjegyzesCim.Text = "Megjegyzés (eltérésnél kötelező)";
            //
            // txtMegjegyzes
            //
            this.txtMegjegyzes.Location = new System.Drawing.Point(628, 444);
            this.txtMegjegyzes.MaxLength = 255;
            this.txtMegjegyzes.Name = "txtMegjegyzes";
            this.txtMegjegyzes.Size = new System.Drawing.Size(348, 23);
            this.txtMegjegyzes.TabIndex = 18;
            //
            // btnLezaras
            //
            this.btnLezaras.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnLezaras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLezaras.FlatAppearance.BorderSize = 0;
            this.btnLezaras.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(93)))), ((int)(((byte)(201)))));
            this.btnLezaras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLezaras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnLezaras.ForeColor = System.Drawing.Color.White;
            this.btnLezaras.Location = new System.Drawing.Point(628, 494);
            this.btnLezaras.Name = "btnLezaras";
            this.btnLezaras.Size = new System.Drawing.Size(348, 40);
            this.btnLezaras.TabIndex = 19;
            this.btnLezaras.Text = "Nap lezárása";
            this.btnLezaras.UseVisualStyleBackColor = false;
            this.btnLezaras.Click += new System.EventHandler(this.btnLezaras_Click);
            //
            // lblZarasAllapot
            //
            this.lblZarasAllapot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblZarasAllapot.Location = new System.Drawing.Point(626, 546);
            this.lblZarasAllapot.Name = "lblZarasAllapot";
            this.lblZarasAllapot.Size = new System.Drawing.Size(350, 70);
            this.lblZarasAllapot.TabIndex = 20;
            this.lblZarasAllapot.Text = "Ez a nap még nincs lezárva.";
            //
            // NapiZarasForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.lblUres);
            this.Controls.Add(this.lblZarasAllapot);
            this.Controls.Add(this.btnLezaras);
            this.Controls.Add(this.txtMegjegyzes);
            this.Controls.Add(this.lblMegjegyzesCim);
            this.Controls.Add(this.lblElteres);
            this.Controls.Add(this.txtSzamolt);
            this.Controls.Add(this.lblSzamoltCim);
            this.Controls.Add(this.lblVart);
            this.Controls.Add(this.lblVartCim);
            this.Controls.Add(this.lblZarasCim);
            this.Controls.Add(this.lblDarab);
            this.Controls.Add(this.lblKeszpenz);
            this.Controls.Add(this.lblKeszpenzCim);
            this.Controls.Add(this.lblErtekek);
            this.Controls.Add(this.lblNevek);
            this.Controls.Add(this.lblOsszesitoCim);
            this.Controls.Add(this.dgvBizonylatok);
            this.Controls.Add(this.dtpNap);
            this.Controls.Add(this.lblAlcim);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NapiZarasForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Napi forgalom és zárás";
            this.Load += new System.EventHandler(this.NapiZarasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBizonylatok)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblAlcim;
        private System.Windows.Forms.DateTimePicker dtpNap;
        private System.Windows.Forms.Label lblUres;
        private System.Windows.Forms.DataGridView dgvBizonylatok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNSzam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNIdo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNDiak;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNForras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNKeszpenz;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNUtalas;
        private System.Windows.Forms.Label lblOsszesitoCim;
        private System.Windows.Forms.Label lblNevek;
        private System.Windows.Forms.Label lblErtekek;
        private System.Windows.Forms.Label lblKeszpenzCim;
        private System.Windows.Forms.Label lblKeszpenz;
        private System.Windows.Forms.Label lblDarab;
        private System.Windows.Forms.Label lblZarasCim;
        private System.Windows.Forms.Label lblVartCim;
        private System.Windows.Forms.Label lblVart;
        private System.Windows.Forms.Label lblSzamoltCim;
        private System.Windows.Forms.TextBox txtSzamolt;
        private System.Windows.Forms.Label lblElteres;
        private System.Windows.Forms.Label lblMegjegyzesCim;
        private System.Windows.Forms.TextBox txtMegjegyzes;
        private System.Windows.Forms.Button btnLezaras;
        private System.Windows.Forms.Label lblZarasAllapot;
    }
}
