namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Reader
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
            this.label5 = new System.Windows.Forms.Label();
            this.txtOpenTime = new unis.controls.TextBoxEx();
            this.lblAntipassback = new System.Windows.Forms.Label();
            this.pnlAntipassback = new System.Windows.Forms.Panel();
            this.lblEnterZone = new System.Windows.Forms.Label();
            this.lblLockoutTime = new System.Windows.Forms.Label();
            this.cbbEnterZone = new unis.controls.CustomComboBox();
            this.lblAntiType = new System.Windows.Forms.Label();
            this.lblExitZone = new System.Windows.Forms.Label();
            this.cbbExitZone = new unis.controls.CustomComboBox();
            this.cbbAntiType = new unis.controls.CustomComboBox();
            this.dtpLockoutTime = new System.Windows.Forms.DateTimePicker();
            this.lblOpenTime = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblAccMode = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblPartition = new System.Windows.Forms.Label();
            this.lblLock = new System.Windows.Forms.Label();
            this.lblReaderType = new System.Windows.Forms.Label();
            this.chkPartition4 = new unis.controls.CheckBoxEx();
            this.chkLock4 = new unis.controls.CheckBoxEx();
            this.chkPartition3 = new unis.controls.CheckBoxEx();
            this.txtlevel = new System.Windows.Forms.TextBox();
            this.chkLock3 = new unis.controls.CheckBoxEx();
            this.cbbReaderType = new unis.controls.CustomComboBox();
            this.chkPartition2 = new unis.controls.CheckBoxEx();
            this.cbbAccMode = new unis.controls.CustomComboBox();
            this.cbbMode = new unis.controls.CustomComboBox();
            this.chkLock2 = new unis.controls.CheckBoxEx();
            this.chkLock1 = new unis.controls.CheckBoxEx();
            this.chkPartition1 = new unis.controls.CheckBoxEx();
            this.lblReader = new System.Windows.Forms.Label();
            this.btnApply = new unis.controls.ColorButton();
            this.cbbReader = new unis.controls.CustomComboBox();
            this.grbAccessLevel.SuspendLayout();
            this.pnlAntipassback.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.label5);
            this.grbAccessLevel.Controls.Add(this.txtOpenTime);
            this.grbAccessLevel.Controls.Add(this.lblAntipassback);
            this.grbAccessLevel.Controls.Add(this.pnlAntipassback);
            this.grbAccessLevel.Controls.Add(this.lblOpenTime);
            this.grbAccessLevel.Controls.Add(this.lblLevel);
            this.grbAccessLevel.Controls.Add(this.lblAccMode);
            this.grbAccessLevel.Controls.Add(this.lblMode);
            this.grbAccessLevel.Controls.Add(this.lblPartition);
            this.grbAccessLevel.Controls.Add(this.lblLock);
            this.grbAccessLevel.Controls.Add(this.lblReaderType);
            this.grbAccessLevel.Controls.Add(this.chkPartition4);
            this.grbAccessLevel.Controls.Add(this.chkLock4);
            this.grbAccessLevel.Controls.Add(this.chkPartition3);
            this.grbAccessLevel.Controls.Add(this.txtlevel);
            this.grbAccessLevel.Controls.Add(this.chkLock3);
            this.grbAccessLevel.Controls.Add(this.cbbReaderType);
            this.grbAccessLevel.Controls.Add(this.chkPartition2);
            this.grbAccessLevel.Controls.Add(this.cbbAccMode);
            this.grbAccessLevel.Controls.Add(this.cbbMode);
            this.grbAccessLevel.Controls.Add(this.chkLock2);
            this.grbAccessLevel.Controls.Add(this.chkLock1);
            this.grbAccessLevel.Controls.Add(this.chkPartition1);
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
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(325, 166);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 12);
            this.label5.TabIndex = 18;
            this.label5.Tag = "";
            this.label5.Text = "(0~255)";
            // 
            // txtOpenTime
            // 
            this.txtOpenTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtOpenTime.ExceptChar = null;
            this.txtOpenTime.Location = new System.Drawing.Point(180, 161);
            this.txtOpenTime.Name = "txtOpenTime";
            this.txtOpenTime.Size = new System.Drawing.Size(140, 21);
            this.txtOpenTime.TabIndex = 17;
            this.txtOpenTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAntipassback
            // 
            this.lblAntipassback.AutoSize = true;
            this.lblAntipassback.Location = new System.Drawing.Point(392, 26);
            this.lblAntipassback.Name = "lblAntipassback";
            this.lblAntipassback.Size = new System.Drawing.Size(71, 12);
            this.lblAntipassback.TabIndex = 16;
            this.lblAntipassback.Text = "#안티패스백";
            // 
            // pnlAntipassback
            // 
            this.pnlAntipassback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.pnlAntipassback.Controls.Add(this.lblEnterZone);
            this.pnlAntipassback.Controls.Add(this.lblLockoutTime);
            this.pnlAntipassback.Controls.Add(this.cbbEnterZone);
            this.pnlAntipassback.Controls.Add(this.lblAntiType);
            this.pnlAntipassback.Controls.Add(this.lblExitZone);
            this.pnlAntipassback.Controls.Add(this.cbbExitZone);
            this.pnlAntipassback.Controls.Add(this.cbbAntiType);
            this.pnlAntipassback.Controls.Add(this.dtpLockoutTime);
            this.pnlAntipassback.Location = new System.Drawing.Point(392, 46);
            this.pnlAntipassback.Name = "pnlAntipassback";
            this.pnlAntipassback.Size = new System.Drawing.Size(380, 136);
            this.pnlAntipassback.TabIndex = 15;
            // 
            // lblEnterZone
            // 
            this.lblEnterZone.AutoSize = true;
            this.lblEnterZone.Location = new System.Drawing.Point(15, 23);
            this.lblEnterZone.Name = "lblEnterZone";
            this.lblEnterZone.Size = new System.Drawing.Size(59, 12);
            this.lblEnterZone.TabIndex = 1;
            this.lblEnterZone.Text = "#구역입구";
            // 
            // lblLockoutTime
            // 
            this.lblLockoutTime.AutoSize = true;
            this.lblLockoutTime.Location = new System.Drawing.Point(17, 101);
            this.lblLockoutTime.Name = "lblLockoutTime";
            this.lblLockoutTime.Size = new System.Drawing.Size(75, 12);
            this.lblLockoutTime.TabIndex = 14;
            this.lblLockoutTime.Text = "#락아웃 시간";
            // 
            // cbbEnterZone
            // 
            this.cbbEnterZone.BackColor = System.Drawing.Color.White;
            this.cbbEnterZone.CheckText = "";
            this.cbbEnterZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEnterZone.Location = new System.Drawing.Point(133, 19);
            this.cbbEnterZone.Name = "cbbEnterZone";
            this.cbbEnterZone.SelectedIndex = -1;
            this.cbbEnterZone.Size = new System.Drawing.Size(242, 21);
            this.cbbEnterZone.TabIndex = 5;
            this.cbbEnterZone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblAntiType
            // 
            this.lblAntiType.AutoSize = true;
            this.lblAntiType.Location = new System.Drawing.Point(17, 73);
            this.lblAntiType.Name = "lblAntiType";
            this.lblAntiType.Size = new System.Drawing.Size(35, 12);
            this.lblAntiType.TabIndex = 14;
            this.lblAntiType.Text = "#타입";
            // 
            // lblExitZone
            // 
            this.lblExitZone.AutoSize = true;
            this.lblExitZone.Location = new System.Drawing.Point(15, 46);
            this.lblExitZone.Name = "lblExitZone";
            this.lblExitZone.Size = new System.Drawing.Size(59, 12);
            this.lblExitZone.TabIndex = 1;
            this.lblExitZone.Text = "#구역출구";
            // 
            // cbbExitZone
            // 
            this.cbbExitZone.BackColor = System.Drawing.Color.White;
            this.cbbExitZone.CheckText = "";
            this.cbbExitZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbExitZone.Location = new System.Drawing.Point(133, 46);
            this.cbbExitZone.Name = "cbbExitZone";
            this.cbbExitZone.SelectedIndex = -1;
            this.cbbExitZone.Size = new System.Drawing.Size(242, 21);
            this.cbbExitZone.TabIndex = 5;
            this.cbbExitZone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // cbbAntiType
            // 
            this.cbbAntiType.BackColor = System.Drawing.Color.White;
            this.cbbAntiType.CheckText = "";
            this.cbbAntiType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAntiType.Location = new System.Drawing.Point(133, 73);
            this.cbbAntiType.Name = "cbbAntiType";
            this.cbbAntiType.SelectedIndex = -1;
            this.cbbAntiType.Size = new System.Drawing.Size(242, 21);
            this.cbbAntiType.TabIndex = 5;
            this.cbbAntiType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // dtpLockoutTime
            // 
            this.dtpLockoutTime.CustomFormat = "HH:mm:ss";
            this.dtpLockoutTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLockoutTime.Location = new System.Drawing.Point(132, 101);
            this.dtpLockoutTime.Name = "dtpLockoutTime";
            this.dtpLockoutTime.ShowUpDown = true;
            this.dtpLockoutTime.Size = new System.Drawing.Size(200, 21);
            this.dtpLockoutTime.TabIndex = 13;
            // 
            // lblOpenTime
            // 
            this.lblOpenTime.AutoSize = true;
            this.lblOpenTime.Location = new System.Drawing.Point(23, 165);
            this.lblOpenTime.Name = "lblOpenTime";
            this.lblOpenTime.Size = new System.Drawing.Size(93, 12);
            this.lblOpenTime.TabIndex = 14;
            this.lblOpenTime.Text = "#문열림시간(초)";
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(23, 270);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(35, 12);
            this.lblLevel.TabIndex = 14;
            this.lblLevel.Text = "#레벨";
            this.lblLevel.Visible = false;
            // 
            // lblAccMode
            // 
            this.lblAccMode.AutoSize = true;
            this.lblAccMode.Location = new System.Drawing.Point(23, 192);
            this.lblAccMode.Name = "lblAccMode";
            this.lblAccMode.Size = new System.Drawing.Size(63, 12);
            this.lblAccMode.TabIndex = 14;
            this.lblAccMode.Text = "#작동 모드";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(23, 138);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(35, 12);
            this.lblMode.TabIndex = 14;
            this.lblMode.Text = "#모드";
            // 
            // lblPartition
            // 
            this.lblPartition.AutoSize = true;
            this.lblPartition.Location = new System.Drawing.Point(23, 114);
            this.lblPartition.Name = "lblPartition";
            this.lblPartition.Size = new System.Drawing.Size(47, 12);
            this.lblPartition.TabIndex = 14;
            this.lblPartition.Text = "#파티션";
            // 
            // lblLock
            // 
            this.lblLock.AutoSize = true;
            this.lblLock.Location = new System.Drawing.Point(23, 86);
            this.lblLock.Name = "lblLock";
            this.lblLock.Size = new System.Drawing.Size(35, 12);
            this.lblLock.TabIndex = 14;
            this.lblLock.Text = "#잠금";
            // 
            // lblReaderType
            // 
            this.lblReaderType.AutoSize = true;
            this.lblReaderType.Location = new System.Drawing.Point(23, 53);
            this.lblReaderType.Name = "lblReaderType";
            this.lblReaderType.Size = new System.Drawing.Size(63, 12);
            this.lblReaderType.TabIndex = 14;
            this.lblReaderType.Text = "#리더 타입";
            // 
            // chkPartition4
            // 
            this.chkPartition4.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition4.Checked = false;
            this.chkPartition4.CheckedImg = null;
            this.chkPartition4.CheckText = "4";
            this.chkPartition4.Location = new System.Drawing.Point(322, 112);
            this.chkPartition4.Name = "chkPartition4";
            this.chkPartition4.NotCheckedImg = null;
            this.chkPartition4.Size = new System.Drawing.Size(28, 16);
            this.chkPartition4.TabIndex = 11;
            // 
            // chkLock4
            // 
            this.chkLock4.BackColor = System.Drawing.Color.Transparent;
            this.chkLock4.Checked = false;
            this.chkLock4.CheckedImg = null;
            this.chkLock4.CheckText = "4";
            this.chkLock4.Location = new System.Drawing.Point(322, 84);
            this.chkLock4.Name = "chkLock4";
            this.chkLock4.NotCheckedImg = null;
            this.chkLock4.Size = new System.Drawing.Size(28, 16);
            this.chkLock4.TabIndex = 11;
            // 
            // chkPartition3
            // 
            this.chkPartition3.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition3.Checked = false;
            this.chkPartition3.CheckedImg = null;
            this.chkPartition3.CheckText = "3";
            this.chkPartition3.Location = new System.Drawing.Point(270, 112);
            this.chkPartition3.Name = "chkPartition3";
            this.chkPartition3.NotCheckedImg = null;
            this.chkPartition3.Size = new System.Drawing.Size(28, 16);
            this.chkPartition3.TabIndex = 11;
            // 
            // txtlevel
            // 
            this.txtlevel.Location = new System.Drawing.Point(180, 266);
            this.txtlevel.Name = "txtlevel";
            this.txtlevel.Size = new System.Drawing.Size(190, 21);
            this.txtlevel.TabIndex = 12;
            this.txtlevel.Visible = false;
            // 
            // chkLock3
            // 
            this.chkLock3.BackColor = System.Drawing.Color.Transparent;
            this.chkLock3.Checked = false;
            this.chkLock3.CheckedImg = null;
            this.chkLock3.CheckText = "3";
            this.chkLock3.Location = new System.Drawing.Point(270, 84);
            this.chkLock3.Name = "chkLock3";
            this.chkLock3.NotCheckedImg = null;
            this.chkLock3.Size = new System.Drawing.Size(28, 16);
            this.chkLock3.TabIndex = 11;
            // 
            // cbbReaderType
            // 
            this.cbbReaderType.BackColor = System.Drawing.Color.White;
            this.cbbReaderType.CheckText = "";
            this.cbbReaderType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbReaderType.Location = new System.Drawing.Point(180, 49);
            this.cbbReaderType.Name = "cbbReaderType";
            this.cbbReaderType.SelectedIndex = -1;
            this.cbbReaderType.Size = new System.Drawing.Size(190, 21);
            this.cbbReaderType.TabIndex = 5;
            this.cbbReaderType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // chkPartition2
            // 
            this.chkPartition2.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition2.Checked = false;
            this.chkPartition2.CheckedImg = null;
            this.chkPartition2.CheckText = "2";
            this.chkPartition2.Location = new System.Drawing.Point(227, 112);
            this.chkPartition2.Name = "chkPartition2";
            this.chkPartition2.NotCheckedImg = null;
            this.chkPartition2.Size = new System.Drawing.Size(28, 16);
            this.chkPartition2.TabIndex = 11;
            // 
            // cbbAccMode
            // 
            this.cbbAccMode.BackColor = System.Drawing.Color.White;
            this.cbbAccMode.CheckText = "";
            this.cbbAccMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAccMode.Location = new System.Drawing.Point(180, 188);
            this.cbbAccMode.Name = "cbbAccMode";
            this.cbbAccMode.SelectedIndex = -1;
            this.cbbAccMode.Size = new System.Drawing.Size(190, 21);
            this.cbbAccMode.TabIndex = 5;
            this.cbbAccMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // cbbMode
            // 
            this.cbbMode.BackColor = System.Drawing.Color.White;
            this.cbbMode.CheckText = "";
            this.cbbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMode.Location = new System.Drawing.Point(180, 134);
            this.cbbMode.Name = "cbbMode";
            this.cbbMode.SelectedIndex = -1;
            this.cbbMode.Size = new System.Drawing.Size(190, 21);
            this.cbbMode.TabIndex = 5;
            this.cbbMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // chkLock2
            // 
            this.chkLock2.BackColor = System.Drawing.Color.Transparent;
            this.chkLock2.Checked = false;
            this.chkLock2.CheckedImg = null;
            this.chkLock2.CheckText = "2";
            this.chkLock2.Location = new System.Drawing.Point(227, 84);
            this.chkLock2.Name = "chkLock2";
            this.chkLock2.NotCheckedImg = null;
            this.chkLock2.Size = new System.Drawing.Size(28, 16);
            this.chkLock2.TabIndex = 11;
            // 
            // chkLock1
            // 
            this.chkLock1.BackColor = System.Drawing.Color.Transparent;
            this.chkLock1.Checked = false;
            this.chkLock1.CheckedImg = null;
            this.chkLock1.CheckText = "1";
            this.chkLock1.Location = new System.Drawing.Point(180, 84);
            this.chkLock1.Name = "chkLock1";
            this.chkLock1.NotCheckedImg = null;
            this.chkLock1.Size = new System.Drawing.Size(28, 16);
            this.chkLock1.TabIndex = 11;
            // 
            // chkPartition1
            // 
            this.chkPartition1.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition1.Checked = false;
            this.chkPartition1.CheckedImg = null;
            this.chkPartition1.CheckText = "1";
            this.chkPartition1.Location = new System.Drawing.Point(180, 112);
            this.chkPartition1.Name = "chkPartition1";
            this.chkPartition1.NotCheckedImg = null;
            this.chkPartition1.Size = new System.Drawing.Size(28, 16);
            this.chkPartition1.TabIndex = 11;
            // 
            // lblReader
            // 
            this.lblReader.AutoSize = true;
            this.lblReader.Location = new System.Drawing.Point(5, 10);
            this.lblReader.Name = "lblReader";
            this.lblReader.Size = new System.Drawing.Size(35, 12);
            this.lblReader.TabIndex = 14;
            this.lblReader.Text = "#리더";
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
            this.btnApply.TabIndex = 34;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // cbbReader
            // 
            this.cbbReader.BackColor = System.Drawing.Color.White;
            this.cbbReader.CheckText = "";
            this.cbbReader.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbReader.Location = new System.Drawing.Point(145, 10);
            this.cbbReader.Name = "cbbReader";
            this.cbbReader.SelectedIndex = -1;
            this.cbbReader.Size = new System.Drawing.Size(117, 21);
            this.cbbReader.TabIndex = 5;
            this.cbbReader.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbReader.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbReader_SelectedIndexChanged);
            // 
            // ucTerminalMCPOption_Reader
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lblReader);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.grbAccessLevel);
            this.Controls.Add(this.cbbReader);
            this.Name = "ucTerminalMCPOption_Reader";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.pnlAntipassback.ResumeLayout(false);
            this.pnlAntipassback.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.GradationGroupBox grbAccessLevel;
        private System.Windows.Forms.Label lblExitZone;
        private System.Windows.Forms.Label lblEnterZone;
        public controls.CustomComboBox cbbEnterZone;
        public controls.CustomComboBox cbbExitZone;
        public controls.CustomComboBox cbbReader;
        public controls.CustomComboBox cbbReaderType;
        private controls.CheckBoxEx chkLock1;
        private controls.CheckBoxEx chkLock2;
        private controls.CheckBoxEx chkLock3;
        private controls.CheckBoxEx chkLock4;
        private controls.CheckBoxEx chkPartition1;
        private controls.CheckBoxEx chkPartition2;
        private controls.CheckBoxEx chkPartition3;
        private controls.CheckBoxEx chkPartition4;
        public controls.CustomComboBox cbbMode;
        private System.Windows.Forms.TextBox txtlevel;
        private System.Windows.Forms.Label lblLockoutTime;
        private System.Windows.Forms.Label lblAntiType;
        public controls.CustomComboBox cbbAntiType;
        private System.Windows.Forms.Label lblReader;
        private System.Windows.Forms.Label lblReaderType;
        private System.Windows.Forms.Label lblLock;
        private System.Windows.Forms.Label lblPartition;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblOpenTime;
        private System.Windows.Forms.Label lblLevel;
        private controls.ColorButton btnApply;
        private System.Windows.Forms.Panel pnlAntipassback;
        private System.Windows.Forms.Label lblAntipassback;
        private controls.TextBoxEx txtOpenTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblAccMode;
        public controls.CustomComboBox cbbAccMode;
        private System.Windows.Forms.DateTimePicker dtpLockoutTime;

    }
}
