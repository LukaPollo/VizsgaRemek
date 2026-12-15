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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCim = new System.Windows.Forms.Label();
            this.flpJobbFelso = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTanevvaltas = new Guna.UI2.WinForms.Guna2Button();
            this.btnFiokok = new Guna.UI2.WinForms.Guna2Button();
            this.btnCsvImport = new Guna.UI2.WinForms.Guna2Button();
            this.tlpFo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlOsztalyok = new Guna.UI2.WinForms.Guna2Panel();
            this.tvOsztalyok = new System.Windows.Forms.TreeView();
            this.lblOsztalyokCim = new System.Windows.Forms.Label();
            this.lblOfo = new System.Windows.Forms.Label();
            this.btnUjOsztaly = new Guna.UI2.WinForms.Guna2Button();
            this.pnlDiakok = new Guna.UI2.WinForms.Guna2Panel();
            this.chkArchivalt = new Guna.UI2.WinForms.Guna2CheckBox();
            this.lblUres = new System.Windows.Forms.Label();
            this.dgvDiakok = new System.Windows.Forms.DataGridView();
            this.colNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFiok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHatralek = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDarab = new System.Windows.Forms.Label();
            this.btnUjDiak = new Guna.UI2.WinForms.Guna2Button();
            this.txtKereses = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmsDiak = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.tsmiSzerkesztes = new System.Windows.Forms.ToolStripMenuItem();
            this.tssFiok = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiUjJelszo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFiok = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiArchivalas = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTorles = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsOsztaly = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.tsmiOsztalySzerkesztes = new System.Windows.Forms.ToolStripMenuItem();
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
            this.btnTanevvaltas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnTanevvaltas.BorderRadius = 8;
            this.btnTanevvaltas.BorderThickness = 1;
            this.btnTanevvaltas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTanevvaltas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTanevvaltas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTanevvaltas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTanevvaltas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTanevvaltas.FillColor = System.Drawing.Color.White;
            this.btnTanevvaltas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTanevvaltas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnTanevvaltas.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnTanevvaltas.Location = new System.Drawing.Point(276, 0);
            this.btnTanevvaltas.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnTanevvaltas.Name = "btnTanevvaltas";
            this.btnTanevvaltas.Size = new System.Drawing.Size(120, 34);
            this.btnTanevvaltas.TabIndex = 0;
            this.btnTanevvaltas.Text = "Tanévváltás…";
            this.btnTanevvaltas.Click += new System.EventHandler(this.btnTanevvaltas_Click);
            // 
            // btnFiokok
            // 
            this.btnFiokok.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnFiokok.BorderRadius = 8;
            this.btnFiokok.BorderThickness = 1;
            this.btnFiokok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiokok.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnFiokok.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFiokok.DisabledState.FillColor = System.Drawing.Color.White;
            this.btnFiokok.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(192)))), ((int)(((byte)(204)))));
            this.btnFiokok.Enabled = false;
            this.btnFiokok.FillColor = System.Drawing.Color.White;
            this.btnFiokok.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiokok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFiokok.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnFiokok.Location = new System.Drawing.Point(118, 0);
            this.btnFiokok.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnFiokok.Name = "btnFiokok";
            this.btnFiokok.Size = new System.Drawing.Size(150, 34);
            this.btnFiokok.TabIndex = 3;
            this.btnFiokok.Text = "Fiókok generálása";
            this.btnFiokok.Click += new System.EventHandler(this.btnFiokok_Click);
            // 
            // btnCsvImport
            // 
            this.btnCsvImport.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnCsvImport.BorderRadius = 8;
            this.btnCsvImport.BorderThickness = 1;
            this.btnCsvImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCsvImport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCsvImport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCsvImport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCsvImport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCsvImport.FillColor = System.Drawing.Color.White;
            this.btnCsvImport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCsvImport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCsvImport.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnCsvImport.Location = new System.Drawing.Point(0, 0);
            this.btnCsvImport.Margin = new System.Windows.Forms.Padding(0);
            this.btnCsvImport.Name = "btnCsvImport";
            this.btnCsvImport.Size = new System.Drawing.Size(110, 34);
            this.btnCsvImport.TabIndex = 2;
            this.btnCsvImport.Text = "CSV import";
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
            this.pnlOsztalyok.BackColor = System.Drawing.Color.Transparent;
            this.pnlOsztalyok.BorderRadius = 10;
            this.pnlOsztalyok.Controls.Add(this.tvOsztalyok);
            this.pnlOsztalyok.Controls.Add(this.lblOsztalyokCim);
            this.pnlOsztalyok.Controls.Add(this.lblOfo);
            this.pnlOsztalyok.Controls.Add(this.btnUjOsztaly);
            this.pnlOsztalyok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOsztalyok.FillColor = System.Drawing.Color.White;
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
            this.lblOsztalyokCim.Text = "Osztályok · 2026/27";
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
            this.btnUjOsztaly.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnUjOsztaly.BorderRadius = 8;
            this.btnUjOsztaly.BorderThickness = 1;
            this.btnUjOsztaly.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUjOsztaly.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUjOsztaly.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUjOsztaly.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUjOsztaly.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUjOsztaly.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUjOsztaly.FillColor = System.Drawing.Color.White;
            this.btnUjOsztaly.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUjOsztaly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnUjOsztaly.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnUjOsztaly.Location = new System.Drawing.Point(14, 14);
            this.btnUjOsztaly.Margin = new System.Windows.Forms.Padding(0);
            this.btnUjOsztaly.Name = "btnUjOsztaly";
            this.btnUjOsztaly.Size = new System.Drawing.Size(244, 36);
            this.btnUjOsztaly.TabIndex = 4;
            this.btnUjOsztaly.Text = "+ Új osztály";
            this.btnUjOsztaly.Click += new System.EventHandler(this.btnUjOsztaly_Click);
            // 
            // pnlDiakok
            // 
            this.pnlDiakok.BackColor = System.Drawing.Color.Transparent;
            this.pnlDiakok.BorderRadius = 10;
            this.pnlDiakok.Controls.Add(this.chkArchivalt);
            this.pnlDiakok.Controls.Add(this.lblUres);
            this.pnlDiakok.Controls.Add(this.dgvDiakok);
            this.pnlDiakok.Controls.Add(this.lblDarab);
            this.pnlDiakok.Controls.Add(this.btnUjDiak);
            this.pnlDiakok.Controls.Add(this.txtKereses);
            this.pnlDiakok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiakok.FillColor = System.Drawing.Color.White;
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
            this.chkArchivalt.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkArchivalt.CheckedState.BorderRadius = 3;
            this.chkArchivalt.CheckedState.BorderThickness = 1;
            this.chkArchivalt.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkArchivalt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkArchivalt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.chkArchivalt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkArchivalt.Location = new System.Drawing.Point(931, 24);
            this.chkArchivalt.Name = "chkArchivalt";
            this.chkArchivalt.Size = new System.Drawing.Size(137, 19);
            this.chkArchivalt.TabIndex = 5;
            this.chkArchivalt.Text = "Archiváltak mutatása";
            this.chkArchivalt.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(192)))), ((int)(((byte)(204)))));
            this.chkArchivalt.UncheckedState.BorderRadius = 3;
            this.chkArchivalt.UncheckedState.BorderThickness = 1;
            this.chkArchivalt.UncheckedState.FillColor = System.Drawing.Color.White;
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
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDiakok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDiakok.ColumnHeadersHeight = 36;
            this.dgvDiakok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDiakok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNev,
            this.colKod,
            this.colEmail,
            this.colFiok,
            this.colHatralek});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDiakok.DefaultCellStyle = dataGridViewCellStyle7;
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
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNev.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNev.FillWeight = 150F;
            this.colNev.HeaderText = "Név";
            this.colNev.Name = "colNev";
            this.colNev.ReadOnly = true;
            this.colNev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colKod
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colKod.DefaultCellStyle = dataGridViewCellStyle3;
            this.colKod.HeaderText = "Belső kód";
            this.colKod.Name = "colKod";
            this.colKod.ReadOnly = true;
            this.colKod.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEmail
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colEmail.DefaultCellStyle = dataGridViewCellStyle4;
            this.colEmail.FillWeight = 180F;
            this.colEmail.HeaderText = "Iskolai email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFiok
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colFiok.DefaultCellStyle = dataGridViewCellStyle5;
            this.colFiok.FillWeight = 70F;
            this.colFiok.HeaderText = "App fiók";
            this.colFiok.Name = "colFiok";
            this.colFiok.ReadOnly = true;
            this.colFiok.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHatralek
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colHatralek.DefaultCellStyle = dataGridViewCellStyle6;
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
            this.btnUjDiak.BorderRadius = 8;
            this.btnUjDiak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUjDiak.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnUjDiak.DisabledState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnUjDiak.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnUjDiak.DisabledState.ForeColor = System.Drawing.Color.White;
            this.btnUjDiak.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnUjDiak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUjDiak.ForeColor = System.Drawing.Color.White;
            this.btnUjDiak.Location = new System.Drawing.Point(262, 14);
            this.btnUjDiak.Name = "btnUjDiak";
            this.btnUjDiak.Size = new System.Drawing.Size(100, 36);
            this.btnUjDiak.TabIndex = 1;
            this.btnUjDiak.Text = "+ Új diák";
            this.btnUjDiak.Click += new System.EventHandler(this.btnUjDiak_Click);
            // 
            // txtKereses
            // 
            this.txtKereses.BorderRadius = 8;
            this.txtKereses.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKereses.DefaultText = "";
            this.txtKereses.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtKereses.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtKereses.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKereses.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKereses.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtKereses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKereses.ForeColor = System.Drawing.Color.DimGray;
            this.txtKereses.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtKereses.Location = new System.Drawing.Point(14, 14);
            this.txtKereses.Name = "txtKereses";
            this.txtKereses.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtKereses.PlaceholderText = "Keresés: név, OM, belső kód";
            this.txtKereses.SelectedText = "";
            this.txtKereses.Size = new System.Drawing.Size(240, 36);
            this.txtKereses.TabIndex = 0;
            this.txtKereses.TextChanged += new System.EventHandler(this.txtKereses_TextChanged);
            // 
            // cmsDiak
            // 
            this.cmsDiak.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSzerkesztes,
            this.tssFiok,
            this.tsmiUjJelszo,
            this.tsmiFiok,
            this.toolStripSeparator2,
            this.tsmiArchivalas,
            this.tsmiTorles});
            this.cmsDiak.Name = "cmsDiak";
            this.cmsDiak.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.cmsDiak.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.cmsDiak.RenderStyle.ColorTable = null;
            this.cmsDiak.RenderStyle.RoundedEdges = true;
            this.cmsDiak.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.cmsDiak.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cmsDiak.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.cmsDiak.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.cmsDiak.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.cmsDiak.Size = new System.Drawing.Size(153, 126);
            // 
            // tsmiSzerkesztes
            // 
            this.tsmiSzerkesztes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.tsmiSzerkesztes.Name = "tsmiSzerkesztes";
            this.tsmiSzerkesztes.Size = new System.Drawing.Size(152, 22);
            this.tsmiSzerkesztes.Text = "Szerkesztés…";
            this.tsmiSzerkesztes.Click += new System.EventHandler(this.tsmiSzerkesztes_Click);
            // 
            // tssFiok
            // 
            this.tssFiok.Name = "tssFiok";
            this.tssFiok.Size = new System.Drawing.Size(149, 6);
            // 
            // tsmiUjJelszo
            // 
            this.tsmiUjJelszo.Name = "tsmiUjJelszo";
            this.tsmiUjJelszo.Size = new System.Drawing.Size(152, 22);
            this.tsmiUjJelszo.Text = "Új jelszó…";
            this.tsmiUjJelszo.Click += new System.EventHandler(this.tsmiUjJelszo_Click);
            // 
            // tsmiFiok
            // 
            this.tsmiFiok.Name = "tsmiFiok";
            this.tsmiFiok.Size = new System.Drawing.Size(152, 22);
            this.tsmiFiok.Text = "Fiók letiltása";
            this.tsmiFiok.Click += new System.EventHandler(this.tsmiFiok_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(149, 6);
            // 
            // tsmiArchivalas
            // 
            this.tsmiArchivalas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsmiArchivalas.Name = "tsmiArchivalas";
            this.tsmiArchivalas.Size = new System.Drawing.Size(152, 22);
            this.tsmiArchivalas.Text = "Archiválás…";
            this.tsmiArchivalas.Click += new System.EventHandler(this.tsmiArchivalas_Click);
            // 
            // tsmiTorles
            // 
            this.tsmiTorles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsmiTorles.Name = "tsmiTorles";
            this.tsmiTorles.Size = new System.Drawing.Size(152, 22);
            this.tsmiTorles.Text = "Törlés...";
            this.tsmiTorles.Click += new System.EventHandler(this.tsmiTorles_Click);
            // 
            // cmsOsztaly
            // 
            this.cmsOsztaly.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiOsztalySzerkesztes});
            this.cmsOsztaly.Name = "cmsOsztaly";
            this.cmsOsztaly.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.cmsOsztaly.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.cmsOsztaly.RenderStyle.ColorTable = null;
            this.cmsOsztaly.RenderStyle.RoundedEdges = true;
            this.cmsOsztaly.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.cmsOsztaly.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cmsOsztaly.RenderStyle.SelectionForeColor = System.Drawing.Color.White;
            this.cmsOsztaly.RenderStyle.SeparatorColor = System.Drawing.Color.Gainsboro;
            this.cmsOsztaly.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.cmsOsztaly.Size = new System.Drawing.Size(188, 26);
            // 
            // tsmiOsztalySzerkesztes
            // 
            this.tsmiOsztalySzerkesztes.Name = "tsmiOsztalySzerkesztes";
            this.tsmiOsztalySzerkesztes.Size = new System.Drawing.Size(187, 22);
            this.tsmiOsztalySzerkesztes.Text = "Osztály szerkesztése…";
            this.tsmiOsztalySzerkesztes.Click += new System.EventHandler(this.tsmiOsztalySzerkesztes_Click);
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
        private Guna.UI2.WinForms.Guna2Button btnTanevvaltas;
        private Guna.UI2.WinForms.Guna2Button btnCsvImport;
        private System.Windows.Forms.TableLayoutPanel tlpFo;
        private Guna.UI2.WinForms.Guna2Panel pnlOsztalyok;
        private System.Windows.Forms.Label lblOfo;
        private System.Windows.Forms.TreeView tvOsztalyok;
        private System.Windows.Forms.Label lblOsztalyokCim;
        private Guna.UI2.WinForms.Guna2Panel pnlDiakok;
        private Guna.UI2.WinForms.Guna2Button btnUjDiak;
        private Guna.UI2.WinForms.Guna2TextBox txtKereses;
        private System.Windows.Forms.Label lblDarab;
        private System.Windows.Forms.DataGridView dgvDiakok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFiok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHatralek;
        private System.Windows.Forms.Label lblUres;
        private Guna.UI2.WinForms.Guna2CheckBox chkArchivalt;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip cmsDiak;
        private System.Windows.Forms.ToolStripMenuItem tsmiSzerkesztes;
        private System.Windows.Forms.ToolStripSeparator tssFiok;
        private System.Windows.Forms.ToolStripMenuItem tsmiFiok;
        private System.Windows.Forms.ToolStripMenuItem tsmiArchivalas;
        private Guna.UI2.WinForms.Guna2Button btnUjOsztaly;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip cmsOsztaly;
        private System.Windows.Forms.ToolStripMenuItem tsmiOsztalySzerkesztes;
        private System.Windows.Forms.ToolStripMenuItem tsmiUjJelszo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiTorles;
        private Guna.UI2.WinForms.Guna2Button btnFiokok;
    }
}
