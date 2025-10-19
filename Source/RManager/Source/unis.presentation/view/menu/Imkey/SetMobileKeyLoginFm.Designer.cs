namespace unis.presentation.view.menu
{
    partial class SetMobileKeyLoginFm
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
            this.txtEmail = new unis.controls.TextBoxEx();
            this.txtPassword = new unis.controls.TextBoxEx();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnLogin = new unis.controls.ColorButton();
            this.btnLogOut = new unis.controls.ColorButton();
            this.btnRegAdmin = new unis.controls.ColorButton();
            this.txtStatus = new System.Windows.Forms.Label();
            this.linkPurchase = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // txtEmail
            // 
            this.txtEmail.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtEmail.ExceptChar = null;
            this.txtEmail.Location = new System.Drawing.Point(227, 135);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(275, 21);
            this.txtEmail.TabIndex = 3;
            this.txtEmail.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtEmail.WaterMarkContensText = "";
            // 
            // txtPassword
            // 
            this.txtPassword.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtPassword.ExceptChar = null;
            this.txtPassword.Location = new System.Drawing.Point(227, 161);
            this.txtPassword.MaxLength = 20;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(275, 21);
            this.txtPassword.TabIndex = 8;
            this.txtPassword.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPassword.WaterMarkContensText = "";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(38, 138);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(75, 12);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "#이메일 주소";
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(38, 164);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(59, 12);
            this.lblPwd.TabIndex = 0;
            this.lblPwd.Text = "#비민번호";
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
            this.btnClose.Location = new System.Drawing.Point(402, 215);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 12;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.AccessibleDescription = "";
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLogin.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLogin.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnLogin.ButtonText = "#로그인";
            this.btnLogin.ButtonTextColor = System.Drawing.Color.White;
            this.btnLogin.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnLogin.Location = new System.Drawing.Point(72, 215);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 25);
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.AccessibleDescription = "";
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLogOut.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLogOut.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnLogOut.ButtonText = "#로그아웃";
            this.btnLogOut.ButtonTextColor = System.Drawing.Color.White;
            this.btnLogOut.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnLogOut.Location = new System.Drawing.Point(182, 215);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(100, 25);
            this.btnLogOut.TabIndex = 10;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnRegAdmin
            // 
            this.btnRegAdmin.AccessibleDescription = "";
            this.btnRegAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegAdmin.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegAdmin.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegAdmin.ButtonText = "#회원가입";
            this.btnRegAdmin.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegAdmin.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegAdmin.Location = new System.Drawing.Point(292, 215);
            this.btnRegAdmin.Name = "btnRegAdmin";
            this.btnRegAdmin.Size = new System.Drawing.Size(100, 25);
            this.btnRegAdmin.TabIndex = 11;
            this.btnRegAdmin.Click += new System.EventHandler(this.btnRegAdmin_Click);
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(15, 242);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(511, 17);
            this.txtStatus.TabIndex = 72;
            this.txtStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // linkPurchase
            // 
            this.linkPurchase.AutoSize = true;
            this.linkPurchase.Location = new System.Drawing.Point(38, 190);
            this.linkPurchase.Name = "linkPurchase";
            this.linkPurchase.Size = new System.Drawing.Size(61, 12);
            this.linkPurchase.TabIndex = 73;
            this.linkPurchase.TabStop = true;
            this.linkPurchase.Text = "linkLabel1";
            this.linkPurchase.Visible = false;
            this.linkPurchase.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkPurchase_LinkClicked);
            // 
            // SetMobileKeyLoginFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(466, 60);
            this.ClientSize = new System.Drawing.Size(546, 288);
            this.Controls.Add(this.linkPurchase);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRegAdmin);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblPwd);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtEmail);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetMobileKeyLoginFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetMobileKeyLoginFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetMobileKeyLoginFm_FormClosing);
            this.Load += new System.EventHandler(this.SetMobileKeyLoginFm_Load);
            this.Controls.SetChildIndex(this.txtEmail, 0);
            this.Controls.SetChildIndex(this.txtPassword, 0);
            this.Controls.SetChildIndex(this.lblEmail, 0);
            this.Controls.SetChildIndex(this.lblPwd, 0);
            this.Controls.SetChildIndex(this.btnLogin, 0);
            this.Controls.SetChildIndex(this.btnLogOut, 0);
            this.Controls.SetChildIndex(this.btnRegAdmin, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.txtStatus, 0);
            this.Controls.SetChildIndex(this.linkPurchase, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.TextBoxEx txtEmail;
        private controls.TextBoxEx txtPassword;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPwd;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnLogin;
        private controls.ColorButton btnLogOut;
        private controls.ColorButton btnRegAdmin;
        private System.Windows.Forms.Label txtStatus;
        private System.Windows.Forms.LinkLabel linkPurchase;
    }
 
}