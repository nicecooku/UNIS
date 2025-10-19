namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_System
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
            this.chkForceArm = new unis.controls.CheckBoxEx();
            this.chkEndOfLineReg = new unis.controls.CheckBoxEx();
            this.chkTimeSync = new unis.controls.CheckBoxEx();
            this.chkInsideOpen = new unis.controls.CheckBoxEx();
            this.chkServerPassback = new unis.controls.CheckBoxEx();
            this.lblTerminalID = new System.Windows.Forms.Label();
            this.lblAuthMode = new System.Windows.Forms.Label();
            this.txtTerminalID = new unis.controls.TextBoxEx();
            this.cbbAuthMode = new unis.controls.CustomComboBox();
            this.lblLineTestTime = new System.Windows.Forms.Label();
            this.txtLineTestTime = new unis.controls.TextBoxEx();
            this.label1 = new System.Windows.Forms.Label();
            this.chkDoorInterlocking = new unis.controls.CheckBoxEx();
            this.SuspendLayout();
            // 
            // chkForceArm
            // 
            this.chkForceArm.BackColor = System.Drawing.Color.Transparent;
            this.chkForceArm.Checked = false;
            this.chkForceArm.CheckedImg = null;
            this.chkForceArm.CheckText = "#강제 세트 설정";
            this.chkForceArm.Location = new System.Drawing.Point(31, 30);
            this.chkForceArm.Name = "chkForceArm";
            this.chkForceArm.NotCheckedImg = null;
            this.chkForceArm.Size = new System.Drawing.Size(313, 16);
            this.chkForceArm.TabIndex = 0;
            // 
            // chkEndOfLineReg
            // 
            this.chkEndOfLineReg.BackColor = System.Drawing.Color.Transparent;
            this.chkEndOfLineReg.Checked = false;
            this.chkEndOfLineReg.CheckedImg = null;
            this.chkEndOfLineReg.CheckText = "#중단저항";
            this.chkEndOfLineReg.Location = new System.Drawing.Point(31, 52);
            this.chkEndOfLineReg.Name = "chkEndOfLineReg";
            this.chkEndOfLineReg.NotCheckedImg = null;
            this.chkEndOfLineReg.Size = new System.Drawing.Size(313, 16);
            this.chkEndOfLineReg.TabIndex = 0;
            // 
            // chkTimeSync
            // 
            this.chkTimeSync.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeSync.Checked = false;
            this.chkTimeSync.CheckedImg = null;
            this.chkTimeSync.CheckText = "#시간 동기화";
            this.chkTimeSync.Location = new System.Drawing.Point(31, 74);
            this.chkTimeSync.Name = "chkTimeSync";
            this.chkTimeSync.NotCheckedImg = null;
            this.chkTimeSync.Size = new System.Drawing.Size(313, 16);
            this.chkTimeSync.TabIndex = 0;
            // 
            // chkInsideOpen
            // 
            this.chkInsideOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkInsideOpen.Checked = false;
            this.chkInsideOpen.CheckedImg = null;
            this.chkInsideOpen.CheckText = "#인사이드 오픈";
            this.chkInsideOpen.Location = new System.Drawing.Point(31, 96);
            this.chkInsideOpen.Name = "chkInsideOpen";
            this.chkInsideOpen.NotCheckedImg = null;
            this.chkInsideOpen.Size = new System.Drawing.Size(313, 16);
            this.chkInsideOpen.TabIndex = 0;
            // 
            // chkServerPassback
            // 
            this.chkServerPassback.BackColor = System.Drawing.Color.Transparent;
            this.chkServerPassback.Checked = false;
            this.chkServerPassback.CheckedImg = null;
            this.chkServerPassback.CheckText = "#서버 패스백 사용";
            this.chkServerPassback.Location = new System.Drawing.Point(31, 118);
            this.chkServerPassback.Name = "chkServerPassback";
            this.chkServerPassback.NotCheckedImg = null;
            this.chkServerPassback.Size = new System.Drawing.Size(313, 16);
            this.chkServerPassback.TabIndex = 0;
            // 
            // lblTerminalID
            // 
            this.lblTerminalID.AutoSize = true;
            this.lblTerminalID.Location = new System.Drawing.Point(31, 173);
            this.lblTerminalID.Name = "lblTerminalID";
            this.lblTerminalID.Size = new System.Drawing.Size(87, 12);
            this.lblTerminalID.TabIndex = 1;
            this.lblTerminalID.Text = "#단말기 아이디";
            // 
            // lblAuthMode
            // 
            this.lblAuthMode.AutoSize = true;
            this.lblAuthMode.Location = new System.Drawing.Point(31, 201);
            this.lblAuthMode.Name = "lblAuthMode";
            this.lblAuthMode.Size = new System.Drawing.Size(63, 12);
            this.lblAuthMode.TabIndex = 1;
            this.lblAuthMode.Text = "#인증 모드";
            // 
            // txtTerminalID
            // 
            this.txtTerminalID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtTerminalID.ExceptChar = null;
            this.txtTerminalID.Location = new System.Drawing.Point(154, 169);
            this.txtTerminalID.Name = "txtTerminalID";
            this.txtTerminalID.Size = new System.Drawing.Size(100, 21);
            this.txtTerminalID.TabIndex = 2;
            this.txtTerminalID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtTerminalID.WaterMarkContensText = "";
            // 
            // cbbAuthMode
            // 
            this.cbbAuthMode.BackColor = System.Drawing.Color.White;
            this.cbbAuthMode.CheckText = "";
            this.cbbAuthMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAuthMode.Location = new System.Drawing.Point(154, 196);
            this.cbbAuthMode.Name = "cbbAuthMode";
            this.cbbAuthMode.SelectedIndex = -1;
            this.cbbAuthMode.Size = new System.Drawing.Size(190, 21);
            this.cbbAuthMode.TabIndex = 18;
            this.cbbAuthMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblLineTestTime
            // 
            this.lblLineTestTime.AutoSize = true;
            this.lblLineTestTime.Location = new System.Drawing.Point(31, 277);
            this.lblLineTestTime.Name = "lblLineTestTime";
            this.lblLineTestTime.Size = new System.Drawing.Size(87, 12);
            this.lblLineTestTime.TabIndex = 1;
            this.lblLineTestTime.Text = "#단말기 아이디";
            this.lblLineTestTime.Visible = false;
            // 
            // txtLineTestTime
            // 
            this.txtLineTestTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtLineTestTime.ExceptChar = null;
            this.txtLineTestTime.Location = new System.Drawing.Point(154, 274);
            this.txtLineTestTime.Name = "txtLineTestTime";
            this.txtLineTestTime.Size = new System.Drawing.Size(100, 21);
            this.txtLineTestTime.TabIndex = 2;
            this.txtLineTestTime.Visible = false;
            this.txtLineTestTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtLineTestTime.WaterMarkContensText = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(304, 277);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "(0~23 hours)";
            this.label1.Visible = false;
            // 
            // chkDoorInterlocking
            // 
            this.chkDoorInterlocking.BackColor = System.Drawing.Color.Transparent;
            this.chkDoorInterlocking.Checked = false;
            this.chkDoorInterlocking.CheckedImg = null;
            this.chkDoorInterlocking.CheckText = "Door Interlocking";
            this.chkDoorInterlocking.Location = new System.Drawing.Point(31, 139);
            this.chkDoorInterlocking.Name = "chkDoorInterlocking";
            this.chkDoorInterlocking.NotCheckedImg = null;
            this.chkDoorInterlocking.Size = new System.Drawing.Size(313, 16);
            this.chkDoorInterlocking.TabIndex = 0;
            // 
            // ucTerminalMCPOption_System
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.cbbAuthMode);
            this.Controls.Add(this.txtLineTestTime);
            this.Controls.Add(this.txtTerminalID);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLineTestTime);
            this.Controls.Add(this.lblAuthMode);
            this.Controls.Add(this.lblTerminalID);
            this.Controls.Add(this.chkDoorInterlocking);
            this.Controls.Add(this.chkServerPassback);
            this.Controls.Add(this.chkInsideOpen);
            this.Controls.Add(this.chkTimeSync);
            this.Controls.Add(this.chkEndOfLineReg);
            this.Controls.Add(this.chkForceArm);
            this.Name = "ucTerminalMCPOption_System";
            this.Size = new System.Drawing.Size(800, 400);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.CheckBoxEx chkForceArm;
        private controls.CheckBoxEx chkEndOfLineReg;
        private controls.CheckBoxEx chkTimeSync;
        private controls.CheckBoxEx chkInsideOpen;
        private controls.CheckBoxEx chkServerPassback;
        private System.Windows.Forms.Label lblTerminalID;
        private System.Windows.Forms.Label lblAuthMode;
        private controls.TextBoxEx txtTerminalID;
        public controls.CustomComboBox cbbAuthMode;
        private System.Windows.Forms.Label lblLineTestTime;
        private controls.TextBoxEx txtLineTestTime;
        private System.Windows.Forms.Label label1;
        private controls.CheckBoxEx chkDoorInterlocking;


    }
}
