namespace unis.presentation.view.map
{
    partial class ucMapTerminal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucMapTerminal));
            this.txtText = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmSize = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_20 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_40 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_50 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_60 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_80 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTSize_100 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmControlACU1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock_ACU1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOpen_ACU1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock_ACU1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmControlACU2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock_ACU2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOpen_ACU2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock_ACU2 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmControlACU3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock_ACU3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOpen_ACU3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock_ACU3 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmControlACU4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock_ACU4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOpen_ACU4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock_ACU4 = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmControl = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLiveVideo = new System.Windows.Forms.ToolStripMenuItem();
            this.picVideo = new System.Windows.Forms.PictureBox();
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVideo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // txtText
            // 
            this.txtText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(228)))), ((int)(((byte)(0)))));
            this.txtText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtText.Enabled = false;
            this.txtText.Location = new System.Drawing.Point(0, 37);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.ReadOnly = true;
            this.txtText.Size = new System.Drawing.Size(50, 13);
            this.txtText.TabIndex = 1;
            this.txtText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "dot.png");
            this.imageList1.Images.SetKeyName(1, "select.png");
            this.imageList1.Images.SetKeyName(2, "state_disconnect_1.png");
            this.imageList1.Images.SetKeyName(3, "state_connect_1.png");
            this.imageList1.Images.SetKeyName(4, "state_tlock_1.png");
            this.imageList1.Images.SetKeyName(5, "state_shutdown_1.png");
            this.imageList1.Images.SetKeyName(6, "state_open_1.png");
            this.imageList1.Images.SetKeyName(7, "state_close_1.png");
            this.imageList1.Images.SetKeyName(8, "state_unlock_1.png");
            this.imageList1.Images.SetKeyName(9, "state_notclose_1.png");
            this.imageList1.Images.SetKeyName(10, "state_doorPick_1.png");
            this.imageList1.Images.SetKeyName(11, "state_lockError_1.png");
            this.imageList1.Images.SetKeyName(12, "state_cover_1.png");
            this.imageList1.Images.SetKeyName(13, "state_check_1.png");
            this.imageList1.Images.SetKeyName(14, "state_fire_1.png");
            this.imageList1.Images.SetKeyName(15, "state_panic_1.png");
            this.imageList1.Images.SetKeyName(16, "state_crisis_1.png");
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmSize,
            this.ctmControlACU1,
            this.ctmControlACU2,
            this.ctmControlACU3,
            this.ctmControlACU4,
            this.ctmControl,
            this.ctmLiveVideo});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(153, 180);
            // 
            // ctmSize
            // 
            this.ctmSize.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmTSize_20,
            this.ctmTSize_40,
            this.ctmTSize_50,
            this.ctmTSize_60,
            this.ctmTSize_80,
            this.ctmTSize_100});
            this.ctmSize.Name = "ctmSize";
            this.ctmSize.Size = new System.Drawing.Size(152, 22);
            this.ctmSize.Text = "&Size";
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
            // ctmControlACU1
            // 
            this.ctmControlACU1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmUnlock_ACU1,
            this.ctmOpen_ACU1,
            this.ctmLock_ACU1});
            this.ctmControlACU1.Name = "ctmControlACU1";
            this.ctmControlACU1.Size = new System.Drawing.Size(152, 22);
            this.ctmControlACU1.Text = "&ControlACU1";
            // 
            // ctmUnlock_ACU1
            // 
            this.ctmUnlock_ACU1.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock_ACU1.Name = "ctmUnlock_ACU1";
            this.ctmUnlock_ACU1.Size = new System.Drawing.Size(145, 22);
            this.ctmUnlock_ACU1.Text = "#출입문 해정";
            this.ctmUnlock_ACU1.Click += new System.EventHandler(this.ctmACU_Unlock1_Click);
            // 
            // ctmOpen_ACU1
            // 
            this.ctmOpen_ACU1.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen_ACU1.Name = "ctmOpen_ACU1";
            this.ctmOpen_ACU1.Size = new System.Drawing.Size(145, 22);
            this.ctmOpen_ACU1.Text = "#출입문 열기";
            this.ctmOpen_ACU1.Click += new System.EventHandler(this.ctmACU_Open1_Click);
            // 
            // ctmLock_ACU1
            // 
            this.ctmLock_ACU1.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock_ACU1.Name = "ctmLock_ACU1";
            this.ctmLock_ACU1.Size = new System.Drawing.Size(145, 22);
            this.ctmLock_ACU1.Text = "#출입문 시정";
            this.ctmLock_ACU1.Click += new System.EventHandler(this.ctmACU_Lock1_Click);
            // 
            // ctmControlACU2
            // 
            this.ctmControlACU2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmUnlock_ACU2,
            this.ctmOpen_ACU2,
            this.ctmLock_ACU2});
            this.ctmControlACU2.Name = "ctmControlACU2";
            this.ctmControlACU2.Size = new System.Drawing.Size(152, 22);
            this.ctmControlACU2.Text = "&ControlACU2";
            // 
            // ctmUnlock_ACU2
            // 
            this.ctmUnlock_ACU2.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock_ACU2.Name = "ctmUnlock_ACU2";
            this.ctmUnlock_ACU2.Size = new System.Drawing.Size(145, 22);
            this.ctmUnlock_ACU2.Text = "#출입문 해정";
            this.ctmUnlock_ACU2.Click += new System.EventHandler(this.ctmACU_Unlock2_Click);
            // 
            // ctmOpen_ACU2
            // 
            this.ctmOpen_ACU2.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen_ACU2.Name = "ctmOpen_ACU2";
            this.ctmOpen_ACU2.Size = new System.Drawing.Size(145, 22);
            this.ctmOpen_ACU2.Text = "#출입문 열기";
            this.ctmOpen_ACU2.Click += new System.EventHandler(this.ctmACU_Open2_Click);
            // 
            // ctmLock_ACU2
            // 
            this.ctmLock_ACU2.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock_ACU2.Name = "ctmLock_ACU2";
            this.ctmLock_ACU2.Size = new System.Drawing.Size(145, 22);
            this.ctmLock_ACU2.Text = "#출입문 시정";
            this.ctmLock_ACU2.Click += new System.EventHandler(this.ctmACU_Lock2_Click);
            // 
            // ctmControlACU3
            // 
            this.ctmControlACU3.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmUnlock_ACU3,
            this.ctmOpen_ACU3,
            this.ctmLock_ACU3});
            this.ctmControlACU3.Name = "ctmControlACU3";
            this.ctmControlACU3.Size = new System.Drawing.Size(152, 22);
            this.ctmControlACU3.Text = "&ControlACU3";
            // 
            // ctmUnlock_ACU3
            // 
            this.ctmUnlock_ACU3.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock_ACU3.Name = "ctmUnlock_ACU3";
            this.ctmUnlock_ACU3.Size = new System.Drawing.Size(152, 22);
            this.ctmUnlock_ACU3.Text = "#출입문 해정";
            this.ctmUnlock_ACU3.Click += new System.EventHandler(this.ctmACU_Unlock3_Click);
            // 
            // ctmOpen_ACU3
            // 
            this.ctmOpen_ACU3.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen_ACU3.Name = "ctmOpen_ACU3";
            this.ctmOpen_ACU3.Size = new System.Drawing.Size(152, 22);
            this.ctmOpen_ACU3.Text = "#출입문 열기";
            this.ctmOpen_ACU3.Click += new System.EventHandler(this.ctmACU_Open3_Click);
            // 
            // ctmLock_ACU3
            // 
            this.ctmLock_ACU3.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock_ACU3.Name = "ctmLock_ACU3";
            this.ctmLock_ACU3.Size = new System.Drawing.Size(152, 22);
            this.ctmLock_ACU3.Text = "#출입문 시정";
            this.ctmLock_ACU3.Click += new System.EventHandler(this.ctmACU_Lock3_Click);
            // 
            // ctmControlACU4
            // 
            this.ctmControlACU4.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmUnlock_ACU4,
            this.ctmOpen_ACU4,
            this.ctmLock_ACU4});
            this.ctmControlACU4.Name = "ctmControlACU4";
            this.ctmControlACU4.Size = new System.Drawing.Size(152, 22);
            this.ctmControlACU4.Text = "&ControlACU4";
            // 
            // ctmUnlock_ACU4
            // 
            this.ctmUnlock_ACU4.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock_ACU4.Name = "ctmUnlock_ACU4";
            this.ctmUnlock_ACU4.Size = new System.Drawing.Size(152, 22);
            this.ctmUnlock_ACU4.Text = "#출입문 해정";
            this.ctmUnlock_ACU4.Click += new System.EventHandler(this.ctmACU_Unlock4_Click);
            // 
            // ctmOpen_ACU4
            // 
            this.ctmOpen_ACU4.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen_ACU4.Name = "ctmOpen_ACU4";
            this.ctmOpen_ACU4.Size = new System.Drawing.Size(152, 22);
            this.ctmOpen_ACU4.Text = "#출입문 열기";
            this.ctmOpen_ACU4.Click += new System.EventHandler(this.ctmACU_Open4_Click);
            // 
            // ctmLock_ACU4
            // 
            this.ctmLock_ACU4.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock_ACU4.Name = "ctmLock_ACU4";
            this.ctmLock_ACU4.Size = new System.Drawing.Size(152, 22);
            this.ctmLock_ACU4.Text = "#출입문 시정";
            this.ctmLock_ACU4.Click += new System.EventHandler(this.ctmACU_Lock4_Click);
            // 
            // ctmControl
            // 
            this.ctmControl.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmUnlock,
            this.ctmOpen,
            this.ctmLock});
            this.ctmControl.Name = "ctmControl";
            this.ctmControl.Size = new System.Drawing.Size(152, 22);
            this.ctmControl.Text = "&Control";
            // 
            // ctmUnlock
            // 
            this.ctmUnlock.Image = global::unis.presentation.Properties.Resources.state_unlock_1;
            this.ctmUnlock.Name = "ctmUnlock";
            this.ctmUnlock.Size = new System.Drawing.Size(152, 22);
            this.ctmUnlock.Text = "#출입문 해정";
            this.ctmUnlock.Click += new System.EventHandler(this.ctmUnlock_Click);
            // 
            // ctmOpen
            // 
            this.ctmOpen.Image = global::unis.presentation.Properties.Resources.state_open_1;
            this.ctmOpen.Name = "ctmOpen";
            this.ctmOpen.Size = new System.Drawing.Size(152, 22);
            this.ctmOpen.Text = "#출입문 열기";
            this.ctmOpen.Click += new System.EventHandler(this.ctmOpen_Click);
            // 
            // ctmLock
            // 
            this.ctmLock.Image = global::unis.presentation.Properties.Resources.state_tlock_1;
            this.ctmLock.Name = "ctmLock";
            this.ctmLock.Size = new System.Drawing.Size(152, 22);
            this.ctmLock.Text = "#출입문 시정";
            this.ctmLock.Click += new System.EventHandler(this.ctmLock_Click);
            // 
            // ctmLiveVideo
            // 
            this.ctmLiveVideo.Name = "ctmLiveVideo";
            this.ctmLiveVideo.Size = new System.Drawing.Size(152, 22);
            this.ctmLiveVideo.Text = "&Live Video";
            this.ctmLiveVideo.Click += new System.EventHandler(this.ctmLiveVideo_Click);
            // 
            // picVideo
            // 
            this.picVideo.Image = global::unis.presentation.Properties.Resources.mov_icon;
            this.picVideo.Location = new System.Drawing.Point(24, 0);
            this.picVideo.Name = "picVideo";
            this.picVideo.Size = new System.Drawing.Size(20, 20);
            this.picVideo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picVideo.TabIndex = 2;
            this.picVideo.TabStop = false;
            this.picVideo.Visible = false;
            this.picVideo.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseClick);
            this.picVideo.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDoubleClick);
            this.picVideo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDown);
            this.picVideo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseMove);
            this.picVideo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseUp);
            // 
            // picIcon
            // 
            this.picIcon.ContextMenuStrip = this.contextMenuStrip1;
            this.picIcon.Location = new System.Drawing.Point(2, 2);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(16, 16);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIcon.TabIndex = 2;
            this.picIcon.TabStop = false;
            this.picIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseClick);
            this.picIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDoubleClick);
            this.picIcon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDown);
            this.picIcon.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseMove);
            this.picIcon.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseUp);
            // 
            // ucMapTerminal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.picVideo);
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.txtText);
            this.DoubleBuffered = true;
            this.Name = "ucMapTerminal";
            this.Size = new System.Drawing.Size(50, 50);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucMapTerminal_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ucMapTerminal_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseClick);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDoubleClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMapTerminal_MouseUp);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picVideo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ctmSize;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_20;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_40;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_50;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_60;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_80;
        private System.Windows.Forms.ToolStripMenuItem ctmTSize_100;
        private System.Windows.Forms.ToolStripMenuItem ctmControl;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen;
        private System.Windows.Forms.ToolStripMenuItem ctmLock;
        private System.Windows.Forms.PictureBox picVideo;
        private System.Windows.Forms.ToolStripMenuItem ctmLiveVideo;
        private System.Windows.Forms.ToolStripMenuItem ctmControlACU1;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock_ACU1;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen_ACU1;
        private System.Windows.Forms.ToolStripMenuItem ctmLock_ACU1;
        private System.Windows.Forms.ToolStripMenuItem ctmControlACU2;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock_ACU2;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen_ACU2;
        private System.Windows.Forms.ToolStripMenuItem ctmLock_ACU2;
        private System.Windows.Forms.ToolStripMenuItem ctmControlACU3;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock_ACU3;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen_ACU3;
        private System.Windows.Forms.ToolStripMenuItem ctmLock_ACU3;
        private System.Windows.Forms.ToolStripMenuItem ctmControlACU4;
        private System.Windows.Forms.ToolStripMenuItem ctmUnlock_ACU4;
        private System.Windows.Forms.ToolStripMenuItem ctmOpen_ACU4;
        private System.Windows.Forms.ToolStripMenuItem ctmLock_ACU4;

    }
}
