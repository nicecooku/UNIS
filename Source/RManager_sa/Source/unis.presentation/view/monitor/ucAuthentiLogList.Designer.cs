namespace unis.presentation.view.monitor
{
    partial class ucAuthentiLogList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucAuthentiLogList));
            this.ctmColList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetColumn = new System.Windows.Forms.ToolStripMenuItem();
            this.imgListLog = new System.Windows.Forms.ImageList(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lsvEvent = new unis.controls.ListViewCustomEx();
            this.ctmColList.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctmColList
            // 
            this.ctmColList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClear,
            this.mnuSetColumn});
            this.ctmColList.Name = "ctmColList";
            this.ctmColList.Size = new System.Drawing.Size(139, 48);
            // 
            // mnuClear
            // 
            this.mnuClear.Image = global::unis.presentation.Properties.Resources.list_delete;
            this.mnuClear.Name = "mnuClear";
            this.mnuClear.Size = new System.Drawing.Size(138, 22);
            this.mnuClear.Text = "&List Clear";
            this.mnuClear.Click += new System.EventHandler(this.mnuClear_Click);
            // 
            // mnuSetColumn
            // 
            this.mnuSetColumn.Image = global::unis.presentation.Properties.Resources.list_colset;
            this.mnuSetColumn.Name = "mnuSetColumn";
            this.mnuSetColumn.Size = new System.Drawing.Size(138, 22);
            this.mnuSetColumn.Text = "&Set Column";
            this.mnuSetColumn.Click += new System.EventHandler(this.mnuSetColumn_Click);
            // 
            // imgListLog
            // 
            this.imgListLog.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgListLog.ImageStream")));
            this.imgListLog.TransparentColor = System.Drawing.Color.Transparent;
            this.imgListLog.Images.SetKeyName(0, "icon_photos.png");
            this.imgListLog.Images.SetKeyName(1, "date.png");
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(713, 34);
            this.pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(131)))), ((int)(((byte)(35)))));
            this.lblTitle.Location = new System.Drawing.Point(15, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(99, 12);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "#인증로그 리스트";
            // 
            // lsvEvent
            // 
            this.lsvEvent.AutoScroll = true;
            this.lsvEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvEvent.CheckBoxes = false;
            this.lsvEvent.ColumnHeaderHeight = 30;
            this.lsvEvent.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvEvent.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvEvent.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvEvent.ListContextMenu = null;
            this.lsvEvent.Location = new System.Drawing.Point(5, 34);
            this.lsvEvent.MouseHoverRecEvent = false;
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(705, 257);
            this.lsvEvent.SmallImageList = this.imgListLog;
            this.lsvEvent.SortList = true;
            this.lsvEvent.TabIndex = 1;
            this.lsvEvent.onSelectedIndexChanged += new unis.controls.ListViewCustomEx.SelectedIndexChangedDelegate(this.lsvEvent_onSelectedIndexChanged);
            this.lsvEvent.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvEvent_MouseClick);
            this.lsvEvent.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvEvent_MouseDoubleClick);
            // 
            // ucAuthentiLogList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(43)))), ((int)(((byte)(57)))));
            this.Controls.Add(this.lsvEvent);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucAuthentiLogList";
            this.Size = new System.Drawing.Size(713, 294);
            this.Resize += new System.EventHandler(this.ucAuthentiLogList_Resize);
            this.ctmColList.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewCustomEx lsvEvent;
        private System.Windows.Forms.ContextMenuStrip ctmColList;
        private System.Windows.Forms.ToolStripMenuItem mnuClear;
        private System.Windows.Forms.ToolStripMenuItem mnuSetColumn;
        private System.Windows.Forms.ImageList imgListLog;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
    }
}