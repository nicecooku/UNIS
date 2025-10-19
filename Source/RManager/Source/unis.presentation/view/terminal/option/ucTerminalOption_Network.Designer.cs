namespace unis.presentation.view.terminal
{
    partial class ucTerminalOption_Network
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
            this.rdbNetMode1 = new System.Windows.Forms.RadioButton();
            this.rdbNetMode2 = new System.Windows.Forms.RadioButton();
            this.grbSetFunc = new unis.controls.GradationGroupBox();
            this.cbbOperationMode = new unis.controls.CustomComboBox();
            this.txtMealText = new System.Windows.Forms.TextBox();
            this.cbbAuthMode = new unis.controls.CustomComboBox();
            this.lblPrintText = new System.Windows.Forms.Label();
            this.lblOperationMode = new System.Windows.Forms.Label();
            this.lblAuthMode = new System.Windows.Forms.Label();
            this.grbFPLevel = new unis.controls.GradationGroupBox();
            this.txtTerminalIp = new unis.controls.IPAddressControl();
            this.txtGateway = new unis.controls.IPAddressControl();
            this.txtSubnetMask = new unis.controls.IPAddressControl();
            this.lblGateway = new System.Windows.Forms.Label();
            this.lblSubnetMask = new System.Windows.Forms.Label();
            this.lblTerminalIp = new System.Windows.Forms.Label();
            this.grbAuthServer = new unis.controls.GradationGroupBox();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.txtServerIp = new unis.controls.IPAddressControl();
            this.lblSocketPort = new System.Windows.Forms.Label();
            this.lblServerIp = new System.Windows.Forms.Label();
            this.grbSetFunc.SuspendLayout();
            this.grbFPLevel.SuspendLayout();
            this.grbAuthServer.SuspendLayout();
            this.SuspendLayout();
            // 
            // rdbNetMode1
            // 
            this.rdbNetMode1.AutoSize = true;
            this.rdbNetMode1.Enabled = false;
            this.rdbNetMode1.ForeColor = System.Drawing.Color.Black;
            this.rdbNetMode1.Location = new System.Drawing.Point(12, 13);
            this.rdbNetMode1.Name = "rdbNetMode1";
            this.rdbNetMode1.Size = new System.Drawing.Size(148, 16);
            this.rdbNetMode1.TabIndex = 12;
            this.rdbNetMode1.TabStop = true;
            this.rdbNetMode1.Text = "#자동으로 IP 주소 받기";
            this.rdbNetMode1.UseVisualStyleBackColor = true;
            // 
            // rdbNetMode2
            // 
            this.rdbNetMode2.AutoSize = true;
            this.rdbNetMode2.Enabled = false;
            this.rdbNetMode2.ForeColor = System.Drawing.Color.Black;
            this.rdbNetMode2.Location = new System.Drawing.Point(12, 35);
            this.rdbNetMode2.Name = "rdbNetMode2";
            this.rdbNetMode2.Size = new System.Drawing.Size(124, 16);
            this.rdbNetMode2.TabIndex = 12;
            this.rdbNetMode2.TabStop = true;
            this.rdbNetMode2.Text = "#다음 IP 주소 사용";
            this.rdbNetMode2.UseVisualStyleBackColor = true;
            // 
            // grbSetFunc
            // 
            this.grbSetFunc.BackgroundColor = System.Drawing.Color.White;
            this.grbSetFunc.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetFunc.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetFunc.BorderColor = System.Drawing.Color.Silver;
            this.grbSetFunc.BorderThickness = 1F;
            this.grbSetFunc.Controls.Add(this.cbbOperationMode);
            this.grbSetFunc.Controls.Add(this.txtMealText);
            this.grbSetFunc.Controls.Add(this.cbbAuthMode);
            this.grbSetFunc.Controls.Add(this.lblPrintText);
            this.grbSetFunc.Controls.Add(this.lblOperationMode);
            this.grbSetFunc.Controls.Add(this.lblAuthMode);
            this.grbSetFunc.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetFunc.GroupImage = null;
            this.grbSetFunc.GroupTitle = "#기능 설정";
            this.grbSetFunc.Location = new System.Drawing.Point(375, 35);
            this.grbSetFunc.Name = "grbSetFunc";
            this.grbSetFunc.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetFunc.PaintGroupBox = false;
            this.grbSetFunc.RoundCorners = 5;
            this.grbSetFunc.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetFunc.ShadowControl = true;
            this.grbSetFunc.ShadowThickness = 3;
            this.grbSetFunc.Size = new System.Drawing.Size(359, 145);
            this.grbSetFunc.TabIndex = 11;
            // 
            // cbbOperationMode
            // 
            this.cbbOperationMode.BackColor = System.Drawing.Color.White;
            this.cbbOperationMode.CheckText = "";
            this.cbbOperationMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //this.cbbOperationMode.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbbOperationMode.Location = new System.Drawing.Point(161, 66);
            this.cbbOperationMode.Name = "cbbOperationMode";
            this.cbbOperationMode.SelectedIndex = -1;
            this.cbbOperationMode.Size = new System.Drawing.Size(179, 25);
            this.cbbOperationMode.TabIndex = 37;
            this.cbbOperationMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // txtMealText
            // 
            this.txtMealText.Location = new System.Drawing.Point(161, 97);
            this.txtMealText.MaxLength = 30;
            this.txtMealText.Name = "txtMealText";
            this.txtMealText.Size = new System.Drawing.Size(179, 21);
            this.txtMealText.TabIndex = 3;
            // 
            // cbbAuthMode
            // 
            this.cbbAuthMode.BackColor = System.Drawing.Color.White;
            this.cbbAuthMode.CheckText = "";
            this.cbbAuthMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //this.cbbAuthMode.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbbAuthMode.Location = new System.Drawing.Point(161, 35);
            this.cbbAuthMode.Name = "cbbAuthMode";
            this.cbbAuthMode.SelectedIndex = -1;
            this.cbbAuthMode.Size = new System.Drawing.Size(179, 25);
            this.cbbAuthMode.TabIndex = 37;
            this.cbbAuthMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblPrintText
            // 
            this.lblPrintText.AutoSize = true;
            this.lblPrintText.Location = new System.Drawing.Point(26, 102);
            this.lblPrintText.Name = "lblPrintText";
            this.lblPrintText.Size = new System.Drawing.Size(119, 12);
            this.lblPrintText.TabIndex = 1;
            this.lblPrintText.Text = "#식수프린팅용텍스트";
            // 
            // lblOperationMode
            // 
            this.lblOperationMode.AutoSize = true;
            this.lblOperationMode.Location = new System.Drawing.Point(26, 73);
            this.lblOperationMode.Name = "lblOperationMode";
            this.lblOperationMode.Size = new System.Drawing.Size(59, 12);
            this.lblOperationMode.TabIndex = 1;
            this.lblOperationMode.Text = "#운영모드";
            // 
            // lblAuthMode
            // 
            this.lblAuthMode.AutoSize = true;
            this.lblAuthMode.Location = new System.Drawing.Point(26, 40);
            this.lblAuthMode.Name = "lblAuthMode";
            this.lblAuthMode.Size = new System.Drawing.Size(59, 12);
            this.lblAuthMode.TabIndex = 1;
            this.lblAuthMode.Text = "#인증모드";
            // 
            // grbFPLevel
            // 
            this.grbFPLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbFPLevel.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbFPLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbFPLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbFPLevel.BorderThickness = 1F;
            this.grbFPLevel.Controls.Add(this.txtTerminalIp);
            this.grbFPLevel.Controls.Add(this.txtGateway);
            this.grbFPLevel.Controls.Add(this.txtSubnetMask);
            this.grbFPLevel.Controls.Add(this.lblGateway);
            this.grbFPLevel.Controls.Add(this.lblSubnetMask);
            this.grbFPLevel.Controls.Add(this.lblTerminalIp);
            this.grbFPLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbFPLevel.Enabled = false;
            this.grbFPLevel.GroupImage = null;
            this.grbFPLevel.GroupTitle = "";
            this.grbFPLevel.Location = new System.Drawing.Point(10, 35);
            this.grbFPLevel.Name = "grbFPLevel";
            this.grbFPLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbFPLevel.PaintGroupBox = false;
            this.grbFPLevel.RoundCorners = 5;
            this.grbFPLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbFPLevel.ShadowControl = true;
            this.grbFPLevel.ShadowThickness = 3;
            this.grbFPLevel.Size = new System.Drawing.Size(348, 145);
            this.grbFPLevel.TabIndex = 11;
            // 
            // txtTerminalIp
            // 
            this.txtTerminalIp.AllowInternalTab = false;
            this.txtTerminalIp.AutoHeight = true;
            this.txtTerminalIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtTerminalIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTerminalIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTerminalIp.FieldCount = 4;
            this.txtTerminalIp.Location = new System.Drawing.Point(113, 35);
            this.txtTerminalIp.Name = "txtTerminalIp";
            this.txtTerminalIp.ReadOnly = false;
            this.txtTerminalIp.Size = new System.Drawing.Size(212, 21);
            this.txtTerminalIp.TabIndex = 3;
            this.txtTerminalIp.Text = "...";
            // 
            // txtGateway
            // 
            this.txtGateway.AllowInternalTab = false;
            this.txtGateway.AutoHeight = true;
            this.txtGateway.BackColor = System.Drawing.SystemColors.Window;
            this.txtGateway.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtGateway.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGateway.FieldCount = 4;
            this.txtGateway.Location = new System.Drawing.Point(113, 89);
            this.txtGateway.Name = "txtGateway";
            this.txtGateway.ReadOnly = false;
            this.txtGateway.Size = new System.Drawing.Size(212, 21);
            this.txtGateway.TabIndex = 3;
            this.txtGateway.Text = "...";
            // 
            // txtSubnetMask
            // 
            this.txtSubnetMask.AllowInternalTab = false;
            this.txtSubnetMask.AutoHeight = true;
            this.txtSubnetMask.BackColor = System.Drawing.SystemColors.Window;
            this.txtSubnetMask.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtSubnetMask.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSubnetMask.FieldCount = 4;
            this.txtSubnetMask.Location = new System.Drawing.Point(113, 62);
            this.txtSubnetMask.Name = "txtSubnetMask";
            this.txtSubnetMask.ReadOnly = false;
            this.txtSubnetMask.Size = new System.Drawing.Size(212, 21);
            this.txtSubnetMask.TabIndex = 3;
            this.txtSubnetMask.Text = "...";
            // 
            // lblGateway
            // 
            this.lblGateway.AutoSize = true;
            this.lblGateway.Location = new System.Drawing.Point(26, 92);
            this.lblGateway.Name = "lblGateway";
            this.lblGateway.Size = new System.Drawing.Size(71, 12);
            this.lblGateway.TabIndex = 1;
            this.lblGateway.Text = "#게이트웨이";
            // 
            // lblSubnetMask
            // 
            this.lblSubnetMask.AutoSize = true;
            this.lblSubnetMask.Location = new System.Drawing.Point(26, 66);
            this.lblSubnetMask.Name = "lblSubnetMask";
            this.lblSubnetMask.Size = new System.Drawing.Size(83, 12);
            this.lblSubnetMask.TabIndex = 1;
            this.lblSubnetMask.Text = "#서브넷마스크";
            // 
            // lblTerminalIp
            // 
            this.lblTerminalIp.AutoSize = true;
            this.lblTerminalIp.Location = new System.Drawing.Point(26, 38);
            this.lblTerminalIp.Name = "lblTerminalIp";
            this.lblTerminalIp.Size = new System.Drawing.Size(87, 12);
            this.lblTerminalIp.TabIndex = 1;
            this.lblTerminalIp.Text = "#단말기 아이피";
            // 
            // grbAuthServer
            // 
            this.grbAuthServer.BackgroundColor = System.Drawing.Color.White;
            this.grbAuthServer.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbAuthServer.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAuthServer.BorderColor = System.Drawing.Color.Silver;
            this.grbAuthServer.BorderThickness = 1F;
            this.grbAuthServer.Controls.Add(this.txtServerPort);
            this.grbAuthServer.Controls.Add(this.txtServerIp);
            this.grbAuthServer.Controls.Add(this.lblSocketPort);
            this.grbAuthServer.Controls.Add(this.lblServerIp);
            this.grbAuthServer.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbAuthServer.Enabled = false;
            this.grbAuthServer.GroupImage = null;
            this.grbAuthServer.GroupTitle = "#인증 서버";
            this.grbAuthServer.Location = new System.Drawing.Point(10, 186);
            this.grbAuthServer.Name = "grbAuthServer";
            this.grbAuthServer.Padding = new System.Windows.Forms.Padding(20);
            this.grbAuthServer.PaintGroupBox = false;
            this.grbAuthServer.RoundCorners = 5;
            this.grbAuthServer.ShadowColor = System.Drawing.Color.Silver;
            this.grbAuthServer.ShadowControl = true;
            this.grbAuthServer.ShadowThickness = 3;
            this.grbAuthServer.Size = new System.Drawing.Size(348, 105);
            this.grbAuthServer.TabIndex = 11;
            // 
            // txtServerPort
            // 
            this.txtServerPort.Location = new System.Drawing.Point(113, 62);
            this.txtServerPort.MaxLength = 4;
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(212, 21);
            this.txtServerPort.TabIndex = 3;
            this.txtServerPort.Text = "9870";
            this.txtServerPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtServerIp
            // 
            this.txtServerIp.AllowInternalTab = false;
            this.txtServerIp.AutoHeight = true;
            this.txtServerIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtServerIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtServerIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtServerIp.FieldCount = 4;
            this.txtServerIp.Location = new System.Drawing.Point(113, 35);
            this.txtServerIp.Name = "txtServerIp";
            this.txtServerIp.ReadOnly = false;
            this.txtServerIp.Size = new System.Drawing.Size(212, 21);
            this.txtServerIp.TabIndex = 3;
            this.txtServerIp.Text = "...";
            // 
            // lblSocketPort
            // 
            this.lblSocketPort.AutoSize = true;
            this.lblSocketPort.Location = new System.Drawing.Point(26, 66);
            this.lblSocketPort.Name = "lblSocketPort";
            this.lblSocketPort.Size = new System.Drawing.Size(63, 12);
            this.lblSocketPort.TabIndex = 1;
            this.lblSocketPort.Text = "#접속 포트";
            // 
            // lblServerIp
            // 
            this.lblServerIp.AutoSize = true;
            this.lblServerIp.Location = new System.Drawing.Point(26, 38);
            this.lblServerIp.Name = "lblServerIp";
            this.lblServerIp.Size = new System.Drawing.Size(75, 12);
            this.lblServerIp.TabIndex = 1;
            this.lblServerIp.Text = "#아이피 주소";
            // 
            // ucTerminalOption_Network
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.rdbNetMode2);
            this.Controls.Add(this.rdbNetMode1);
            this.Controls.Add(this.grbSetFunc);
            this.Controls.Add(this.grbAuthServer);
            this.Controls.Add(this.grbFPLevel);
            this.Name = "ucTerminalOption_Network";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbSetFunc.ResumeLayout(false);
            this.grbSetFunc.PerformLayout();
            this.grbFPLevel.ResumeLayout(false);
            this.grbFPLevel.PerformLayout();
            this.grbAuthServer.ResumeLayout(false);
            this.grbAuthServer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.GradationGroupBox grbFPLevel;
        private System.Windows.Forms.Label lblSubnetMask;
        private System.Windows.Forms.Label lblTerminalIp;
        public System.Windows.Forms.RadioButton rdbNetMode1;
        public System.Windows.Forms.RadioButton rdbNetMode2;
        private unis.controls.GradationGroupBox grbSetFunc;
        private System.Windows.Forms.Label lblOperationMode;
        private System.Windows.Forms.Label lblAuthMode;
        public System.Windows.Forms.TextBox txtMealText;
        private System.Windows.Forms.Label lblPrintText;
        public unis.controls.IPAddressControl txtTerminalIp;
        public unis.controls.IPAddressControl txtGateway;
        public unis.controls.IPAddressControl txtSubnetMask;
        private System.Windows.Forms.Label lblGateway;
        private unis.controls.GradationGroupBox grbAuthServer;
        public System.Windows.Forms.TextBox txtServerPort;
        public unis.controls.IPAddressControl txtServerIp;
        private System.Windows.Forms.Label lblSocketPort;
        private System.Windows.Forms.Label lblServerIp;
        public controls.CustomComboBox cbbAuthMode;
        public controls.CustomComboBox cbbOperationMode;
    }
}
