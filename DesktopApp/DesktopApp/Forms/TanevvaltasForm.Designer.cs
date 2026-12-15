namespace DesktopApp.Forms
{
    partial class TanevvaltasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TanevvaltasForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblLepes = new System.Windows.Forms.Label();
            this.pnlTartalom = new System.Windows.Forms.Panel();
            this.pnlOsztalyok = new System.Windows.Forms.Panel();
            this.chkOfok = new DesktopApp.Vezerlok.KerekCheckBox();
            this.chkUj9 = new DesktopApp.Vezerlok.KerekCheckBox();
            this.dgvLeptetes = new System.Windows.Forms.DataGridView();
            this.colJelenlegi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLetszam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUjNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVegzos = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colOfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLeiras = new System.Windows.Forms.Label();
            this.pnlOsszegzes = new System.Windows.Forms.Panel();
            this.lblVegleges = new System.Windows.Forms.Label();
            this.lblFigyelmeztetes = new System.Windows.Forms.Label();
            this.lblOsszegzes = new System.Windows.Forms.Label();
            this.lblTanevek = new System.Windows.Forms.Label();
            this.btnMegse = new DesktopApp.Vezerlok.KerekGomb();
            this.btnVissza = new DesktopApp.Vezerlok.KerekGomb();
            this.btnTovabb = new DesktopApp.Vezerlok.KerekGomb();
            this.pnlTartalom.SuspendLayout();
            this.pnlOsztalyok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeptetes)).BeginInit();
            this.pnlOsszegzes.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(113, 25);
            this.lblCim.TabIndex = 2;
            this.lblCim.Text = "Tanévváltás";
            // 
            // lblLepes
            // 
            this.lblLepes.AutoSize = true;
            this.lblLepes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLepes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLepes.Location = new System.Drawing.Point(24, 54);
            this.lblLepes.Name = "lblLepes";
            this.lblLepes.Size = new System.Drawing.Size(123, 15);
            this.lblLepes.TabIndex = 9;
            this.lblLepes.Text = "1. lépés / 2 · Osztályok";
            this.lblLepes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTartalom
            // 
            this.pnlTartalom.Controls.Add(this.pnlOsztalyok);
            this.pnlTartalom.Controls.Add(this.pnlOsszegzes);
            this.pnlTartalom.Location = new System.Drawing.Point(24, 110);
            this.pnlTartalom.Name = "pnlTartalom";
            this.pnlTartalom.Size = new System.Drawing.Size(716, 370);
            this.pnlTartalom.TabIndex = 10;
            // 
            // pnlOsztalyok
            // 
            this.pnlOsztalyok.Controls.Add(this.chkOfok);
            this.pnlOsztalyok.Controls.Add(this.chkUj9);
            this.pnlOsztalyok.Controls.Add(this.dgvLeptetes);
            this.pnlOsztalyok.Controls.Add(this.lblLeiras);
            this.pnlOsztalyok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOsztalyok.Location = new System.Drawing.Point(0, 0);
            this.pnlOsztalyok.Name = "pnlOsztalyok";
            this.pnlOsztalyok.Size = new System.Drawing.Size(716, 370);
            this.pnlOsztalyok.TabIndex = 0;
            // 
            // chkOfok
            // 
            this.chkOfok.AutoSize = true;
            this.chkOfok.BackColor = System.Drawing.Color.Transparent;
            this.chkOfok.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkOfok.CheckedState.BorderRadius = 3;
            this.chkOfok.CheckedState.BorderThickness = 1;
            this.chkOfok.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkOfok.CheckMarkColor = System.Drawing.Color.White;
            this.chkOfok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkOfok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkOfok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkOfok.Location = new System.Drawing.Point(0, 326);
            this.chkOfok.Name = "chkOfok";
            this.chkOfok.Size = new System.Drawing.Size(424, 20);
            this.chkOfok.TabIndex = 7;
            this.chkOfok.Text = "Ofők és helyettesek átvitele az új osztályokba (utólag kézzel is megadhatók)";
            this.chkOfok.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(192)))), ((int)(((byte)(204)))));
            this.chkOfok.UncheckedState.BorderRadius = 3;
            this.chkOfok.UncheckedState.BorderThickness = 1;
            this.chkOfok.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkOfok.UseVisualStyleBackColor = false;
            // 
            // chkUj9
            // 
            this.chkUj9.AutoSize = true;
            this.chkUj9.BackColor = System.Drawing.Color.Transparent;
            this.chkUj9.Checked = true;
            this.chkUj9.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkUj9.CheckedState.BorderRadius = 3;
            this.chkUj9.CheckedState.BorderThickness = 1;
            this.chkUj9.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkUj9.CheckMarkColor = System.Drawing.Color.White;
            this.chkUj9.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUj9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUj9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkUj9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkUj9.Location = new System.Drawing.Point(0, 300);
            this.chkUj9.Name = "chkUj9";
            this.chkUj9.Size = new System.Drawing.Size(230, 20);
            this.chkUj9.TabIndex = 6;
            this.chkUj9.Text = "Új 9. évfolyamos osztályok létrehozása";
            this.chkUj9.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(192)))), ((int)(((byte)(204)))));
            this.chkUj9.UncheckedState.BorderRadius = 3;
            this.chkUj9.UncheckedState.BorderThickness = 1;
            this.chkUj9.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkUj9.UseVisualStyleBackColor = false;
            // 
            // dgvLeptetes
            // 
            this.dgvLeptetes.AllowUserToAddRows = false;
            this.dgvLeptetes.AllowUserToDeleteRows = false;
            this.dgvLeptetes.AllowUserToResizeRows = false;
            this.dgvLeptetes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLeptetes.BackgroundColor = System.Drawing.Color.White;
            this.dgvLeptetes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLeptetes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLeptetes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLeptetes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLeptetes.ColumnHeadersHeight = 36;
            this.dgvLeptetes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLeptetes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colJelenlegi,
            this.colLetszam,
            this.colUjNev,
            this.colVegzos,
            this.colOfo});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLeptetes.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLeptetes.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.dgvLeptetes.EnableHeadersVisualStyles = false;
            this.dgvLeptetes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvLeptetes.Location = new System.Drawing.Point(0, 45);
            this.dgvLeptetes.MultiSelect = false;
            this.dgvLeptetes.Name = "dgvLeptetes";
            this.dgvLeptetes.RowHeadersVisible = false;
            this.dgvLeptetes.RowTemplate.Height = 34;
            this.dgvLeptetes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLeptetes.Size = new System.Drawing.Size(716, 245);
            this.dgvLeptetes.TabIndex = 4;
            this.dgvLeptetes.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeptetes_CellValueChanged);
            this.dgvLeptetes.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvLeptetes_CurrentCellDirtyStateChanged);
            // 
            // colJelenlegi
            // 
            this.colJelenlegi.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colJelenlegi.FillWeight = 37.8734F;
            this.colJelenlegi.HeaderText = "Jelenlegi";
            this.colJelenlegi.Name = "colJelenlegi";
            this.colJelenlegi.ReadOnly = true;
            this.colJelenlegi.Width = 110;
            // 
            // colLetszam
            // 
            this.colLetszam.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colLetszam.FillWeight = 41.25758F;
            this.colLetszam.HeaderText = "Létszám";
            this.colLetszam.Name = "colLetszam";
            this.colLetszam.ReadOnly = true;
            this.colLetszam.Width = 80;
            // 
            // colUjNev
            // 
            this.colUjNev.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colUjNev.FillWeight = 118.9874F;
            this.colUjNev.HeaderText = "Új név";
            this.colUjNev.Name = "colUjNev";
            this.colUjNev.Width = 110;
            // 
            // colVegzos
            // 
            this.colVegzos.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colVegzos.FillWeight = 140.5859F;
            this.colVegzos.HeaderText = "Végzős";
            this.colVegzos.Name = "colVegzos";
            this.colVegzos.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colVegzos.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colVegzos.Width = 80;
            // 
            // colOfo
            // 
            this.colOfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colOfo.FillWeight = 7.488604F;
            this.colOfo.HeaderText = "Ofő";
            this.colOfo.Name = "colOfo";
            this.colOfo.ReadOnly = true;
            // 
            // lblLeiras
            // 
            this.lblLeiras.AutoSize = true;
            this.lblLeiras.Location = new System.Drawing.Point(0, 0);
            this.lblLeiras.MaximumSize = new System.Drawing.Size(716, 0);
            this.lblLeiras.Name = "lblLeiras";
            this.lblLeiras.Size = new System.Drawing.Size(683, 17);
            this.lblLeiras.TabIndex = 0;
            this.lblLeiras.Text = "Ellenőrizd, mi lesz az egyes osztályokból az új tanévben. Az új nevet átírhatod, " +
    "a végzős osztályokat pedig jelöld be.";
            // 
            // pnlOsszegzes
            // 
            this.pnlOsszegzes.Controls.Add(this.lblVegleges);
            this.pnlOsszegzes.Controls.Add(this.lblFigyelmeztetes);
            this.pnlOsszegzes.Controls.Add(this.lblOsszegzes);
            this.pnlOsszegzes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOsszegzes.Location = new System.Drawing.Point(0, 0);
            this.pnlOsszegzes.Name = "pnlOsszegzes";
            this.pnlOsszegzes.Size = new System.Drawing.Size(716, 370);
            this.pnlOsszegzes.TabIndex = 8;
            // 
            // lblVegleges
            // 
            this.lblVegleges.AutoSize = true;
            this.lblVegleges.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblVegleges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblVegleges.Location = new System.Drawing.Point(0, 340);
            this.lblVegleges.Name = "lblVegleges";
            this.lblVegleges.Size = new System.Drawing.Size(241, 17);
            this.lblVegleges.TabIndex = 20;
            this.lblVegleges.Text = "A tanévváltást nem lehet visszavonni.";
            // 
            // lblFigyelmeztetes
            // 
            this.lblFigyelmeztetes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblFigyelmeztetes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblFigyelmeztetes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblFigyelmeztetes.Location = new System.Drawing.Point(0, 150);
            this.lblFigyelmeztetes.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblFigyelmeztetes.Name = "lblFigyelmeztetes";
            this.lblFigyelmeztetes.Size = new System.Drawing.Size(716, 120);
            this.lblFigyelmeztetes.TabIndex = 19;
            this.lblFigyelmeztetes.Text = "A kódok csak most látszanak. Nyomtasd ki őket, mielőtt bezárod az ablakot.";
            this.lblFigyelmeztetes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFigyelmeztetes.Visible = false;
            // 
            // lblOsszegzes
            // 
            this.lblOsszegzes.AutoSize = true;
            this.lblOsszegzes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblOsszegzes.Location = new System.Drawing.Point(0, 0);
            this.lblOsszegzes.MaximumSize = new System.Drawing.Size(716, 0);
            this.lblOsszegzes.Name = "lblOsszegzes";
            this.lblOsszegzes.Size = new System.Drawing.Size(70, 17);
            this.lblOsszegzes.TabIndex = 0;
            this.lblOsszegzes.Text = "Összegzés";
            // 
            // lblTanevek
            // 
            this.lblTanevek.AutoSize = true;
            this.lblTanevek.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblTanevek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lblTanevek.Location = new System.Drawing.Point(24, 78);
            this.lblTanevek.Name = "lblTanevek";
            this.lblTanevek.Size = new System.Drawing.Size(123, 17);
            this.lblTanevek.TabIndex = 0;
            this.lblTanevek.Text = "2026/27 → 2027/28";
            // 
            // btnMegse
            // 
            this.btnMegse.BackColor = System.Drawing.Color.Transparent;
            this.btnMegse.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.BorderRadius = 8;
            this.btnMegse.BorderThickness = 1;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.CustomBorderColor = System.Drawing.Color.Empty;
            this.btnMegse.CustomBorderThickness = new System.Windows.Forms.Padding(0);
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMegse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMegse.FillColor = System.Drawing.Color.White;
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnMegse.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnMegse.ImageSize = new System.Drawing.Size(20, 20);
            this.btnMegse.Location = new System.Drawing.Point(24, 493);
            this.btnMegse.Margin = new System.Windows.Forms.Padding(0);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(120, 36);
            this.btnMegse.TabIndex = 19;
            this.btnMegse.Text = "Mégse";
            this.btnMegse.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnMegse.TextOffset = new System.Drawing.Point(0, 0);
            this.btnMegse.UseVisualStyleBackColor = false;
            // 
            // btnVissza
            // 
            this.btnVissza.BackColor = System.Drawing.Color.Transparent;
            this.btnVissza.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnVissza.BorderRadius = 8;
            this.btnVissza.BorderThickness = 1;
            this.btnVissza.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVissza.CustomBorderColor = System.Drawing.Color.Empty;
            this.btnVissza.CustomBorderThickness = new System.Windows.Forms.Padding(0);
            this.btnVissza.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnVissza.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnVissza.DisabledState.FillColor = System.Drawing.Color.White;
            this.btnVissza.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(192)))), ((int)(((byte)(204)))));
            this.btnVissza.FillColor = System.Drawing.Color.White;
            this.btnVissza.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVissza.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnVissza.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnVissza.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnVissza.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnVissza.ImageSize = new System.Drawing.Size(20, 20);
            this.btnVissza.Location = new System.Drawing.Point(420, 493);
            this.btnVissza.Margin = new System.Windows.Forms.Padding(0);
            this.btnVissza.Name = "btnVissza";
            this.btnVissza.Size = new System.Drawing.Size(120, 36);
            this.btnVissza.TabIndex = 20;
            this.btnVissza.Text = "‹ Vissza";
            this.btnVissza.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnVissza.TextOffset = new System.Drawing.Point(0, 0);
            this.btnVissza.UseVisualStyleBackColor = false;
            this.btnVissza.Click += new System.EventHandler(this.btnVissza_Click);
            // 
            // btnTovabb
            // 
            this.btnTovabb.BackColor = System.Drawing.Color.Transparent;
            this.btnTovabb.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.btnTovabb.BorderRadius = 8;
            this.btnTovabb.BorderThickness = 0;
            this.btnTovabb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTovabb.CustomBorderColor = System.Drawing.Color.Empty;
            this.btnTovabb.CustomBorderThickness = new System.Windows.Forms.Padding(0);
            this.btnTovabb.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTovabb.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTovabb.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnTovabb.DisabledState.ForeColor = System.Drawing.Color.White;
            this.btnTovabb.Enabled = false;
            this.btnTovabb.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnTovabb.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTovabb.ForeColor = System.Drawing.Color.White;
            this.btnTovabb.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnTovabb.ImageOffset = new System.Drawing.Point(0, 0);
            this.btnTovabb.ImageSize = new System.Drawing.Size(20, 20);
            this.btnTovabb.Location = new System.Drawing.Point(560, 493);
            this.btnTovabb.Name = "btnTovabb";
            this.btnTovabb.Size = new System.Drawing.Size(180, 36);
            this.btnTovabb.TabIndex = 25;
            this.btnTovabb.Text = "Tovább ›";
            this.btnTovabb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnTovabb.TextOffset = new System.Drawing.Point(0, 0);
            this.btnTovabb.UseVisualStyleBackColor = false;
            this.btnTovabb.Click += new System.EventHandler(this.btnTovabb_Click);
            // 
            // TanevvaltasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(764, 541);
            this.Controls.Add(this.btnTovabb);
            this.Controls.Add(this.btnVissza);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblTanevek);
            this.Controls.Add(this.pnlTartalom);
            this.Controls.Add(this.lblLepes);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TanevvaltasForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tanévváltás";
            this.Load += new System.EventHandler(this.TanevvaltasForm_Load);
            this.pnlTartalom.ResumeLayout(false);
            this.pnlOsztalyok.ResumeLayout(false);
            this.pnlOsztalyok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeptetes)).EndInit();
            this.pnlOsszegzes.ResumeLayout(false);
            this.pnlOsszegzes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblLepes;
        private System.Windows.Forms.Panel pnlTartalom;
        private System.Windows.Forms.Label lblTanevek;
        private System.Windows.Forms.Panel pnlOsztalyok;
        private System.Windows.Forms.Label lblLeiras;
        private System.Windows.Forms.DataGridView dgvLeptetes;
        private DesktopApp.Vezerlok.KerekCheckBox chkOfok;
        private DesktopApp.Vezerlok.KerekCheckBox chkUj9;
        private System.Windows.Forms.Panel pnlOsszegzes;
        private System.Windows.Forms.Label lblOsszegzes;
        private System.Windows.Forms.Label lblFigyelmeztetes;
        private System.Windows.Forms.Label lblVegleges;
        private DesktopApp.Vezerlok.KerekGomb btnMegse;
        private DesktopApp.Vezerlok.KerekGomb btnVissza;
        private DesktopApp.Vezerlok.KerekGomb btnTovabb;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJelenlegi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLetszam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUjNev;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colVegzos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfo;
    }
}