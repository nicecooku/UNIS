namespace unis.presentation.view.menu
{
    partial class TerminalFinderFm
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
            this.lsvTerminal = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSearch = new unis.controls.ColorButton();
            this.rdbDHCP = new System.Windows.Forms.RadioButton();
            this.rdbStaticIP = new System.Windows.Forms.RadioButton();
            this.txtTID = new System.Windows.Forms.TextBox();
            this.grbStaticIp = new System.Windows.Forms.GroupBox();
            this.lblServerPort = new System.Windows.Forms.Label();
            this.lblServerIP = new System.Windows.Forms.Label();
            this.lblGateway = new System.Windows.Forms.Label();
            this.lblSubMask = new System.Windows.Forms.Label();
            this.lblTIP = new System.Windows.Forms.Label();
            this.lblTID = new System.Windows.Forms.Label();
            this.txtServerIP = new unis.controls.IPAddressControl();
            this.txtGateway = new unis.controls.IPAddressControl();
            this.txtSubMask = new unis.controls.IPAddressControl();
            this.txtTIP = new unis.controls.IPAddressControl();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.grbSecurity = new System.Windows.Forms.GroupBox();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblSiteKey = new System.Windows.Forms.Label();
            this.chkLockConfig = new System.Windows.Forms.CheckBox();
            this.chkNewPwd = new System.Windows.Forms.CheckBox();
            this.txtNewPwd = new System.Windows.Forms.TextBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.txtSiteKey = new System.Windows.Forms.TextBox();
            this.lblMsg = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.grbStaticIp.SuspendLayout();
            this.grbSecurity.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5});
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.Location = new System.Drawing.Point(12, 67);
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(637, 191);
            this.lsvTerminal.TabIndex = 0;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Terminal ID";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "IP Address";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Version";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Mac Address";
            this.columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Site Key";
            this.columnHeader5.Width = 100;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(424, 610);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(110, 30);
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
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(540, 610);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 30);
            this.btnClose.TabIndex = 55;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(480, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(169, 30);
            this.btnSearch.TabIndex = 57;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // rdbDHCP
            // 
            this.rdbDHCP.AutoSize = true;
            this.rdbDHCP.Location = new System.Drawing.Point(12, 264);
            this.rdbDHCP.Name = "rdbDHCP";
            this.rdbDHCP.Size = new System.Drawing.Size(56, 16);
            this.rdbDHCP.TabIndex = 58;
            this.rdbDHCP.TabStop = true;
            this.rdbDHCP.Text = "DHCP";
            this.rdbDHCP.UseVisualStyleBackColor = true;
            // 
            // rdbStaticIP
            // 
            this.rdbStaticIP.AutoSize = true;
            this.rdbStaticIP.Location = new System.Drawing.Point(12, 288);
            this.rdbStaticIP.Name = "rdbStaticIP";
            this.rdbStaticIP.Size = new System.Drawing.Size(69, 16);
            this.rdbStaticIP.TabIndex = 59;
            this.rdbStaticIP.TabStop = true;
            this.rdbStaticIP.Text = "Static IP";
            this.rdbStaticIP.UseVisualStyleBackColor = true;
            // 
            // txtTID
            // 
            this.txtTID.Location = new System.Drawing.Point(137, 19);
            this.txtTID.Name = "txtTID";
            this.txtTID.Size = new System.Drawing.Size(188, 21);
            this.txtTID.TabIndex = 60;
            // 
            // grbStaticIp
            // 
            this.grbStaticIp.Controls.Add(this.lblServerPort);
            this.grbStaticIp.Controls.Add(this.lblServerIP);
            this.grbStaticIp.Controls.Add(this.lblGateway);
            this.grbStaticIp.Controls.Add(this.lblSubMask);
            this.grbStaticIp.Controls.Add(this.lblTIP);
            this.grbStaticIp.Controls.Add(this.lblTID);
            this.grbStaticIp.Controls.Add(this.txtServerIP);
            this.grbStaticIp.Controls.Add(this.txtGateway);
            this.grbStaticIp.Controls.Add(this.txtSubMask);
            this.grbStaticIp.Controls.Add(this.txtTIP);
            this.grbStaticIp.Controls.Add(this.txtServerPort);
            this.grbStaticIp.Controls.Add(this.txtTID);
            this.grbStaticIp.Location = new System.Drawing.Point(12, 302);
            this.grbStaticIp.Name = "grbStaticIp";
            this.grbStaticIp.Size = new System.Drawing.Size(637, 139);
            this.grbStaticIp.TabIndex = 61;
            this.grbStaticIp.TabStop = false;
            // 
            // lblServerPort
            // 
            this.lblServerPort.AutoSize = true;
            this.lblServerPort.Location = new System.Drawing.Point(344, 50);
            this.lblServerPort.Name = "lblServerPort";
            this.lblServerPort.Size = new System.Drawing.Size(67, 12);
            this.lblServerPort.TabIndex = 62;
            this.lblServerPort.Text = "Server Port";
            // 
            // lblServerIP
            // 
            this.lblServerIP.AutoSize = true;
            this.lblServerIP.Location = new System.Drawing.Point(344, 23);
            this.lblServerIP.Name = "lblServerIP";
            this.lblServerIP.Size = new System.Drawing.Size(56, 12);
            this.lblServerIP.TabIndex = 62;
            this.lblServerIP.Text = "Server IP";
            // 
            // lblGateway
            // 
            this.lblGateway.AutoSize = true;
            this.lblGateway.Location = new System.Drawing.Point(15, 104);
            this.lblGateway.Name = "lblGateway";
            this.lblGateway.Size = new System.Drawing.Size(55, 12);
            this.lblGateway.TabIndex = 62;
            this.lblGateway.Text = "Gateway";
            // 
            // lblSubMask
            // 
            this.lblSubMask.AutoSize = true;
            this.lblSubMask.Location = new System.Drawing.Point(15, 77);
            this.lblSubMask.Name = "lblSubMask";
            this.lblSubMask.Size = new System.Drawing.Size(79, 12);
            this.lblSubMask.TabIndex = 62;
            this.lblSubMask.Text = "Subnet Mask";
            // 
            // lblTIP
            // 
            this.lblTIP.AutoSize = true;
            this.lblTIP.Location = new System.Drawing.Point(15, 50);
            this.lblTIP.Name = "lblTIP";
            this.lblTIP.Size = new System.Drawing.Size(70, 12);
            this.lblTIP.TabIndex = 62;
            this.lblTIP.Text = "Terminal IP";
            // 
            // lblTID
            // 
            this.lblTID.AutoSize = true;
            this.lblTID.Location = new System.Drawing.Point(15, 23);
            this.lblTID.Name = "lblTID";
            this.lblTID.Size = new System.Drawing.Size(70, 12);
            this.lblTID.TabIndex = 62;
            this.lblTID.Text = "Terminal ID";
            // 
            // txtServerIP
            // 
            this.txtServerIP.AllowInternalTab = false;
            this.txtServerIP.AutoHeight = true;
            this.txtServerIP.BackColor = System.Drawing.SystemColors.Window;
            this.txtServerIP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtServerIP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtServerIP.FieldCount = 4;
            this.txtServerIP.Location = new System.Drawing.Point(433, 19);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.ReadOnly = false;
            this.txtServerIP.Size = new System.Drawing.Size(188, 21);
            this.txtServerIP.TabIndex = 61;
            this.txtServerIP.Text = "...";
            // 
            // txtGateway
            // 
            this.txtGateway.AllowInternalTab = false;
            this.txtGateway.AutoHeight = true;
            this.txtGateway.BackColor = System.Drawing.SystemColors.Window;
            this.txtGateway.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtGateway.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGateway.FieldCount = 4;
            this.txtGateway.Location = new System.Drawing.Point(137, 100);
            this.txtGateway.Name = "txtGateway";
            this.txtGateway.ReadOnly = false;
            this.txtGateway.Size = new System.Drawing.Size(188, 21);
            this.txtGateway.TabIndex = 61;
            this.txtGateway.Text = "...";
            // 
            // txtSubMask
            // 
            this.txtSubMask.AllowInternalTab = false;
            this.txtSubMask.AutoHeight = true;
            this.txtSubMask.BackColor = System.Drawing.SystemColors.Window;
            this.txtSubMask.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtSubMask.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSubMask.FieldCount = 4;
            this.txtSubMask.Location = new System.Drawing.Point(137, 73);
            this.txtSubMask.Name = "txtSubMask";
            this.txtSubMask.ReadOnly = false;
            this.txtSubMask.Size = new System.Drawing.Size(188, 21);
            this.txtSubMask.TabIndex = 61;
            this.txtSubMask.Text = "...";
            // 
            // txtTIP
            // 
            this.txtTIP.AllowInternalTab = false;
            this.txtTIP.AutoHeight = true;
            this.txtTIP.BackColor = System.Drawing.SystemColors.Window;
            this.txtTIP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTIP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTIP.FieldCount = 4;
            this.txtTIP.Location = new System.Drawing.Point(137, 46);
            this.txtTIP.Name = "txtTIP";
            this.txtTIP.ReadOnly = false;
            this.txtTIP.Size = new System.Drawing.Size(188, 21);
            this.txtTIP.TabIndex = 61;
            this.txtTIP.Text = "...";
            // 
            // txtServerPort
            // 
            this.txtServerPort.Location = new System.Drawing.Point(433, 46);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(188, 21);
            this.txtServerPort.TabIndex = 60;
            // 
            // grbSecurity
            // 
            this.grbSecurity.Controls.Add(this.lblPwd);
            this.grbSecurity.Controls.Add(this.lblSiteKey);
            this.grbSecurity.Controls.Add(this.chkLockConfig);
            this.grbSecurity.Controls.Add(this.chkNewPwd);
            this.grbSecurity.Controls.Add(this.txtNewPwd);
            this.grbSecurity.Controls.Add(this.txtPwd);
            this.grbSecurity.Controls.Add(this.txtSiteKey);
            this.grbSecurity.Location = new System.Drawing.Point(12, 447);
            this.grbSecurity.Name = "grbSecurity";
            this.grbSecurity.Size = new System.Drawing.Size(637, 131);
            this.grbSecurity.TabIndex = 62;
            this.grbSecurity.TabStop = false;
            this.grbSecurity.Text = "Security";
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(15, 51);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(62, 12);
            this.lblPwd.TabIndex = 62;
            this.lblPwd.Text = "Password";
            // 
            // lblSiteKey
            // 
            this.lblSiteKey.AutoSize = true;
            this.lblSiteKey.Location = new System.Drawing.Point(15, 24);
            this.lblSiteKey.Name = "lblSiteKey";
            this.lblSiteKey.Size = new System.Drawing.Size(52, 12);
            this.lblSiteKey.TabIndex = 62;
            this.lblSiteKey.Text = "Site Key";
            // 
            // chkLockConfig
            // 
            this.chkLockConfig.AutoSize = true;
            this.chkLockConfig.Location = new System.Drawing.Point(15, 102);
            this.chkLockConfig.Name = "chkLockConfig";
            this.chkLockConfig.Size = new System.Drawing.Size(513, 16);
            this.chkLockConfig.TabIndex = 1;
            this.chkLockConfig.Text = "Locking Configuration (If you check this value then you can\'t change setting anym" +
    "ore)";
            this.chkLockConfig.UseVisualStyleBackColor = true;
            // 
            // chkNewPwd
            // 
            this.chkNewPwd.AutoSize = true;
            this.chkNewPwd.Location = new System.Drawing.Point(15, 76);
            this.chkNewPwd.Name = "chkNewPwd";
            this.chkNewPwd.Size = new System.Drawing.Size(111, 16);
            this.chkNewPwd.TabIndex = 1;
            this.chkNewPwd.Text = "New Password";
            this.chkNewPwd.UseVisualStyleBackColor = true;
            // 
            // txtNewPwd
            // 
            this.txtNewPwd.Location = new System.Drawing.Point(135, 74);
            this.txtNewPwd.Name = "txtNewPwd";
            this.txtNewPwd.Size = new System.Drawing.Size(188, 21);
            this.txtNewPwd.TabIndex = 0;
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(135, 47);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Size = new System.Drawing.Size(188, 21);
            this.txtPwd.TabIndex = 0;
            // 
            // txtSiteKey
            // 
            this.txtSiteKey.Location = new System.Drawing.Point(135, 20);
            this.txtSiteKey.Name = "txtSiteKey";
            this.txtSiteKey.Size = new System.Drawing.Size(188, 21);
            this.txtSiteKey.TabIndex = 0;
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.Location = new System.Drawing.Point(9, 634);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(41, 12);
            this.lblMsg.TabIndex = 63;
            this.lblMsg.Text = "Ready";
            // 
            // TerminalFinderFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 652);
            this.Controls.Add(this.lblMsg);
            this.Controls.Add(this.grbSecurity);
            this.Controls.Add(this.grbStaticIp);
            this.Controls.Add(this.rdbStaticIP);
            this.Controls.Add(this.rdbDHCP);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lsvTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "TerminalFinderFm";
            this.Text = "TerminalFinderFm";
            this.Controls.SetChildIndex(this.lsvTerminal, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.rdbDHCP, 0);
            this.Controls.SetChildIndex(this.rdbStaticIP, 0);
            this.Controls.SetChildIndex(this.grbStaticIp, 0);
            this.Controls.SetChildIndex(this.grbSecurity, 0);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.grbStaticIp.ResumeLayout(false);
            this.grbStaticIp.PerformLayout();
            this.grbSecurity.ResumeLayout(false);
            this.grbSecurity.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lsvTerminal;
        private controls.PictureBoxEx btnApply;
        private controls.PictureBoxEx btnClose;
        private controls.ColorButton btnSearch;
        private System.Windows.Forms.RadioButton rdbDHCP;
        private System.Windows.Forms.RadioButton rdbStaticIP;
        private System.Windows.Forms.TextBox txtTID;
        private System.Windows.Forms.GroupBox grbStaticIp;
        public controls.IPAddressControl txtServerIP;
        public controls.IPAddressControl txtGateway;
        public controls.IPAddressControl txtSubMask;
        public controls.IPAddressControl txtTIP;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.GroupBox grbSecurity;
        private System.Windows.Forms.CheckBox chkNewPwd;
        private System.Windows.Forms.TextBox txtNewPwd;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.TextBox txtSiteKey;
        private System.Windows.Forms.Label lblServerPort;
        private System.Windows.Forms.Label lblServerIP;
        private System.Windows.Forms.Label lblGateway;
        private System.Windows.Forms.Label lblSubMask;
        private System.Windows.Forms.Label lblTIP;
        private System.Windows.Forms.Label lblTID;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblSiteKey;
        private System.Windows.Forms.CheckBox chkLockConfig;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.Label lblMsg;
    }
}