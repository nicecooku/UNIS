namespace unis.presentation.view.monitor
{
    partial class ucMonitorView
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClientView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTerminalView = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEventView = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblUDB = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.splitContainer_main = new System.Windows.Forms.SplitContainer();
            this.splitContainer_object = new System.Windows.Forms.SplitContainer();
            this.splitContainer_event = new System.Windows.Forms.SplitContainer();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.picDB = new System.Windows.Forms.PictureBox();
            this.picServer = new System.Windows.Forms.PictureBox();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.contextMenuStrip1.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.splitContainer_main.Panel1.SuspendLayout();
            this.splitContainer_main.Panel2.SuspendLayout();
            this.splitContainer_main.SuspendLayout();
            this.splitContainer_object.SuspendLayout();
            this.splitContainer_event.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picServer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(101, 26);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClientView,
            this.mnuTerminalView,
            this.mnuEventView});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // mnuClientView
            // 
            this.mnuClientView.Name = "mnuClientView";
            this.mnuClientView.Size = new System.Drawing.Size(150, 22);
            this.mnuClientView.Text = "&Client View";
            // 
            // mnuTerminalView
            // 
            this.mnuTerminalView.Name = "mnuTerminalView";
            this.mnuTerminalView.Size = new System.Drawing.Size(150, 22);
            this.mnuTerminalView.Text = "&Terminal View";
            // 
            // mnuEventView
            // 
            this.mnuEventView.Name = "mnuEventView";
            this.mnuEventView.Size = new System.Drawing.Size(150, 22);
            this.mnuEventView.Text = "&Event View";
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.picDB);
            this.pnlTop.Controls.Add(this.picServer);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Controls.Add(this.lblUDB);
            this.pnlTop.Controls.Add(this.lblServer);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 5;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // lblUDB
            // 
            this.lblUDB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUDB.AutoSize = true;
            this.lblUDB.ForeColor = System.Drawing.Color.White;
            this.lblUDB.Location = new System.Drawing.Point(792, 35);
            this.lblUDB.Name = "lblUDB";
            this.lblUDB.Size = new System.Drawing.Size(57, 12);
            this.lblUDB.TabIndex = 2;
            this.lblUDB.Text = "디비 연결";
            // 
            // lblServer
            // 
            this.lblServer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblServer.AutoSize = true;
            this.lblServer.ForeColor = System.Drawing.Color.White;
            this.lblServer.Location = new System.Drawing.Point(792, 13);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(57, 12);
            this.lblServer.TabIndex = 1;
            this.lblServer.Text = "서버 연결";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(85, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "모니터링";
            // 
            // splitContainer_main
            // 
            this.splitContainer_main.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.splitContainer_main.Location = new System.Drawing.Point(0, 60);
            this.splitContainer_main.Name = "splitContainer_main";
            // 
            // splitContainer_main.Panel1
            // 
            this.splitContainer_main.Panel1.Controls.Add(this.splitContainer_object);
            this.splitContainer_main.Panel1MinSize = 0;
            // 
            // splitContainer_main.Panel2
            // 
            this.splitContainer_main.Panel2.Controls.Add(this.splitContainer_event);
            this.splitContainer_main.Size = new System.Drawing.Size(1007, 669);
            this.splitContainer_main.SplitterDistance = 335;
            this.splitContainer_main.TabIndex = 6;
            // 
            // splitContainer_object
            // 
            this.splitContainer_object.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer_object.Location = new System.Drawing.Point(0, 0);
            this.splitContainer_object.Name = "splitContainer_object";
            this.splitContainer_object.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer_object.Panel1
            // 
            this.splitContainer_object.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(67)))), ((int)(((byte)(82)))));
            this.splitContainer_object.Panel1MinSize = 0;
            // 
            // splitContainer_object.Panel2
            // 
            this.splitContainer_object.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(77)))), ((int)(((byte)(97)))));
            this.splitContainer_object.Panel2MinSize = 0;
            this.splitContainer_object.Size = new System.Drawing.Size(335, 669);
            this.splitContainer_object.SplitterDistance = 168;
            this.splitContainer_object.TabIndex = 0;
            // 
            // splitContainer_event
            // 
            this.splitContainer_event.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer_event.Location = new System.Drawing.Point(0, 0);
            this.splitContainer_event.Name = "splitContainer_event";
            this.splitContainer_event.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer_event.Panel1
            // 
            this.splitContainer_event.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            // 
            // splitContainer_event.Panel2
            // 
            this.splitContainer_event.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.splitContainer_event.Size = new System.Drawing.Size(668, 669);
            this.splitContainer_event.SplitterDistance = 388;
            this.splitContainer_event.TabIndex = 0;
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
            // picDB
            // 
            this.picDB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picDB.BackgroundImage = global::unis.presentation.Properties.Resources.icon_red_light;
            this.picDB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picDB.Location = new System.Drawing.Point(778, 35);
            this.picDB.Name = "picDB";
            this.picDB.Size = new System.Drawing.Size(12, 12);
            this.picDB.TabIndex = 4;
            this.picDB.TabStop = false;
            this.picDB.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.netStatus_MouseDoubleClick);
            // 
            // picServer
            // 
            this.picServer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picServer.BackgroundImage = global::unis.presentation.Properties.Resources.icon_red_light;
            this.picServer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picServer.Location = new System.Drawing.Point(778, 13);
            this.picServer.Name = "picServer";
            this.picServer.Size = new System.Drawing.Size(12, 12);
            this.picServer.TabIndex = 4;
            this.picServer.TabStop = false;
            this.picServer.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.netStatus_MouseDoubleClick);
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
            this.btnHome.TabIndex = 3;
            this.btnHome.TabStop = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // ucMonitorView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.splitContainer_main);
            this.Controls.Add(this.pnlTop);
            this.DoubleBuffered = true;
            this.Name = "ucMonitorView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Load += new System.EventHandler(this.ucMonitorView_Load);
            this.Resize += new System.EventHandler(this.ucMonitorView_Resize);
            this.contextMenuStrip1.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitContainer_main.Panel1.ResumeLayout(false);
            this.splitContainer_main.Panel2.ResumeLayout(false);
            this.splitContainer_main.ResumeLayout(false);
            this.splitContainer_object.ResumeLayout(false);
            this.splitContainer_event.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picServer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnuClientView;
        private System.Windows.Forms.ToolStripMenuItem mnuTerminalView;
        private System.Windows.Forms.ToolStripMenuItem mnuEventView;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUDB;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.SplitContainer splitContainer_main;
        private System.Windows.Forms.SplitContainer splitContainer_object;
        private System.Windows.Forms.SplitContainer splitContainer_event;
        private System.Windows.Forms.PictureBox picServer;
        private System.Windows.Forms.PictureBox picDB;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
    }
}
