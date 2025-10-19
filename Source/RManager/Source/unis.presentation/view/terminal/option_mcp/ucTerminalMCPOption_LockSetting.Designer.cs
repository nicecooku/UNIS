namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_LockSetting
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
            this.grbAccessLevel = new unis.controls.GradationGroupBox();
            this.cbbMonitor = new unis.controls.CustomComboBox();
            this.chkForcedEnabled = new unis.controls.CheckBoxEx();
            this.txtOpenWarning = new unis.controls.TextBoxEx();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOpenWarning = new System.Windows.Forms.Label();
            this.lblMonitor = new System.Windows.Forms.Label();
            this.btnApply = new unis.controls.ColorButton();
            this.lblLockSetting = new System.Windows.Forms.Label();
            this.cbbDoor = new unis.controls.CustomComboBox();
            this.grbAccessLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.cbbMonitor);
            this.grbAccessLevel.Controls.Add(this.chkForcedEnabled);
            this.grbAccessLevel.Controls.Add(this.txtOpenWarning);
            this.grbAccessLevel.Controls.Add(this.label1);
            this.grbAccessLevel.Controls.Add(this.lblOpenWarning);
            this.grbAccessLevel.Controls.Add(this.lblMonitor);
            this.grbAccessLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbAccessLevel.GroupImage = null;
            this.grbAccessLevel.GroupTitle = "";
            this.grbAccessLevel.Location = new System.Drawing.Point(5, 30);
            this.grbAccessLevel.Name = "grbAccessLevel";
            this.grbAccessLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbAccessLevel.PaintGroupBox = false;
            this.grbAccessLevel.RoundCorners = 1;
            this.grbAccessLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.ShadowControl = false;
            this.grbAccessLevel.ShadowThickness = 3;
            this.grbAccessLevel.Size = new System.Drawing.Size(790, 365);
            this.grbAccessLevel.TabIndex = 37;
            // 
            // cbbMonitor
            // 
            this.cbbMonitor.BackColor = System.Drawing.Color.White;
            this.cbbMonitor.CheckText = "";
            this.cbbMonitor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //this.cbbMonitor.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbbMonitor.Location = new System.Drawing.Point(192, 32);
            this.cbbMonitor.Name = "cbbMonitor";
            this.cbbMonitor.SelectedIndex = -1;
            this.cbbMonitor.Size = new System.Drawing.Size(190, 21);
            this.cbbMonitor.TabIndex = 17;
            this.cbbMonitor.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // chkForcedEnabled
            // 
            this.chkForcedEnabled.BackColor = System.Drawing.Color.Transparent;
            this.chkForcedEnabled.Checked = false;
            this.chkForcedEnabled.CheckedImg = null;
            this.chkForcedEnabled.CheckText = "#사용";
            this.chkForcedEnabled.Location = new System.Drawing.Point(30, 104);
            this.chkForcedEnabled.Name = "chkForcedEnabled";
            this.chkForcedEnabled.NotCheckedImg = null;
            this.chkForcedEnabled.Size = new System.Drawing.Size(57, 16);
            this.chkForcedEnabled.TabIndex = 16;
            // 
            // txtOpenWarning
            // 
            this.txtOpenWarning.Location = new System.Drawing.Point(192, 59);
            this.txtOpenWarning.Name = "txtOpenWarning";
       
            this.txtOpenWarning.Size = new System.Drawing.Size(190, 21);
            this.txtOpenWarning.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(388, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "(0~255)";
            // 
            // lblOpenWarning
            // 
            this.lblOpenWarning.AutoSize = true;
            this.lblOpenWarning.Location = new System.Drawing.Point(26, 58);
            this.lblOpenWarning.Name = "lblOpenWarning";
            this.lblOpenWarning.Size = new System.Drawing.Size(97, 12);
            this.lblOpenWarning.TabIndex = 1;
            this.lblOpenWarning.Text = "#문열림 경고(초)";
            // 
            // lblMonitor
            // 
            this.lblMonitor.AutoSize = true;
            this.lblMonitor.Location = new System.Drawing.Point(26, 35);
            this.lblMonitor.Name = "lblMonitor";
            this.lblMonitor.Size = new System.Drawing.Size(93, 12);
            this.lblMonitor.TabIndex = 1;
            this.lblMonitor.Text = "#존/도어 모니터";
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.Location = new System.Drawing.Point(268, 8);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(67, 27);
            this.btnApply.TabIndex = 38;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblLockSetting
            // 
            this.lblLockSetting.AutoSize = true;
            this.lblLockSetting.Location = new System.Drawing.Point(5, 10);
            this.lblLockSetting.Name = "lblLockSetting";
            this.lblLockSetting.Size = new System.Drawing.Size(35, 12);
            this.lblLockSetting.TabIndex = 37;
            this.lblLockSetting.Text = "#잠금";
            // 
            // cbbDoor
            // 
            this.cbbDoor.BackColor = System.Drawing.Color.White;
            this.cbbDoor.CheckText = "";
            this.cbbDoor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //this.cbbDoor.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbbDoor.Location = new System.Drawing.Point(145, 10);
            this.cbbDoor.Name = "cbbDoor";
            this.cbbDoor.SelectedIndex = -1;
            this.cbbDoor.Size = new System.Drawing.Size(117, 21);
            this.cbbDoor.TabIndex = 35;
            this.cbbDoor.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbDoor.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbDoor_SelectedIndexChanged);
            // 
            // ucTerminalMCPOption_LockSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.grbAccessLevel);
            this.Controls.Add(this.cbbDoor);
            this.Controls.Add(this.lblLockSetting);
            this.Name = "ucTerminalMCPOption_LockSetting";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.GradationGroupBox grbAccessLevel;
        public controls.CustomComboBox cbbMonitor;
        private controls.CheckBoxEx chkForcedEnabled;
        private controls.TextBoxEx txtOpenWarning;
        private System.Windows.Forms.Label lblOpenWarning;
        private System.Windows.Forms.Label lblMonitor;
        private controls.ColorButton btnApply;
        private System.Windows.Forms.Label lblLockSetting;
        public controls.CustomComboBox cbbDoor;
        private System.Windows.Forms.Label label1;


    }
}
