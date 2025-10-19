namespace unis.presentation.view.setting
{
    partial class SetDatabaseFm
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
            this.btnDelPicture = new AeroButton();
            this.btnDelTerminal = new AeroButton();
            this.btnDelUser = new AeroButton();
            this.btnDelFP = new AeroButton();
            this.btnDelCard = new AeroButton();
            this.btnDelFace = new AeroButton();
            this.btnDelLog = new AeroButton();
            this.btnDelTotal = new AeroButton();
            this.grbServerInfo = new unis.controls.GradationGroupBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.grbServerInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDelPicture
            // 
            this.btnDelPicture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelPicture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelPicture.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelPicture.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelPicture.Location = new System.Drawing.Point(33, 246);
            this.btnDelPicture.Name = "btnDelPicture";
            this.btnDelPicture.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelPicture.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelPicture.Size = new System.Drawing.Size(345, 33);
            this.btnDelPicture.TabIndex = 3;
            this.btnDelPicture.Text = "Delete from picture";
            this.btnDelPicture.Click += new System.EventHandler(this.btnDelPicture_Click);
            // 
            // btnDelTerminal
            // 
            this.btnDelTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelTerminal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelTerminal.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTerminal.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTerminal.Location = new System.Drawing.Point(33, 51);
            this.btnDelTerminal.Name = "btnDelTerminal";
            this.btnDelTerminal.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelTerminal.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTerminal.Size = new System.Drawing.Size(345, 33);
            this.btnDelTerminal.TabIndex = 3;
            this.btnDelTerminal.Text = "Delete from terminal";
            this.btnDelTerminal.Click += new System.EventHandler(this.btnDelTerminal_Click);
            // 
            // btnDelUser
            // 
            this.btnDelUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelUser.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelUser.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelUser.Location = new System.Drawing.Point(33, 90);
            this.btnDelUser.Name = "btnDelUser";
            this.btnDelUser.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelUser.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelUser.Size = new System.Drawing.Size(345, 33);
            this.btnDelUser.TabIndex = 3;
            this.btnDelUser.Text = "Delete from user";
            this.btnDelUser.Click += new System.EventHandler(this.btnDelUser_Click);
            // 
            // btnDelFP
            // 
            this.btnDelFP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelFP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelFP.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFP.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFP.Location = new System.Drawing.Point(33, 129);
            this.btnDelFP.Name = "btnDelFP";
            this.btnDelFP.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelFP.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFP.Size = new System.Drawing.Size(345, 33);
            this.btnDelFP.TabIndex = 3;
            this.btnDelFP.Text = "Delete from fingerprint";
            this.btnDelFP.Click += new System.EventHandler(this.btnDelFP_Click);
            // 
            // btnDelCard
            // 
            this.btnDelCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelCard.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelCard.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelCard.Location = new System.Drawing.Point(33, 168);
            this.btnDelCard.Name = "btnDelCard";
            this.btnDelCard.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelCard.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelCard.Size = new System.Drawing.Size(345, 33);
            this.btnDelCard.TabIndex = 3;
            this.btnDelCard.Text = "Delete from card";
            this.btnDelCard.Click += new System.EventHandler(this.btnDelCard_Click);
            // 
            // btnDelFace
            // 
            this.btnDelFace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelFace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelFace.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFace.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFace.Location = new System.Drawing.Point(33, 207);
            this.btnDelFace.Name = "btnDelFace";
            this.btnDelFace.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelFace.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelFace.Size = new System.Drawing.Size(345, 33);
            this.btnDelFace.TabIndex = 3;
            this.btnDelFace.Text = "Delete from face";
            this.btnDelFace.Click += new System.EventHandler(this.btnDelFace_Click);
            // 
            // btnDelLog
            // 
            this.btnDelLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelLog.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelLog.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelLog.Location = new System.Drawing.Point(33, 285);
            this.btnDelLog.Name = "btnDelLog";
            this.btnDelLog.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelLog.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelLog.Size = new System.Drawing.Size(345, 33);
            this.btnDelLog.TabIndex = 3;
            this.btnDelLog.Text = "Delete from log";
            this.btnDelLog.Click += new System.EventHandler(this.btnDelLog_Click);
            // 
            // btnDelTotal
            // 
            this.btnDelTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnDelTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnDelTotal.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTotal.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTotal.Location = new System.Drawing.Point(33, 324);
            this.btnDelTotal.Name = "btnDelTotal";
            this.btnDelTotal.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnDelTotal.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDelTotal.Size = new System.Drawing.Size(345, 33);
            this.btnDelTotal.TabIndex = 3;
            this.btnDelTotal.Text = "Delete from all";
            this.btnDelTotal.Click += new System.EventHandler(this.btnDelTotal_Click);
            // 
            // grbServerInfo
            // 
            this.grbServerInfo.BackgroundColor = System.Drawing.Color.White;
            this.grbServerInfo.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbServerInfo.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbServerInfo.BorderColor = System.Drawing.Color.Silver;
            this.grbServerInfo.BorderThickness = 1F;
            this.grbServerInfo.Controls.Add(this.btnDelTerminal);
            this.grbServerInfo.Controls.Add(this.btnDelFace);
            this.grbServerInfo.Controls.Add(this.btnDelPicture);
            this.grbServerInfo.Controls.Add(this.btnDelCard);
            this.grbServerInfo.Controls.Add(this.btnDelLog);
            this.grbServerInfo.Controls.Add(this.btnDelFP);
            this.grbServerInfo.Controls.Add(this.btnDelTotal);
            this.grbServerInfo.Controls.Add(this.btnDelUser);
            this.grbServerInfo.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbServerInfo.Enabled = false;
            this.grbServerInfo.GroupImage = null;
            this.grbServerInfo.GroupTitle = "Delete DB";
            this.grbServerInfo.Location = new System.Drawing.Point(12, 87);
            this.grbServerInfo.Name = "grbServerInfo";
            this.grbServerInfo.Padding = new System.Windows.Forms.Padding(20);
            this.grbServerInfo.PaintGroupBox = false;
            this.grbServerInfo.RoundCorners = 5;
            this.grbServerInfo.ShadowColor = System.Drawing.Color.Silver;
            this.grbServerInfo.ShadowControl = true;
            this.grbServerInfo.ShadowThickness = 3;
            this.grbServerInfo.Size = new System.Drawing.Size(576, 392);
            this.grbServerInfo.TabIndex = 4;
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(81, 42);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(158, 21);
            this.txtPwd.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "Password";
            // 
            // btnOk
            // 
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOk.Location = new System.Drawing.Point(245, 41);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 7;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // SetDatabaseFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(601, 492);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.grbServerInfo);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetDatabaseFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Database";
            this.Controls.SetChildIndex(this.grbServerInfo, 0);
            this.Controls.SetChildIndex(this.txtPwd, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.grbServerInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AeroButton btnDelPicture;
        private AeroButton btnDelTerminal;
        private AeroButton btnDelUser;
        private AeroButton btnDelFP;
        private AeroButton btnDelCard;
        private AeroButton btnDelFace;
        private AeroButton btnDelLog;
        private AeroButton btnDelTotal;
        private controls.GradationGroupBox grbServerInfo;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOk;
    }
}
