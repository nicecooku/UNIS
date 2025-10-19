namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Partition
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
            this.cbbPartition = new unis.controls.CustomComboBox();
            this.lblPartition = new System.Windows.Forms.Label();
            this.btnApply = new unis.controls.ColorButton();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAccount = new System.Windows.Forms.Label();
            this.lblEntryDelay1 = new System.Windows.Forms.Label();
            this.lblEntryDelay2 = new System.Windows.Forms.Label();
            this.grbAccessLevel = new unis.controls.GradationGroupBox();
            this.chkUnlockOnDisarm = new unis.controls.CheckBoxEx();
            this.chkChime = new unis.controls.CheckBoxEx();
            this.chkEnable = new unis.controls.CheckBoxEx();
            this.txtAlarmCount = new unis.controls.TextBoxEx();
            this.txtSirenTime = new unis.controls.TextBoxEx();
            this.txtExitDelay2 = new unis.controls.TextBoxEx();
            this.txtExitDelay1 = new unis.controls.TextBoxEx();
            this.txtEntryDelay2 = new unis.controls.TextBoxEx();
            this.txtEntryDelay1 = new unis.controls.TextBoxEx();
            this.txtAccount = new unis.controls.TextBoxEx();
            this.lblAlarmCount = new System.Windows.Forms.Label();
            this.txtName = new unis.controls.TextBoxEx();
            this.lblSirenTime = new System.Windows.Forms.Label();
            this.lblExitDelay2 = new System.Windows.Forms.Label();
            this.lblExitDelay1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grbAccessLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbPartition
            // 
            this.cbbPartition.BackColor = System.Drawing.Color.White;
            this.cbbPartition.CheckText = "";
            this.cbbPartition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPartition.Location = new System.Drawing.Point(145, 10);
            this.cbbPartition.Name = "cbbPartition";
            this.cbbPartition.SelectedIndex = -1;
            this.cbbPartition.Size = new System.Drawing.Size(117, 21);
            this.cbbPartition.TabIndex = 5;
            this.cbbPartition.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbPartition.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbPartition_SelectedIndexChanged);
            // 
            // lblPartition
            // 
            this.lblPartition.AutoSize = true;
            this.lblPartition.Location = new System.Drawing.Point(5, 10);
            this.lblPartition.Name = "lblPartition";
            this.lblPartition.Size = new System.Drawing.Size(47, 12);
            this.lblPartition.TabIndex = 14;
            this.lblPartition.Text = "#파티션";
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
            this.btnApply.Location = new System.Drawing.Point(283, 8);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(67, 27);
            this.btnApply.TabIndex = 34;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(26, 38);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "#이름";
            // 
            // lblAccount
            // 
            this.lblAccount.AutoSize = true;
            this.lblAccount.Location = new System.Drawing.Point(26, 61);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(35, 12);
            this.lblAccount.TabIndex = 1;
            this.lblAccount.Text = "#계정";
            // 
            // lblEntryDelay1
            // 
            this.lblEntryDelay1.AutoSize = true;
            this.lblEntryDelay1.Location = new System.Drawing.Point(28, 88);
            this.lblEntryDelay1.Name = "lblEntryDelay1";
            this.lblEntryDelay1.Size = new System.Drawing.Size(97, 12);
            this.lblEntryDelay1.TabIndex = 14;
            this.lblEntryDelay1.Text = "#입실 지연시간 1";
            // 
            // lblEntryDelay2
            // 
            this.lblEntryDelay2.AutoSize = true;
            this.lblEntryDelay2.Location = new System.Drawing.Point(28, 116);
            this.lblEntryDelay2.Name = "lblEntryDelay2";
            this.lblEntryDelay2.Size = new System.Drawing.Size(97, 12);
            this.lblEntryDelay2.TabIndex = 14;
            this.lblEntryDelay2.Text = "#입실 지연시간 2";
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.chkUnlockOnDisarm);
            this.grbAccessLevel.Controls.Add(this.chkChime);
            this.grbAccessLevel.Controls.Add(this.chkEnable);
            this.grbAccessLevel.Controls.Add(this.txtAlarmCount);
            this.grbAccessLevel.Controls.Add(this.txtSirenTime);
            this.grbAccessLevel.Controls.Add(this.txtExitDelay2);
            this.grbAccessLevel.Controls.Add(this.txtExitDelay1);
            this.grbAccessLevel.Controls.Add(this.txtEntryDelay2);
            this.grbAccessLevel.Controls.Add(this.txtEntryDelay1);
            this.grbAccessLevel.Controls.Add(this.txtAccount);
            this.grbAccessLevel.Controls.Add(this.lblAlarmCount);
            this.grbAccessLevel.Controls.Add(this.txtName);
            this.grbAccessLevel.Controls.Add(this.lblSirenTime);
            this.grbAccessLevel.Controls.Add(this.lblExitDelay2);
            this.grbAccessLevel.Controls.Add(this.lblExitDelay1);
            this.grbAccessLevel.Controls.Add(this.lblEntryDelay2);
            this.grbAccessLevel.Controls.Add(this.lblEntryDelay1);
            this.grbAccessLevel.Controls.Add(this.lblAccount);
            this.grbAccessLevel.Controls.Add(this.label5);
            this.grbAccessLevel.Controls.Add(this.label4);
            this.grbAccessLevel.Controls.Add(this.label3);
            this.grbAccessLevel.Controls.Add(this.label2);
            this.grbAccessLevel.Controls.Add(this.label1);
            this.grbAccessLevel.Controls.Add(this.lblName);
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
            this.grbAccessLevel.TabIndex = 10;
            // 
            // chkUnlockOnDisarm
            // 
            this.chkUnlockOnDisarm.BackColor = System.Drawing.Color.Transparent;
            this.chkUnlockOnDisarm.Checked = false;
            this.chkUnlockOnDisarm.CheckedImg = null;
            this.chkUnlockOnDisarm.CheckText = "#해제시 문열림";
            this.chkUnlockOnDisarm.Location = new System.Drawing.Point(278, 263);
            this.chkUnlockOnDisarm.Name = "chkUnlockOnDisarm";
            this.chkUnlockOnDisarm.NotCheckedImg = null;
            this.chkUnlockOnDisarm.Size = new System.Drawing.Size(160, 16);
            this.chkUnlockOnDisarm.TabIndex = 16;
            // 
            // chkChime
            // 
            this.chkChime.BackColor = System.Drawing.Color.Transparent;
            this.chkChime.Checked = false;
            this.chkChime.CheckedImg = null;
            this.chkChime.CheckText = "#벨소리";
            this.chkChime.Location = new System.Drawing.Point(140, 263);
            this.chkChime.Name = "chkChime";
            this.chkChime.NotCheckedImg = null;
            this.chkChime.Size = new System.Drawing.Size(116, 16);
            this.chkChime.TabIndex = 16;
            // 
            // chkEnable
            // 
            this.chkEnable.BackColor = System.Drawing.Color.Transparent;
            this.chkEnable.Checked = false;
            this.chkEnable.CheckedImg = null;
            this.chkEnable.CheckText = "#사용";
            this.chkEnable.Location = new System.Drawing.Point(30, 263);
            this.chkEnable.Name = "chkEnable";
            this.chkEnable.NotCheckedImg = null;
            this.chkEnable.Size = new System.Drawing.Size(104, 16);
            this.chkEnable.TabIndex = 16;
            // 
            // txtAlarmCount
            // 
            this.txtAlarmCount.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtAlarmCount.ExceptChar = null;
            this.txtAlarmCount.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtAlarmCount.Location = new System.Drawing.Point(155, 224);
            this.txtAlarmCount.Name = "txtAlarmCount";
            this.txtAlarmCount.Size = new System.Drawing.Size(190, 21);
            this.txtAlarmCount.TabIndex = 15;
            this.txtAlarmCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAlarmCount.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtAlarmCount.WaterMarkContensText = "";
            // 
            // txtSirenTime
            // 
            this.txtSirenTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtSirenTime.ExceptChar = null;
            this.txtSirenTime.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtSirenTime.Location = new System.Drawing.Point(155, 197);
            this.txtSirenTime.Name = "txtSirenTime";
            this.txtSirenTime.Size = new System.Drawing.Size(190, 21);
            this.txtSirenTime.TabIndex = 15;
            this.txtSirenTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSirenTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSirenTime.WaterMarkContensText = "";
            // 
            // txtExitDelay2
            // 
            this.txtExitDelay2.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtExitDelay2.ExceptChar = null;
            this.txtExitDelay2.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtExitDelay2.Location = new System.Drawing.Point(155, 170);
            this.txtExitDelay2.Name = "txtExitDelay2";
            this.txtExitDelay2.Size = new System.Drawing.Size(190, 21);
            this.txtExitDelay2.TabIndex = 15;
            this.txtExitDelay2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtExitDelay2.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtExitDelay2.WaterMarkContensText = "";
            // 
            // txtExitDelay1
            // 
            this.txtExitDelay1.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtExitDelay1.ExceptChar = null;
            this.txtExitDelay1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtExitDelay1.Location = new System.Drawing.Point(155, 143);
            this.txtExitDelay1.Name = "txtExitDelay1";
            this.txtExitDelay1.Size = new System.Drawing.Size(190, 21);
            this.txtExitDelay1.TabIndex = 15;
            this.txtExitDelay1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtExitDelay1.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtExitDelay1.WaterMarkContensText = "";
            // 
            // txtEntryDelay2
            // 
            this.txtEntryDelay2.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtEntryDelay2.ExceptChar = null;
            this.txtEntryDelay2.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtEntryDelay2.Location = new System.Drawing.Point(155, 116);
            this.txtEntryDelay2.Name = "txtEntryDelay2";
            this.txtEntryDelay2.Size = new System.Drawing.Size(190, 21);
            this.txtEntryDelay2.TabIndex = 15;
            this.txtEntryDelay2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEntryDelay2.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtEntryDelay2.WaterMarkContensText = "";
            // 
            // txtEntryDelay1
            // 
            this.txtEntryDelay1.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtEntryDelay1.ExceptChar = null;
            this.txtEntryDelay1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtEntryDelay1.Location = new System.Drawing.Point(155, 89);
            this.txtEntryDelay1.Name = "txtEntryDelay1";
            this.txtEntryDelay1.Size = new System.Drawing.Size(190, 21);
            this.txtEntryDelay1.TabIndex = 15;
            this.txtEntryDelay1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEntryDelay1.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtEntryDelay1.WaterMarkContensText = "";
            // 
            // txtAccount
            // 
            this.txtAccount.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtAccount.ExceptChar = null;
            this.txtAccount.Location = new System.Drawing.Point(155, 62);
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.Size = new System.Drawing.Size(190, 21);
            this.txtAccount.TabIndex = 15;
            this.txtAccount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccount.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtAccount.WaterMarkContensText = "";
            // 
            // lblAlarmCount
            // 
            this.lblAlarmCount.AutoSize = true;
            this.lblAlarmCount.Location = new System.Drawing.Point(28, 227);
            this.lblAlarmCount.Name = "lblAlarmCount";
            this.lblAlarmCount.Size = new System.Drawing.Size(63, 12);
            this.lblAlarmCount.TabIndex = 14;
            this.lblAlarmCount.Text = "#알람 횟수";
            // 
            // txtName
            // 
            this.txtName.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtName.ExceptChar = null;
            this.txtName.Location = new System.Drawing.Point(155, 35);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(190, 21);
            this.txtName.TabIndex = 15;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtName.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtName.WaterMarkContensText = "";
            // 
            // lblSirenTime
            // 
            this.lblSirenTime.AutoSize = true;
            this.lblSirenTime.Location = new System.Drawing.Point(28, 200);
            this.lblSirenTime.Name = "lblSirenTime";
            this.lblSirenTime.Size = new System.Drawing.Size(63, 12);
            this.lblSirenTime.TabIndex = 14;
            this.lblSirenTime.Text = "#알람 시간";
            // 
            // lblExitDelay2
            // 
            this.lblExitDelay2.AutoSize = true;
            this.lblExitDelay2.Location = new System.Drawing.Point(28, 173);
            this.lblExitDelay2.Name = "lblExitDelay2";
            this.lblExitDelay2.Size = new System.Drawing.Size(97, 12);
            this.lblExitDelay2.TabIndex = 14;
            this.lblExitDelay2.Text = "#퇴실 지연시간 2";
            // 
            // lblExitDelay1
            // 
            this.lblExitDelay1.AutoSize = true;
            this.lblExitDelay1.Location = new System.Drawing.Point(28, 146);
            this.lblExitDelay1.Name = "lblExitDelay1";
            this.lblExitDelay1.Size = new System.Drawing.Size(97, 12);
            this.lblExitDelay1.TabIndex = 14;
            this.lblExitDelay1.Text = "#퇴실 지연시간 1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(351, 203);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 12);
            this.label5.TabIndex = 1;
            this.label5.Tag = "";
            this.label5.Text = "(0~255)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(351, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 12);
            this.label4.TabIndex = 1;
            this.label4.Tag = "";
            this.label4.Text = "(0~255)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(351, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 12);
            this.label3.TabIndex = 1;
            this.label3.Tag = "";
            this.label3.Text = "(0~255)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(351, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 12);
            this.label2.TabIndex = 1;
            this.label2.Tag = "";
            this.label2.Text = "(0~255)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(351, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 12);
            this.label1.TabIndex = 1;
            this.label1.Tag = "";
            this.label1.Text = "(0~255)";
            // 
            // ucTerminalMCPOption_Partition
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblPartition);
            this.Controls.Add(this.grbAccessLevel);
            this.Controls.Add(this.cbbPartition);
            this.Name = "ucTerminalMCPOption_Partition";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public controls.CustomComboBox cbbPartition;
        private System.Windows.Forms.Label lblPartition;
        private controls.ColorButton btnApply;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.Label lblEntryDelay1;
        private System.Windows.Forms.Label lblEntryDelay2;
        private controls.GradationGroupBox grbAccessLevel;
        private controls.CheckBoxEx chkUnlockOnDisarm;
        private controls.CheckBoxEx chkChime;
        private controls.CheckBoxEx chkEnable;
        private controls.TextBoxEx txtAlarmCount;
        private controls.TextBoxEx txtSirenTime;
        private controls.TextBoxEx txtExitDelay2;
        private controls.TextBoxEx txtExitDelay1;
        private controls.TextBoxEx txtEntryDelay2;
        private controls.TextBoxEx txtEntryDelay1;
        private controls.TextBoxEx txtAccount;
        private System.Windows.Forms.Label lblAlarmCount;
        private controls.TextBoxEx txtName;
        private System.Windows.Forms.Label lblSirenTime;
        private System.Windows.Forms.Label lblExitDelay2;
        private System.Windows.Forms.Label lblExitDelay1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;

    }
}
