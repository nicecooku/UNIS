namespace unis.presentation.view.visitor
{
    partial class ucVisitorView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucVisitorView));
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnSearchAuthMethod = new unis.controls.LabelEx();
            this.btnDelete = new unis.controls.LabelEx();
            this.btnAdd = new unis.controls.LabelEx();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lsvVisitor = new unis.controls.ListViewCustomEx();
            this.labelEx2 = new unis.controls.LabelEx();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pophelpCtrl = new unis.controls.PopupHelpCtrl();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnSearchAuthMethod);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 0;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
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
            this.lblTitle.Location = new System.Drawing.Point(50, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(129, 19);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "방문객 리스트";
            // 
            // btnSearchAuthMethod
            // 
            this.btnSearchAuthMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchAuthMethod.AutoSize = true;
            this.btnSearchAuthMethod.BackColor = System.Drawing.Color.Transparent;
            this.btnSearchAuthMethod.Enabled = false;
            this.btnSearchAuthMethod.ForeColor = System.Drawing.Color.White;
            this.btnSearchAuthMethod.Location = new System.Drawing.Point(790, 23);
            this.btnSearchAuthMethod.Name = "btnSearchAuthMethod";
            this.btnSearchAuthMethod.Size = new System.Drawing.Size(131, 12);
            this.btnSearchAuthMethod.TabIndex = 2;
            this.btnSearchAuthMethod.Text = "#방문객 인증 수단 조회";
            this.btnSearchAuthMethod.TextColor = System.Drawing.Color.White;
            this.btnSearchAuthMethod.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchAuthMethod.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSearchAuthMethod.TextLength = 9F;
            this.btnSearchAuthMethod.Visible = false;
            this.btnSearchAuthMethod.Click += new System.EventHandler(this.btnSearchAuthMethod_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.AutoSize = true;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.Enabled = false;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(702, 23);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 12);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "#방문객 삭제";
            this.btnDelete.TextColor = System.Drawing.Color.White;
            this.btnDelete.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnDelete.TextEnterColor = System.Drawing.Color.Empty;
            this.btnDelete.TextLength = 9F;
            this.btnDelete.Click += new System.EventHandler(this.btnDel_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.AutoSize = true;
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.Enabled = false;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(614, 23);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 12);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "#방문객 추가";
            this.btnAdd.TextColor = System.Drawing.Color.White;
            this.btnAdd.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnAdd.TextEnterColor = System.Drawing.Color.Empty;
            this.btnAdd.TextLength = 9F;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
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
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(30, 30);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // lsvVisitor
            // 
            this.lsvVisitor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvVisitor.AutoScroll = true;
            this.lsvVisitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvVisitor.CheckBoxes = true;
            this.lsvVisitor.ColumnHeaderHeight = 30;
            this.lsvVisitor.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvVisitor.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvVisitor.HideSelection = false;
            this.lsvVisitor.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvVisitor.ListContextMenu = null;
            this.lsvVisitor.Location = new System.Drawing.Point(20, 20);
            this.lsvVisitor.MouseHoverRecEvent = false;
            this.lsvVisitor.MultiSelect = true;
            this.lsvVisitor.Name = "lsvVisitor";
            this.lsvVisitor.PageRowCount = 100;
            this.lsvVisitor.Paging = false;
            this.lsvVisitor.Size = new System.Drawing.Size(560, 460);
            this.lsvVisitor.SmallImageList = this.imageList1;
            this.lsvVisitor.SortList = true;
            this.lsvVisitor.TabIndex = 0;
            this.lsvVisitor.Visitor = true;
            this.lsvVisitor.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvVisitor_MouseClick);
            this.lsvVisitor.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvVisitor_DoubleClick);
            // 
            // labelEx2
            // 
            this.labelEx2.AutoSize = true;
            this.labelEx2.BackColor = System.Drawing.Color.Transparent;
            this.labelEx2.ForeColor = System.Drawing.Color.White;
            this.labelEx2.Location = new System.Drawing.Point(13, 12);
            this.labelEx2.Name = "labelEx2";
            this.labelEx2.Size = new System.Drawing.Size(121, 19);
            this.labelEx2.TabIndex = 0;
            this.labelEx2.Text = "#방문객 추가";
            this.labelEx2.TextColor = System.Drawing.Color.White;
            this.labelEx2.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.labelEx2.TextEnterColor = System.Drawing.Color.Empty;
            this.labelEx2.TextLength = 9F;
            this.labelEx2.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlMain.Controls.Add(this.pophelpCtrl);
            this.pnlMain.Controls.Add(this.lsvVisitor);
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(600, 500);
            this.pnlMain.TabIndex = 2;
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
            // ucVisitorView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucVisitorView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucVisitorView_Resize);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.ImageList imageList1;
        private unis.controls.ListViewCustomEx lsvVisitor;
        private unis.controls.PictureBoxEx btnHome;
        public unis.controls.LabelEx btnDelete;
        public unis.controls.LabelEx labelEx2;
        public unis.controls.LabelEx btnAdd;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        public unis.controls.LabelEx btnSearchAuthMethod;
        private controls.PopupHelpCtrl pophelpCtrl;
    }
}
