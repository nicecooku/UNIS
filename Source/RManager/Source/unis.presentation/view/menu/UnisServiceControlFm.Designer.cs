namespace unis.presentation.view.menu
{
    partial class UnisServiceControlFm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblUNIS_Status = new System.Windows.Forms.Label();
            this.txtUNIS_status = new System.Windows.Forms.TextBox();
            this.chkUNIS_Stop = new unis.controls.CheckBoxEx();
            this.chkUNIS_AutoStart = new unis.controls.CheckBoxEx();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblUDB_Status = new System.Windows.Forms.Label();
            this.txtUDB_status = new System.Windows.Forms.TextBox();
            this.chkUDB_Stop = new unis.controls.CheckBoxEx();
            this.chkUDB_AutoStart = new unis.controls.CheckBoxEx();
            this.chkAutoRefresh = new unis.controls.CheckBoxEx();
            this.groubox3 = new System.Windows.Forms.GroupBox();
            this.lblUwork_Status = new System.Windows.Forms.Label();
            this.txtUWork_status = new System.Windows.Forms.TextBox();
            this.chkUWork_Stop = new unis.controls.CheckBoxEx();
            this.chkUwork_AutoStart = new unis.controls.CheckBoxEx();
            this.groubox4 = new System.Windows.Forms.GroupBox();
            this.txtCmd_status = new System.Windows.Forms.TextBox();
            this.lblCmd_Status = new System.Windows.Forms.Label();
            this.chkCmd_Stop = new unis.controls.CheckBoxEx();
            this.chkCmd_AutoStart = new unis.controls.CheckBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.timer_refresh = new System.Windows.Forms.Timer(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groubox3.SuspendLayout();
            this.groubox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblUNIS_Status);
            this.groupBox1.Controls.Add(this.txtUNIS_status);
            this.groupBox1.Controls.Add(this.chkUNIS_Stop);
            this.groupBox1.Controls.Add(this.chkUNIS_AutoStart);
            this.groupBox1.Location = new System.Drawing.Point(13, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(301, 94);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "UNIS_Server";
            // 
            // lblUNIS_Status
            // 
            this.lblUNIS_Status.AutoSize = true;
            this.lblUNIS_Status.Location = new System.Drawing.Point(13, 55);
            this.lblUNIS_Status.Name = "lblUNIS_Status";
            this.lblUNIS_Status.Size = new System.Drawing.Size(46, 12);
            this.lblUNIS_Status.TabIndex = 2;
            this.lblUNIS_Status.Text = "#Status";
            // 
            // txtUNIS_status
            // 
            this.txtUNIS_status.Enabled = false;
            this.txtUNIS_status.Location = new System.Drawing.Point(69, 52);
            this.txtUNIS_status.Name = "txtUNIS_status";
            this.txtUNIS_status.Size = new System.Drawing.Size(215, 21);
            this.txtUNIS_status.TabIndex = 1;
            this.txtUNIS_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkUNIS_Stop
            // 
            this.chkUNIS_Stop.AutoSize = true;
            this.chkUNIS_Stop.BackColor = System.Drawing.Color.Transparent;
            this.chkUNIS_Stop.Checked = false;
            this.chkUNIS_Stop.CheckedImg = null;
            this.chkUNIS_Stop.CheckText = "#Set Stop";
            this.chkUNIS_Stop.Location = new System.Drawing.Point(136, 30);
            this.chkUNIS_Stop.Name = "chkUNIS_Stop";
            this.chkUNIS_Stop.NotCheckedImg = null;
            this.chkUNIS_Stop.Size = new System.Drawing.Size(94, 18);
            this.chkUNIS_Stop.TabIndex = 0;
//            this.chkUNIS_Stop.CheckedChanged += new System.EventHandler(this.chkUNIS_Stop_CheckedChanged);
            // 
            // chkUNIS_AutoStart
            // 
            this.chkUNIS_AutoStart.AutoSize = true;
            this.chkUNIS_AutoStart.BackColor = System.Drawing.Color.Transparent;
            this.chkUNIS_AutoStart.Checked = false;
            this.chkUNIS_AutoStart.CheckedImg = null;
            this.chkUNIS_AutoStart.CheckText = "#Auto Start";
            this.chkUNIS_AutoStart.Location = new System.Drawing.Point(13, 30);
            this.chkUNIS_AutoStart.Name = "chkUNIS_AutoStart";
            this.chkUNIS_AutoStart.NotCheckedImg = null;
            this.chkUNIS_AutoStart.Size = new System.Drawing.Size(94, 18);
            this.chkUNIS_AutoStart.TabIndex = 0;
//            this.chkUNIS_AutoStart.CheckedChanged += new System.EventHandler(this.chkUNIS_AutoStart_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblUDB_Status);
            this.groupBox2.Controls.Add(this.txtUDB_status);
            this.groupBox2.Controls.Add(this.chkUDB_Stop);
            this.groupBox2.Controls.Add(this.chkUDB_AutoStart);
            this.groupBox2.Location = new System.Drawing.Point(13, 140);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(301, 94);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "UDBServer";
            // 
            // lblUDB_Status
            // 
            this.lblUDB_Status.AutoSize = true;
            this.lblUDB_Status.Location = new System.Drawing.Point(13, 55);
            this.lblUDB_Status.Name = "lblUDB_Status";
            this.lblUDB_Status.Size = new System.Drawing.Size(46, 12);
            this.lblUDB_Status.TabIndex = 2;
            this.lblUDB_Status.Text = "#Status";
            // 
            // txtUDB_status
            // 
            this.txtUDB_status.Enabled = false;
            this.txtUDB_status.Location = new System.Drawing.Point(69, 52);
            this.txtUDB_status.Name = "txtUDB_status";
            this.txtUDB_status.Size = new System.Drawing.Size(215, 21);
            this.txtUDB_status.TabIndex = 1;
            this.txtUDB_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkUDB_Stop
            // 
            this.chkUDB_Stop.AutoSize = true;
            this.chkUDB_Stop.BackColor = System.Drawing.Color.Transparent;
            this.chkUDB_Stop.Checked = false;
            this.chkUDB_Stop.CheckedImg = null;
            this.chkUDB_Stop.CheckText = "#Set Stop";
            this.chkUDB_Stop.Location = new System.Drawing.Point(136, 30);
            this.chkUDB_Stop.Name = "chkUDB_Stop";
            this.chkUDB_Stop.NotCheckedImg = null;
            this.chkUDB_Stop.Size = new System.Drawing.Size(94, 18);
            this.chkUDB_Stop.TabIndex = 0;
//            this.chkUDB_Stop.CheckedChanged += new System.EventHandler(this.chkUDB_Stop_CheckedChanged);
            // 
            // chkUDB_AutoStart
            // 
            this.chkUDB_AutoStart.AutoSize = true;
            this.chkUDB_AutoStart.BackColor = System.Drawing.Color.Transparent;
            this.chkUDB_AutoStart.Checked = false;
            this.chkUDB_AutoStart.CheckedImg = null;
            this.chkUDB_AutoStart.CheckText = "#Auto Start";
            this.chkUDB_AutoStart.Location = new System.Drawing.Point(13, 30);
            this.chkUDB_AutoStart.Name = "chkUDB_AutoStart";
            this.chkUDB_AutoStart.NotCheckedImg = null;
            this.chkUDB_AutoStart.Size = new System.Drawing.Size(94, 18);
            this.chkUDB_AutoStart.TabIndex = 0;
//            this.chkUDB_AutoStart.CheckedChanged += new System.EventHandler(this.chkUDB_AutoStart_CheckedChanged);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoRefresh.Checked = false;
            this.chkAutoRefresh.CheckedImg = null;
            this.chkAutoRefresh.CheckText = "#Auto Refresh";
            this.chkAutoRefresh.Location = new System.Drawing.Point(13, 246);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.NotCheckedImg = null;
            this.chkAutoRefresh.Size = new System.Drawing.Size(105, 18);
            this.chkAutoRefresh.TabIndex = 0;
            this.chkAutoRefresh.Visible = false;
//            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // groubox3
            // 
            this.groubox3.Controls.Add(this.lblUwork_Status);
            this.groubox3.Controls.Add(this.txtUWork_status);
            this.groubox3.Controls.Add(this.chkUWork_Stop);
            this.groubox3.Controls.Add(this.chkUwork_AutoStart);
            this.groubox3.Location = new System.Drawing.Point(320, 40);
            this.groubox3.Name = "groubox3";
            this.groubox3.Size = new System.Drawing.Size(301, 94);
            this.groubox3.TabIndex = 0;
            this.groubox3.TabStop = false;
            this.groubox3.Text = "UWorkerServer";
            // 
            // lblUwork_Status
            // 
            this.lblUwork_Status.AutoSize = true;
            this.lblUwork_Status.Location = new System.Drawing.Point(13, 55);
            this.lblUwork_Status.Name = "lblUwork_Status";
            this.lblUwork_Status.Size = new System.Drawing.Size(46, 12);
            this.lblUwork_Status.TabIndex = 2;
            this.lblUwork_Status.Text = "#Status";
            // 
            // txtUWork_status
            // 
            this.txtUWork_status.Enabled = false;
            this.txtUWork_status.Location = new System.Drawing.Point(69, 52);
            this.txtUWork_status.Name = "txtUWork_status";
            this.txtUWork_status.Size = new System.Drawing.Size(215, 21);
            this.txtUWork_status.TabIndex = 1;
            this.txtUWork_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkUWork_Stop
            // 
            this.chkUWork_Stop.AutoSize = true;
            this.chkUWork_Stop.BackColor = System.Drawing.Color.Transparent;
            this.chkUWork_Stop.Checked = false;
            this.chkUWork_Stop.CheckedImg = null;
            this.chkUWork_Stop.CheckText = "#Set Stop";
            this.chkUWork_Stop.Location = new System.Drawing.Point(136, 30);
            this.chkUWork_Stop.Name = "chkUWork_Stop";
            this.chkUWork_Stop.NotCheckedImg = null;
            this.chkUWork_Stop.Size = new System.Drawing.Size(94, 18);
            this.chkUWork_Stop.TabIndex = 0;
            // 
            // chkUwork_AutoStart
            // 
            this.chkUwork_AutoStart.AutoSize = true;
            this.chkUwork_AutoStart.BackColor = System.Drawing.Color.Transparent;
            this.chkUwork_AutoStart.Checked = false;
            this.chkUwork_AutoStart.CheckedImg = null;
            this.chkUwork_AutoStart.CheckText = "#Auto Start";
            this.chkUwork_AutoStart.Location = new System.Drawing.Point(13, 30);
            this.chkUwork_AutoStart.Name = "chkUwork_AutoStart";
            this.chkUwork_AutoStart.NotCheckedImg = null;
            this.chkUwork_AutoStart.Size = new System.Drawing.Size(94, 18);
            this.chkUwork_AutoStart.TabIndex = 0;
            // 
            // groubox4
            // 
            this.groubox4.Controls.Add(this.txtCmd_status);
            this.groubox4.Controls.Add(this.lblCmd_Status);
            this.groubox4.Controls.Add(this.chkCmd_Stop);
            this.groubox4.Controls.Add(this.chkCmd_AutoStart);
            this.groubox4.Location = new System.Drawing.Point(320, 140);
            this.groubox4.Name = "groubox4";
            this.groubox4.Size = new System.Drawing.Size(301, 94);
            this.groubox4.TabIndex = 0;
            this.groubox4.TabStop = false;
            this.groubox4.Text = "UNIS_CmdProcess";
            // 
            // txtCmd_status
            // 
            this.txtCmd_status.Enabled = false;
            this.txtCmd_status.Location = new System.Drawing.Point(69, 52);
            this.txtCmd_status.Name = "txtCmd_status";
            this.txtCmd_status.Size = new System.Drawing.Size(215, 21);
            this.txtCmd_status.TabIndex = 1;
            this.txtCmd_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCmd_Status
            // 
            this.lblCmd_Status.AutoSize = true;
            this.lblCmd_Status.Location = new System.Drawing.Point(13, 55);
            this.lblCmd_Status.Name = "lblCmd_Status";
            this.lblCmd_Status.Size = new System.Drawing.Size(46, 12);
            this.lblCmd_Status.TabIndex = 2;
            this.lblCmd_Status.Text = "#Status";
            // 
            // chkCmd_Stop
            // 
            this.chkCmd_Stop.AutoSize = true;
            this.chkCmd_Stop.BackColor = System.Drawing.Color.Transparent;
            this.chkCmd_Stop.Checked = false;
            this.chkCmd_Stop.CheckedImg = null;
            this.chkCmd_Stop.CheckText = "#Set Stop";
            this.chkCmd_Stop.Location = new System.Drawing.Point(136, 30);
            this.chkCmd_Stop.Name = "chkCmd_Stop";
            this.chkCmd_Stop.NotCheckedImg = null;
            this.chkCmd_Stop.Size = new System.Drawing.Size(94, 18);
            this.chkCmd_Stop.TabIndex = 0;
            // 
            // chkCmd_AutoStart
            // 
            this.chkCmd_AutoStart.AutoSize = true;
            this.chkCmd_AutoStart.BackColor = System.Drawing.Color.Transparent;
            this.chkCmd_AutoStart.Checked = false;
            this.chkCmd_AutoStart.CheckedImg = null;
            this.chkCmd_AutoStart.CheckText = "#Auto Start";
            this.chkCmd_AutoStart.Location = new System.Drawing.Point(13, 30);
            this.chkCmd_AutoStart.Name = "chkCmd_AutoStart";
            this.chkCmd_AutoStart.NotCheckedImg = null;
            this.chkCmd_AutoStart.Size = new System.Drawing.Size(94, 18);
            this.chkCmd_AutoStart.TabIndex = 0;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#Apply";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(435, 242);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 56;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#Close";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(531, 242);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 55;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // timer_refresh
            // 
            this.timer_refresh.Interval = 3000;
            this.timer_refresh.Tick += new System.EventHandler(this.timer_refresh_Tick);
            // 
            // UnisServiceControlFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 280);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groubox4);
            this.Controls.Add(this.chkAutoRefresh);
            this.Controls.Add(this.groubox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "UnisServiceControlFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "UnisServiceControlFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UnisServiceControlFm_FormClosing);
            this.Load += new System.EventHandler(this.UnisServiceControlFm_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.groubox3, 0);
            this.Controls.SetChildIndex(this.chkAutoRefresh, 0);
            this.Controls.SetChildIndex(this.groubox4, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groubox3.ResumeLayout(false);
            this.groubox3.PerformLayout();
            this.groubox4.ResumeLayout(false);
            this.groubox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private controls.CheckBoxEx chkUNIS_AutoStart;
        private System.Windows.Forms.Label lblUNIS_Status;
        private System.Windows.Forms.TextBox txtUNIS_status;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblUDB_Status;
        private System.Windows.Forms.TextBox txtUDB_status;
        private controls.CheckBoxEx chkAutoRefresh;
        private System.Windows.Forms.GroupBox groubox3;
        private System.Windows.Forms.Label lblUwork_Status;
        private System.Windows.Forms.TextBox txtUWork_status;
        private controls.CheckBoxEx chkUwork_AutoStart;
        private System.Windows.Forms.GroupBox groubox4;
        private System.Windows.Forms.Label lblCmd_Status;
        private System.Windows.Forms.TextBox txtCmd_status;
        private controls.CheckBoxEx chkCmd_AutoStart;
        private controls.PictureBoxEx btnApply;
        private controls.PictureBoxEx btnClose;
        private controls.CheckBoxEx chkUNIS_Stop;
        private controls.CheckBoxEx chkUDB_Stop;
        private controls.CheckBoxEx chkUWork_Stop;
        private controls.CheckBoxEx chkCmd_Stop;
        private System.Windows.Forms.Timer timer_refresh;
        private controls.CheckBoxEx chkUDB_AutoStart;
    }
}