namespace DesktopApp.Forms
{
    partial class LeadasokForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeadasokForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblAlcim = new System.Windows.Forms.Label();
            this.lblUres = new System.Windows.Forms.Label();
            this.dgvLeadasok = new System.Windows.Forms.DataGridView();
            this.colLOsztaly = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLTanar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLOsszeg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLLeadva = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblReszletCim = new System.Windows.Forms.Label();
            this.lblReszletInfo = new System.Windows.Forms.Label();
            this.dgvBeszedesek = new System.Windows.Forms.DataGridView();
            this.colBDiak = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBKerelem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBOsszeg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblVartCim = new System.Windows.Forms.Label();
            this.lblVart = new System.Windows.Forms.Label();
            this.lblSzamoltCim = new System.Windows.Forms.Label();
            this.txtSzamolt = new System.Windows.Forms.TextBox();
            this.lblElteres = new System.Windows.Forms.Label();
            this.lblIndoklasCim = new System.Windows.Forms.Label();
            this.txtIndoklas = new System.Windows.Forms.TextBox();
            this.btnVisszadob = new System.Windows.Forms.Button();
            this.btnAtvesz = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeadasok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBeszedesek)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(22, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(133, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Ofői leadások";
            // 
            // lblAlcim
            // 
            this.lblAlcim.AutoSize = true;
            this.lblAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAlcim.Location = new System.Drawing.Point(24, 52);
            this.lblAlcim.Name = "lblAlcim";
            this.lblAlcim.Size = new System.Drawing.Size(467, 15);
            this.lblAlcim.TabIndex = 1;
            this.lblAlcim.Text = "Az osztályfőnökök által leadott készpénz. Számold meg, aztán vedd át vagy dobd vi" +
    "ssza.";
            // 
            // lblUres
            // 
            this.lblUres.BackColor = System.Drawing.Color.White;
            this.lblUres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUres.Location = new System.Drawing.Point(30, 140);
            this.lblUres.Name = "lblUres";
            this.lblUres.Size = new System.Drawing.Size(408, 40);
            this.lblUres.TabIndex = 2;
            this.lblUres.Text = "Nincs átvételre váró leadás.";
            this.lblUres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUres.Visible = false;
            // 
            // dgvLeadasok
            // 
            this.dgvLeadasok.AllowUserToAddRows = false;
            this.dgvLeadasok.AllowUserToDeleteRows = false;
            this.dgvLeadasok.AllowUserToResizeRows = false;
            this.dgvLeadasok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLeadasok.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeadasok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLeadasok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.dgvLeadasok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLeadasok.ColumnHeadersHeight = 36;
            this.dgvLeadasok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLeadasok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLOsztaly,
            this.colLTanar,
            this.colLOsszeg,
            this.colLLeadva});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLeadasok.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLeadasok.EnableHeadersVisualStyles = false;
            this.dgvLeadasok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvLeadasok.Location = new System.Drawing.Point(24, 90);
            this.dgvLeadasok.MultiSelect = false;
            this.dgvLeadasok.Name = "dgvLeadasok";
            this.dgvLeadasok.ReadOnly = true;
            this.dgvLeadasok.RowHeadersVisible = false;
            this.dgvLeadasok.RowTemplate.Height = 36;
            this.dgvLeadasok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLeadasok.Size = new System.Drawing.Size(420, 498);
            this.dgvLeadasok.TabIndex = 3;
            this.dgvLeadasok.SelectionChanged += new System.EventHandler(this.dgvLeadasok_SelectionChanged);
            // 
            // colLOsztaly
            // 
            this.colLOsztaly.FillWeight = 60F;
            this.colLOsztaly.HeaderText = "Osztály";
            this.colLOsztaly.Name = "colLOsztaly";
            this.colLOsztaly.ReadOnly = true;
            // 
            // colLTanar
            // 
            this.colLTanar.FillWeight = 130F;
            this.colLTanar.HeaderText = "Ofő";
            this.colLTanar.Name = "colLTanar";
            this.colLTanar.ReadOnly = true;
            // 
            // colLOsszeg
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colLOsszeg.DefaultCellStyle = dataGridViewCellStyle2;
            this.colLOsszeg.FillWeight = 80F;
            this.colLOsszeg.HeaderText = "Összeg";
            this.colLOsszeg.Name = "colLOsszeg";
            this.colLOsszeg.ReadOnly = true;
            // 
            // colLLeadva
            // 
            this.colLLeadva.FillWeight = 110F;
            this.colLLeadva.HeaderText = "Leadva";
            this.colLLeadva.Name = "colLLeadva";
            this.colLLeadva.ReadOnly = true;
            // 
            // lblReszletCim
            // 
            this.lblReszletCim.AutoSize = true;
            this.lblReszletCim.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblReszletCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblReszletCim.Location = new System.Drawing.Point(466, 90);
            this.lblReszletCim.Name = "lblReszletCim";
            this.lblReszletCim.Size = new System.Drawing.Size(113, 20);
            this.lblReszletCim.TabIndex = 4;
            this.lblReszletCim.Text = "Válassz leadást";
            // 
            // lblReszletInfo
            // 
            this.lblReszletInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReszletInfo.Location = new System.Drawing.Point(468, 114);
            this.lblReszletInfo.Name = "lblReszletInfo";
            this.lblReszletInfo.Size = new System.Drawing.Size(448, 36);
            this.lblReszletInfo.TabIndex = 5;
            this.lblReszletInfo.Text = "A bal oldali listából válaszd ki, melyik leadást számolod.";
            // 
            // dgvBeszedesek
            // 
            this.dgvBeszedesek.AllowUserToAddRows = false;
            this.dgvBeszedesek.AllowUserToDeleteRows = false;
            this.dgvBeszedesek.AllowUserToResizeRows = false;
            this.dgvBeszedesek.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBeszedesek.BackgroundColor = System.Drawing.Color.White;
            this.dgvBeszedesek.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBeszedesek.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBeszedesek.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBeszedesek.ColumnHeadersHeight = 32;
            this.dgvBeszedesek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBeszedesek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBDiak,
            this.colBKerelem,
            this.colBOsszeg});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBeszedesek.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvBeszedesek.EnableHeadersVisualStyles = false;
            this.dgvBeszedesek.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvBeszedesek.Location = new System.Drawing.Point(468, 156);
            this.dgvBeszedesek.Name = "dgvBeszedesek";
            this.dgvBeszedesek.ReadOnly = true;
            this.dgvBeszedesek.RowHeadersVisible = false;
            this.dgvBeszedesek.RowTemplate.Height = 30;
            this.dgvBeszedesek.Size = new System.Drawing.Size(448, 196);
            this.dgvBeszedesek.TabIndex = 6;
            this.dgvBeszedesek.TabStop = false;
            // 
            // colBDiak
            // 
            this.colBDiak.FillWeight = 120F;
            this.colBDiak.HeaderText = "Diák";
            this.colBDiak.Name = "colBDiak";
            this.colBDiak.ReadOnly = true;
            // 
            // colBKerelem
            // 
            this.colBKerelem.FillWeight = 130F;
            this.colBKerelem.HeaderText = "Kérelem";
            this.colBKerelem.Name = "colBKerelem";
            this.colBKerelem.ReadOnly = true;
            // 
            // colBOsszeg
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colBOsszeg.DefaultCellStyle = dataGridViewCellStyle4;
            this.colBOsszeg.FillWeight = 70F;
            this.colBOsszeg.HeaderText = "Összeg";
            this.colBOsszeg.Name = "colBOsszeg";
            this.colBOsszeg.ReadOnly = true;
            // 
            // lblVartCim
            // 
            this.lblVartCim.AutoSize = true;
            this.lblVartCim.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblVartCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblVartCim.Location = new System.Drawing.Point(466, 370);
            this.lblVartCim.Name = "lblVartCim";
            this.lblVartCim.Size = new System.Drawing.Size(76, 17);
            this.lblVartCim.TabIndex = 7;
            this.lblVartCim.Text = "Várt összeg";
            // 
            // lblVart
            // 
            this.lblVart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblVart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblVart.Location = new System.Drawing.Point(666, 365);
            this.lblVart.Name = "lblVart";
            this.lblVart.Size = new System.Drawing.Size(250, 26);
            this.lblVart.TabIndex = 8;
            this.lblVart.Text = "0 Ft";
            this.lblVart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSzamoltCim
            // 
            this.lblSzamoltCim.AutoSize = true;
            this.lblSzamoltCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSzamoltCim.Location = new System.Drawing.Point(466, 402);
            this.lblSzamoltCim.Name = "lblSzamoltCim";
            this.lblSzamoltCim.Size = new System.Drawing.Size(131, 15);
            this.lblSzamoltCim.TabIndex = 9;
            this.lblSzamoltCim.Text = "Megszámolt összeg (Ft)";
            // 
            // txtSzamolt
            // 
            this.txtSzamolt.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtSzamolt.Location = new System.Drawing.Point(468, 422);
            this.txtSzamolt.Name = "txtSzamolt";
            this.txtSzamolt.Size = new System.Drawing.Size(448, 27);
            this.txtSzamolt.TabIndex = 10;
            this.txtSzamolt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSzamolt.TextChanged += new System.EventHandler(this.txtSzamolt_TextChanged);
            // 
            // lblElteres
            // 
            this.lblElteres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblElteres.Location = new System.Drawing.Point(466, 462);
            this.lblElteres.Name = "lblElteres";
            this.lblElteres.Size = new System.Drawing.Size(450, 18);
            this.lblElteres.TabIndex = 11;
            this.lblElteres.Text = "Írd be, mennyit számoltál.";
            // 
            // lblIndoklasCim
            // 
            this.lblIndoklasCim.AutoSize = true;
            this.lblIndoklasCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIndoklasCim.Location = new System.Drawing.Point(466, 488);
            this.lblIndoklasCim.Name = "lblIndoklasCim";
            this.lblIndoklasCim.Size = new System.Drawing.Size(202, 15);
            this.lblIndoklasCim.TabIndex = 12;
            this.lblIndoklasCim.Text = "Eltérés vagy visszadobás oka (ha van)";
            // 
            // txtIndoklas
            // 
            this.txtIndoklas.Location = new System.Drawing.Point(468, 508);
            this.txtIndoklas.MaxLength = 255;
            this.txtIndoklas.Name = "txtIndoklas";
            this.txtIndoklas.Size = new System.Drawing.Size(448, 23);
            this.txtIndoklas.TabIndex = 13;
            // 
            // btnVisszadob
            // 
            this.btnVisszadob.BackColor = System.Drawing.Color.White;
            this.btnVisszadob.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVisszadob.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnVisszadob.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnVisszadob.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisszadob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnVisszadob.Location = new System.Drawing.Point(468, 552);
            this.btnVisszadob.Name = "btnVisszadob";
            this.btnVisszadob.Size = new System.Drawing.Size(140, 36);
            this.btnVisszadob.TabIndex = 15;
            this.btnVisszadob.Text = "Visszadobás";
            this.btnVisszadob.UseVisualStyleBackColor = false;
            this.btnVisszadob.Click += new System.EventHandler(this.btnVisszadob_Click);
            // 
            // btnAtvesz
            // 
            this.btnAtvesz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnAtvesz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtvesz.FlatAppearance.BorderSize = 0;
            this.btnAtvesz.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(93)))), ((int)(((byte)(201)))));
            this.btnAtvesz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtvesz.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnAtvesz.ForeColor = System.Drawing.Color.White;
            this.btnAtvesz.Location = new System.Drawing.Point(736, 552);
            this.btnAtvesz.Name = "btnAtvesz";
            this.btnAtvesz.Size = new System.Drawing.Size(180, 36);
            this.btnAtvesz.TabIndex = 14;
            this.btnAtvesz.Text = "Átvétel";
            this.btnAtvesz.UseVisualStyleBackColor = false;
            this.btnAtvesz.Click += new System.EventHandler(this.btnAtvesz_Click);
            // 
            // LeadasokForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(940, 612);
            this.Controls.Add(this.lblUres);
            this.Controls.Add(this.btnAtvesz);
            this.Controls.Add(this.btnVisszadob);
            this.Controls.Add(this.txtIndoklas);
            this.Controls.Add(this.lblIndoklasCim);
            this.Controls.Add(this.lblElteres);
            this.Controls.Add(this.txtSzamolt);
            this.Controls.Add(this.lblSzamoltCim);
            this.Controls.Add(this.lblVart);
            this.Controls.Add(this.lblVartCim);
            this.Controls.Add(this.dgvBeszedesek);
            this.Controls.Add(this.lblReszletInfo);
            this.Controls.Add(this.lblReszletCim);
            this.Controls.Add(this.dgvLeadasok);
            this.Controls.Add(this.lblAlcim);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LeadasokForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ofői leadások";
            this.Load += new System.EventHandler(this.LeadasokForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeadasok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBeszedesek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblAlcim;
        private System.Windows.Forms.Label lblUres;
        private System.Windows.Forms.DataGridView dgvLeadasok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLOsztaly;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLTanar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLOsszeg;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLLeadva;
        private System.Windows.Forms.Label lblReszletCim;
        private System.Windows.Forms.Label lblReszletInfo;
        private System.Windows.Forms.DataGridView dgvBeszedesek;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBDiak;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBKerelem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBOsszeg;
        private System.Windows.Forms.Label lblVartCim;
        private System.Windows.Forms.Label lblVart;
        private System.Windows.Forms.Label lblSzamoltCim;
        private System.Windows.Forms.TextBox txtSzamolt;
        private System.Windows.Forms.Label lblElteres;
        private System.Windows.Forms.Label lblIndoklasCim;
        private System.Windows.Forms.TextBox txtIndoklas;
        private System.Windows.Forms.Button btnVisszadob;
        private System.Windows.Forms.Button btnAtvesz;
    }
}
