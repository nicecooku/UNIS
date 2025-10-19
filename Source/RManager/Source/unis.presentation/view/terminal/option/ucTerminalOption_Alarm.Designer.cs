namespace unis.presentation.view.terminal
{
    partial class ucTerminalOption_Alarm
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
            this.btnDelete.Location = new System.Drawing.Point(284, 209);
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
            this.btnModify.Location = new System.Drawing.Point(203, 209);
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
            this.btnAdd.Location = new System.Drawing.Point(122, 209);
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
            this.lblMin.Location = new System.Drawing.Point(236, 33);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(23, 12);
            this.lblMin.TabIndex = 6;
            this.lblMin.Text = "#분";
            // 
            // lblHour
            // 
            this.lblHour.AutoSize = true;
            this.lblHour.Location = new System.Drawing.Point(150, 33);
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
            this.chkFri.CheckText = "Fri";
            this.chkFri.ForeColor = System.Drawing.Color.Black;
            this.chkFri.Location = new System.Drawing.Point(266, 102);
            this.chkFri.Name = "chkFri";
            this.chkFri.NotCheckedImg = null;
            this.chkFri.Size = new System.Drawing.Size(41, 19);
            this.chkFri.TabIndex = 3;
            // 
            // chkSat
            // 
            this.chkSat.AutoSize = true;
            this.chkSat.BackColor = System.Drawing.Color.Transparent;
            this.chkSat.Checked = false;
            this.chkSat.CheckedImg = null;
            this.chkSat.CheckText = "Sat";
            this.chkSat.ForeColor = System.Drawing.Color.Black;
            this.chkSat.Location = new System.Drawing.Point(317, 102);
            this.chkSat.Name = "chkSat";
            this.chkSat.NotCheckedImg = null;
            this.chkSat.Size = new System.Drawing.Size(45, 19);
            this.chkSat.TabIndex = 3;
            // 
            // txtContents
            // 
            this.txtContents.Location = new System.Drawing.Point(94, 173);
            this.txtContents.MaxLength = 25;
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
            this.chkThu.CheckText = "Thu";
            this.chkThu.ForeColor = System.Drawing.Color.Black;
            this.chkThu.Location = new System.Drawing.Point(215, 102);
            this.chkThu.Name = "chkThu";
            this.chkThu.NotCheckedImg = null;
            this.chkThu.Size = new System.Drawing.Size(49, 19);
            this.chkThu.TabIndex = 3;
            // 
            // chkWed
            // 
            this.chkWed.AutoSize = true;
            this.chkWed.BackColor = System.Drawing.Color.Transparent;
            this.chkWed.Checked = false;
            this.chkWed.CheckedImg = null;
            this.chkWed.CheckText = "Wed";
            this.chkWed.ForeColor = System.Drawing.Color.Black;
            this.chkWed.Location = new System.Drawing.Point(164, 102);
            this.chkWed.Name = "chkWed";
            this.chkWed.NotCheckedImg = null;
            this.chkWed.Size = new System.Drawing.Size(51, 19);
            this.chkWed.TabIndex = 3;
            // 
            // chkTue
            // 
            this.chkTue.AutoSize = true;
            this.chkTue.BackColor = System.Drawing.Color.Transparent;
            this.chkTue.Checked = false;
            this.chkTue.CheckedImg = null;
            this.chkTue.CheckText = "Tue";
            this.chkTue.ForeColor = System.Drawing.Color.Black;
            this.chkTue.Location = new System.Drawing.Point(113, 102);
            this.chkTue.Name = "chkTue";
            this.chkTue.NotCheckedImg = null;
            this.chkTue.Size = new System.Drawing.Size(49, 19);
            this.chkTue.TabIndex = 3;
            // 
            // chkMon
            // 
            this.chkMon.AutoSize = true;
            this.chkMon.BackColor = System.Drawing.Color.Transparent;
            this.chkMon.Checked = false;
            this.chkMon.CheckedImg = null;
            this.chkMon.CheckText = "Mon";
            this.chkMon.ForeColor = System.Drawing.Color.Black;
            this.chkMon.Location = new System.Drawing.Point(62, 102);
            this.chkMon.Name = "chkMon";
            this.chkMon.NotCheckedImg = null;
            this.chkMon.Size = new System.Drawing.Size(52, 19);
            this.chkMon.TabIndex = 3;
            // 
            // chkHol
            // 
            this.chkHol.AutoSize = true;
            this.chkHol.BackColor = System.Drawing.Color.Transparent;
            this.chkHol.Checked = false;
            this.chkHol.CheckedImg = null;
            this.chkHol.CheckText = "Hol";
            this.chkHol.ForeColor = System.Drawing.Color.Black;
            this.chkHol.Location = new System.Drawing.Point(11, 124);
            this.chkHol.Name = "chkHol";
            this.chkHol.NotCheckedImg = null;
            this.chkHol.Size = new System.Drawing.Size(97, 19);
            this.chkHol.TabIndex = 3;
            // 
            // chkSun
            // 
            this.chkSun.AutoSize = true;
            this.chkSun.BackColor = System.Drawing.Color.Transparent;
            this.chkSun.Checked = false;
            this.chkSun.CheckedImg = null;
            this.chkSun.CheckText = "Sun";
            this.chkSun.ForeColor = System.Drawing.Color.Black;
            this.chkSun.Location = new System.Drawing.Point(11, 102);
            this.chkSun.Name = "chkSun";
            this.chkSun.NotCheckedImg = null;
            this.chkSun.Size = new System.Drawing.Size(49, 19);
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
            this.lblContents.Location = new System.Drawing.Point(9, 176);
            this.lblContents.Name = "lblContents";
            this.lblContents.Size = new System.Drawing.Size(35, 12);
            this.lblContents.TabIndex = 2;
            this.lblContents.Text = "#내용";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.ForeColor = System.Drawing.Color.Black;
            this.lblDuration.Location = new System.Drawing.Point(9, 148);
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
            this.nudMinute.Location = new System.Drawing.Point(180, 31);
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
            this.nudSecond.ReadOnly = true;
            this.nudSecond.Size = new System.Drawing.Size(50, 21);
            this.nudSecond.TabIndex = 0;
            // 
            // nudHour
            // 
            this.nudHour.Location = new System.Drawing.Point(94, 31);
            this.nudHour.Maximum = new decimal(new int[] {
            23,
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
            this.lsvAlarm.Location = new System.Drawing.Point(395, 10);
            this.lsvAlarm.Name = "lsvAlarm";
            this.lsvAlarm.Size = new System.Drawing.Size(389, 291);
            this.lsvAlarm.TabIndex = 1;
            this.lsvAlarm.UseCompatibleStateImageBehavior = false;
            this.lsvAlarm.View = System.Windows.Forms.View.Details;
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
            this.col_content.Width = 161;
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
            this.btnImport.Location = new System.Drawing.Point(395, 307);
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
            this.btnSaveFile.Location = new System.Drawing.Point(486, 307);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(85, 27);
            this.btnSaveFile.TabIndex = 32;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // grbInput
            // 
            this.grbInput.BackgroundColor = System.Drawing.Color.White;
            this.grbInput.BackgroundGradientColor = System.Drawing.Color.Silver;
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
            this.grbInput.Controls.Add(this.lblDuration);
            this.grbInput.Controls.Add(this.chkFri);
            this.grbInput.Controls.Add(this.lblContents);
            this.grbInput.Controls.Add(this.chkSat);
            this.grbInput.Controls.Add(this.lblSetting);
            this.grbInput.Controls.Add(this.txtContents);
            this.grbInput.Controls.Add(this.chkSun);
            this.grbInput.Controls.Add(this.chkThu);
            this.grbInput.Controls.Add(this.chkHol);
            this.grbInput.Controls.Add(this.chkWed);
            this.grbInput.Controls.Add(this.chkMon);
            this.grbInput.Controls.Add(this.chkTue);
            this.grbInput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInput.GroupImage = null;
            this.grbInput.GroupTitle = "Input";
            this.grbInput.Location = new System.Drawing.Point(10, 10);
            this.grbInput.Name = "grbInput";
            this.grbInput.Padding = new System.Windows.Forms.Padding(20);
            this.grbInput.PaintGroupBox = false;
            this.grbInput.RoundCorners = 5;
            this.grbInput.ShadowColor = System.Drawing.Color.Silver;
            this.grbInput.ShadowControl = true;
            this.grbInput.ShadowThickness = 3;
            this.grbInput.Size = new System.Drawing.Size(379, 262);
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
            this.cbbSetting.Size = new System.Drawing.Size(121, 25);
            this.cbbSetting.TabIndex = 34;
            this.cbbSetting.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbSetting.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbSetting_SelectedIndexChanged);
            // 
            // ucTerminalOption_Alarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbInput);
            this.Controls.Add(this.lsvAlarm);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.btnImport);
            this.Name = "ucTerminalOption_Alarm";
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
    }
}
