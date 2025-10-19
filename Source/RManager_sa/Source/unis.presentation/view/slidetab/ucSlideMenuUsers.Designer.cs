namespace unis.presentation.view
{
    partial class ucSlideMenuUsers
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
            this.tDSADDUSERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSDELETEUSERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSTERMINALUSERMGRToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSSENDTOTERMINALToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSMKEYMANAGEMENTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMISSUECARDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDTBLACKLISTDOWNLOADToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDCBLACKLISTDELETEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tDSADDVISITORToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteVisitorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tDMVISITORSEARCHToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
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
            this.mnuMainMenu});
            this.ctmMain.Name = "contextMenuStrip1";
            this.ctmMain.Size = new System.Drawing.Size(236, 48);
            // 
            // mnuStart
            // 
            this.mnuStart.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tDSADDUSERToolStripMenuItem,
            this.tDSDELETEUSERToolStripMenuItem,
            this.tDSTERMINALUSERMGRToolStripMenuItem,
            this.tDSSENDTOTERMINALToolStripMenuItem,
            this.tDSMKEYMANAGEMENTToolStripMenuItem,
            this.tDMISSUECARDToolStripMenuItem,
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem});
            this.mnuStart.Name = "mnuStart";
            this.mnuStart.Size = new System.Drawing.Size(235, 22);
            this.mnuStart.Text = "TDM_USER_MANAGEMENT";
            // 
            // tDSADDUSERToolStripMenuItem
            // 
            this.tDSADDUSERToolStripMenuItem.Name = "tDSADDUSERToolStripMenuItem";
            this.tDSADDUSERToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSADDUSERToolStripMenuItem.Text = "TDS_ADD_USER";
            // 
            // tDSDELETEUSERToolStripMenuItem
            // 
            this.tDSDELETEUSERToolStripMenuItem.Name = "tDSDELETEUSERToolStripMenuItem";
            this.tDSDELETEUSERToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSDELETEUSERToolStripMenuItem.Text = "TDS_DELETE_USER";
            // 
            // tDSTERMINALUSERMGRToolStripMenuItem
            // 
            this.tDSTERMINALUSERMGRToolStripMenuItem.Name = "tDSTERMINALUSERMGRToolStripMenuItem";
            this.tDSTERMINALUSERMGRToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSTERMINALUSERMGRToolStripMenuItem.Text = "TDS_TERMINAL_USER_MGR";
            // 
            // tDSSENDTOTERMINALToolStripMenuItem
            // 
            this.tDSSENDTOTERMINALToolStripMenuItem.Name = "tDSSENDTOTERMINALToolStripMenuItem";
            this.tDSSENDTOTERMINALToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSSENDTOTERMINALToolStripMenuItem.Text = "TDM_SEND_TO_TERMINAL";
            // 
            // tDSMKEYMANAGEMENTToolStripMenuItem
            // 
            this.tDSMKEYMANAGEMENTToolStripMenuItem.Name = "tDSMKEYMANAGEMENTToolStripMenuItem";
            this.tDSMKEYMANAGEMENTToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSMKEYMANAGEMENTToolStripMenuItem.Text = "TDS_MKEY_MANAGEMENT";
            // 
            // tDMISSUECARDToolStripMenuItem
            // 
            this.tDMISSUECARDToolStripMenuItem.Name = "tDMISSUECARDToolStripMenuItem";
            this.tDMISSUECARDToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDMISSUECARDToolStripMenuItem.Text = "TDM_ISSUE_CARD";
            // 
            // tDSMANAGEMENTBLACKLISTToolStripMenuItem
            // 
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tDTBLACKLISTDOWNLOADToolStripMenuItem,
            this.tDCBLACKLISTDELETEToolStripMenuItem});
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem.Name = "tDSMANAGEMENTBLACKLISTToolStripMenuItem";
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem.Size = new System.Drawing.Size(246, 22);
            this.tDSMANAGEMENTBLACKLISTToolStripMenuItem.Text = "TDS_MANAGEMENT_BLACKLIST";
            // 
            // tDTBLACKLISTDOWNLOADToolStripMenuItem
            // 
            this.tDTBLACKLISTDOWNLOADToolStripMenuItem.Name = "tDTBLACKLISTDOWNLOADToolStripMenuItem";
            this.tDTBLACKLISTDOWNLOADToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.tDTBLACKLISTDOWNLOADToolStripMenuItem.Text = "TDT_BLACKLIST_DOWNLOAD";
            // 
            // tDCBLACKLISTDELETEToolStripMenuItem
            // 
            this.tDCBLACKLISTDELETEToolStripMenuItem.Name = "tDCBLACKLISTDELETEToolStripMenuItem";
            this.tDCBLACKLISTDELETEToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.tDCBLACKLISTDELETEToolStripMenuItem.Text = "TDT_DELETE_BLACKLIST";
            // 
            // mnuMainMenu
            // 
            this.mnuMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tDSADDVISITORToolStripMenuItem,
            this.deleteVisitorToolStripMenuItem,
            this.tDMVISITORSEARCHToolStripMenuItem});
            this.mnuMainMenu.Name = "mnuMainMenu";
            this.mnuMainMenu.Size = new System.Drawing.Size(235, 22);
            this.mnuMainMenu.Text = "TDM_VISITOR_MANAGEMENT";
            // 
            // tDSADDVISITORToolStripMenuItem
            // 
            this.tDSADDVISITORToolStripMenuItem.Name = "tDSADDVISITORToolStripMenuItem";
            this.tDSADDVISITORToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.tDSADDVISITORToolStripMenuItem.Text = "TDS_ADD_VISITOR";
            // 
            // deleteVisitorToolStripMenuItem
            // 
            this.deleteVisitorToolStripMenuItem.Name = "deleteVisitorToolStripMenuItem";
            this.deleteVisitorToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.deleteVisitorToolStripMenuItem.Text = "TDS_DELETE_VISITOR";
            // 
            // tDMVISITORSEARCHToolStripMenuItem
            // 
            this.tDMVISITORSEARCHToolStripMenuItem.Name = "tDMVISITORSEARCHToolStripMenuItem";
            this.tDMVISITORSEARCHToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.tDMVISITORSEARCHToolStripMenuItem.Text = "TDM_VISITOR_SEARCH";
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
            // ucSlideMenuUsers
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.Controls.Add(this.btnTop);
            this.Controls.Add(this.btnDown);
            this.Controls.Add(this.pnlMenuCtrl);
            this.DoubleBuffered = true;
            this.Name = "ucSlideMenuUsers";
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
        private System.Windows.Forms.ToolStripMenuItem tDSADDUSERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSDELETEUSERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSTERMINALUSERMGRToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSSENDTOTERMINALToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSMKEYMANAGEMENTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMISSUECARDToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSMANAGEMENTBLACKLISTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDSADDVISITORToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteVisitorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDMVISITORSEARCHToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDTBLACKLISTDOWNLOADToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tDCBLACKLISTDELETEToolStripMenuItem;

    }
}
