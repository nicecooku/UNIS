namespace unis.presentation.view.blacklist
{
    partial class ucBlacklistView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucBlacklistView));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnSetColumns = new unis.controls.LabelEx();
            this.btnFind = new unis.controls.LabelEx();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDownload = new unis.controls.LabelEx();
            this.btnDelete = new unis.controls.LabelEx();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.lsvBlacklist = new unis.controls.ListViewCustomEx();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_class = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accessgroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_regdate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pophelpCtrl = new unis.controls.PopupHelpCtrl();
            this.btnSave = new unis.controls.LabelEx();
            this.btnRefresh = new unis.controls.LabelEx();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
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
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnSetColumns
            // 
            this.btnSetColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetColumns.AutoSize = true;
            this.btnSetColumns.BackColor = System.Drawing.Color.Transparent;
            this.btnSetColumns.ForeColor = System.Drawing.Color.White;
            this.btnSetColumns.Location = new System.Drawing.Point(518, 24);
            this.btnSetColumns.Name = "btnSetColumns";
            this.btnSetColumns.Size = new System.Drawing.Size(59, 12);
            this.btnSetColumns.TabIndex = 10;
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
            this.btnFind.Location = new System.Drawing.Point(420, 24);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(35, 12);
            this.btnFind.TabIndex = 9;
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
            this.btnShwoSlideMenu.TabIndex = 6;
            this.btnShwoSlideMenu.TabStop = false;
            this.btnShwoSlideMenu.Click += new System.EventHandler(this.btnShwoSlideMenu_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(48, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(167, 19);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "블랙리스트 리스트";
            // 
            // btnDownload
            // 
            this.btnDownload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDownload.AutoSize = true;
            this.btnDownload.BackColor = System.Drawing.Color.Transparent;
            this.btnDownload.ForeColor = System.Drawing.Color.White;
            this.btnDownload.Location = new System.Drawing.Point(862, 102);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(75, 12);
            this.btnDownload.TabIndex = 1;
            this.btnDownload.Text = "#방문객 삭제";
            this.btnDownload.TextColor = System.Drawing.Color.White;
            this.btnDownload.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnDownload.TextEnterColor = System.Drawing.Color.Empty;
            this.btnDownload.TextLength = 9F;
            this.btnDownload.Visible = false;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.AutoSize = true;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(862, 131);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 12);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.Text = "#방문객 추가";
            this.btnDelete.TextColor = System.Drawing.Color.White;
            this.btnDelete.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnDelete.TextEnterColor = System.Drawing.Color.Empty;
            this.btnDelete.TextLength = 9F;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            // lsvBlacklist
            // 
            this.lsvBlacklist.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvBlacklist.AutoScroll = true;
            this.lsvBlacklist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvBlacklist.CheckBoxes = true;
            this.lsvBlacklist.ColumnHeaderHeight = 30;
            this.lsvBlacklist.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvBlacklist.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvBlacklist.HideSelection = false;
            this.lsvBlacklist.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvBlacklist.ListContextMenu = null;
            this.lsvBlacklist.Location = new System.Drawing.Point(20, 20);
            this.lsvBlacklist.MouseHoverRecEvent = false;
            this.lsvBlacklist.MultiSelect = true;
            this.lsvBlacklist.Name = "lsvBlacklist";
            this.lsvBlacklist.Size = new System.Drawing.Size(560, 460);
            this.lsvBlacklist.SmallImageList = this.imageList1;
            this.lsvBlacklist.SortList = true;
            this.lsvBlacklist.TabIndex = 1;
            this.lsvBlacklist.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvBlacklist_MouseClick);
            this.lsvBlacklist.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvBlacklist_MouseDoubleClick);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(30, 30);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // col_check
            // 
            this.col_check.Width = 30;
            // 
            // col_id
            // 
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Width = 100;
            // 
            // col_unique
            // 
            this.col_unique.Width = 100;
            // 
            // col_class
            // 
            this.col_class.Width = 100;
            // 
            // col_accessgroup
            // 
            this.col_accessgroup.Width = 100;
            // 
            // col_regdate
            // 
            this.col_regdate.Width = 100;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlMain.Controls.Add(this.pophelpCtrl);
            this.pnlMain.Controls.Add(this.lsvBlacklist);
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(600, 500);
            this.pnlMain.TabIndex = 1;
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
            this.pophelpCtrl.TabIndex = 5;
            this.pophelpCtrl.TextFontName = "Segoe UI";
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.AutoSize = true;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(674, 24);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(35, 12);
            this.btnSave.TabIndex = 20;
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
            this.btnRefresh.Location = new System.Drawing.Point(604, 24);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(35, 12);
            this.btnRefresh.TabIndex = 19;
            this.btnRefresh.Text = "#갱신";
            this.btnRefresh.TextColor = System.Drawing.Color.White;
            this.btnRefresh.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRefresh.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRefresh.TextLength = 9F;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // ucBlacklistView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnDelete);
            this.Name = "ucBlacklistView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucBlacklistView_Resize);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private unis.controls.ListViewCustomEx lsvBlacklist;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_class;
        private System.Windows.Forms.ColumnHeader col_accessgroup;
        private System.Windows.Forms.ColumnHeader col_regdate;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.ImageList imageList1;
        public unis.controls.LabelEx btnDownload;
        public unis.controls.LabelEx btnDelete;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        private controls.PopupHelpCtrl pophelpCtrl;
        public controls.LabelEx btnSetColumns;
        public controls.LabelEx btnFind;
        public controls.LabelEx btnSave;
        public controls.LabelEx btnRefresh;

    }
}
