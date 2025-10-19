namespace unis.presentation.view.monitor
{
    partial class ucTerminalStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTerminalStatus));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.vScrollbar = new unis.controls.CustomVerticalScrollbar();
            this.pnlRefresh = new System.Windows.Forms.Panel();
            this.lblRefresh = new unis.controls.LabelEx();
            this.picRefresh = new unis.controls.PictureBoxEx();
            this.pnlTreeView = new System.Windows.Forms.Panel();
            this.trvTerminal = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.ctmSendTerminal = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock = new System.Windows.Forms.ToolStripMenuItem();
            this.setupOptionsToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.ctmNormalSetupOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmACU_Open = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Open1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Open2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Open3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Open4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Unlock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Unlock1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Unlock2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Unlock3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Unlock4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Lock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Lock1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Lock2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Lock3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Lock4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Arm = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Arm1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Arm2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Arm3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Arm4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_DisArm = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_DisArm1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_DisArm2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_DisArm3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_DisArm4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmACU_Status = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.ctmACUSetupOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlRefresh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRefresh)).BeginInit();
            this.pnlTreeView.SuspendLayout();
            this.ctmSendTerminal.SuspendLayout();
            this.ctmACU.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(69)))), ((int)(((byte)(79)))));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnlMain, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(300, 500);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(69)))), ((int)(((byte)(79)))));
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(294, 34);
            this.panel1.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(131)))), ((int)(((byte)(35)))));
            this.lblTitle.Location = new System.Drawing.Point(15, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(85, 12);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "#Terminal List";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(69)))), ((int)(((byte)(79)))));
            this.pnlMain.Controls.Add(this.vScrollbar);
            this.pnlMain.Controls.Add(this.pnlRefresh);
            this.pnlMain.Controls.Add(this.pnlTreeView);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(3, 43);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(294, 454);
            this.pnlMain.TabIndex = 3;
            // 
            // vScrollbar
            // 
            this.vScrollbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.vScrollbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(47)))), ((int)(((byte)(61)))));
            this.vScrollbar.ChannelColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
            this.vScrollbar.DownArrowImage = global::unis.presentation.Properties.Resources.scroll_downarrow;
            this.vScrollbar.LargeChange = 10;
            this.vScrollbar.Location = new System.Drawing.Point(259, 38);
            this.vScrollbar.Maximum = 100;
            this.vScrollbar.Minimum = 0;
            this.vScrollbar.MinimumSize = new System.Drawing.Size(15, 86);
            this.vScrollbar.Name = "vScrollbar";
            this.vScrollbar.RowItemHeight = 0;
            this.vScrollbar.Size = new System.Drawing.Size(20, 402);
            this.vScrollbar.SmallChange = 1;
            this.vScrollbar.TabIndex = 2;
            this.vScrollbar.ThumbHighlightMiddleImage = global::unis.presentation.Properties.Resources.scroll_vThumbLightMiddle;
            this.vScrollbar.ThumbMiddleImage = global::unis.presentation.Properties.Resources.scroll_vThumbMiddle;
            this.vScrollbar.UpArrowImage = global::unis.presentation.Properties.Resources.scroll_uparrow;
            this.vScrollbar.Value = 0;
            this.vScrollbar.Visible = false;
            this.vScrollbar.Scroll += new System.EventHandler(this.vScrollbar_Scroll);
            // 
            // pnlRefresh
            // 
            this.pnlRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(53)))), ((int)(((byte)(67)))));
            this.pnlRefresh.Controls.Add(this.lblRefresh);
            this.pnlRefresh.Controls.Add(this.picRefresh);
            this.pnlRefresh.Location = new System.Drawing.Point(15, 3);
            this.pnlRefresh.Name = "pnlRefresh";
            this.pnlRefresh.Size = new System.Drawing.Size(264, 35);
            this.pnlRefresh.TabIndex = 2;
            // 
            // lblRefresh
            // 
            this.lblRefresh.AutoSize = true;
            this.lblRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(191)))), ((int)(((byte)(99)))));
            this.lblRefresh.Location = new System.Drawing.Point(32, 12);
            this.lblRefresh.Name = "lblRefresh";
            this.lblRefresh.Size = new System.Drawing.Size(48, 12);
            this.lblRefresh.TabIndex = 1;
            this.lblRefresh.Text = "Refresh";
            this.lblRefresh.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(191)))), ((int)(((byte)(99)))));
            this.lblRefresh.TextDownColor = System.Drawing.Color.White;
            this.lblRefresh.TextEnterColor = System.Drawing.Color.Empty;
            this.lblRefresh.TextLength = 9F;
            this.lblRefresh.Click += new System.EventHandler(this.picRefresh_Click);
            // 
            // picRefresh
            // 
            this.picRefresh.BackColor = System.Drawing.Color.Transparent;
            this.picRefresh.BackgroundImage = global::unis.presentation.Properties.Resources.bt_reflash;
            this.picRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picRefresh.ButtonDown = global::unis.presentation.Properties.Resources.bt_reflash_click;
            this.picRefresh.ButtonEnter = null;
            this.picRefresh.ButtonLeave = null;
            this.picRefresh.ButtonText = "";
            this.picRefresh.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picRefresh.ButtonTextColor = System.Drawing.Color.Empty;
            this.picRefresh.ButtonTextSize = 1;
            this.picRefresh.ButtonUp = global::unis.presentation.Properties.Resources.bt_reflash;
            this.picRefresh.Location = new System.Drawing.Point(10, 9);
            this.picRefresh.Name = "picRefresh";
            this.picRefresh.Size = new System.Drawing.Size(18, 18);
            this.picRefresh.TabIndex = 0;
            this.picRefresh.TabStop = false;
            this.picRefresh.Click += new System.EventHandler(this.picRefresh_Click);
            // 
            // pnlTreeView
            // 
            this.pnlTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTreeView.AutoScroll = true;
            this.pnlTreeView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(53)))), ((int)(((byte)(67)))));
            this.pnlTreeView.Controls.Add(this.trvTerminal);
            this.pnlTreeView.Location = new System.Drawing.Point(15, 38);
            this.pnlTreeView.Name = "pnlTreeView";
            this.pnlTreeView.Size = new System.Drawing.Size(261, 402);
            this.pnlTreeView.TabIndex = 2;
            this.pnlTreeView.Resize += new System.EventHandler(this.pnlTreeView_Resize);
            // 
            // trvTerminal
            // 
            this.trvTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trvTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(74)))));
            this.trvTerminal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trvTerminal.ForeColor = System.Drawing.Color.White;
            this.trvTerminal.FullRowSelect = true;
            this.trvTerminal.ImageIndex = 0;
            this.trvTerminal.ImageList = this.imageList1;
            this.trvTerminal.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(132)))), ((int)(((byte)(35)))));
            this.trvTerminal.Location = new System.Drawing.Point(0, 0);
            this.trvTerminal.Name = "trvTerminal";
            this.trvTerminal.Scrollable = false;
            this.trvTerminal.SelectedImageIndex = 0;
            this.trvTerminal.ShowPlusMinus = false;
            this.trvTerminal.Size = new System.Drawing.Size(174, 199);
            this.trvTerminal.TabIndex = 1;
            this.trvTerminal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.trvTerminal_KeyDown);
            this.trvTerminal.MouseClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseClick);
            this.trvTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseDoubleClick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "t_dot_01.png");
            this.imageList1.Images.SetKeyName(1, "select.png");
            this.imageList1.Images.SetKeyName(2, "state_disconnect.png");
            this.imageList1.Images.SetKeyName(3, "state_connect.png");
            this.imageList1.Images.SetKeyName(4, "state_tlock.png");
            this.imageList1.Images.SetKeyName(5, "state_shutdown.png");
            this.imageList1.Images.SetKeyName(6, "state_open.png");
            this.imageList1.Images.SetKeyName(7, "state_close.png");
            this.imageList1.Images.SetKeyName(8, "state_unlock.png");
            this.imageList1.Images.SetKeyName(9, "state_notclose.png");
            this.imageList1.Images.SetKeyName(10, "state_doorPick.png");
            this.imageList1.Images.SetKeyName(11, "state_lockError.png");
            this.imageList1.Images.SetKeyName(12, "state_cover.png");
            this.imageList1.Images.SetKeyName(13, "state_check.png");
            this.imageList1.Images.SetKeyName(14, "state_fire.png");
            this.imageList1.Images.SetKeyName(15, "state_panic.png");
            this.imageList1.Images.SetKeyName(16, "state_crisis.png");
            this.imageList1.Images.SetKeyName(17, "dot.png");
            // 
            // ctmSendTerminal
            // 
            this.ctmSendTerminal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmOpen,
            this.ctmUnlock,
            this.ctmLock,
            this.setupOptionsToolStripMenuItem,
            this.ctmNormalSetupOptions});
            this.ctmSendTerminal.Name = "ctmSendTerminal";
            this.ctmSendTerminal.Size = new System.Drawing.Size(152, 98);
            // 
            // ctmOpen
            // 
            this.ctmOpen.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen.Name = "ctmOpen";
            this.ctmOpen.Size = new System.Drawing.Size(151, 22);
            this.ctmOpen.Text = "Open";
            this.ctmOpen.Click += new System.EventHandler(this.ctmOpen_Click);
            // 
            // ctmUnlock
            // 
            this.ctmUnlock.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock.Name = "ctmUnlock";
            this.ctmUnlock.Size = new System.Drawing.Size(151, 22);
            this.ctmUnlock.Text = "Unlock";
            this.ctmUnlock.Click += new System.EventHandler(this.ctmUnlock_Click);
            // 
            // ctmLock
            // 
            this.ctmLock.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock.Name = "ctmLock";
            this.ctmLock.Size = new System.Drawing.Size(151, 22);
            this.ctmLock.Text = "Lock";
            this.ctmLock.Click += new System.EventHandler(this.ctmLock_Click);
            // 
            // setupOptionsToolStripMenuItem
            // 
            this.setupOptionsToolStripMenuItem.Name = "setupOptionsToolStripMenuItem";
            this.setupOptionsToolStripMenuItem.Size = new System.Drawing.Size(148, 6);
            // 
            // ctmNormalSetupOptions
            // 
            this.ctmNormalSetupOptions.Image = global::unis.presentation.Properties.Resources.system;
            this.ctmNormalSetupOptions.Name = "ctmNormalSetupOptions";
            this.ctmNormalSetupOptions.Size = new System.Drawing.Size(151, 22);
            this.ctmNormalSetupOptions.Text = "Setup Options";
            this.ctmNormalSetupOptions.Click += new System.EventHandler(this.ctmNormalSetupOptions_Click);
            // 
            // ctmACU
            // 
            this.ctmACU.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_Open,
            this.ctmACU_Unlock,
            this.ctmACU_Lock,
            this.ctmACU_Arm,
            this.ctmACU_DisArm,
            this.ctmACU_Status,
            this.toolStripMenuItem1,
            this.ctmACUSetupOptions});
            this.ctmACU.Name = "ctmACU";
            this.ctmACU.Size = new System.Drawing.Size(152, 164);
            // 
            // ctmACU_Open
            // 
            this.ctmACU_Open.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_Open1,
            this.ctmACU_Open2,
            this.ctmACU_Open3,
            this.ctmACU_Open4});
            this.ctmACU_Open.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmACU_Open.Name = "ctmACU_Open";
            this.ctmACU_Open.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_Open.Text = "#출입문 열기";
            // 
            // ctmACU_Open1
            // 
            this.ctmACU_Open1.Name = "ctmACU_Open1";
            this.ctmACU_Open1.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Open1.Text = "#출입문 1";
            this.ctmACU_Open1.Click += new System.EventHandler(this.ctmACU_Open1_Click);
            // 
            // ctmACU_Open2
            // 
            this.ctmACU_Open2.Name = "ctmACU_Open2";
            this.ctmACU_Open2.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Open2.Text = "#출입문 2";
            this.ctmACU_Open2.Click += new System.EventHandler(this.ctmACU_Open2_Click);
            // 
            // ctmACU_Open3
            // 
            this.ctmACU_Open3.Name = "ctmACU_Open3";
            this.ctmACU_Open3.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Open3.Text = "#출입문 3";
            this.ctmACU_Open3.Click += new System.EventHandler(this.ctmACU_Open3_Click);
            // 
            // ctmACU_Open4
            // 
            this.ctmACU_Open4.Name = "ctmACU_Open4";
            this.ctmACU_Open4.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Open4.Text = "#출입문 4";
            this.ctmACU_Open4.Click += new System.EventHandler(this.ctmACU_Open4_Click);
            // 
            // ctmACU_Unlock
            // 
            this.ctmACU_Unlock.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_Unlock1,
            this.ctmACU_Unlock2,
            this.ctmACU_Unlock3,
            this.ctmACU_Unlock4});
            this.ctmACU_Unlock.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmACU_Unlock.Name = "ctmACU_Unlock";
            this.ctmACU_Unlock.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_Unlock.Text = "#출입문 해정";
            // 
            // ctmACU_Unlock1
            // 
            this.ctmACU_Unlock1.Name = "ctmACU_Unlock1";
            this.ctmACU_Unlock1.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Unlock1.Text = "#출입문 1";
            this.ctmACU_Unlock1.Click += new System.EventHandler(this.ctmACU_Unlock1_Click);
            // 
            // ctmACU_Unlock2
            // 
            this.ctmACU_Unlock2.Name = "ctmACU_Unlock2";
            this.ctmACU_Unlock2.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Unlock2.Text = "#출입문 2";
            this.ctmACU_Unlock2.Click += new System.EventHandler(this.ctmACU_Unlock2_Click);
            // 
            // ctmACU_Unlock3
            // 
            this.ctmACU_Unlock3.Name = "ctmACU_Unlock3";
            this.ctmACU_Unlock3.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Unlock3.Text = "#출입문 3";
            this.ctmACU_Unlock3.Click += new System.EventHandler(this.ctmACU_Unlock3_Click);
            // 
            // ctmACU_Unlock4
            // 
            this.ctmACU_Unlock4.Name = "ctmACU_Unlock4";
            this.ctmACU_Unlock4.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Unlock4.Text = "#출입문 4";
            this.ctmACU_Unlock4.Click += new System.EventHandler(this.ctmACU_Unlock4_Click);
            // 
            // ctmACU_Lock
            // 
            this.ctmACU_Lock.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_Lock1,
            this.ctmACU_Lock2,
            this.ctmACU_Lock3,
            this.ctmACU_Lock4});
            this.ctmACU_Lock.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmACU_Lock.Name = "ctmACU_Lock";
            this.ctmACU_Lock.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_Lock.Text = "#출입문 시정";
            // 
            // ctmACU_Lock1
            // 
            this.ctmACU_Lock1.Name = "ctmACU_Lock1";
            this.ctmACU_Lock1.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Lock1.Text = "#출입문 1";
            this.ctmACU_Lock1.Click += new System.EventHandler(this.ctmACU_Lock1_Click);
            // 
            // ctmACU_Lock2
            // 
            this.ctmACU_Lock2.Name = "ctmACU_Lock2";
            this.ctmACU_Lock2.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Lock2.Text = "#출입문 2";
            this.ctmACU_Lock2.Click += new System.EventHandler(this.ctmACU_Lock2_Click);
            // 
            // ctmACU_Lock3
            // 
            this.ctmACU_Lock3.Name = "ctmACU_Lock3";
            this.ctmACU_Lock3.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Lock3.Text = "#출입문 3";
            this.ctmACU_Lock3.Click += new System.EventHandler(this.ctmACU_Lock3_Click);
            // 
            // ctmACU_Lock4
            // 
            this.ctmACU_Lock4.Name = "ctmACU_Lock4";
            this.ctmACU_Lock4.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Lock4.Text = "#출입문 4";
            this.ctmACU_Lock4.Click += new System.EventHandler(this.ctmACU_Lock4_Click);
            // 
            // ctmACU_Arm
            // 
            this.ctmACU_Arm.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_Arm1,
            this.ctmACU_Arm2,
            this.ctmACU_Arm3,
            this.ctmACU_Arm4});
            this.ctmACU_Arm.Image = global::unis.presentation.Properties.Resources.scroll_uparrow;
            this.ctmACU_Arm.Name = "ctmACU_Arm";
            this.ctmACU_Arm.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_Arm.Text = "#세트 설정";
            // 
            // ctmACU_Arm1
            // 
            this.ctmACU_Arm1.Name = "ctmACU_Arm1";
            this.ctmACU_Arm1.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Arm1.Text = "#출입문 1";
            this.ctmACU_Arm1.Click += new System.EventHandler(this.ctmACU_Arm1_Click);
            // 
            // ctmACU_Arm2
            // 
            this.ctmACU_Arm2.Name = "ctmACU_Arm2";
            this.ctmACU_Arm2.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Arm2.Text = "#출입문 2";
            this.ctmACU_Arm2.Click += new System.EventHandler(this.ctmACU_Arm2_Click);
            // 
            // ctmACU_Arm3
            // 
            this.ctmACU_Arm3.Name = "ctmACU_Arm3";
            this.ctmACU_Arm3.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Arm3.Text = "#출입문 3";
            this.ctmACU_Arm3.Click += new System.EventHandler(this.ctmACU_Arm3_Click);
            // 
            // ctmACU_Arm4
            // 
            this.ctmACU_Arm4.Name = "ctmACU_Arm4";
            this.ctmACU_Arm4.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_Arm4.Text = "#출입문 4";
            this.ctmACU_Arm4.Click += new System.EventHandler(this.ctmACU_Arm4_Click);
            // 
            // ctmACU_DisArm
            // 
            this.ctmACU_DisArm.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmACU_DisArm1,
            this.ctmACU_DisArm2,
            this.ctmACU_DisArm3,
            this.ctmACU_DisArm4});
            this.ctmACU_DisArm.Image = global::unis.presentation.Properties.Resources.scroll_uparrow;
            this.ctmACU_DisArm.Name = "ctmACU_DisArm";
            this.ctmACU_DisArm.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_DisArm.Text = "#세트 해제";
            // 
            // ctmACU_DisArm1
            // 
            this.ctmACU_DisArm1.Name = "ctmACU_DisArm1";
            this.ctmACU_DisArm1.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_DisArm1.Text = "#출입문 1";
            this.ctmACU_DisArm1.Click += new System.EventHandler(this.ctmACU_DisArm1_Click);
            // 
            // ctmACU_DisArm2
            // 
            this.ctmACU_DisArm2.Name = "ctmACU_DisArm2";
            this.ctmACU_DisArm2.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_DisArm2.Text = "#출입문 2";
            this.ctmACU_DisArm2.Click += new System.EventHandler(this.ctmACU_DisArm2_Click);
            // 
            // ctmACU_DisArm3
            // 
            this.ctmACU_DisArm3.Name = "ctmACU_DisArm3";
            this.ctmACU_DisArm3.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_DisArm3.Text = "#출입문 3";
            this.ctmACU_DisArm3.Click += new System.EventHandler(this.ctmACU_DisArm3_Click);
            // 
            // ctmACU_DisArm4
            // 
            this.ctmACU_DisArm4.Name = "ctmACU_DisArm4";
            this.ctmACU_DisArm4.Size = new System.Drawing.Size(128, 22);
            this.ctmACU_DisArm4.Text = "#출입문 4";
            this.ctmACU_DisArm4.Click += new System.EventHandler(this.ctmACU_DisArm4_Click);
            // 
            // ctmACU_Status
            // 
            this.ctmACU_Status.Image = global::unis.presentation.Properties.Resources.scroll_uparrow;
            this.ctmACU_Status.Name = "ctmACU_Status";
            this.ctmACU_Status.Size = new System.Drawing.Size(151, 22);
            this.ctmACU_Status.Text = "#상태";
            this.ctmACU_Status.Click += new System.EventHandler(this.ctmACU_Status_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(148, 6);
            // 
            // ctmACUSetupOptions
            // 
            this.ctmACUSetupOptions.Image = global::unis.presentation.Properties.Resources.system;
            this.ctmACUSetupOptions.Name = "ctmACUSetupOptions";
            this.ctmACUSetupOptions.Size = new System.Drawing.Size(151, 22);
            this.ctmACUSetupOptions.Text = "Setup Options";
            this.ctmACUSetupOptions.Click += new System.EventHandler(this.ctmACUSetupOptions_Click);
            // 
            // ucTerminalStatus
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(77)))), ((int)(((byte)(97)))));
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ucTerminalStatus";
            this.Size = new System.Drawing.Size(300, 500);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlRefresh.ResumeLayout(false);
            this.pnlRefresh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRefresh)).EndInit();
            this.pnlTreeView.ResumeLayout(false);
            this.ctmSendTerminal.ResumeLayout(false);
            this.ctmACU.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TreeView trvTerminal;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Panel panel1;
        private unis.controls.PictureBoxEx picRefresh;
        private System.Windows.Forms.ContextMenuStrip ctmSendTerminal;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock;
        private System.Windows.Forms.ToolStripMenuItem ctmLock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlTreeView;
        private unis.controls.LabelEx lblRefresh;
        private System.Windows.Forms.ContextMenuStrip ctmACU;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Open;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Open1;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Open2;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Open3;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Open4;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Unlock;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Unlock1;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Unlock2;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Unlock3;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Unlock4;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Lock;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Lock1;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Lock2;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Lock3;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Lock4;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Arm;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Arm1;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Arm2;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Arm3;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Arm4;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_DisArm;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_DisArm1;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_DisArm2;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_DisArm3;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_DisArm4;
        private System.Windows.Forms.ToolStripMenuItem ctmACU_Status;
        private System.Windows.Forms.Panel pnlRefresh;
        private controls.CustomVerticalScrollbar vScrollbar;
        private System.Windows.Forms.ToolStripSeparator setupOptionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ctmNormalSetupOptions;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ctmACUSetupOptions;
    }
}