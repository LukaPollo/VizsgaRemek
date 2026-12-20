namespace DesktopApp.Forms
{
    partial class KerelemForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KerelemForm));
            System.Windows.Forms.DataGridViewCellStyle dgvTetelekFejlec = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvTetelekCella = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colValasztStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colTargyStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colArStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colMaxDbStilus = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCim = new System.Windows.Forms.Label();
            this.lblTipusCimke = new System.Windows.Forms.Label();
            this.rdoFizetesi = new System.Windows.Forms.RadioButton();
            this.rdoRendelesi = new System.Windows.Forms.RadioButton();
            this.rdoKaucios = new System.Windows.Forms.RadioButton();
            this.lblNevCimke = new System.Windows.Forms.Label();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.lblOsszegCimke = new System.Windows.Forms.Label();
            this.txtOsszeg = new System.Windows.Forms.TextBox();
            this.lblHataridoCimke = new System.Windows.Forms.Label();
            this.dtpHatarido = new System.Windows.Forms.DateTimePicker();
            this.lblCelcsoportCimke = new System.Windows.Forms.Label();
            this.chkMind = new System.Windows.Forms.CheckBox();
            this.clbOsztalyok = new System.Windows.Forms.CheckedListBox();
            this.chkOfoBeszedhet = new System.Windows.Forms.CheckBox();
            this.lblLeirasCimke = new System.Windows.Forms.Label();
            this.txtLeiras = new System.Windows.Forms.TextBox();
            this.lblTetelekCimke = new System.Windows.Forms.Label();
            this.lblTetelekInfo = new System.Windows.Forms.Label();
            this.dgvTetelek = new System.Windows.Forms.DataGridView();
            this.lblNincsTargy = new System.Windows.Forms.Label();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMegse = new System.Windows.Forms.Button();
            this.btnMentes = new System.Windows.Forms.Button();
            this.colValaszt = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colTargy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaxDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTetelek)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Új kérelem";
            // 
            // lblTipusCimke
            // 
            this.lblTipusCimke.AutoSize = true;
            this.lblTipusCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTipusCimke.Location = new System.Drawing.Point(24, 64);
            this.lblTipusCimke.Name = "lblTipusCimke";
            this.lblTipusCimke.TabIndex = 1;
            this.lblTipusCimke.Text = "Kérelem típusa";
            // 
            // rdoFizetesi
            // 
            this.rdoFizetesi.AutoSize = true;
            this.rdoFizetesi.Checked = true;
            this.rdoFizetesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rdoFizetesi.Location = new System.Drawing.Point(24, 84);
            this.rdoFizetesi.Name = "rdoFizetesi";
            this.rdoFizetesi.TabIndex = 2;
            this.rdoFizetesi.Text = "Fizetési";
            this.rdoFizetesi.UseVisualStyleBackColor = true;
            this.rdoFizetesi.CheckedChanged += new System.EventHandler(this.Tipus_CheckedChanged);
            // 
            // rdoRendelesi
            // 
            this.rdoRendelesi.AutoSize = true;
            this.rdoRendelesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rdoRendelesi.Location = new System.Drawing.Point(120, 84);
            this.rdoRendelesi.Name = "rdoRendelesi";
            this.rdoRendelesi.TabIndex = 3;
            this.rdoRendelesi.Text = "Rendelési";
            this.rdoRendelesi.UseVisualStyleBackColor = true;
            this.rdoRendelesi.CheckedChanged += new System.EventHandler(this.Tipus_CheckedChanged);
            // 
            // rdoKaucios
            // 
            this.rdoKaucios.AutoSize = true;
            this.rdoKaucios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rdoKaucios.Location = new System.Drawing.Point(232, 84);
            this.rdoKaucios.Name = "rdoKaucios";
            this.rdoKaucios.TabIndex = 4;
            this.rdoKaucios.Text = "Kauciós";
            this.rdoKaucios.UseVisualStyleBackColor = true;
            this.rdoKaucios.CheckedChanged += new System.EventHandler(this.Tipus_CheckedChanged);
            // 
            // lblNevCimke
            // 
            this.lblNevCimke.AutoSize = true;
            this.lblNevCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNevCimke.Location = new System.Drawing.Point(24, 118);
            this.lblNevCimke.Name = "lblNevCimke";
            this.lblNevCimke.TabIndex = 5;
            this.lblNevCimke.Text = "Kérelem neve";
            // 
            // txtNev
            // 
            this.txtNev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNev.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtNev.Location = new System.Drawing.Point(24, 138);
            this.txtNev.MaxLength = 160;
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(496, 36);
            this.txtNev.TabIndex = 6;
            // 
            // lblOsszegCimke
            // 
            this.lblOsszegCimke.AutoSize = true;
            this.lblOsszegCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblOsszegCimke.Location = new System.Drawing.Point(24, 186);
            this.lblOsszegCimke.Name = "lblOsszegCimke";
            this.lblOsszegCimke.TabIndex = 7;
            this.lblOsszegCimke.Text = "Összeg diákonként (Ft)";
            // 
            // txtOsszeg
            // 
            this.txtOsszeg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOsszeg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOsszeg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtOsszeg.Location = new System.Drawing.Point(24, 206);
            this.txtOsszeg.MaxLength = 7;
            this.txtOsszeg.Name = "txtOsszeg";
            this.txtOsszeg.Size = new System.Drawing.Size(236, 36);
            this.txtOsszeg.TabIndex = 8;
            this.txtOsszeg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOsszeg_KeyPress);
            // 
            // lblHataridoCimke
            // 
            this.lblHataridoCimke.AutoSize = true;
            this.lblHataridoCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblHataridoCimke.Location = new System.Drawing.Point(284, 186);
            this.lblHataridoCimke.Name = "lblHataridoCimke";
            this.lblHataridoCimke.TabIndex = 9;
            this.lblHataridoCimke.Text = "Fizetési határidő";
            // 
            // dtpHatarido
            // 
            this.dtpHatarido.CustomFormat = "yyyy. MM. dd.";
            this.dtpHatarido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHatarido.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHatarido.Location = new System.Drawing.Point(284, 212);
            this.dtpHatarido.Name = "dtpHatarido";
            this.dtpHatarido.Size = new System.Drawing.Size(236, 25);
            this.dtpHatarido.TabIndex = 10;
            // 
            // lblCelcsoportCimke
            // 
            this.lblCelcsoportCimke.AutoSize = true;
            this.lblCelcsoportCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCelcsoportCimke.Location = new System.Drawing.Point(24, 254);
            this.lblCelcsoportCimke.Name = "lblCelcsoportCimke";
            this.lblCelcsoportCimke.TabIndex = 11;
            this.lblCelcsoportCimke.Text = "Kiknek szól";
            // 
            // chkMind
            // 
            this.chkMind.AutoSize = true;
            this.chkMind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkMind.Location = new System.Drawing.Point(24, 276);
            this.chkMind.Name = "chkMind";
            this.chkMind.TabIndex = 12;
            this.chkMind.Text = "Minden osztály";
            this.chkMind.UseVisualStyleBackColor = true;
            this.chkMind.CheckedChanged += new System.EventHandler(this.chkMind_CheckedChanged);
            // 
            // clbOsztalyok
            // 
            this.clbOsztalyok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbOsztalyok.CheckOnClick = true;
            this.clbOsztalyok.ColumnWidth = 118;
            this.clbOsztalyok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.clbOsztalyok.FormattingEnabled = true;
            this.clbOsztalyok.Location = new System.Drawing.Point(24, 302);
            this.clbOsztalyok.MultiColumn = true;
            this.clbOsztalyok.Name = "clbOsztalyok";
            this.clbOsztalyok.Size = new System.Drawing.Size(496, 130);
            this.clbOsztalyok.TabIndex = 13;
            this.clbOsztalyok.SelectedIndexChanged += new System.EventHandler(this.clbOsztalyok_SelectedIndexChanged);
            // 
            // chkOfoBeszedhet
            // 
            this.chkOfoBeszedhet.AutoSize = true;
            this.chkOfoBeszedhet.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOfoBeszedhet.Checked = true;
            this.chkOfoBeszedhet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkOfoBeszedhet.Location = new System.Drawing.Point(24, 444);
            this.chkOfoBeszedhet.Name = "chkOfoBeszedhet";
            this.chkOfoBeszedhet.TabIndex = 14;
            this.chkOfoBeszedhet.Text = "Az osztályfőnök is beszedheti készpénzben";
            this.chkOfoBeszedhet.UseVisualStyleBackColor = true;
            // 
            // lblLeirasCimke
            // 
            this.lblLeirasCimke.AutoSize = true;
            this.lblLeirasCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLeirasCimke.Location = new System.Drawing.Point(24, 476);
            this.lblLeirasCimke.Name = "lblLeirasCimke";
            this.lblLeirasCimke.TabIndex = 15;
            this.lblLeirasCimke.Text = "Leírás (nem kötelező)";
            // 
            // txtLeiras
            // 
            this.txtLeiras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLeiras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLeiras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtLeiras.Location = new System.Drawing.Point(24, 496);
            this.txtLeiras.MaxLength = 1000;
            this.txtLeiras.Multiline = true;
            this.txtLeiras.Name = "txtLeiras";
            this.txtLeiras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLeiras.Size = new System.Drawing.Size(496, 70);
            this.txtLeiras.TabIndex = 16;
            // 
            // lblTetelekCimke
            // 
            this.lblTetelekCimke.AutoSize = true;
            this.lblTetelekCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTetelekCimke.Location = new System.Drawing.Point(544, 64);
            this.lblTetelekCimke.Name = "lblTetelekCimke";
            this.lblTetelekCimke.TabIndex = 17;
            this.lblTetelekCimke.Text = "Tárgyak: pipáld be, amit a diákok kérhetnek";
            // 
            // lblTetelekInfo
            // 
            this.lblTetelekInfo.AutoSize = true;
            this.lblTetelekInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTetelekInfo.Location = new System.Drawing.Point(544, 84);
            this.lblTetelekInfo.Name = "lblTetelekInfo";
            this.lblTetelekInfo.TabIndex = 18;
            this.lblTetelekInfo.Text = "Az ár és a max. darab a táblában átírható.";
            // 
            // dgvTetelek
            // 
            this.dgvTetelek.AllowUserToAddRows = false;
            this.dgvTetelek.AllowUserToDeleteRows = false;
            this.dgvTetelek.AllowUserToResizeRows = false;
            this.dgvTetelek.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTetelek.BackgroundColor = System.Drawing.Color.White;
            this.dgvTetelek.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTetelek.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTetelek.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvTetelekFejlec.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvTetelekFejlec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dgvTetelekFejlec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dgvTetelekFejlec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dgvTetelekFejlec.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvTetelekFejlec.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dgvTetelekFejlec.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dgvTetelekFejlec.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTetelek.ColumnHeadersDefaultCellStyle = dgvTetelekFejlec;
            this.dgvTetelek.ColumnHeadersHeight = 34;
            this.dgvTetelek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTetelek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colValaszt,
            this.colTargy,
            this.colAr,
            this.colMaxDb});
            dgvTetelekCella.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvTetelekCella.BackColor = System.Drawing.SystemColors.Window;
            dgvTetelekCella.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dgvTetelekCella.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dgvTetelekCella.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvTetelekCella.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dgvTetelekCella.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dgvTetelekCella.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTetelek.DefaultCellStyle = dgvTetelekCella;
            this.dgvTetelek.EnableHeadersVisualStyles = false;
            this.dgvTetelek.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvTetelek.Location = new System.Drawing.Point(544, 112);
            this.dgvTetelek.MultiSelect = false;
            this.dgvTetelek.Name = "dgvTetelek";
            this.dgvTetelek.ReadOnly = false;
            this.dgvTetelek.RowHeadersVisible = false;
            this.dgvTetelek.RowTemplate.Height = 30;
            this.dgvTetelek.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvTetelek.Size = new System.Drawing.Size(356, 454);
            this.dgvTetelek.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvTetelek_CurrentCellDirtyStateChanged);
            this.dgvTetelek.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTetelek_CellValueChanged);
            // 
            // lblNincsTargy
            // 
            this.lblNincsTargy.BackColor = System.Drawing.Color.White;
            this.lblNincsTargy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblNincsTargy.Location = new System.Drawing.Point(545, 170);
            this.lblNincsTargy.Name = "lblNincsTargy";
            this.lblNincsTargy.Size = new System.Drawing.Size(354, 100);
            this.lblNincsTargy.TabIndex = 20;
            this.lblNincsTargy.Text = "A katalógusban még nincs választható tárgy.\nA Kérelmek oldalon a Tárgykatalógus gombbal vehetsz fel.";
            this.lblNincsTargy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNincsTargy.Visible = false;
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 574);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(876, 36);
            this.lblHiba.TabIndex = 21;
            this.lblHiba.Text = "";
            this.lblHiba.Visible = false;
            // 
            // btnMegse
            // 
            this.btnMegse.BackColor = System.Drawing.Color.White;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.FlatAppearance.BorderSize = 1;
            this.btnMegse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.Location = new System.Drawing.Point(612, 620);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 22;
            this.btnMegse.Text = "Mégse";
            this.btnMegse.UseVisualStyleBackColor = false;
            // 
            // btnMentes
            // 
            this.btnMentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnMentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMentes.FlatAppearance.BorderSize = 0;
            this.btnMentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMentes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMentes.ForeColor = System.Drawing.Color.White;
            this.btnMentes.Location = new System.Drawing.Point(730, 620);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(170, 36);
            this.btnMentes.TabIndex = 23;
            this.btnMentes.Text = "Mentés piszkozatként";
            this.btnMentes.UseVisualStyleBackColor = false;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // colValaszt
            // 
            colValasztStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colValaszt.DefaultCellStyle = colValasztStilus;
            this.colValaszt.FillWeight = 20F;
            this.colValaszt.HeaderText = "";
            this.colValaszt.Name = "colValaszt";
            this.colValaszt.ReadOnly = false;
            this.colValaszt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTargy
            // 
            colTargyStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colTargy.DefaultCellStyle = colTargyStilus;
            this.colTargy.FillWeight = 110F;
            this.colTargy.HeaderText = "Tárgy";
            this.colTargy.Name = "colTargy";
            this.colTargy.ReadOnly = true;
            this.colTargy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAr
            // 
            colArStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAr.DefaultCellStyle = colArStilus;
            this.colAr.FillWeight = 55F;
            this.colAr.HeaderText = "Ár (Ft)";
            this.colAr.Name = "colAr";
            this.colAr.ReadOnly = false;
            this.colAr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAr.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colMaxDb
            // 
            colMaxDbStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colMaxDb.DefaultCellStyle = colMaxDbStilus;
            this.colMaxDb.FillWeight = 45F;
            this.colMaxDb.HeaderText = "Max. db";
            this.colMaxDb.Name = "colMaxDb";
            this.colMaxDb.ReadOnly = false;
            this.colMaxDb.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMaxDb.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // KerelemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(924, 676);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.lblNincsTargy);
            this.Controls.Add(this.dgvTetelek);
            this.Controls.Add(this.lblTetelekInfo);
            this.Controls.Add(this.lblTetelekCimke);
            this.Controls.Add(this.txtLeiras);
            this.Controls.Add(this.lblLeirasCimke);
            this.Controls.Add(this.chkOfoBeszedhet);
            this.Controls.Add(this.clbOsztalyok);
            this.Controls.Add(this.chkMind);
            this.Controls.Add(this.lblCelcsoportCimke);
            this.Controls.Add(this.dtpHatarido);
            this.Controls.Add(this.lblHataridoCimke);
            this.Controls.Add(this.txtOsszeg);
            this.Controls.Add(this.lblOsszegCimke);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.lblNevCimke);
            this.Controls.Add(this.rdoKaucios);
            this.Controls.Add(this.rdoRendelesi);
            this.Controls.Add(this.rdoFizetesi);
            this.Controls.Add(this.lblTipusCimke);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KerelemForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Új kérelem";
            this.Load += new System.EventHandler(this.KerelemForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTetelek)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblTipusCimke;
        private System.Windows.Forms.RadioButton rdoFizetesi;
        private System.Windows.Forms.RadioButton rdoRendelesi;
        private System.Windows.Forms.RadioButton rdoKaucios;
        private System.Windows.Forms.Label lblNevCimke;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.Label lblOsszegCimke;
        private System.Windows.Forms.TextBox txtOsszeg;
        private System.Windows.Forms.Label lblHataridoCimke;
        private System.Windows.Forms.DateTimePicker dtpHatarido;
        private System.Windows.Forms.Label lblCelcsoportCimke;
        private System.Windows.Forms.CheckBox chkMind;
        private System.Windows.Forms.CheckedListBox clbOsztalyok;
        private System.Windows.Forms.CheckBox chkOfoBeszedhet;
        private System.Windows.Forms.Label lblLeirasCimke;
        private System.Windows.Forms.TextBox txtLeiras;
        private System.Windows.Forms.Label lblTetelekCimke;
        private System.Windows.Forms.Label lblTetelekInfo;
        private System.Windows.Forms.DataGridView dgvTetelek;
        private System.Windows.Forms.Label lblNincsTargy;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colValaszt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTargy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaxDb;
    }
}
