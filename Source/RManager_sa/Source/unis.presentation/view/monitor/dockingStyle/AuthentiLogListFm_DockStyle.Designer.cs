namespace unis.presentation.view.monitor
{
    partial class AuthentiLogListFm_DockStyle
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lsvEvent = new System.Windows.Forms.ListView();
            this.ctmColList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.imgListLog = new System.Windows.Forms.ImageList(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.mnuClear = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSetColumn = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.ctmColList.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.lsvEvent, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(556, 433);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // lsvEvent
            // 
            this.lsvEvent.ContextMenuStrip = this.ctmColList;
            this.lsvEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvEvent.FullRowSelect = true;
            this.lsvEvent.GridLines = true;
            this.lsvEvent.Location = new System.Drawing.Point(3, 28);
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(550, 402);
            this.lsvEvent.SmallImageList = this.imgListLog;
            this.lsvEvent.TabIndex = 1;
            this.lsvEvent.UseCompatibleStateImageBehavior = false;
            this.lsvEvent.View = System.Windows.Forms.View.Details;
            this.lsvEvent.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvEvent_MouseClick);
            // 
            // ctmColList
            // 
            this.ctmColList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuClear,
            this.mnuSetColumn});
            this.ctmColList.Name = "ctmColList";
            this.ctmColList.Size = new System.Drawing.Size(153, 70);
            // 
            // imgListLog
            // 
            this.imgListLog.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgListLog.ImageStream")));
            this.imgListLog.TransparentColor = System.Drawing.Color.Transparent;
            this.imgListLog.Images.SetKeyName(0, "tnl_came.ico");
            this.imgListLog.Images.SetKeyName(1, "date.png");
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(505, 19);
            this.panel1.TabIndex = 2;
            // 
            // mnuClear
            // 
            this.mnuClear.Image = global::unis.presentation.Properties.Resources.clear;
            this.mnuClear.Name = "mnuClear";
            this.mnuClear.Size = new System.Drawing.Size(152, 22);
            this.mnuClear.Text = "&List Clear";
            this.mnuClear.Click += new System.EventHandler(this.mnuClear_Click);
            // 
            // mnuSetColumn
            // 
            this.mnuSetColumn.Image = global::unis.presentation.Properties.Resources.app_add;
            this.mnuSetColumn.Name = "mnuSetColumn";
            this.mnuSetColumn.Size = new System.Drawing.Size(152, 22);
            this.mnuSetColumn.Text = "&Set Column";
            this.mnuSetColumn.Click += new System.EventHandler(this.mnuSetColumn_Click);
            // 
            // AuthentiLogListFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(556, 433);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AuthentiLogListFm";
            this.Text = "Athentication Log List";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ctmColList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ListView lsvEvent;
        private System.Windows.Forms.ContextMenuStrip ctmColList;
        private System.Windows.Forms.ToolStripMenuItem mnuClear;
        private System.Windows.Forms.ToolStripMenuItem mnuSetColumn;
        private System.Windows.Forms.ImageList imgListLog;
        private System.Windows.Forms.Panel panel1;
    }
}