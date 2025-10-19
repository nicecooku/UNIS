namespace unis.presentation.view.setting
{
    partial class ucSetTerminalControl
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
            this.grbSetCrisis = new unis.controls.GradationGroupBox();
            this.chkCrisisAlarm = new unis.controls.CheckBoxEx();
            this.chkCrisisFinish = new unis.controls.CheckBoxEx();
            this.chkCrisisOpen = new unis.controls.CheckBoxEx();
            this.cbbCrisisRange = new System.Windows.Forms.ComboBox();
            this.lblCrisisRange = new System.Windows.Forms.Label();
            this.grbSetPanic = new unis.controls.GradationGroupBox();
            this.chkPanicAlarm = new unis.controls.CheckBoxEx();
            this.chkPanicFinish = new unis.controls.CheckBoxEx();
            this.chkPanicOpen = new unis.controls.CheckBoxEx();
            this.cbbPanicRange = new System.Windows.Forms.ComboBox();
            this.lblPanicRange = new System.Windows.Forms.Label();
            this.grbSetFire = new unis.controls.GradationGroupBox();
            this.chkFireAlarm = new unis.controls.CheckBoxEx();
            this.chkFireFinish = new unis.controls.CheckBoxEx();
            this.chkFireOpen = new unis.controls.CheckBoxEx();
            this.cbbFireRange = new System.Windows.Forms.ComboBox();
            this.lblFireRange = new System.Windows.Forms.Label();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbSetCrisis.SuspendLayout();
            this.grbSetPanic.SuspendLayout();
            this.grbSetFire.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbSetCrisis
            // 
            this.grbSetCrisis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbSetCrisis.BackgroundColor = System.Drawing.Color.White;
            this.grbSetCrisis.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetCrisis.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetCrisis.BorderColor = System.Drawing.Color.Silver;
            this.grbSetCrisis.BorderThickness = 1F;
            this.grbSetCrisis.Controls.Add(this.chkCrisisAlarm);
            this.grbSetCrisis.Controls.Add(this.chkCrisisFinish);
            this.grbSetCrisis.Controls.Add(this.chkCrisisOpen);
            this.grbSetCrisis.Controls.Add(this.cbbCrisisRange);
            this.grbSetCrisis.Controls.Add(this.lblCrisisRange);
            this.grbSetCrisis.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetCrisis.GroupImage = null;
            this.grbSetCrisis.GroupTitle = "# 비상 상황 시 단말기 제어";
            this.grbSetCrisis.Location = new System.Drawing.Point(10, 297);
            this.grbSetCrisis.Name = "grbSetCrisis";
            this.grbSetCrisis.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetCrisis.PaintGroupBox = false;
            this.grbSetCrisis.RoundCorners = 5;
            this.grbSetCrisis.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetCrisis.ShadowControl = true;
            this.grbSetCrisis.ShadowThickness = 3;
            this.grbSetCrisis.Size = new System.Drawing.Size(665, 135);
            this.grbSetCrisis.TabIndex = 7;
            this.grbSetCrisis.MouseEnter += new System.EventHandler(this.ucSetTerminalControl_MouseEnter);
            // 
            // chkCrisisAlarm
            // 
            this.chkCrisisAlarm.AutoSize = true;
            this.chkCrisisAlarm.BackColor = System.Drawing.Color.Transparent;
            this.chkCrisisAlarm.Checked = false;
            this.chkCrisisAlarm.CheckedImg = null;
            this.chkCrisisAlarm.CheckText = "#알람 발생";
            this.chkCrisisAlarm.Location = new System.Drawing.Point(23, 86);
            this.chkCrisisAlarm.Name = "chkCrisisAlarm";
            this.chkCrisisAlarm.NotCheckedImg = null;
            this.chkCrisisAlarm.Size = new System.Drawing.Size(85, 18);
            this.chkCrisisAlarm.TabIndex = 2;
            this.chkCrisisAlarm.CheckedChanged += new System.EventHandler(this.chkCrisisAlarm_CheckedChanged);
            this.chkCrisisAlarm.MouseEnter += new System.EventHandler(this.chkCrisisAlarm_MouseEnter);
            // 
            // chkCrisisFinish
            // 
            this.chkCrisisFinish.AutoSize = true;
            this.chkCrisisFinish.BackColor = System.Drawing.Color.Transparent;
            this.chkCrisisFinish.Checked = false;
            this.chkCrisisFinish.CheckedImg = null;
            this.chkCrisisFinish.CheckText = "#상황 종료 시 제어 자동 종료함";
            this.chkCrisisFinish.Location = new System.Drawing.Point(23, 108);
            this.chkCrisisFinish.Name = "chkCrisisFinish";
            this.chkCrisisFinish.NotCheckedImg = null;
            this.chkCrisisFinish.Size = new System.Drawing.Size(197, 18);
            this.chkCrisisFinish.TabIndex = 2;
            this.chkCrisisFinish.CheckedChanged += new System.EventHandler(this.chkCrisisFinish_CheckedChanged);
            this.chkCrisisFinish.MouseEnter += new System.EventHandler(this.chkCrisisFinish_MouseEnter);
            // 
            // chkCrisisOpen
            // 
            this.chkCrisisOpen.AutoSize = true;
            this.chkCrisisOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkCrisisOpen.Checked = false;
            this.chkCrisisOpen.CheckedImg = null;
            this.chkCrisisOpen.CheckText = "#출입문 개방";
            this.chkCrisisOpen.Location = new System.Drawing.Point(23, 64);
            this.chkCrisisOpen.Name = "chkCrisisOpen";
            this.chkCrisisOpen.NotCheckedImg = null;
            this.chkCrisisOpen.Size = new System.Drawing.Size(97, 18);
            this.chkCrisisOpen.TabIndex = 2;
            this.chkCrisisOpen.CheckedChanged += new System.EventHandler(this.chkCrisisOpen_CheckedChanged);
            this.chkCrisisOpen.MouseEnter += new System.EventHandler(this.chkCrisisOpen_MouseEnter);
            // 
            // cbbCrisisRange
            // 
            this.cbbCrisisRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCrisisRange.FormattingEnabled = true;
            this.cbbCrisisRange.Location = new System.Drawing.Point(123, 37);
            this.cbbCrisisRange.Name = "cbbCrisisRange";
            this.cbbCrisisRange.Size = new System.Drawing.Size(201, 20);
            this.cbbCrisisRange.TabIndex = 1;
            this.cbbCrisisRange.SelectedIndexChanged += new System.EventHandler(this.cbbCrisisRange_SelectedIndexChanged);
            this.cbbCrisisRange.MouseEnter += new System.EventHandler(this.cbbCrisisRange_MouseEnter);
            // 
            // lblCrisisRange
            // 
            this.lblCrisisRange.AutoSize = true;
            this.lblCrisisRange.Location = new System.Drawing.Point(23, 41);
            this.lblCrisisRange.Name = "lblCrisisRange";
            this.lblCrisisRange.Size = new System.Drawing.Size(63, 12);
            this.lblCrisisRange.TabIndex = 0;
            this.lblCrisisRange.Text = "#제어 범위";
            // 
            // grbSetPanic
            // 
            this.grbSetPanic.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbSetPanic.BackgroundColor = System.Drawing.Color.White;
            this.grbSetPanic.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetPanic.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetPanic.BorderColor = System.Drawing.Color.Silver;
            this.grbSetPanic.BorderThickness = 1F;
            this.grbSetPanic.Controls.Add(this.chkPanicAlarm);
            this.grbSetPanic.Controls.Add(this.chkPanicFinish);
            this.grbSetPanic.Controls.Add(this.chkPanicOpen);
            this.grbSetPanic.Controls.Add(this.cbbPanicRange);
            this.grbSetPanic.Controls.Add(this.lblPanicRange);
            this.grbSetPanic.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetPanic.GroupImage = null;
            this.grbSetPanic.GroupTitle = "# 패닉 상황 시 단말기 제어";
            this.grbSetPanic.Location = new System.Drawing.Point(10, 156);
            this.grbSetPanic.Name = "grbSetPanic";
            this.grbSetPanic.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetPanic.PaintGroupBox = false;
            this.grbSetPanic.RoundCorners = 5;
            this.grbSetPanic.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetPanic.ShadowControl = true;
            this.grbSetPanic.ShadowThickness = 3;
            this.grbSetPanic.Size = new System.Drawing.Size(665, 135);
            this.grbSetPanic.TabIndex = 7;
            this.grbSetPanic.MouseEnter += new System.EventHandler(this.ucSetTerminalControl_MouseEnter);
            // 
            // chkPanicAlarm
            // 
            this.chkPanicAlarm.AutoSize = true;
            this.chkPanicAlarm.BackColor = System.Drawing.Color.Transparent;
            this.chkPanicAlarm.Checked = false;
            this.chkPanicAlarm.CheckedImg = null;
            this.chkPanicAlarm.CheckText = "#알람 발생";
            this.chkPanicAlarm.Location = new System.Drawing.Point(23, 86);
            this.chkPanicAlarm.Name = "chkPanicAlarm";
            this.chkPanicAlarm.NotCheckedImg = null;
            this.chkPanicAlarm.Size = new System.Drawing.Size(85, 18);
            this.chkPanicAlarm.TabIndex = 2;
            this.chkPanicAlarm.CheckedChanged += new System.EventHandler(this.chkPanicAlarm_CheckedChanged);
            this.chkPanicAlarm.MouseEnter += new System.EventHandler(this.chkPanicAlarm_MouseEnter);
            // 
            // chkPanicFinish
            // 
            this.chkPanicFinish.AutoSize = true;
            this.chkPanicFinish.BackColor = System.Drawing.Color.Transparent;
            this.chkPanicFinish.Checked = false;
            this.chkPanicFinish.CheckedImg = null;
            this.chkPanicFinish.CheckText = "#상황 종료 시 제어 자동 종료함";
            this.chkPanicFinish.Location = new System.Drawing.Point(23, 108);
            this.chkPanicFinish.Name = "chkPanicFinish";
            this.chkPanicFinish.NotCheckedImg = null;
            this.chkPanicFinish.Size = new System.Drawing.Size(197, 18);
            this.chkPanicFinish.TabIndex = 2;
            this.chkPanicFinish.CheckedChanged += new System.EventHandler(this.chkPanicFinish_CheckedChanged);
            this.chkPanicFinish.MouseEnter += new System.EventHandler(this.chkPanicFinish_MouseEnter);
            // 
            // chkPanicOpen
            // 
            this.chkPanicOpen.AutoSize = true;
            this.chkPanicOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkPanicOpen.Checked = false;
            this.chkPanicOpen.CheckedImg = null;
            this.chkPanicOpen.CheckText = "#출입문 개방";
            this.chkPanicOpen.Location = new System.Drawing.Point(23, 64);
            this.chkPanicOpen.Name = "chkPanicOpen";
            this.chkPanicOpen.NotCheckedImg = null;
            this.chkPanicOpen.Size = new System.Drawing.Size(97, 18);
            this.chkPanicOpen.TabIndex = 2;
            this.chkPanicOpen.CheckedChanged += new System.EventHandler(this.chkPanicOpen_CheckedChanged);
            this.chkPanicOpen.MouseEnter += new System.EventHandler(this.chkPanicOpen_MouseEnter);
            // 
            // cbbPanicRange
            // 
            this.cbbPanicRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPanicRange.FormattingEnabled = true;
            this.cbbPanicRange.Location = new System.Drawing.Point(123, 37);
            this.cbbPanicRange.Name = "cbbPanicRange";
            this.cbbPanicRange.Size = new System.Drawing.Size(201, 20);
            this.cbbPanicRange.TabIndex = 1;
            this.cbbPanicRange.SelectedIndexChanged += new System.EventHandler(this.cbbPanicRange_SelectedIndexChanged);
            this.cbbPanicRange.MouseEnter += new System.EventHandler(this.cbbPanicRange_MouseEnter);
            // 
            // lblPanicRange
            // 
            this.lblPanicRange.AutoSize = true;
            this.lblPanicRange.Location = new System.Drawing.Point(23, 41);
            this.lblPanicRange.Name = "lblPanicRange";
            this.lblPanicRange.Size = new System.Drawing.Size(63, 12);
            this.lblPanicRange.TabIndex = 0;
            this.lblPanicRange.Text = "#제어 범위";
            // 
            // grbSetFire
            // 
            this.grbSetFire.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbSetFire.BackgroundColor = System.Drawing.Color.White;
            this.grbSetFire.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetFire.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetFire.BorderColor = System.Drawing.Color.Silver;
            this.grbSetFire.BorderThickness = 1F;
            this.grbSetFire.Controls.Add(this.chkFireAlarm);
            this.grbSetFire.Controls.Add(this.chkFireFinish);
            this.grbSetFire.Controls.Add(this.chkFireOpen);
            this.grbSetFire.Controls.Add(this.cbbFireRange);
            this.grbSetFire.Controls.Add(this.lblFireRange);
            this.grbSetFire.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetFire.GroupImage = null;
            this.grbSetFire.GroupTitle = "# 화재 상황 시 단말기 제어";
            this.grbSetFire.Location = new System.Drawing.Point(10, 15);
            this.grbSetFire.Name = "grbSetFire";
            this.grbSetFire.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetFire.PaintGroupBox = false;
            this.grbSetFire.RoundCorners = 5;
            this.grbSetFire.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetFire.ShadowControl = true;
            this.grbSetFire.ShadowThickness = 3;
            this.grbSetFire.Size = new System.Drawing.Size(665, 135);
            this.grbSetFire.TabIndex = 7;
            this.grbSetFire.MouseEnter += new System.EventHandler(this.ucSetTerminalControl_MouseEnter);
            // 
            // chkFireAlarm
            // 
            this.chkFireAlarm.AutoSize = true;
            this.chkFireAlarm.BackColor = System.Drawing.Color.Transparent;
            this.chkFireAlarm.Checked = false;
            this.chkFireAlarm.CheckedImg = null;
            this.chkFireAlarm.CheckText = "#알람 발생";
            this.chkFireAlarm.Location = new System.Drawing.Point(23, 86);
            this.chkFireAlarm.Name = "chkFireAlarm";
            this.chkFireAlarm.NotCheckedImg = null;
            this.chkFireAlarm.Size = new System.Drawing.Size(85, 18);
            this.chkFireAlarm.TabIndex = 2;
            this.chkFireAlarm.CheckedChanged += new System.EventHandler(this.chkFireAlarm_CheckedChanged);
            this.chkFireAlarm.MouseEnter += new System.EventHandler(this.chkFireAlarm_MouseEnter);
            // 
            // chkFireFinish
            // 
            this.chkFireFinish.AutoSize = true;
            this.chkFireFinish.BackColor = System.Drawing.Color.Transparent;
            this.chkFireFinish.Checked = false;
            this.chkFireFinish.CheckedImg = null;
            this.chkFireFinish.CheckText = "#상황 종료 시 제어 자동 종료함";
            this.chkFireFinish.Location = new System.Drawing.Point(23, 108);
            this.chkFireFinish.Name = "chkFireFinish";
            this.chkFireFinish.NotCheckedImg = null;
            this.chkFireFinish.Size = new System.Drawing.Size(197, 18);
            this.chkFireFinish.TabIndex = 2;
            this.chkFireFinish.CheckedChanged += new System.EventHandler(this.chkFireFinish_CheckedChanged);
            this.chkFireFinish.MouseEnter += new System.EventHandler(this.chkFireFinish_MouseEnter);
            // 
            // chkFireOpen
            // 
            this.chkFireOpen.AutoSize = true;
            this.chkFireOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkFireOpen.Checked = false;
            this.chkFireOpen.CheckedImg = null;
            this.chkFireOpen.CheckText = "#출입문 개방";
            this.chkFireOpen.Location = new System.Drawing.Point(23, 64);
            this.chkFireOpen.Name = "chkFireOpen";
            this.chkFireOpen.NotCheckedImg = null;
            this.chkFireOpen.Size = new System.Drawing.Size(97, 18);
            this.chkFireOpen.TabIndex = 2;
            this.chkFireOpen.CheckedChanged += new System.EventHandler(this.chkFireOpen_CheckedChanged);
            this.chkFireOpen.MouseEnter += new System.EventHandler(this.chkFireOpen_MouseEnter);
            // 
            // cbbFireRange
            // 
            this.cbbFireRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbFireRange.FormattingEnabled = true;
            this.cbbFireRange.Location = new System.Drawing.Point(123, 37);
            this.cbbFireRange.Name = "cbbFireRange";
            this.cbbFireRange.Size = new System.Drawing.Size(201, 20);
            this.cbbFireRange.TabIndex = 1;
            this.cbbFireRange.SelectedIndexChanged += new System.EventHandler(this.cbbFireRange_SelectedIndexChanged);
            this.cbbFireRange.MouseEnter += new System.EventHandler(this.cbbFireRange_MouseEnter);
            // 
            // lblFireRange
            // 
            this.lblFireRange.AutoSize = true;
            this.lblFireRange.Location = new System.Drawing.Point(23, 41);
            this.lblFireRange.Name = "lblFireRange";
            this.lblFireRange.Size = new System.Drawing.Size(63, 12);
            this.lblFireRange.TabIndex = 0;
            this.lblFireRange.Text = "#제어 범위";
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 520);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(690, 50);
            this.lblMessage.TabIndex = 6;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // ucSetTerminalControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grbSetCrisis);
            this.Controls.Add(this.grbSetPanic);
            this.Controls.Add(this.grbSetFire);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucSetTerminalControl";
            this.Size = new System.Drawing.Size(690, 570);
            this.MouseEnter += new System.EventHandler(this.ucSetTerminalControl_MouseEnter);
            this.grbSetCrisis.ResumeLayout(false);
            this.grbSetCrisis.PerformLayout();
            this.grbSetPanic.ResumeLayout(false);
            this.grbSetPanic.PerformLayout();
            this.grbSetFire.ResumeLayout(false);
            this.grbSetFire.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.GradationGroupBox grbSetFire;
        private unis.controls.CheckBoxEx chkFireAlarm;
        private unis.controls.CheckBoxEx chkFireFinish;
        private unis.controls.CheckBoxEx chkFireOpen;
        private System.Windows.Forms.ComboBox cbbFireRange;
        private System.Windows.Forms.Label lblFireRange;
        private unis.controls.GradationGroupBox grbSetPanic;
        private unis.controls.CheckBoxEx chkPanicAlarm;
        private unis.controls.CheckBoxEx chkPanicFinish;
        private unis.controls.CheckBoxEx chkPanicOpen;
        private System.Windows.Forms.ComboBox cbbPanicRange;
        private System.Windows.Forms.Label lblPanicRange;
        private unis.controls.GradationGroupBox grbSetCrisis;
        private unis.controls.CheckBoxEx chkCrisisAlarm;
        private unis.controls.CheckBoxEx chkCrisisFinish;
        private unis.controls.CheckBoxEx chkCrisisOpen;
        private System.Windows.Forms.ComboBox cbbCrisisRange;
        private System.Windows.Forms.Label lblCrisisRange;
    }
}
