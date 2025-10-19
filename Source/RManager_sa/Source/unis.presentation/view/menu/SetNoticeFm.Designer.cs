namespace unis.presentation.view.menu.tool
{
    partial class SetNoticeFm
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
            this.gbNotice = new System.Windows.Forms.GroupBox();
            this.dtZoneEnd = new System.Windows.Forms.DateTimePicker();
            this.dtZoneStart = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.lbTimeRange = new System.Windows.Forms.Label();
            this.lbRange = new System.Windows.Forms.Label();
            this.dtPeriodEnd = new System.Windows.Forms.DateTimePicker();
            this.dtPeriodStart = new System.Windows.Forms.DateTimePicker();
            this.txtNotice = new System.Windows.Forms.TextBox();
            this.lbTimeZone = new System.Windows.Forms.Label();
            this.lbPeriod = new System.Windows.Forms.Label();
            this.lbNotice = new System.Windows.Forms.Label();
            this.lsvTerminal = new System.Windows.Forms.ListView();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.timer_sync = new System.Windows.Forms.Timer(this.components);
            this.btnApply = new unis.controls.ColorButton();
            this.btnReset = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.gbNotice.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbNotice
            // 
            this.gbNotice.Controls.Add(this.dtZoneEnd);
            this.gbNotice.Controls.Add(this.dtZoneStart);
            this.gbNotice.Controls.Add(this.label1);
            this.gbNotice.Controls.Add(this.lbTimeRange);
            this.gbNotice.Controls.Add(this.lbRange);
            this.gbNotice.Controls.Add(this.dtPeriodEnd);
            this.gbNotice.Controls.Add(this.dtPeriodStart);
            this.gbNotice.Controls.Add(this.txtNotice);
            this.gbNotice.Controls.Add(this.lbTimeZone);
            this.gbNotice.Controls.Add(this.lbPeriod);
            this.gbNotice.Controls.Add(this.lbNotice);
            this.gbNotice.Location = new System.Drawing.Point(40, 129);
            this.gbNotice.Name = "gbNotice";
            this.gbNotice.Size = new System.Drawing.Size(470, 106);
            this.gbNotice.TabIndex = 0;
            this.gbNotice.TabStop = false;
            this.gbNotice.Text = "입력 정보";
            // 
            // dtZoneEnd
            // 
            this.dtZoneEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtZoneEnd.Location = new System.Drawing.Point(299, 74);
            this.dtZoneEnd.Name = "dtZoneEnd";
            this.dtZoneEnd.ShowUpDown = true;
            this.dtZoneEnd.Size = new System.Drawing.Size(150, 21);
            this.dtZoneEnd.TabIndex = 4;
            // 
            // dtZoneStart
            // 
            this.dtZoneStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtZoneStart.Location = new System.Drawing.Point(105, 74);
            this.dtZoneStart.Name = "dtZoneStart";
            this.dtZoneStart.ShowUpDown = true;
            this.dtZoneStart.Size = new System.Drawing.Size(150, 21);
            this.dtZoneStart.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(221, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "~";
            // 
            // lbTimeRange
            // 
            this.lbTimeRange.AutoSize = true;
            this.lbTimeRange.Location = new System.Drawing.Point(270, 78);
            this.lbTimeRange.Name = "lbTimeRange";
            this.lbTimeRange.Size = new System.Drawing.Size(14, 12);
            this.lbTimeRange.TabIndex = 3;
            this.lbTimeRange.Text = "~";
            // 
            // lbRange
            // 
            this.lbRange.AutoSize = true;
            this.lbRange.Location = new System.Drawing.Point(270, 51);
            this.lbRange.Name = "lbRange";
            this.lbRange.Size = new System.Drawing.Size(14, 12);
            this.lbRange.TabIndex = 3;
            this.lbRange.Text = "~";
            // 
            // dtPeriodEnd
            // 
            this.dtPeriodEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPeriodEnd.Location = new System.Drawing.Point(299, 47);
            this.dtPeriodEnd.Name = "dtPeriodEnd";
            this.dtPeriodEnd.Size = new System.Drawing.Size(150, 21);
            this.dtPeriodEnd.TabIndex = 2;
            // 
            // dtPeriodStart
            // 
            this.dtPeriodStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtPeriodStart.Location = new System.Drawing.Point(105, 47);
            this.dtPeriodStart.Name = "dtPeriodStart";
            this.dtPeriodStart.Size = new System.Drawing.Size(150, 21);
            this.dtPeriodStart.TabIndex = 2;
            // 
            // txtNotice
            // 
            this.txtNotice.Location = new System.Drawing.Point(105, 20);
            this.txtNotice.MaxLength = 128;
            this.txtNotice.Name = "txtNotice";
            this.txtNotice.Size = new System.Drawing.Size(345, 21);
            this.txtNotice.TabIndex = 1;
            // 
            // lbTimeZone
            // 
            this.lbTimeZone.AutoSize = true;
            this.lbTimeZone.Location = new System.Drawing.Point(14, 77);
            this.lbTimeZone.Name = "lbTimeZone";
            this.lbTimeZone.Size = new System.Drawing.Size(41, 12);
            this.lbTimeZone.TabIndex = 0;
            this.lbTimeZone.Text = "타임존";
            // 
            // lbPeriod
            // 
            this.lbPeriod.AutoSize = true;
            this.lbPeriod.Location = new System.Drawing.Point(14, 51);
            this.lbPeriod.Name = "lbPeriod";
            this.lbPeriod.Size = new System.Drawing.Size(53, 12);
            this.lbPeriod.TabIndex = 0;
            this.lbPeriod.Text = "기간지정";
            // 
            // lbNotice
            // 
            this.lbNotice.AutoSize = true;
            this.lbNotice.Location = new System.Drawing.Point(14, 24);
            this.lbNotice.Name = "lbNotice";
            this.lbNotice.Size = new System.Drawing.Size(53, 12);
            this.lbNotice.TabIndex = 0;
            this.lbNotice.Text = "공지사항";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_status});
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.Location = new System.Drawing.Point(40, 247);
            this.lsvTerminal.MultiSelect = false;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(560, 269);
            this.lsvTerminal.TabIndex = 0;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // col_id
            // 
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 88;
            // 
            // col_name
            // 
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 150;
            // 
            // col_status
            // 
            this.col_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_status.Width = 152;
            // 
            // timer_sync
            // 
            this.timer_sync.Interval = 10000;
            this.timer_sync.Tick += new System.EventHandler(this.timer_sync_Tick);
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#설정";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(516, 141);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 50;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnReset
            // 
            this.btnReset.AccessibleDescription = "";
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonText = "#초기화";
            this.btnReset.ButtonTextColor = System.Drawing.Color.White;
            this.btnReset.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnReset.Location = new System.Drawing.Point(516, 172);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 25);
            this.btnReset.TabIndex = 49;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(516, 203);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 49;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SetNoticeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "공지사항 기능은 단말기 기종 AC6000만 지원되며 아래와 같이 공지사항을 입력 후 해당 단말기로 전송하면 LCD 창에 설정된 공지사항이 표시됩니" +
    "다.";
            this.BasicStyleTopSize = new System.Drawing.Size(567, 65);
            this.ClientSize = new System.Drawing.Size(647, 557);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lsvTerminal);
            this.Controls.Add(this.gbNotice);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetNoticeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetNoticeFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetNoticeFm_FormClosing);
            this.Controls.SetChildIndex(this.gbNotice, 0);
            this.Controls.SetChildIndex(this.lsvTerminal, 0);
            this.Controls.SetChildIndex(this.btnReset, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.gbNotice.ResumeLayout(false);
            this.gbNotice.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbNotice;
        private System.Windows.Forms.TextBox txtNotice;
        private System.Windows.Forms.Label lbNotice;
        private System.Windows.Forms.Label lbPeriod;
        private System.Windows.Forms.Label lbRange;
        private System.Windows.Forms.DateTimePicker dtPeriodEnd;
        private System.Windows.Forms.DateTimePicker dtPeriodStart;
        private System.Windows.Forms.ListView lsvTerminal;
        private System.Windows.Forms.Label lbTimeZone;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer_sync;
        private System.Windows.Forms.DateTimePicker dtZoneEnd;
        private System.Windows.Forms.DateTimePicker dtZoneStart;
        private System.Windows.Forms.Label lbTimeRange;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_status;
        private unis.controls.ColorButton btnApply;
        private unis.controls.ColorButton btnReset;
        private unis.controls.ColorButton btnClose;
    }
}