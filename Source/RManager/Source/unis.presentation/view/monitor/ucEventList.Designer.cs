namespace unis.presentation.view.monitor
{
    partial class ucEventList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucEventList));
            this.ctmList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.imgList = new System.Windows.Forms.ImageList(this.components);
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.colTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPartition = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAccount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colClass = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEvent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDetail = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTargetID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRemark = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvEvent = new unis.controls.ListViewCustomEx();
            this.ctmList.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctmList
            // 
            this.ctmList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClear});
            this.ctmList.Name = "contextMenuStrip1";
            this.ctmList.Size = new System.Drawing.Size(124, 26);
            // 
            // mnuClear
            // 
            this.mnuClear.Image = global::unis.presentation.Properties.Resources.list_delete;
            this.mnuClear.Name = "mnuClear";
            this.mnuClear.Size = new System.Drawing.Size(123, 22);
            this.mnuClear.Text = "&List Clear";
            this.mnuClear.Click += new System.EventHandler(this.mnuClear_Click);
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
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(695, 34);
            this.pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(131)))), ((int)(((byte)(35)))));
            this.lblTitle.Location = new System.Drawing.Point(15, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(87, 12);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "#이벤트 리스트";
            // 
            // colTime
            // 
            this.colTime.Text = "발생 시각";
            this.colTime.Width = 100;
            // 
            // colTID
            // 
            this.colTID.Text = "단말기 ID";
            this.colTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTID.Width = 100;
            // 
            // colTName
            // 
            this.colTName.Text = "단말기 명칭";
            this.colTName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTName.Width = 100;
            // 
            // colPartition
            // 
            this.colPartition.Text = "파티션";
            this.colPartition.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colPartition.Width = 100;
            // 
            // colAccount
            // 
            this.colAccount.Text = "계정";
            this.colAccount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colAccount.Width = 100;
            // 
            // colClass
            // 
            this.colClass.Text = "구분";
            this.colClass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colClass.Width = 100;
            // 
            // colEvent
            // 
            this.colEvent.Text = "이벤트";
            this.colEvent.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colEvent.Width = 100;
            // 
            // colDetail
            // 
            this.colDetail.Text = "상세";
            this.colDetail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colDetail.Width = 100;
            // 
            // colTargetID
            // 
            this.colTargetID.Text = "ID";
            this.colTargetID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colTargetID.Width = 100;
            // 
            // colRemark
            // 
            this.colRemark.Text = "비고";
            this.colRemark.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colRemark.Width = 100;
            // 
            // lsvEvent
            // 
            this.lsvEvent.AutoScroll = true;
            this.lsvEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(72)))), ((int)(((byte)(85)))));
            this.lsvEvent.CheckBoxes = false;
            this.lsvEvent.ColumnHeaderHeight = 30;
            this.lsvEvent.Columns = new unis.controls.ColumnHeaderEx[0];
            this.lsvEvent.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvEvent.HideSelection = true;
            this.lsvEvent.ListBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.lsvEvent.ListContextMenu = null;
            this.lsvEvent.Location = new System.Drawing.Point(5, 34);
            this.lsvEvent.MouseHoverRecEvent = false;
            this.lsvEvent.MultiSelect = false;
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(687, 109);
            this.lsvEvent.SmallImageList = this.imgList;
            this.lsvEvent.SortList = true;
            this.lsvEvent.TabIndex = 1;
            // 
            // ucEventList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(44)))), ((int)(((byte)(55)))));
            this.Controls.Add(this.lsvEvent);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucEventList";
            this.Size = new System.Drawing.Size(695, 146);
            this.Resize += new System.EventHandler(this.ucEventList_Resize);
            this.ctmList.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewCustomEx lsvEvent;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colTID;
        private System.Windows.Forms.ColumnHeader colTName;
        private System.Windows.Forms.ColumnHeader colPartition;
        private System.Windows.Forms.ColumnHeader colAccount;
        private System.Windows.Forms.ColumnHeader colClass;
        private System.Windows.Forms.ColumnHeader colEvent;
        private System.Windows.Forms.ColumnHeader colDetail;
        private System.Windows.Forms.ColumnHeader colTargetID;
        private System.Windows.Forms.ColumnHeader colRemark;
        private System.Windows.Forms.ImageList imgList;
        private System.Windows.Forms.ContextMenuStrip ctmList;
        private System.Windows.Forms.ToolStripMenuItem mnuClear;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
    }
}