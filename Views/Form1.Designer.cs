namespace TestHardLibSad
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.sw_POWER = new Sunny.UI.UISwitch();
            this.sw_TH_REV = new Sunny.UI.UISwitch();
            this.sw_ST_REV = new Sunny.UI.UISwitch();
            this.led_GREEN = new Sunny.UI.UILedBulb();
            this.led_RED = new Sunny.UI.UILedBulb();
            this.txt_rueda = new Sunny.UI.UITextBox();
            this.txt_gatillo = new Sunny.UI.UITextBox();
            this.signalAntena = new Sunny.UI.UISignal();
            this.led_st_trim_pos = new Sunny.UI.UILedBulb();
            this.led_st_trim_neg = new Sunny.UI.UILedBulb();
            this.uiLedBulb3 = new Sunny.UI.UILedBulb();
            this.uiLedBulb4 = new Sunny.UI.UILedBulb();
            this.uiLedBulb5 = new Sunny.UI.UILedBulb();
            this.uiLedBulb6 = new Sunny.UI.UILedBulb();
            this.lblStatus = new Sunny.UI.UILedLabel();
            this.timerHeart = new System.Windows.Forms.Timer(this.components);
            this.btnViewList = new Sunny.UI.UISymbolButton();
            this.btnConfig = new Sunny.UI.UISymbolButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.uiStyleManager1 = new Sunny.UI.UIStyleManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // timerUpdate
            // 
            this.timerUpdate.Interval = 120;
            this.timerUpdate.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // sw_POWER
            // 
            this.sw_POWER.ActiveColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.sw_POWER.ActiveText = "";
            this.sw_POWER.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.sw_POWER.InActiveText = "";
            this.sw_POWER.Location = new System.Drawing.Point(381, 587);
            this.sw_POWER.MinimumSize = new System.Drawing.Size(1, 1);
            this.sw_POWER.Name = "sw_POWER";
            this.sw_POWER.Size = new System.Drawing.Size(136, 40);
            this.sw_POWER.Style = Sunny.UI.UIStyle.Custom;
            this.sw_POWER.SwitchShape = Sunny.UI.UISwitch.UISwitchShape.Square;
            this.sw_POWER.TabIndex = 3;
            this.sw_POWER.Text = "sw_POWER";
            // 
            // sw_TH_REV
            // 
            this.sw_TH_REV.ActiveColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.sw_TH_REV.ActiveText = "";
            this.sw_TH_REV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.sw_TH_REV.InActiveText = "";
            this.sw_TH_REV.Location = new System.Drawing.Point(555, 172);
            this.sw_TH_REV.MinimumSize = new System.Drawing.Size(1, 1);
            this.sw_TH_REV.Name = "sw_TH_REV";
            this.sw_TH_REV.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.sw_TH_REV.Size = new System.Drawing.Size(90, 39);
            this.sw_TH_REV.Style = Sunny.UI.UIStyle.Custom;
            this.sw_TH_REV.SwitchShape = Sunny.UI.UISwitch.UISwitchShape.Square;
            this.sw_TH_REV.TabIndex = 4;
            this.sw_TH_REV.Text = "sw_TH_REV";
            this.sw_TH_REV.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // sw_ST_REV
            // 
            this.sw_ST_REV.ActiveColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.sw_ST_REV.ActiveText = "";
            this.sw_ST_REV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.sw_ST_REV.InActiveText = "";
            this.sw_ST_REV.Location = new System.Drawing.Point(250, 172);
            this.sw_ST_REV.MinimumSize = new System.Drawing.Size(1, 1);
            this.sw_ST_REV.Name = "sw_ST_REV";
            this.sw_ST_REV.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.sw_ST_REV.Size = new System.Drawing.Size(90, 39);
            this.sw_ST_REV.Style = Sunny.UI.UIStyle.Custom;
            this.sw_ST_REV.SwitchShape = Sunny.UI.UISwitch.UISwitchShape.Square;
            this.sw_ST_REV.TabIndex = 5;
            this.sw_ST_REV.Text = "sw_ST_REV";
            this.sw_ST_REV.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // led_GREEN
            // 
            this.led_GREEN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(154)))), ((int)(((byte)(154)))));
            this.led_GREEN.Location = new System.Drawing.Point(507, 260);
            this.led_GREEN.Name = "led_GREEN";
            this.led_GREEN.On = false;
            this.led_GREEN.Size = new System.Drawing.Size(43, 41);
            this.led_GREEN.TabIndex = 6;
            this.led_GREEN.Text = "uiLedBulb1";
            // 
            // led_RED
            // 
            this.led_RED.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(154)))), ((int)(((byte)(154)))));
            this.led_RED.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.led_RED.Location = new System.Drawing.Point(349, 260);
            this.led_RED.Name = "led_RED";
            this.led_RED.On = false;
            this.led_RED.Size = new System.Drawing.Size(43, 41);
            this.led_RED.TabIndex = 7;
            this.led_RED.Text = "uiLedBulb2";
            // 
            // txt_rueda
            // 
            this.txt_rueda.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_rueda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txt_rueda.Location = new System.Drawing.Point(92, 599);
            this.txt_rueda.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_rueda.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_rueda.Name = "txt_rueda";
            this.txt_rueda.Padding = new System.Windows.Forms.Padding(5);
            this.txt_rueda.ShowText = false;
            this.txt_rueda.Size = new System.Drawing.Size(99, 33);
            this.txt_rueda.TabIndex = 8;
            this.txt_rueda.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txt_rueda.Watermark = "";
            // 
            // txt_gatillo
            // 
            this.txt_gatillo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_gatillo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txt_gatillo.Location = new System.Drawing.Point(807, 308);
            this.txt_gatillo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_gatillo.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_gatillo.Name = "txt_gatillo";
            this.txt_gatillo.Padding = new System.Windows.Forms.Padding(5);
            this.txt_gatillo.ShowText = false;
            this.txt_gatillo.Size = new System.Drawing.Size(115, 37);
            this.txt_gatillo.TabIndex = 9;
            this.txt_gatillo.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.txt_gatillo.Watermark = "";
            // 
            // signalAntena
            // 
            this.signalAntena.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(75)))));
            this.signalAntena.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.signalAntena.Level = 0;
            this.signalAntena.LineHeight = 10;
            this.signalAntena.LineInterval = 5;
            this.signalAntena.LineWidth = 5;
            this.signalAntena.Location = new System.Drawing.Point(849, 93);
            this.signalAntena.MinimumSize = new System.Drawing.Size(1, 1);
            this.signalAntena.Name = "signalAntena";
            this.signalAntena.OffColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(154)))), ((int)(((byte)(154)))));
            this.signalAntena.Size = new System.Drawing.Size(103, 74);
            this.signalAntena.TabIndex = 10;
            this.signalAntena.Text = "uiSignal1";
            // 
            // led_st_trim_pos
            // 
            this.led_st_trim_pos.BackColor = System.Drawing.SystemColors.ControlDark;
            this.led_st_trim_pos.Color = System.Drawing.Color.Gray;
            this.led_st_trim_pos.Location = new System.Drawing.Point(279, 323);
            this.led_st_trim_pos.Name = "led_st_trim_pos";
            this.led_st_trim_pos.Size = new System.Drawing.Size(71, 71);
            this.led_st_trim_pos.TabIndex = 11;
            this.led_st_trim_pos.Text = "uiLedBulb1";
            // 
            // led_st_trim_neg
            // 
            this.led_st_trim_neg.BackColor = System.Drawing.SystemColors.ControlDark;
            this.led_st_trim_neg.Color = System.Drawing.Color.Gray;
            this.led_st_trim_neg.Location = new System.Drawing.Point(279, 453);
            this.led_st_trim_neg.Name = "led_st_trim_neg";
            this.led_st_trim_neg.Size = new System.Drawing.Size(71, 71);
            this.led_st_trim_neg.TabIndex = 12;
            this.led_st_trim_neg.Text = "uiLedBulb2";
            // 
            // uiLedBulb3
            // 
            this.uiLedBulb3.BackColor = System.Drawing.SystemColors.ControlDark;
            this.uiLedBulb3.Color = System.Drawing.Color.Gray;
            this.uiLedBulb3.Location = new System.Drawing.Point(412, 453);
            this.uiLedBulb3.Name = "uiLedBulb3";
            this.uiLedBulb3.Size = new System.Drawing.Size(71, 71);
            this.uiLedBulb3.TabIndex = 13;
            this.uiLedBulb3.Text = "uiLedBulb3";
            // 
            // uiLedBulb4
            // 
            this.uiLedBulb4.BackColor = System.Drawing.SystemColors.ControlDark;
            this.uiLedBulb4.Color = System.Drawing.Color.Gray;
            this.uiLedBulb4.Location = new System.Drawing.Point(412, 323);
            this.uiLedBulb4.Name = "uiLedBulb4";
            this.uiLedBulb4.Size = new System.Drawing.Size(71, 71);
            this.uiLedBulb4.TabIndex = 14;
            this.uiLedBulb4.Text = "uiLedBulb4";
            // 
            // uiLedBulb5
            // 
            this.uiLedBulb5.BackColor = System.Drawing.SystemColors.ControlDark;
            this.uiLedBulb5.Color = System.Drawing.Color.Gray;
            this.uiLedBulb5.Location = new System.Drawing.Point(549, 323);
            this.uiLedBulb5.Name = "uiLedBulb5";
            this.uiLedBulb5.Size = new System.Drawing.Size(71, 71);
            this.uiLedBulb5.TabIndex = 15;
            this.uiLedBulb5.Text = "uiLedBulb5";
            // 
            // uiLedBulb6
            // 
            this.uiLedBulb6.BackColor = System.Drawing.SystemColors.ControlDark;
            this.uiLedBulb6.Color = System.Drawing.Color.Gray;
            this.uiLedBulb6.Location = new System.Drawing.Point(549, 453);
            this.uiLedBulb6.Name = "uiLedBulb6";
            this.uiLedBulb6.Size = new System.Drawing.Size(71, 71);
            this.uiLedBulb6.TabIndex = 16;
            this.uiLedBulb6.Text = "uiLedBulb6";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(75)))), ((int)(((byte)(74)))));
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Location = new System.Drawing.Point(999, 708);
            this.lblStatus.MinimumSize = new System.Drawing.Size(1, 1);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(82, 37);
            this.lblStatus.TabIndex = 19;
            this.lblStatus.Text = "SAD";
            // 
            // timerHeart
            // 
            this.timerHeart.Interval = 10000;
            this.timerHeart.Tick += new System.EventHandler(this.timerHeart_Tick);
            // 
            // btnViewList
            // 
            this.btnViewList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnViewList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewList.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnViewList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnViewList.Location = new System.Drawing.Point(0, 708);
            this.btnViewList.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnViewList.Name = "btnViewList";
            this.btnViewList.Radius = 0;
            this.btnViewList.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnViewList.Size = new System.Drawing.Size(69, 37);
            this.btnViewList.Symbol = 61641;
            this.btnViewList.TabIndex = 20;
            this.btnViewList.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnViewList.Click += new System.EventHandler(this.btnViewList_Click);
            // 
            // btnConfig
            // 
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfig.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnConfig.Location = new System.Drawing.Point(0, 35);
            this.btnConfig.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Radius = 0;
            this.btnConfig.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(74)))));
            this.btnConfig.Size = new System.Drawing.Size(69, 37);
            this.btnConfig.Symbol = 61459;
            this.btnConfig.TabIndex = 21;
            this.btnConfig.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::TestHardLibSad.Properties.Resources.fondo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1081, 710);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // uiStyleManager1
            // 
            this.uiStyleManager1.DPIScale = true;
            this.uiStyleManager1.GlobalFont = true;
            this.uiStyleManager1.GlobalFontName = "Arial";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1081, 745);
            this.ControlBoxFillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(163)))), ((int)(((byte)(163)))));
            this.Controls.Add(this.btnConfig);
            this.Controls.Add(this.btnViewList);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.uiLedBulb6);
            this.Controls.Add(this.uiLedBulb5);
            this.Controls.Add(this.uiLedBulb4);
            this.Controls.Add(this.uiLedBulb3);
            this.Controls.Add(this.led_st_trim_neg);
            this.Controls.Add(this.led_st_trim_pos);
            this.Controls.Add(this.signalAntena);
            this.Controls.Add(this.txt_gatillo);
            this.Controls.Add(this.txt_rueda);
            this.Controls.Add(this.led_RED);
            this.Controls.Add(this.led_GREEN);
            this.Controls.Add(this.sw_ST_REV);
            this.Controls.Add(this.sw_POWER);
            this.Controls.Add(this.sw_TH_REV);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.Style = Sunny.UI.UIStyle.Custom;
            this.Text = "Dron_Naval DAQ";
            this.TitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(140)))), ((int)(((byte)(140)))));
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 1081, 745);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UISwitch sw_POWER;
        private Sunny.UI.UISwitch sw_TH_REV;
        private Sunny.UI.UISwitch sw_ST_REV;
        private Sunny.UI.UILedBulb led_GREEN;
        private Sunny.UI.UILedBulb led_RED;
        private Sunny.UI.UITextBox txt_rueda;
        private Sunny.UI.UITextBox txt_gatillo;
        private Sunny.UI.UISignal signalAntena;
        private Sunny.UI.UILedBulb led_st_trim_pos;
        private Sunny.UI.UILedBulb led_st_trim_neg;
        private Sunny.UI.UILedBulb uiLedBulb3;
        private Sunny.UI.UILedBulb uiLedBulb4;
        private Sunny.UI.UILedBulb uiLedBulb5;
        private Sunny.UI.UILedBulb uiLedBulb6;
        private Sunny.UI.UILedLabel lblStatus;
        private System.Windows.Forms.Timer timerHeart;
        private Sunny.UI.UISymbolButton btnViewList;
        private Sunny.UI.UISymbolButton btnConfig;
        private Sunny.UI.UIStyleManager uiStyleManager1;
    }
}

