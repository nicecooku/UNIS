namespace unis.presentation.view
{
    partial class SyncTerminalFm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SyncTerminalFm));
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.column_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblFind = new System.Windows.Forms.Label();
            this.btnFind = new System.Windows.Forms.Button();
            this.grbTerminal = new System.Windows.Forms.GroupBox();
            this.errorCodeHelper = new unis.controls.PopupHelpCtrl();
            this.txtFind = new unis.controls.WaterMarkText();
            this.chkReAllReceive = new unis.controls.CheckBoxEx();
            this.chkSetPeriod = new unis.controls.CheckBoxEx();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.timer_sync = new System.Windows.Forms.Timer(this.components);
            this.timer_log = new System.Windows.Forms.Timer(this.components);
            this.timer_errFpId = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnProcess = new unis.controls.PictureBoxEx();
            this.btnReTry = new unis.controls.ColorButton();
            this.chkPicture = new unis.controls.CheckBoxEx();
            this.column_version = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbTerminal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_check,
            this.column_id,
            this.column_name,
            this.column_result,
            this.column_version});
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.White;
            this.lsvTerminal.Location = new System.Drawing.Point(6, 41);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(395, 364);
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 5;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            this.lsvTerminal.SelectedIndexChanged += new System.EventHandler(this.lsvTerminal_SelectedIndexChanged);
            this.lsvTerminal.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lsvTerminal_KeyDown);
            this.lsvTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvTerminal_MouseDoubleClick);
            // 
            // column_check
            // 
            this.column_check.Width = 20;
            // 
            // column_id
            // 
            this.column_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.column_id.Width = 85;
            // 
            // column_name
            // 
            this.column_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.column_name.Width = 128;
            // 
            // column_result
            // 
            this.column_result.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.column_result.Width = 133;
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(11, 17);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 7;
            this.lblFind.Text = "#찾기";
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(301, 14);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(75, 23);
            this.btnFind.TabIndex = 8;
            this.btnFind.Text = "#찾기";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // grbTerminal
            // 
            this.grbTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grbTerminal.Controls.Add(this.errorCodeHelper);
            this.grbTerminal.Controls.Add(this.txtFind);
            this.grbTerminal.Controls.Add(this.lsvTerminal);
            this.grbTerminal.Controls.Add(this.btnFind);
            this.grbTerminal.Controls.Add(this.lblFind);
            this.grbTerminal.Location = new System.Drawing.Point(40, 127);
            this.grbTerminal.Name = "grbTerminal";
            this.grbTerminal.Size = new System.Drawing.Size(410, 411);
            this.grbTerminal.TabIndex = 10;
            this.grbTerminal.TabStop = false;
            // 
            // errorCodeHelper
            // 
            this.errorCodeHelper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.errorCodeHelper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("errorCodeHelper.BackgroundImage")));
            this.errorCodeHelper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.errorCodeHelper.F1HelpText = "";
            this.errorCodeHelper.Location = new System.Drawing.Point(389, 20);
            this.errorCodeHelper.MaximumSize = new System.Drawing.Size(25, 25);
            this.errorCodeHelper.MessageText = "Error Code";
            this.errorCodeHelper.Name = "errorCodeHelper";
            this.errorCodeHelper.Size = new System.Drawing.Size(15, 15);
            this.errorCodeHelper.TabIndex = 69;
            this.errorCodeHelper.TextFontName = "Segoe UI";
            this.errorCodeHelper.TitleText = "Click";
            this.errorCodeHelper.Click += new System.EventHandler(this.errorCodeHelper_Click);
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(66, 14);
            this.txtFind.MaxLength = 30;
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(229, 21);
            this.txtFind.TabIndex = 9;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "";
            this.txtFind.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFind_KeyDown);
            this.txtFind.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFind_KeyPress);
            // 
            // chkReAllReceive
            // 
            this.chkReAllReceive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkReAllReceive.AutoSize = true;
            this.chkReAllReceive.BackColor = System.Drawing.Color.Transparent;
            this.chkReAllReceive.Checked = false;
            this.chkReAllReceive.CheckedImg = null;
            this.chkReAllReceive.CheckText = "#모든 로그 다시 받기";
            this.chkReAllReceive.Location = new System.Drawing.Point(46, 541);
            this.chkReAllReceive.Name = "chkReAllReceive";
            this.chkReAllReceive.NotCheckedImg = null;
            this.chkReAllReceive.Size = new System.Drawing.Size(141, 19);
            this.chkReAllReceive.TabIndex = 11;
            this.chkReAllReceive.Visible = false;
            this.chkReAllReceive.CheckedChanged += new System.EventHandler(this.chkReAllReceive_CheckedChanged);
            // 
            // chkSetPeriod
            // 
            this.chkSetPeriod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkSetPeriod.AutoSize = true;
            this.chkSetPeriod.BackColor = System.Drawing.Color.Transparent;
            this.chkSetPeriod.Checked = false;
            this.chkSetPeriod.CheckedImg = null;
            this.chkSetPeriod.CheckText = "#기간 설정";
            this.chkSetPeriod.Enabled = false;
            this.chkSetPeriod.Location = new System.Drawing.Point(196, 541);
            this.chkSetPeriod.Name = "chkSetPeriod";
            this.chkSetPeriod.NotCheckedImg = null;
            this.chkSetPeriod.Size = new System.Drawing.Size(85, 19);
            this.chkSetPeriod.TabIndex = 11;
            this.chkSetPeriod.Visible = false;
            this.chkSetPeriod.CheckedChanged += new System.EventHandler(this.chkSetPeriod_CheckedChanged);
            // 
            // dtpStart
            // 
            this.dtpStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Enabled = false;
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(334, 539);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(101, 21);
            this.dtpStart.TabIndex = 12;
            this.dtpStart.Visible = false;
            // 
            // dtpEnd
            // 
            this.dtpEnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Enabled = false;
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(454, 539);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(101, 21);
            this.dtpEnd.TabIndex = 12;
            this.dtpEnd.Visible = false;
            // 
            // lblFromTo
            // 
            this.lblFromTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Enabled = false;
            this.lblFromTo.Location = new System.Drawing.Point(438, 543);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 13;
            this.lblFromTo.Text = "~";
            this.lblFromTo.Visible = false;
            // 
            // timer_sync
            // 
            this.timer_sync.Interval = 60000;
            this.timer_sync.Tag = "";
            this.timer_sync.Tick += new System.EventHandler(this.timer_sync_Tick);
            // 
            // timer_log
            // 
            this.timer_log.Interval = 60000;
            this.timer_log.Tick += new System.EventHandler(this.timer_log_Tick);
            // 
            // timer_errFpId
            // 
            this.timer_errFpId.Interval = 60000;
            this.timer_errFpId.Tick += new System.EventHandler(this.timer_errFpId_Tick);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(455, 170);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 36;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.Transparent;
            this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnProcess.ButtonEnter = null;
            this.btnProcess.ButtonLeave = null;
            this.btnProcess.ButtonText = "#처리";
            this.btnProcess.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnProcess.ButtonTextColor = System.Drawing.Color.White;
            this.btnProcess.ButtonTextSize = 9;
            this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.Location = new System.Drawing.Point(455, 137);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(100, 27);
            this.btnProcess.TabIndex = 35;
            this.btnProcess.TabStop = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnReTry
            // 
            this.btnReTry.AccessibleDescription = "";
            this.btnReTry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReTry.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReTry.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnReTry.ButtonText = "#다시 받기";
            this.btnReTry.ButtonTextColor = System.Drawing.Color.White;
            this.btnReTry.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnReTry.Location = new System.Drawing.Point(455, 230);
            this.btnReTry.Name = "btnReTry";
            this.btnReTry.Size = new System.Drawing.Size(100, 27);
            this.btnReTry.TabIndex = 68;
            this.btnReTry.Visible = false;
            this.btnReTry.Click += new System.EventHandler(this.btnReTry_Click);
            // 
            // chkPicture
            // 
            this.chkPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkPicture.AutoSize = true;
            this.chkPicture.BackColor = System.Drawing.Color.Transparent;
            this.chkPicture.Checked = false;
            this.chkPicture.CheckedImg = null;
            this.chkPicture.CheckText = "#사진 이미지 받기";
            this.chkPicture.Location = new System.Drawing.Point(46, 559);
            this.chkPicture.Name = "chkPicture";
            this.chkPicture.NotCheckedImg = null;
            this.chkPicture.Size = new System.Drawing.Size(141, 19);
            this.chkPicture.TabIndex = 11;
            this.chkPicture.Visible = false;
            this.chkPicture.CheckedChanged += new System.EventHandler(this.chkReAllReceive_CheckedChanged);
            // 
            // column_version
            // 
            this.column_version.Width = 0;
            // 
            // SyncTerminalFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(515, 65);
            this.ClientSize = new System.Drawing.Size(595, 590);
            this.Controls.Add(this.btnReTry);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.chkSetPeriod);
            this.Controls.Add(this.chkPicture);
            this.Controls.Add(this.chkReAllReceive);
            this.Controls.Add(this.grbTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MaximumSize = new System.Drawing.Size(595, 1000);
            this.Name = "SyncTerminalFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SyncTerminalFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SyncTerminalFm_FormClosing);
            this.Load += new System.EventHandler(this.SyncTerminalFm_Load);
            this.Controls.SetChildIndex(this.grbTerminal, 0);
            this.Controls.SetChildIndex(this.chkReAllReceive, 0);
            this.Controls.SetChildIndex(this.chkPicture, 0);
            this.Controls.SetChildIndex(this.chkSetPeriod, 0);
            this.Controls.SetChildIndex(this.dtpStart, 0);
            this.Controls.SetChildIndex(this.dtpEnd, 0);
            this.Controls.SetChildIndex(this.lblFromTo, 0);
            this.Controls.SetChildIndex(this.btnProcess, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnReTry, 0);
            this.grbTerminal.ResumeLayout(false);
            this.grbTerminal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvTerminal;
        private System.Windows.Forms.Label lblFind;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.GroupBox grbTerminal;
        private System.Windows.Forms.ColumnHeader column_check;
        private System.Windows.Forms.ColumnHeader column_id;
        private System.Windows.Forms.ColumnHeader column_name;
        private System.Windows.Forms.ColumnHeader column_result;
        private unis.controls.CheckBoxEx chkReAllReceive;
        private unis.controls.CheckBoxEx chkSetPeriod;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblFromTo;
        private unis.controls.WaterMarkText txtFind;
        private System.Windows.Forms.Timer timer_sync;
        private System.Windows.Forms.Timer timer_log;
        private System.Windows.Forms.Timer timer_errFpId;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnProcess;
        private unis.controls.ColorButton btnReTry;
        private controls.CheckBoxEx chkPicture;
        private controls.PopupHelpCtrl errorCodeHelper;
        private System.Windows.Forms.ColumnHeader column_version;
    }
}