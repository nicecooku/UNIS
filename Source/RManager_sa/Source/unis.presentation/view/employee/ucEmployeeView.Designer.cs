namespace unis.presentation.view.user
{
    partial class ucEmployee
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucEmployee));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnSave = new unis.controls.LabelEx();
            this.btnRefresh = new unis.controls.LabelEx();
            this.btnSetColumns = new unis.controls.LabelEx();
            this.btnFind = new unis.controls.LabelEx();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnMobileKeyMgr = new unis.controls.LabelEx();
            this.btnSearchAuthMethod = new unis.controls.LabelEx();
            this.btnTerminalUsrMgr = new unis.controls.LabelEx();
            this.btnSendUserToTerminal = new unis.controls.LabelEx();
            this.btnDelete = new unis.controls.LabelEx();
            this.btnClearCardNum = new unis.controls.LabelEx();
            this.btnAdd = new unis.controls.LabelEx();
            this.ctmColList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetColumn = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnu_findUser = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pnlMain = new unis.controls.PanelEx();
            this.lsvEmployee = new unis.controls.ListViewCustomEx();
            this.pophelpCtrl = new unis.controls.PopupHelpCtrl();
            this.pnlUserInfo = new System.Windows.Forms.Panel();
            this.rdbAuthAnd = new System.Windows.Forms.RadioButton();
            this.rdbAuthOR = new System.Windows.Forms.RadioButton();
            this.lblFaceNo = new System.Windows.Forms.Label();
            this.lblCardNo = new System.Windows.Forms.Label();
            this.lblFPNo = new System.Windows.Forms.Label();
            this.lblAuthCombination = new System.Windows.Forms.Label();
            this.chkFP = new unis.controls.CheckBoxEx();
            this.chkFPCard = new unis.controls.CheckBoxEx();
            this.chkPw = new unis.controls.CheckBoxEx();
            this.chkCard = new unis.controls.CheckBoxEx();
            this.chkFace = new unis.controls.CheckBoxEx();
            this.chkMobileKey = new unis.controls.CheckBoxEx();
            this.txtUsrInfo_lastAuthTime = new System.Windows.Forms.Label();
            this.txtUsrInfo_notice = new System.Windows.Forms.Label();
            this.txtUsrInfo_name = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUsrInfo_notice = new System.Windows.Forms.Label();
            this.lblUsrInfo_name = new System.Windows.Forms.Label();
            this.txtUsrInfo_ID = new System.Windows.Forms.Label();
            this.lblUsrInfo_ID = new System.Windows.Forms.Label();
            this.picUser = new System.Windows.Forms.PictureBox();
            this.chkIris = new unis.controls.CheckBoxEx();
            this.lblIrisNo = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.ctmColList.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlUserInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.btnSetColumns);
            this.pnlTop.Controls.Add(this.btnFind);
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 1;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = true;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(887, 25);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 12);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "#저장";
            this.btnSave.TextColor = System.Drawing.Color.White;
            this.btnSave.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSave.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSave.TextLength = 9F;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(817, 25);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(35, 12);
            this.btnRefresh.TabIndex = 17;
            this.btnRefresh.Text = "#갱신";
            this.btnRefresh.TextColor = System.Drawing.Color.White;
            this.btnRefresh.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRefresh.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRefresh.TextLength = 9F;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnSetColumns
            // 
            this.btnSetColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetColumns.AutoSize = true;
            this.btnSetColumns.BackColor = System.Drawing.Color.Transparent;
            this.btnSetColumns.ForeColor = System.Drawing.Color.White;
            this.btnSetColumns.Location = new System.Drawing.Point(725, 25);
            this.btnSetColumns.Name = "btnSetColumns";
            this.btnSetColumns.Size = new System.Drawing.Size(59, 12);
            this.btnSetColumns.TabIndex = 16;
            this.btnSetColumns.Text = "#컬럼설정";
            this.btnSetColumns.TextColor = System.Drawing.Color.White;
            this.btnSetColumns.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetColumns.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetColumns.TextLength = 9F;
            this.btnSetColumns.Click += new System.EventHandler(this.btnSetColumns_Click);
            // 
            // btnFind
            // 
            this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFind.AutoSize = true;
            this.btnFind.BackColor = System.Drawing.Color.Transparent;
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(627, 25);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(35, 12);
            this.btnFind.TabIndex = 15;
            this.btnFind.Text = "#찾기";
            this.btnFind.TextColor = System.Drawing.Color.White;
            this.btnFind.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnFind.TextEnterColor = System.Drawing.Color.Empty;
            this.btnFind.TextLength = 9F;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // btnShwoSlideMenu
            // 
            this.btnShwoSlideMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnShwoSlideMenu.BackgroundImage = global::unis.presentation.Properties.Resources.bt_right_nev;
            this.btnShwoSlideMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnShwoSlideMenu.ButtonDown = global::unis.presentation.Properties.Resources.bt_right_nev_click;
            this.btnShwoSlideMenu.ButtonEnter = null;
            this.btnShwoSlideMenu.ButtonLeave = null;
            this.btnShwoSlideMenu.ButtonText = "";
            this.btnShwoSlideMenu.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnShwoSlideMenu.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnShwoSlideMenu.ButtonTextSize = 1;
            this.btnShwoSlideMenu.ButtonUp = global::unis.presentation.Properties.Resources.bt_right_nev;
            this.btnShwoSlideMenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnShwoSlideMenu.Location = new System.Drawing.Point(963, 0);
            this.btnShwoSlideMenu.Name = "btnShwoSlideMenu";
            this.btnShwoSlideMenu.Size = new System.Drawing.Size(50, 60);
            this.btnShwoSlideMenu.TabIndex = 5;
            this.btnShwoSlideMenu.TabStop = false;
            this.btnShwoSlideMenu.Click += new System.EventHandler(this.btnShwoSlideMenu_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImage = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.ButtonDown = global::unis.presentation.Properties.Resources.bt_icon_home_click;
            this.btnHome.ButtonEnter = null;
            this.btnHome.ButtonLeave = null;
            this.btnHome.ButtonText = "";
            this.btnHome.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHome.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnHome.ButtonTextSize = 1;
            this.btnHome.ButtonUp = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnHome.Location = new System.Drawing.Point(3, 7);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(40, 40);
            this.btnHome.TabIndex = 4;
            this.btnHome.TabStop = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(129, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "사용자 리스트";
            // 
            // btnMobileKeyMgr
            // 
            this.btnMobileKeyMgr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMobileKeyMgr.AutoSize = true;
            this.btnMobileKeyMgr.BackColor = System.Drawing.Color.Transparent;
            this.btnMobileKeyMgr.Enabled = false;
            this.btnMobileKeyMgr.ForeColor = System.Drawing.Color.White;
            this.btnMobileKeyMgr.Location = new System.Drawing.Point(839, 94);
            this.btnMobileKeyMgr.Name = "btnMobileKeyMgr";
            this.btnMobileKeyMgr.Size = new System.Drawing.Size(115, 12);
            this.btnMobileKeyMgr.TabIndex = 4;
            this.btnMobileKeyMgr.Text = "#모바일키 발급 관리";
            this.btnMobileKeyMgr.TextColor = System.Drawing.Color.White;
            this.btnMobileKeyMgr.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnMobileKeyMgr.TextEnterColor = System.Drawing.Color.Empty;
            this.btnMobileKeyMgr.TextLength = 9F;
            this.btnMobileKeyMgr.Visible = false;
            this.btnMobileKeyMgr.Click += new System.EventHandler(this.btnMobileKeyMgr_Click);
            // 
            // btnSearchAuthMethod
            // 
            this.btnSearchAuthMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchAuthMethod.AutoSize = true;
            this.btnSearchAuthMethod.BackColor = System.Drawing.Color.Transparent;
            this.btnSearchAuthMethod.Enabled = false;
            this.btnSearchAuthMethod.ForeColor = System.Drawing.Color.White;
            this.btnSearchAuthMethod.Location = new System.Drawing.Point(671, 119);
            this.btnSearchAuthMethod.Name = "btnSearchAuthMethod";
            this.btnSearchAuthMethod.Size = new System.Drawing.Size(91, 12);
            this.btnSearchAuthMethod.TabIndex = 4;
            this.btnSearchAuthMethod.Text = "#인증 방식 조회";
            this.btnSearchAuthMethod.TextColor = System.Drawing.Color.White;
            this.btnSearchAuthMethod.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchAuthMethod.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSearchAuthMethod.TextLength = 9F;
            this.btnSearchAuthMethod.Visible = false;
            this.btnSearchAuthMethod.Click += new System.EventHandler(this.btnSearchAuthMethod_Click);
            // 
            // btnTerminalUsrMgr
            // 
            this.btnTerminalUsrMgr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTerminalUsrMgr.AutoSize = true;
            this.btnTerminalUsrMgr.BackColor = System.Drawing.Color.Transparent;
            this.btnTerminalUsrMgr.Enabled = false;
            this.btnTerminalUsrMgr.ForeColor = System.Drawing.Color.White;
            this.btnTerminalUsrMgr.Location = new System.Drawing.Point(839, 119);
            this.btnTerminalUsrMgr.Name = "btnTerminalUsrMgr";
            this.btnTerminalUsrMgr.Size = new System.Drawing.Size(75, 12);
            this.btnTerminalUsrMgr.TabIndex = 3;
            this.btnTerminalUsrMgr.Text = "#사용자 관리";
            this.btnTerminalUsrMgr.TextColor = System.Drawing.Color.White;
            this.btnTerminalUsrMgr.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnTerminalUsrMgr.TextEnterColor = System.Drawing.Color.Empty;
            this.btnTerminalUsrMgr.TextLength = 9F;
            this.btnTerminalUsrMgr.Visible = false;
            this.btnTerminalUsrMgr.Click += new System.EventHandler(this.btnTerminalUsrMgr_Click);
            // 
            // btnSendUserToTerminal
            // 
            this.btnSendUserToTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendUserToTerminal.AutoSize = true;
            this.btnSendUserToTerminal.BackColor = System.Drawing.Color.Transparent;
            this.btnSendUserToTerminal.Enabled = false;
            this.btnSendUserToTerminal.ForeColor = System.Drawing.Color.White;
            this.btnSendUserToTerminal.Location = new System.Drawing.Point(839, 148);
            this.btnSendUserToTerminal.Name = "btnSendUserToTerminal";
            this.btnSendUserToTerminal.Size = new System.Drawing.Size(75, 12);
            this.btnSendUserToTerminal.TabIndex = 2;
            this.btnSendUserToTerminal.Text = "#단말기 전송";
            this.btnSendUserToTerminal.TextColor = System.Drawing.Color.White;
            this.btnSendUserToTerminal.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSendUserToTerminal.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSendUserToTerminal.TextLength = 9F;
            this.btnSendUserToTerminal.Visible = false;
            this.btnSendUserToTerminal.Click += new System.EventHandler(this.btnSendUserToTerminal_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.AutoSize = true;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.Enabled = false;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(839, 177);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(35, 12);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "#삭제";
            this.btnDelete.TextColor = System.Drawing.Color.White;
            this.btnDelete.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnDelete.TextEnterColor = System.Drawing.Color.Empty;
            this.btnDelete.TextLength = 9F;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClearCardNum
            // 
            this.btnClearCardNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearCardNum.AutoSize = true;
            this.btnClearCardNum.BackColor = System.Drawing.Color.Transparent;
            this.btnClearCardNum.ForeColor = System.Drawing.Color.White;
            this.btnClearCardNum.Location = new System.Drawing.Point(671, 94);
            this.btnClearCardNum.Name = "btnClearCardNum";
            this.btnClearCardNum.Size = new System.Drawing.Size(111, 12);
            this.btnClearCardNum.TabIndex = 0;
            this.btnClearCardNum.Text = "Clear CardNumber";
            this.btnClearCardNum.TextColor = System.Drawing.Color.White;
            this.btnClearCardNum.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnClearCardNum.TextEnterColor = System.Drawing.Color.Empty;
            this.btnClearCardNum.TextLength = 9F;
            this.btnClearCardNum.Visible = false;
            this.btnClearCardNum.Click += new System.EventHandler(this.btnClearCardNum_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.AutoSize = true;
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.Enabled = false;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(671, 140);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(35, 12);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "#추가";
            this.btnAdd.TextColor = System.Drawing.Color.White;
            this.btnAdd.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnAdd.TextEnterColor = System.Drawing.Color.Empty;
            this.btnAdd.TextLength = 9F;
            this.btnAdd.Visible = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ctmColList
            // 
            this.ctmColList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuRefresh,
            this.mnuSetColumn,
            this.toolStripMenuItem1,
            this.mnu_findUser});
            this.ctmColList.Name = "ctmColList";
            this.ctmColList.Size = new System.Drawing.Size(139, 76);
            // 
            // mnuRefresh
            // 
            this.mnuRefresh.Image = global::unis.presentation.Properties.Resources.refresh;
            this.mnuRefresh.Name = "mnuRefresh";
            this.mnuRefresh.Size = new System.Drawing.Size(138, 22);
            this.mnuRefresh.Text = "&Refresh";
            this.mnuRefresh.Click += new System.EventHandler(this.mnuRefresh_Click);
            // 
            // mnuSetColumn
            // 
            this.mnuSetColumn.Image = global::unis.presentation.Properties.Resources.app_add;
            this.mnuSetColumn.Name = "mnuSetColumn";
            this.mnuSetColumn.Size = new System.Drawing.Size(138, 22);
            this.mnuSetColumn.Text = "&Set Column";
            this.mnuSetColumn.Click += new System.EventHandler(this.mnuSetColumn_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(135, 6);
            // 
            // mnu_findUser
            // 
            this.mnu_findUser.Image = global::unis.presentation.Properties.Resources.search;
            this.mnu_findUser.Name = "mnu_findUser";
            this.mnu_findUser.Size = new System.Drawing.Size(138, 22);
            this.mnu_findUser.Text = "&Find User";
            this.mnu_findUser.Click += new System.EventHandler(this.mnu_findUser_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(30, 30);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlMain.Controls.Add(this.lsvEmployee);
            this.pnlMain.Controls.Add(this.pophelpCtrl);
            this.pnlMain.DoubleBuffered = true;
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.ShowScrollbar = false;
            this.pnlMain.Size = new System.Drawing.Size(600, 500);
            this.pnlMain.TabIndex = 2;
            // 
            // lsvEmployee
            // 
            this.lsvEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvEmployee.CheckBoxes = true;
            this.lsvEmployee.ColumnHeaderHeight = 30;
            this.lsvEmployee.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvEmployee.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvEmployee.HideSelection = false;
            this.lsvEmployee.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvEmployee.ListContextMenu = null;
            this.lsvEmployee.Location = new System.Drawing.Point(20, 20);
            this.lsvEmployee.MouseHoverRecEvent = false;
            this.lsvEmployee.MultiSelect = true;
            this.lsvEmployee.Name = "lsvEmployee";
            this.lsvEmployee.PageRowCount = 1000;
            this.lsvEmployee.Paging = false;
            this.lsvEmployee.Size = new System.Drawing.Size(560, 460);
            this.lsvEmployee.SmallImageList = this.imageList1;
            this.lsvEmployee.SortList = true;
            this.lsvEmployee.TabIndex = 0;
            this.lsvEmployee.Visitor = false;
            this.lsvEmployee.onPageChanged += new unis.controls.ListViewCustomEx.PageButtonClickDelegate(this.lsvEmployee_PageChanged);
            this.lsvEmployee.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvEmployee_MouseClick);
            this.lsvEmployee.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvEmployee_MouseDoubleClick);
            // 
            // pophelpCtrl
            // 
            this.pophelpCtrl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pophelpCtrl.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pophelpCtrl.BackgroundImage")));
            this.pophelpCtrl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pophelpCtrl.F1HelpText = "";
            this.pophelpCtrl.Location = new System.Drawing.Point(565, 3);
            this.pophelpCtrl.MaximumSize = new System.Drawing.Size(25, 25);
            this.pophelpCtrl.Name = "pophelpCtrl";
            this.pophelpCtrl.Size = new System.Drawing.Size(15, 15);
            this.pophelpCtrl.TextFontName = "Segoe UI";
            // 
            // pnlUserInfo
            // 
            this.pnlUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUserInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.pnlUserInfo.Controls.Add(this.lblIrisNo);
            this.pnlUserInfo.Controls.Add(this.chkIris);
            this.pnlUserInfo.Controls.Add(this.rdbAuthAnd);
            this.pnlUserInfo.Controls.Add(this.rdbAuthOR);
            this.pnlUserInfo.Controls.Add(this.lblFaceNo);
            this.pnlUserInfo.Controls.Add(this.lblCardNo);
            this.pnlUserInfo.Controls.Add(this.lblFPNo);
            this.pnlUserInfo.Controls.Add(this.lblAuthCombination);
            this.pnlUserInfo.Controls.Add(this.chkFP);
            this.pnlUserInfo.Controls.Add(this.chkFPCard);
            this.pnlUserInfo.Controls.Add(this.chkPw);
            this.pnlUserInfo.Controls.Add(this.chkCard);
            this.pnlUserInfo.Controls.Add(this.chkFace);
            this.pnlUserInfo.Controls.Add(this.chkMobileKey);
            this.pnlUserInfo.Controls.Add(this.txtUsrInfo_lastAuthTime);
            this.pnlUserInfo.Controls.Add(this.txtUsrInfo_notice);
            this.pnlUserInfo.Controls.Add(this.txtUsrInfo_name);
            this.pnlUserInfo.Controls.Add(this.label1);
            this.pnlUserInfo.Controls.Add(this.lblUsrInfo_notice);
            this.pnlUserInfo.Controls.Add(this.lblUsrInfo_name);
            this.pnlUserInfo.Controls.Add(this.txtUsrInfo_ID);
            this.pnlUserInfo.Controls.Add(this.lblUsrInfo_ID);
            this.pnlUserInfo.Controls.Add(this.picUser);
            this.pnlUserInfo.Location = new System.Drawing.Point(305, 484);
            this.pnlUserInfo.Name = "pnlUserInfo";
            this.pnlUserInfo.Size = new System.Drawing.Size(705, 201);
            this.pnlUserInfo.TabIndex = 3;
            this.pnlUserInfo.Visible = false;
            // 
            // rdbAuthAnd
            // 
            this.rdbAuthAnd.AutoSize = true;
            this.rdbAuthAnd.Checked = true;
            this.rdbAuthAnd.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.rdbAuthAnd.Location = new System.Drawing.Point(143, 136);
            this.rdbAuthAnd.Name = "rdbAuthAnd";
            this.rdbAuthAnd.Size = new System.Drawing.Size(48, 16);
            this.rdbAuthAnd.TabIndex = 48;
            this.rdbAuthAnd.TabStop = true;
            this.rdbAuthAnd.Text = "AND";
            this.rdbAuthAnd.UseVisualStyleBackColor = true;
            // 
            // rdbAuthOR
            // 
            this.rdbAuthOR.AutoSize = true;
            this.rdbAuthOR.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.rdbAuthOR.Location = new System.Drawing.Point(97, 136);
            this.rdbAuthOR.Name = "rdbAuthOR";
            this.rdbAuthOR.Size = new System.Drawing.Size(40, 16);
            this.rdbAuthOR.TabIndex = 48;
            this.rdbAuthOR.Text = "OR";
            this.rdbAuthOR.UseVisualStyleBackColor = true;
            // 
            // lblFaceNo
            // 
            this.lblFaceNo.AutoSize = true;
            this.lblFaceNo.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblFaceNo.Location = new System.Drawing.Point(442, 182);
            this.lblFaceNo.Name = "lblFaceNo";
            this.lblFaceNo.Size = new System.Drawing.Size(11, 12);
            this.lblFaceNo.TabIndex = 40;
            this.lblFaceNo.Text = "0";
            // 
            // lblCardNo
            // 
            this.lblCardNo.AutoSize = true;
            this.lblCardNo.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblCardNo.Location = new System.Drawing.Point(348, 182);
            this.lblCardNo.Name = "lblCardNo";
            this.lblCardNo.Size = new System.Drawing.Size(11, 12);
            this.lblCardNo.TabIndex = 40;
            this.lblCardNo.Text = "0";
            // 
            // lblFPNo
            // 
            this.lblFPNo.AutoSize = true;
            this.lblFPNo.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblFPNo.Location = new System.Drawing.Point(18, 182);
            this.lblFPNo.Name = "lblFPNo";
            this.lblFPNo.Size = new System.Drawing.Size(11, 12);
            this.lblFPNo.TabIndex = 40;
            this.lblFPNo.Text = "0";
            // 
            // lblAuthCombination
            // 
            this.lblAuthCombination.AutoSize = true;
            this.lblAuthCombination.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblAuthCombination.Location = new System.Drawing.Point(14, 138);
            this.lblAuthCombination.Name = "lblAuthCombination";
            this.lblAuthCombination.Size = new System.Drawing.Size(63, 12);
            this.lblAuthCombination.TabIndex = 40;
            this.lblAuthCombination.Text = "#인증 조홥";
            // 
            // chkFP
            // 
            this.chkFP.AutoSize = true;
            this.chkFP.BackColor = System.Drawing.Color.Transparent;
            this.chkFP.Checked = false;
            this.chkFP.CheckedImg = null;
            this.chkFP.CheckText = "#지문";
            this.chkFP.Enabled = false;
            this.chkFP.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkFP.Location = new System.Drawing.Point(18, 160);
            this.chkFP.Name = "chkFP";
            this.chkFP.NotCheckedImg = null;
            this.chkFP.Size = new System.Drawing.Size(57, 19);
            this.chkFP.TabIndex = 42;
            // 
            // chkFPCard
            // 
            this.chkFPCard.AutoSize = true;
            this.chkFPCard.BackColor = System.Drawing.Color.Transparent;
            this.chkFPCard.Checked = false;
            this.chkFPCard.CheckedImg = null;
            this.chkFPCard.CheckText = "#지문카드";
            this.chkFPCard.Enabled = false;
            this.chkFPCard.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkFPCard.Location = new System.Drawing.Point(112, 160);
            this.chkFPCard.Name = "chkFPCard";
            this.chkFPCard.NotCheckedImg = null;
            this.chkFPCard.Size = new System.Drawing.Size(81, 19);
            this.chkFPCard.TabIndex = 43;
            // 
            // chkPw
            // 
            this.chkPw.AutoSize = true;
            this.chkPw.BackColor = System.Drawing.Color.Transparent;
            this.chkPw.Checked = false;
            this.chkPw.CheckedImg = null;
            this.chkPw.CheckText = "#비밀번호";
            this.chkPw.Enabled = false;
            this.chkPw.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkPw.Location = new System.Drawing.Point(230, 160);
            this.chkPw.Name = "chkPw";
            this.chkPw.NotCheckedImg = null;
            this.chkPw.Size = new System.Drawing.Size(81, 19);
            this.chkPw.TabIndex = 44;
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.BackColor = System.Drawing.Color.Transparent;
            this.chkCard.Checked = false;
            this.chkCard.CheckedImg = null;
            this.chkCard.CheckText = "#카드";
            this.chkCard.Enabled = false;
            this.chkCard.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkCard.Location = new System.Drawing.Point(348, 160);
            this.chkCard.Name = "chkCard";
            this.chkCard.NotCheckedImg = null;
            this.chkCard.Size = new System.Drawing.Size(57, 19);
            this.chkCard.TabIndex = 45;
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.BackColor = System.Drawing.Color.Transparent;
            this.chkFace.Checked = false;
            this.chkFace.CheckedImg = null;
            this.chkFace.CheckText = "#얼굴";
            this.chkFace.Enabled = false;
            this.chkFace.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkFace.Location = new System.Drawing.Point(442, 160);
            this.chkFace.Name = "chkFace";
            this.chkFace.NotCheckedImg = null;
            this.chkFace.Size = new System.Drawing.Size(57, 19);
            this.chkFace.TabIndex = 46;
            // 
            // chkMobileKey
            // 
            this.chkMobileKey.AutoSize = true;
            this.chkMobileKey.BackColor = System.Drawing.Color.Transparent;
            this.chkMobileKey.Checked = false;
            this.chkMobileKey.CheckedImg = null;
            this.chkMobileKey.CheckText = "#모바일키";
            this.chkMobileKey.Enabled = false;
            this.chkMobileKey.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkMobileKey.Location = new System.Drawing.Point(536, 160);
            this.chkMobileKey.Name = "chkMobileKey";
            this.chkMobileKey.NotCheckedImg = null;
            this.chkMobileKey.Size = new System.Drawing.Size(81, 19);
            this.chkMobileKey.TabIndex = 47;
            // 
            // txtUsrInfo_lastAuthTime
            // 
            this.txtUsrInfo_lastAuthTime.AutoSize = true;
            this.txtUsrInfo_lastAuthTime.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtUsrInfo_lastAuthTime.Location = new System.Drawing.Point(513, 24);
            this.txtUsrInfo_lastAuthTime.Name = "txtUsrInfo_lastAuthTime";
            this.txtUsrInfo_lastAuthTime.Size = new System.Drawing.Size(35, 12);
            this.txtUsrInfo_lastAuthTime.TabIndex = 1;
            this.txtUsrInfo_lastAuthTime.Text = "#이름";
            // 
            // txtUsrInfo_notice
            // 
            this.txtUsrInfo_notice.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtUsrInfo_notice.Location = new System.Drawing.Point(215, 80);
            this.txtUsrInfo_notice.Name = "txtUsrInfo_notice";
            this.txtUsrInfo_notice.Size = new System.Drawing.Size(402, 72);
            this.txtUsrInfo_notice.TabIndex = 1;
            this.txtUsrInfo_notice.Text = "#공지사항";
            // 
            // txtUsrInfo_name
            // 
            this.txtUsrInfo_name.AutoSize = true;
            this.txtUsrInfo_name.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtUsrInfo_name.Location = new System.Drawing.Point(215, 52);
            this.txtUsrInfo_name.Name = "txtUsrInfo_name";
            this.txtUsrInfo_name.Size = new System.Drawing.Size(35, 12);
            this.txtUsrInfo_name.TabIndex = 1;
            this.txtUsrInfo_name.Text = "#이름";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1.Location = new System.Drawing.Point(394, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Last Authentication";
            // 
            // lblUsrInfo_notice
            // 
            this.lblUsrInfo_notice.AutoSize = true;
            this.lblUsrInfo_notice.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblUsrInfo_notice.Location = new System.Drawing.Point(130, 80);
            this.lblUsrInfo_notice.Name = "lblUsrInfo_notice";
            this.lblUsrInfo_notice.Size = new System.Drawing.Size(59, 12);
            this.lblUsrInfo_notice.TabIndex = 1;
            this.lblUsrInfo_notice.Text = "#공지사항";
            // 
            // lblUsrInfo_name
            // 
            this.lblUsrInfo_name.AutoSize = true;
            this.lblUsrInfo_name.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblUsrInfo_name.Location = new System.Drawing.Point(130, 52);
            this.lblUsrInfo_name.Name = "lblUsrInfo_name";
            this.lblUsrInfo_name.Size = new System.Drawing.Size(35, 12);
            this.lblUsrInfo_name.TabIndex = 1;
            this.lblUsrInfo_name.Text = "#이름";
            // 
            // txtUsrInfo_ID
            // 
            this.txtUsrInfo_ID.AutoSize = true;
            this.txtUsrInfo_ID.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.txtUsrInfo_ID.Location = new System.Drawing.Point(215, 24);
            this.txtUsrInfo_ID.Name = "txtUsrInfo_ID";
            this.txtUsrInfo_ID.Size = new System.Drawing.Size(47, 12);
            this.txtUsrInfo_ID.TabIndex = 1;
            this.txtUsrInfo_ID.Text = "#아이디";
            // 
            // lblUsrInfo_ID
            // 
            this.lblUsrInfo_ID.AutoSize = true;
            this.lblUsrInfo_ID.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblUsrInfo_ID.Location = new System.Drawing.Point(130, 24);
            this.lblUsrInfo_ID.Name = "lblUsrInfo_ID";
            this.lblUsrInfo_ID.Size = new System.Drawing.Size(47, 12);
            this.lblUsrInfo_ID.TabIndex = 1;
            this.lblUsrInfo_ID.Text = "#아이디";
            // 
            // picUser
            // 
            this.picUser.BackgroundImage = global::unis.presentation.Properties.Resources.user;
            this.picUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUser.Location = new System.Drawing.Point(16, 17);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(94, 109);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picUser.TabIndex = 0;
            this.picUser.TabStop = false;
            // 
            // chkIris
            // 
            this.chkIris.AutoSize = true;
            this.chkIris.BackColor = System.Drawing.Color.Transparent;
            this.chkIris.Checked = false;
            this.chkIris.CheckedImg = null;
            this.chkIris.CheckText = "#얼굴";
            this.chkIris.Enabled = false;
            this.chkIris.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.chkIris.Location = new System.Drawing.Point(637, 160);
            this.chkIris.Name = "chkIris";
            this.chkIris.NotCheckedImg = null;
            this.chkIris.Size = new System.Drawing.Size(57, 19);
            this.chkIris.TabIndex = 49;
            // 
            // lblIrisNo
            // 
            this.lblIrisNo.AutoSize = true;
            this.lblIrisNo.ForeColor = System.Drawing.SystemColors.AppWorkspace;
            this.lblIrisNo.Location = new System.Drawing.Point(638, 182);
            this.lblIrisNo.Name = "lblIrisNo";
            this.lblIrisNo.Size = new System.Drawing.Size(11, 12);
            this.lblIrisNo.TabIndex = 50;
            this.lblIrisNo.Text = "0";
            // 
            // ucEmployee
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnMobileKeyMgr);
            this.Controls.Add(this.btnSearchAuthMethod);
            this.Controls.Add(this.btnTerminalUsrMgr);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSendUserToTerminal);
            this.Controls.Add(this.pnlUserInfo);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.btnClearCardNum);
            this.Name = "ucEmployee";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucEmployee_Resize);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.ctmColList.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlUserInfo.ResumeLayout(false);
            this.pnlUserInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //private unis.controls.ListViewEx lsvEmployee;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ContextMenuStrip ctmColList;
        private System.Windows.Forms.ToolStripMenuItem mnuRefresh;
        private System.Windows.Forms.ToolStripMenuItem mnuSetColumn;
        private unis.controls.PanelEx pnlMain;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mnu_findUser;
        private System.Windows.Forms.ImageList imageList1;
        public unis.controls.LabelEx btnDelete;
        public unis.controls.LabelEx btnAdd;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        public unis.controls.LabelEx btnTerminalUsrMgr;
        public unis.controls.LabelEx btnSendUserToTerminal;
        public unis.controls.LabelEx btnSearchAuthMethod;
        private unis.controls.PopupHelpCtrl pophelpCtrl;
        public controls.LabelEx btnMobileKeyMgr;
        public controls.LabelEx btnClearCardNum;
        private System.Windows.Forms.Panel pnlUserInfo;
        private System.Windows.Forms.Label lblUsrInfo_name;
        private System.Windows.Forms.Label lblUsrInfo_ID;
        private System.Windows.Forms.PictureBox picUser;
        private System.Windows.Forms.RadioButton rdbAuthAnd;
        private System.Windows.Forms.RadioButton rdbAuthOR;
        private System.Windows.Forms.Label lblAuthCombination;
        private controls.CheckBoxEx chkFP;
        private controls.CheckBoxEx chkFPCard;
        private controls.CheckBoxEx chkPw;
        private controls.CheckBoxEx chkCard;
        private controls.CheckBoxEx chkFace;
        private controls.CheckBoxEx chkMobileKey;
        private System.Windows.Forms.Label lblFaceNo;
        private System.Windows.Forms.Label lblCardNo;
        private System.Windows.Forms.Label lblFPNo;
        private System.Windows.Forms.Label txtUsrInfo_name;
        private System.Windows.Forms.Label txtUsrInfo_ID;
        private System.Windows.Forms.Label txtUsrInfo_notice;
        private System.Windows.Forms.Label lblUsrInfo_notice;
        private System.Windows.Forms.Label txtUsrInfo_lastAuthTime;
        private System.Windows.Forms.Label label1;
        public controls.LabelEx btnSave;
        public controls.LabelEx btnRefresh;
        public controls.LabelEx btnSetColumns;
        public controls.LabelEx btnFind;
        private controls.ListViewCustomEx lsvEmployee;
        private System.Windows.Forms.Label lblIrisNo;
        private controls.CheckBoxEx chkIris;

 
    
 
        
    
     
    }
}
