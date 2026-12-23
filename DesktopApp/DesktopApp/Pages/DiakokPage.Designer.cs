namespace DesktopApp.Pages
{
    partial class DiakokPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCim = new System.Windows.Forms.Label();
            this.flpJobbFelso = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTanevvaltas = new System.Windows.Forms.Button();
            this.btnFiokok = new System.Windows.Forms.Button();
            this.btnCsvImport = new System.Windows.Forms.Button();
            this.tlpFo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlOsztalyok = new System.Windows.Forms.Panel();
            this.tvOsztalyok = new System.Windows.Forms.TreeView();
            this.lblOsztalyokCim = new System.Windows.Forms.Label();
            this.lblOfo = new System.Windows.Forms.Label();
            this.btnUjOsztaly = new System.Windows.Forms.Button();
            this.pnlDiakok = new System.Windows.Forms.Panel();
            this.chkArchivalt = new System.Windows.Forms.CheckBox();
            this.lblUres = new System.Windows.Forms.Label();
            this.dgvDiakok = new System.Windows.Forms.DataGridView();
            this.colNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFiok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHatralek = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDarab = new System.Windows.Forms.Label();
            this.btnUjDiak = new System.Windows.Forms.Button();
            this.txtKereses = new System.Windows.Forms.TextBox();
            this.cmsDiak = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiSzerkesztes = new System.Windows.Forms.ToolStripMenuItem();
            this.tssFiok = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiUjJelszo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFiok = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiArchivalas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTorles = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsOsztaly = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiOsztalySzerkesztes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPenztar = new System.Windows.Forms.ToolStripMenuItem();
            this.flpJobbFelso.SuspendLayout();
            this.tlpFo.SuspendLayout();
            this.pnlOsztalyok.SuspendLayout();
            this.pnlDiakok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiakok)).BeginInit();
            this.cmsDiak.SuspendLayout();
            this.cmsOsztaly.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.Location = new System.Drawing.Point(20, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(207, 30);
            this.lblCim.TabIndex = 1;
            this.lblCim.Text = "Diákok és osztályok";
            // 
            // flpJobbFelso
            // 
            this.flpJobbFelso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpJobbFelso.AutoSize = true;
            this.flpJobbFelso.Controls.Add(this.btnTanevvaltas);
            this.flpJobbFelso.Controls.Add(this.btnFiokok);
            this.flpJobbFelso.Controls.Add(this.btnCsvImport);
            this.flpJobbFelso.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpJobbFelso.Location = new System.Drawing.Point(997, 20);
            this.flpJobbFelso.Name = "flpJobbFelso";
            this.flpJobbFelso.Size = new System.Drawing.Size(396, 34);
            this.flpJobbFelso.TabIndex = 2;
            this.flpJobbFelso.WrapContents = false;
            // 
            // btnTanevvaltas
            // 
            this.btnTanevvaltas.BackColor = System.Drawing.Color.White;
            this.btnTanevvaltas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTanevvaltas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnTanevvaltas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnTanevvaltas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTanevvaltas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTanevvaltas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnTanevvaltas.Location = new System.Drawing.Point(276, 0);
            this.btnTanevvaltas.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnTanevvaltas.Name = "btnTanevvaltas";
            this.btnTanevvaltas.Size = new System.Drawing.Size(120, 34);
            this.btnTanevvaltas.TabIndex = 0;
            this.btnTanevvaltas.Text = "Tanévváltás…";
            this.btnTanevvaltas.UseVisualStyleBackColor = false;
            this.btnTanevvaltas.Click += new System.EventHandler(this.btnTanevvaltas_Click);
            // 
            // btnFiokok
            // 
            this.btnFiokok.BackColor = System.Drawing.Color.White;
            this.btnFiokok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiokok.Enabled = false;
            this.btnFiokok.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnFiokok.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnFiokok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiokok.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiokok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFiokok.Location = new System.Drawing.Point(118, 0);
            this.btnFiokok.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnFiokok.Name = "btnFiokok";
            this.btnFiokok.Size = new System.Drawing.Size(150, 34);
            this.btnFiokok.TabIndex = 3;
            this.btnFiokok.Text = "Fiókok generálása";
            this.btnFiokok.UseVisualStyleBackColor = false;
            this.btnFiokok.Click += new System.EventHandler(this.btnFiokok_Click);
            // 
            // btnCsvImport
            // 
            this.btnCsvImport.BackColor = System.Drawing.Color.White;
            this.btnCsvImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCsvImport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnCsvImport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnCsvImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCsvImport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCsvImport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCsvImport.Location = new System.Drawing.Point(0, 0);
            this.btnCsvImport.Margin = new System.Windows.Forms.Padding(0);
            this.btnCsvImport.Name = "btnCsvImport";
            this.btnCsvImport.Size = new System.Drawing.Size(110, 34);
            this.btnCsvImport.TabIndex = 2;
            this.btnCsvImport.Text = "CSV import";
            this.btnCsvImport.UseVisualStyleBackColor = false;
            this.btnCsvImport.Click += new System.EventHandler(this.btnCsvImport_Click);
            // 
            // tlpFo
            // 
            this.tlpFo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpFo.ColumnCount = 2;
            this.tlpFo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280F));
            this.tlpFo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFo.Controls.Add(this.pnlOsztalyok, 0, 0);
            this.tlpFo.Controls.Add(this.pnlDiakok, 1, 0);
            this.tlpFo.Location = new System.Drawing.Point(20, 70);
            this.tlpFo.Name = "tlpFo";
            this.tlpFo.RowCount = 1;
            this.tlpFo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFo.Size = new System.Drawing.Size(1373, 679);
            this.tlpFo.TabIndex = 3;
            // 
            // pnlOsztalyok
            // 
            this.pnlOsztalyok.BackColor = System.Drawing.Color.White;
            this.pnlOsztalyok.Controls.Add(this.tvOsztalyok);
            this.pnlOsztalyok.Controls.Add(this.lblOsztalyokCim);
            this.pnlOsztalyok.Controls.Add(this.lblOfo);
            this.pnlOsztalyok.Controls.Add(this.btnUjOsztaly);
            this.pnlOsztalyok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOsztalyok.Location = new System.Drawing.Point(0, 0);
            this.pnlOsztalyok.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlOsztalyok.Name = "pnlOsztalyok";
            this.pnlOsztalyok.Padding = new System.Windows.Forms.Padding(14);
            this.pnlOsztalyok.Size = new System.Drawing.Size(272, 679);
            this.pnlOsztalyok.TabIndex = 0;
            // 
            // tvOsztalyok
            // 
            this.tvOsztalyok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvOsztalyok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tvOsztalyok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvOsztalyok.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.tvOsztalyok.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.tvOsztalyok.HideSelection = false;
            this.tvOsztalyok.Indent = 16;
            this.tvOsztalyok.ItemHeight = 26;
            this.tvOsztalyok.Location = new System.Drawing.Point(14, 84);
            this.tvOsztalyok.Name = "tvOsztalyok";
            this.tvOsztalyok.ShowLines = false;
            this.tvOsztalyok.ShowPlusMinus = false;
            this.tvOsztalyok.ShowRootLines = false;
            this.tvOsztalyok.Size = new System.Drawing.Size(244, 537);
            this.tvOsztalyok.TabIndex = 2;
            this.tvOsztalyok.BeforeCollapse += new System.Windows.Forms.TreeViewCancelEventHandler(this.tvOsztalyok_BeforeCollapse);
            this.tvOsztalyok.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.tvOsztalyok_DrawNode);
            this.tvOsztalyok.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvOsztalyok_AfterSelect);
            this.tvOsztalyok.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvOsztalyok_NodeMouseClick);
            // 
            // lblOsztalyokCim
            // 
            this.lblOsztalyokCim.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOsztalyokCim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblOsztalyokCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblOsztalyokCim.Location = new System.Drawing.Point(14, 50);
            this.lblOsztalyokCim.Name = "lblOsztalyokCim";
            this.lblOsztalyokCim.Size = new System.Drawing.Size(244, 34);
            this.lblOsztalyokCim.TabIndex = 1;
            this.lblOsztalyokCim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOfo
            // 
            this.lblOfo.AutoEllipsis = true;
            this.lblOfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblOfo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblOfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblOfo.Location = new System.Drawing.Point(14, 621);
            this.lblOfo.Name = "lblOfo";
            this.lblOfo.Size = new System.Drawing.Size(244, 44);
            this.lblOfo.TabIndex = 0;
            this.lblOfo.Text = "Ofő: Fekete Gábor · helyettes: Kiss Ágnes";
            this.lblOfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUjOsztaly
            // 
            this.btnUjOsztaly.BackColor = System.Drawing.Color.White;
            this.btnUjOsztaly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUjOsztaly.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUjOsztaly.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnUjOsztaly.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnUjOsztaly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUjOsztaly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUjOsztaly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnUjOsztaly.Location = new System.Drawing.Point(14, 14);
            this.btnUjOsztaly.Margin = new System.Windows.Forms.Padding(0);
            this.btnUjOsztaly.Name = "btnUjOsztaly";
            this.btnUjOsztaly.Size = new System.Drawing.Size(244, 36);
            this.btnUjOsztaly.TabIndex = 4;
            this.btnUjOsztaly.Text = "+ Új osztály";
            this.btnUjOsztaly.UseVisualStyleBackColor = false;
            this.btnUjOsztaly.Click += new System.EventHandler(this.btnUjOsztaly_Click);
            // 
            // pnlDiakok
            // 
            this.pnlDiakok.BackColor = System.Drawing.Color.White;
            this.pnlDiakok.Controls.Add(this.chkArchivalt);
            this.pnlDiakok.Controls.Add(this.lblUres);
            this.pnlDiakok.Controls.Add(this.dgvDiakok);
            this.pnlDiakok.Controls.Add(this.lblDarab);
            this.pnlDiakok.Controls.Add(this.btnUjDiak);
            this.pnlDiakok.Controls.Add(this.txtKereses);
            this.pnlDiakok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiakok.Location = new System.Drawing.Point(288, 0);
            this.pnlDiakok.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlDiakok.Name = "pnlDiakok";
            this.pnlDiakok.Size = new System.Drawing.Size(1085, 679);
            this.pnlDiakok.TabIndex = 1;
            // 
            // chkArchivalt
            // 
            this.chkArchivalt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkArchivalt.AutoSize = true;
            this.chkArchivalt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkArchivalt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkArchivalt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkArchivalt.Location = new System.Drawing.Point(931, 24);
            this.chkArchivalt.Name = "chkArchivalt";
            this.chkArchivalt.Size = new System.Drawing.Size(137, 19);
            this.chkArchivalt.TabIndex = 5;
            this.chkArchivalt.Text = "Archiváltak mutatása";
            this.chkArchivalt.CheckedChanged += new System.EventHandler(this.chkArchivalt_CheckedChanged);
            // 
            // lblUres
            // 
            this.lblUres.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUres.BackColor = System.Drawing.Color.White;
            this.lblUres.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblUres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUres.Location = new System.Drawing.Point(14, 110);
            this.lblUres.Name = "lblUres";
            this.lblUres.Size = new System.Drawing.Size(1054, 80);
            this.lblUres.TabIndex = 4;
            this.lblUres.Text = "Nincs a szűrésnek megfelelő diák.";
            this.lblUres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUres.Visible = false;
            // 
            // dgvDiakok
            // 
            this.dgvDiakok.AllowUserToAddRows = false;
            this.dgvDiakok.AllowUserToResizeRows = false;
            this.dgvDiakok.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiakok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDiakok.BackgroundColor = System.Drawing.Color.White;
            this.dgvDiakok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDiakok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDiakok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDiakok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvDiakok.ColumnHeadersHeight = 36;
            this.dgvDiakok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDiakok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNev,
            this.colKod,
            this.colEmail,
            this.colFiok,
            this.colHatralek});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDiakok.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgvDiakok.EnableHeadersVisualStyles = false;
            this.dgvDiakok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvDiakok.Location = new System.Drawing.Point(14, 62);
            this.dgvDiakok.MultiSelect = false;
            this.dgvDiakok.Name = "dgvDiakok";
            this.dgvDiakok.ReadOnly = true;
            this.dgvDiakok.RowHeadersVisible = false;
            this.dgvDiakok.RowTemplate.Height = 34;
            this.dgvDiakok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiakok.Size = new System.Drawing.Size(1054, 600);
            this.dgvDiakok.TabIndex = 3;
            this.dgvDiakok.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiakok_CellDoubleClick);
            this.dgvDiakok.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvDiakok_CellFormatting);
            this.dgvDiakok.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvDiakok_CellMouseDown);
            this.dgvDiakok.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvDiakok_CellPainting);
            // 
            // colNev
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNev.DefaultCellStyle = dataGridViewCellStyle9;
            this.colNev.FillWeight = 150F;
            this.colNev.HeaderText = "Név";
            this.colNev.Name = "colNev";
            this.colNev.ReadOnly = true;
            this.colNev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colKod
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colKod.DefaultCellStyle = dataGridViewCellStyle10;
            this.colKod.HeaderText = "Belső kód";
            this.colKod.Name = "colKod";
            this.colKod.ReadOnly = true;
            this.colKod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEmail
            // 
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colEmail.DefaultCellStyle = dataGridViewCellStyle11;
            this.colEmail.FillWeight = 180F;
            this.colEmail.HeaderText = "Iskolai email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFiok
            // 
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFiok.DefaultCellStyle = dataGridViewCellStyle12;
            this.colFiok.FillWeight = 70F;
            this.colFiok.HeaderText = "App fiók";
            this.colFiok.Name = "colFiok";
            this.colFiok.ReadOnly = true;
            this.colFiok.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHatralek
            // 
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colHatralek.DefaultCellStyle = dataGridViewCellStyle13;
            this.colHatralek.FillWeight = 80F;
            this.colHatralek.HeaderText = "Hátralék";
            this.colHatralek.Name = "colHatralek";
            this.colHatralek.ReadOnly = true;
            this.colHatralek.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblDarab
            // 
            this.lblDarab.AutoSize = true;
            this.lblDarab.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDarab.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDarab.Location = new System.Drawing.Point(372, 24);
            this.lblDarab.Name = "lblDarab";
            this.lblDarab.Size = new System.Drawing.Size(139, 15);
            this.lblDarab.TabIndex = 2;
            this.lblDarab.Text = "31 diák · 2 archivált rejtve";
            // 
            // btnUjDiak
            // 
            this.btnUjDiak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnUjDiak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUjDiak.FlatAppearance.BorderSize = 0;
            this.btnUjDiak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUjDiak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUjDiak.ForeColor = System.Drawing.Color.White;
            this.btnUjDiak.Location = new System.Drawing.Point(262, 14);
            this.btnUjDiak.Name = "btnUjDiak";
            this.btnUjDiak.Size = new System.Drawing.Size(100, 36);
            this.btnUjDiak.TabIndex = 1;
            this.btnUjDiak.Text = "+ Új diák";
            this.btnUjDiak.UseVisualStyleBackColor = false;
            this.btnUjDiak.Click += new System.EventHandler(this.btnUjDiak_Click);
            // 
            // txtKereses
            // 
            this.txtKereses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKereses.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKereses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKereses.ForeColor = System.Drawing.Color.DimGray;
            this.txtKereses.Location = new System.Drawing.Point(14, 14);
            this.txtKereses.Name = "txtKereses";
            this.txtKereses.Size = new System.Drawing.Size(240, 23);
            this.txtKereses.TabIndex = 0;
            this.txtKereses.TextChanged += new System.EventHandler(this.txtKereses_TextChanged);
            // 
            // cmsDiak
            // 
            this.cmsDiak.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiPenztar,
            this.tsmiSzerkesztes,
            this.tssFiok,
            this.tsmiUjJelszo,
            this.tsmiFiok,
            this.toolStripSeparator2,
            this.tsmiArchivalas,
            this.tsmiTorles});
            this.cmsDiak.Name = "cmsDiak";
            this.cmsDiak.Size = new System.Drawing.Size(181, 170);
            // 
            // tsmiSzerkesztes
            // 
            this.tsmiSzerkesztes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.tsmiSzerkesztes.Name = "tsmiSzerkesztes";
            this.tsmiSzerkesztes.Size = new System.Drawing.Size(180, 22);
            this.tsmiSzerkesztes.Text = "Szerkesztés…";
            this.tsmiSzerkesztes.Click += new System.EventHandler(this.tsmiSzerkesztes_Click);
            // 
            // tssFiok
            // 
            this.tssFiok.Name = "tssFiok";
            this.tssFiok.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmiUjJelszo
            // 
            this.tsmiUjJelszo.Name = "tsmiUjJelszo";
            this.tsmiUjJelszo.Size = new System.Drawing.Size(180, 22);
            this.tsmiUjJelszo.Text = "Új jelszó…";
            this.tsmiUjJelszo.Click += new System.EventHandler(this.tsmiUjJelszo_Click);
            // 
            // tsmiFiok
            // 
            this.tsmiFiok.Name = "tsmiFiok";
            this.tsmiFiok.Size = new System.Drawing.Size(180, 22);
            this.tsmiFiok.Text = "Fiók letiltása";
            this.tsmiFiok.Click += new System.EventHandler(this.tsmiFiok_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(177, 6);
            // 
            // tsmiArchivalas
            // 
            this.tsmiArchivalas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsmiArchivalas.Name = "tsmiArchivalas";
            this.tsmiArchivalas.Size = new System.Drawing.Size(180, 22);
            this.tsmiArchivalas.Text = "Archiválás…";
            this.tsmiArchivalas.Click += new System.EventHandler(this.tsmiArchivalas_Click);
            // 
            // tsmiTorles
            // 
            this.tsmiTorles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsmiTorles.Name = "tsmiTorles";
            this.tsmiTorles.Size = new System.Drawing.Size(180, 22);
            this.tsmiTorles.Text = "Törlés...";
            this.tsmiTorles.Click += new System.EventHandler(this.tsmiTorles_Click);
            // 
            // cmsOsztaly
            // 
            this.cmsOsztaly.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiOsztalySzerkesztes});
            this.cmsOsztaly.Name = "cmsOsztaly";
            this.cmsOsztaly.Size = new System.Drawing.Size(188, 26);
            // 
            // tsmiOsztalySzerkesztes
            // 
            this.tsmiOsztalySzerkesztes.Name = "tsmiOsztalySzerkesztes";
            this.tsmiOsztalySzerkesztes.Size = new System.Drawing.Size(187, 22);
            this.tsmiOsztalySzerkesztes.Text = "Osztály szerkesztése…";
            this.tsmiOsztalySzerkesztes.Click += new System.EventHandler(this.tsmiOsztalySzerkesztes_Click);
            // 
            // tsmiPenztar
            // 
            this.tsmiPenztar.Name = "tsmiPenztar";
            this.tsmiPenztar.Size = new System.Drawing.Size(180, 22);
            this.tsmiPenztar.Text = "Pénztárba";
            this.tsmiPenztar.Click += new System.EventHandler(this.tsmiPenztar_Click);
            // 
            // DiakokPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpFo);
            this.Controls.Add(this.flpJobbFelso);
            this.Controls.Add(this.lblCim);
            this.Name = "DiakokPage";
            this.Size = new System.Drawing.Size(1416, 772);
            this.Load += new System.EventHandler(this.DiakokPage_Load);
            this.flpJobbFelso.ResumeLayout(false);
            this.tlpFo.ResumeLayout(false);
            this.pnlOsztalyok.ResumeLayout(false);
            this.pnlDiakok.ResumeLayout(false);
            this.pnlDiakok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiakok)).EndInit();
            this.cmsDiak.ResumeLayout(false);
            this.cmsOsztaly.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.FlowLayoutPanel flpJobbFelso;
        private System.Windows.Forms.Button btnTanevvaltas;
        private System.Windows.Forms.Button btnCsvImport;
        private System.Windows.Forms.TableLayoutPanel tlpFo;
        private System.Windows.Forms.Panel pnlOsztalyok;
        private System.Windows.Forms.Label lblOfo;
        private System.Windows.Forms.TreeView tvOsztalyok;
        private System.Windows.Forms.Label lblOsztalyokCim;
        private System.Windows.Forms.Panel pnlDiakok;
        private System.Windows.Forms.Button btnUjDiak;
        private System.Windows.Forms.TextBox txtKereses;
        private System.Windows.Forms.Label lblDarab;
        private System.Windows.Forms.DataGridView dgvDiakok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFiok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHatralek;
        private System.Windows.Forms.Label lblUres;
        private System.Windows.Forms.CheckBox chkArchivalt;
        private System.Windows.Forms.ContextMenuStrip cmsDiak;
        private System.Windows.Forms.ToolStripMenuItem tsmiSzerkesztes;
        private System.Windows.Forms.ToolStripSeparator tssFiok;
        private System.Windows.Forms.ToolStripMenuItem tsmiFiok;
        private System.Windows.Forms.ToolStripMenuItem tsmiArchivalas;
        private System.Windows.Forms.Button btnUjOsztaly;
        private System.Windows.Forms.ContextMenuStrip cmsOsztaly;
        private System.Windows.Forms.ToolStripMenuItem tsmiOsztalySzerkesztes;
        private System.Windows.Forms.ToolStripMenuItem tsmiUjJelszo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiTorles;
        private System.Windows.Forms.Button btnFiokok;
        private System.Windows.Forms.ToolStripMenuItem tsmiPenztar;
    }
}
