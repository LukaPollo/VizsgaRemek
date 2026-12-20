namespace DesktopApp.Forms
{
    partial class KatalogusForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KatalogusForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblAlcim = new System.Windows.Forms.Label();
            this.txtKereses = new System.Windows.Forms.TextBox();
            this.chkKivezetettek = new System.Windows.Forms.CheckBox();
            this.btnUjTargy = new System.Windows.Forms.Button();
            this.dgvTermekek = new System.Windows.Forms.DataGridView();
            this.colNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValtozatok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKaucio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAllapot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblUres = new System.Windows.Forms.Label();
            this.btnBezaras = new System.Windows.Forms.Button();
            this.cmsTermek = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiSzerkesztes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiKivezetes = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiVisszaallitas = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTermekek)).BeginInit();
            this.cmsTermek.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(148, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Tárgykatalógus";
            // 
            // lblAlcim
            // 
            this.lblAlcim.AutoSize = true;
            this.lblAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAlcim.Location = new System.Drawing.Point(24, 56);
            this.lblAlcim.Name = "lblAlcim";
            this.lblAlcim.Size = new System.Drawing.Size(300, 15);
            this.lblAlcim.TabIndex = 1;
            this.lblAlcim.Text = "A rendelési és kauciós kérelmekben választható tárgyak.";
            // 
            // txtKereses
            // 
            this.txtKereses.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKereses.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKereses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtKereses.Location = new System.Drawing.Point(24, 88);
            this.txtKereses.MaxLength = 60;
            this.txtKereses.Name = "txtKereses";
            this.txtKereses.Size = new System.Drawing.Size(260, 23);
            this.txtKereses.TabIndex = 2;
            this.txtKereses.TextChanged += new System.EventHandler(this.txtKereses_TextChanged);
            // 
            // chkKivezetettek
            // 
            this.chkKivezetettek.AutoSize = true;
            this.chkKivezetettek.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkKivezetettek.Location = new System.Drawing.Point(300, 92);
            this.chkKivezetettek.Name = "chkKivezetettek";
            this.chkKivezetettek.Size = new System.Drawing.Size(130, 19);
            this.chkKivezetettek.TabIndex = 3;
            this.chkKivezetettek.Text = "Kivezetett tárgyak is";
            this.chkKivezetettek.UseVisualStyleBackColor = true;
            this.chkKivezetettek.CheckedChanged += new System.EventHandler(this.chkKivezetettek_CheckedChanged);
            // 
            // btnUjTargy
            // 
            this.btnUjTargy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnUjTargy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUjTargy.FlatAppearance.BorderSize = 0;
            this.btnUjTargy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUjTargy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUjTargy.ForeColor = System.Drawing.Color.White;
            this.btnUjTargy.Location = new System.Drawing.Point(576, 88);
            this.btnUjTargy.Name = "btnUjTargy";
            this.btnUjTargy.Size = new System.Drawing.Size(120, 36);
            this.btnUjTargy.TabIndex = 4;
            this.btnUjTargy.Text = "+ Új tárgy";
            this.btnUjTargy.UseVisualStyleBackColor = false;
            this.btnUjTargy.Click += new System.EventHandler(this.btnUjTargy_Click);
            // 
            // dgvTermekek
            // 
            this.dgvTermekek.AllowUserToAddRows = false;
            this.dgvTermekek.AllowUserToDeleteRows = false;
            this.dgvTermekek.AllowUserToResizeRows = false;
            this.dgvTermekek.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTermekek.BackgroundColor = System.Drawing.Color.White;
            this.dgvTermekek.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTermekek.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTermekek.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTermekek.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTermekek.ColumnHeadersHeight = 34;
            this.dgvTermekek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTermekek.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNev,
            this.colKategoria,
            this.colAr,
            this.colValtozatok,
            this.colKaucio,
            this.colAllapot});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTermekek.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvTermekek.EnableHeadersVisualStyles = false;
            this.dgvTermekek.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvTermekek.Location = new System.Drawing.Point(24, 140);
            this.dgvTermekek.MultiSelect = false;
            this.dgvTermekek.Name = "dgvTermekek";
            this.dgvTermekek.ReadOnly = true;
            this.dgvTermekek.RowHeadersVisible = false;
            this.dgvTermekek.RowTemplate.Height = 30;
            this.dgvTermekek.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTermekek.Size = new System.Drawing.Size(672, 340);
            this.dgvTermekek.TabIndex = 8;
            this.dgvTermekek.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTermekek_CellDoubleClick);
            this.dgvTermekek.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTermekek_CellFormatting);
            this.dgvTermekek.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvTermekek_CellMouseDown);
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
            // colKategoria
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colKategoria.DefaultCellStyle = dataGridViewCellStyle3;
            this.colKategoria.FillWeight = 90F;
            this.colKategoria.HeaderText = "Kategória";
            this.colKategoria.Name = "colKategoria";
            this.colKategoria.ReadOnly = true;
            this.colKategoria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAr
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAr.DefaultCellStyle = dataGridViewCellStyle4;
            this.colAr.FillWeight = 70F;
            this.colAr.HeaderText = "Alapár";
            this.colAr.Name = "colAr";
            this.colAr.ReadOnly = true;
            this.colAr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colValtozatok
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colValtozatok.DefaultCellStyle = dataGridViewCellStyle5;
            this.colValtozatok.FillWeight = 150F;
            this.colValtozatok.HeaderText = "Változatok";
            this.colValtozatok.Name = "colValtozatok";
            this.colValtozatok.ReadOnly = true;
            this.colValtozatok.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colKaucio
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colKaucio.DefaultCellStyle = dataGridViewCellStyle6;
            this.colKaucio.FillWeight = 70F;
            this.colKaucio.HeaderText = "Kaució";
            this.colKaucio.Name = "colKaucio";
            this.colKaucio.ReadOnly = true;
            this.colKaucio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAllapot
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colAllapot.DefaultCellStyle = dataGridViewCellStyle7;
            this.colAllapot.FillWeight = 70F;
            this.colAllapot.HeaderText = "Állapot";
            this.colAllapot.Name = "colAllapot";
            this.colAllapot.ReadOnly = true;
            this.colAllapot.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblUres
            // 
            this.lblUres.BackColor = System.Drawing.Color.White;
            this.lblUres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblUres.Location = new System.Drawing.Point(25, 190);
            this.lblUres.Name = "lblUres";
            this.lblUres.Size = new System.Drawing.Size(670, 120);
            this.lblUres.TabIndex = 6;
            this.lblUres.Text = "Még nincs tárgy a katalógusban.";
            this.lblUres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUres.Visible = false;
            // 
            // btnBezaras
            // 
            this.btnBezaras.BackColor = System.Drawing.Color.White;
            this.btnBezaras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBezaras.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBezaras.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnBezaras.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnBezaras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBezaras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBezaras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnBezaras.Location = new System.Drawing.Point(586, 500);
            this.btnBezaras.Name = "btnBezaras";
            this.btnBezaras.Size = new System.Drawing.Size(110, 36);
            this.btnBezaras.TabIndex = 7;
            this.btnBezaras.Text = "Bezárás";
            this.btnBezaras.UseVisualStyleBackColor = false;
            // 
            // cmsTermek
            // 
            this.cmsTermek.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSzerkesztes,
            this.tsmiKivezetes,
            this.tsmiVisszaallitas});
            this.cmsTermek.Name = "cmsTermek";
            this.cmsTermek.Size = new System.Drawing.Size(153, 70);
            // 
            // tsmiSzerkesztes
            // 
            this.tsmiSzerkesztes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.tsmiSzerkesztes.Name = "tsmiSzerkesztes";
            this.tsmiSzerkesztes.Size = new System.Drawing.Size(152, 22);
            this.tsmiSzerkesztes.Text = "Szerkesztés…";
            this.tsmiSzerkesztes.Click += new System.EventHandler(this.tsmiSzerkesztes_Click);
            // 
            // tsmiKivezetes
            // 
            this.tsmiKivezetes.Name = "tsmiKivezetes";
            this.tsmiKivezetes.Size = new System.Drawing.Size(152, 22);
            this.tsmiKivezetes.Text = "Kivezetés";
            this.tsmiKivezetes.Click += new System.EventHandler(this.tsmiKivezetes_Click);
            // 
            // tsmiVisszaallitas
            // 
            this.tsmiVisszaallitas.Name = "tsmiVisszaallitas";
            this.tsmiVisszaallitas.Size = new System.Drawing.Size(152, 22);
            this.tsmiVisszaallitas.Text = "Visszaállítás";
            this.tsmiVisszaallitas.Click += new System.EventHandler(this.tsmiVisszaallitas_Click);
            // 
            // KatalogusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnBezaras;
            this.ClientSize = new System.Drawing.Size(720, 560);
            this.Controls.Add(this.btnBezaras);
            this.Controls.Add(this.lblUres);
            this.Controls.Add(this.dgvTermekek);
            this.Controls.Add(this.btnUjTargy);
            this.Controls.Add(this.chkKivezetettek);
            this.Controls.Add(this.txtKereses);
            this.Controls.Add(this.lblAlcim);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KatalogusForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tárgykatalógus";
            this.Load += new System.EventHandler(this.KatalogusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTermekek)).EndInit();
            this.cmsTermek.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblAlcim;
        private System.Windows.Forms.TextBox txtKereses;
        private System.Windows.Forms.CheckBox chkKivezetettek;
        private System.Windows.Forms.Button btnUjTargy;
        private System.Windows.Forms.DataGridView dgvTermekek;
        private System.Windows.Forms.Label lblUres;
        private System.Windows.Forms.Button btnBezaras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValtozatok;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKaucio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAllapot;
        private System.Windows.Forms.ContextMenuStrip cmsTermek;
        private System.Windows.Forms.ToolStripMenuItem tsmiSzerkesztes;
        private System.Windows.Forms.ToolStripMenuItem tsmiKivezetes;
        private System.Windows.Forms.ToolStripMenuItem tsmiVisszaallitas;
    }
}
