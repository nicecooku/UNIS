namespace unis.presentation.view.setting
{
    partial class ucSetTNAOption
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
            this.txtMoneyDigit = new System.Windows.Forms.TextBox();
            this.cbbTimeShape = new System.Windows.Forms.ComboBox();
            this.txtMinuteDigit = new System.Windows.Forms.TextBox();
            this.cbbSumPeriodType = new System.Windows.Forms.ComboBox();
            this.txtSumStartDay = new unis.controls.TextBoxEx();
            this.dtpLastProc = new System.Windows.Forms.DateTimePicker();
            this.dtpLastSum = new System.Windows.Forms.DateTimePicker();
            this.lblMoneyDigit = new System.Windows.Forms.Label();
            this.lblTimeShape = new System.Windows.Forms.Label();
            this.lblMinuteDigit = new System.Windows.Forms.Label();
            this.lblSumPeriodType = new System.Windows.Forms.Label();
            this.lblSumStartDay = new System.Windows.Forms.Label();
            this.lblLastProcDate = new System.Windows.Forms.Label();
            this.lblLastSumDate = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.cbbSumStartDay = new System.Windows.Forms.ComboBox();
            this.txtAutoExecTime = new System.Windows.Forms.TextBox();
            this.grbSetNeis = new unis.controls.GradationGroupBox();
            this.btnSidoSavePath = new AeroButton();
            this.txtSidoSavePath = new System.Windows.Forms.TextBox();
            this.chkUseSido = new unis.controls.CheckBoxEx();
            this.chkUseSaeAll = new unis.controls.CheckBoxEx();
            this.btnNeisSavePath = new AeroButton();
            this.txtNeisSavePath = new System.Windows.Forms.TextBox();
            this.chkUseNeis = new unis.controls.CheckBoxEx();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.chkAutoExec = new unis.controls.CheckBoxEx();
            this.txtAlarmWeekTotal = new System.Windows.Forms.TextBox();
            this.lblAlarmWeekTotal = new System.Windows.Forms.Label();
            this.grbSetWeekAlarm = new unis.controls.GradationGroupBox();
            this.txtAlarmWeekExtra = new System.Windows.Forms.TextBox();
            this.lblAlarmWeekExtra = new System.Windows.Forms.Label();
            this.lblStartWeekDay = new System.Windows.Forms.Label();
            this.cbbStartWeekDay = new System.Windows.Forms.ComboBox();
            this.grbSetNeis.SuspendLayout();
            this.grbSetWeekAlarm.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtMoneyDigit
            // 
            this.txtMoneyDigit.Location = new System.Drawing.Point(200, 44);
            this.txtMoneyDigit.MaxLength = 1;
            this.txtMoneyDigit.Name = "txtMoneyDigit";
            this.txtMoneyDigit.Size = new System.Drawing.Size(121, 21);
            this.txtMoneyDigit.TabIndex = 1;
            this.txtMoneyDigit.TextChanged += new System.EventHandler(this.txtMoneyDigit_TextChanged);
            this.txtMoneyDigit.MouseEnter += new System.EventHandler(this.txtMoneyDigit_MouseEnter);
            // 
            // cbbTimeShape
            // 
            this.cbbTimeShape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTimeShape.FormattingEnabled = true;
            this.cbbTimeShape.Location = new System.Drawing.Point(200, 71);
            this.cbbTimeShape.Name = "cbbTimeShape";
            this.cbbTimeShape.Size = new System.Drawing.Size(121, 20);
            this.cbbTimeShape.TabIndex = 3;
            this.cbbTimeShape.SelectedIndexChanged += new System.EventHandler(this.cbbTimeShape_SelectedIndexChanged);
            this.cbbTimeShape.MouseEnter += new System.EventHandler(this.cbbTimeShape_MouseEnter);
            // 
            // txtMinuteDigit
            // 
            this.txtMinuteDigit.Location = new System.Drawing.Point(200, 97);
            this.txtMinuteDigit.MaxLength = 5;
            this.txtMinuteDigit.Name = "txtMinuteDigit";
            this.txtMinuteDigit.Size = new System.Drawing.Size(121, 21);
            this.txtMinuteDigit.TabIndex = 1;
            this.txtMinuteDigit.TextChanged += new System.EventHandler(this.txtMinuteDigit_TextChanged);
            this.txtMinuteDigit.MouseEnter += new System.EventHandler(this.txtMinuteDigit_MouseEnter);
            // 
            // cbbSumPeriodType
            // 
            this.cbbSumPeriodType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSumPeriodType.FormattingEnabled = true;
            this.cbbSumPeriodType.Location = new System.Drawing.Point(200, 124);
            this.cbbSumPeriodType.Name = "cbbSumPeriodType";
            this.cbbSumPeriodType.Size = new System.Drawing.Size(121, 20);
            this.cbbSumPeriodType.TabIndex = 3;
            this.cbbSumPeriodType.SelectedIndexChanged += new System.EventHandler(this.cbbSumPeriodType_SelectedIndexChanged);
            this.cbbSumPeriodType.MouseEnter += new System.EventHandler(this.cbbSumPeriodType_MouseEnter);
            // 
            // txtSumStartDay
            // 
            this.txtSumStartDay.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtSumStartDay.ExceptChar = null;
            this.txtSumStartDay.Location = new System.Drawing.Point(215, 151);
            this.txtSumStartDay.MaxLength = 2;
            this.txtSumStartDay.Name = "txtSumStartDay";
            this.txtSumStartDay.Size = new System.Drawing.Size(74, 21);
            this.txtSumStartDay.TabIndex = 1;
            this.txtSumStartDay.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSumStartDay.WaterMarkContensText = "";
            this.txtSumStartDay.TextChanged += new System.EventHandler(this.txtSumStartDay_TextChanged);
            this.txtSumStartDay.MouseEnter += new System.EventHandler(this.txtSumStartDay_MouseEnter);
            // 
            // dtpLastProc
            // 
            this.dtpLastProc.CustomFormat = "yyyy-MM-dd";
            this.dtpLastProc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLastProc.Location = new System.Drawing.Point(200, 180);
            this.dtpLastProc.Name = "dtpLastProc";
            this.dtpLastProc.Size = new System.Drawing.Size(121, 21);
            this.dtpLastProc.TabIndex = 4;
            this.dtpLastProc.ValueChanged += new System.EventHandler(this.dtpLastProc_ValueChanged);
            this.dtpLastProc.MouseEnter += new System.EventHandler(this.dtpLastProc_MouseEnter);
            // 
            // dtpLastSum
            // 
            this.dtpLastSum.CustomFormat = "yyyy-MM-dd";
            this.dtpLastSum.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLastSum.Location = new System.Drawing.Point(200, 207);
            this.dtpLastSum.Name = "dtpLastSum";
            this.dtpLastSum.Size = new System.Drawing.Size(121, 21);
            this.dtpLastSum.TabIndex = 4;
            this.dtpLastSum.ValueChanged += new System.EventHandler(this.dtpLastSum_ValueChanged);
            this.dtpLastSum.MouseEnter += new System.EventHandler(this.dtpLastSum_MouseEnter);
            // 
            // lblMoneyDigit
            // 
            this.lblMoneyDigit.AutoSize = true;
            this.lblMoneyDigit.Location = new System.Drawing.Point(19, 48);
            this.lblMoneyDigit.Name = "lblMoneyDigit";
            this.lblMoneyDigit.Size = new System.Drawing.Size(143, 12);
            this.lblMoneyDigit.TabIndex = 5;
            this.lblMoneyDigit.Text = "#금액 표시 소수점 자리수";
            // 
            // lblTimeShape
            // 
            this.lblTimeShape.AutoSize = true;
            this.lblTimeShape.Location = new System.Drawing.Point(19, 75);
            this.lblTimeShape.Name = "lblTimeShape";
            this.lblTimeShape.Size = new System.Drawing.Size(91, 12);
            this.lblTimeShape.TabIndex = 5;
            this.lblTimeShape.Text = "#시간 표시 소수";
            // 
            // lblMinuteDigit
            // 
            this.lblMinuteDigit.AutoSize = true;
            this.lblMinuteDigit.Location = new System.Drawing.Point(19, 101);
            this.lblMinuteDigit.Name = "lblMinuteDigit";
            this.lblMinuteDigit.Size = new System.Drawing.Size(143, 12);
            this.lblMinuteDigit.TabIndex = 5;
            this.lblMinuteDigit.Text = "#시간 표시 소수점 자리수";
            // 
            // lblSumPeriodType
            // 
            this.lblSumPeriodType.AutoSize = true;
            this.lblSumPeriodType.Location = new System.Drawing.Point(19, 128);
            this.lblSumPeriodType.Name = "lblSumPeriodType";
            this.lblSumPeriodType.Size = new System.Drawing.Size(91, 12);
            this.lblSumPeriodType.TabIndex = 5;
            this.lblSumPeriodType.Text = "#집계 기간 단위";
            // 
            // lblSumStartDay
            // 
            this.lblSumStartDay.AutoSize = true;
            this.lblSumStartDay.Location = new System.Drawing.Point(19, 154);
            this.lblSumStartDay.Name = "lblSumStartDay";
            this.lblSumStartDay.Size = new System.Drawing.Size(113, 12);
            this.lblSumStartDay.TabIndex = 5;
            this.lblSumStartDay.Text = "#집계 시작일 (요일)";
            // 
            // lblLastProcDate
            // 
            this.lblLastProcDate.AutoSize = true;
            this.lblLastProcDate.Location = new System.Drawing.Point(19, 184);
            this.lblLastProcDate.Name = "lblLastProcDate";
            this.lblLastProcDate.Size = new System.Drawing.Size(115, 12);
            this.lblLastProcDate.TabIndex = 5;
            this.lblLastProcDate.Text = "#마지막 근태 처리일";
            // 
            // lblLastSumDate
            // 
            this.lblLastSumDate.AutoSize = true;
            this.lblLastSumDate.Location = new System.Drawing.Point(19, 211);
            this.lblLastSumDate.Name = "lblLastSumDate";
            this.lblLastSumDate.Size = new System.Drawing.Size(115, 12);
            this.lblLastSumDate.TabIndex = 5;
            this.lblLastSumDate.Text = "#마지막 집계 처리일";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(295, 154);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(23, 12);
            this.lblDate.TabIndex = 5;
            this.lblDate.Text = "#일";
            // 
            // cbbSumStartDay
            // 
            this.cbbSumStartDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSumStartDay.FormattingEnabled = true;
            this.cbbSumStartDay.Location = new System.Drawing.Point(200, 151);
            this.cbbSumStartDay.Name = "cbbSumStartDay";
            this.cbbSumStartDay.Size = new System.Drawing.Size(121, 20);
            this.cbbSumStartDay.TabIndex = 3;
            this.cbbSumStartDay.SelectedIndexChanged += new System.EventHandler(this.cbbSumStartDay_SelectedIndexChanged);
            this.cbbSumStartDay.MouseEnter += new System.EventHandler(this.cbbSumStartDay_MouseEnter);
            // 
            // txtAutoExecTime
            // 
            this.txtAutoExecTime.Location = new System.Drawing.Point(200, 19);
            this.txtAutoExecTime.MaxLength = 6;
            this.txtAutoExecTime.Name = "txtAutoExecTime";
            this.txtAutoExecTime.Size = new System.Drawing.Size(121, 21);
            this.txtAutoExecTime.TabIndex = 7;
            this.txtAutoExecTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAutoExecTime.TextChanged += new System.EventHandler(this.txtAutoExecTime_TextChanged);
            this.txtAutoExecTime.MouseEnter += new System.EventHandler(this.txtAutoExecTime_MouseEnter);
            // 
            // grbSetNeis
            // 
            this.grbSetNeis.BackgroundColor = System.Drawing.Color.White;
            this.grbSetNeis.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetNeis.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetNeis.BorderColor = System.Drawing.Color.Silver;
            this.grbSetNeis.BorderThickness = 1F;
            this.grbSetNeis.Controls.Add(this.btnSidoSavePath);
            this.grbSetNeis.Controls.Add(this.txtSidoSavePath);
            this.grbSetNeis.Controls.Add(this.chkUseSido);
            this.grbSetNeis.Controls.Add(this.chkUseSaeAll);
            this.grbSetNeis.Controls.Add(this.btnNeisSavePath);
            this.grbSetNeis.Controls.Add(this.txtNeisSavePath);
            this.grbSetNeis.Controls.Add(this.chkUseNeis);
            this.grbSetNeis.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetNeis.GroupImage = null;
            this.grbSetNeis.GroupTitle = "#외부연동 설정";
            this.grbSetNeis.Location = new System.Drawing.Point(21, 249);
            this.grbSetNeis.Name = "grbSetNeis";
            this.grbSetNeis.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetNeis.PaintGroupBox = false;
            this.grbSetNeis.RoundCorners = 10;
            this.grbSetNeis.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetNeis.ShadowControl = false;
            this.grbSetNeis.ShadowThickness = 3;
            this.grbSetNeis.Size = new System.Drawing.Size(469, 187);
            this.grbSetNeis.TabIndex = 8;
            this.grbSetNeis.TabStop = false;
            // 
            // btnSidoSavePath
            // 
            this.btnSidoSavePath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnSidoSavePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnSidoSavePath.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSidoSavePath.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSidoSavePath.Location = new System.Drawing.Point(402, 156);
            this.btnSidoSavePath.Name = "btnSidoSavePath";
            this.btnSidoSavePath.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnSidoSavePath.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSidoSavePath.Size = new System.Drawing.Size(37, 23);
            this.btnSidoSavePath.TabIndex = 6;
            this.btnSidoSavePath.Text = "...";
            this.btnSidoSavePath.Click += new System.EventHandler(this.btnSidoSavePath_Click);
            // 
            // txtSidoSavePath
            // 
            this.txtSidoSavePath.Location = new System.Drawing.Point(19, 156);
            this.txtSidoSavePath.Name = "txtSidoSavePath";
            this.txtSidoSavePath.Size = new System.Drawing.Size(376, 21);
            this.txtSidoSavePath.TabIndex = 5;
            // 
            // chkUseSido
            // 
            this.chkUseSido.AutoSize = true;
            this.chkUseSido.BackColor = System.Drawing.Color.Transparent;
            this.chkUseSido.Checked = false;
            this.chkUseSido.CheckedImg = null;
            this.chkUseSido.CheckText = "#시도행정 연동 사용";
            this.chkUseSido.Location = new System.Drawing.Point(19, 132);
            this.chkUseSido.Name = "chkUseSido";
            this.chkUseSido.NotCheckedImg = null;
            this.chkUseSido.Size = new System.Drawing.Size(141, 18);
            this.chkUseSido.TabIndex = 4;
            this.chkUseSido.CheckedChanged += new System.EventHandler(this.chkUseSido_CheckedChanged);
            this.chkUseSido.MouseEnter += new System.EventHandler(this.chkUseSido_MouseEnter);
            // 
            // chkUseSaeAll
            // 
            this.chkUseSaeAll.AutoSize = true;
            this.chkUseSaeAll.BackColor = System.Drawing.Color.Transparent;
            this.chkUseSaeAll.Checked = false;
            this.chkUseSaeAll.CheckedImg = null;
            this.chkUseSaeAll.CheckText = "#새올 연동 사용";
            this.chkUseSaeAll.Location = new System.Drawing.Point(19, 92);
            this.chkUseSaeAll.Name = "chkUseSaeAll";
            this.chkUseSaeAll.NotCheckedImg = null;
            this.chkUseSaeAll.Size = new System.Drawing.Size(141, 18);
            this.chkUseSaeAll.TabIndex = 3;
            this.chkUseSaeAll.CheckedChanged += new System.EventHandler(this.chkUseSaeAll_CheckedChanged);
            this.chkUseSaeAll.MouseEnter += new System.EventHandler(this.chkUseSaeAll_MouseEnter);
            // 
            // btnNeisSavePath
            // 
            this.btnNeisSavePath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.btnNeisSavePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnNeisSavePath.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNeisSavePath.InnerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNeisSavePath.Location = new System.Drawing.Point(402, 53);
            this.btnNeisSavePath.Name = "btnNeisSavePath";
            this.btnNeisSavePath.OuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.btnNeisSavePath.ShineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnNeisSavePath.Size = new System.Drawing.Size(37, 23);
            this.btnNeisSavePath.TabIndex = 2;
            this.btnNeisSavePath.Text = "...";
            this.btnNeisSavePath.Click += new System.EventHandler(this.btnNeisSavePath_Click);
            // 
            // txtNeisSavePath
            // 
            this.txtNeisSavePath.Location = new System.Drawing.Point(19, 53);
            this.txtNeisSavePath.Name = "txtNeisSavePath";
            this.txtNeisSavePath.Size = new System.Drawing.Size(376, 21);
            this.txtNeisSavePath.TabIndex = 1;
            this.txtNeisSavePath.TextChanged += new System.EventHandler(this.txtNeisSavePath_TextChanged);
            // 
            // chkUseNeis
            // 
            this.chkUseNeis.AutoSize = true;
            this.chkUseNeis.BackColor = System.Drawing.Color.Transparent;
            this.chkUseNeis.Checked = false;
            this.chkUseNeis.CheckedImg = null;
            this.chkUseNeis.CheckText = "#Neis 연동 사용";
            this.chkUseNeis.Location = new System.Drawing.Point(19, 29);
            this.chkUseNeis.Name = "chkUseNeis";
            this.chkUseNeis.NotCheckedImg = null;
            this.chkUseNeis.Size = new System.Drawing.Size(141, 18);
            this.chkUseNeis.TabIndex = 0;
            this.chkUseNeis.CheckedChanged += new System.EventHandler(this.chkUseNeis_CheckedChanged);
            this.chkUseNeis.MouseEnter += new System.EventHandler(this.chkUseNeis_MouseEnter);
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
            // chkAutoExec
            // 
            this.chkAutoExec.AutoSize = true;
            this.chkAutoExec.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoExec.Checked = false;
            this.chkAutoExec.CheckedImg = null;
            this.chkAutoExec.CheckText = "#자동 근태 처리 설정";
            this.chkAutoExec.Location = new System.Drawing.Point(21, 20);
            this.chkAutoExec.Name = "chkAutoExec";
            this.chkAutoExec.NotCheckedImg = null;
            this.chkAutoExec.Size = new System.Drawing.Size(141, 18);
            this.chkAutoExec.TabIndex = 0;
            this.chkAutoExec.CheckedChanged += new System.EventHandler(this.chkAutoExec_CheckedChanged);
            this.chkAutoExec.MouseEnter += new System.EventHandler(this.chkAutoExec_MouseEnter);
            // 
            // txtAlarmWeekTotal
            // 
            this.txtAlarmWeekTotal.Location = new System.Drawing.Point(179, 59);
            this.txtAlarmWeekTotal.MaxLength = 5;
            this.txtAlarmWeekTotal.Name = "txtAlarmWeekTotal";
            this.txtAlarmWeekTotal.Size = new System.Drawing.Size(121, 21);
            this.txtAlarmWeekTotal.TabIndex = 18;
            this.txtAlarmWeekTotal.TextChanged += new System.EventHandler(this.txtAlarmWeekTotal_TextChanged);
            // 
            // lblAlarmWeekTotal
            // 
            this.lblAlarmWeekTotal.AutoSize = true;
            this.lblAlarmWeekTotal.Location = new System.Drawing.Point(13, 62);
            this.lblAlarmWeekTotal.Name = "lblAlarmWeekTotal";
            this.lblAlarmWeekTotal.Size = new System.Drawing.Size(139, 12);
            this.lblAlarmWeekTotal.TabIndex = 17;
            this.lblAlarmWeekTotal.Text = "#전체근무 경고기준 시간";
            // 
            // grbSetWeekAlarm
            // 
            this.grbSetWeekAlarm.BackgroundColor = System.Drawing.Color.White;
            this.grbSetWeekAlarm.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSetWeekAlarm.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSetWeekAlarm.BorderColor = System.Drawing.Color.Silver;
            this.grbSetWeekAlarm.BorderThickness = 1F;
            this.grbSetWeekAlarm.Controls.Add(this.txtAlarmWeekExtra);
            this.grbSetWeekAlarm.Controls.Add(this.lblAlarmWeekExtra);
            this.grbSetWeekAlarm.Controls.Add(this.lblStartWeekDay);
            this.grbSetWeekAlarm.Controls.Add(this.txtAlarmWeekTotal);
            this.grbSetWeekAlarm.Controls.Add(this.lblAlarmWeekTotal);
            this.grbSetWeekAlarm.Controls.Add(this.cbbStartWeekDay);
            this.grbSetWeekAlarm.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSetWeekAlarm.GroupImage = null;
            this.grbSetWeekAlarm.GroupTitle = "#주간 근무시간 경고기준";
            this.grbSetWeekAlarm.Location = new System.Drawing.Point(341, 18);
            this.grbSetWeekAlarm.Name = "grbSetWeekAlarm";
            this.grbSetWeekAlarm.Padding = new System.Windows.Forms.Padding(20);
            this.grbSetWeekAlarm.PaintGroupBox = false;
            this.grbSetWeekAlarm.RoundCorners = 10;
            this.grbSetWeekAlarm.ShadowColor = System.Drawing.Color.Silver;
            this.grbSetWeekAlarm.ShadowControl = false;
            this.grbSetWeekAlarm.ShadowThickness = 3;
            this.grbSetWeekAlarm.Size = new System.Drawing.Size(323, 122);
            this.grbSetWeekAlarm.TabIndex = 19;
            this.grbSetWeekAlarm.TabStop = false;
            // 
            // txtAlarmWeekExtra
            // 
            this.txtAlarmWeekExtra.Location = new System.Drawing.Point(179, 85);
            this.txtAlarmWeekExtra.MaxLength = 5;
            this.txtAlarmWeekExtra.Name = "txtAlarmWeekExtra";
            this.txtAlarmWeekExtra.Size = new System.Drawing.Size(121, 21);
            this.txtAlarmWeekExtra.TabIndex = 20;
            this.txtAlarmWeekExtra.TextChanged += new System.EventHandler(this.txtAlarmWeekExtra_TextChanged);
            // 
            // lblAlarmWeekExtra
            // 
            this.lblAlarmWeekExtra.AutoSize = true;
            this.lblAlarmWeekExtra.Location = new System.Drawing.Point(13, 88);
            this.lblAlarmWeekExtra.Name = "lblAlarmWeekExtra";
            this.lblAlarmWeekExtra.Size = new System.Drawing.Size(139, 12);
            this.lblAlarmWeekExtra.TabIndex = 19;
            this.lblAlarmWeekExtra.Text = "#초과근무 경고기준 시간";
            // 
            // lblStartWeekDay
            // 
            this.lblStartWeekDay.AutoSize = true;
            this.lblStartWeekDay.Location = new System.Drawing.Point(13, 37);
            this.lblStartWeekDay.Name = "lblStartWeekDay";
            this.lblStartWeekDay.Size = new System.Drawing.Size(141, 12);
            this.lblStartWeekDay.TabIndex = 14;
            this.lblStartWeekDay.Text = "#주간 출력 시작일 (요일)";
            // 
            // cbbStartWeekDay
            // 
            this.cbbStartWeekDay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbStartWeekDay.FormattingEnabled = true;
            this.cbbStartWeekDay.Location = new System.Drawing.Point(179, 33);
            this.cbbStartWeekDay.Name = "cbbStartWeekDay";
            this.cbbStartWeekDay.Size = new System.Drawing.Size(121, 20);
            this.cbbStartWeekDay.TabIndex = 13;
            this.cbbStartWeekDay.SelectedIndexChanged += new System.EventHandler(this.cbbStartWeekDay_SelectedIndexChanged);
            // 
            // ucSetTNAOption
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.grbSetWeekAlarm);
            this.Controls.Add(this.grbSetNeis);
            this.Controls.Add(this.txtAutoExecTime);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblLastSumDate);
            this.Controls.Add(this.lblLastProcDate);
            this.Controls.Add(this.chkAutoExec);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblSumStartDay);
            this.Controls.Add(this.txtMoneyDigit);
            this.Controls.Add(this.lblSumPeriodType);
            this.Controls.Add(this.txtMinuteDigit);
            this.Controls.Add(this.lblMinuteDigit);
            this.Controls.Add(this.txtSumStartDay);
            this.Controls.Add(this.lblTimeShape);
            this.Controls.Add(this.lblMoneyDigit);
            this.Controls.Add(this.cbbTimeShape);
            this.Controls.Add(this.dtpLastSum);
            this.Controls.Add(this.cbbSumStartDay);
            this.Controls.Add(this.cbbSumPeriodType);
            this.Controls.Add(this.dtpLastProc);
            this.Name = "ucSetTNAOption";
            this.Size = new System.Drawing.Size(690, 570);
            this.MouseEnter += new System.EventHandler(this.ucSetTNAOption_MouseEnter);
            this.grbSetNeis.ResumeLayout(false);
            this.grbSetNeis.PerformLayout();
            this.grbSetWeekAlarm.ResumeLayout(false);
            this.grbSetWeekAlarm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLastSumDate;
        private System.Windows.Forms.Label lblLastProcDate;
        private System.Windows.Forms.Label lblSumStartDay;
        private System.Windows.Forms.Label lblSumPeriodType;
        private System.Windows.Forms.Label lblMinuteDigit;
        private System.Windows.Forms.Label lblTimeShape;
        private System.Windows.Forms.Label lblMoneyDigit;
        public System.Windows.Forms.DateTimePicker dtpLastSum;
        public System.Windows.Forms.DateTimePicker dtpLastProc;
        private System.Windows.Forms.ComboBox cbbSumPeriodType;
        private System.Windows.Forms.ComboBox cbbTimeShape;
        private unis.controls.TextBoxEx txtSumStartDay;
        private System.Windows.Forms.TextBox txtMinuteDigit;
        private System.Windows.Forms.TextBox txtMoneyDigit;
        private unis.controls.CheckBoxEx chkAutoExec;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cbbSumStartDay;
        private unis.controls.RibbonLabel lblMessage;
        private System.Windows.Forms.TextBox txtAutoExecTime;
        private unis.controls.GradationGroupBox grbSetNeis;
        private AeroButton btnNeisSavePath;
        private System.Windows.Forms.TextBox txtNeisSavePath;
        private unis.controls.CheckBoxEx chkUseNeis;
        private System.Windows.Forms.TextBox txtAlarmWeekTotal;
        private System.Windows.Forms.Label lblAlarmWeekTotal;
        private unis.controls.GradationGroupBox grbSetWeekAlarm;
        private System.Windows.Forms.TextBox txtAlarmWeekExtra;
        private System.Windows.Forms.Label lblAlarmWeekExtra;
        private System.Windows.Forms.Label lblStartWeekDay;
        private System.Windows.Forms.ComboBox cbbStartWeekDay;
        private unis.controls.CheckBoxEx chkUseSaeAll;
        private AeroButton btnSidoSavePath;
        private System.Windows.Forms.TextBox txtSidoSavePath;
        private controls.CheckBoxEx chkUseSido;
    }
}
