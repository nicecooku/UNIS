namespace unis.presentation.view
{
    partial class ucLogonView_Basic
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
            this.components = new System.ComponentModel.Container();
            this.lblStatus = new System.Windows.Forms.Label();
            this.timer_msg = new System.Windows.Forms.Timer(this.components);
            this.picCopyRight = new System.Windows.Forms.PictureBox();
            this.picUnisLog = new System.Windows.Forms.PictureBox();
            this.pnlLogon = new System.Windows.Forms.Panel();
            this.btnFP = new unis.controls.PictureBoxEx();
            this.chkMasterLogin = new unis.controls.CheckBoxEx();
            this.btnOk = new unis.presentation.ucSubBtn();
            this.txtID = new unis.controls.TextBoxEx();
            this.txtPassword = new unis.controls.TextBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.picCopyRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUnisLog)).BeginInit();
            this.pnlLogon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFP)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGray;
            this.lblStatus.Location = new System.Drawing.Point(14, 19);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 12);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.TextChanged += new System.EventHandler(this.lblStatus_TextChanged);
            // 
            // timer_msg
            // 
            this.timer_msg.Interval = 1000;
            this.timer_msg.Tick += new System.EventHandler(this.timer_msg_Tick);
            // 
            // picCopyRight
            // 
            this.picCopyRight.Image = global::unis.presentation.Properties.Resources.copylight_text;
            this.picCopyRight.Location = new System.Drawing.Point(298, 682);
            this.picCopyRight.Name = "picCopyRight";
            this.picCopyRight.Size = new System.Drawing.Size(258, 14);
            this.picCopyRight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picCopyRight.TabIndex = 18;
            this.picCopyRight.TabStop = false;
            // 
            // picUnisLog
            // 
            this.picUnisLog.BackgroundImage = global::unis.presentation.Properties.Resources.welcome_basic;
            this.picUnisLog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picUnisLog.Location = new System.Drawing.Point(512, 153);
            this.picUnisLog.Name = "picUnisLog";
            this.picUnisLog.Size = new System.Drawing.Size(125, 85);
            this.picUnisLog.TabIndex = 15;
            this.picUnisLog.TabStop = false;
            // 
            // pnlLogon
            // 
            this.pnlLogon.BackColor = System.Drawing.SystemColors.Control;
            this.pnlLogon.BackgroundImage = global::unis.presentation.Properties.Resources.login_box_basic;
            this.pnlLogon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlLogon.Controls.Add(this.btnFP);
            this.pnlLogon.Controls.Add(this.chkMasterLogin);
            this.pnlLogon.Controls.Add(this.btnOk);
            this.pnlLogon.Controls.Add(this.txtID);
            this.pnlLogon.Controls.Add(this.txtPassword);
            this.pnlLogon.Location = new System.Drawing.Point(247, 244);
            this.pnlLogon.Name = "pnlLogon";
            this.pnlLogon.Size = new System.Drawing.Size(390, 400);
            this.pnlLogon.TabIndex = 13;
            // 
            // btnFP
            // 
            this.btnFP.BackColor = System.Drawing.Color.Transparent;
            this.btnFP.BackgroundImage = global::unis.presentation.Properties.Resources.bt_fingerprint;
            this.btnFP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFP.ButtonDown = global::unis.presentation.Properties.Resources.bt_fingerprint_click;
            this.btnFP.ButtonEnter = global::unis.presentation.Properties.Resources.bt_fingerprint;
            this.btnFP.ButtonLeave = global::unis.presentation.Properties.Resources.bt_fingerprint;
            this.btnFP.ButtonText = "#지문입력";
            this.btnFP.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFP.ButtonTextColor = System.Drawing.Color.White;
            this.btnFP.ButtonTextSize = 9;
            this.btnFP.ButtonUp = global::unis.presentation.Properties.Resources.bt_fingerprint;
            this.btnFP.Location = new System.Drawing.Point(237, 168);
            this.btnFP.Name = "btnFP";
            this.btnFP.Size = new System.Drawing.Size(102, 30);
            this.btnFP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnFP.TabIndex = 15;
            this.btnFP.TabStop = false;
            this.btnFP.Click += new System.EventHandler(this.btnInputFP_Click);
            // 
            // chkMasterLogin
            // 
            this.chkMasterLogin.AutoSize = true;
            this.chkMasterLogin.BackColor = System.Drawing.Color.Transparent;
            this.chkMasterLogin.Checked = false;
            this.chkMasterLogin.CheckedImg = null;
            this.chkMasterLogin.CheckText = "#마스터 관리자 로그인";
            this.chkMasterLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.chkMasterLogin.Location = new System.Drawing.Point(76, 178);
            this.chkMasterLogin.Name = "chkMasterLogin";
            this.chkMasterLogin.NotCheckedImg = null;
            this.chkMasterLogin.Size = new System.Drawing.Size(149, 18);
            this.chkMasterLogin.TabIndex = 19;
            this.chkMasterLogin.CheckedChanged += new System.EventHandler(this.chkMasterLogin_CheckedChanged);
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(66)))), ((int)(((byte)(185)))));
            this.btnOk.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(66)))), ((int)(((byte)(185)))));
            this.btnOk.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(66)))), ((int)(((byte)(185)))));
            this.btnOk.ButtonText = "#로그인";
            this.btnOk.ButtonTextColor = System.Drawing.Color.White;
            this.btnOk.ButtonTextDownColor = System.Drawing.Color.White;
            this.btnOk.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOk.Location = new System.Drawing.Point(23, 336);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(344, 41);
            this.btnOk.TabIndex = 18;
            this.btnOk.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtID
            // 
            this.txtID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtID.ExceptChar = null;
            this.txtID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.txtID.Location = new System.Drawing.Point(87, 213);
            this.txtID.MaxLength = 8;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(241, 14);
            this.txtID.TabIndex = 8;
            this.txtID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtID.WaterMarkContensText = "";
            // 
            // txtPassword
            // 
            this.txtPassword.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.ExceptChar = null;
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.txtPassword.Location = new System.Drawing.Point(87, 256);
            this.txtPassword.MaxLength = 31;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(241, 14);
            this.txtPassword.TabIndex = 9;
            this.txtPassword.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPassword.WaterMarkContensText = "";
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            // 
            // ucLogonView_Basic
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.picCopyRight);
            this.Controls.Add(this.picUnisLog);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlLogon);
            this.Name = "ucLogonView_Basic";
            this.Size = new System.Drawing.Size(1024, 768);
            this.Resize += new System.EventHandler(this.ucLogonView_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.picCopyRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUnisLog)).EndInit();
            this.pnlLogon.ResumeLayout(false);
            this.pnlLogon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.TextBoxEx txtPassword;
        private unis.controls.TextBoxEx txtID;
        private System.Windows.Forms.Panel pnlLogon;
        public System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timer_msg;
        private System.Windows.Forms.PictureBox picUnisLog;
        private unis.controls.PictureBoxEx btnFP;
        private ucSubBtn btnOk;
        private unis.controls.CheckBoxEx chkMasterLogin;
        private System.Windows.Forms.PictureBox picCopyRight;
    }
}
