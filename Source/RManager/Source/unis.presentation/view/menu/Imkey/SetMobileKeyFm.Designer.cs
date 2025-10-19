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
            this.txtPassword = new unis.controls.TextBoxEx();
            this.cbbTimezone = new System.Windows.Forms.ComboBox();
            this.lblServerDns = new System.Windows.Forms.Label();
            this.lblSecurityKey = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblTimezone = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnApply = new unis.controls.ColorButton();
            this.btnRenewalList = new unis.controls.ColorButton();
            this.txtStatus = new System.Windows.Forms.Label();
            this.cbbCountries = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCountry = new unis.controls.TextBoxEx();
            this.txtCompany = new unis.controls.TextBoxEx();
            this.rbtnSiteCode = new System.Windows.Forms.RadioButton();
            this.rbtnCompany = new System.Windows.Forms.RadioButton();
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
            this.txtServerDns.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtServerDns.WaterMarkContensText = "";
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
            this.txtSecurityKey.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSecurityKey.WaterMarkContensText = "";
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
            this.txtEmail.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtEmail.WaterMarkContensText = "";
            // 
            // txtCountryCode
            // 
            this.txtCountryCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtCountryCode.Enabled = false;
            this.txtCountryCode.ExceptChar = null;
            this.txtCountryCode.Location = new System.Drawing.Point(227, 269);
            this.txtCountryCode.MaxLength = 4;
            this.txtCountryCode.Name = "txtCountryCode";
            this.txtCountryCode.Size = new System.Drawing.Size(59, 21);
            this.txtCountryCode.TabIndex = 4;
            this.txtCountryCode.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCountryCode.WaterMarkContensText = "";
            // 
            // txtPhone
            // 
            this.txtPhone.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPhone.ExceptChar = null;
            this.txtPhone.Location = new System.Drawing.Point(352, 269);
            this.txtPhone.MaxLength = 12;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(150, 21);
            this.txtPhone.TabIndex = 6;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPhone.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPhone.WaterMarkContensText = "";
            // 
            // txtSiteCode
            // 
            this.txtSiteCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtSiteCode.ExceptChar = null;
            this.txtSiteCode.Location = new System.Drawing.Point(227, 324);
            this.txtSiteCode.MaxLength = 5;
            this.txtSiteCode.Name = "txtSiteCode";
            this.txtSiteCode.Size = new System.Drawing.Size(275, 21);
            this.txtSiteCode.TabIndex = 7;
            this.txtSiteCode.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSiteCode.WaterMarkContensText = "";
            // 
            // txtPassword
            // 
            this.txtPassword.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPassword.ExceptChar = null;
            this.txtPassword.Location = new System.Drawing.Point(227, 212);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(275, 21);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPassword.WaterMarkContensText = "";
            // 
            // cbbTimezone
            // 
            this.cbbTimezone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTimezone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTimezone.FormattingEnabled = true;
            this.cbbTimezone.Location = new System.Drawing.Point(227, 352);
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
            this.lblPhone.Location = new System.Drawing.Point(38, 244);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(141, 12);
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "#국가 코드 / 휴대폰 번호";
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(38, 216);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(59, 12);
            this.lblPwd.TabIndex = 0;
            this.lblPwd.Text = "#비민번호";
            // 
            // lblTimezone
            // 
            this.lblTimezone.AutoSize = true;
            this.lblTimezone.Location = new System.Drawing.Point(38, 355);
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
            this.btnClose.Location = new System.Drawing.Point(338, 403);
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
            this.btnApply.ButtonText = "#등록";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(112, 403);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 25);
            this.btnApply.TabIndex = 9;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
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
            this.btnRenewalList.Location = new System.Drawing.Point(224, 403);
            this.btnRenewalList.Name = "btnRenewalList";
            this.btnRenewalList.Size = new System.Drawing.Size(100, 25);
            this.btnRenewalList.TabIndex = 11;
            this.btnRenewalList.Click += new System.EventHandler(this.btnRenewalList_Click);
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(15, 437);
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
            this.cbbCountries.Location = new System.Drawing.Point(227, 241);
            this.cbbCountries.Name = "cbbCountries";
            this.cbbCountries.Size = new System.Drawing.Size(275, 20);
            this.cbbCountries.Sorted = true;
            this.cbbCountries.TabIndex = 5;
            this.cbbCountries.SelectedIndexChanged += new System.EventHandler(this.cbbCountries_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(329, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 12);
            this.label1.TabIndex = 74;
            this.label1.Text = "-";
            // 
            // txtCountry
            // 
            this.txtCountry.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtCountry.Enabled = false;
            this.txtCountry.ExceptChar = null;
            this.txtCountry.Location = new System.Drawing.Point(288, 269);
            this.txtCountry.MaxLength = 4;
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(30, 21);
            this.txtCountry.TabIndex = 4;
            this.txtCountry.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCountry.WaterMarkContensText = "";
            // 
            // txtCompany
            // 
            this.txtCompany.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtCompany.ExceptChar = null;
            this.txtCompany.Location = new System.Drawing.Point(227, 296);
            this.txtCompany.MaxLength = 100;
            this.txtCompany.Name = "txtCompany";
            this.txtCompany.Size = new System.Drawing.Size(275, 21);
            this.txtCompany.TabIndex = 8;
            this.txtCompany.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCompany.WaterMarkContensText = "";
            // 
            // rbtnSiteCode
            // 
            this.rbtnSiteCode.AutoSize = true;
            this.rbtnSiteCode.Location = new System.Drawing.Point(40, 325);
            this.rbtnSiteCode.Name = "rbtnSiteCode";
            this.rbtnSiteCode.Size = new System.Drawing.Size(89, 16);
            this.rbtnSiteCode.TabIndex = 75;
            this.rbtnSiteCode.TabStop = true;
            this.rbtnSiteCode.Text = "#사이트코드";
            this.rbtnSiteCode.UseVisualStyleBackColor = true;
            this.rbtnSiteCode.Click += new System.EventHandler(this.rbtnSiteCode_Click);
            // 
            // rbtnCompany
            // 
            this.rbtnCompany.AutoSize = true;
            this.rbtnCompany.Location = new System.Drawing.Point(40, 297);
            this.rbtnCompany.Name = "rbtnCompany";
            this.rbtnCompany.Size = new System.Drawing.Size(77, 16);
            this.rbtnCompany.TabIndex = 75;
            this.rbtnCompany.TabStop = true;
            this.rbtnCompany.Text = "#고객사명";
            this.rbtnCompany.UseVisualStyleBackColor = true;
            this.rbtnCompany.Click += new System.EventHandler(this.rbtnCompany_Click);
            // 
            // SetMobileKeyFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(462, 60);
            this.ClientSize = new System.Drawing.Size(542, 475);
            this.Controls.Add(this.rbtnCompany);
            this.Controls.Add(this.rbtnSiteCode);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbCountries);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRenewalList);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblTimezone);
            this.Controls.Add(this.lblPwd);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblSecurityKey);
            this.Controls.Add(this.lblServerDns);
            this.Controls.Add(this.cbbTimezone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtCompany);
            this.Controls.Add(this.txtSiteCode);
            this.Controls.Add(this.txtCountry);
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
            this.Controls.SetChildIndex(this.txtCountry, 0);
            this.Controls.SetChildIndex(this.txtSiteCode, 0);
            this.Controls.SetChildIndex(this.txtCompany, 0);
            this.Controls.SetChildIndex(this.txtPassword, 0);
            this.Controls.SetChildIndex(this.txtPhone, 0);
            this.Controls.SetChildIndex(this.cbbTimezone, 0);
            this.Controls.SetChildIndex(this.lblServerDns, 0);
            this.Controls.SetChildIndex(this.lblSecurityKey, 0);
            this.Controls.SetChildIndex(this.lblEmail, 0);
            this.Controls.SetChildIndex(this.lblPhone, 0);
            this.Controls.SetChildIndex(this.lblPwd, 0);
            this.Controls.SetChildIndex(this.lblTimezone, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnRenewalList, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.txtStatus, 0);
            this.Controls.SetChildIndex(this.cbbCountries, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.rbtnSiteCode, 0);
            this.Controls.SetChildIndex(this.rbtnCompany, 0);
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
        private controls.TextBoxEx txtPassword;
        private System.Windows.Forms.ComboBox cbbTimezone;
        private System.Windows.Forms.Label lblServerDns;
        private System.Windows.Forms.Label lblSecurityKey;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblTimezone;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnApply;
        private controls.ColorButton btnRenewalList;
        private System.Windows.Forms.Label txtStatus;
        private System.Windows.Forms.ComboBox cbbCountries;
        private System.Windows.Forms.Label label1;
        private controls.TextBoxEx txtCountry;
        private controls.TextBoxEx txtCompany;
        private System.Windows.Forms.RadioButton rbtnSiteCode;
        private System.Windows.Forms.RadioButton rbtnCompany;
    }
}