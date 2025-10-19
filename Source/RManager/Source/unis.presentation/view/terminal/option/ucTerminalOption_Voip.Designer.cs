namespace unis.presentation.view.terminal
{
    partial class ucTerminalOption_Voip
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
            this.grbSetDepartment = new unis.controls.GradationGroupBox();
            this.lblPostTree = new System.Windows.Forms.Label();
            this.lblPostList = new System.Windows.Forms.Label();
            this.trvPost2 = new System.Windows.Forms.TreeView();
            this.trvPost1 = new System.Windows.Forms.TreeView();
            this.grbSetServer = new unis.controls.GradationGroupBox();
            this.grbProxy2 = new System.Windows.Forms.GroupBox();
            this.btnAdd2 = new unis.controls.ColorButton();
            this.lblPwd2 = new System.Windows.Forms.Label();
            this.lblUserName2 = new System.Windows.Forms.Label();
            this.lblIp2 = new System.Windows.Forms.Label();
            this.txtPwd2 = new System.Windows.Forms.TextBox();
            this.txtUserName2 = new System.Windows.Forms.TextBox();
            this.cbbIp2 = new System.Windows.Forms.ComboBox();
            this.grbProxy1 = new System.Windows.Forms.GroupBox();
            this.btnAdd1 = new unis.controls.ColorButton();
            this.lblPwd1 = new System.Windows.Forms.Label();
            this.lblUserName1 = new System.Windows.Forms.Label();
            this.lblIp1 = new System.Windows.Forms.Label();
            this.txtPwd1 = new System.Windows.Forms.TextBox();
            this.txtIP1 = new System.Windows.Forms.TextBox();
            this.txtUserName1 = new System.Windows.Forms.TextBox();
            this.cbbIp1 = new System.Windows.Forms.ComboBox();
            this.grbSetDepartment.SuspendLayout();
            this.grbSetServer.SuspendLayout();
            this.grbProxy2.SuspendLayout();
            this.grbProxy1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbSetDepartment
            // 
            this.grbSetDepartment.BackgroundColor = System.Drawing.Color.White;
            this.grbSetDepartment.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetDepartment.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetDepartment.BorderColor = System.Drawing.Color.Silver;
            this.grbSetDepartment.BorderThickness = 1F;
            this.grbSetDepartment.Controls.Add(this.lblPostTree);
            this.grbSetDepartment.Controls.Add(this.lblPostList);
            this.grbSetDepartment.Controls.Add(this.trvPost2);
            this.grbSetDepartment.Controls.Add(this.trvPost1);
            this.grbSetDepartment.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetDepartment.GroupImage = null;
            this.grbSetDepartment.GroupTitle = "#조직도 설정";
            this.grbSetDepartment.Location = new System.Drawing.Point(409, 13);
            this.grbSetDepartment.Name = "grbSetDepartment";
            this.grbSetDepartment.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetDepartment.PaintGroupBox = false;
            this.grbSetDepartment.RoundCorners = 5;
            this.grbSetDepartment.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetDepartment.ShadowControl = true;
            this.grbSetDepartment.ShadowThickness = 3;
            this.grbSetDepartment.Size = new System.Drawing.Size(388, 370);
            this.grbSetDepartment.TabIndex = 13;
            // 
            // lblPostTree
            // 
            this.lblPostTree.AutoSize = true;
            this.lblPostTree.Location = new System.Drawing.Point(199, 37);
            this.lblPostTree.Name = "lblPostTree";
            this.lblPostTree.Size = new System.Drawing.Size(47, 12);
            this.lblPostTree.TabIndex = 13;
            this.lblPostTree.Text = "#조직도";
            // 
            // lblPostList
            // 
            this.lblPostList.AutoSize = true;
            this.lblPostList.Location = new System.Drawing.Point(9, 37);
            this.lblPostList.Name = "lblPostList";
            this.lblPostList.Size = new System.Drawing.Size(63, 12);
            this.lblPostList.TabIndex = 13;
            this.lblPostList.Text = "#부서 목록";
            // 
            // trvPost2
            // 
            this.trvPost2.Location = new System.Drawing.Point(201, 54);
            this.trvPost2.Name = "trvPost2";
            this.trvPost2.Size = new System.Drawing.Size(177, 300);
            this.trvPost2.TabIndex = 12;
            // 
            // trvPost1
            // 
            this.trvPost1.Location = new System.Drawing.Point(9, 55);
            this.trvPost1.Name = "trvPost1";
            this.trvPost1.ShowLines = false;
            this.trvPost1.ShowPlusMinus = false;
            this.trvPost1.ShowRootLines = false;
            this.trvPost1.Size = new System.Drawing.Size(177, 300);
            this.trvPost1.TabIndex = 12;
            // 
            // grbSetServer
            // 
            this.grbSetServer.BackgroundColor = System.Drawing.Color.White;
            this.grbSetServer.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetServer.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetServer.BorderColor = System.Drawing.Color.Silver;
            this.grbSetServer.BorderThickness = 1F;
            this.grbSetServer.Controls.Add(this.grbProxy2);
            this.grbSetServer.Controls.Add(this.grbProxy1);
            this.grbSetServer.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetServer.GroupImage = null;
            this.grbSetServer.GroupTitle = "#서버 설정 정보";
            this.grbSetServer.Location = new System.Drawing.Point(10, 10);
            this.grbSetServer.Name = "grbSetServer";
            this.grbSetServer.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetServer.PaintGroupBox = false;
            this.grbSetServer.RoundCorners = 5;
            this.grbSetServer.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetServer.ShadowControl = true;
            this.grbSetServer.ShadowThickness = 3;
            this.grbSetServer.Size = new System.Drawing.Size(325, 165);
            this.grbSetServer.TabIndex = 11;
            // 
            // grbProxy2
            // 
            this.grbProxy2.Controls.Add(this.btnAdd2);
            this.grbProxy2.Controls.Add(this.lblPwd2);
            this.grbProxy2.Controls.Add(this.lblUserName2);
            this.grbProxy2.Controls.Add(this.lblIp2);
            this.grbProxy2.Controls.Add(this.txtPwd2);
            this.grbProxy2.Controls.Add(this.txtUserName2);
            this.grbProxy2.Controls.Add(this.cbbIp2);
            this.grbProxy2.Location = new System.Drawing.Point(12, 158);
            this.grbProxy2.Name = "grbProxy2";
            this.grbProxy2.Size = new System.Drawing.Size(362, 118);
            this.grbProxy2.TabIndex = 0;
            this.grbProxy2.TabStop = false;
            this.grbProxy2.Text = "#계정 2";
            // 
            // btnAdd2
            // 
            this.btnAdd2.AccessibleDescription = "";
            this.btnAdd2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd2.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd2.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnAdd2.ButtonText = "#등록";
            this.btnAdd2.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd2.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAdd2.Location = new System.Drawing.Point(287, 25);
            this.btnAdd2.Name = "btnAdd2";
            this.btnAdd2.Size = new System.Drawing.Size(67, 27);
            this.btnAdd2.TabIndex = 35;
            // 
            // lblPwd2
            // 
            this.lblPwd2.AutoSize = true;
            this.lblPwd2.Location = new System.Drawing.Point(11, 76);
            this.lblPwd2.Name = "lblPwd2";
            this.lblPwd2.Size = new System.Drawing.Size(59, 12);
            this.lblPwd2.TabIndex = 3;
            this.lblPwd2.Text = "#패스워드";
            // 
            // lblUserName2
            // 
            this.lblUserName2.AutoSize = true;
            this.lblUserName2.Location = new System.Drawing.Point(11, 49);
            this.lblUserName2.Name = "lblUserName2";
            this.lblUserName2.Size = new System.Drawing.Size(47, 12);
            this.lblUserName2.TabIndex = 3;
            this.lblUserName2.Text = "#아이디";
            // 
            // lblIp2
            // 
            this.lblIp2.AutoSize = true;
            this.lblIp2.Location = new System.Drawing.Point(11, 25);
            this.lblIp2.Name = "lblIp2";
            this.lblIp2.Size = new System.Drawing.Size(63, 12);
            this.lblIp2.TabIndex = 3;
            this.lblIp2.Text = "#서버 주소";
            // 
            // txtPwd2
            // 
            this.txtPwd2.Location = new System.Drawing.Point(98, 73);
            this.txtPwd2.Name = "txtPwd2";
            this.txtPwd2.Size = new System.Drawing.Size(179, 21);
            this.txtPwd2.TabIndex = 1;
            // 
            // txtUserName2
            // 
            this.txtUserName2.Location = new System.Drawing.Point(98, 46);
            this.txtUserName2.Name = "txtUserName2";
            this.txtUserName2.Size = new System.Drawing.Size(179, 21);
            this.txtUserName2.TabIndex = 1;
            // 
            // cbbIp2
            // 
            this.cbbIp2.FormattingEnabled = true;
            this.cbbIp2.Location = new System.Drawing.Point(98, 20);
            this.cbbIp2.Name = "cbbIp2";
            this.cbbIp2.Size = new System.Drawing.Size(179, 20);
            this.cbbIp2.TabIndex = 0;
            // 
            // grbProxy1
            // 
            this.grbProxy1.Controls.Add(this.btnAdd1);
            this.grbProxy1.Controls.Add(this.lblPwd1);
            this.grbProxy1.Controls.Add(this.lblUserName1);
            this.grbProxy1.Controls.Add(this.lblIp1);
            this.grbProxy1.Controls.Add(this.txtPwd1);
            this.grbProxy1.Controls.Add(this.txtIP1);
            this.grbProxy1.Controls.Add(this.txtUserName1);
            this.grbProxy1.Controls.Add(this.cbbIp1);
            this.grbProxy1.Location = new System.Drawing.Point(12, 34);
            this.grbProxy1.Name = "grbProxy1";
            this.grbProxy1.Size = new System.Drawing.Size(296, 111);
            this.grbProxy1.TabIndex = 0;
            this.grbProxy1.TabStop = false;
            this.grbProxy1.Text = "#계정 1";
            // 
            // btnAdd1
            // 
            this.btnAdd1.AccessibleDescription = "";
            this.btnAdd1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd1.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd1.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnAdd1.ButtonText = "#등록";
            this.btnAdd1.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd1.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAdd1.Location = new System.Drawing.Point(213, -28);
            this.btnAdd1.Name = "btnAdd1";
            this.btnAdd1.Size = new System.Drawing.Size(67, 27);
            this.btnAdd1.TabIndex = 34;
            // 
            // lblPwd1
            // 
            this.lblPwd1.AutoSize = true;
            this.lblPwd1.Location = new System.Drawing.Point(11, 76);
            this.lblPwd1.Name = "lblPwd1";
            this.lblPwd1.Size = new System.Drawing.Size(59, 12);
            this.lblPwd1.TabIndex = 3;
            this.lblPwd1.Text = "#패스워드";
            // 
            // lblUserName1
            // 
            this.lblUserName1.AutoSize = true;
            this.lblUserName1.Location = new System.Drawing.Point(11, 49);
            this.lblUserName1.Name = "lblUserName1";
            this.lblUserName1.Size = new System.Drawing.Size(47, 12);
            this.lblUserName1.TabIndex = 3;
            this.lblUserName1.Text = "#아이디";
            // 
            // lblIp1
            // 
            this.lblIp1.AutoSize = true;
            this.lblIp1.Location = new System.Drawing.Point(11, 25);
            this.lblIp1.Name = "lblIp1";
            this.lblIp1.Size = new System.Drawing.Size(63, 12);
            this.lblIp1.TabIndex = 3;
            this.lblIp1.Text = "#서버 주소";
            // 
            // txtPwd1
            // 
            this.txtPwd1.Location = new System.Drawing.Point(98, 73);
            this.txtPwd1.Name = "txtPwd1";
            this.txtPwd1.Size = new System.Drawing.Size(179, 21);
            this.txtPwd1.TabIndex = 1;
            // 
            // txtIP1
            // 
            this.txtIP1.Location = new System.Drawing.Point(98, 20);
            this.txtIP1.Name = "txtIP1";
            this.txtIP1.Size = new System.Drawing.Size(179, 21);
            this.txtIP1.TabIndex = 1;
            // 
            // txtUserName1
            // 
            this.txtUserName1.Location = new System.Drawing.Point(98, 46);
            this.txtUserName1.Name = "txtUserName1";
            this.txtUserName1.Size = new System.Drawing.Size(179, 21);
            this.txtUserName1.TabIndex = 1;
            // 
            // cbbIp1
            // 
            this.cbbIp1.FormattingEnabled = true;
            this.cbbIp1.Location = new System.Drawing.Point(132, -19);
            this.cbbIp1.Name = "cbbIp1";
            this.cbbIp1.Size = new System.Drawing.Size(179, 20);
            this.cbbIp1.TabIndex = 0;
            // 
            // ucTerminalOption_Voip
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.grbSetDepartment);
            this.Controls.Add(this.grbSetServer);
            this.Name = "ucTerminalOption_Voip";
            this.Size = new System.Drawing.Size(800, 400);
            this.Load += new System.EventHandler(this.ucTerminalOption_Voip_Load);
            this.grbSetDepartment.ResumeLayout(false);
            this.grbSetDepartment.PerformLayout();
            this.grbSetServer.ResumeLayout(false);
            this.grbProxy2.ResumeLayout(false);
            this.grbProxy2.PerformLayout();
            this.grbProxy1.ResumeLayout(false);
            this.grbProxy1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.GradationGroupBox grbSetServer;
        private System.Windows.Forms.GroupBox grbProxy1;
        private System.Windows.Forms.GroupBox grbProxy2;
        private System.Windows.Forms.TextBox txtPwd2;
        private System.Windows.Forms.TextBox txtUserName2;
        private System.Windows.Forms.ComboBox cbbIp2;
        private System.Windows.Forms.TextBox txtPwd1;
        private System.Windows.Forms.TextBox txtUserName1;
        private System.Windows.Forms.ComboBox cbbIp1;
        private System.Windows.Forms.TreeView trvPost1;
        private unis.controls.GradationGroupBox grbSetDepartment;
        private System.Windows.Forms.Label lblPostTree;
        private System.Windows.Forms.Label lblPostList;
        private System.Windows.Forms.TreeView trvPost2;
        private System.Windows.Forms.Label lblPwd2;
        private System.Windows.Forms.Label lblUserName2;
        private System.Windows.Forms.Label lblIp2;
        private System.Windows.Forms.Label lblPwd1;
        private System.Windows.Forms.Label lblUserName1;
        private System.Windows.Forms.Label lblIp1;

        private System.Windows.Forms.TextBox txtIP1;

        private controls.ColorButton btnAdd2;
        private controls.ColorButton btnAdd1;

    }
}
