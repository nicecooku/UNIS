namespace unis.presentation.view
{
    partial class SlideTabMenuFm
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
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.btnExit = new unis.presentation.view.ucSlideBtn();
            this.btnSetting = new unis.presentation.view.ucSlideBtn();
            this.btnMenu = new unis.presentation.view.ucSlideBtn();
            this.btnSitemap = new unis.presentation.view.ucSlideBtn();
            this.btnStart = new unis.presentation.view.ucSlideBtn();
            this.mnuCtrl = new unis.presentation.view.ucSlideMenu();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Interval = 1;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnExit.ButtonDownImg = global::unis.presentation.Properties.Resources.bt_icon_exit_click;
            this.btnExit.ButtonImg = global::unis.presentation.Properties.Resources.bt_icon_exit;
            this.btnExit.ButtonText = "#종료";
            this.btnExit.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.ButtonTextColor = System.Drawing.Color.White;
            this.btnExit.ButtonTextDownColor = System.Drawing.Color.Empty;
            this.btnExit.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            //this.btnExit.ButtonTextFont = new System.Drawing.Font("굴림", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ButtonTextSize = 14F;
            this.btnExit.ButtonUpImg = global::unis.presentation.Properties.Resources.bt_icon_exit;
            this.btnExit.KeepPress = false;
            this.btnExit.Location = new System.Drawing.Point(0, 285);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(219, 70);
            this.btnExit.TabIndex = 6;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.btnExit.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnExit.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnSetting.ButtonDownImg = global::unis.presentation.Properties.Resources.bt_icon_set_click;
            this.btnSetting.ButtonImg = global::unis.presentation.Properties.Resources.bt_icon_set;
            this.btnSetting.ButtonText = "#환경설정";
            this.btnSetting.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetting.ButtonTextColor = System.Drawing.Color.White;
            this.btnSetting.ButtonTextDownColor = System.Drawing.Color.Empty;
            this.btnSetting.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            //this.btnSetting.ButtonTextFont = new System.Drawing.Font("굴림", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSetting.ButtonTextSize = 14F;
            this.btnSetting.ButtonUpImg = global::unis.presentation.Properties.Resources.bt_icon_set;
            this.btnSetting.KeepPress = false;
            this.btnSetting.Location = new System.Drawing.Point(0, 215);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(219, 70);
            this.btnSetting.TabIndex = 5;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            this.btnSetting.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnSetting.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnMenu.ButtonDownImg = global::unis.presentation.Properties.Resources.bt_icon_menu_click;
            this.btnMenu.ButtonImg = global::unis.presentation.Properties.Resources.bt_icon_menu;
            this.btnMenu.ButtonText = "#메인 메뉴";
            this.btnMenu.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenu.ButtonTextColor = System.Drawing.Color.White;
            this.btnMenu.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnMenu.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            //this.btnMenu.ButtonTextFont = new System.Drawing.Font("굴림", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMenu.ButtonTextSize = 14F;
            this.btnMenu.ButtonUpImg = global::unis.presentation.Properties.Resources.bt_icon_menu;
            this.btnMenu.KeepPress = false;
            this.btnMenu.Location = new System.Drawing.Point(0, 75);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(219, 70);
            this.btnMenu.TabIndex = 4;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            this.btnMenu.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnMenu.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnSitemap
            // 
            this.btnSitemap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnSitemap.ButtonDownImg = global::unis.presentation.Properties.Resources.bt_icon_sitmap_click;
            this.btnSitemap.ButtonImg = global::unis.presentation.Properties.Resources.bt_icon_sitmap;
            this.btnSitemap.ButtonText = "#사이트 맵";
            this.btnSitemap.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSitemap.ButtonTextColor = System.Drawing.Color.White;
            this.btnSitemap.ButtonTextDownColor = System.Drawing.Color.Empty;
            this.btnSitemap.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            //this.btnSitemap.ButtonTextFont = new System.Drawing.Font("굴림", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSitemap.ButtonTextSize = 14F;
            this.btnSitemap.ButtonUpImg = global::unis.presentation.Properties.Resources.bt_icon_sitmap;
            this.btnSitemap.KeepPress = false;
            this.btnSitemap.Location = new System.Drawing.Point(0, 5);
            this.btnSitemap.Name = "btnSitemap";
            this.btnSitemap.Size = new System.Drawing.Size(219, 70);
            this.btnSitemap.TabIndex = 3;
            this.btnSitemap.Click += new System.EventHandler(this.btnSitemap_Click);
            this.btnSitemap.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnSitemap.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStart.ButtonDownImg = global::unis.presentation.Properties.Resources.bt_icon_home_click;
            this.btnStart.ButtonImg = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnStart.ButtonText = "#시작";
            this.btnStart.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStart.ButtonTextColor = System.Drawing.Color.White;
            this.btnStart.ButtonTextDownColor = System.Drawing.Color.Empty;
            this.btnStart.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            //this.btnStart.ButtonTextFont = new System.Drawing.Font("굴림", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnStart.ButtonTextSize = 14F;
            this.btnStart.ButtonUpImg = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnStart.KeepPress = false;
            this.btnStart.Location = new System.Drawing.Point(0, 145);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(219, 70);
            this.btnStart.TabIndex = 2;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.btnStart.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnStart.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuCtrl
            // 
            this.mnuCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuCtrl.Location = new System.Drawing.Point(0, 386);
            this.mnuCtrl.Name = "mnuCtrl";
            this.mnuCtrl.Size = new System.Drawing.Size(220, 35);
            this.mnuCtrl.TabIndex = 7;
            this.mnuCtrl.Visible = false;
            this.mnuCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenu.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // SlideTabMenuFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(220, 594);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSetting);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.btnSitemap);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.mnuCtrl);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SlideTabMenuFm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SlideTabMenu";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SlideTabMenuFm_FormClosed);
            this.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            this.Resize += new System.EventHandler(this.SlideTabMenuFm_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer;
        private ucSlideBtn btnStart;
        private ucSlideBtn btnSitemap;
        private ucSlideBtn btnMenu;
        private ucSlideBtn btnSetting;
        private ucSlideBtn btnExit;
        private ucSlideMenu mnuCtrl;

    
    }
}