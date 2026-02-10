namespace TestHardLibSad.Views
{
    partial class ViewList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewList));
            this.dtTablaPieces = new System.Windows.Forms.DataGridView();
            this.sadPtrDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previousValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.defaultValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.isValidDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.handleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pieceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.timer_update = new System.Windows.Forms.Timer(this.components);
            this.uiStyleManager1 = new Sunny.UI.UIStyleManager(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmb_Blocks = new Sunny.UI.UIComboBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolConfig = new System.Windows.Forms.ToolStripButton();
            this.sadStart = new System.Windows.Forms.ToolStripButton();
            this.toollabel = new System.Windows.Forms.ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dtTablaPieces)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pieceBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtTablaPieces
            // 
            this.dtTablaPieces.AllowUserToAddRows = false;
            this.dtTablaPieces.AutoGenerateColumns = false;
            this.dtTablaPieces.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtTablaPieces.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.sadPtrDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.previousValueDataGridViewTextBoxColumn,
            this.value,
            this.defaultValueDataGridViewTextBoxColumn,
            this.isValidDataGridViewCheckBoxColumn,
            this.handleDataGridViewTextBoxColumn});
            this.dtTablaPieces.DataSource = this.pieceBindingSource;
            this.dtTablaPieces.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtTablaPieces.Location = new System.Drawing.Point(10, 126);
            this.dtTablaPieces.MultiSelect = false;
            this.dtTablaPieces.Name = "dtTablaPieces";
            this.dtTablaPieces.RowHeadersVisible = false;
            this.dtTablaPieces.RowHeadersWidth = 51;
            this.dtTablaPieces.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dtTablaPieces.RowTemplate.Height = 24;
            this.dtTablaPieces.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dtTablaPieces.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dtTablaPieces.Size = new System.Drawing.Size(499, 637);
            this.dtTablaPieces.TabIndex = 21;
            // 
            // sadPtrDataGridViewTextBoxColumn
            // 
            this.sadPtrDataGridViewTextBoxColumn.DataPropertyName = "SadPtr";
            this.sadPtrDataGridViewTextBoxColumn.HeaderText = "SadPtr";
            this.sadPtrDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sadPtrDataGridViewTextBoxColumn.Name = "sadPtrDataGridViewTextBoxColumn";
            this.sadPtrDataGridViewTextBoxColumn.Visible = false;
            this.sadPtrDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // previousValueDataGridViewTextBoxColumn
            // 
            this.previousValueDataGridViewTextBoxColumn.DataPropertyName = "PreviousValue";
            this.previousValueDataGridViewTextBoxColumn.HeaderText = "PreviousValue";
            this.previousValueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.previousValueDataGridViewTextBoxColumn.Name = "previousValueDataGridViewTextBoxColumn";
            this.previousValueDataGridViewTextBoxColumn.ReadOnly = true;
            this.previousValueDataGridViewTextBoxColumn.Visible = false;
            this.previousValueDataGridViewTextBoxColumn.Width = 125;
            // 
            // value
            // 
            this.value.DataPropertyName = "Value";
            this.value.HeaderText = "Value";
            this.value.MinimumWidth = 6;
            this.value.Name = "value";
            this.value.Width = 125;
            // 
            // defaultValueDataGridViewTextBoxColumn
            // 
            this.defaultValueDataGridViewTextBoxColumn.DataPropertyName = "DefaultValue";
            this.defaultValueDataGridViewTextBoxColumn.HeaderText = "DefaultValue";
            this.defaultValueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.defaultValueDataGridViewTextBoxColumn.Name = "defaultValueDataGridViewTextBoxColumn";
            this.defaultValueDataGridViewTextBoxColumn.ReadOnly = true;
            this.defaultValueDataGridViewTextBoxColumn.Visible = false;
            this.defaultValueDataGridViewTextBoxColumn.Width = 125;
            // 
            // isValidDataGridViewCheckBoxColumn
            // 
            this.isValidDataGridViewCheckBoxColumn.DataPropertyName = "IsValid";
            this.isValidDataGridViewCheckBoxColumn.HeaderText = "IsValid";
            this.isValidDataGridViewCheckBoxColumn.MinimumWidth = 6;
            this.isValidDataGridViewCheckBoxColumn.Name = "isValidDataGridViewCheckBoxColumn";
            this.isValidDataGridViewCheckBoxColumn.ReadOnly = true;
            this.isValidDataGridViewCheckBoxColumn.Visible = false;
            this.isValidDataGridViewCheckBoxColumn.Width = 125;
            // 
            // handleDataGridViewTextBoxColumn
            // 
            this.handleDataGridViewTextBoxColumn.DataPropertyName = "Handle";
            this.handleDataGridViewTextBoxColumn.HeaderText = "Handle";
            this.handleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.handleDataGridViewTextBoxColumn.Name = "handleDataGridViewTextBoxColumn";
            this.handleDataGridViewTextBoxColumn.ReadOnly = true;
            this.handleDataGridViewTextBoxColumn.Visible = false;
            this.handleDataGridViewTextBoxColumn.Width = 125;
            // 
            // pieceBindingSource
            // 
            this.pieceBindingSource.DataSource = typeof(Simpro.Sad.Piece);
            // 
            // timer_update
            // 
            this.timer_update.Interval = 120;
            this.timer_update.Tick += new System.EventHandler(this.timer_update_Tick);
            // 
            // uiStyleManager1
            // 
            this.uiStyleManager1.DPIScale = true;
            this.uiStyleManager1.GlobalFont = true;
            this.uiStyleManager1.GlobalFontName = "Arial";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmb_Blocks);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(10, 65);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.panel1.Size = new System.Drawing.Size(499, 61);
            this.panel1.TabIndex = 23;
            // 
            // cmb_Blocks
            // 
            this.cmb_Blocks.DataSource = null;
            this.cmb_Blocks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmb_Blocks.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cmb_Blocks.Enabled = false;
            this.cmb_Blocks.FillColor = System.Drawing.Color.White;
            this.cmb_Blocks.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmb_Blocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cmb_Blocks.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.cmb_Blocks.ItemRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmb_Blocks.ItemSelectBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmb_Blocks.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmb_Blocks.Location = new System.Drawing.Point(10, 10);
            this.cmb_Blocks.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmb_Blocks.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmb_Blocks.Name = "cmb_Blocks";
            this.cmb_Blocks.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmb_Blocks.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmb_Blocks.ScrollBarBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmb_Blocks.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmb_Blocks.ScrollBarStyleInherited = false;
            this.cmb_Blocks.Size = new System.Drawing.Size(479, 41);
            this.cmb_Blocks.Style = Sunny.UI.UIStyle.Custom;
            this.cmb_Blocks.SymbolSize = 24;
            this.cmb_Blocks.TabIndex = 23;
            this.cmb_Blocks.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmb_Blocks.Watermark = "Selecione un bloque";
            this.cmb_Blocks.SelectedIndexChanged += new System.EventHandler(this.cmb_Blocks_SelectedIndexChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolConfig,
            this.sadStart,
            this.toollabel});
            this.toolStrip1.Location = new System.Drawing.Point(10, 40);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(499, 25);
            this.toolStrip1.TabIndex = 24;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolConfig
            // 
            this.toolConfig.BackColor = System.Drawing.Color.White;
            this.toolConfig.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolConfig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.toolConfig.Image = global::TestHardLibSad.Properties.Resources.automatic_48px1;
            this.toolConfig.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolConfig.Name = "toolConfig";
            this.toolConfig.Size = new System.Drawing.Size(23, 22);
            this.toolConfig.Text = "Configuracion";
            this.toolConfig.Click += new System.EventHandler(this.toolConfig_Click);
            // 
            // sadStart
            // 
            this.sadStart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sadStart.Image = global::TestHardLibSad.Properties.Resources.electronics_48px;
            this.sadStart.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.sadStart.Name = "sadStart";
            this.sadStart.Size = new System.Drawing.Size(23, 22);
            this.sadStart.ToolTipText = "Conectar SAD";
            this.sadStart.Click += new System.EventHandler(this.sadStart_Click);
            // 
            // toollabel
            // 
            this.toollabel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toollabel.ForeColor = System.Drawing.Color.Red;
            this.toollabel.Name = "toollabel";
            this.toollabel.Size = new System.Drawing.Size(82, 22);
            this.toollabel.Text = "Desconectado";
            // 
            // ViewList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(519, 773);
            this.ControlBoxFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.Controls.Add(this.dtTablaPieces);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip1);
            this.ExtendBox = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(519, 773);
            this.Name = "ViewList";
            this.Padding = new System.Windows.Forms.Padding(10, 40, 10, 10);
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ShowRect = false;
            this.ShowTitleIcon = true;
            this.Style = Sunny.UI.UIStyle.Custom;
            this.Text = "List  DAQ";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 330, 571);
            this.Load += new System.EventHandler(this.ViewList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtTablaPieces)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pieceBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtTablaPieces;
        private System.Windows.Forms.BindingSource pieceBindingSource;
        private System.Windows.Forms.Timer timer_update;
        private System.Windows.Forms.DataGridViewTextBoxColumn sadPtrDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn previousValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn value;
        private System.Windows.Forms.DataGridViewTextBoxColumn defaultValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isValidDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn handleDataGridViewTextBoxColumn;
        private Sunny.UI.UIStyleManager uiStyleManager1;
        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UIComboBox cmb_Blocks;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolConfig;
        private System.Windows.Forms.ToolStripButton toolIniciar;
        private System.Windows.Forms.ToolStripButton sadStart;
        private System.Windows.Forms.ToolStripLabel toollabel;
    }
}