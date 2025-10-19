namespace unis.presentation.view.menu
{
    partial class SetMobileKeyFm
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
            this.txtServerDns = new unis.controls.TextBoxEx();
            this.txtSecurityKey = new unis.controls.TextBoxEx();
            this.txtEmail = new unis.controls.TextBoxEx();
            this.txtCountryCode = new unis.controls.TextBoxEx();
            this.txtPhone = new unis.controls.TextBoxEx();
            this.txtSiteCode = new unis.controls.TextBoxEx();
            this.txtName = new unis.controls.TextBoxEx();
            this.txtPassword = new unis.controls.TextBoxEx();
            this.cbbTimezone = new System.Windows.Forms.ComboBox();
            this.lblServerDns = new System.Windows.Forms.Label();
            this.lblSecurityKey = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblSiteCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblTimezone = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnApply = new unis.controls.ColorButton();
            this.btnRetry = new unis.controls.ColorButton();
            this.btnRenewalList = new unis.controls.ColorButton();
            this.cbbMacAddre = new System.Windows.Forms.ComboBox();
            this.lblMacAddre = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.Label();
            this.cbbCountries = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtServerDns
            // 
            this.txtServerDns.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtServerDns.ExceptChar = null;
            this.txtServerDns.Location = new System.Drawing.Point(227, 131);
            this.txtServerDns.MaxLength = 100;
            this.txtServerDns.Name = "txtServerDns";
            this.txtServerDns.Size = new System.Drawing.Size(275, 21);
            this.txtServerDns.TabIndex = 1;
            this.txtServerDns.Text = "www.mobilekeyservice.com";
            // 
            // txtSecurityKey
            // 
            this.txtSecurityKey.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtSecurityKey.Enabled = false;
            this.txtSecurityKey.ExceptChar = null;
            this.txtSecurityKey.Location = new System.Drawing.Point(227, 158);
            this.txtSecurityKey.MaxLength = 100;
            this.txtSecurityKey.Name = "txtSecurityKey";
            this.txtSecurityKey.PasswordChar = '*';
            this.txtSecurityKey.Size = new System.Drawing.Size(275, 21);
            this.txtSecurityKey.TabIndex = 2;
            // 
            // txtEmail
            // 
            this.txtEmail.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtEmail.ExceptChar = null;
            this.txtEmail.Location = new System.Drawing.Point(227, 185);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(275, 21);
            this.txtEmail.TabIndex = 3;
            // 
            // txtCountryCode
            // 
            this.txtCountryCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtCountryCode.ExceptChar = null;
            this.txtCountryCode.Location = new System.Drawing.Point(227, 240);
            this.txtCountryCode.MaxLength = 4;
            this.txtCountryCode.Name = "txtCountryCode";
            this.txtCountryCode.Size = new System.Drawing.Size(59, 21);
            this.txtCountryCode.TabIndex = 4;
            // 
            // txtPhone
            // 
            this.txtPhone.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPhone.ExceptChar = null;
            this.txtPhone.Location = new System.Drawing.Point(303, 240);
            this.txtPhone.MaxLength = 12;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(199, 21);
            this.txtPhone.TabIndex = 5;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSiteCode
            // 
            this.txtSiteCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtSiteCode.ExceptChar = null;
            this.txtSiteCode.Location = new System.Drawing.Point(227, 267);
            this.txtSiteCode.MaxLength = 6;
            this.txtSiteCode.Name = "txtSiteCode";
            this.txtSiteCode.Size = new System.Drawing.Size(275, 21);
            this.txtSiteCode.TabIndex = 6;
            // 
            // txtName
            // 
            this.txtName.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtName.ExceptChar = null;
            this.txtName.Location = new System.Drawing.Point(227, 294);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(275, 21);
            this.txtName.TabIndex = 7;
            // 
            // txtPassword
            // 
            this.txtPassword.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPassword.ExceptChar = null;
            this.txtPassword.Location = new System.Drawing.Point(227, 321);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(275, 21);
            this.txtPassword.TabIndex = 8;
            // 
            // cbbTimezone
            // 
            this.cbbTimezone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTimezone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTimezone.FormattingEnabled = true;
            this.cbbTimezone.Location = new System.Drawing.Point(227, 349);
            this.cbbTimezone.Name = "cbbTimezone";
            this.cbbTimezone.Size = new System.Drawing.Size(275, 20);
            this.cbbTimezone.TabIndex = 9;
            this.cbbTimezone.SelectedIndexChanged += new System.EventHandler(this.cbbTimezone_SelectedIndexChanged);
            // 
            // lblServerDns
            // 
            this.lblServerDns.AutoSize = true;
            this.lblServerDns.Location = new System.Drawing.Point(38, 134);
            this.lblServerDns.Name = "lblServerDns";
            this.lblServerDns.Size = new System.Drawing.Size(63, 12);
            this.lblServerDns.TabIndex = 0;
            this.lblServerDns.Text = "#서버 주소";
            // 
            // lblSecurityKey
            // 
            this.lblSecurityKey.AutoSize = true;
            this.lblSecurityKey.Location = new System.Drawing.Point(38, 161);
            this.lblSecurityKey.Name = "lblSecurityKey";
            this.lblSecurityKey.Size = new System.Drawing.Size(111, 12);
            this.lblSecurityKey.TabIndex = 0;
            this.lblSecurityKey.Text = "#클라이언트 보안키";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(38, 188);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(75, 12);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "#이메일 주소";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(38, 215);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(141, 12);
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "#국가 코드 / 휴대폰 번호";
            // 
            // lblSiteCode
            // 
            this.lblSiteCode.AutoSize = true;
            this.lblSiteCode.Location = new System.Drawing.Point(38, 270);
            this.lblSiteCode.Name = "lblSiteCode";
            this.lblSiteCode.Size = new System.Drawing.Size(75, 12);
            this.lblSiteCode.TabIndex = 0;
            this.lblSiteCode.Text = "#사이트 코드";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(38, 297);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "#이름";
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(38, 324);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(59, 12);
            this.lblPwd.TabIndex = 0;
            this.lblPwd.Text = "#비민번호";
            // 
            // lblTimezone
            // 
            this.lblTimezone.AutoSize = true;
            this.lblTimezone.Location = new System.Drawing.Point(38, 352);
            this.lblTimezone.Name = "lblTimezone";
            this.lblTimezone.Size = new System.Drawing.Size(47, 12);
            this.lblTimezone.TabIndex = 0;
            this.lblTimezone.Text = "#타임존";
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
            this.btnClose.Location = new System.Drawing.Point(402, 412);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 12;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(72, 412);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 25);
            this.btnApply.TabIndex = 9;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.AccessibleDescription = "";
            this.btnRetry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRetry.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRetry.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRetry.ButtonText = "#연결 재시도";
            this.btnRetry.ButtonTextColor = System.Drawing.Color.White;
            this.btnRetry.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRetry.Location = new System.Drawing.Point(182, 412);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(100, 25);
            this.btnRetry.TabIndex = 10;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnRenewalList
            // 
            this.btnRenewalList.AccessibleDescription = "";
            this.btnRenewalList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRenewalList.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRenewalList.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRenewalList.ButtonText = "#갱신 목록 관리";
            this.btnRenewalList.ButtonTextColor = System.Drawing.Color.White;
            this.btnRenewalList.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRenewalList.Location = new System.Drawing.Point(292, 412);
            this.btnRenewalList.Name = "btnRenewalList";
            this.btnRenewalList.Size = new System.Drawing.Size(100, 25);
            this.btnRenewalList.TabIndex = 11;
            this.btnRenewalList.Click += new System.EventHandler(this.btnRenewalList_Click);
            // 
            // cbbMacAddre
            // 
            this.cbbMacAddre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMacAddre.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbMacAddre.FormattingEnabled = true;
            this.cbbMacAddre.Location = new System.Drawing.Point(227, 375);
            this.cbbMacAddre.Name = "cbbMacAddre";
            this.cbbMacAddre.Size = new System.Drawing.Size(275, 20);
            this.cbbMacAddre.TabIndex = 10;
            this.cbbMacAddre.Visible = false;
            // 
            // lblMacAddre
            // 
            this.lblMacAddre.AutoSize = true;
            this.lblMacAddre.Location = new System.Drawing.Point(38, 378);
            this.lblMacAddre.Name = "lblMacAddre";
            this.lblMacAddre.Size = new System.Drawing.Size(67, 12);
            this.lblMacAddre.TabIndex = 0;
            this.lblMacAddre.Text = "#MAC 주소";
            this.lblMacAddre.Visible = false;
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(15, 439);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(511, 17);
            this.txtStatus.TabIndex = 72;
            this.txtStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // cbbCountries
            // 
            this.cbbCountries.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCountries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbCountries.FormattingEnabled = true;
            this.cbbCountries.Location = new System.Drawing.Point(227, 212);
            this.cbbCountries.Name = "cbbCountries";
            this.cbbCountries.Size = new System.Drawing.Size(275, 20);
            this.cbbCountries.Sorted = true;
            this.cbbCountries.TabIndex = 73;
            this.cbbCountries.SelectedIndexChanged += new System.EventHandler(this.cbbCountries_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(289, 245);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 12);
            this.label1.TabIndex = 74;
            this.label1.Text = "-";
            // 
            // SetMobileKeyFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(462, 60);
            this.ClientSize = new System.Drawing.Size(542, 475);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbCountries);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRenewalList);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblMacAddre);
            this.Controls.Add(this.lblTimezone);
            this.Controls.Add(this.lblPwd);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblSiteCode);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblSecurityKey);
            this.Controls.Add(this.lblServerDns);
            this.Controls.Add(this.cbbMacAddre);
            this.Controls.Add(this.cbbTimezone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtSiteCode);
            this.Controls.Add(this.txtCountryCode);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtSecurityKey);
            this.Controls.Add(this.txtServerDns);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetMobileKeyFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetMobileKeyFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetMobileKeyFm_FormClosing);
            this.Load += new System.EventHandler(this.SetMobileKeyFm_Load);
            this.Controls.SetChildIndex(this.txtServerDns, 0);
            this.Controls.SetChildIndex(this.txtSecurityKey, 0);
            this.Controls.SetChildIndex(this.txtEmail, 0);
            this.Controls.SetChildIndex(this.txtCountryCode, 0);
            this.Controls.SetChildIndex(this.txtSiteCode, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.txtPassword, 0);
            this.Controls.SetChildIndex(this.txtPhone, 0);
            this.Controls.SetChildIndex(this.cbbTimezone, 0);
            this.Controls.SetChildIndex(this.cbbMacAddre, 0);
            this.Controls.SetChildIndex(this.lblServerDns, 0);
            this.Controls.SetChildIndex(this.lblSecurityKey, 0);
            this.Controls.SetChildIndex(this.lblEmail, 0);
            this.Controls.SetChildIndex(this.lblPhone, 0);
            this.Controls.SetChildIndex(this.lblSiteCode, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.lblPwd, 0);
            this.Controls.SetChildIndex(this.lblTimezone, 0);
            this.Controls.SetChildIndex(this.lblMacAddre, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnRetry, 0);
            this.Controls.SetChildIndex(this.btnRenewalList, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.txtStatus, 0);
            this.Controls.SetChildIndex(this.cbbCountries, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.TextBoxEx txtServerDns;
        private controls.TextBoxEx txtSecurityKey;
        private controls.TextBoxEx txtEmail;
        private controls.TextBoxEx txtCountryCode;
        private controls.TextBoxEx txtPhone;
        private controls.TextBoxEx txtSiteCode;
        private controls.TextBoxEx txtName;
        private controls.TextBoxEx txtPassword;
        private System.Windows.Forms.ComboBox cbbTimezone;
        private System.Windows.Forms.Label lblServerDns;
        private System.Windows.Forms.Label lblSecurityKey;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblSiteCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblTimezone;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnApply;
        private controls.ColorButton btnRetry;
        private controls.ColorButton btnRenewalList;
        private System.Windows.Forms.ComboBox cbbMacAddre;
        private System.Windows.Forms.Label lblMacAddre;
        private System.Windows.Forms.Label txtStatus;
        private System.Windows.Forms.ComboBox cbbCountries;
        private System.Windows.Forms.Label label1;
    }
}