namespace TestHardLibSad.Views
{
    partial class ConfigViews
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigViews));
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.directFileHRL = new Sunny.UI.UITextBox();
            this.directFileGHT = new Sunny.UI.UITextBox();
            this.btnSave = new Sunny.UI.UISymbolButton();
            this.panelCOM = new System.Windows.Forms.Panel();
            this.txtRate = new Sunny.UI.UITextBox();
            this.cmbPorts = new Sunny.UI.UIComboBox();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.rbCOM = new Sunny.UI.UIRadioButton();
            this.rbTCP = new Sunny.UI.UIRadioButton();
            this.panelTCP = new System.Windows.Forms.Panel();
            this.txtPortTcp = new Sunny.UI.UITextBox();
            this.txtIpTcp = new Sunny.UI.UITextBox();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.labelIPTCP = new Sunny.UI.UILabel();
            this.toolStripContainer1 = new System.Windows.Forms.ToolStripContainer();
            this.panelCOM.SuspendLayout();
            this.panelTCP.SuspendLayout();
            this.toolStripContainer1.ContentPanel.SuspendLayout();
            this.toolStripContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(21, 191);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(100, 23);
            this.uiLabel3.TabIndex = 4;
            this.uiLabel3.Text = "DataBase";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // directFileHRL
            // 
            this.directFileHRL.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileHRL.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.directFileHRL.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.directFileHRL.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileHRL.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.directFileHRL.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.directFileHRL.ButtonStyleInherited = false;
            this.directFileHRL.ButtonSymbol = 61564;
            this.directFileHRL.ButtonWidth = 50;
            this.directFileHRL.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.directFileHRL.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.directFileHRL.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.directFileHRL.Location = new System.Drawing.Point(26, 229);
            this.directFileHRL.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.directFileHRL.MinimumSize = new System.Drawing.Size(1, 16);
            this.directFileHRL.Name = "directFileHRL";
            this.directFileHRL.Padding = new System.Windows.Forms.Padding(5);
            this.directFileHRL.ReadOnly = true;
            this.directFileHRL.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileHRL.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileHRL.ScrollBarStyleInherited = false;
            this.directFileHRL.ShowButton = true;
            this.directFileHRL.ShowText = false;
            this.directFileHRL.Size = new System.Drawing.Size(400, 50);
            this.directFileHRL.Style = Sunny.UI.UIStyle.Custom;
            this.directFileHRL.TabIndex = 9;
            this.directFileHRL.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.directFileHRL.Watermark = "📁 Seleccione HRL";
            this.directFileHRL.ButtonClick += new System.EventHandler(this.directFileHRL_ButtonClick);
            // 
            // directFileGHT
            // 
            this.directFileGHT.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileGHT.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.directFileGHT.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.directFileGHT.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileGHT.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.directFileGHT.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.directFileGHT.ButtonStyleInherited = false;
            this.directFileGHT.ButtonSymbol = 61564;
            this.directFileGHT.ButtonWidth = 50;
            this.directFileGHT.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.directFileGHT.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.directFileGHT.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.directFileGHT.Location = new System.Drawing.Point(26, 298);
            this.directFileGHT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.directFileGHT.MinimumSize = new System.Drawing.Size(1, 16);
            this.directFileGHT.Name = "directFileGHT";
            this.directFileGHT.Padding = new System.Windows.Forms.Padding(5);
            this.directFileGHT.ReadOnly = true;
            this.directFileGHT.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileGHT.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.directFileGHT.ScrollBarStyleInherited = false;
            this.directFileGHT.ShowButton = true;
            this.directFileGHT.ShowText = false;
            this.directFileGHT.Size = new System.Drawing.Size(400, 50);
            this.directFileGHT.Style = Sunny.UI.UIStyle.Custom;
            this.directFileGHT.TabIndex = 10;
            this.directFileGHT.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.directFileGHT.Watermark = "📁 Seleccione GHT";
            this.directFileGHT.ButtonClick += new System.EventHandler(this.directFileGHT_ButtonClick);
            // 
            // btnSave
            // 
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSave.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSave.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.btnSave.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.btnSave.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnSave.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.btnSave.Location = new System.Drawing.Point(326, 374);
            this.btnSave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSave.Name = "btnSave";
            this.btnSave.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.btnSave.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.btnSave.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.btnSave.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.btnSave.Size = new System.Drawing.Size(100, 41);
            this.btnSave.Style = Sunny.UI.UIStyle.Custom;
            this.btnSave.Symbol = 61639;
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Save";
            this.btnSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panelCOM
            // 
            this.panelCOM.Controls.Add(this.txtRate);
            this.panelCOM.Controls.Add(this.cmbPorts);
            this.panelCOM.Controls.Add(this.uiLabel2);
            this.panelCOM.Controls.Add(this.uiLabel1);
            this.panelCOM.Location = new System.Drawing.Point(25, 82);
            this.panelCOM.Name = "panelCOM";
            this.panelCOM.Size = new System.Drawing.Size(401, 106);
            this.panelCOM.TabIndex = 12;
            // 
            // txtRate
            // 
            this.txtRate.ButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txtRate.ButtonFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txtRate.ButtonFillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txtRate.ButtonRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txtRate.ButtonRectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.txtRate.ButtonRectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(112)))), ((int)(((byte)(112)))));
            this.txtRate.ButtonStyleInherited = false;
            this.txtRate.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRate.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.txtRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtRate.Location = new System.Drawing.Point(225, 49);
            this.txtRate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtRate.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtRate.Name = "txtRate";
            this.txtRate.Padding = new System.Windows.Forms.Padding(5);
            this.txtRate.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txtRate.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.txtRate.ScrollBarStyleInherited = false;
            this.txtRate.ShowText = false;
            this.txtRate.Size = new System.Drawing.Size(150, 40);
            this.txtRate.Style = Sunny.UI.UIStyle.Custom;
            this.txtRate.TabIndex = 7;
            this.txtRate.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtRate.Watermark = "";
            // 
            // cmbPorts
            // 
            this.cmbPorts.DataSource = null;
            this.cmbPorts.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.cmbPorts.FillColor = System.Drawing.Color.White;
            this.cmbPorts.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmbPorts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cmbPorts.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.cmbPorts.ItemRectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmbPorts.ItemSelectBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmbPorts.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmbPorts.Location = new System.Drawing.Point(31, 49);
            this.cmbPorts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbPorts.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmbPorts.Name = "cmbPorts";
            this.cmbPorts.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmbPorts.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmbPorts.ScrollBarBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.cmbPorts.ScrollBarColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.cmbPorts.ScrollBarStyleInherited = false;
            this.cmbPorts.Size = new System.Drawing.Size(150, 40);
            this.cmbPorts.Style = Sunny.UI.UIStyle.Custom;
            this.cmbPorts.SymbolSize = 24;
            this.cmbPorts.TabIndex = 6;
            this.cmbPorts.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmbPorts.Watermark = "";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(220, 12);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(100, 23);
            this.uiLabel2.TabIndex = 5;
            this.uiLabel2.Text = "Rate";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(26, 12);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(100, 23);
            this.uiLabel1.TabIndex = 4;
            this.uiLabel1.Text = "COM";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rbCOM
            // 
            this.rbCOM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbCOM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.rbCOM.Location = new System.Drawing.Point(26, 47);
            this.rbCOM.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbCOM.Name = "rbCOM";
            this.rbCOM.Size = new System.Drawing.Size(150, 29);
            this.rbCOM.TabIndex = 13;
            this.rbCOM.Text = "COM";
            this.rbCOM.CheckedChanged += new System.EventHandler(this.rbCOM_CheckedChanged);
            // 
            // rbTCP
            // 
            this.rbTCP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbTCP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.rbTCP.Location = new System.Drawing.Point(162, 47);
            this.rbTCP.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbTCP.Name = "rbTCP";
            this.rbTCP.Size = new System.Drawing.Size(125, 29);
            this.rbTCP.TabIndex = 14;
            this.rbTCP.Text = "TCP";
            this.rbTCP.CheckedChanged += new System.EventHandler(this.rbTCP_CheckedChanged);
            // 
            // panelTCP
            // 
            this.panelTCP.Controls.Add(this.txtPortTcp);
            this.panelTCP.Controls.Add(this.txtIpTcp);
            this.panelTCP.Controls.Add(this.uiLabel4);
            this.panelTCP.Controls.Add(this.labelIPTCP);
            this.panelTCP.Location = new System.Drawing.Point(25, 82);
            this.panelTCP.Name = "panelTCP";
            this.panelTCP.Size = new System.Drawing.Size(401, 106);
            this.panelTCP.TabIndex = 13;
            // 
            // txtPortTcp
            // 
            this.txtPortTcp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPortTcp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtPortTcp.Location = new System.Drawing.Point(282, 49);
            this.txtPortTcp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPortTcp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtPortTcp.Name = "txtPortTcp";
            this.txtPortTcp.Padding = new System.Windows.Forms.Padding(5);
            this.txtPortTcp.ShowText = false;
            this.txtPortTcp.Size = new System.Drawing.Size(98, 40);
            this.txtPortTcp.TabIndex = 9;
            this.txtPortTcp.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPortTcp.Watermark = "Port";
            // 
            // txtIpTcp
            // 
            this.txtIpTcp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIpTcp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtIpTcp.Location = new System.Drawing.Point(30, 49);
            this.txtIpTcp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtIpTcp.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtIpTcp.Name = "txtIpTcp";
            this.txtIpTcp.Padding = new System.Windows.Forms.Padding(5);
            this.txtIpTcp.ShowText = false;
            this.txtIpTcp.Size = new System.Drawing.Size(204, 40);
            this.txtIpTcp.TabIndex = 8;
            this.txtIpTcp.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtIpTcp.Watermark = "IP tcp";
            // 
            // uiLabel4
            // 
            this.uiLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel4.Location = new System.Drawing.Point(282, 12);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(93, 23);
            this.uiLabel4.TabIndex = 5;
            this.uiLabel4.Text = "Port";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelIPTCP
            // 
            this.labelIPTCP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelIPTCP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.labelIPTCP.Location = new System.Drawing.Point(26, 12);
            this.labelIPTCP.Name = "labelIPTCP";
            this.labelIPTCP.Size = new System.Drawing.Size(100, 23);
            this.labelIPTCP.TabIndex = 4;
            this.labelIPTCP.Text = "Ip TCP";
            this.labelIPTCP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            this.toolStripContainer1.ContentPanel.Controls.Add(this.rbTCP);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.rbCOM);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.btnSave);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.directFileGHT);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.panelTCP);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.panelCOM);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.directFileHRL);
            this.toolStripContainer1.ContentPanel.Controls.Add(this.uiLabel3);
            this.toolStripContainer1.ContentPanel.Size = new System.Drawing.Size(449, 448);
            this.toolStripContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolStripContainer1.Location = new System.Drawing.Point(0, 35);
            this.toolStripContainer1.Name = "toolStripContainer1";
            this.toolStripContainer1.Size = new System.Drawing.Size(449, 448);
            this.toolStripContainer1.TabIndex = 15;
            this.toolStripContainer1.Text = "toolStripContainer1";
            // 
            // ConfigViews
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(449, 483);
            this.ControlBoxFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.Controls.Add(this.toolStripContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ConfigViews";
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ShowTitleIcon = true;
            this.Style = Sunny.UI.UIStyle.Custom;
            this.Text = "Config DAQ";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 449, 255);
            this.panelCOM.ResumeLayout(false);
            this.panelTCP.ResumeLayout(false);
            this.toolStripContainer1.ContentPanel.ResumeLayout(false);
            this.toolStripContainer1.ResumeLayout(false);
            this.toolStripContainer1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Sunny.UI.UILabel uiLabel3;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private Sunny.UI.UITextBox directFileHRL;
        private Sunny.UI.UITextBox directFileGHT;
        private Sunny.UI.UISymbolButton btnSave;
        private System.Windows.Forms.Panel panelCOM;
        private Sunny.UI.UITextBox txtRate;
        private Sunny.UI.UIComboBox cmbPorts;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIRadioButton rbCOM;
        private Sunny.UI.UIRadioButton rbTCP;
        private System.Windows.Forms.Panel panelTCP;
        private Sunny.UI.UITextBox txtPortTcp;
        private Sunny.UI.UITextBox txtIpTcp;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel labelIPTCP;
        private System.Windows.Forms.ToolStripContainer toolStripContainer1;
    }
}