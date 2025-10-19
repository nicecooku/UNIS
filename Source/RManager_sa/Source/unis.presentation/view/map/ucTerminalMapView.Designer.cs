namespace unis.presentation.view.map
{
    partial class ucTerminalMapView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTerminalMapView));
            this.split_TopBottom = new System.Windows.Forms.SplitContainer();
            this.split_LeftRight = new System.Windows.Forms.SplitContainer();
            this.lsvMap = new unis.controls.ListViewCustomEx();
            this.tabList = new unis.controls.CustomTabControl();
            this.tabBtn_list = new unis.controls.CustomTabButton();
            this.tabBtn_img = new unis.controls.CustomTabButton();
            this.pnlDetailView = new System.Windows.Forms.Panel();
            this.ucTerminalLocation1 = new unis.presentation.view.map.ucTerminalLocation();
            this.lsvEvent = new unis.controls.ListViewCustomEx();
            this.ctmEvent = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmClear = new System.Windows.Forms.ToolStripMenuItem();
            this.imgList = new System.Windows.Forms.ImageList(this.components);
            this.ctmZone = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTermina = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmTerminal_Refresh = new System.Windows.Forms.ToolStripMenuItem();
            this.terminalSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_20 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_40 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_50 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_60 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_80 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_100 = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.btnZoneDrawing = new unis.controls.LabelEx();
            this.btnWizard = new unis.controls.LabelEx();
            this.btnRegTerminal = new unis.controls.LabelEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.split_TopBottom.Panel1.SuspendLayout();
            this.split_TopBottom.Panel2.SuspendLayout();
            this.split_TopBottom.SuspendLayout();
            this.split_LeftRight.Panel1.SuspendLayout();
            this.split_LeftRight.Panel2.SuspendLayout();
            this.split_LeftRight.SuspendLayout();
            this.pnlDetailView.SuspendLayout();
            this.ctmEvent.SuspendLayout();
            this.ctmZone.SuspendLayout();
            this.ctmTermina.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // split_TopBottom
            // 
            this.split_TopBottom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.split_TopBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.split_TopBottom.Location = new System.Drawing.Point(10, 10);
            this.split_TopBottom.Name = "split_TopBottom";
            this.split_TopBottom.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split_TopBottom.Panel1
            // 
            this.split_TopBottom.Panel1.Controls.Add(this.split_LeftRight);
            // 
            // split_TopBottom.Panel2
            // 
            this.split_TopBottom.Panel2.Controls.Add(this.lsvEvent);
            this.split_TopBottom.Size = new System.Drawing.Size(987, 651);
            this.split_TopBottom.SplitterDistance = 488;
            this.split_TopBottom.TabIndex = 0;
            // 
            // split_LeftRight
            // 
            this.split_LeftRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split_LeftRight.Location = new System.Drawing.Point(0, 0);
            this.split_LeftRight.Name = "split_LeftRight";
            // 
            // split_LeftRight.Panel1
            // 
            this.split_LeftRight.Panel1.AutoScroll = true;
            this.split_LeftRight.Panel1.Controls.Add(this.lsvMap);
            this.split_LeftRight.Panel1.Controls.Add(this.tabList);
            // 
            // split_LeftRight.Panel2
            // 
            this.split_LeftRight.Panel2.Controls.Add(this.pnlDetailView);
            this.split_LeftRight.Size = new System.Drawing.Size(987, 488);
            this.split_LeftRight.SplitterDistance = 415;
            this.split_LeftRight.SplitterWidth = 2;
            this.split_LeftRight.TabIndex = 0;
            // 
            // lsvMap
            // 
            this.lsvMap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvMap.CheckBoxes = false;
            this.lsvMap.ColumnHeaderHeight = 30;
            this.lsvMap.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvMap.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvMap.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvMap.ListContextMenu = null;
            this.lsvMap.Location = new System.Drawing.Point(4, 51);
            this.lsvMap.MouseHoverRecEvent = false;
            this.lsvMap.Name = "lsvMap";
            this.lsvMap.Size = new System.Drawing.Size(209, 81);
            this.lsvMap.SmallImageList = null;
            this.lsvMap.SortList = true;
            this.lsvMap.TabIndex = 0;
            this.lsvMap.onSelectedIndexChanged += new unis.controls.ListViewCustomEx.SelectedIndexChangedDelegate(this.lsvMap_onSelectedIndexChanged);
            // 
            // tabList
            // 
            this.tabList.BackColor = System.Drawing.Color.Transparent;
            this.tabList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabList.Location = new System.Drawing.Point(0, 0);
            this.tabList.Name = "tabList";
            this.tabList.SelectedIndex = 0;
            this.tabList.Size = new System.Drawing.Size(415, 488);
            this.tabList.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(39)))));
            this.tabList.TabColor_BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tabList.TabColor_BackColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(29)))));
            this.tabList.TabColor_textColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(179)))), ((int)(((byte)(179)))));
            this.tabList.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(244)))));
            this.tabList.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.tabList.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(178)))), ((int)(((byte)(242)))));
            this.tabList.TabHeight = 40;
            this.tabList.TabIndex = 1;
            this.tabList.Tabs = new unis.controls.CustomTabButton[] {
        this.tabBtn_list,
        this.tabBtn_img};
            this.tabList.TabSeparationColor = System.Drawing.Color.Empty;
            this.tabList.TabWidth = 125;
            this.tabList.Resize += new System.EventHandler(this.tabList_Resize);
            // 
            // tabBtn_list
            // 
            this.tabBtn_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(29)))));
            this.tabBtn_list.IsClick = true;
            this.tabBtn_list.Location = new System.Drawing.Point(0, 0);
            this.tabBtn_list.Name = "tabBtn_list";
            this.tabBtn_list.Size = new System.Drawing.Size(125, 40);
            this.tabBtn_list.TabButtonText = "#List View";
            this.tabBtn_list.TabIndex = 0;
            this.tabBtn_list.TabSeparationColor = System.Drawing.Color.Empty;
            this.tabBtn_list.Tag = 0;
            // 
            // tabBtn_img
            // 
            this.tabBtn_img.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tabBtn_img.IsClick = false;
            this.tabBtn_img.Location = new System.Drawing.Point(125, 0);
            this.tabBtn_img.Name = "tabBtn_img";
            this.tabBtn_img.Size = new System.Drawing.Size(125, 40);
            this.tabBtn_img.TabButtonText = "#Image View";
            this.tabBtn_img.TabIndex = 0;
            this.tabBtn_img.TabSeparationColor = System.Drawing.Color.Empty;
            this.tabBtn_img.Tag = 1;
            // 
            // pnlDetailView
            // 
            this.pnlDetailView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetailView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(39)))));
            this.pnlDetailView.Controls.Add(this.ucTerminalLocation1);
            this.pnlDetailView.Location = new System.Drawing.Point(0, 40);
            this.pnlDetailView.Name = "pnlDetailView";
            this.pnlDetailView.Size = new System.Drawing.Size(568, 448);
            this.pnlDetailView.TabIndex = 0;
            this.pnlDetailView.Resize += new System.EventHandler(this.pnlDetailView_Resize);
            // 
            // ucTerminalLocation1
            // 
            this.ucTerminalLocation1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(129)))), ((int)(((byte)(129)))));
            this.ucTerminalLocation1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ucTerminalLocation1.Code = null;
            this.ucTerminalLocation1.Location = new System.Drawing.Point(10, 15);
            this.ucTerminalLocation1.Name = "ucTerminalLocation1";
            this.ucTerminalLocation1.ParentSize = new System.Drawing.Size(0, 0);
            this.ucTerminalLocation1.Size = new System.Drawing.Size(549, 425);
            this.ucTerminalLocation1.TabIndex = 0;
            this.ucTerminalLocation1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation1_MouseClick);
            // 
            // lsvEvent
            // 
            this.lsvEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvEvent.CheckBoxes = false;
            this.lsvEvent.ColumnHeaderHeight = 30;
            this.lsvEvent.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvEvent.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvEvent.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvEvent.ListContextMenu = this.ctmEvent;
            this.lsvEvent.Location = new System.Drawing.Point(0, 0);
            this.lsvEvent.MouseHoverRecEvent = false;
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(987, 159);
            this.lsvEvent.SmallImageList = this.imgList;
            this.lsvEvent.SortList = true;
            this.lsvEvent.TabIndex = 0;
            this.lsvEvent.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvEvent_MouseDoubleClick);
            // 
            // ctmEvent
            // 
            this.ctmEvent.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmClear});
            this.ctmEvent.Name = "ctmEvent";
            this.ctmEvent.Size = new System.Drawing.Size(124, 26);
            // 
            // ctmClear
            // 
            this.ctmClear.Image = global::unis.presentation.Properties.Resources.clear;
            this.ctmClear.Name = "ctmClear";
            this.ctmClear.Size = new System.Drawing.Size(123, 22);
            this.ctmClear.Text = "&List Clear";
            this.ctmClear.Click += new System.EventHandler(this.ctmClear_Click);
            // 
            // imgList
            // 
            this.imgList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgList.ImageStream")));
            this.imgList.TransparentColor = System.Drawing.Color.Transparent;
            this.imgList.Images.SetKeyName(0, "event_panic1.png");
            this.imgList.Images.SetKeyName(1, "event_terminal.png");
            this.imgList.Images.SetKeyName(2, "event_door1.png");
            this.imgList.Images.SetKeyName(3, "event_pol.png");
            this.imgList.Images.SetKeyName(4, "event_h.png");
            this.imgList.Images.SetKeyName(5, "event_fire.png");
            this.imgList.Images.SetKeyName(6, "event_winter.png");
            this.imgList.Images.SetKeyName(7, "event_door4.png");
            this.imgList.Images.SetKeyName(8, "event_panic3.png");
            this.imgList.Images.SetKeyName(9, "event_pro.png");
            this.imgList.Images.SetKeyName(10, "event_door3.png");
            this.imgList.Images.SetKeyName(11, "event_panic2.png");
            this.imgList.Images.SetKeyName(12, "event_panic2.png");
            this.imgList.Images.SetKeyName(13, "event_panic2.png");
            this.imgList.Images.SetKeyName(14, "event_panic2.png");
            this.imgList.Images.SetKeyName(15, "event_panic2.png");
            this.imgList.Images.SetKeyName(16, "event_panic2.png");
            this.imgList.Images.SetKeyName(17, "event_door2.png");
            this.imgList.Images.SetKeyName(18, "event_panic3.png");
            this.imgList.Images.SetKeyName(19, "event_panic3.png");
            this.imgList.Images.SetKeyName(20, "event_panic3.png");
            this.imgList.Images.SetKeyName(21, "event_sensor.png");
            this.imgList.Images.SetKeyName(22, "event_panic3.png");
            this.imgList.Images.SetKeyName(23, "event_panic3.png");
            this.imgList.Images.SetKeyName(24, "event_panic3.png");
            this.imgList.Images.SetKeyName(25, "event_panic3.png");
            this.imgList.Images.SetKeyName(26, "event_panic1.png");
            this.imgList.Images.SetKeyName(27, "event_panic1.png");
            this.imgList.Images.SetKeyName(28, "event_panic1.png");
            this.imgList.Images.SetKeyName(29, "event_panic1.png");
            this.imgList.Images.SetKeyName(30, "event_panic1.png");
            this.imgList.Images.SetKeyName(31, "event_panic1.png");
            this.imgList.Images.SetKeyName(32, "event_panic1.png");
            // 
            // ctmZone
            // 
            this.ctmZone.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmRefresh});
            this.ctmZone.Name = "ctmZone";
            this.ctmZone.Size = new System.Drawing.Size(114, 26);
            // 
            // ctmRefresh
            // 
            this.ctmRefresh.Image = global::unis.presentation.Properties.Resources.refresh;
            this.ctmRefresh.Name = "ctmRefresh";
            this.ctmRefresh.Size = new System.Drawing.Size(113, 22);
            this.ctmRefresh.Text = "&Refresh";
            this.ctmRefresh.Click += new System.EventHandler(this.ctmRefresh_Click);
            // 
            // ctmTermina
            // 
            this.ctmTermina.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmTerminal_Refresh,
            this.terminalSizeToolStripMenuItem});
            this.ctmTermina.Name = "ctmTermina";
            this.ctmTermina.Size = new System.Drawing.Size(147, 48);
            // 
            // ctmTerminal_Refresh
            // 
            this.ctmTerminal_Refresh.Image = global::unis.presentation.Properties.Resources.refresh;
            this.ctmTerminal_Refresh.Name = "ctmTerminal_Refresh";
            this.ctmTerminal_Refresh.Size = new System.Drawing.Size(146, 22);
            this.ctmTerminal_Refresh.Text = "&Refresh";
            this.ctmTerminal_Refresh.Click += new System.EventHandler(this.ctmTerminal_Refresh_Click);
            // 
            // terminalSizeToolStripMenuItem
            // 
            this.terminalSizeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmTSize_20,
            this.ctmTSize_40,
            this.ctmTSize_50,
            this.ctmTSize_60,
            this.ctmTSize_80,
            this.ctmTSize_100});
            this.terminalSizeToolStripMenuItem.Name = "terminalSizeToolStripMenuItem";
            this.terminalSizeToolStripMenuItem.Size = new System.Drawing.Size(146, 22);
            this.terminalSizeToolStripMenuItem.Text = "Terminal &Size";
            // 
            // ctmTSize_20
            // 
            this.ctmTSize_20.Name = "ctmTSize_20";
            this.ctmTSize_20.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_20.Text = "&20";
            this.ctmTSize_20.Click += new System.EventHandler(this.ctmTSize_20_Click);
            // 
            // ctmTSize_40
            // 
            this.ctmTSize_40.Name = "ctmTSize_40";
            this.ctmTSize_40.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_40.Text = "&40";
            this.ctmTSize_40.Click += new System.EventHandler(this.ctmTSize_40_Click);
            // 
            // ctmTSize_50
            // 
            this.ctmTSize_50.Name = "ctmTSize_50";
            this.ctmTSize_50.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_50.Text = "&50";
            this.ctmTSize_50.Click += new System.EventHandler(this.ctmTSize_50_Click);
            // 
            // ctmTSize_60
            // 
            this.ctmTSize_60.Name = "ctmTSize_60";
            this.ctmTSize_60.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_60.Text = "&60";
            this.ctmTSize_60.Click += new System.EventHandler(this.ctmTSize_60_Click);
            // 
            // ctmTSize_80
            // 
            this.ctmTSize_80.Name = "ctmTSize_80";
            this.ctmTSize_80.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_80.Text = "&80";
            this.ctmTSize_80.Click += new System.EventHandler(this.ctmTSize_80_Click);
            // 
            // ctmTSize_100
            // 
            this.ctmTSize_100.Name = "ctmTSize_100";
            this.ctmTSize_100.Size = new System.Drawing.Size(95, 22);
            this.ctmTSize_100.Text = "&100";
            this.ctmTSize_100.Click += new System.EventHandler(this.ctmTSize_100_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.btnZoneDrawing);
            this.pnlTop.Controls.Add(this.btnWizard);
            this.pnlTop.Controls.Add(this.btnRegTerminal);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 1;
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
            this.btnShwoSlideMenu.TabIndex = 12;
            this.btnShwoSlideMenu.TabStop = false;
            this.btnShwoSlideMenu.Click += new System.EventHandler(this.btnShwoSlideMenu_Click);
            // 
            // btnZoneDrawing
            // 
            this.btnZoneDrawing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnZoneDrawing.AutoSize = true;
            this.btnZoneDrawing.BackColor = System.Drawing.Color.Transparent;
            this.btnZoneDrawing.ForeColor = System.Drawing.Color.White;
            this.btnZoneDrawing.Location = new System.Drawing.Point(848, 23);
            this.btnZoneDrawing.Name = "btnZoneDrawing";
            this.btnZoneDrawing.Size = new System.Drawing.Size(91, 12);
            this.btnZoneDrawing.TabIndex = 11;
            this.btnZoneDrawing.Text = "#도면 위치 설정";
            this.btnZoneDrawing.TextColor = System.Drawing.Color.White;
            this.btnZoneDrawing.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnZoneDrawing.TextLength = 9F;
            this.btnZoneDrawing.Click += new System.EventHandler(this.btnZoneDrawing_Click);
            // 
            // btnWizard
            // 
            this.btnWizard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWizard.AutoSize = true;
            this.btnWizard.BackColor = System.Drawing.Color.Transparent;
            this.btnWizard.ForeColor = System.Drawing.Color.White;
            this.btnWizard.Location = new System.Drawing.Point(607, 23);
            this.btnWizard.Name = "btnWizard";
            this.btnWizard.Size = new System.Drawing.Size(75, 12);
            this.btnWizard.TabIndex = 10;
            this.btnWizard.Text = "#도면 마법사";
            this.btnWizard.TextColor = System.Drawing.Color.White;
            this.btnWizard.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWizard.TextLength = 9F;
            this.btnWizard.Click += new System.EventHandler(this.btnWizard_Click);
            // 
            // btnRegTerminal
            // 
            this.btnRegTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegTerminal.AutoSize = true;
            this.btnRegTerminal.BackColor = System.Drawing.Color.Transparent;
            this.btnRegTerminal.ForeColor = System.Drawing.Color.White;
            this.btnRegTerminal.Location = new System.Drawing.Point(710, 23);
            this.btnRegTerminal.Name = "btnRegTerminal";
            this.btnRegTerminal.Size = new System.Drawing.Size(103, 12);
            this.btnRegTerminal.TabIndex = 10;
            this.btnRegTerminal.Text = "#단말기 위치 설정";
            this.btnRegTerminal.TextColor = System.Drawing.Color.White;
            this.btnRegTerminal.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegTerminal.TextLength = 9F;
            this.btnRegTerminal.Click += new System.EventHandler(this.btnRegTerminal_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(110, 19);
            this.lblTitle.TabIndex = 9;
            this.lblTitle.Text = "위치 형상화";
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
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlMain.Controls.Add(this.split_TopBottom);
            this.pnlMain.Location = new System.Drawing.Point(0, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1010, 676);
            this.pnlMain.TabIndex = 4;
            // 
            // ucTerminalMapView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucTerminalMapView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucTerminalMapView_Resize);
            this.split_TopBottom.Panel1.ResumeLayout(false);
            this.split_TopBottom.Panel2.ResumeLayout(false);
            this.split_TopBottom.ResumeLayout(false);
            this.split_LeftRight.Panel1.ResumeLayout(false);
            this.split_LeftRight.Panel2.ResumeLayout(false);
            this.split_LeftRight.ResumeLayout(false);
            this.pnlDetailView.ResumeLayout(false);
            this.ctmEvent.ResumeLayout(false);
            this.ctmZone.ResumeLayout(false);
            this.ctmTermina.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer split_TopBottom;
        private System.Windows.Forms.SplitContainer split_LeftRight;
        private unis.controls.ListViewCustomEx lsvEvent;
        //private System.Windows.Forms.ColumnHeader col_time;
        //private System.Windows.Forms.ColumnHeader col_tid;
        //private System.Windows.Forms.ColumnHeader col_tName;
        //private System.Windows.Forms.ColumnHeader col_mapCode;
        //private System.Windows.Forms.ColumnHeader col_mapName;
        //private System.Windows.Forms.ColumnHeader col_partition;
        //private System.Windows.Forms.ColumnHeader col_account;
        //private System.Windows.Forms.ColumnHeader col_class;
        //private System.Windows.Forms.ColumnHeader col_event;
        //private System.Windows.Forms.ColumnHeader col_qualifier;
        //private System.Windows.Forms.ColumnHeader col_targetID;
        //private System.Windows.Forms.ColumnHeader col_remark;
        private unis.controls.ListViewCustomEx lsvMap;
        //private System.Windows.Forms.ColumnHeader col_shortCode;
        //private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Panel pnlTop;
        //private System.Windows.Forms.ColumnHeader col_fileName;
        private System.Windows.Forms.ContextMenuStrip ctmTermina;
        private System.Windows.Forms.ContextMenuStrip ctmZone;
        private System.Windows.Forms.ContextMenuStrip ctmEvent;
        private System.Windows.Forms.ToolStripMenuItem ctmClear;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.ToolStripMenuItem ctmRefresh;
        private System.Windows.Forms.ToolStripMenuItem ctmTerminal_Refresh;
        private System.Windows.Forms.Label lblTitle;
        public unis.controls.LabelEx btnZoneDrawing;
        public unis.controls.LabelEx btnRegTerminal;
        public unis.controls.LabelEx btnWizard;
        private unis.controls.CustomTabControl tabList;
        private unis.controls.CustomTabButton tabBtn_list;
        private unis.controls.CustomTabButton tabBtn_img;
        private System.Windows.Forms.Panel pnlDetailView;
        private System.Windows.Forms.Panel pnlMain;
        private ucTerminalLocation ucTerminalLocation1;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        private System.Windows.Forms.ToolStripMenuItem terminalSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_20;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_50;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_80;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_40;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_60;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_100;
        private System.Windows.Forms.ImageList imgList;
    }
}
