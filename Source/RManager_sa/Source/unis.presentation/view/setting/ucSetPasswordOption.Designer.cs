namespace unis.presentation.view.setting
{
    partial class ucSetPasswordOption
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
            this.grbCreateOption = new unis.controls.GradationGroupBox();
            this.chkCharOption = new unis.controls.CheckBoxEx();
            this.grbCharOption = new System.Windows.Forms.GroupBox();
            this.chkIncludeUpper = new unis.controls.CheckBoxEx();
            this.chkIncludeSymbol = new unis.controls.CheckBoxEx();
            this.chkIncludeNumber = new unis.controls.CheckBoxEx();
            this.chkIncludeLower = new unis.controls.CheckBoxEx();
            this.chkNotAllowSameID = new unis.controls.CheckBoxEx();
            this.chkNotAllowDuplPwd = new unis.controls.CheckBoxEx();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblLengthLimit = new System.Windows.Forms.Label();
            this.chkNotAllowOldPwd = new unis.controls.CheckBoxEx();
            this.txtMaxLength = new unis.controls.TextBoxEx();
            this.txtMinLength = new unis.controls.TextBoxEx();
            this.grbInitOption = new unis.controls.GradationGroupBox();
            this.cbbInitMethod = new System.Windows.Forms.ComboBox();
            this.lblInitPwd = new System.Windows.Forms.Label();
            this.lblInitMethod = new System.Windows.Forms.Label();
            this.txtInitPwd = new unis.controls.TextBoxEx();
            this.grbUseOption = new unis.controls.GradationGroupBox();
            this.chkSameUpperLower = new unis.controls.CheckBoxEx();
            this.chkFirstChange = new unis.controls.CheckBoxEx();
            this.lblWrongLimit = new System.Windows.Forms.Label();
            this.lblDayLimit = new System.Windows.Forms.Label();
            this.txtWrongLimit = new unis.controls.TextBoxEx();
            this.txtDayLimit = new unis.controls.TextBoxEx();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbCreateOption.SuspendLayout();
            this.grbCharOption.SuspendLayout();
            this.grbInitOption.SuspendLayout();
            this.grbUseOption.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbCreateOption
            // 
            this.grbCreateOption.BackgroundColor = System.Drawing.Color.White;
            this.grbCreateOption.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbCreateOption.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbCreateOption.BorderColor = System.Drawing.Color.Silver;
            this.grbCreateOption.BorderThickness = 1F;
            this.grbCreateOption.Controls.Add(this.chkCharOption);
            this.grbCreateOption.Controls.Add(this.grbCharOption);
            this.grbCreateOption.Controls.Add(this.chkNotAllowSameID);
            this.grbCreateOption.Controls.Add(this.chkNotAllowDuplPwd);
            this.grbCreateOption.Controls.Add(this.lblFromTo);
            this.grbCreateOption.Controls.Add(this.lblLengthLimit);
            this.grbCreateOption.Controls.Add(this.chkNotAllowOldPwd);
            this.grbCreateOption.Controls.Add(this.txtMaxLength);
            this.grbCreateOption.Controls.Add(this.txtMinLength);
            this.grbCreateOption.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbCreateOption.GroupImage = null;
            this.grbCreateOption.GroupTitle = "#비밀번호 생성 옵션";
            this.grbCreateOption.Location = new System.Drawing.Point(13, 152);
            this.grbCreateOption.Name = "grbCreateOption";
            this.grbCreateOption.Padding = new System.Windows.Forms.Padding(20);
            this.grbCreateOption.PaintGroupBox = false;
            this.grbCreateOption.RoundCorners = 5;
            this.grbCreateOption.ShadowColor = System.Drawing.Color.Silver;
            this.grbCreateOption.ShadowControl = true;
            this.grbCreateOption.ShadowThickness = 3;
            this.grbCreateOption.Size = new System.Drawing.Size(679, 185);
            this.grbCreateOption.TabIndex = 9;
            this.grbCreateOption.MouseEnter += new System.EventHandler(this.ucSetPasswordOption_MouseEnter);
            // 
            // chkCharOption
            // 
            this.chkCharOption.AutoSize = true;
            this.chkCharOption.BackColor = System.Drawing.Color.Transparent;
            this.chkCharOption.Checked = false;
            this.chkCharOption.CheckedImg = null;
            this.chkCharOption.CheckText = "#비밀번호 문자 제한 사용";
            this.chkCharOption.Location = new System.Drawing.Point(315, 40);
            this.chkCharOption.Name = "chkCharOption";
            this.chkCharOption.NotCheckedImg = null;
            this.chkCharOption.Size = new System.Drawing.Size(165, 19);
            this.chkCharOption.TabIndex = 2;
            this.chkCharOption.CheckedChanged += new System.EventHandler(this.chkCharOption_CheckedChanged);
            this.chkCharOption.MouseEnter += new System.EventHandler(this.chkCharOption_MouseEnter);
            // 
            // grbCharOption
            // 
            this.grbCharOption.Controls.Add(this.chkIncludeUpper);
            this.grbCharOption.Controls.Add(this.chkIncludeSymbol);
            this.grbCharOption.Controls.Add(this.chkIncludeNumber);
            this.grbCharOption.Controls.Add(this.chkIncludeLower);
            this.grbCharOption.Location = new System.Drawing.Point(315, 41);
            this.grbCharOption.Name = "grbCharOption";
            this.grbCharOption.Size = new System.Drawing.Size(294, 133);
            this.grbCharOption.TabIndex = 3;
            this.grbCharOption.TabStop = false;
            // 
            // chkIncludeUpper
            // 
            this.chkIncludeUpper.AutoSize = true;
            this.chkIncludeUpper.BackColor = System.Drawing.Color.Transparent;
            this.chkIncludeUpper.Checked = false;
            this.chkIncludeUpper.CheckedImg = null;
            this.chkIncludeUpper.CheckText = "#영문 대문자 필수 포함";
            this.chkIncludeUpper.Location = new System.Drawing.Point(17, 22);
            this.chkIncludeUpper.Name = "chkIncludeUpper";
            this.chkIncludeUpper.NotCheckedImg = null;
            this.chkIncludeUpper.Size = new System.Drawing.Size(153, 19);
            this.chkIncludeUpper.TabIndex = 2;
            this.chkIncludeUpper.CheckedChanged += new System.EventHandler(this.chkIncludeUpper_CheckedChanged);
            this.chkIncludeUpper.MouseEnter += new System.EventHandler(this.chkIncludeUpper_MouseEnter);
            // 
            // chkIncludeSymbol
            // 
            this.chkIncludeSymbol.AutoSize = true;
            this.chkIncludeSymbol.BackColor = System.Drawing.Color.Transparent;
            this.chkIncludeSymbol.Checked = false;
            this.chkIncludeSymbol.CheckedImg = null;
            this.chkIncludeSymbol.CheckText = "#특수문자 필수 포함";
            this.chkIncludeSymbol.Location = new System.Drawing.Point(17, 88);
            this.chkIncludeSymbol.Name = "chkIncludeSymbol";
            this.chkIncludeSymbol.NotCheckedImg = null;
            this.chkIncludeSymbol.Size = new System.Drawing.Size(137, 19);
            this.chkIncludeSymbol.TabIndex = 2;
            this.chkIncludeSymbol.CheckedChanged += new System.EventHandler(this.chkIncludeSymbol_CheckedChanged);
            this.chkIncludeSymbol.MouseEnter += new System.EventHandler(this.chkIncludeSymbol_MouseEnter);
            // 
            // chkIncludeNumber
            // 
            this.chkIncludeNumber.AutoSize = true;
            this.chkIncludeNumber.BackColor = System.Drawing.Color.Transparent;
            this.chkIncludeNumber.Checked = false;
            this.chkIncludeNumber.CheckedImg = null;
            this.chkIncludeNumber.CheckText = "#숫자 필수 포함";
            this.chkIncludeNumber.Location = new System.Drawing.Point(17, 66);
            this.chkIncludeNumber.Name = "chkIncludeNumber";
            this.chkIncludeNumber.NotCheckedImg = null;
            this.chkIncludeNumber.Size = new System.Drawing.Size(113, 19);
            this.chkIncludeNumber.TabIndex = 2;
            this.chkIncludeNumber.CheckedChanged += new System.EventHandler(this.chkIncludeNumber_CheckedChanged);
            this.chkIncludeNumber.MouseEnter += new System.EventHandler(this.chkIncludeNumber_MouseEnter);
            // 
            // chkIncludeLower
            // 
            this.chkIncludeLower.AutoSize = true;
            this.chkIncludeLower.BackColor = System.Drawing.Color.Transparent;
            this.chkIncludeLower.Checked = false;
            this.chkIncludeLower.CheckedImg = null;
            this.chkIncludeLower.CheckText = "#영문 소문자 필수 포함";
            this.chkIncludeLower.Location = new System.Drawing.Point(17, 44);
            this.chkIncludeLower.Name = "chkIncludeLower";
            this.chkIncludeLower.NotCheckedImg = null;
            this.chkIncludeLower.Size = new System.Drawing.Size(153, 19);
            this.chkIncludeLower.TabIndex = 2;
            this.chkIncludeLower.CheckedChanged += new System.EventHandler(this.chkIncludeLower_CheckedChanged);
            this.chkIncludeLower.MouseEnter += new System.EventHandler(this.chkIncludeLower_MouseEnter);
            // 
            // chkNotAllowSameID
            // 
            this.chkNotAllowSameID.AutoSize = true;
            this.chkNotAllowSameID.BackColor = System.Drawing.Color.Transparent;
            this.chkNotAllowSameID.Checked = false;
            this.chkNotAllowSameID.CheckedImg = null;
            this.chkNotAllowSameID.CheckText = "#아이디와 동일 비밀번호 사용 불가";
            this.chkNotAllowSameID.Location = new System.Drawing.Point(23, 81);
            this.chkNotAllowSameID.Name = "chkNotAllowSameID";
            this.chkNotAllowSameID.NotCheckedImg = null;
            this.chkNotAllowSameID.Size = new System.Drawing.Size(217, 19);
            this.chkNotAllowSameID.TabIndex = 2;
            this.chkNotAllowSameID.CheckedChanged += new System.EventHandler(this.chkNotAllowSameID_CheckedChanged);
            this.chkNotAllowSameID.MouseEnter += new System.EventHandler(this.chkNotAllowSameID_MouseEnter);
            // 
            // chkNotAllowDuplPwd
            // 
            this.chkNotAllowDuplPwd.AutoSize = true;
            this.chkNotAllowDuplPwd.BackColor = System.Drawing.Color.Transparent;
            this.chkNotAllowDuplPwd.Checked = false;
            this.chkNotAllowDuplPwd.CheckedImg = null;
            this.chkNotAllowDuplPwd.CheckText = "#연속문자 사용 불가";
            this.chkNotAllowDuplPwd.Location = new System.Drawing.Point(23, 59);
            this.chkNotAllowDuplPwd.Name = "chkNotAllowDuplPwd";
            this.chkNotAllowDuplPwd.NotCheckedImg = null;
            this.chkNotAllowDuplPwd.Size = new System.Drawing.Size(137, 19);
            this.chkNotAllowDuplPwd.TabIndex = 2;
            this.chkNotAllowDuplPwd.CheckedChanged += new System.EventHandler(this.chkNotAllowDuplPwd_CheckedChanged);
            this.chkNotAllowDuplPwd.MouseEnter += new System.EventHandler(this.chkNotAllowDuplPwd_MouseEnter);
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(221, 111);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 1;
            this.lblFromTo.Text = "~";
            // 
            // lblLengthLimit
            // 
            this.lblLengthLimit.AutoSize = true;
            this.lblLengthLimit.Location = new System.Drawing.Point(26, 111);
            this.lblLengthLimit.Name = "lblLengthLimit";
            this.lblLengthLimit.Size = new System.Drawing.Size(115, 12);
            this.lblLengthLimit.TabIndex = 1;
            this.lblLengthLimit.Text = "#비밀번호 길이 제한";
            this.lblLengthLimit.MouseEnter += new System.EventHandler(this.lblLengthLimit_MouseEnter);
            // 
            // chkNotAllowOldPwd
            // 
            this.chkNotAllowOldPwd.AutoSize = true;
            this.chkNotAllowOldPwd.BackColor = System.Drawing.Color.Transparent;
            this.chkNotAllowOldPwd.Checked = false;
            this.chkNotAllowOldPwd.CheckedImg = null;
            this.chkNotAllowOldPwd.CheckText = "#과거 비밀번호 사용 불가";
            this.chkNotAllowOldPwd.Location = new System.Drawing.Point(23, 37);
            this.chkNotAllowOldPwd.Name = "chkNotAllowOldPwd";
            this.chkNotAllowOldPwd.NotCheckedImg = null;
            this.chkNotAllowOldPwd.Size = new System.Drawing.Size(165, 19);
            this.chkNotAllowOldPwd.TabIndex = 2;
            this.chkNotAllowOldPwd.CheckedChanged += new System.EventHandler(this.chkNotAllowOldPwd_CheckedChanged);
            this.chkNotAllowOldPwd.MouseEnter += new System.EventHandler(this.chkNotAllowOldPwd_MouseEnter);
            // 
            // txtMaxLength
            // 
            this.txtMaxLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMaxLength.ExceptChar = null;
            this.txtMaxLength.Location = new System.Drawing.Point(238, 107);
            this.txtMaxLength.MaxLength = 2;
            this.txtMaxLength.Name = "txtMaxLength";
            this.txtMaxLength.Size = new System.Drawing.Size(56, 21);
            this.txtMaxLength.TabIndex = 0;
            this.txtMaxLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxLength.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMaxLength.WaterMarkContensText = "";
            this.txtMaxLength.TextChanged += new System.EventHandler(this.txtMaxLength_TextChanged);
            this.txtMaxLength.MouseEnter += new System.EventHandler(this.lblLengthLimit_MouseEnter);
            // 
            // txtMinLength
            // 
            this.txtMinLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMinLength.ExceptChar = null;
            this.txtMinLength.Location = new System.Drawing.Point(159, 107);
            this.txtMinLength.MaxLength = 2;
            this.txtMinLength.Name = "txtMinLength";
            this.txtMinLength.Size = new System.Drawing.Size(56, 21);
            this.txtMinLength.TabIndex = 0;
            this.txtMinLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMinLength.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMinLength.WaterMarkContensText = "";
            this.txtMinLength.TextChanged += new System.EventHandler(this.txtMinLength_TextChanged);
            this.txtMinLength.MouseEnter += new System.EventHandler(this.lblLengthLimit_MouseEnter);
            // 
            // grbInitOption
            // 
            this.grbInitOption.BackgroundColor = System.Drawing.Color.White;
            this.grbInitOption.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbInitOption.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbInitOption.BorderColor = System.Drawing.Color.Silver;
            this.grbInitOption.BorderThickness = 1F;
            this.grbInitOption.Controls.Add(this.cbbInitMethod);
            this.grbInitOption.Controls.Add(this.lblInitPwd);
            this.grbInitOption.Controls.Add(this.lblInitMethod);
            this.grbInitOption.Controls.Add(this.txtInitPwd);
            this.grbInitOption.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInitOption.GroupImage = null;
            this.grbInitOption.GroupTitle = "#초기값";
            this.grbInitOption.Location = new System.Drawing.Point(357, 3);
            this.grbInitOption.Name = "grbInitOption";
            this.grbInitOption.Padding = new System.Windows.Forms.Padding(20);
            this.grbInitOption.PaintGroupBox = false;
            this.grbInitOption.RoundCorners = 5;
            this.grbInitOption.ShadowColor = System.Drawing.Color.Silver;
            this.grbInitOption.ShadowControl = true;
            this.grbInitOption.ShadowThickness = 3;
            this.grbInitOption.Size = new System.Drawing.Size(338, 143);
            this.grbInitOption.TabIndex = 9;
            this.grbInitOption.MouseEnter += new System.EventHandler(this.ucSetPasswordOption_MouseEnter);
            // 
            // cbbInitMethod
            // 
            this.cbbInitMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbInitMethod.FormattingEnabled = true;
            this.cbbInitMethod.Location = new System.Drawing.Point(159, 33);
            this.cbbInitMethod.Name = "cbbInitMethod";
            this.cbbInitMethod.Size = new System.Drawing.Size(106, 20);
            this.cbbInitMethod.TabIndex = 2;
            this.cbbInitMethod.SelectedIndexChanged += new System.EventHandler(this.cbbInitMethod_SelectedIndexChanged);
            this.cbbInitMethod.MouseEnter += new System.EventHandler(this.cbbInitMethod_MouseEnter);
            // 
            // lblInitPwd
            // 
            this.lblInitPwd.AutoSize = true;
            this.lblInitPwd.Location = new System.Drawing.Point(26, 64);
            this.lblInitPwd.Name = "lblInitPwd";
            this.lblInitPwd.Size = new System.Drawing.Size(47, 12);
            this.lblInitPwd.TabIndex = 1;
            this.lblInitPwd.Text = "#초기값";
            this.lblInitPwd.MouseEnter += new System.EventHandler(this.txtInitPwd_MouseEnter);
            // 
            // lblInitMethod
            // 
            this.lblInitMethod.AutoSize = true;
            this.lblInitMethod.Location = new System.Drawing.Point(26, 37);
            this.lblInitMethod.Name = "lblInitMethod";
            this.lblInitMethod.Size = new System.Drawing.Size(75, 12);
            this.lblInitMethod.TabIndex = 1;
            this.lblInitMethod.Text = "#초기화 방법";
            this.lblInitMethod.MouseEnter += new System.EventHandler(this.cbbInitMethod_MouseEnter);
            // 
            // txtInitPwd
            // 
            this.txtInitPwd.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtInitPwd.ExceptChar = null;
            this.txtInitPwd.Location = new System.Drawing.Point(159, 60);
            this.txtInitPwd.Name = "txtInitPwd";
            this.txtInitPwd.PasswordChar = '*';
            this.txtInitPwd.Size = new System.Drawing.Size(106, 21);
            this.txtInitPwd.TabIndex = 0;
            this.txtInitPwd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInitPwd.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtInitPwd.WaterMarkContensText = "";
            this.txtInitPwd.TextChanged += new System.EventHandler(this.txtInitPwd_TextChanged);
            this.txtInitPwd.MouseEnter += new System.EventHandler(this.txtInitPwd_MouseEnter);
            // 
            // grbUseOption
            // 
            this.grbUseOption.BackgroundColor = System.Drawing.Color.White;
            this.grbUseOption.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbUseOption.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbUseOption.BorderColor = System.Drawing.Color.Silver;
            this.grbUseOption.BorderThickness = 1F;
            this.grbUseOption.Controls.Add(this.chkSameUpperLower);
            this.grbUseOption.Controls.Add(this.chkFirstChange);
            this.grbUseOption.Controls.Add(this.lblWrongLimit);
            this.grbUseOption.Controls.Add(this.lblDayLimit);
            this.grbUseOption.Controls.Add(this.txtWrongLimit);
            this.grbUseOption.Controls.Add(this.txtDayLimit);
            this.grbUseOption.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbUseOption.GroupImage = null;
            this.grbUseOption.GroupTitle = "# 비밀번호 사용 옵션";
            this.grbUseOption.Location = new System.Drawing.Point(13, 3);
            this.grbUseOption.Name = "grbUseOption";
            this.grbUseOption.Padding = new System.Windows.Forms.Padding(20);
            this.grbUseOption.PaintGroupBox = false;
            this.grbUseOption.RoundCorners = 5;
            this.grbUseOption.ShadowColor = System.Drawing.Color.Silver;
            this.grbUseOption.ShadowControl = true;
            this.grbUseOption.ShadowThickness = 3;
            this.grbUseOption.Size = new System.Drawing.Size(338, 143);
            this.grbUseOption.TabIndex = 9;
            this.grbUseOption.MouseEnter += new System.EventHandler(this.ucSetPasswordOption_MouseEnter);
            // 
            // chkSameUpperLower
            // 
            this.chkSameUpperLower.AutoSize = true;
            this.chkSameUpperLower.BackColor = System.Drawing.Color.Transparent;
            this.chkSameUpperLower.Checked = false;
            this.chkSameUpperLower.CheckedImg = null;
            this.chkSameUpperLower.CheckText = "#영문 대소문자 구분 안함";
            this.chkSameUpperLower.Location = new System.Drawing.Point(28, 116);
            this.chkSameUpperLower.Name = "chkSameUpperLower";
            this.chkSameUpperLower.NotCheckedImg = null;
            this.chkSameUpperLower.Size = new System.Drawing.Size(165, 19);
            this.chkSameUpperLower.TabIndex = 2;
            this.chkSameUpperLower.CheckedChanged += new System.EventHandler(this.chkSameUpperLower_CheckedChanged);
            this.chkSameUpperLower.MouseEnter += new System.EventHandler(this.chkSameUpperLower_MouseEnter);
            // 
            // chkFirstChange
            // 
            this.chkFirstChange.AutoSize = true;
            this.chkFirstChange.BackColor = System.Drawing.Color.Transparent;
            this.chkFirstChange.Checked = false;
            this.chkFirstChange.CheckedImg = null;
            this.chkFirstChange.CheckText = "#비밀번호 사용 일 수";
            this.chkFirstChange.Location = new System.Drawing.Point(28, 92);
            this.chkFirstChange.Name = "chkFirstChange";
            this.chkFirstChange.NotCheckedImg = null;
            this.chkFirstChange.Size = new System.Drawing.Size(205, 19);
            this.chkFirstChange.TabIndex = 2;
            this.chkFirstChange.CheckedChanged += new System.EventHandler(this.chkFirstChange_CheckedChanged);
            this.chkFirstChange.MouseEnter += new System.EventHandler(this.chkFirstChange_MouseEnter);
            // 
            // lblWrongLimit
            // 
            this.lblWrongLimit.AutoSize = true;
            this.lblWrongLimit.Location = new System.Drawing.Point(26, 64);
            this.lblWrongLimit.Name = "lblWrongLimit";
            this.lblWrongLimit.Size = new System.Drawing.Size(123, 12);
            this.lblWrongLimit.TabIndex = 1;
            this.lblWrongLimit.Text = "#인증 실패 허용 횟 수";
            this.lblWrongLimit.MouseEnter += new System.EventHandler(this.txtWrongLimit_MouseEnter);
            // 
            // lblDayLimit
            // 
            this.lblDayLimit.AutoSize = true;
            this.lblDayLimit.Location = new System.Drawing.Point(26, 37);
            this.lblDayLimit.Name = "lblDayLimit";
            this.lblDayLimit.Size = new System.Drawing.Size(119, 12);
            this.lblDayLimit.TabIndex = 1;
            this.lblDayLimit.Text = "#비밀번호 사용 일 수";
            this.lblDayLimit.MouseEnter += new System.EventHandler(this.txtDayLimit_MouseEnter);
            // 
            // txtWrongLimit
            // 
            this.txtWrongLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtWrongLimit.ExceptChar = null;
            this.txtWrongLimit.Location = new System.Drawing.Point(223, 60);
            this.txtWrongLimit.MaxLength = 5;
            this.txtWrongLimit.Name = "txtWrongLimit";
            this.txtWrongLimit.Size = new System.Drawing.Size(100, 21);
            this.txtWrongLimit.TabIndex = 0;
            this.txtWrongLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWrongLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtWrongLimit.WaterMarkContensText = "";
            this.txtWrongLimit.TextChanged += new System.EventHandler(this.txtWrongLimit_TextChanged);
            this.txtWrongLimit.MouseEnter += new System.EventHandler(this.txtWrongLimit_MouseEnter);
            // 
            // txtDayLimit
            // 
            this.txtDayLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtDayLimit.ExceptChar = null;
            this.txtDayLimit.Location = new System.Drawing.Point(223, 33);
            this.txtDayLimit.MaxLength = 5;
            this.txtDayLimit.Name = "txtDayLimit";
            this.txtDayLimit.Size = new System.Drawing.Size(100, 21);
            this.txtDayLimit.TabIndex = 0;
            this.txtDayLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDayLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDayLimit.WaterMarkContensText = "";
            this.txtDayLimit.TextChanged += new System.EventHandler(this.txtDayLimit_TextChanged);
            this.txtDayLimit.MouseEnter += new System.EventHandler(this.txtDayLimit_MouseEnter);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 502);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(716, 50);
            this.lblMessage.TabIndex = 7;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // ucSetPasswordOption
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grbCreateOption);
            this.Controls.Add(this.grbInitOption);
            this.Controls.Add(this.grbUseOption);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucSetPasswordOption";
            this.Size = new System.Drawing.Size(716, 552);
            this.MouseEnter += new System.EventHandler(this.ucSetPasswordOption_MouseEnter);
            this.grbCreateOption.ResumeLayout(false);
            this.grbCreateOption.PerformLayout();
            this.grbCharOption.ResumeLayout(false);
            this.grbCharOption.PerformLayout();
            this.grbInitOption.ResumeLayout(false);
            this.grbInitOption.PerformLayout();
            this.grbUseOption.ResumeLayout(false);
            this.grbUseOption.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.GradationGroupBox grbUseOption;
        private unis.controls.CheckBoxEx chkSameUpperLower;
        private unis.controls.CheckBoxEx chkFirstChange;
        private System.Windows.Forms.Label lblWrongLimit;
        private System.Windows.Forms.Label lblDayLimit;
        private unis.controls.TextBoxEx txtWrongLimit;
        private unis.controls.TextBoxEx txtDayLimit;
        private unis.controls.GradationGroupBox grbCreateOption;
        private System.Windows.Forms.GroupBox grbCharOption;
        private unis.controls.CheckBoxEx chkIncludeUpper;
        private unis.controls.CheckBoxEx chkIncludeSymbol;
        private unis.controls.CheckBoxEx chkIncludeNumber;
        private unis.controls.CheckBoxEx chkIncludeLower;
        private unis.controls.CheckBoxEx chkNotAllowSameID;
        private unis.controls.CheckBoxEx chkNotAllowDuplPwd;
        private unis.controls.CheckBoxEx chkCharOption;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.Label lblLengthLimit;
        private unis.controls.CheckBoxEx chkNotAllowOldPwd;
        private unis.controls.TextBoxEx txtMaxLength;
        private unis.controls.TextBoxEx txtMinLength;
        private unis.controls.GradationGroupBox grbInitOption;
        private System.Windows.Forms.Label lblInitPwd;
        private unis.controls.TextBoxEx txtInitPwd;
        private System.Windows.Forms.ComboBox cbbInitMethod;
        private System.Windows.Forms.Label lblInitMethod;

    }
}
