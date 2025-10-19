namespace unis.presentation.view.setting
{
    partial class ucOtherOption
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
            this.grbSetWebAccess = new System.Windows.Forms.GroupBox();
            this.chkWebDoor = new unis.controls.CheckBoxEx();
            this.chkWebAccess = new unis.controls.CheckBoxEx();
            this.grbSetMobileAccess = new System.Windows.Forms.GroupBox();
            this.chkMobileDoor = new unis.controls.CheckBoxEx();
            this.chkMobileAccess = new unis.controls.CheckBoxEx();
            this.grbGeneral = new unis.controls.GradationGroupBox();
            this.txtNet2_Ip = new unis.controls.IPAddressControl();
            this.chkUseNet2 = new unis.controls.CheckBoxEx();
            this.lblNet2_Pw = new System.Windows.Forms.Label();
            this.lblNet2_ID = new System.Windows.Forms.Label();
            this.lblNet2_Port = new System.Windows.Forms.Label();
            this.lblNet2_Ip = new System.Windows.Forms.Label();
            this.txtNet2_Pw = new unis.controls.TextBoxEx();
            this.txtNet2_ID = new unis.controls.TextBoxEx();
            this.txtNet2_Port = new unis.controls.TextBoxEx();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbSetWebAccess.SuspendLayout();
            this.grbSetMobileAccess.SuspendLayout();
            this.grbGeneral.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbSetWebAccess
            // 
            this.grbSetWebAccess.Controls.Add(this.chkWebDoor);
            this.grbSetWebAccess.Controls.Add(this.chkWebAccess);
            this.grbSetWebAccess.Location = new System.Drawing.Point(395, 312);
            this.grbSetWebAccess.Name = "grbSetWebAccess";
            this.grbSetWebAccess.Size = new System.Drawing.Size(303, 89);
            this.grbSetWebAccess.TabIndex = 0;
            this.grbSetWebAccess.TabStop = false;
            this.grbSetWebAccess.Text = "#웹 공개 범위 설정";
            this.grbSetWebAccess.Visible = false;
            // 
            // chkWebDoor
            // 
            this.chkWebDoor.AutoSize = true;
            this.chkWebDoor.BackColor = System.Drawing.Color.Transparent;
            this.chkWebDoor.Checked = false;
            this.chkWebDoor.CheckedImg = null;
            this.chkWebDoor.CheckText = "#출입문 제어";
            this.chkWebDoor.Location = new System.Drawing.Point(18, 53);
            this.chkWebDoor.Name = "chkWebDoor";
            this.chkWebDoor.NotCheckedImg = null;
            this.chkWebDoor.Size = new System.Drawing.Size(97, 18);
            this.chkWebDoor.TabIndex = 0;
            this.chkWebDoor.CheckedChanged += new System.EventHandler(this.chkWebDoor_CheckedChanged);
            this.chkWebDoor.MouseEnter += new System.EventHandler(this.chkWebDoor_MouseEnter);
            // 
            // chkWebAccess
            // 
            this.chkWebAccess.AutoSize = true;
            this.chkWebAccess.BackColor = System.Drawing.Color.Transparent;
            this.chkWebAccess.Checked = false;
            this.chkWebAccess.CheckedImg = null;
            this.chkWebAccess.CheckText = "#접속 허용";
            this.chkWebAccess.Location = new System.Drawing.Point(18, 31);
            this.chkWebAccess.Name = "chkWebAccess";
            this.chkWebAccess.NotCheckedImg = null;
            this.chkWebAccess.Size = new System.Drawing.Size(85, 18);
            this.chkWebAccess.TabIndex = 0;
            this.chkWebAccess.CheckedChanged += new System.EventHandler(this.chkWebAccess_CheckedChanged);
            this.chkWebAccess.MouseEnter += new System.EventHandler(this.chkWebAccess_MouseEnter);
            // 
            // grbSetMobileAccess
            // 
            this.grbSetMobileAccess.Controls.Add(this.chkMobileDoor);
            this.grbSetMobileAccess.Controls.Add(this.chkMobileAccess);
            this.grbSetMobileAccess.Location = new System.Drawing.Point(395, 407);
            this.grbSetMobileAccess.Name = "grbSetMobileAccess";
            this.grbSetMobileAccess.Size = new System.Drawing.Size(303, 89);
            this.grbSetMobileAccess.TabIndex = 0;
            this.grbSetMobileAccess.TabStop = false;
            this.grbSetMobileAccess.Text = "#모바일 공개 범위 설정";
            this.grbSetMobileAccess.Visible = false;
            // 
            // chkMobileDoor
            // 
            this.chkMobileDoor.AutoSize = true;
            this.chkMobileDoor.BackColor = System.Drawing.Color.Transparent;
            this.chkMobileDoor.Checked = false;
            this.chkMobileDoor.CheckedImg = null;
            this.chkMobileDoor.CheckText = "#출입문 제어";
            this.chkMobileDoor.Location = new System.Drawing.Point(18, 53);
            this.chkMobileDoor.Name = "chkMobileDoor";
            this.chkMobileDoor.NotCheckedImg = null;
            this.chkMobileDoor.Size = new System.Drawing.Size(97, 18);
            this.chkMobileDoor.TabIndex = 0;
            this.chkMobileDoor.CheckedChanged += new System.EventHandler(this.chkMobileDoor_CheckedChanged);
            this.chkMobileDoor.MouseEnter += new System.EventHandler(this.chkMobileDoor_MouseEnter);
            // 
            // chkMobileAccess
            // 
            this.chkMobileAccess.AutoSize = true;
            this.chkMobileAccess.BackColor = System.Drawing.Color.Transparent;
            this.chkMobileAccess.Checked = false;
            this.chkMobileAccess.CheckedImg = null;
            this.chkMobileAccess.CheckText = "#접속 허용";
            this.chkMobileAccess.Location = new System.Drawing.Point(18, 31);
            this.chkMobileAccess.Name = "chkMobileAccess";
            this.chkMobileAccess.NotCheckedImg = null;
            this.chkMobileAccess.Size = new System.Drawing.Size(85, 18);
            this.chkMobileAccess.TabIndex = 0;
            this.chkMobileAccess.CheckedChanged += new System.EventHandler(this.chkMobileAccess_CheckedChanged);
            this.chkMobileAccess.MouseEnter += new System.EventHandler(this.chkMobileAccess_MouseEnter);
            // 
            // grbGeneral
            // 
            this.grbGeneral.BackgroundColor = System.Drawing.Color.White;
            this.grbGeneral.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbGeneral.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbGeneral.BorderColor = System.Drawing.Color.Silver;
            this.grbGeneral.BorderThickness = 1F;
            this.grbGeneral.Controls.Add(this.txtNet2_Ip);
            this.grbGeneral.Controls.Add(this.chkUseNet2);
            this.grbGeneral.Controls.Add(this.lblNet2_Pw);
            this.grbGeneral.Controls.Add(this.lblNet2_ID);
            this.grbGeneral.Controls.Add(this.lblNet2_Port);
            this.grbGeneral.Controls.Add(this.lblNet2_Ip);
            this.grbGeneral.Controls.Add(this.txtNet2_Pw);
            this.grbGeneral.Controls.Add(this.txtNet2_ID);
            this.grbGeneral.Controls.Add(this.txtNet2_Port);
            this.grbGeneral.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbGeneral.GroupImage = null;
            this.grbGeneral.GroupTitle = "Paxton Net2";
            this.grbGeneral.Location = new System.Drawing.Point(10, 10);
            this.grbGeneral.Name = "grbGeneral";
            this.grbGeneral.Padding = new System.Windows.Forms.Padding(20);
            this.grbGeneral.PaintGroupBox = false;
            this.grbGeneral.RoundCorners = 1;
            this.grbGeneral.ShadowColor = System.Drawing.Color.Silver;
            this.grbGeneral.ShadowControl = true;
            this.grbGeneral.ShadowThickness = 3;
            this.grbGeneral.Size = new System.Drawing.Size(363, 180);
            this.grbGeneral.TabIndex = 0;
            this.grbGeneral.MouseEnter += new System.EventHandler(this.grbGeneral_MouseEnter);
            // 
            // txtNet2_Ip
            // 
            this.txtNet2_Ip.AllowInternalTab = false;
            this.txtNet2_Ip.AutoHeight = true;
            this.txtNet2_Ip.BackColor = System.Drawing.SystemColors.Window;
            this.txtNet2_Ip.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtNet2_Ip.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNet2_Ip.FieldCount = 4;
            this.txtNet2_Ip.Location = new System.Drawing.Point(135, 59);
            this.txtNet2_Ip.Name = "txtNet2_Ip";
            this.txtNet2_Ip.ReadOnly = false;
            this.txtNet2_Ip.Size = new System.Drawing.Size(176, 21);
            this.txtNet2_Ip.TabIndex = 2;
            this.txtNet2_Ip.Text = "...";
            this.txtNet2_Ip.TextChanged += new System.EventHandler(this.txtNet2_Ip_TextChanged);
            this.txtNet2_Ip.MouseEnter += new System.EventHandler(this.txtNet2_Ip_MouseEnter);
            // 
            // chkUseNet2
            // 
            this.chkUseNet2.AutoSize = true;
            this.chkUseNet2.BackColor = System.Drawing.Color.Transparent;
            this.chkUseNet2.Checked = false;
            this.chkUseNet2.CheckedImg = null;
            this.chkUseNet2.CheckText = "Used";
            this.chkUseNet2.Location = new System.Drawing.Point(19, 34);
            this.chkUseNet2.Name = "chkUseNet2";
            this.chkUseNet2.NotCheckedImg = null;
            this.chkUseNet2.Size = new System.Drawing.Size(85, 18);
            this.chkUseNet2.TabIndex = 1;
            this.chkUseNet2.CheckedChanged += new System.EventHandler(this.chkUseNet2_CheckedChanged);
            this.chkUseNet2.MouseEnter += new System.EventHandler(this.chkUseNet2_MouseEnter);
            // 
            // lblNet2_Pw
            // 
            this.lblNet2_Pw.AutoSize = true;
            this.lblNet2_Pw.Location = new System.Drawing.Point(19, 144);
            this.lblNet2_Pw.Name = "lblNet2_Pw";
            this.lblNet2_Pw.Size = new System.Drawing.Size(59, 12);
            this.lblNet2_Pw.TabIndex = 0;
            this.lblNet2_Pw.Text = "#비밀번호";
            // 
            // lblNet2_ID
            // 
            this.lblNet2_ID.AutoSize = true;
            this.lblNet2_ID.Location = new System.Drawing.Point(19, 117);
            this.lblNet2_ID.Name = "lblNet2_ID";
            this.lblNet2_ID.Size = new System.Drawing.Size(47, 12);
            this.lblNet2_ID.TabIndex = 0;
            this.lblNet2_ID.Text = "#아이디";
            // 
            // lblNet2_Port
            // 
            this.lblNet2_Port.AutoSize = true;
            this.lblNet2_Port.Location = new System.Drawing.Point(19, 90);
            this.lblNet2_Port.Name = "lblNet2_Port";
            this.lblNet2_Port.Size = new System.Drawing.Size(63, 12);
            this.lblNet2_Port.TabIndex = 0;
            this.lblNet2_Port.Text = "#접속 포트";
            // 
            // lblNet2_Ip
            // 
            this.lblNet2_Ip.AutoSize = true;
            this.lblNet2_Ip.Location = new System.Drawing.Point(19, 63);
            this.lblNet2_Ip.Name = "lblNet2_Ip";
            this.lblNet2_Ip.Size = new System.Drawing.Size(75, 12);
            this.lblNet2_Ip.TabIndex = 0;
            this.lblNet2_Ip.Text = "#아이피 주소";
            // 
            // txtNet2_Pw
            // 
            this.txtNet2_Pw.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtNet2_Pw.ExceptChar = null;
            this.txtNet2_Pw.Location = new System.Drawing.Point(135, 140);
            this.txtNet2_Pw.MaxLength = 50;
            this.txtNet2_Pw.Name = "txtNet2_Pw";
            this.txtNet2_Pw.PasswordChar = '*';
            this.txtNet2_Pw.Size = new System.Drawing.Size(176, 21);
            this.txtNet2_Pw.TabIndex = 5;
            this.txtNet2_Pw.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNet2_Pw.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtNet2_Pw.WaterMarkContensText = "";
            this.txtNet2_Pw.TextChanged += new System.EventHandler(this.txtNet2_Pw_TextChanged);
            this.txtNet2_Pw.MouseEnter += new System.EventHandler(this.txtNet2_Pw_MouseEnter);
            // 
            // txtNet2_ID
            // 
            this.txtNet2_ID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtNet2_ID.ExceptChar = null;
            this.txtNet2_ID.Location = new System.Drawing.Point(135, 113);
            this.txtNet2_ID.MaxLength = 50;
            this.txtNet2_ID.Name = "txtNet2_ID";
            this.txtNet2_ID.Size = new System.Drawing.Size(176, 21);
            this.txtNet2_ID.TabIndex = 4;
            this.txtNet2_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNet2_ID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtNet2_ID.WaterMarkContensText = "";
            this.txtNet2_ID.TextChanged += new System.EventHandler(this.txtNet2_ID_TextChanged);
            this.txtNet2_ID.MouseEnter += new System.EventHandler(this.txtNet2_ID_MouseEnter);
            // 
            // txtNet2_Port
            // 
            this.txtNet2_Port.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtNet2_Port.ExceptChar = null;
            this.txtNet2_Port.Location = new System.Drawing.Point(135, 86);
            this.txtNet2_Port.MaxLength = 5;
            this.txtNet2_Port.Name = "txtNet2_Port";
            this.txtNet2_Port.Size = new System.Drawing.Size(176, 21);
            this.txtNet2_Port.TabIndex = 3;
            this.txtNet2_Port.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNet2_Port.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtNet2_Port.WaterMarkContensText = "";
            this.txtNet2_Port.TextChanged += new System.EventHandler(this.txtNet2_Port_TextChanged);
            this.txtNet2_Port.MouseEnter += new System.EventHandler(this.txtNet2_Port_MouseEnter);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 502);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(716, 50);
            this.lblMessage.TabIndex = 6;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // ucOtherOption
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.grbGeneral);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grbSetMobileAccess);
            this.Controls.Add(this.grbSetWebAccess);
            this.Name = "ucOtherOption";
            this.Size = new System.Drawing.Size(716, 552);
            this.MouseEnter += new System.EventHandler(this.ucOtherOption_MouseEnter);
            this.grbSetWebAccess.ResumeLayout(false);
            this.grbSetWebAccess.PerformLayout();
            this.grbSetMobileAccess.ResumeLayout(false);
            this.grbSetMobileAccess.PerformLayout();
            this.grbGeneral.ResumeLayout(false);
            this.grbGeneral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbSetWebAccess;
        private unis.controls.CheckBoxEx chkWebDoor;
        private unis.controls.CheckBoxEx chkWebAccess;
        private System.Windows.Forms.GroupBox grbSetMobileAccess;
        private unis.controls.CheckBoxEx chkMobileDoor;
        private unis.controls.CheckBoxEx chkMobileAccess;
        private unis.controls.RibbonLabel lblMessage;
        public controls.GradationGroupBox grbGeneral;
        public controls.IPAddressControl txtNet2_Ip;
        private System.Windows.Forms.Label lblNet2_Pw;
        private System.Windows.Forms.Label lblNet2_ID;
        private System.Windows.Forms.Label lblNet2_Port;
        private System.Windows.Forms.Label lblNet2_Ip;
        private controls.TextBoxEx txtNet2_Pw;
        private controls.TextBoxEx txtNet2_ID;
        private controls.TextBoxEx txtNet2_Port;
        private controls.CheckBoxEx chkUseNet2;


    }
}
