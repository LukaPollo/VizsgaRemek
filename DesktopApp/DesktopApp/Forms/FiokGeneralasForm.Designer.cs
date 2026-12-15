namespace DesktopApp.Forms
{
    partial class FiokGeneralasForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FiokGeneralasForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvKodok = new System.Windows.Forms.DataGridView();
            this.lblFigyelmeztetes = new System.Windows.Forms.Label();
            this.btnGeneralas = new Guna.UI2.WinForms.Guna2Button();
            this.btnNyomtatas = new Guna.UI2.WinForms.Guna2Button();
            this.btnBezaras = new Guna.UI2.WinForms.Guna2Button();
            this.colNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMeghivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colErvenyes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pdLapok = new System.Drawing.Printing.PrintDocument();
            this.ppdElonezet = new System.Windows.Forms.PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKodok)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(173, 25);
            this.lblCim.TabIndex = 2;
            this.lblCim.Text = "Fiókok generálása";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo.Location = new System.Drawing.Point(24, 56);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(220, 17);
            this.lblInfo.TabIndex = 9;
            this.lblInfo.Text = "9.A · 4 diáknak még nincs app fiókja.";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvKodok
            // 
            this.dgvKodok.AllowUserToAddRows = false;
            this.dgvKodok.AllowUserToDeleteRows = false;
            this.dgvKodok.AllowUserToResizeRows = false;
            this.dgvKodok.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKodok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKodok.BackgroundColor = System.Drawing.Color.White;
            this.dgvKodok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKodok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKodok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKodok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKodok.ColumnHeadersHeight = 36;
            this.dgvKodok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvKodok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNev,
            this.colKod,
            this.colMeghivo,
            this.colErvenyes});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKodok.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvKodok.EnableHeadersVisualStyles = false;
            this.dgvKodok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvKodok.Location = new System.Drawing.Point(24, 92);
            this.dgvKodok.MultiSelect = false;
            this.dgvKodok.Name = "dgvKodok";
            this.dgvKodok.ReadOnly = true;
            this.dgvKodok.RowHeadersVisible = false;
            this.dgvKodok.RowTemplate.Height = 34;
            this.dgvKodok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKodok.Size = new System.Drawing.Size(885, 300);
            this.dgvKodok.TabIndex = 17;
            // 
            // lblFigyelmeztetes
            // 
            this.lblFigyelmeztetes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblFigyelmeztetes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblFigyelmeztetes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblFigyelmeztetes.Location = new System.Drawing.Point(24, 402);
            this.lblFigyelmeztetes.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblFigyelmeztetes.Name = "lblFigyelmeztetes";
            this.lblFigyelmeztetes.Size = new System.Drawing.Size(885, 36);
            this.lblFigyelmeztetes.TabIndex = 18;
            this.lblFigyelmeztetes.Text = "A kódok csak most látszanak. Nyomtasd ki őket, mielőtt bezárod az ablakot.";
            this.lblFigyelmeztetes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFigyelmeztetes.Visible = false;
            // 
            // btnGeneralas
            // 
            this.btnGeneralas.BorderRadius = 8;
            this.btnGeneralas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeneralas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGeneralas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGeneralas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(197)))), ((int)(((byte)(240)))));
            this.btnGeneralas.DisabledState.ForeColor = System.Drawing.Color.White;
            this.btnGeneralas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnGeneralas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGeneralas.ForeColor = System.Drawing.Color.White;
            this.btnGeneralas.Location = new System.Drawing.Point(24, 471);
            this.btnGeneralas.Name = "btnGeneralas";
            this.btnGeneralas.Size = new System.Drawing.Size(150, 36);
            this.btnGeneralas.TabIndex = 25;
            this.btnGeneralas.Text = "Kódok generálása";
            this.btnGeneralas.Click += new System.EventHandler(this.btnGeneralas_Click);
            // 
            // btnNyomtatas
            // 
            this.btnNyomtatas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnNyomtatas.BorderRadius = 8;
            this.btnNyomtatas.BorderThickness = 1;
            this.btnNyomtatas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNyomtatas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNyomtatas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNyomtatas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNyomtatas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNyomtatas.Enabled = false;
            this.btnNyomtatas.FillColor = System.Drawing.Color.White;
            this.btnNyomtatas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNyomtatas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNyomtatas.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnNyomtatas.Location = new System.Drawing.Point(189, 471);
            this.btnNyomtatas.Margin = new System.Windows.Forms.Padding(0);
            this.btnNyomtatas.Name = "btnNyomtatas";
            this.btnNyomtatas.Size = new System.Drawing.Size(120, 36);
            this.btnNyomtatas.TabIndex = 26;
            this.btnNyomtatas.Text = "Nyomtatás…";
            this.btnNyomtatas.Click += new System.EventHandler(this.btnNyomtatas_Click);
            // 
            // btnBezaras
            // 
            this.btnBezaras.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnBezaras.BorderRadius = 8;
            this.btnBezaras.BorderThickness = 1;
            this.btnBezaras.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBezaras.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnBezaras.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBezaras.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBezaras.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBezaras.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBezaras.FillColor = System.Drawing.Color.White;
            this.btnBezaras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBezaras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnBezaras.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnBezaras.Location = new System.Drawing.Point(799, 471);
            this.btnBezaras.Margin = new System.Windows.Forms.Padding(0);
            this.btnBezaras.Name = "btnBezaras";
            this.btnBezaras.Size = new System.Drawing.Size(110, 36);
            this.btnBezaras.TabIndex = 27;
            this.btnBezaras.Text = "Bezárás";
            // 
            // colNev
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colNev.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNev.FillWeight = 160F;
            this.colNev.HeaderText = "Név";
            this.colNev.Name = "colNev";
            this.colNev.ReadOnly = true;
            // 
            // colKod
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colKod.DefaultCellStyle = dataGridViewCellStyle3;
            this.colKod.FillWeight = 90F;
            this.colKod.HeaderText = "Belső kód";
            this.colKod.Name = "colKod";
            this.colKod.ReadOnly = true;
            // 
            // colMeghivo
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.colMeghivo.DefaultCellStyle = dataGridViewCellStyle4;
            this.colMeghivo.FillWeight = 110F;
            this.colMeghivo.HeaderText = "Meghívókód";
            this.colMeghivo.Name = "colMeghivo";
            this.colMeghivo.ReadOnly = true;
            // 
            // colErvenyes
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colErvenyes.DefaultCellStyle = dataGridViewCellStyle5;
            this.colErvenyes.HeaderText = "Érvényes eddig";
            this.colErvenyes.Name = "colErvenyes";
            this.colErvenyes.ReadOnly = true;
            // 
            // pdLapok
            // 
            this.pdLapok.DocumentName = "Belépési lapok";
            this.pdLapok.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.pdLapok_BeginPrint);
            this.pdLapok.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pdLapok_PrintPage);
            // 
            // ppdElonezet
            // 
            this.ppdElonezet.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.ppdElonezet.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.ppdElonezet.ClientSize = new System.Drawing.Size(400, 300);
            this.ppdElonezet.Document = this.pdLapok;
            this.ppdElonezet.Enabled = true;
            this.ppdElonezet.Icon = ((System.Drawing.Icon)(resources.GetObject("ppdElonezet.Icon")));
            this.ppdElonezet.Name = "ppdElonezet";
            this.ppdElonezet.Visible = false;
            // 
            // FiokGeneralasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnBezaras;
            this.ClientSize = new System.Drawing.Size(933, 519);
            this.Controls.Add(this.btnBezaras);
            this.Controls.Add(this.btnNyomtatas);
            this.Controls.Add(this.btnGeneralas);
            this.Controls.Add(this.lblFigyelmeztetes);
            this.Controls.Add(this.dgvKodok);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FiokGeneralasForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Fiókok generálása";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FiokGeneralasForm_FormClosing);
            this.Load += new System.EventHandler(this.FiokGeneralasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKodok)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvKodok;
        private System.Windows.Forms.Label lblFigyelmeztetes;
        private Guna.UI2.WinForms.Guna2Button btnGeneralas;
        private Guna.UI2.WinForms.Guna2Button btnNyomtatas;
        private Guna.UI2.WinForms.Guna2Button btnBezaras;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMeghivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colErvenyes;
        private System.Drawing.Printing.PrintDocument pdLapok;
        private System.Windows.Forms.PrintPreviewDialog ppdElonezet;
    }
}