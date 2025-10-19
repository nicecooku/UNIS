namespace unis.presentation
{
    partial class ChangeSvrAddreFm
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
            this.grbUDBServer = new System.Windows.Forms.GroupBox();
            this.lblUDBEx = new System.Windows.Forms.Label();
            this.txtODBCName = new unis.controls.TextBoxEx();
            this.txtDBLogonPw = new unis.controls.TextBoxEx();
            this.lblODBCName = new System.Windows.Forms.Label();
            this.lblDBLogonPw = new System.Windows.Forms.Label();
            this.lblDBLogonID = new System.Windows.Forms.Label();
            this.txtLogonID = new unis.controls.TextBoxEx();
            this.lblUDBPort = new System.Windows.Forms.Label();
            this.txtUDBIp = new unis.controls.IPAddressControl();
            this.txtUDBPort = new System.Windows.Forms.TextBox();
            this.lblUDBIp = new System.Windows.Forms.Label();
            this.grbServer = new System.Windows.Forms.GroupBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblIp = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtIp = new unis.controls.IPAddressControl();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.grbUDBServer.SuspendLayout();
            this.grbServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // grbUDBServer
            // 
            this.grbUDBServer.Controls.Add(this.lblUDBEx);
            this.grbUDBServer.Controls.Add(this.txtODBCName);
            this.grbUDBServer.Controls.Add(this.txtDBLogonPw);
            this.grbUDBServer.Controls.Add(this.lblODBCName);
            this.grbUDBServer.Controls.Add(this.lblDBLogonPw);
            this.grbUDBServer.Controls.Add(this.lblDBLogonID);
            this.grbUDBServer.Controls.Add(this.txtLogonID);
            this.grbUDBServer.Controls.Add(this.lblUDBPort);
            this.grbUDBServer.Controls.Add(this.txtUDBIp);
            this.grbUDBServer.Controls.Add(this.txtUDBPort);
            this.grbUDBServer.Controls.Add(this.lblUDBIp);
            this.grbUDBServer.Location = new System.Drawing.Point(9, 76);
            this.grbUDBServer.Name = "grbUDBServer";
            this.grbUDBServer.Size = new System.Drawing.Size(360, 86);
            this.grbUDBServer.TabIndex = 0;
            this.grbUDBServer.TabStop = false;
            this.grbUDBServer.Text = "#데이터베이스 서버";
            // 
            // lblUDBEx
            // 
            this.lblUDBEx.AutoSize = true;
            this.lblUDBEx.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUDBEx.Location = new System.Drawing.Point(342, 69);
            this.lblUDBEx.Name = "lblUDBEx";
            this.lblUDBEx.Size = new System.Drawing.Size(13, 12);
            this.lblUDBEx.TabIndex = 9;
            this.lblUDBEx.Text = ">";
            this.lblUDBEx.Click += new System.EventHandler(this.lblUDBEx_Click);
            // 
            // txtODBCName
            // 
            this.txtODBCName.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtODBCName.ExceptChar = null;
            this.txtODBCName.Location = new System.Drawing.Point(132, 91);
            this.txtODBCName.MaxLength = 32;
            this.txtODBCName.Name = "txtODBCName";
            this.txtODBCName.Size = new System.Drawing.Size(212, 21);
            this.txtODBCName.TabIndex = 6;
            this.txtODBCName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtODBCName.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtODBCName.WaterMarkContensText = "";
            // 
            // txtDBLogonPw
            // 
            this.txtDBLogonPw.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtDBLogonPw.ExceptChar = null;
            this.txtDBLogonPw.Location = new System.Drawing.Point(132, 145);
            this.txtDBLogonPw.MaxLength = 24;
            this.txtDBLogonPw.Name = "txtDBLogonPw";
            this.txtDBLogonPw.PasswordChar = '*';
            this.txtDBLogonPw.Size = new System.Drawing.Size(212, 21);
            this.txtDBLogonPw.TabIndex = 7;
            this.txtDBLogonPw.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDBLogonPw.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDBLogonPw.WaterMarkContensText = "";
            // 
            // lblODBCName
            // 
            this.lblODBCName.AutoSize = true;
            this.lblODBCName.Location = new System.Drawing.Point(18, 95);
            this.lblODBCName.Name = "lblODBCName";
            this.lblODBCName.Size = new System.Drawing.Size(83, 12);
            this.lblODBCName.TabIndex = 3;
            this.lblODBCName.Text = "#ODBC Name";
            // 
            // lblDBLogonPw
            // 
            this.lblDBLogonPw.AutoSize = true;
            this.lblDBLogonPw.Location = new System.Drawing.Point(18, 149);
            this.lblDBLogonPw.Name = "lblDBLogonPw";
            this.lblDBLogonPw.Size = new System.Drawing.Size(68, 12);
            this.lblDBLogonPw.TabIndex = 4;
            this.lblDBLogonPw.Text = "#Logon Pw";
            // 
            // lblDBLogonID
            // 
            this.lblDBLogonID.AutoSize = true;
            this.lblDBLogonID.Location = new System.Drawing.Point(18, 122);
            this.lblDBLogonID.Name = "lblDBLogonID";
            this.lblDBLogonID.Size = new System.Drawing.Size(61, 12);
            this.lblDBLogonID.TabIndex = 5;
            this.lblDBLogonID.Text = "#Logon ID";
            // 
            // txtLogonID
            // 
            this.txtLogonID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtLogonID.ExceptChar = null;
            this.txtLogonID.Location = new System.Drawing.Point(132, 118);
            this.txtLogonID.MaxLength = 24;
            this.txtLogonID.Name = "txtLogonID";
            this.txtLogonID.Size = new System.Drawing.Size(212, 21);
            this.txtLogonID.TabIndex = 8;
            this.txtLogonID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLogonID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtLogonID.WaterMarkContensText = "";
            // 
            // lblUDBPort
            // 
            this.lblUDBPort.AutoSize = true;
            this.lblUDBPort.Location = new System.Drawing.Point(18, 45);
            this.lblUDBPort.Name = "lblUDBPort";
            this.lblUDBPort.Size = new System.Drawing.Size(91, 12);
            this.lblUDBPort.TabIndex = 0;
            this.lblUDBPort.Text = "#UDB 서버 포트";
            // 
            // txtUDBIp
            // 
            this.txtUDBIp.AllowInternalTab = false;
            this.txtUDBIp.AutoHeight = true;
            this.txtUDBIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtUDBIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtUDBIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUDBIp.FieldCount = 4;
            this.txtUDBIp.Location = new System.Drawing.Point(132, 20);
            this.txtUDBIp.Name = "txtUDBIp";
            this.txtUDBIp.ReadOnly = false;
            this.txtUDBIp.Size = new System.Drawing.Size(212, 21);
            this.txtUDBIp.TabIndex = 1;
            this.txtUDBIp.Text = "...";
            // 
            // txtUDBPort
            // 
            this.txtUDBPort.Location = new System.Drawing.Point(132, 47);
            this.txtUDBPort.Name = "txtUDBPort";
            this.txtUDBPort.Size = new System.Drawing.Size(212, 21);
            this.txtUDBPort.TabIndex = 2;
            this.txtUDBPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUDBIp
            // 
            this.lblUDBIp.AutoSize = true;
            this.lblUDBIp.Location = new System.Drawing.Point(18, 23);
            this.lblUDBIp.Name = "lblUDBIp";
            this.lblUDBIp.Size = new System.Drawing.Size(78, 12);
            this.lblUDBIp.TabIndex = 0;
            this.lblUDBIp.Text = "#UDB 서버 IP";
            // 
            // grbServer
            // 
            this.grbServer.Controls.Add(this.lblPort);
            this.grbServer.Controls.Add(this.lblIp);
            this.grbServer.Controls.Add(this.txtPort);
            this.grbServer.Controls.Add(this.txtIp);
            this.grbServer.Location = new System.Drawing.Point(9, 171);
            this.grbServer.Name = "grbServer";
            this.grbServer.Size = new System.Drawing.Size(360, 82);
            this.grbServer.TabIndex = 0;
            this.grbServer.TabStop = false;
            this.grbServer.Text = "#인증 서버";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(18, 45);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(63, 12);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "#서버 포트";
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(18, 23);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(75, 12);
            this.lblIp.TabIndex = 0;
            this.lblIp.Text = "#서버 아이피";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(132, 47);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(212, 21);
            this.txtPort.TabIndex = 4;
            this.txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtIp
            // 
            this.txtIp.AllowInternalTab = false;
            this.txtIp.AutoHeight = true;
            this.txtIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtIp.FieldCount = 4;
            this.txtIp.Location = new System.Drawing.Point(132, 20);
            this.txtIp.Name = "txtIp";
            this.txtIp.ReadOnly = false;
            this.txtIp.Size = new System.Drawing.Size(212, 21);
            this.txtIp.TabIndex = 3;
            this.txtIp.Text = "...";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(279, 271);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 27);
            this.btnCancel.TabIndex = 20;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(183, 271);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 27);
            this.btnApply.TabIndex = 19;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // ChangeSvrAddreFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#UDB 서버 및 인증 서버 접속 정보를 설정합니다.";
            this.BasicStyleSeparationLine = new System.Drawing.Point(20, 260);
            this.BasicStyleTopSize = new System.Drawing.Size(376, 45);
            this.ClientSize = new System.Drawing.Size(382, 310);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.grbUDBServer);
            this.Controls.Add(this.grbServer);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ChangeSvrAddreFm";
            this.Text = "";
            this.Controls.SetChildIndex(this.grbServer, 0);
            this.Controls.SetChildIndex(this.grbUDBServer, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.grbUDBServer.ResumeLayout(false);
            this.grbUDBServer.PerformLayout();
            this.grbServer.ResumeLayout(false);
            this.grbServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbUDBServer;
        private System.Windows.Forms.Label lblUDBPort;
        private System.Windows.Forms.Label lblUDBIp;
        private System.Windows.Forms.GroupBox grbServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblIp;
        private System.Windows.Forms.TextBox txtPort;
        public unis.controls.IPAddressControl txtUDBIp;
        public unis.controls.IPAddressControl txtIp;
        private System.Windows.Forms.TextBox txtUDBPort;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnApply;
        private System.Windows.Forms.Label lblUDBEx;
        private controls.TextBoxEx txtODBCName;
        private controls.TextBoxEx txtDBLogonPw;
        private System.Windows.Forms.Label lblODBCName;
        private System.Windows.Forms.Label lblDBLogonPw;
        private System.Windows.Forms.Label lblDBLogonID;
        private controls.TextBoxEx txtLogonID;
    }
}