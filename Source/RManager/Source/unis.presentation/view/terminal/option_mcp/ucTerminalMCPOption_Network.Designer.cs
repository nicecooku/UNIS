namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Network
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
            this.grbAccessLevel = new unis.controls.GradationGroupBox();
            this.txtPort = new unis.controls.TextBoxEx();
            this.txtSip = new unis.controls.IPAddressControl();
            this.txtDHCPGateway = new unis.controls.IPAddressControl();
            this.txtGateway = new unis.controls.IPAddressControl();
            this.txtDHCPSubnet = new unis.controls.IPAddressControl();
            this.txtSubnet = new unis.controls.IPAddressControl();
            this.txtDHCPAddress = new unis.controls.IPAddressControl();
            this.txtTerminalIP = new unis.controls.IPAddressControl();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblDHCPGateway = new System.Windows.Forms.Label();
            this.lblSip = new System.Windows.Forms.Label();
            this.lblDHCPAddress = new System.Windows.Forms.Label();
            this.lblGateway = new System.Windows.Forms.Label();
            this.lblDHCPSubnet = new System.Windows.Forms.Label();
            this.lblTerminalIP = new System.Windows.Forms.Label();
            this.lblSubnet = new System.Windows.Forms.Label();
            this.rdbDHCP = new System.Windows.Forms.RadioButton();
            this.rdbStatic = new System.Windows.Forms.RadioButton();
            this.grbAccessLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.txtPort);
            this.grbAccessLevel.Controls.Add(this.txtSip);
            this.grbAccessLevel.Controls.Add(this.txtDHCPGateway);
            this.grbAccessLevel.Controls.Add(this.txtGateway);
            this.grbAccessLevel.Controls.Add(this.txtDHCPSubnet);
            this.grbAccessLevel.Controls.Add(this.txtSubnet);
            this.grbAccessLevel.Controls.Add(this.txtDHCPAddress);
            this.grbAccessLevel.Controls.Add(this.txtTerminalIP);
            this.grbAccessLevel.Controls.Add(this.lblPort);
            this.grbAccessLevel.Controls.Add(this.lblDHCPGateway);
            this.grbAccessLevel.Controls.Add(this.lblSip);
            this.grbAccessLevel.Controls.Add(this.lblDHCPAddress);
            this.grbAccessLevel.Controls.Add(this.lblGateway);
            this.grbAccessLevel.Controls.Add(this.lblDHCPSubnet);
            this.grbAccessLevel.Controls.Add(this.lblTerminalIP);
            this.grbAccessLevel.Controls.Add(this.lblSubnet);
            this.grbAccessLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbAccessLevel.GroupImage = null;
            this.grbAccessLevel.GroupTitle = "";
            this.grbAccessLevel.Location = new System.Drawing.Point(5, 48);
            this.grbAccessLevel.Name = "grbAccessLevel";
            this.grbAccessLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbAccessLevel.PaintGroupBox = false;
            this.grbAccessLevel.RoundCorners = 1;
            this.grbAccessLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.ShadowControl = false;
            this.grbAccessLevel.ShadowThickness = 3;
            this.grbAccessLevel.Size = new System.Drawing.Size(790, 365);
            this.grbAccessLevel.TabIndex = 40;
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(178, 140);
            this.txtPort.Name = "txtPort";
            this.txtPort.AllowedChar = controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPort.Size = new System.Drawing.Size(212, 21);
            this.txtPort.TabIndex = 19;
            this.txtPort.Text = "0";
            this.txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSip
            // 
            this.txtSip.AllowInternalTab = false;
            this.txtSip.AutoHeight = true;
            this.txtSip.BackColor = System.Drawing.SystemColors.Window;
            this.txtSip.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtSip.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSip.FieldCount = 4;
            this.txtSip.Location = new System.Drawing.Point(178, 113);
            this.txtSip.Name = "txtSip";
            this.txtSip.ReadOnly = false;
            this.txtSip.Size = new System.Drawing.Size(212, 21);
            this.txtSip.TabIndex = 18;
            this.txtSip.Text = "...";
            // 
            // txtDHCPGateway
            // 
            this.txtDHCPGateway.AllowInternalTab = false;
            this.txtDHCPGateway.AutoHeight = true;
            this.txtDHCPGateway.BackColor = System.Drawing.SystemColors.Window;
            this.txtDHCPGateway.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtDHCPGateway.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDHCPGateway.FieldCount = 4;
            this.txtDHCPGateway.Location = new System.Drawing.Point(555, 86);
            this.txtDHCPGateway.Name = "txtDHCPGateway";
            this.txtDHCPGateway.ReadOnly = false;
            this.txtDHCPGateway.Size = new System.Drawing.Size(212, 21);
            this.txtDHCPGateway.TabIndex = 18;
            this.txtDHCPGateway.Text = "...";
            this.txtDHCPGateway.Visible = false;
            // 
            // txtGateway
            // 
            this.txtGateway.AllowInternalTab = false;
            this.txtGateway.AutoHeight = true;
            this.txtGateway.BackColor = System.Drawing.SystemColors.Window;
            this.txtGateway.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtGateway.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGateway.FieldCount = 4;
            this.txtGateway.Location = new System.Drawing.Point(178, 86);
            this.txtGateway.Name = "txtGateway";
            this.txtGateway.ReadOnly = false;
            this.txtGateway.Size = new System.Drawing.Size(212, 21);
            this.txtGateway.TabIndex = 18;
            this.txtGateway.Text = "...";
            // 
            // txtDHCPSubnet
            // 
            this.txtDHCPSubnet.AllowInternalTab = false;
            this.txtDHCPSubnet.AutoHeight = true;
            this.txtDHCPSubnet.BackColor = System.Drawing.SystemColors.Window;
            this.txtDHCPSubnet.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtDHCPSubnet.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDHCPSubnet.FieldCount = 4;
            this.txtDHCPSubnet.Location = new System.Drawing.Point(555, 59);
            this.txtDHCPSubnet.Name = "txtDHCPSubnet";
            this.txtDHCPSubnet.ReadOnly = false;
            this.txtDHCPSubnet.Size = new System.Drawing.Size(212, 21);
            this.txtDHCPSubnet.TabIndex = 18;
            this.txtDHCPSubnet.Text = "...";
            this.txtDHCPSubnet.Visible = false;
            // 
            // txtSubnet
            // 
            this.txtSubnet.AllowInternalTab = false;
            this.txtSubnet.AutoHeight = true;
            this.txtSubnet.BackColor = System.Drawing.SystemColors.Window;
            this.txtSubnet.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtSubnet.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSubnet.FieldCount = 4;
            this.txtSubnet.Location = new System.Drawing.Point(178, 59);
            this.txtSubnet.Name = "txtSubnet";
            this.txtSubnet.ReadOnly = false;
            this.txtSubnet.Size = new System.Drawing.Size(212, 21);
            this.txtSubnet.TabIndex = 18;
            this.txtSubnet.Text = "...";
            // 
            // txtDHCPAddress
            // 
            this.txtDHCPAddress.AllowInternalTab = false;
            this.txtDHCPAddress.AutoHeight = true;
            this.txtDHCPAddress.BackColor = System.Drawing.SystemColors.Window;
            this.txtDHCPAddress.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtDHCPAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDHCPAddress.FieldCount = 4;
            this.txtDHCPAddress.Location = new System.Drawing.Point(555, 32);
            this.txtDHCPAddress.Name = "txtDHCPAddress";
            this.txtDHCPAddress.ReadOnly = false;
            this.txtDHCPAddress.Size = new System.Drawing.Size(212, 21);
            this.txtDHCPAddress.TabIndex = 18;
            this.txtDHCPAddress.Text = "...";
            this.txtDHCPAddress.Visible = false;
            // 
            // txtTerminalIP
            // 
            this.txtTerminalIP.AllowInternalTab = false;
            this.txtTerminalIP.AutoHeight = true;
            this.txtTerminalIP.BackColor = System.Drawing.SystemColors.Window;
            this.txtTerminalIP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTerminalIP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTerminalIP.FieldCount = 4;
            this.txtTerminalIP.Location = new System.Drawing.Point(178, 32);
            this.txtTerminalIP.Name = "txtTerminalIP";
            this.txtTerminalIP.ReadOnly = false;
            this.txtTerminalIP.Size = new System.Drawing.Size(212, 21);
            this.txtTerminalIP.TabIndex = 18;
            this.txtTerminalIP.Text = "...";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(21, 143);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(59, 12);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "#서버포트";
            // 
            // lblDHCPGateway
            // 
            this.lblDHCPGateway.AutoSize = true;
            this.lblDHCPGateway.Location = new System.Drawing.Point(398, 91);
            this.lblDHCPGateway.Name = "lblDHCPGateway";
            this.lblDHCPGateway.Size = new System.Drawing.Size(108, 12);
            this.lblDHCPGateway.TabIndex = 1;
            this.lblDHCPGateway.Text = "#DHCP 게이트웨이";
            this.lblDHCPGateway.Visible = false;
            // 
            // lblSip
            // 
            this.lblSip.AutoSize = true;
            this.lblSip.Location = new System.Drawing.Point(21, 116);
            this.lblSip.Name = "lblSip";
            this.lblSip.Size = new System.Drawing.Size(75, 12);
            this.lblSip.TabIndex = 1;
            this.lblSip.Text = "#서버 아이피";
            // 
            // lblDHCPAddress
            // 
            this.lblDHCPAddress.AutoSize = true;
            this.lblDHCPAddress.Location = new System.Drawing.Point(398, 41);
            this.lblDHCPAddress.Name = "lblDHCPAddress";
            this.lblDHCPAddress.Size = new System.Drawing.Size(72, 12);
            this.lblDHCPAddress.TabIndex = 1;
            this.lblDHCPAddress.Text = "#DHCP 주소";
            this.lblDHCPAddress.Visible = false;
            // 
            // lblGateway
            // 
            this.lblGateway.AutoSize = true;
            this.lblGateway.Location = new System.Drawing.Point(21, 91);
            this.lblGateway.Name = "lblGateway";
            this.lblGateway.Size = new System.Drawing.Size(71, 12);
            this.lblGateway.TabIndex = 1;
            this.lblGateway.Text = "#게이트웨이";
            // 
            // lblDHCPSubnet
            // 
            this.lblDHCPSubnet.AutoSize = true;
            this.lblDHCPSubnet.Location = new System.Drawing.Point(398, 68);
            this.lblDHCPSubnet.Name = "lblDHCPSubnet";
            this.lblDHCPSubnet.Size = new System.Drawing.Size(124, 12);
            this.lblDHCPSubnet.TabIndex = 1;
            this.lblDHCPSubnet.Text = "#DHCP 서브넷 마스크";
            this.lblDHCPSubnet.Visible = false;
            // 
            // lblTerminalIP
            // 
            this.lblTerminalIP.AutoSize = true;
            this.lblTerminalIP.Location = new System.Drawing.Point(21, 41);
            this.lblTerminalIP.Name = "lblTerminalIP";
            this.lblTerminalIP.Size = new System.Drawing.Size(62, 12);
            this.lblTerminalIP.TabIndex = 1;
            this.lblTerminalIP.Text = "#단말기 IP";
            // 
            // lblSubnet
            // 
            this.lblSubnet.AutoSize = true;
            this.lblSubnet.Location = new System.Drawing.Point(21, 68);
            this.lblSubnet.Name = "lblSubnet";
            this.lblSubnet.Size = new System.Drawing.Size(83, 12);
            this.lblSubnet.TabIndex = 1;
            this.lblSubnet.Text = "#서브넷마스크";
            // 
            // rdbDHCP
            // 
            this.rdbDHCP.AutoSize = true;
            this.rdbDHCP.Checked = true;
            this.rdbDHCP.Location = new System.Drawing.Point(13, 14);
            this.rdbDHCP.Name = "rdbDHCP";
            this.rdbDHCP.Size = new System.Drawing.Size(148, 16);
            this.rdbDHCP.TabIndex = 41;
            this.rdbDHCP.TabStop = true;
            this.rdbDHCP.Text = "#자동으로 IP 주소 받기";
            this.rdbDHCP.UseVisualStyleBackColor = true;
            this.rdbDHCP.CheckedChanged += new System.EventHandler(this.rdbDHCP_CheckedChanged);
            // 
            // rdbStatic
            // 
            this.rdbStatic.AutoSize = true;
            this.rdbStatic.Location = new System.Drawing.Point(13, 36);
            this.rdbStatic.Name = "rdbStatic";
            this.rdbStatic.Size = new System.Drawing.Size(124, 16);
            this.rdbStatic.TabIndex = 41;
            this.rdbStatic.Text = "#다음 IP 주소 사용";
            this.rdbStatic.UseVisualStyleBackColor = true;
            this.rdbStatic.CheckedChanged += new System.EventHandler(this.rdbStatic_CheckedChanged);
            // 
            // ucTerminalMCPOption_Network
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.rdbStatic);
            this.Controls.Add(this.rdbDHCP);
            this.Controls.Add(this.grbAccessLevel);
            this.Name = "ucTerminalMCPOption_Network";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.GradationGroupBox grbAccessLevel;
        private System.Windows.Forms.Label lblGateway;
        private System.Windows.Forms.Label lblSubnet;
        public controls.IPAddressControl txtTerminalIP;
        private controls.TextBoxEx txtPort;
        public controls.IPAddressControl txtSip;
        public controls.IPAddressControl txtDHCPGateway;
        public controls.IPAddressControl txtGateway;
        public controls.IPAddressControl txtDHCPSubnet;
        public controls.IPAddressControl txtSubnet;
        public controls.IPAddressControl txtDHCPAddress;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblDHCPGateway;
        private System.Windows.Forms.Label lblSip;
        private System.Windows.Forms.Label lblDHCPAddress;
        private System.Windows.Forms.Label lblDHCPSubnet;
        private System.Windows.Forms.Label lblTerminalIP;
        private System.Windows.Forms.RadioButton rdbDHCP;
        private System.Windows.Forms.RadioButton rdbStatic;


    }
}
