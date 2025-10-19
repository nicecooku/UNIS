namespace unis.presentation.view
{
    partial class ucSlideMenuOther
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlMenuCtrl = new System.Windows.Forms.Panel();
            this.ctmMain = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuStart = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMSERVICEMANAGERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMIMPORTUSERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMSEARCHTERMINALDATAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMRESETEMGCYSTATUSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMSETLOCKDOWNToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMRELEASELOCKDOWNToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMDOOROPENToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMDOORUNLOCKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMDOORLOCKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMSENDNOTICEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnTop = new unis.controls.PictureBoxEx();
            this.btnDown = new unis.controls.PictureBoxEx();
            this.ctmMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDown)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenuCtrl
            // 
            this.pnlMenuCtrl.Location = new System.Drawing.Point(3, 21);
            this.pnlMenuCtrl.Name = "pnlMenuCtrl";
            this.pnlMenuCtrl.Size = new System.Drawing.Size(211, 61);
            this.pnlMenuCtrl.TabIndex = 2;
            this.pnlMenuCtrl.MouseEnter += new System.EventHandler(this.pnlMenuCtrl_MouseEnter);
            this.pnlMenuCtrl.MouseLeave += new System.EventHandler(this.pnlMenuCtrl_MouseLeave);
            this.pnlMenuCtrl.Resize += new System.EventHandler(this.ucSlideMenu_Resize);
            // 
            // ctmMain
            // 
            this.ctmMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuStart,
            this.mnuMainMenu,
            this.tDMSERVICEMANAGERToolStripMenuItem,
            this.tDMIMPORTUSERToolStripMenuItem,
            this.tDMSEARCHTERMINALDATAToolStripMenuItem,
            this.tDMRESETEMGCYSTATUSToolStripMenuItem,
            this.tDMSETLOCKDOWNToolStripMenuItem,
            this.tDMRELEASELOCKDOWNToolStripMenuItem,
            this.tDMDOOROPENToolStripMenuItem,
            this.tDMDOORUNLOCKToolStripMenuItem,
            this.tDMDOORLOCKToolStripMenuItem,
            this.tDMSENDNOTICEToolStripMenuItem});
            this.ctmMain.Name = "contextMenuStrip1";
            this.ctmMain.Size = new System.Drawing.Size(248, 290);
            // 
            // mnuStart
            // 
            this.mnuStart.Name = "mnuStart";
            this.mnuStart.Size = new System.Drawing.Size(247, 22);
            this.mnuStart.Text = "TDM_CHANGE_MASTERPWD";
            // 
            // mnuMainMenu
            // 
            this.mnuMainMenu.Name = "mnuMainMenu";
            this.mnuMainMenu.Size = new System.Drawing.Size(247, 22);
            this.mnuMainMenu.Text = "TDM_DB_BACKUP";
            // 
            // tDMSERVICEMANAGERToolStripMenuItem
            // 
            this.tDMSERVICEMANAGERToolStripMenuItem.Name = "tDMSERVICEMANAGERToolStripMenuItem";
            this.tDMSERVICEMANAGERToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMSERVICEMANAGERToolStripMenuItem.Text = "TDM_SERVICE_MANAGER";
            // 
            // tDMIMPORTUSERToolStripMenuItem
            // 
            this.tDMIMPORTUSERToolStripMenuItem.Name = "tDMIMPORTUSERToolStripMenuItem";
            this.tDMIMPORTUSERToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMIMPORTUSERToolStripMenuItem.Text = "TDM_IMPORT_USER";
            // 
            // tDMSEARCHTERMINALDATAToolStripMenuItem
            // 
            this.tDMSEARCHTERMINALDATAToolStripMenuItem.Name = "tDMSEARCHTERMINALDATAToolStripMenuItem";
            this.tDMSEARCHTERMINALDATAToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMSEARCHTERMINALDATAToolStripMenuItem.Text = "TDM_SEARCH_TERMINAL_DATA";
            // 
            // tDMRESETEMGCYSTATUSToolStripMenuItem
            // 
            this.tDMRESETEMGCYSTATUSToolStripMenuItem.Name = "tDMRESETEMGCYSTATUSToolStripMenuItem";
            this.tDMRESETEMGCYSTATUSToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMRESETEMGCYSTATUSToolStripMenuItem.Text = "TDM_RESET_EMGCY_STATUS";
            // 
            // tDMSETLOCKDOWNToolStripMenuItem
            // 
            this.tDMSETLOCKDOWNToolStripMenuItem.Name = "tDMSETLOCKDOWNToolStripMenuItem";
            this.tDMSETLOCKDOWNToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMSETLOCKDOWNToolStripMenuItem.Text = "TDM_SET_LOCKDOWN";
            // 
            // tDMRELEASELOCKDOWNToolStripMenuItem
            // 
            this.tDMRELEASELOCKDOWNToolStripMenuItem.Name = "tDMRELEASELOCKDOWNToolStripMenuItem";
            this.tDMRELEASELOCKDOWNToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMRELEASELOCKDOWNToolStripMenuItem.Text = "TDM_RELEASE_LOCKDOWN";
            // 
            // tDMDOOROPENToolStripMenuItem
            // 
            this.tDMDOOROPENToolStripMenuItem.Name = "tDMDOOROPENToolStripMenuItem";
            this.tDMDOOROPENToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMDOOROPENToolStripMenuItem.Text = "TDM_DOOROPEN";
            // 
            // tDMDOORUNLOCKToolStripMenuItem
            // 
            this.tDMDOORUNLOCKToolStripMenuItem.Name = "tDMDOORUNLOCKToolStripMenuItem";
            this.tDMDOORUNLOCKToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMDOORUNLOCKToolStripMenuItem.Text = "TDM_DOORUNLOCK";
            // 
            // tDMDOORLOCKToolStripMenuItem
            // 
            this.tDMDOORLOCKToolStripMenuItem.Name = "tDMDOORLOCKToolStripMenuItem";
            this.tDMDOORLOCKToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMDOORLOCKToolStripMenuItem.Text = "TDM_DOORLOCK";
            // 
            // tDMSENDNOTICEToolStripMenuItem
            // 
            this.tDMSENDNOTICEToolStripMenuItem.Name = "tDMSENDNOTICEToolStripMenuItem";
            this.tDMSENDNOTICEToolStripMenuItem.Size = new System.Drawing.Size(247, 22);
            this.tDMSENDNOTICEToolStripMenuItem.Text = "TDM_SEND_NOTICE";
            // 
            // btnTop
            // 
            this.btnTop.BackColor = System.Drawing.Color.Transparent;
            this.btnTop.BackgroundImage = global::unis.presentation.Properties.Resources.bt_menu_up;
            this.btnTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTop.ButtonDown = global::unis.presentation.Properties.Resources.bt_menu_up_click;
            this.btnTop.ButtonEnter = null;
            this.btnTop.ButtonLeave = null;
            this.btnTop.ButtonText = "";
            this.btnTop.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTop.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnTop.ButtonTextSize = 1;
            this.btnTop.ButtonUp = global::unis.presentation.Properties.Resources.bt_menu_up;
            this.btnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTop.Location = new System.Drawing.Point(0, 0);
            this.btnTop.Name = "btnTop";
            this.btnTop.Size = new System.Drawing.Size(217, 15);
            this.btnTop.TabIndex = 1;
            this.btnTop.TabStop = false;
            this.btnTop.Visible = false;
            this.btnTop.Click += new System.EventHandler(this.btnTop_Click);
            this.btnTop.MouseEnter += new System.EventHandler(this.btnTop_MouseEnter);
            this.btnTop.MouseLeave += new System.EventHandler(this.btnTop_MouseLeave);
            // 
            // btnDown
            // 
            this.btnDown.BackColor = System.Drawing.Color.Transparent;
            this.btnDown.BackgroundImage = global::unis.presentation.Properties.Resources.bt_menu_down;
            this.btnDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDown.ButtonDown = global::unis.presentation.Properties.Resources.bt_menu_down_click;
            this.btnDown.ButtonEnter = null;
            this.btnDown.ButtonLeave = null;
            this.btnDown.ButtonText = "";
            this.btnDown.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDown.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnDown.ButtonTextSize = 1;
            this.btnDown.ButtonUp = global::unis.presentation.Properties.Resources.bt_menu_down;
            this.btnDown.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDown.Location = new System.Drawing.Point(0, 86);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(217, 15);
            this.btnDown.TabIndex = 1;
            this.btnDown.TabStop = false;
            this.btnDown.Visible = false;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            this.btnDown.MouseEnter += new System.EventHandler(this.btnDown_MouseEnter);
            this.btnDown.MouseLeave += new System.EventHandler(this.btnDown_MouseLeave);
            // 
            // ucSlideMenuOther
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.Controls.Add(this.btnTop);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.pnlMenuCtrl);
            this.DoubleBuffered = true;
            this.Name = "ucSlideMenuOther";
            this.Size = new System.Drawing.Size(217, 101);
            this.Load += new System.EventHandler(this.ucSlideMenu_Load);
            this.Resize += new System.EventHandler(this.ucSlideMenu_Resize);
            this.ctmMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.PictureBoxEx btnTop;
        private unis.controls.PictureBoxEx btnDown;
        private System.Windows.Forms.Panel pnlMenuCtrl;
        private System.Windows.Forms.ContextMenuStrip ctmMain;
        private System.Windows.Forms.ToolStripMenuItem mnuStart;
        private System.Windows.Forms.ToolStripMenuItem mnuMainMenu;
        private System.Windows.Forms.ToolStripMenuItem tDMSERVICEMANAGERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMIMPORTUSERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMSEARCHTERMINALDATAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMRESETEMGCYSTATUSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMSETLOCKDOWNToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMRELEASELOCKDOWNToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMDOOROPENToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMDOORUNLOCKToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMDOORLOCKToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMSENDNOTICEToolStripMenuItem;

    }
}
