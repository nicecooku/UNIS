namespace unis.presentation.view.terminal
{
    partial class ucTerminalView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTerminalView));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnSendUserFileToTerminal = new unis.controls.LabelEx();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.btnSetAdmin = new unis.controls.LabelEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSetOption = new unis.controls.LabelEx();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.btnFirmware = new unis.controls.LabelEx();
            this.btnAdd = new unis.controls.LabelEx();
            this.btnDelete = new unis.controls.LabelEx();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pophelpCtrl = new unis.controls.PopupHelpCtrl();
            this.lsvTerminal = new unis.controls.ListViewCustomEx();
            this.labelEx2 = new unis.controls.LabelEx();
            this.btnSave = new unis.controls.LabelEx();
            this.btnRefresh = new unis.controls.LabelEx();
            this.btnSetColumns = new unis.controls.LabelEx();
            this.btnFind = new unis.controls.LabelEx();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(30, 30);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.btnSetColumns);
            this.pnlTop.Controls.Add(this.btnFind);
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 2;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnSendUserFileToTerminal
            // 
            this.btnSendUserFileToTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendUserFileToTerminal.AutoSize = true;
            this.btnSendUserFileToTerminal.BackColor = System.Drawing.Color.Transparent;
            this.btnSendUserFileToTerminal.ForeColor = System.Drawing.Color.White;
            this.btnSendUserFileToTerminal.Location = new System.Drawing.Point(831, 90);
            this.btnSendUserFileToTerminal.Name = "btnSendUserFileToTerminal";
            this.btnSendUserFileToTerminal.Size = new System.Drawing.Size(103, 12);
            this.btnSendUserFileToTerminal.TabIndex = 4;
            this.btnSendUserFileToTerminal.Text = "#사용자 파일 전송";
            this.btnSendUserFileToTerminal.TextColor = System.Drawing.Color.White;
            this.btnSendUserFileToTerminal.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSendUserFileToTerminal.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSendUserFileToTerminal.TextLength = 9F;
            this.btnSendUserFileToTerminal.Visible = false;
            this.btnSendUserFileToTerminal.Click += new System.EventHandler(this.btnSendUserFileToTerminal_Click);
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
            this.btnShwoSlideMenu.TabIndex = 6;
            this.btnShwoSlideMenu.TabStop = false;
            this.btnShwoSlideMenu.Click += new System.EventHandler(this.btnShwoSlideMenu_Click);
            // 
            // btnSetAdmin
            // 
            this.btnSetAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetAdmin.AutoSize = true;
            this.btnSetAdmin.BackColor = System.Drawing.Color.Transparent;
            this.btnSetAdmin.ForeColor = System.Drawing.Color.White;
            this.btnSetAdmin.Location = new System.Drawing.Point(831, 115);
            this.btnSetAdmin.Name = "btnSetAdmin";
            this.btnSetAdmin.Size = new System.Drawing.Size(115, 12);
            this.btnSetAdmin.TabIndex = 4;
            this.btnSetAdmin.Text = "#단말기 관리자 지정";
            this.btnSetAdmin.TextColor = System.Drawing.Color.White;
            this.btnSetAdmin.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetAdmin.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetAdmin.TextLength = 9F;
            this.btnSetAdmin.Visible = false;
            this.btnSetAdmin.Click += new System.EventHandler(this.btnSetAdmin_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(129, 19);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "단말기 리스트";
            // 
            // btnSetOption
            // 
            this.btnSetOption.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetOption.AutoSize = true;
            this.btnSetOption.BackColor = System.Drawing.Color.Transparent;
            this.btnSetOption.ForeColor = System.Drawing.Color.White;
            this.btnSetOption.Location = new System.Drawing.Point(831, 145);
            this.btnSetOption.Name = "btnSetOption";
            this.btnSetOption.Size = new System.Drawing.Size(103, 12);
            this.btnSetOption.TabIndex = 3;
            this.btnSetOption.Text = "#단말기 옵션 설정";
            this.btnSetOption.TextColor = System.Drawing.Color.White;
            this.btnSetOption.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetOption.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetOption.TextLength = 9F;
            this.btnSetOption.Visible = false;
            this.btnSetOption.Click += new System.EventHandler(this.btnSetOption_Click);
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
            // btnFirmware
            // 
            this.btnFirmware.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFirmware.AutoSize = true;
            this.btnFirmware.BackColor = System.Drawing.Color.Transparent;
            this.btnFirmware.ForeColor = System.Drawing.Color.White;
            this.btnFirmware.Location = new System.Drawing.Point(831, 175);
            this.btnFirmware.Name = "btnFirmware";
            this.btnFirmware.Size = new System.Drawing.Size(75, 12);
            this.btnFirmware.TabIndex = 2;
            this.btnFirmware.Text = "#펌웨어 전송";
            this.btnFirmware.TextColor = System.Drawing.Color.White;
            this.btnFirmware.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnFirmware.TextEnterColor = System.Drawing.Color.Empty;
            this.btnFirmware.TextLength = 9F;
            this.btnFirmware.Visible = false;
            this.btnFirmware.Click += new System.EventHandler(this.btnFirmware_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.AutoSize = true;
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(663, 115);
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
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.AutoSize = true;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(663, 90);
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
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlMain.Controls.Add(this.pophelpCtrl);
            this.pnlMain.Controls.Add(this.lsvTerminal);
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(600, 500);
            this.pnlMain.TabIndex = 3;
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
            this.pophelpCtrl.TabIndex = 4;
            this.pophelpCtrl.TextFontName = "Segoe UI";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvTerminal.AutoScroll = true;
            this.lsvTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.ColumnHeaderHeight = 30;
            this.lsvTerminal.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvTerminal.HideSelection = false;
            this.lsvTerminal.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvTerminal.ListContextMenu = null;
            this.lsvTerminal.Location = new System.Drawing.Point(20, 20);
            this.lsvTerminal.MouseHoverRecEvent = false;
            this.lsvTerminal.MultiSelect = true;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(560, 460);
            this.lsvTerminal.SmallImageList = this.imageList1;
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 1;
            this.lsvTerminal.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvTerminal_MouseClick);
            this.lsvTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvTerminal_MouseDoubleClick);
            // 
            // labelEx2
            // 
            this.labelEx2.AutoSize = true;
            this.labelEx2.BackColor = System.Drawing.Color.Transparent;
            this.labelEx2.ForeColor = System.Drawing.Color.White;
            this.labelEx2.Location = new System.Drawing.Point(549, 14);
            this.labelEx2.Name = "labelEx2";
            this.labelEx2.Size = new System.Drawing.Size(165, 19);
            this.labelEx2.TabIndex = 4;
            this.labelEx2.Text = "#사용자 파일 전송";
            this.labelEx2.TextColor = System.Drawing.Color.White;
            this.labelEx2.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.labelEx2.TextEnterColor = System.Drawing.Color.Empty;
            this.labelEx2.TextLength = 9F;
            this.labelEx2.Click += new System.EventHandler(this.btnSendUserFileToTerminal_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = true;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(888, 20);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 12);
            this.btnSave.TabIndex = 14;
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
            this.btnRefresh.Location = new System.Drawing.Point(818, 20);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(35, 12);
            this.btnRefresh.TabIndex = 13;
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
            this.btnSetColumns.Location = new System.Drawing.Point(726, 20);
            this.btnSetColumns.Name = "btnSetColumns";
            this.btnSetColumns.Size = new System.Drawing.Size(59, 12);
            this.btnSetColumns.TabIndex = 12;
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
            this.btnFind.Location = new System.Drawing.Point(628, 20);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(35, 12);
            this.btnFind.TabIndex = 11;
            this.btnFind.Text = "#찾기";
            this.btnFind.TextColor = System.Drawing.Color.White;
            this.btnFind.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnFind.TextEnterColor = System.Drawing.Color.Empty;
            this.btnFind.TextLength = 9F;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // ucTerminalView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnSendUserFileToTerminal);
            this.Controls.Add(this.btnSetAdmin);
            this.Controls.Add(this.btnSetOption);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnFirmware);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.DoubleBuffered = true;
            this.Name = "ucTerminalView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucTerminalView_Resize);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewCustomEx lsvTerminal;
        private System.Windows.Forms.Panel pnlTop;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label lblTitle;
        public unis.controls.LabelEx btnDelete;
        public unis.controls.LabelEx btnAdd;
        private unis.controls.LabelEx labelEx2;
        public unis.controls.LabelEx btnSetAdmin;
        public unis.controls.LabelEx btnFirmware;
        public unis.controls.LabelEx btnSendUserFileToTerminal;
        private System.Windows.Forms.Panel pnlMain;
        public unis.controls.LabelEx btnSetOption;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        private controls.PopupHelpCtrl pophelpCtrl;
        public controls.LabelEx btnSave;
        public controls.LabelEx btnRefresh;
        public controls.LabelEx btnSetColumns;
        public controls.LabelEx btnFind;
    }
}
