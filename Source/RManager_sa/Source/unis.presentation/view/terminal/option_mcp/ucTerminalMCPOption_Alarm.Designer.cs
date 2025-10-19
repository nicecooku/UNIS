namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Alarm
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
            this.btnDelete = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnAdd = new unis.controls.ColorButton();
            this.lblSecond = new System.Windows.Forms.Label();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblHour = new System.Windows.Forms.Label();
            this.chkFri = new unis.controls.CheckBoxEx();
            this.chkSat = new unis.controls.CheckBoxEx();
            this.txtContents = new System.Windows.Forms.TextBox();
            this.chkThu = new unis.controls.CheckBoxEx();
            this.chkWed = new unis.controls.CheckBoxEx();
            this.chkTue = new unis.controls.CheckBoxEx();
            this.chkMon = new unis.controls.CheckBoxEx();
            this.chkHol = new unis.controls.CheckBoxEx();
            this.chkSun = new unis.controls.CheckBoxEx();
            this.lblSetting = new System.Windows.Forms.Label();
            this.lblContents = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblSetTime = new System.Windows.Forms.Label();
            this.nudMinute = new System.Windows.Forms.NumericUpDown();
            this.nudSecond = new System.Windows.Forms.NumericUpDown();
            this.nudHour = new System.Windows.Forms.NumericUpDown();
            this.lsvAlarm = new System.Windows.Forms.ListView();
            this.col_alTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_duTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_content = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnImport = new unis.controls.ColorButton();
            this.btnSaveFile = new unis.controls.ColorButton();
            this.grbInput = new unis.controls.GradationGroupBox();
            this.cbbSetting = new unis.controls.CustomComboBox();
            this.lblAutoDisArm = new System.Windows.Forms.Label();
            this.lblAutoArm = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.chkOutput8 = new unis.controls.CheckBoxEx();
            this.chkOutput4 = new unis.controls.CheckBoxEx();
            this.chkOutput7 = new unis.controls.CheckBoxEx();
            this.chkOutput3 = new unis.controls.CheckBoxEx();
            this.chkAutoDisArm4 = new unis.controls.CheckBoxEx();
            this.chkAutoDisArm3 = new unis.controls.CheckBoxEx();
            this.chkOutput6 = new unis.controls.CheckBoxEx();
            this.chkOutput2 = new unis.controls.CheckBoxEx();
            this.chkAutoArm4 = new unis.controls.CheckBoxEx();
            this.chkAutoDisArm2 = new unis.controls.CheckBoxEx();
            this.chkOutput5 = new unis.controls.CheckBoxEx();
            this.chkOutput1 = new unis.controls.CheckBoxEx();
            this.chkAutoArm3 = new unis.controls.CheckBoxEx();
            this.chkAutoDisArm1 = new unis.controls.CheckBoxEx();
            this.chkAutoArm2 = new unis.controls.CheckBoxEx();
            this.chkAutoArm1 = new unis.controls.CheckBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinute)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSecond)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHour)).BeginInit();
            this.grbInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(99)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(99)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(109)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(284, 306);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 27);
            this.btnDelete.TabIndex = 32;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnModify
            // 
            this.btnModify.AccessibleDescription = "";
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.Location = new System.Drawing.Point(203, 306);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(75, 27);
            this.btnModify.TabIndex = 32;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleDescription = "";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonText = "#추가";
            this.btnAdd.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAdd.Location = new System.Drawing.Point(122, 306);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 27);
            this.btnAdd.TabIndex = 32;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblSecond
            // 
            this.lblSecond.AutoSize = true;
            this.lblSecond.Location = new System.Drawing.Point(150, 148);
            this.lblSecond.Name = "lblSecond";
            this.lblSecond.Size = new System.Drawing.Size(23, 12);
            this.lblSecond.TabIndex = 6;
            this.lblSecond.Text = "#초";
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(246, 33);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(23, 12);
            this.lblMin.TabIndex = 6;
            this.lblMin.Text = "#분";
            // 
            // lblHour
            // 
            this.lblHour.AutoSize = true;
            this.lblHour.Location = new System.Drawing.Point(153, 33);
            this.lblHour.Name = "lblHour";
            this.lblHour.Size = new System.Drawing.Size(23, 12);
            this.lblHour.TabIndex = 6;
            this.lblHour.Text = "#시";
            // 
            // chkFri
            // 
            this.chkFri.AutoSize = true;
            this.chkFri.BackColor = System.Drawing.Color.Transparent;
            this.chkFri.Checked = false;
            this.chkFri.CheckedImg = null;
            this.chkFri.CheckText = "#금";
            this.chkFri.ForeColor = System.Drawing.Color.Black;
            this.chkFri.Location = new System.Drawing.Point(317, 102);
            this.chkFri.Name = "chkFri";
            this.chkFri.NotCheckedImg = null;
            this.chkFri.Size = new System.Drawing.Size(45, 19);
            this.chkFri.TabIndex = 3;
            // 
            // chkSat
            // 
            this.chkSat.AutoSize = true;
            this.chkSat.BackColor = System.Drawing.Color.Transparent;
            this.chkSat.Checked = false;
            this.chkSat.CheckedImg = null;
            this.chkSat.CheckText = "#토";
            this.chkSat.ForeColor = System.Drawing.Color.Black;
            this.chkSat.Location = new System.Drawing.Point(378, 102);
            this.chkSat.Name = "chkSat";
            this.chkSat.NotCheckedImg = null;
            this.chkSat.Size = new System.Drawing.Size(45, 19);
            this.chkSat.TabIndex = 3;
            // 
            // txtContents
            // 
            this.txtContents.Location = new System.Drawing.Point(94, 270);
            this.txtContents.MaxLength = 30;
            this.txtContents.Name = "txtContents";
            this.txtContents.Size = new System.Drawing.Size(265, 21);
            this.txtContents.TabIndex = 4;
            // 
            // chkThu
            // 
            this.chkThu.AutoSize = true;
            this.chkThu.BackColor = System.Drawing.Color.Transparent;
            this.chkThu.Checked = false;
            this.chkThu.CheckedImg = null;
            this.chkThu.CheckText = "#목";
            this.chkThu.ForeColor = System.Drawing.Color.Black;
            this.chkThu.Location = new System.Drawing.Point(256, 102);
            this.chkThu.Name = "chkThu";
            this.chkThu.NotCheckedImg = null;
            this.chkThu.Size = new System.Drawing.Size(45, 19);
            this.chkThu.TabIndex = 3;
            // 
            // chkWed
            // 
            this.chkWed.AutoSize = true;
            this.chkWed.BackColor = System.Drawing.Color.Transparent;
            this.chkWed.Checked = false;
            this.chkWed.CheckedImg = null;
            this.chkWed.CheckText = "#수";
            this.chkWed.ForeColor = System.Drawing.Color.Black;
            this.chkWed.Location = new System.Drawing.Point(195, 102);
            this.chkWed.Name = "chkWed";
            this.chkWed.NotCheckedImg = null;
            this.chkWed.Size = new System.Drawing.Size(45, 19);
            this.chkWed.TabIndex = 3;
            // 
            // chkTue
            // 
            this.chkTue.AutoSize = true;
            this.chkTue.BackColor = System.Drawing.Color.Transparent;
            this.chkTue.Checked = false;
            this.chkTue.CheckedImg = null;
            this.chkTue.CheckText = "#화";
            this.chkTue.ForeColor = System.Drawing.Color.Black;
            this.chkTue.Location = new System.Drawing.Point(134, 102);
            this.chkTue.Name = "chkTue";
            this.chkTue.NotCheckedImg = null;
            this.chkTue.Size = new System.Drawing.Size(45, 19);
            this.chkTue.TabIndex = 3;
            // 
            // chkMon
            // 
            this.chkMon.AutoSize = true;
            this.chkMon.BackColor = System.Drawing.Color.Transparent;
            this.chkMon.Checked = false;
            this.chkMon.CheckedImg = null;
            this.chkMon.CheckText = "#월";
            this.chkMon.ForeColor = System.Drawing.Color.Black;
            this.chkMon.Location = new System.Drawing.Point(73, 102);
            this.chkMon.Name = "chkMon";
            this.chkMon.NotCheckedImg = null;
            this.chkMon.Size = new System.Drawing.Size(45, 19);
            this.chkMon.TabIndex = 3;
            // 
            // chkHol
            // 
            this.chkHol.AutoSize = true;
            this.chkHol.BackColor = System.Drawing.Color.Transparent;
            this.chkHol.Checked = false;
            this.chkHol.CheckedImg = null;
            this.chkHol.CheckText = "#공휴일 제외";
            this.chkHol.ForeColor = System.Drawing.Color.Black;
            this.chkHol.Location = new System.Drawing.Point(11, 124);
            this.chkHol.Name = "chkHol";
            this.chkHol.NotCheckedImg = null;
            this.chkHol.Size = new System.Drawing.Size(228, 19);
            this.chkHol.TabIndex = 3;
            // 
            // chkSun
            // 
            this.chkSun.AutoSize = true;
            this.chkSun.BackColor = System.Drawing.Color.Transparent;
            this.chkSun.Checked = false;
            this.chkSun.CheckedImg = null;
            this.chkSun.CheckText = "#일";
            this.chkSun.ForeColor = System.Drawing.Color.Black;
            this.chkSun.Location = new System.Drawing.Point(11, 102);
            this.chkSun.Name = "chkSun";
            this.chkSun.NotCheckedImg = null;
            this.chkSun.Size = new System.Drawing.Size(45, 19);
            this.chkSun.TabIndex = 3;
            // 
            // lblSetting
            // 
            this.lblSetting.AutoSize = true;
            this.lblSetting.ForeColor = System.Drawing.Color.Black;
            this.lblSetting.Location = new System.Drawing.Point(9, 64);
            this.lblSetting.Name = "lblSetting";
            this.lblSetting.Size = new System.Drawing.Size(35, 12);
            this.lblSetting.TabIndex = 2;
            this.lblSetting.Text = "#설정";
            // 
            // lblContents
            // 
            this.lblContents.AutoSize = true;
            this.lblContents.ForeColor = System.Drawing.Color.Black;
            this.lblContents.Location = new System.Drawing.Point(9, 274);
            this.lblContents.Name = "lblContents";
            this.lblContents.Size = new System.Drawing.Size(35, 12);
            this.lblContents.TabIndex = 2;
            this.lblContents.Text = "#내용";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.ForeColor = System.Drawing.Color.Black;
            this.lblDuration.Location = new System.Drawing.Point(9, 150);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(63, 12);
            this.lblDuration.TabIndex = 2;
            this.lblDuration.Text = "#지속 시간";
            // 
            // lblSetTime
            // 
            this.lblSetTime.AutoSize = true;
            this.lblSetTime.ForeColor = System.Drawing.Color.Black;
            this.lblSetTime.Location = new System.Drawing.Point(9, 33);
            this.lblSetTime.Name = "lblSetTime";
            this.lblSetTime.Size = new System.Drawing.Size(59, 12);
            this.lblSetTime.TabIndex = 2;
            this.lblSetTime.Text = "#알람시간";
            // 
            // nudMinute
            // 
            this.nudMinute.Location = new System.Drawing.Point(190, 31);
            this.nudMinute.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinute.Name = "nudMinute";
            this.nudMinute.Size = new System.Drawing.Size(50, 21);
            this.nudMinute.TabIndex = 0;
            // 
            // nudSecond
            // 
            this.nudSecond.Location = new System.Drawing.Point(94, 146);
            this.nudSecond.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.nudSecond.Name = "nudSecond";
            this.nudSecond.Size = new System.Drawing.Size(50, 21);
            this.nudSecond.TabIndex = 0;
            // 
            // nudHour
            // 
            this.nudHour.Location = new System.Drawing.Point(94, 31);
            this.nudHour.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.nudHour.Name = "nudHour";
            this.nudHour.Size = new System.Drawing.Size(50, 21);
            this.nudHour.TabIndex = 0;
            // 
            // lsvAlarm
            // 
            this.lsvAlarm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsvAlarm.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_alTime,
            this.col_duTime,
            this.col_content});
            this.lsvAlarm.FullRowSelect = true;
            this.lsvAlarm.GridLines = true;
            this.lsvAlarm.Location = new System.Drawing.Point(487, 20);
            this.lsvAlarm.Name = "lsvAlarm";
            this.lsvAlarm.Size = new System.Drawing.Size(308, 291);
            this.lsvAlarm.TabIndex = 1;
            this.lsvAlarm.UseCompatibleStateImageBehavior = false;
            this.lsvAlarm.View = System.Windows.Forms.View.Details;
            this.lsvAlarm.SelectedIndexChanged += new System.EventHandler(this.lsvAlarm_SelectedIndexChanged);
            this.lsvAlarm.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvAlarm_MouseClick);
            // 
            // col_alTime
            // 
            this.col_alTime.Width = 73;
            // 
            // col_duTime
            // 
            this.col_duTime.Width = 78;
            // 
            // col_content
            // 
            this.col_content.Width = 112;
            // 
            // btnImport
            // 
            this.btnImport.AccessibleDescription = "";
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnImport.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnImport.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnImport.ButtonText = "#가져오기";
            this.btnImport.ButtonTextColor = System.Drawing.Color.White;
            this.btnImport.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnImport.Location = new System.Drawing.Point(487, 317);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(85, 27);
            this.btnImport.TabIndex = 32;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.AccessibleDescription = "";
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnSaveFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnSaveFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnSaveFile.ButtonText = "#파일 저장";
            this.btnSaveFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveFile.Location = new System.Drawing.Point(578, 317);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(85, 27);
            this.btnSaveFile.TabIndex = 32;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // grbInput
            // 
            this.grbInput.BackgroundColor = System.Drawing.Color.White;
            this.grbInput.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbInput.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbInput.BorderColor = System.Drawing.Color.Silver;
            this.grbInput.BorderThickness = 1F;
            this.grbInput.Controls.Add(this.cbbSetting);
            this.grbInput.Controls.Add(this.btnDelete);
            this.grbInput.Controls.Add(this.lblSetTime);
            this.grbInput.Controls.Add(this.btnModify);
            this.grbInput.Controls.Add(this.nudHour);
            this.grbInput.Controls.Add(this.btnAdd);
            this.grbInput.Controls.Add(this.nudSecond);
            this.grbInput.Controls.Add(this.lblSecond);
            this.grbInput.Controls.Add(this.nudMinute);
            this.grbInput.Controls.Add(this.lblMin);
            this.grbInput.Controls.Add(this.lblHour);
            this.grbInput.Controls.Add(this.lblAutoDisArm);
            this.grbInput.Controls.Add(this.lblAutoArm);
            this.grbInput.Controls.Add(this.lblDuration);
            this.grbInput.Controls.Add(this.chkFri);
            this.grbInput.Controls.Add(this.lblOutput);
            this.grbInput.Controls.Add(this.lblContents);
            this.grbInput.Controls.Add(this.chkSat);
            this.grbInput.Controls.Add(this.lblSetting);
            this.grbInput.Controls.Add(this.txtContents);
            this.grbInput.Controls.Add(this.chkOutput8);
            this.grbInput.Controls.Add(this.chkOutput4);
            this.grbInput.Controls.Add(this.chkOutput7);
            this.grbInput.Controls.Add(this.chkOutput3);
            this.grbInput.Controls.Add(this.chkAutoDisArm4);
            this.grbInput.Controls.Add(this.chkAutoDisArm3);
            this.grbInput.Controls.Add(this.chkOutput6);
            this.grbInput.Controls.Add(this.chkOutput2);
            this.grbInput.Controls.Add(this.chkAutoArm4);
            this.grbInput.Controls.Add(this.chkAutoDisArm2);
            this.grbInput.Controls.Add(this.chkOutput5);
            this.grbInput.Controls.Add(this.chkOutput1);
            this.grbInput.Controls.Add(this.chkAutoArm3);
            this.grbInput.Controls.Add(this.chkAutoDisArm1);
            this.grbInput.Controls.Add(this.chkAutoArm2);
            this.grbInput.Controls.Add(this.chkAutoArm1);
            this.grbInput.Controls.Add(this.chkSun);
            this.grbInput.Controls.Add(this.chkThu);
            this.grbInput.Controls.Add(this.chkHol);
            this.grbInput.Controls.Add(this.chkWed);
            this.grbInput.Controls.Add(this.chkMon);
            this.grbInput.Controls.Add(this.chkTue);
            this.grbInput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInput.GroupImage = null;
            this.grbInput.GroupTitle = "Input";
            this.grbInput.Location = new System.Drawing.Point(5, 10);
            this.grbInput.Name = "grbInput";
            this.grbInput.Padding = new System.Windows.Forms.Padding(20);
            this.grbInput.PaintGroupBox = false;
            this.grbInput.RoundCorners = 1;
            this.grbInput.ShadowColor = System.Drawing.Color.Silver;
            this.grbInput.ShadowControl = false;
            this.grbInput.ShadowThickness = 3;
            this.grbInput.Size = new System.Drawing.Size(472, 350);
            this.grbInput.TabIndex = 33;
            // 
            // cbbSetting
            // 
            this.cbbSetting.BackColor = System.Drawing.Color.White;
            this.cbbSetting.CheckText = "";
            this.cbbSetting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSetting.Location = new System.Drawing.Point(94, 58);
            this.cbbSetting.Name = "cbbSetting";
            this.cbbSetting.SelectedIndex = -1;
            this.cbbSetting.Size = new System.Drawing.Size(145, 21);
            this.cbbSetting.TabIndex = 34;
            this.cbbSetting.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbSetting.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbSetting_SelectedIndexChanged);
            // 
            // lblAutoDisArm
            // 
            this.lblAutoDisArm.AutoSize = true;
            this.lblAutoDisArm.ForeColor = System.Drawing.Color.Black;
            this.lblAutoDisArm.Location = new System.Drawing.Point(9, 209);
            this.lblAutoDisArm.Name = "lblAutoDisArm";
            this.lblAutoDisArm.Size = new System.Drawing.Size(127, 12);
            this.lblAutoDisArm.TabIndex = 2;
            this.lblAutoDisArm.Text = "#자동 셋트해제 파티션";
            // 
            // lblAutoArm
            // 
            this.lblAutoArm.AutoSize = true;
            this.lblAutoArm.ForeColor = System.Drawing.Color.Black;
            this.lblAutoArm.Location = new System.Drawing.Point(9, 185);
            this.lblAutoArm.Name = "lblAutoArm";
            this.lblAutoArm.Size = new System.Drawing.Size(127, 12);
            this.lblAutoArm.TabIndex = 2;
            this.lblAutoArm.Text = "#자동 셋트설정 파티션";
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.ForeColor = System.Drawing.Color.Black;
            this.lblOutput.Location = new System.Drawing.Point(9, 234);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(35, 12);
            this.lblOutput.TabIndex = 2;
            this.lblOutput.Text = "#출력";
            // 
            // chkOutput8
            // 
            this.chkOutput8.AutoSize = true;
            this.chkOutput8.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput8.Checked = false;
            this.chkOutput8.CheckedImg = null;
            this.chkOutput8.CheckText = "8";
            this.chkOutput8.ForeColor = System.Drawing.Color.Black;
            this.chkOutput8.Location = new System.Drawing.Point(433, 232);
            this.chkOutput8.Name = "chkOutput8";
            this.chkOutput8.NotCheckedImg = null;
            this.chkOutput8.Size = new System.Drawing.Size(36, 19);
            this.chkOutput8.TabIndex = 3;
            // 
            // chkOutput4
            // 
            this.chkOutput4.AutoSize = true;
            this.chkOutput4.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput4.Checked = false;
            this.chkOutput4.CheckedImg = null;
            this.chkOutput4.CheckText = "4";
            this.chkOutput4.ForeColor = System.Drawing.Color.Black;
            this.chkOutput4.Location = new System.Drawing.Point(277, 232);
            this.chkOutput4.Name = "chkOutput4";
            this.chkOutput4.NotCheckedImg = null;
            this.chkOutput4.Size = new System.Drawing.Size(33, 19);
            this.chkOutput4.TabIndex = 3;
            // 
            // chkOutput7
            // 
            this.chkOutput7.AutoSize = true;
            this.chkOutput7.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput7.Checked = false;
            this.chkOutput7.CheckedImg = null;
            this.chkOutput7.CheckText = "7";
            this.chkOutput7.ForeColor = System.Drawing.Color.Black;
            this.chkOutput7.Location = new System.Drawing.Point(395, 232);
            this.chkOutput7.Name = "chkOutput7";
            this.chkOutput7.NotCheckedImg = null;
            this.chkOutput7.Size = new System.Drawing.Size(33, 19);
            this.chkOutput7.TabIndex = 3;
            // 
            // chkOutput3
            // 
            this.chkOutput3.AutoSize = true;
            this.chkOutput3.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput3.Checked = false;
            this.chkOutput3.CheckedImg = null;
            this.chkOutput3.CheckText = "3";
            this.chkOutput3.ForeColor = System.Drawing.Color.Black;
            this.chkOutput3.Location = new System.Drawing.Point(235, 232);
            this.chkOutput3.Name = "chkOutput3";
            this.chkOutput3.NotCheckedImg = null;
            this.chkOutput3.Size = new System.Drawing.Size(33, 19);
            this.chkOutput3.TabIndex = 3;
            // 
            // chkAutoDisArm4
            // 
            this.chkAutoDisArm4.AutoSize = true;
            this.chkAutoDisArm4.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoDisArm4.Checked = false;
            this.chkAutoDisArm4.CheckedImg = null;
            this.chkAutoDisArm4.CheckText = "4";
            this.chkAutoDisArm4.ForeColor = System.Drawing.Color.Black;
            this.chkAutoDisArm4.Location = new System.Drawing.Point(277, 207);
            this.chkAutoDisArm4.Name = "chkAutoDisArm4";
            this.chkAutoDisArm4.NotCheckedImg = null;
            this.chkAutoDisArm4.Size = new System.Drawing.Size(33, 19);
            this.chkAutoDisArm4.TabIndex = 3;
            // 
            // chkAutoDisArm3
            // 
            this.chkAutoDisArm3.AutoSize = true;
            this.chkAutoDisArm3.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoDisArm3.Checked = false;
            this.chkAutoDisArm3.CheckedImg = null;
            this.chkAutoDisArm3.CheckText = "3";
            this.chkAutoDisArm3.ForeColor = System.Drawing.Color.Black;
            this.chkAutoDisArm3.Location = new System.Drawing.Point(235, 207);
            this.chkAutoDisArm3.Name = "chkAutoDisArm3";
            this.chkAutoDisArm3.NotCheckedImg = null;
            this.chkAutoDisArm3.Size = new System.Drawing.Size(33, 19);
            this.chkAutoDisArm3.TabIndex = 3;
            // 
            // chkOutput6
            // 
            this.chkOutput6.AutoSize = true;
            this.chkOutput6.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput6.Checked = false;
            this.chkOutput6.CheckedImg = null;
            this.chkOutput6.CheckText = "6";
            this.chkOutput6.ForeColor = System.Drawing.Color.Black;
            this.chkOutput6.Location = new System.Drawing.Point(353, 232);
            this.chkOutput6.Name = "chkOutput6";
            this.chkOutput6.NotCheckedImg = null;
            this.chkOutput6.Size = new System.Drawing.Size(33, 19);
            this.chkOutput6.TabIndex = 3;
            // 
            // chkOutput2
            // 
            this.chkOutput2.AutoSize = true;
            this.chkOutput2.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput2.Checked = false;
            this.chkOutput2.CheckedImg = null;
            this.chkOutput2.CheckText = "2";
            this.chkOutput2.ForeColor = System.Drawing.Color.Black;
            this.chkOutput2.Location = new System.Drawing.Point(193, 232);
            this.chkOutput2.Name = "chkOutput2";
            this.chkOutput2.NotCheckedImg = null;
            this.chkOutput2.Size = new System.Drawing.Size(33, 19);
            this.chkOutput2.TabIndex = 3;
            // 
            // chkAutoArm4
            // 
            this.chkAutoArm4.AutoSize = true;
            this.chkAutoArm4.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoArm4.Checked = false;
            this.chkAutoArm4.CheckedImg = null;
            this.chkAutoArm4.CheckText = "4";
            this.chkAutoArm4.ForeColor = System.Drawing.Color.Black;
            this.chkAutoArm4.Location = new System.Drawing.Point(277, 183);
            this.chkAutoArm4.Name = "chkAutoArm4";
            this.chkAutoArm4.NotCheckedImg = null;
            this.chkAutoArm4.Size = new System.Drawing.Size(33, 19);
            this.chkAutoArm4.TabIndex = 3;
            // 
            // chkAutoDisArm2
            // 
            this.chkAutoDisArm2.AutoSize = true;
            this.chkAutoDisArm2.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoDisArm2.Checked = false;
            this.chkAutoDisArm2.CheckedImg = null;
            this.chkAutoDisArm2.CheckText = "2";
            this.chkAutoDisArm2.ForeColor = System.Drawing.Color.Black;
            this.chkAutoDisArm2.Location = new System.Drawing.Point(193, 207);
            this.chkAutoDisArm2.Name = "chkAutoDisArm2";
            this.chkAutoDisArm2.NotCheckedImg = null;
            this.chkAutoDisArm2.Size = new System.Drawing.Size(33, 19);
            this.chkAutoDisArm2.TabIndex = 3;
            // 
            // chkOutput5
            // 
            this.chkOutput5.AutoSize = true;
            this.chkOutput5.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput5.Checked = false;
            this.chkOutput5.CheckedImg = null;
            this.chkOutput5.CheckText = "5";
            this.chkOutput5.ForeColor = System.Drawing.Color.Black;
            this.chkOutput5.Location = new System.Drawing.Point(311, 232);
            this.chkOutput5.Name = "chkOutput5";
            this.chkOutput5.NotCheckedImg = null;
            this.chkOutput5.Size = new System.Drawing.Size(33, 19);
            this.chkOutput5.TabIndex = 3;
            // 
            // chkOutput1
            // 
            this.chkOutput1.AutoSize = true;
            this.chkOutput1.BackColor = System.Drawing.Color.Transparent;
            this.chkOutput1.Checked = false;
            this.chkOutput1.CheckedImg = null;
            this.chkOutput1.CheckText = "1";
            this.chkOutput1.ForeColor = System.Drawing.Color.Black;
            this.chkOutput1.Location = new System.Drawing.Point(151, 232);
            this.chkOutput1.Name = "chkOutput1";
            this.chkOutput1.NotCheckedImg = null;
            this.chkOutput1.Size = new System.Drawing.Size(33, 19);
            this.chkOutput1.TabIndex = 3;
            // 
            // chkAutoArm3
            // 
            this.chkAutoArm3.AutoSize = true;
            this.chkAutoArm3.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoArm3.Checked = false;
            this.chkAutoArm3.CheckedImg = null;
            this.chkAutoArm3.CheckText = "3";
            this.chkAutoArm3.ForeColor = System.Drawing.Color.Black;
            this.chkAutoArm3.Location = new System.Drawing.Point(235, 183);
            this.chkAutoArm3.Name = "chkAutoArm3";
            this.chkAutoArm3.NotCheckedImg = null;
            this.chkAutoArm3.Size = new System.Drawing.Size(33, 19);
            this.chkAutoArm3.TabIndex = 3;
            // 
            // chkAutoDisArm1
            // 
            this.chkAutoDisArm1.AutoSize = true;
            this.chkAutoDisArm1.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoDisArm1.Checked = false;
            this.chkAutoDisArm1.CheckedImg = null;
            this.chkAutoDisArm1.CheckText = "1";
            this.chkAutoDisArm1.ForeColor = System.Drawing.Color.Black;
            this.chkAutoDisArm1.Location = new System.Drawing.Point(151, 207);
            this.chkAutoDisArm1.Name = "chkAutoDisArm1";
            this.chkAutoDisArm1.NotCheckedImg = null;
            this.chkAutoDisArm1.Size = new System.Drawing.Size(33, 19);
            this.chkAutoDisArm1.TabIndex = 3;
            // 
            // chkAutoArm2
            // 
            this.chkAutoArm2.AutoSize = true;
            this.chkAutoArm2.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoArm2.Checked = false;
            this.chkAutoArm2.CheckedImg = null;
            this.chkAutoArm2.CheckText = "2";
            this.chkAutoArm2.ForeColor = System.Drawing.Color.Black;
            this.chkAutoArm2.Location = new System.Drawing.Point(193, 183);
            this.chkAutoArm2.Name = "chkAutoArm2";
            this.chkAutoArm2.NotCheckedImg = null;
            this.chkAutoArm2.Size = new System.Drawing.Size(33, 19);
            this.chkAutoArm2.TabIndex = 3;
            // 
            // chkAutoArm1
            // 
            this.chkAutoArm1.AutoSize = true;
            this.chkAutoArm1.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoArm1.Checked = false;
            this.chkAutoArm1.CheckedImg = null;
            this.chkAutoArm1.CheckText = "1";
            this.chkAutoArm1.ForeColor = System.Drawing.Color.Black;
            this.chkAutoArm1.Location = new System.Drawing.Point(151, 183);
            this.chkAutoArm1.Name = "chkAutoArm1";
            this.chkAutoArm1.NotCheckedImg = null;
            this.chkAutoArm1.Size = new System.Drawing.Size(33, 19);
            this.chkAutoArm1.TabIndex = 3;
            // 
            // ucTerminalMCPOption_Alarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbInput);
            this.Controls.Add(this.lsvAlarm);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.btnImport);
            this.Name = "ucTerminalMCPOption_Alarm";
            this.Size = new System.Drawing.Size(800, 400);
            ((System.ComponentModel.ISupportInitialize)(this.nudMinute)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSecond)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHour)).EndInit();
            this.grbInput.ResumeLayout(false);
            this.grbInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.CheckBoxEx chkSat;
        private System.Windows.Forms.TextBox txtContents;
        private unis.controls.CheckBoxEx chkThu;
        private unis.controls.CheckBoxEx chkWed;
        private unis.controls.CheckBoxEx chkTue;
        private unis.controls.CheckBoxEx chkMon;
        private unis.controls.CheckBoxEx chkHol;
        private unis.controls.CheckBoxEx chkSun;
        private System.Windows.Forms.Label lblSetting;
        private System.Windows.Forms.Label lblContents;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblSetTime;
        private System.Windows.Forms.NumericUpDown nudMinute;
        private System.Windows.Forms.NumericUpDown nudSecond;
        private System.Windows.Forms.NumericUpDown nudHour;
        private unis.controls.CheckBoxEx chkFri;
        public System.Windows.Forms.ListView lsvAlarm;
        private System.Windows.Forms.ColumnHeader col_alTime;
        private System.Windows.Forms.ColumnHeader col_duTime;
        private System.Windows.Forms.ColumnHeader col_content;
        private System.Windows.Forms.Label lblSecond;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblHour;
        private controls.ColorButton btnDelete;
        private controls.ColorButton btnAdd;
        private controls.ColorButton btnModify;
        private controls.ColorButton btnImport;
        private controls.ColorButton btnSaveFile;
        private controls.GradationGroupBox grbInput;
        public controls.CustomComboBox cbbSetting;
        private System.Windows.Forms.Label lblAutoDisArm;
        private System.Windows.Forms.Label lblAutoArm;
        private System.Windows.Forms.Label lblOutput;
        private controls.CheckBoxEx chkOutput8;
        private controls.CheckBoxEx chkOutput4;
        private controls.CheckBoxEx chkOutput7;
        private controls.CheckBoxEx chkOutput3;
        private controls.CheckBoxEx chkAutoDisArm4;
        private controls.CheckBoxEx chkAutoDisArm3;
        private controls.CheckBoxEx chkOutput6;
        private controls.CheckBoxEx chkOutput2;
        private controls.CheckBoxEx chkAutoArm4;
        private controls.CheckBoxEx chkAutoDisArm2;
        private controls.CheckBoxEx chkOutput5;
        private controls.CheckBoxEx chkOutput1;
        private controls.CheckBoxEx chkAutoArm3;
        private controls.CheckBoxEx chkAutoDisArm1;
        private controls.CheckBoxEx chkAutoArm2;
        private controls.CheckBoxEx chkAutoArm1;
    }
}
