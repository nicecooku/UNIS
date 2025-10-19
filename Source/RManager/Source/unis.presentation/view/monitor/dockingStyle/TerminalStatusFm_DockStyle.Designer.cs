namespace unis.presentation.view.monitor
{
    partial class TerminalStatusFm_DockStyle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TerminalStatusFm_DockStyle));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.trvTerminal = new System.Windows.Forms.TreeView();
            this.ctmSendTerminal = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmUnlock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmLock = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmArm = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmDisArm = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.picRefresh = new unis.controls.PictureBoxEx();
            this.tableLayoutPanel1.SuspendLayout();
            this.ctmSendTerminal.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRefresh)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.trvTerminal, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(284, 517);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // trvTerminal
            // 
            this.trvTerminal.AllowDrop = true;
            this.trvTerminal.ContextMenuStrip = this.ctmSendTerminal;
            this.trvTerminal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trvTerminal.ImageIndex = 0;
            this.trvTerminal.ImageList = this.imageList1;
            this.trvTerminal.Location = new System.Drawing.Point(3, 57);
            this.trvTerminal.Name = "trvTerminal";
            this.trvTerminal.SelectedImageIndex = 1;
            this.trvTerminal.Size = new System.Drawing.Size(278, 457);
            this.trvTerminal.TabIndex = 1;
            this.trvTerminal.MouseClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseClick);
            this.trvTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseDoubleClick);
            // 
            // ctmSendTerminal
            // 
            this.ctmSendTerminal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmOpen,
            this.ctmUnlock,
            this.ctmLock,
            this.ctmArm,
            this.ctmDisArm,
            this.ctmStatus});
            this.ctmSendTerminal.Name = "ctmSendTerminal";
            this.ctmSendTerminal.Size = new System.Drawing.Size(115, 136);
            // 
            // ctmOpen
            // 
            this.ctmOpen.Name = "ctmOpen";
            this.ctmOpen.Size = new System.Drawing.Size(114, 22);
            this.ctmOpen.Text = "Open";
            this.ctmOpen.Click += new System.EventHandler(this.ctmOpen_Click);
            // 
            // ctmUnlock
            // 
            this.ctmUnlock.Name = "ctmUnlock";
            this.ctmUnlock.Size = new System.Drawing.Size(114, 22);
            this.ctmUnlock.Text = "Unlock";
            this.ctmUnlock.Click += new System.EventHandler(this.ctmUnlock_Click);
            // 
            // ctmLock
            // 
            this.ctmLock.Name = "ctmLock";
            this.ctmLock.Size = new System.Drawing.Size(114, 22);
            this.ctmLock.Text = "Lock";
            this.ctmLock.Click += new System.EventHandler(this.ctmLock_Click);
            // 
            // ctmArm
            // 
            this.ctmArm.Name = "ctmArm";
            this.ctmArm.Size = new System.Drawing.Size(114, 22);
            this.ctmArm.Text = "Arm";
            this.ctmArm.Click += new System.EventHandler(this.ctmArm_Click);
            // 
            // ctmDisArm
            // 
            this.ctmDisArm.Name = "ctmDisArm";
            this.ctmDisArm.Size = new System.Drawing.Size(114, 22);
            this.ctmDisArm.Text = "DisArm";
            this.ctmDisArm.Click += new System.EventHandler(this.ctmDisArm_Click);
            // 
            // ctmStatus
            // 
            this.ctmStatus.Name = "ctmStatus";
            this.ctmStatus.Size = new System.Drawing.Size(114, 22);
            this.ctmStatus.Text = "Status";
            this.ctmStatus.Click += new System.EventHandler(this.ctmStatus_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "NoneDot.ico");
            this.imageList1.Images.SetKeyName(1, "true.png");
            this.imageList1.Images.SetKeyName(2, "icon_dis.ico");
            this.imageList1.Images.SetKeyName(3, "icon_con.ico");
            this.imageList1.Images.SetKeyName(4, "icon_tlock.ico");
            this.imageList1.Images.SetKeyName(5, "icon_shutdown.ico");
            this.imageList1.Images.SetKeyName(6, "icon_open.ico");
            this.imageList1.Images.SetKeyName(7, "icon_close.ico");
            this.imageList1.Images.SetKeyName(8, "icon_unlock.ico");
            this.imageList1.Images.SetKeyName(9, "icon_notclose.ico");
            this.imageList1.Images.SetKeyName(10, "icon_doorpick.ico");
            this.imageList1.Images.SetKeyName(11, "icon_lockerror.ico");
            this.imageList1.Images.SetKeyName(12, "icon_cover.ico");
            this.imageList1.Images.SetKeyName(13, "icon_check.ico");
            this.imageList1.Images.SetKeyName(14, "icon_fire.ico");
            this.imageList1.Images.SetKeyName(15, "icon_panic.ico");
            this.imageList1.Images.SetKeyName(16, "icon_crisis.ico");
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.picRefresh);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(278, 48);
            this.panel1.TabIndex = 2;
            // 
            // picRefresh
            // 
            this.picRefresh.BackColor = System.Drawing.Color.Transparent;
            this.picRefresh.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("picRefresh.BackgroundImage")));
            this.picRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picRefresh.ButtonDown = null;
            this.picRefresh.ButtonEnter = null;
            this.picRefresh.ButtonLeave = null;
            this.picRefresh.ButtonText = "";
            this.picRefresh.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.picRefresh.ButtonTextColor = System.Drawing.Color.Empty;
            this.picRefresh.ButtonTextSize = 1;
            this.picRefresh.ButtonUp = null;
            this.picRefresh.Location = new System.Drawing.Point(260, 3);
            this.picRefresh.Name = "picRefresh";
            this.picRefresh.Size = new System.Drawing.Size(15, 15);
            this.picRefresh.TabIndex = 0;
            this.picRefresh.TabStop = false;
            this.picRefresh.Click += new System.EventHandler(this.picRefresh_Click);
            // 
            // TerminalStatusFm_DockStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 517);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "TerminalStatusFm_DockStyle";
            this.ShowInTaskbar = false;
            this.Text = "Terminal Status";
            this.Load += new System.EventHandler(this.TerminalStatusFm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ctmSendTerminal.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picRefresh)).EndInit();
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
        private System.Windows.Forms.ToolStripMenuItem ctmArm;
        private System.Windows.Forms.ToolStripMenuItem ctmDisArm;
        private System.Windows.Forms.ToolStripMenuItem ctmStatus;
    }
}