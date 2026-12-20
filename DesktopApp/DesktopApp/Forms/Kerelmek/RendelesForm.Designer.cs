namespace DesktopApp.Forms
{
    partial class RendelesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RendelesForm));
            System.Windows.Forms.DataGridViewCellStyle dgvSorokFejlec = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dgvSorokCella = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colTargyStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colValtozatStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colArStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colMaxStilus = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle colDbStilus = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCim = new System.Windows.Forms.Label();
            this.lblDiak = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvSorok = new System.Windows.Forms.DataGridView();
            this.lblOsszesen = new System.Windows.Forms.Label();
            this.lblFizetve = new System.Windows.Forms.Label();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMegse = new System.Windows.Forms.Button();
            this.btnMentes = new System.Windows.Forms.Button();
            this.colTargy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValtozat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDb = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorok)).BeginInit();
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
            this.lblCim.Text = "Rendelés rögzítése";
            // 
            // lblDiak
            // 
            this.lblDiak.AutoSize = true;
            this.lblDiak.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDiak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDiak.Location = new System.Drawing.Point(24, 58);
            this.lblDiak.Name = "lblDiak";
            this.lblDiak.TabIndex = 1;
            this.lblDiak.Text = "Diák neve · osztály";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblInfo.Location = new System.Drawing.Point(24, 82);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "A darabszámot a Darab oszlopba írd. A 0 darabos sorok nem kerülnek a rendelésbe.";
            // 
            // dgvSorok
            // 
            this.dgvSorok.AllowUserToAddRows = false;
            this.dgvSorok.AllowUserToDeleteRows = false;
            this.dgvSorok.AllowUserToResizeRows = false;
            this.dgvSorok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSorok.BackgroundColor = System.Drawing.Color.White;
            this.dgvSorok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSorok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSorok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgvSorokFejlec.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvSorokFejlec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dgvSorokFejlec.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dgvSorokFejlec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dgvSorokFejlec.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvSorokFejlec.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dgvSorokFejlec.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dgvSorokFejlec.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSorok.ColumnHeadersDefaultCellStyle = dgvSorokFejlec;
            this.dgvSorok.ColumnHeadersHeight = 34;
            this.dgvSorok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSorok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTargy,
            this.colValtozat,
            this.colAr,
            this.colMax,
            this.colDb});
            dgvSorokCella.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dgvSorokCella.BackColor = System.Drawing.SystemColors.Window;
            dgvSorokCella.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dgvSorokCella.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dgvSorokCella.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dgvSorokCella.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dgvSorokCella.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dgvSorokCella.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSorok.DefaultCellStyle = dgvSorokCella;
            this.dgvSorok.EnableHeadersVisualStyles = false;
            this.dgvSorok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvSorok.Location = new System.Drawing.Point(24, 112);
            this.dgvSorok.MultiSelect = false;
            this.dgvSorok.Name = "dgvSorok";
            this.dgvSorok.ReadOnly = false;
            this.dgvSorok.RowHeadersVisible = false;
            this.dgvSorok.RowTemplate.Height = 30;
            this.dgvSorok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvSorok.Size = new System.Drawing.Size(492, 300);
            this.dgvSorok.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSorok_CellValueChanged);
            // 
            // lblOsszesen
            // 
            this.lblOsszesen.AutoSize = true;
            this.lblOsszesen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblOsszesen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblOsszesen.Location = new System.Drawing.Point(24, 424);
            this.lblOsszesen.Name = "lblOsszesen";
            this.lblOsszesen.TabIndex = 4;
            this.lblOsszesen.Text = "Összesen: 0 Ft";
            // 
            // lblFizetve
            // 
            this.lblFizetve.AutoSize = true;
            this.lblFizetve.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFizetve.Location = new System.Drawing.Point(24, 448);
            this.lblFizetve.Name = "lblFizetve";
            this.lblFizetve.TabIndex = 5;
            this.lblFizetve.Text = "Eddig befizetve: 0 Ft";
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 472);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(492, 36);
            this.lblHiba.TabIndex = 6;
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
            this.btnMegse.Location = new System.Drawing.Point(288, 520);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 7;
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
            this.btnMentes.Location = new System.Drawing.Point(406, 520);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(110, 36);
            this.btnMentes.TabIndex = 8;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.UseVisualStyleBackColor = false;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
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
            // colValtozat
            // 
            colValtozatStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colValtozat.DefaultCellStyle = colValtozatStilus;
            this.colValtozat.FillWeight = 60F;
            this.colValtozat.HeaderText = "Változat";
            this.colValtozat.Name = "colValtozat";
            this.colValtozat.ReadOnly = true;
            this.colValtozat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAr
            // 
            colArStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAr.DefaultCellStyle = colArStilus;
            this.colAr.FillWeight = 70F;
            this.colAr.HeaderText = "Egységár";
            this.colAr.Name = "colAr";
            this.colAr.ReadOnly = true;
            this.colAr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAr.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colMax
            // 
            colMaxStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colMax.DefaultCellStyle = colMaxStilus;
            this.colMax.FillWeight = 50F;
            this.colMax.HeaderText = "Max. db";
            this.colMax.Name = "colMax";
            this.colMax.ReadOnly = true;
            this.colMax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colMax.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colDb
            // 
            colDbStilus.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDb.DefaultCellStyle = colDbStilus;
            this.colDb.FillWeight = 50F;
            this.colDb.HeaderText = "Darab";
            this.colDb.Name = "colDb";
            this.colDb.ReadOnly = false;
            this.colDb.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDb.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // RendelesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(540, 580);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.lblFizetve);
            this.Controls.Add(this.lblOsszesen);
            this.Controls.Add(this.dgvSorok);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblDiak);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RendelesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Rendelés rögzítése";
            this.Load += new System.EventHandler(this.RendelesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorok)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblDiak;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvSorok;
        private System.Windows.Forms.Label lblOsszesen;
        private System.Windows.Forms.Label lblFizetve;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTargy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValtozat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAr;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDb;
    }
}
