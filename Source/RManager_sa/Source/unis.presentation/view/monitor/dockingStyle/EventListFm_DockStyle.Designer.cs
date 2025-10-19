namespace unis.presentation.view.monitor
{
    partial class EventListFm_DockStyle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EventListFm_DockStyle));
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lsvEvent = new System.Windows.Forms.ListView();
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.imgList = new System.Windows.Forms.ImageList(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "이벤트 리스트";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lsvEvent, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(752, 164);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lsvEvent
            // 
            this.lsvEvent.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTime,
            this.colTID,
            this.colTName,
            this.colPartition,
            this.colAccount,
            this.colClass,
            this.colEvent,
            this.colDetail,
            this.colTargetID,
            this.colRemark});
            this.lsvEvent.ContextMenuStrip = this.contextMenuStrip1;
            this.lsvEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvEvent.GridLines = true;
            this.lsvEvent.Location = new System.Drawing.Point(3, 28);
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(746, 133);
            this.lsvEvent.SmallImageList = this.imgList;
            this.lsvEvent.TabIndex = 1;
            this.lsvEvent.UseCompatibleStateImageBehavior = false;
            this.lsvEvent.View = System.Windows.Forms.View.Details;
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
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClear});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(124, 26);
            // 
            // mnuClear
            // 
            this.mnuClear.Image = global::unis.presentation.Properties.Resources.clear;
            this.mnuClear.Name = "mnuClear";
            this.mnuClear.Size = new System.Drawing.Size(123, 22);
            this.mnuClear.Text = "&List Clear";
            this.mnuClear.Click += new System.EventHandler(this.mnuClear_Click);
            // 
            // imgList
            // 
            this.imgList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgList.ImageStream")));
            this.imgList.TransparentColor = System.Drawing.Color.Transparent;
            this.imgList.Images.SetKeyName(0, "alarm_unkn.ico");
            this.imgList.Images.SetKeyName(1, "alarm_te.ico");
            this.imgList.Images.SetKeyName(2, "alarm_op.ico");
            this.imgList.Images.SetKeyName(3, "client.ico");
            this.imgList.Images.SetKeyName(4, "icon.medical.ico");
            this.imgList.Images.SetKeyName(5, "icon_fire.ico");
            this.imgList.Images.SetKeyName(6, "icon_panic.ico");
            this.imgList.Images.SetKeyName(7, "icon_burglar.ico");
            this.imgList.Images.SetKeyName(8, "icon_general.ico");
            this.imgList.Images.SetKeyName(9, "icon_nonBurglary.ico");
            this.imgList.Images.SetKeyName(10, "icon_fire.ico");
            this.imgList.Images.SetKeyName(11, "alarm_co.ico");
            this.imgList.Images.SetKeyName(12, "alarm_co.ico");
            this.imgList.Images.SetKeyName(13, "alarm_co.ico");
            this.imgList.Images.SetKeyName(14, "alarm_co.ico");
            this.imgList.Images.SetKeyName(15, "alarm_co.ico");
            this.imgList.Images.SetKeyName(16, "alarm_co.ico");
            this.imgList.Images.SetKeyName(17, "alarm_op.ico");
            this.imgList.Images.SetKeyName(18, "alarm_re.ico");
            this.imgList.Images.SetKeyName(19, "alarm_re.ico");
            this.imgList.Images.SetKeyName(20, "alarm_sy.ico");
            this.imgList.Images.SetKeyName(21, "alarm_sy.ico");
            this.imgList.Images.SetKeyName(22, "alarm_sy.ico");
            this.imgList.Images.SetKeyName(23, "alarm_sy.ico");
            this.imgList.Images.SetKeyName(24, "alarm_re.ico");
            this.imgList.Images.SetKeyName(25, "alarm_re.ico");
            this.imgList.Images.SetKeyName(26, "alarm_unkn.ico");
            // 
            // EventListFm_DockStyle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(752, 164);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "EventListFm_DockStyle";
            this.ShowInTaskbar = false;
            this.Text = "Event List";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ListView lsvEvent;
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
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuClear;
    }
}