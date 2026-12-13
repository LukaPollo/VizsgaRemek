namespace DesktopApp.Forms
{
    partial class CsvImportForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CsvImportForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblLeiras = new System.Windows.Forms.Label();
            this.btnFajl = new Guna.UI2.WinForms.Guna2Button();
            this.lblFajl = new System.Windows.Forms.Label();
            this.btnMinta = new Guna.UI2.WinForms.Guna2Button();
            this.dgvElonezet = new System.Windows.Forms.DataGridView();
            this.colSor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOsztaly = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEredmeny = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblOsszegzes = new System.Windows.Forms.Label();
            this.btnMegse = new Guna.UI2.WinForms.Guna2Button();
            this.btnImport = new Guna.UI2.WinForms.Guna2Button();
            this.ofdCsv = new System.Windows.Forms.OpenFileDialog();
            this.sfdMinta = new System.Windows.Forms.SaveFileDialog();
            this.ttSugo = new System.Windows.Forms.ToolTip(this.components);
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvElonezet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(185, 25);
            this.lblCim.TabIndex = 1;
            this.lblCim.Text = "Diákok importálása";
            // 
            // lblLeiras
            // 
            this.lblLeiras.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLeiras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblLeiras.Location = new System.Drawing.Point(24, 56);
            this.lblLeiras.Name = "lblLeiras";
            this.lblLeiras.Size = new System.Drawing.Size(526, 20);
            this.lblLeiras.TabIndex = 8;
            this.lblLeiras.Text = "A CSV fájl soronként egy diákot tartalmazzon: név; OM-azonosító; osztály. Az első" +
    " sor lehet fejléc.";
            this.lblLeiras.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnFajl
            // 
            this.btnFajl.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnFajl.BorderRadius = 8;
            this.btnFajl.BorderThickness = 1;
            this.btnFajl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFajl.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFajl.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnFajl.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnFajl.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnFajl.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnFajl.FillColor = System.Drawing.Color.White;
            this.btnFajl.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFajl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFajl.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnFajl.Location = new System.Drawing.Point(24, 104);
            this.btnFajl.Margin = new System.Windows.Forms.Padding(0);
            this.btnFajl.Name = "btnFajl";
            this.btnFajl.Size = new System.Drawing.Size(160, 36);
            this.btnFajl.TabIndex = 13;
            this.btnFajl.Text = "Fájl kiválasztása…";
            this.btnFajl.Click += new System.EventHandler(this.btnFajl_Click);
            // 
            // lblFajl
            // 
            this.lblFajl.AutoSize = true;
            this.lblFajl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFajl.Location = new System.Drawing.Point(196, 114);
            this.lblFajl.Name = "lblFajl";
            this.lblFajl.Size = new System.Drawing.Size(115, 15);
            this.lblFajl.TabIndex = 14;
            this.lblFajl.Text = "Nincs kiválasztva fájl";
            // 
            // btnMinta
            // 
            this.btnMinta.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMinta.BorderRadius = 8;
            this.btnMinta.BorderThickness = 1;
            this.btnMinta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinta.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMinta.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMinta.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMinta.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMinta.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMinta.FillColor = System.Drawing.Color.White;
            this.btnMinta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMinta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMinta.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMinta.Location = new System.Drawing.Point(769, 104);
            this.btnMinta.Margin = new System.Windows.Forms.Padding(0);
            this.btnMinta.Name = "btnMinta";
            this.btnMinta.Size = new System.Drawing.Size(140, 36);
            this.btnMinta.TabIndex = 15;
            this.btnMinta.Text = "Minta letöltése";
            this.btnMinta.Click += new System.EventHandler(this.btnMinta_Click);
            // 
            // dgvElonezet
            // 
            this.dgvElonezet.AllowUserToAddRows = false;
            this.dgvElonezet.AllowUserToResizeRows = false;
            this.dgvElonezet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvElonezet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvElonezet.BackgroundColor = System.Drawing.Color.White;
            this.dgvElonezet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvElonezet.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvElonezet.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvElonezet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvElonezet.ColumnHeadersHeight = 36;
            this.dgvElonezet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvElonezet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSor,
            this.colNev,
            this.colOm,
            this.colOsztaly,
            this.colEredmeny});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvElonezet.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvElonezet.EnableHeadersVisualStyles = false;
            this.dgvElonezet.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvElonezet.Location = new System.Drawing.Point(24, 152);
            this.dgvElonezet.MultiSelect = false;
            this.dgvElonezet.Name = "dgvElonezet";
            this.dgvElonezet.ReadOnly = true;
            this.dgvElonezet.RowHeadersVisible = false;
            this.dgvElonezet.RowTemplate.Height = 34;
            this.dgvElonezet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvElonezet.Size = new System.Drawing.Size(885, 300);
            this.dgvElonezet.TabIndex = 16;
            this.dgvElonezet.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvElonezet_CellFormatting);
            // 
            // colSor
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSor.DefaultCellStyle = dataGridViewCellStyle2;
            this.colSor.FillWeight = 40F;
            this.colSor.HeaderText = "Sor";
            this.colSor.Name = "colSor";
            this.colSor.ReadOnly = true;
            this.colSor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNev
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNev.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNev.FillWeight = 150F;
            this.colNev.HeaderText = "Név";
            this.colNev.Name = "colNev";
            this.colNev.ReadOnly = true;
            this.colNev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colOm
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colOm.DefaultCellStyle = dataGridViewCellStyle4;
            this.colOm.FillWeight = 110F;
            this.colOm.HeaderText = "OM-azonosító";
            this.colOm.Name = "colOm";
            this.colOm.ReadOnly = true;
            this.colOm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colOsztaly
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colOsztaly.DefaultCellStyle = dataGridViewCellStyle5;
            this.colOsztaly.FillWeight = 70F;
            this.colOsztaly.HeaderText = "Osztály";
            this.colOsztaly.Name = "colOsztaly";
            this.colOsztaly.ReadOnly = true;
            this.colOsztaly.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colEredmeny
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colEredmeny.DefaultCellStyle = dataGridViewCellStyle6;
            this.colEredmeny.FillWeight = 160F;
            this.colEredmeny.HeaderText = "Eredmény";
            this.colEredmeny.Name = "colEredmeny";
            this.colEredmeny.ReadOnly = true;
            this.colEredmeny.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblOsszegzes
            // 
            this.lblOsszegzes.AutoSize = true;
            this.lblOsszegzes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblOsszegzes.Location = new System.Drawing.Point(24, 462);
            this.lblOsszegzes.Name = "lblOsszegzes";
            this.lblOsszegzes.Size = new System.Drawing.Size(157, 15);
            this.lblOsszegzes.TabIndex = 17;
            this.lblOsszegzes.Text = "28 sor · 25 felvehető · 3 hibás";
            // 
            // btnMegse
            // 
            this.btnMegse.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.BorderRadius = 8;
            this.btnMegse.BorderThickness = 1;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMegse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMegse.FillColor = System.Drawing.Color.White;
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.Location = new System.Drawing.Point(660, 474);
            this.btnMegse.Margin = new System.Windows.Forms.Padding(0);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 18;
            this.btnMegse.Text = "Mégse";
            // 
            // btnImport
            // 
            this.btnImport.BorderRadius = 8;
            this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnImport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnImport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnImport.DisabledState.ForeColor = System.Drawing.Color.White;
            this.btnImport.Enabled = false;
            this.btnImport.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(789, 474);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(120, 36);
            this.btnImport.TabIndex = 24;
            this.btnImport.Text = "Importálás";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // ofdCsv
            // 
            this.ofdCsv.FileName = "openFileDialog1";
            this.ofdCsv.Filter = "CSV fájl (*.csv)|*.csv";
            this.ofdCsv.Title = "CSV fájl kiválasztása";
            // 
            // sfdMinta
            // 
            this.sfdMinta.FileName = "diakok_minta.csv";
            this.sfdMinta.Filter = "CSV fájl (*.csv)|*.csv";
            this.sfdMinta.Title = "Minta mentése";
            // 
            // ttSugo
            // 
            this.ttSugo.AutoPopDelay = 20000;
            this.ttSugo.InitialDelay = 200;
            this.ttSugo.ReshowDelay = 100;
            this.ttSugo.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.ttSugo.ToolTipTitle = "A CSV fájl formátuma";
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(556, 56);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(20, 20);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 26;
            this.guna2CirclePictureBox1.TabStop = false;
            this.ttSugo.SetToolTip(this.guna2CirclePictureBox1, resources.GetString("guna2CirclePictureBox1.ToolTip"));
            // 
            // CsvImportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(933, 519);
            this.Controls.Add(this.guna2CirclePictureBox1);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblOsszegzes);
            this.Controls.Add(this.dgvElonezet);
            this.Controls.Add(this.btnMinta);
            this.Controls.Add(this.lblFajl);
            this.Controls.Add(this.btnFajl);
            this.Controls.Add(this.lblLeiras);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CsvImportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Diákok importálása";
            this.Load += new System.EventHandler(this.CsvImportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvElonezet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblLeiras;
        private Guna.UI2.WinForms.Guna2Button btnFajl;
        private System.Windows.Forms.Label lblFajl;
        private Guna.UI2.WinForms.Guna2Button btnMinta;
        private System.Windows.Forms.DataGridView dgvElonezet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOsztaly;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEredmeny;
        private System.Windows.Forms.Label lblOsszegzes;
        private Guna.UI2.WinForms.Guna2Button btnMegse;
        private Guna.UI2.WinForms.Guna2Button btnImport;
        private System.Windows.Forms.OpenFileDialog ofdCsv;
        private System.Windows.Forms.SaveFileDialog sfdMinta;
        private System.Windows.Forms.ToolTip ttSugo;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
    }
}