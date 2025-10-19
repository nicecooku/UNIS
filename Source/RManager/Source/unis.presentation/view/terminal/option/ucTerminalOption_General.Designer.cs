namespace unis.presentation.view.terminal
{
    partial class ucTerminalOption_General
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
            this.cbbLimitedLevel = new unis.controls.CustomComboBox();
            this.lblLimitedLevel = new System.Windows.Forms.Label();
            this.cbbAntipassbackLevel = new unis.controls.CustomComboBox();
            this.lblAntipassbackLevel = new System.Windows.Forms.Label();
            this.grbEtc = new unis.controls.GradationGroupBox();
            this.cbbUserKey = new unis.controls.CustomComboBox();
            this.cbbSoundVolume = new unis.controls.CustomComboBox();
            this.chkAutoEnter = new unis.controls.CheckBoxEx();
            this.txtIdLength = new unis.controls.TextBoxEx();
            this.lblIdLength = new System.Windows.Forms.Label();
            this.lblUserKey = new System.Windows.Forms.Label();
            this.lblSoundVolume = new System.Windows.Forms.Label();
            this.grbFPLevel = new unis.controls.GradationGroupBox();
            this.lblOneToN = new System.Windows.Forms.Label();
            this.cbbIdentifyLevel = new unis.controls.CustomComboBox();
            this.lblOneToOne = new System.Windows.Forms.Label();
            this.cbbVerifyLevel = new unis.controls.CustomComboBox();
            this.grbAccessLevel.SuspendLayout();
            this.grbEtc.SuspendLayout();
            this.grbFPLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.cbbLimitedLevel);
            this.grbAccessLevel.Controls.Add(this.lblLimitedLevel);
            this.grbAccessLevel.Controls.Add(this.cbbAntipassbackLevel);
            this.grbAccessLevel.Controls.Add(this.lblAntipassbackLevel);
            this.grbAccessLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbAccessLevel.GroupImage = null;
            this.grbAccessLevel.GroupTitle = "#접근 레벨";
            this.grbAccessLevel.Location = new System.Drawing.Point(356, 10);
            this.grbAccessLevel.Name = "grbAccessLevel";
            this.grbAccessLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbAccessLevel.PaintGroupBox = false;
            this.grbAccessLevel.RoundCorners = 5;
            this.grbAccessLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.ShadowControl = true;
            this.grbAccessLevel.ShadowThickness = 3;
            this.grbAccessLevel.Size = new System.Drawing.Size(432, 110);
            this.grbAccessLevel.TabIndex = 10;
            // 
            // cbbLimitedLevel
            // 
            this.cbbLimitedLevel.BackColor = System.Drawing.Color.White;
            this.cbbLimitedLevel.CheckText = "";
            this.cbbLimitedLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLimitedLevel.Location = new System.Drawing.Point(144, 65);
            this.cbbLimitedLevel.Name = "cbbLimitedLevel";
            this.cbbLimitedLevel.SelectedIndex = -1;
            this.cbbLimitedLevel.Size = new System.Drawing.Size(275, 25);
            this.cbbLimitedLevel.TabIndex = 5;
            this.cbbLimitedLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbLimitedLevel.Visible = false;
            // 
            // lblLimitedLevel
            // 
            this.lblLimitedLevel.AutoSize = true;
            this.lblLimitedLevel.Location = new System.Drawing.Point(26, 66);
            this.lblLimitedLevel.Name = "lblLimitedLevel";
            this.lblLimitedLevel.Size = new System.Drawing.Size(59, 12);
            this.lblLimitedLevel.TabIndex = 1;
            this.lblLimitedLevel.Text = "#인증제한";
            this.lblLimitedLevel.Visible = false;
            // 
            // cbbAntipassbackLevel
            // 
            this.cbbAntipassbackLevel.BackColor = System.Drawing.Color.White;
            this.cbbAntipassbackLevel.CheckText = "";
            this.cbbAntipassbackLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAntipassbackLevel.Location = new System.Drawing.Point(144, 34);
            this.cbbAntipassbackLevel.Name = "cbbAntipassbackLevel";
            this.cbbAntipassbackLevel.SelectedIndex = -1;
            this.cbbAntipassbackLevel.Size = new System.Drawing.Size(275, 25);
            this.cbbAntipassbackLevel.TabIndex = 5;
            this.cbbAntipassbackLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblAntipassbackLevel
            // 
            this.lblAntipassbackLevel.AutoSize = true;
            this.lblAntipassbackLevel.Location = new System.Drawing.Point(26, 38);
            this.lblAntipassbackLevel.Name = "lblAntipassbackLevel";
            this.lblAntipassbackLevel.Size = new System.Drawing.Size(71, 12);
            this.lblAntipassbackLevel.TabIndex = 1;
            this.lblAntipassbackLevel.Text = "#안티패스백";
            // 
            // grbEtc
            // 
            this.grbEtc.BackgroundColor = System.Drawing.Color.White;
            this.grbEtc.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbEtc.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbEtc.BorderColor = System.Drawing.Color.Silver;
            this.grbEtc.BorderThickness = 1F;
            this.grbEtc.Controls.Add(this.cbbUserKey);
            this.grbEtc.Controls.Add(this.cbbSoundVolume);
            this.grbEtc.Controls.Add(this.chkAutoEnter);
            this.grbEtc.Controls.Add(this.txtIdLength);
            this.grbEtc.Controls.Add(this.lblIdLength);
            this.grbEtc.Controls.Add(this.lblUserKey);
            this.grbEtc.Controls.Add(this.lblSoundVolume);
            this.grbEtc.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbEtc.GroupImage = null;
            this.grbEtc.GroupTitle = "#기타 사항";
            this.grbEtc.Location = new System.Drawing.Point(10, 126);
            this.grbEtc.Name = "grbEtc";
            this.grbEtc.Padding = new System.Windows.Forms.Padding(20);
            this.grbEtc.PaintGroupBox = false;
            this.grbEtc.RoundCorners = 5;
            this.grbEtc.ShadowColor = System.Drawing.Color.Silver;
            this.grbEtc.ShadowControl = true;
            this.grbEtc.ShadowThickness = 3;
            this.grbEtc.Size = new System.Drawing.Size(778, 161);
            this.grbEtc.TabIndex = 10;
            // 
            // cbbUserKey
            // 
            this.cbbUserKey.BackColor = System.Drawing.Color.White;
            this.cbbUserKey.CheckText = "";
            this.cbbUserKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUserKey.Location = new System.Drawing.Point(181, 69);
            this.cbbUserKey.Name = "cbbUserKey";
            this.cbbUserKey.SelectedIndex = -1;
            this.cbbUserKey.Size = new System.Drawing.Size(220, 25);
            this.cbbUserKey.TabIndex = 5;
            this.cbbUserKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // cbbSoundVolume
            // 
            this.cbbSoundVolume.BackColor = System.Drawing.Color.White;
            this.cbbSoundVolume.CheckText = "";
            this.cbbSoundVolume.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSoundVolume.Location = new System.Drawing.Point(181, 38);
            this.cbbSoundVolume.Name = "cbbSoundVolume";
            this.cbbSoundVolume.SelectedIndex = -1;
            this.cbbSoundVolume.Size = new System.Drawing.Size(220, 25);
            this.cbbSoundVolume.TabIndex = 5;
            this.cbbSoundVolume.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // chkAutoEnter
            // 
            this.chkAutoEnter.AutoSize = true;
            this.chkAutoEnter.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoEnter.Checked = false;
            this.chkAutoEnter.CheckedImg = null;
            this.chkAutoEnter.CheckText = "#자동 엔터키 사용";
            this.chkAutoEnter.Location = new System.Drawing.Point(28, 128);
            this.chkAutoEnter.Name = "chkAutoEnter";
            this.chkAutoEnter.NotCheckedImg = null;
            this.chkAutoEnter.Size = new System.Drawing.Size(129, 19);
            this.chkAutoEnter.TabIndex = 4;
            this.chkAutoEnter.Visible = false;
            // 
            // txtIdLength
            // 
            this.txtIdLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtIdLength.ExceptChar = null;
            this.txtIdLength.Location = new System.Drawing.Point(181, 100);
            this.txtIdLength.MaxLength = 1;
            this.txtIdLength.Name = "txtIdLength";
            this.txtIdLength.Size = new System.Drawing.Size(220, 21);
            this.txtIdLength.TabIndex = 3;
            this.txtIdLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtIdLength.TextChanged += new System.EventHandler(this.txtIdLength_TextChanged);
            // 
            // lblIdLength
            // 
            this.lblIdLength.AutoSize = true;
            this.lblIdLength.Location = new System.Drawing.Point(26, 106);
            this.lblIdLength.Name = "lblIdLength";
            this.lblIdLength.Size = new System.Drawing.Size(149, 12);
            this.lblIdLength.TabIndex = 1;
            this.lblIdLength.Text = "#사용자 아이디 길이 (1..8)";
            // 
            // lblUserKey
            // 
            this.lblUserKey.AutoSize = true;
            this.lblUserKey.Location = new System.Drawing.Point(26, 75);
            this.lblUserKey.Name = "lblUserKey";
            this.lblUserKey.Size = new System.Drawing.Size(63, 12);
            this.lblUserKey.TabIndex = 1;
            this.lblUserKey.Text = "#사용자 키";
            // 
            // lblSoundVolume
            // 
            this.lblSoundVolume.AutoSize = true;
            this.lblSoundVolume.Location = new System.Drawing.Point(26, 44);
            this.lblSoundVolume.Name = "lblSoundVolume";
            this.lblSoundVolume.Size = new System.Drawing.Size(75, 12);
            this.lblSoundVolume.TabIndex = 1;
            this.lblSoundVolume.Text = "#사운드 볼륨";
            // 
            // grbFPLevel
            // 
            this.grbFPLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbFPLevel.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbFPLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbFPLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbFPLevel.BorderThickness = 1F;
            this.grbFPLevel.Controls.Add(this.lblOneToN);
            this.grbFPLevel.Controls.Add(this.cbbIdentifyLevel);
            this.grbFPLevel.Controls.Add(this.lblOneToOne);
            this.grbFPLevel.Controls.Add(this.cbbVerifyLevel);
            this.grbFPLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbFPLevel.GroupImage = null;
            this.grbFPLevel.GroupTitle = "#지문 인증 레벨";
            this.grbFPLevel.Location = new System.Drawing.Point(10, 10);
            this.grbFPLevel.Name = "grbFPLevel";
            this.grbFPLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbFPLevel.PaintGroupBox = false;
            this.grbFPLevel.RoundCorners = 5;
            this.grbFPLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbFPLevel.ShadowControl = true;
            this.grbFPLevel.ShadowThickness = 3;
            this.grbFPLevel.Size = new System.Drawing.Size(340, 110);
            this.grbFPLevel.TabIndex = 10;
            // 
            // lblOneToN
            // 
            this.lblOneToN.AutoSize = true;
            this.lblOneToN.Location = new System.Drawing.Point(26, 66);
            this.lblOneToN.Name = "lblOneToN";
            this.lblOneToN.Size = new System.Drawing.Size(24, 12);
            this.lblOneToN.TabIndex = 1;
            this.lblOneToN.Text = "1:N";
            // 
            // cbbIdentifyLevel
            // 
            this.cbbIdentifyLevel.BackColor = System.Drawing.Color.White;
            this.cbbIdentifyLevel.CheckText = "";
            this.cbbIdentifyLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbIdentifyLevel.Location = new System.Drawing.Point(97, 65);
            this.cbbIdentifyLevel.Name = "cbbIdentifyLevel";
            this.cbbIdentifyLevel.SelectedIndex = -1;
            this.cbbIdentifyLevel.Size = new System.Drawing.Size(220, 25);
            this.cbbIdentifyLevel.TabIndex = 5;
            this.cbbIdentifyLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblOneToOne
            // 
            this.lblOneToOne.AutoSize = true;
            this.lblOneToOne.Location = new System.Drawing.Point(26, 38);
            this.lblOneToOne.Name = "lblOneToOne";
            this.lblOneToOne.Size = new System.Drawing.Size(21, 12);
            this.lblOneToOne.TabIndex = 1;
            this.lblOneToOne.Text = "1:1";
            // 
            // cbbVerifyLevel
            // 
            this.cbbVerifyLevel.BackColor = System.Drawing.Color.White;
            this.cbbVerifyLevel.CheckText = "";
            this.cbbVerifyLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbVerifyLevel.Location = new System.Drawing.Point(97, 34);
            this.cbbVerifyLevel.Name = "cbbVerifyLevel";
            this.cbbVerifyLevel.SelectedIndex = -1;
            this.cbbVerifyLevel.Size = new System.Drawing.Size(220, 25);
            this.cbbVerifyLevel.TabIndex = 5;
            this.cbbVerifyLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // ucTerminalOption_General
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbAccessLevel);
            this.Controls.Add(this.grbEtc);
            this.Controls.Add(this.grbFPLevel);
            this.Name = "ucTerminalOption_General";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.grbEtc.ResumeLayout(false);
            this.grbEtc.PerformLayout();
            this.grbFPLevel.ResumeLayout(false);
            this.grbFPLevel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.GradationGroupBox grbFPLevel;
        private System.Windows.Forms.Label lblOneToN;
        private System.Windows.Forms.Label lblOneToOne;
        private unis.controls.GradationGroupBox grbAccessLevel;
        private System.Windows.Forms.Label lblLimitedLevel;
        private System.Windows.Forms.Label lblAntipassbackLevel;
        private unis.controls.GradationGroupBox grbEtc;
        public unis.controls.CheckBoxEx chkAutoEnter;
        public unis.controls.TextBoxEx txtIdLength;
        private System.Windows.Forms.Label lblIdLength;
        private System.Windows.Forms.Label lblUserKey;
        private System.Windows.Forms.Label lblSoundVolume;
        public controls.CustomComboBox cbbUserKey;
        public controls.CustomComboBox cbbVerifyLevel;
        public controls.CustomComboBox cbbIdentifyLevel;
        public controls.CustomComboBox cbbAntipassbackLevel;
        public controls.CustomComboBox cbbLimitedLevel;
        public controls.CustomComboBox cbbSoundVolume;

    }
}
