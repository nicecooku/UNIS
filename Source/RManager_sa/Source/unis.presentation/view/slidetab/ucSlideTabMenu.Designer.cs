namespace unis.presentation.view
{
    partial class ucSlideTabMenu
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
            this.btnAdvanced = new unis.presentation.view.ucSlideBtn();
            this.btnOther = new unis.presentation.view.ucSlideBtn();
            this.btnMeal = new unis.presentation.view.ucSlideBtn();
            this.btnTNA = new unis.presentation.view.ucSlideBtn();
            this.btnHelp = new unis.presentation.view.ucSlideBtn();
            this.btnSettings = new unis.presentation.view.ucSlideBtn();
            this.btnExit = new unis.presentation.view.ucSlideBtn();
            this.btnReports = new unis.presentation.view.ucSlideBtn();
            this.btnLiveView = new unis.presentation.view.ucSlideBtn();
            this.btnHome = new unis.presentation.view.ucSlideBtn();
            this.btnMainMenu = new unis.presentation.view.ucSlideBtn();
            this.btnUsers = new unis.presentation.view.ucSlideBtn();
            this.mnuUserCtrl = new unis.presentation.view.ucSlideMenuUsers();
            this.mnuLiveViewCtrl = new unis.presentation.view.ucSlideMenu();
            this.mnuHelpCtrl = new unis.presentation.view.ucSlideMenuHelp();
            this.mnuConfigCtrl = new unis.presentation.view.ucSlideMenuConfig();
            this.mnuOtherCtrl = new unis.presentation.view.ucSlideMenuOther();
            this.mnuAdvancedCtrl = new unis.presentation.view.ucSlideMenuAdvanced();
            this.mnuReportCtrl = new unis.presentation.view.ucSlideMenuReport();
            this.SuspendLayout();
            // 
            // timer
            // 
            this.timer.Interval = 1;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // btnAdvanced
            // 
            this.btnAdvanced.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnAdvanced.ButtonDownImg = null;
            this.btnAdvanced.ButtonImg = null;
            this.btnAdvanced.ButtonText = "#고급";
            this.btnAdvanced.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdvanced.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdvanced.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnAdvanced.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnAdvanced.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdvanced.ButtonTextSize = 12F;
            this.btnAdvanced.ButtonUpImg = null;
            this.btnAdvanced.KeepPress = false;
            this.btnAdvanced.Location = new System.Drawing.Point(0, 344);
            this.btnAdvanced.Name = "btnAdvanced";
            this.btnAdvanced.Size = new System.Drawing.Size(219, 43);
            this.btnAdvanced.TabIndex = 6;
            this.btnAdvanced.Click += new System.EventHandler(this.btnAdvanced_Click);
            this.btnAdvanced.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnAdvanced.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnOther
            // 
            this.btnOther.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnOther.ButtonDownImg = null;
            this.btnOther.ButtonImg = null;
            this.btnOther.ButtonText = "#기타";
            this.btnOther.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOther.ButtonTextColor = System.Drawing.Color.White;
            this.btnOther.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnOther.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnOther.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOther.ButtonTextSize = 12F;
            this.btnOther.ButtonUpImg = null;
            this.btnOther.KeepPress = false;
            this.btnOther.Location = new System.Drawing.Point(0, 301);
            this.btnOther.Name = "btnOther";
            this.btnOther.Size = new System.Drawing.Size(219, 43);
            this.btnOther.TabIndex = 6;
            this.btnOther.Click += new System.EventHandler(this.btnOther_Click);
            this.btnOther.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnOther.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnMeal
            // 
            this.btnMeal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnMeal.ButtonDownImg = null;
            this.btnMeal.ButtonImg = null;
            this.btnMeal.ButtonText = "#식수 관리";
            this.btnMeal.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMeal.ButtonTextColor = System.Drawing.Color.White;
            this.btnMeal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnMeal.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnMeal.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMeal.ButtonTextSize = 12F;
            this.btnMeal.ButtonUpImg = null;
            this.btnMeal.KeepPress = false;
            this.btnMeal.Location = new System.Drawing.Point(0, 258);
            this.btnMeal.Name = "btnMeal";
            this.btnMeal.Size = new System.Drawing.Size(219, 43);
            this.btnMeal.TabIndex = 6;
            this.btnMeal.Click += new System.EventHandler(this.btnMeal_Click);
            this.btnMeal.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnMeal.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnTNA
            // 
            this.btnTNA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnTNA.ButtonDownImg = null;
            this.btnTNA.ButtonImg = null;
            this.btnTNA.ButtonText = "#근태관리";
            this.btnTNA.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTNA.ButtonTextColor = System.Drawing.Color.White;
            this.btnTNA.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnTNA.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnTNA.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnTNA.ButtonTextSize = 12F;
            this.btnTNA.ButtonUpImg = null;
            this.btnTNA.KeepPress = false;
            this.btnTNA.Location = new System.Drawing.Point(0, 215);
            this.btnTNA.Name = "btnTNA";
            this.btnTNA.Size = new System.Drawing.Size(219, 43);
            this.btnTNA.TabIndex = 6;
            this.btnTNA.Click += new System.EventHandler(this.btnTNA_Click);
            this.btnTNA.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnTNA.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnHelp
            // 
            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnHelp.ButtonDownImg = null;
            this.btnHelp.ButtonImg = null;
            this.btnHelp.ButtonText = "#도움말";
            this.btnHelp.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHelp.ButtonTextColor = System.Drawing.Color.White;
            this.btnHelp.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnHelp.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnHelp.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnHelp.ButtonTextSize = 12F;
            this.btnHelp.ButtonUpImg = null;
            this.btnHelp.KeepPress = false;
            this.btnHelp.Location = new System.Drawing.Point(0, 430);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(219, 43);
            this.btnHelp.TabIndex = 6;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            this.btnHelp.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnHelp.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnSettings.ButtonDownImg = null;
            this.btnSettings.ButtonImg = null;
            this.btnSettings.ButtonText = "#설정";
            this.btnSettings.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.ButtonTextColor = System.Drawing.Color.White;
            this.btnSettings.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnSettings.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnSettings.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSettings.ButtonTextSize = 12F;
            this.btnSettings.ButtonUpImg = null;
            this.btnSettings.KeepPress = false;
            this.btnSettings.Location = new System.Drawing.Point(0, 387);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(219, 43);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            this.btnSettings.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnSettings.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnExit.ButtonDownImg = null;
            this.btnExit.ButtonImg = null;
            this.btnExit.ButtonText = "#종료";
            this.btnExit.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.ButtonTextColor = System.Drawing.Color.White;
            this.btnExit.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnExit.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnExit.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnExit.ButtonTextSize = 12F;
            this.btnExit.ButtonUpImg = null;
            this.btnExit.KeepPress = false;
            this.btnExit.Location = new System.Drawing.Point(-2, 615);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(219, 43);
            this.btnExit.TabIndex = 6;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.btnExit.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnExit.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnReports.ButtonDownImg = null;
            this.btnReports.ButtonImg = null;
            this.btnReports.ButtonText = "#기록조회";
            this.btnReports.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.ButtonTextColor = System.Drawing.Color.White;
            this.btnReports.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnReports.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnReports.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReports.ButtonTextSize = 12F;
            this.btnReports.ButtonUpImg = null;
            this.btnReports.KeepPress = false;
            this.btnReports.Location = new System.Drawing.Point(0, 172);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(219, 43);
            this.btnReports.TabIndex = 5;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            this.btnReports.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnReports.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnLiveView
            // 
            this.btnLiveView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnLiveView.ButtonDownImg = null;
            this.btnLiveView.ButtonImg = null;
            this.btnLiveView.ButtonText = "#라이브 뷰";
            this.btnLiveView.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLiveView.ButtonTextColor = System.Drawing.Color.White;
            this.btnLiveView.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnLiveView.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnLiveView.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnLiveView.ButtonTextSize = 12F;
            this.btnLiveView.ButtonUpImg = null;
            this.btnLiveView.KeepPress = false;
            this.btnLiveView.Location = new System.Drawing.Point(0, 86);
            this.btnLiveView.Name = "btnLiveView";
            this.btnLiveView.Size = new System.Drawing.Size(219, 43);
            this.btnLiveView.TabIndex = 4;
            this.btnLiveView.Click += new System.EventHandler(this.btnLiveView_Click);
            this.btnLiveView.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnLiveView.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnHome.ButtonDownImg = null;
            this.btnHome.ButtonImg = null;
            this.btnHome.ButtonText = "#홈";
            this.btnHome.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.ButtonTextColor = System.Drawing.Color.White;
            this.btnHome.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnHome.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnHome.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnHome.ButtonTextSize = 12F;
            this.btnHome.ButtonUpImg = null;
            this.btnHome.KeepPress = false;
            this.btnHome.Location = new System.Drawing.Point(0, 0);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(219, 43);
            this.btnHome.TabIndex = 3;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            this.btnHome.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnHome.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnMainMenu.ButtonDownImg = null;
            this.btnMainMenu.ButtonImg = null;
            this.btnMainMenu.ButtonText = "#메인 메뉴";
            this.btnMainMenu.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMainMenu.ButtonTextColor = System.Drawing.Color.White;
            this.btnMainMenu.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnMainMenu.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnMainMenu.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnMainMenu.ButtonTextSize = 12F;
            this.btnMainMenu.ButtonUpImg = null;
            this.btnMainMenu.KeepPress = false;
            this.btnMainMenu.Location = new System.Drawing.Point(0, 43);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(219, 43);
            this.btnMainMenu.TabIndex = 3;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            this.btnMainMenu.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnMainMenu.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.btnUsers.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnUsers.ButtonDownImg = null;
            this.btnUsers.ButtonImg = null;
            this.btnUsers.ButtonText = "#사용자 관리";
            this.btnUsers.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.ButtonTextColor = System.Drawing.Color.White;
            this.btnUsers.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnUsers.ButtonTextEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(148)))), ((int)(((byte)(225)))));
            this.btnUsers.ButtonTextFont = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnUsers.ButtonTextSize = 12F;
            this.btnUsers.ButtonUpImg = null;
            this.btnUsers.KeepPress = false;
            this.btnUsers.Location = new System.Drawing.Point(0, 129);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(219, 43);
            this.btnUsers.TabIndex = 2;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            this.btnUsers.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.btnUsers.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuUserCtrl
            // 
            this.mnuUserCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuUserCtrl.Location = new System.Drawing.Point(-2, 492);
            this.mnuUserCtrl.Name = "mnuUserCtrl";
            this.mnuUserCtrl.Size = new System.Drawing.Size(220, 19);
            this.mnuUserCtrl.TabIndex = 7;
            this.mnuUserCtrl.Visible = false;
            this.mnuUserCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuUsers.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuUserCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuUserCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuLiveViewCtrl
            // 
            this.mnuLiveViewCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuLiveViewCtrl.Location = new System.Drawing.Point(-3, 469);
            this.mnuLiveViewCtrl.Name = "mnuLiveViewCtrl";
            this.mnuLiveViewCtrl.Size = new System.Drawing.Size(220, 17);
            this.mnuLiveViewCtrl.TabIndex = 7;
            this.mnuLiveViewCtrl.Visible = false;
            this.mnuLiveViewCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenu.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuLiveViewCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuLiveViewCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuHelpCtrl
            // 
            this.mnuHelpCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuHelpCtrl.Location = new System.Drawing.Point(-1, 581);
            this.mnuHelpCtrl.Name = "mnuHelpCtrl";
            this.mnuHelpCtrl.Size = new System.Drawing.Size(220, 14);
            this.mnuHelpCtrl.TabIndex = 7;
            this.mnuHelpCtrl.Visible = false;
            this.mnuHelpCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuHelp.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuHelpCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuHelpCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuConfigCtrl
            // 
            this.mnuConfigCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuConfigCtrl.Location = new System.Drawing.Point(-3, 517);
            this.mnuConfigCtrl.Name = "mnuConfigCtrl";
            this.mnuConfigCtrl.Size = new System.Drawing.Size(220, 15);
            this.mnuConfigCtrl.TabIndex = 7;
            this.mnuConfigCtrl.Visible = false;
            this.mnuConfigCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuConfig.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuConfigCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuConfigCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuOtherCtrl
            // 
            this.mnuOtherCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuOtherCtrl.Location = new System.Drawing.Point(-1, 601);
            this.mnuOtherCtrl.Name = "mnuOtherCtrl";
            this.mnuOtherCtrl.Size = new System.Drawing.Size(220, 17);
            this.mnuOtherCtrl.TabIndex = 7;
            this.mnuOtherCtrl.Visible = false;
            this.mnuOtherCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuOther.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuOtherCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuOtherCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuAdvancedCtrl
            // 
            this.mnuAdvancedCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuAdvancedCtrl.Location = new System.Drawing.Point(0, 558);
            this.mnuAdvancedCtrl.Name = "mnuAdvancedCtrl";
            this.mnuAdvancedCtrl.Size = new System.Drawing.Size(220, 17);
            this.mnuAdvancedCtrl.TabIndex = 7;
            this.mnuAdvancedCtrl.Visible = false;
            this.mnuAdvancedCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuAdvanced.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuAdvancedCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuAdvancedCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // mnuReportCtrl
            // 
            this.mnuReportCtrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.mnuReportCtrl.Location = new System.Drawing.Point(0, 531);
            this.mnuReportCtrl.Name = "mnuReportCtrl";
            this.mnuReportCtrl.Size = new System.Drawing.Size(220, 21);
            this.mnuReportCtrl.TabIndex = 7;
            this.mnuReportCtrl.Visible = false;
            this.mnuReportCtrl.onSubMenuClick += new unis.presentation.view.ucSlideMenuReport.onSubMenuClickDelegate(this.mnuCtrl_onSubMenuClick);
            this.mnuReportCtrl.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.mnuReportCtrl.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            // 
            // ucSlideTabMenu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.Controls.Add(this.btnAdvanced);
            this.Controls.Add(this.btnOther);
            this.Controls.Add(this.btnMeal);
            this.Controls.Add(this.btnTNA);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnLiveView);
            this.Controls.Add(this.btnHome);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.mnuUserCtrl);
            this.Controls.Add(this.mnuLiveViewCtrl);
            this.Controls.Add(this.mnuHelpCtrl);
            this.Controls.Add(this.mnuConfigCtrl);
            this.Controls.Add(this.mnuOtherCtrl);
            this.Controls.Add(this.mnuAdvancedCtrl);
            this.Controls.Add(this.mnuReportCtrl);
            this.DoubleBuffered = true;
            this.Name = "ucSlideTabMenu";
            this.Size = new System.Drawing.Size(220, 661);
            this.MouseEnter += new System.EventHandler(this.button_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.button_MouseLeave);
            this.Resize += new System.EventHandler(this.SlideTabMenuFm_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer;
        private ucSlideBtn btnUsers;
        private ucSlideBtn btnMainMenu;
        private ucSlideBtn btnLiveView;
        private ucSlideBtn btnReports;
        private ucSlideBtn btnExit;
        private ucSlideBtn btnHome;
        private ucSlideBtn btnTNA;
        private ucSlideBtn btnMeal;
        private ucSlideBtn btnOther;
        private ucSlideBtn btnSettings;
        private ucSlideBtn btnAdvanced;
        private ucSlideBtn btnHelp;
        private ucSlideMenu mnuLiveViewCtrl;
        private ucSlideMenuUsers mnuUserCtrl;
        private ucSlideMenuOther mnuOtherCtrl;
        private ucSlideMenuAdvanced mnuAdvancedCtrl;
        private ucSlideMenuConfig mnuConfigCtrl;
        private ucSlideMenuHelp mnuHelpCtrl;
        private ucSlideMenuReport mnuReportCtrl;
               
    
    }
}