namespace unis.presentation.view.work
{
    partial class RegWorkShiftFm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbInputInfo = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new unis.controls.TextBoxEx();
            this.grbSetinOut = new System.Windows.Forms.GroupBox();
            this.lblRangeTime = new System.Windows.Forms.Label();
            this.lblInoutMode = new System.Windows.Forms.Label();
            this.btnDetailInout = new unis.controls.ColorButton();
            this.chkIgnoreAbsent = new unis.controls.CheckBoxEx();
            this.lblFromTo1 = new System.Windows.Forms.Label();
            this.chkMultiRange = new unis.controls.CheckBoxEx();
            this.chkLackTime = new unis.controls.CheckBoxEx();
            this.chkLateTime = new unis.controls.CheckBoxEx();
            this.txtLackTime = new System.Windows.Forms.TextBox();
            this.txtLateTime = new System.Windows.Forms.TextBox();
            this.txtRangeTm2 = new System.Windows.Forms.TextBox();
            this.txtRangeTm1 = new System.Windows.Forms.TextBox();
            this.cbbInoutMode = new System.Windows.Forms.ComboBox();
            this.lblTimeSample = new System.Windows.Forms.Label();
            this.grbSetWorkTime = new System.Windows.Forms.GroupBox();
            this.lblFromTo6 = new System.Windows.Forms.Label();
            this.lblFromTo5 = new System.Windows.Forms.Label();
            this.btnDetailWorkShift = new unis.controls.ColorButton();
            this.lblFromTo4 = new System.Windows.Forms.Label();
            this.lblFromTo2 = new System.Windows.Forms.Label();
            this.lblFromTo3 = new System.Windows.Forms.Label();
            this.lblSet5 = new System.Windows.Forms.Label();
            this.lblSet4 = new System.Windows.Forms.Label();
            this.lblSet3 = new System.Windows.Forms.Label();
            this.lblSet2 = new System.Windows.Forms.Label();
            this.lblSet1 = new System.Windows.Forms.Label();
            this.lblTime2 = new System.Windows.Forms.Label();
            this.lblTime1 = new System.Windows.Forms.Label();
            this.lblShiftType = new System.Windows.Forms.Label();
            this.lblShiftWork = new System.Windows.Forms.Label();
            this.cbbShift5_Type = new System.Windows.Forms.ComboBox();
            this.cbbShift5_Work = new System.Windows.Forms.ComboBox();
            this.cbbShift4_Type = new System.Windows.Forms.ComboBox();
            this.cbbShift4_Work = new System.Windows.Forms.ComboBox();
            this.cbbShift3_Type = new System.Windows.Forms.ComboBox();
            this.cbbShift3_Work = new System.Windows.Forms.ComboBox();
            this.txtShift5_Tm2 = new System.Windows.Forms.TextBox();
            this.txtShift5_Tm1 = new System.Windows.Forms.TextBox();
            this.txtShift4_Tm2 = new System.Windows.Forms.TextBox();
            this.txtShift4_Tm1 = new System.Windows.Forms.TextBox();
            this.txtShift3_Tm2 = new System.Windows.Forms.TextBox();
            this.txtShift3_Tm1 = new System.Windows.Forms.TextBox();
            this.txtShift2_Tm2 = new System.Windows.Forms.TextBox();
            this.txtShift1_Tm2 = new System.Windows.Forms.TextBox();
            this.txtShift2_Tm1 = new System.Windows.Forms.TextBox();
            this.txtShift1_Tm1 = new System.Windows.Forms.TextBox();
            this.cbbShift2_Type = new System.Windows.Forms.ComboBox();
            this.cbbShift2_Work = new System.Windows.Forms.ComboBox();
            this.cbbShift1_Type = new System.Windows.Forms.ComboBox();
            this.cbbShift1_Work = new System.Windows.Forms.ComboBox();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnRegist = new unis.controls.ColorButton();
            this.grbInputInfo.SuspendLayout();
            this.grbSetinOut.SuspendLayout();
            this.grbSetWorkTime.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.Location = new System.Drawing.Point(40, 125);
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(209, 249);
            this.lsvData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvData.TabIndex = 8;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Text = "#Code";
            // 
            // col_name
            // 
            this.col_name.Text = "#Name";
            this.col_name.Width = 135;
            // 
            // grbInputInfo
            // 
            this.grbInputInfo.Controls.Add(this.lblName);
            this.grbInputInfo.Controls.Add(this.lblCode);
            this.grbInputInfo.Controls.Add(this.txtName);
            this.grbInputInfo.Controls.Add(this.txtCode);
            this.grbInputInfo.Location = new System.Drawing.Point(255, 125);
            this.grbInputInfo.Name = "grbInputInfo";
            this.grbInputInfo.Size = new System.Drawing.Size(437, 55);
            this.grbInputInfo.TabIndex = 9;
            this.grbInputInfo.TabStop = false;
            this.grbInputInfo.Text = "#입력 정보";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(196, 25);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "#이름";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(15, 25);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "#코드";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(255, 21);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(136, 21);
            this.txtName.TabIndex = 1;
            // 
            // txtCode
            // 
            this.txtCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.DigitAndEnglish;
            this.txtCode.ExceptChar = null;
            this.txtCode.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtCode.Location = new System.Drawing.Point(74, 21);
            this.txtCode.MaxLength = 2;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 21);
            this.txtCode.TabIndex = 0;
            this.txtCode.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCode.WaterMarkContensText = "";
            // 
            // grbSetinOut
            // 
            this.grbSetinOut.Controls.Add(this.lblRangeTime);
            this.grbSetinOut.Controls.Add(this.lblInoutMode);
            this.grbSetinOut.Controls.Add(this.btnDetailInout);
            this.grbSetinOut.Controls.Add(this.chkIgnoreAbsent);
            this.grbSetinOut.Controls.Add(this.lblFromTo1);
            this.grbSetinOut.Controls.Add(this.chkMultiRange);
            this.grbSetinOut.Controls.Add(this.chkLackTime);
            this.grbSetinOut.Controls.Add(this.chkLateTime);
            this.grbSetinOut.Controls.Add(this.txtLackTime);
            this.grbSetinOut.Controls.Add(this.txtLateTime);
            this.grbSetinOut.Controls.Add(this.txtRangeTm2);
            this.grbSetinOut.Controls.Add(this.txtRangeTm1);
            this.grbSetinOut.Controls.Add(this.cbbInoutMode);
            this.grbSetinOut.Location = new System.Drawing.Point(255, 210);
            this.grbSetinOut.Name = "grbSetinOut";
            this.grbSetinOut.Size = new System.Drawing.Size(437, 164);
            this.grbSetinOut.TabIndex = 10;
            this.grbSetinOut.TabStop = false;
            this.grbSetinOut.Text = "#출퇴근 지정";
            // 
            // lblRangeTime
            // 
            this.lblRangeTime.AutoSize = true;
            this.lblRangeTime.Location = new System.Drawing.Point(114, 50);
            this.lblRangeTime.Name = "lblRangeTime";
            this.lblRangeTime.Size = new System.Drawing.Size(119, 12);
            this.lblRangeTime.TabIndex = 14;
            this.lblRangeTime.Text = "#당일 근태 처리 구간";
            // 
            // lblInoutMode
            // 
            this.lblInoutMode.AutoSize = true;
            this.lblInoutMode.Location = new System.Drawing.Point(130, 23);
            this.lblInoutMode.Name = "lblInoutMode";
            this.lblInoutMode.Size = new System.Drawing.Size(103, 12);
            this.lblInoutMode.TabIndex = 14;
            this.lblInoutMode.Text = "#출퇴근 인증 모드";
            // 
            // btnDetailInout
            // 
            this.btnDetailInout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDetailInout.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDetailInout.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDetailInout.ButtonText = "#출퇴근 상세 설정";
            this.btnDetailInout.ButtonTextColor = System.Drawing.Color.White;
            this.btnDetailInout.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnDetailInout.ForeColor = System.Drawing.Color.White;
            this.btnDetailInout.Location = new System.Drawing.Point(255, 128);
            this.btnDetailInout.Name = "btnDetailInout";
            this.btnDetailInout.Size = new System.Drawing.Size(168, 23);
            this.btnDetailInout.TabIndex = 17;
            this.btnDetailInout.Click += new System.EventHandler(this.btnDetailInout_Click);
            // 
            // chkIgnoreAbsent
            // 
            this.chkIgnoreAbsent.AutoSize = true;
            this.chkIgnoreAbsent.BackColor = System.Drawing.Color.Transparent;
            this.chkIgnoreAbsent.Checked = false;
            this.chkIgnoreAbsent.CheckedImg = null;
            this.chkIgnoreAbsent.CheckText = "#결근시 무시함(휴일에 적용)";
            this.chkIgnoreAbsent.Location = new System.Drawing.Point(40, 76);
            this.chkIgnoreAbsent.Name = "chkIgnoreAbsent";
            this.chkIgnoreAbsent.NotCheckedImg = null;
            this.chkIgnoreAbsent.Size = new System.Drawing.Size(183, 19);
            this.chkIgnoreAbsent.TabIndex = 13;
            // 
            // lblFromTo1
            // 
            this.lblFromTo1.AutoSize = true;
            this.lblFromTo1.Location = new System.Drawing.Point(341, 49);
            this.lblFromTo1.Name = "lblFromTo1";
            this.lblFromTo1.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo1.TabIndex = 3;
            this.lblFromTo1.Text = "~";
            // 
            // chkMultiRange
            // 
            this.chkMultiRange.AutoSize = true;
            this.chkMultiRange.BackColor = System.Drawing.Color.Transparent;
            this.chkMultiRange.Checked = false;
            this.chkMultiRange.CheckedImg = null;
            this.chkMultiRange.CheckText = "#다중 출퇴근 구간 적용";
            this.chkMultiRange.Location = new System.Drawing.Point(40, 103);
            this.chkMultiRange.Name = "chkMultiRange";
            this.chkMultiRange.NotCheckedImg = null;
            this.chkMultiRange.Size = new System.Drawing.Size(153, 19);
            this.chkMultiRange.TabIndex = 13;
            this.chkMultiRange.CheckedChanged += new System.EventHandler(this.chkMultiRange_CheckedChanged);
            // 
            // chkLackTime
            // 
            this.chkLackTime.AutoSize = true;
            this.chkLackTime.BackColor = System.Drawing.Color.Transparent;
            this.chkLackTime.Checked = false;
            this.chkLackTime.CheckedImg = null;
            this.chkLackTime.CheckText = "#조퇴 처리 시각";
            this.chkLackTime.Location = new System.Drawing.Point(241, 103);
            this.chkLackTime.Name = "chkLackTime";
            this.chkLackTime.NotCheckedImg = null;
            this.chkLackTime.Size = new System.Drawing.Size(113, 19);
            this.chkLackTime.TabIndex = 13;
            this.chkLackTime.CheckedChanged += new System.EventHandler(this.chkLackTime_CheckedChanged);
            // 
            // chkLateTime
            // 
            this.chkLateTime.AutoSize = true;
            this.chkLateTime.BackColor = System.Drawing.Color.Transparent;
            this.chkLateTime.Checked = false;
            this.chkLateTime.CheckedImg = null;
            this.chkLateTime.CheckText = "#지각 처리 시각";
            this.chkLateTime.Location = new System.Drawing.Point(241, 76);
            this.chkLateTime.Name = "chkLateTime";
            this.chkLateTime.NotCheckedImg = null;
            this.chkLateTime.Size = new System.Drawing.Size(113, 19);
            this.chkLateTime.TabIndex = 13;
            this.chkLateTime.CheckedChanged += new System.EventHandler(this.chkLateTime_CheckedChanged);
            // 
            // txtLackTime
            // 
            this.txtLackTime.Location = new System.Drawing.Point(361, 100);
            this.txtLackTime.MaxLength = 6;
            this.txtLackTime.Name = "txtLackTime";
            this.txtLackTime.Size = new System.Drawing.Size(60, 21);
            this.txtLackTime.TabIndex = 6;
            this.txtLackTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtLateTime
            // 
            this.txtLateTime.Location = new System.Drawing.Point(361, 73);
            this.txtLateTime.MaxLength = 6;
            this.txtLateTime.Name = "txtLateTime";
            this.txtLateTime.Size = new System.Drawing.Size(60, 21);
            this.txtLateTime.TabIndex = 5;
            this.txtLateTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtRangeTm2
            // 
            this.txtRangeTm2.Location = new System.Drawing.Point(361, 46);
            this.txtRangeTm2.MaxLength = 6;
            this.txtRangeTm2.Name = "txtRangeTm2";
            this.txtRangeTm2.Size = new System.Drawing.Size(60, 21);
            this.txtRangeTm2.TabIndex = 4;
            this.txtRangeTm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtRangeTm1
            // 
            this.txtRangeTm1.Location = new System.Drawing.Point(275, 46);
            this.txtRangeTm1.MaxLength = 6;
            this.txtRangeTm1.Name = "txtRangeTm1";
            this.txtRangeTm1.Size = new System.Drawing.Size(60, 21);
            this.txtRangeTm1.TabIndex = 3;
            this.txtRangeTm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbbInoutMode
            // 
            this.cbbInoutMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbInoutMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbInoutMode.FormattingEnabled = true;
            this.cbbInoutMode.Location = new System.Drawing.Point(241, 20);
            this.cbbInoutMode.Name = "cbbInoutMode";
            this.cbbInoutMode.Size = new System.Drawing.Size(182, 20);
            this.cbbInoutMode.TabIndex = 2;
            // 
            // lblTimeSample
            // 
            this.lblTimeSample.AutoSize = true;
            this.lblTimeSample.Location = new System.Drawing.Point(272, 187);
            this.lblTimeSample.Name = "lblTimeSample";
            this.lblTimeSample.Size = new System.Drawing.Size(355, 12);
            this.lblTimeSample.TabIndex = 11;
            this.lblTimeSample.Text = "#시간 입력 예 : 하루전 [-22:40], 해당일 [17:30], 다음날[+08:20]";
            // 
            // grbSetWorkTime
            // 
            this.grbSetWorkTime.Controls.Add(this.lblFromTo6);
            this.grbSetWorkTime.Controls.Add(this.lblFromTo5);
            this.grbSetWorkTime.Controls.Add(this.btnDetailWorkShift);
            this.grbSetWorkTime.Controls.Add(this.lblFromTo4);
            this.grbSetWorkTime.Controls.Add(this.lblFromTo2);
            this.grbSetWorkTime.Controls.Add(this.lblFromTo3);
            this.grbSetWorkTime.Controls.Add(this.lblSet5);
            this.grbSetWorkTime.Controls.Add(this.lblSet4);
            this.grbSetWorkTime.Controls.Add(this.lblSet3);
            this.grbSetWorkTime.Controls.Add(this.lblSet2);
            this.grbSetWorkTime.Controls.Add(this.lblSet1);
            this.grbSetWorkTime.Controls.Add(this.lblTime2);
            this.grbSetWorkTime.Controls.Add(this.lblTime1);
            this.grbSetWorkTime.Controls.Add(this.lblShiftType);
            this.grbSetWorkTime.Controls.Add(this.lblShiftWork);
            this.grbSetWorkTime.Controls.Add(this.cbbShift5_Type);
            this.grbSetWorkTime.Controls.Add(this.cbbShift5_Work);
            this.grbSetWorkTime.Controls.Add(this.cbbShift4_Type);
            this.grbSetWorkTime.Controls.Add(this.cbbShift4_Work);
            this.grbSetWorkTime.Controls.Add(this.cbbShift3_Type);
            this.grbSetWorkTime.Controls.Add(this.cbbShift3_Work);
            this.grbSetWorkTime.Controls.Add(this.txtShift5_Tm2);
            this.grbSetWorkTime.Controls.Add(this.txtShift5_Tm1);
            this.grbSetWorkTime.Controls.Add(this.txtShift4_Tm2);
            this.grbSetWorkTime.Controls.Add(this.txtShift4_Tm1);
            this.grbSetWorkTime.Controls.Add(this.txtShift3_Tm2);
            this.grbSetWorkTime.Controls.Add(this.txtShift3_Tm1);
            this.grbSetWorkTime.Controls.Add(this.txtShift2_Tm2);
            this.grbSetWorkTime.Controls.Add(this.txtShift1_Tm2);
            this.grbSetWorkTime.Controls.Add(this.txtShift2_Tm1);
            this.grbSetWorkTime.Controls.Add(this.txtShift1_Tm1);
            this.grbSetWorkTime.Controls.Add(this.cbbShift2_Type);
            this.grbSetWorkTime.Controls.Add(this.cbbShift2_Work);
            this.grbSetWorkTime.Controls.Add(this.cbbShift1_Type);
            this.grbSetWorkTime.Controls.Add(this.cbbShift1_Work);
            this.grbSetWorkTime.Location = new System.Drawing.Point(40, 380);
            this.grbSetWorkTime.Name = "grbSetWorkTime";
            this.grbSetWorkTime.Size = new System.Drawing.Size(652, 208);
            this.grbSetWorkTime.TabIndex = 12;
            this.grbSetWorkTime.TabStop = false;
            this.grbSetWorkTime.Text = "#근무 시간 설정";
            // 
            // lblFromTo6
            // 
            this.lblFromTo6.AutoSize = true;
            this.lblFromTo6.Location = new System.Drawing.Point(556, 147);
            this.lblFromTo6.Name = "lblFromTo6";
            this.lblFromTo6.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo6.TabIndex = 3;
            this.lblFromTo6.Text = "~";
            // 
            // lblFromTo5
            // 
            this.lblFromTo5.AutoSize = true;
            this.lblFromTo5.Location = new System.Drawing.Point(556, 120);
            this.lblFromTo5.Name = "lblFromTo5";
            this.lblFromTo5.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo5.TabIndex = 3;
            this.lblFromTo5.Text = "~";
            // 
            // btnDetailWorkShift
            // 
            this.btnDetailWorkShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDetailWorkShift.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDetailWorkShift.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDetailWorkShift.ButtonText = "#근무 시간 상세 설정";
            this.btnDetailWorkShift.ButtonTextColor = System.Drawing.Color.White;
            this.btnDetailWorkShift.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnDetailWorkShift.ForeColor = System.Drawing.Color.White;
            this.btnDetailWorkShift.Location = new System.Drawing.Point(470, 176);
            this.btnDetailWorkShift.Name = "btnDetailWorkShift";
            this.btnDetailWorkShift.Size = new System.Drawing.Size(168, 23);
            this.btnDetailWorkShift.TabIndex = 17;
            this.btnDetailWorkShift.Click += new System.EventHandler(this.btnDetailWorkShift_Click);
            // 
            // lblFromTo4
            // 
            this.lblFromTo4.AutoSize = true;
            this.lblFromTo4.Location = new System.Drawing.Point(556, 95);
            this.lblFromTo4.Name = "lblFromTo4";
            this.lblFromTo4.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo4.TabIndex = 3;
            this.lblFromTo4.Text = "~";
            // 
            // lblFromTo2
            // 
            this.lblFromTo2.AutoSize = true;
            this.lblFromTo2.Location = new System.Drawing.Point(556, 44);
            this.lblFromTo2.Name = "lblFromTo2";
            this.lblFromTo2.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo2.TabIndex = 3;
            this.lblFromTo2.Text = "~";
            // 
            // lblFromTo3
            // 
            this.lblFromTo3.AutoSize = true;
            this.lblFromTo3.Location = new System.Drawing.Point(556, 69);
            this.lblFromTo3.Name = "lblFromTo3";
            this.lblFromTo3.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo3.TabIndex = 3;
            this.lblFromTo3.Text = "~";
            // 
            // lblSet5
            // 
            this.lblSet5.AutoSize = true;
            this.lblSet5.Location = new System.Drawing.Point(15, 147);
            this.lblSet5.Name = "lblSet5";
            this.lblSet5.Size = new System.Drawing.Size(61, 12);
            this.lblSet5.TabIndex = 3;
            this.lblSet5.Text = "#제 5 설정";
            // 
            // lblSet4
            // 
            this.lblSet4.AutoSize = true;
            this.lblSet4.Location = new System.Drawing.Point(15, 121);
            this.lblSet4.Name = "lblSet4";
            this.lblSet4.Size = new System.Drawing.Size(61, 12);
            this.lblSet4.TabIndex = 3;
            this.lblSet4.Text = "#제 4 설정";
            // 
            // lblSet3
            // 
            this.lblSet3.AutoSize = true;
            this.lblSet3.Location = new System.Drawing.Point(15, 97);
            this.lblSet3.Name = "lblSet3";
            this.lblSet3.Size = new System.Drawing.Size(61, 12);
            this.lblSet3.TabIndex = 3;
            this.lblSet3.Text = "#제 3 설정";
            // 
            // lblSet2
            // 
            this.lblSet2.AutoSize = true;
            this.lblSet2.Location = new System.Drawing.Point(15, 71);
            this.lblSet2.Name = "lblSet2";
            this.lblSet2.Size = new System.Drawing.Size(63, 12);
            this.lblSet2.TabIndex = 3;
            this.lblSet2.Text = "@제 2설정";
            // 
            // lblSet1
            // 
            this.lblSet1.AutoSize = true;
            this.lblSet1.Location = new System.Drawing.Point(15, 43);
            this.lblSet1.Name = "lblSet1";
            this.lblSet1.Size = new System.Drawing.Size(61, 12);
            this.lblSet1.TabIndex = 3;
            this.lblSet1.Text = "#제 1 설정";
            // 
            // lblTime2
            // 
            this.lblTime2.AutoSize = true;
            this.lblTime2.Location = new System.Drawing.Point(584, 16);
            this.lblTime2.Name = "lblTime2";
            this.lblTime2.Size = new System.Drawing.Size(41, 12);
            this.lblTime2.TabIndex = 1;
            this.lblTime2.Text = "#시간2";
            // 
            // lblTime1
            // 
            this.lblTime1.AutoSize = true;
            this.lblTime1.Location = new System.Drawing.Point(497, 16);
            this.lblTime1.Name = "lblTime1";
            this.lblTime1.Size = new System.Drawing.Size(41, 12);
            this.lblTime1.TabIndex = 1;
            this.lblTime1.Text = "#시간1";
            // 
            // lblShiftType
            // 
            this.lblShiftType.AutoSize = true;
            this.lblShiftType.Location = new System.Drawing.Point(305, 16);
            this.lblShiftType.Name = "lblShiftType";
            this.lblShiftType.Size = new System.Drawing.Size(63, 12);
            this.lblShiftType.TabIndex = 1;
            this.lblShiftType.Text = "#시간 지정";
            // 
            // lblShiftWork
            // 
            this.lblShiftWork.AutoSize = true;
            this.lblShiftWork.Location = new System.Drawing.Point(105, 16);
            this.lblShiftWork.Name = "lblShiftWork";
            this.lblShiftWork.Size = new System.Drawing.Size(63, 12);
            this.lblShiftWork.TabIndex = 1;
            this.lblShiftWork.Text = "#근무 지정";
            // 
            // cbbShift5_Type
            // 
            this.cbbShift5_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift5_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift5_Type.FormattingEnabled = true;
            this.cbbShift5_Type.Location = new System.Drawing.Point(197, 144);
            this.cbbShift5_Type.Name = "cbbShift5_Type";
            this.cbbShift5_Type.Size = new System.Drawing.Size(277, 20);
            this.cbbShift5_Type.TabIndex = 24;
            this.cbbShift5_Type.SelectedIndexChanged += new System.EventHandler(this.cbbShift5_Type_SelectedIndexChanged);
            // 
            // cbbShift5_Work
            // 
            this.cbbShift5_Work.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift5_Work.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift5_Work.FormattingEnabled = true;
            this.cbbShift5_Work.Location = new System.Drawing.Point(81, 144);
            this.cbbShift5_Work.Name = "cbbShift5_Work";
            this.cbbShift5_Work.Size = new System.Drawing.Size(110, 20);
            this.cbbShift5_Work.TabIndex = 23;
            this.cbbShift5_Work.SelectedIndexChanged += new System.EventHandler(this.cbbShift5_Work_SelectedIndexChanged);
            // 
            // cbbShift4_Type
            // 
            this.cbbShift4_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift4_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift4_Type.FormattingEnabled = true;
            this.cbbShift4_Type.Location = new System.Drawing.Point(197, 118);
            this.cbbShift4_Type.Name = "cbbShift4_Type";
            this.cbbShift4_Type.Size = new System.Drawing.Size(277, 20);
            this.cbbShift4_Type.TabIndex = 20;
            this.cbbShift4_Type.SelectedIndexChanged += new System.EventHandler(this.cbbShift4_Type_SelectedIndexChanged);
            // 
            // cbbShift4_Work
            // 
            this.cbbShift4_Work.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift4_Work.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift4_Work.FormattingEnabled = true;
            this.cbbShift4_Work.Location = new System.Drawing.Point(81, 118);
            this.cbbShift4_Work.Name = "cbbShift4_Work";
            this.cbbShift4_Work.Size = new System.Drawing.Size(110, 20);
            this.cbbShift4_Work.TabIndex = 19;
            this.cbbShift4_Work.SelectedIndexChanged += new System.EventHandler(this.cbbShift4_Work_SelectedIndexChanged);
            // 
            // cbbShift3_Type
            // 
            this.cbbShift3_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift3_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift3_Type.FormattingEnabled = true;
            this.cbbShift3_Type.Location = new System.Drawing.Point(197, 92);
            this.cbbShift3_Type.Name = "cbbShift3_Type";
            this.cbbShift3_Type.Size = new System.Drawing.Size(277, 20);
            this.cbbShift3_Type.TabIndex = 16;
            this.cbbShift3_Type.SelectedIndexChanged += new System.EventHandler(this.cbbShift3_Type_SelectedIndexChanged);
            // 
            // cbbShift3_Work
            // 
            this.cbbShift3_Work.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift3_Work.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift3_Work.FormattingEnabled = true;
            this.cbbShift3_Work.Location = new System.Drawing.Point(81, 92);
            this.cbbShift3_Work.Name = "cbbShift3_Work";
            this.cbbShift3_Work.Size = new System.Drawing.Size(110, 20);
            this.cbbShift3_Work.TabIndex = 15;
            this.cbbShift3_Work.SelectedIndexChanged += new System.EventHandler(this.cbbShift3_Work_SelectedIndexChanged);
            // 
            // txtShift5_Tm2
            // 
            this.txtShift5_Tm2.Location = new System.Drawing.Point(576, 144);
            this.txtShift5_Tm2.Name = "txtShift5_Tm2";
            this.txtShift5_Tm2.Size = new System.Drawing.Size(60, 21);
            this.txtShift5_Tm2.TabIndex = 26;
            this.txtShift5_Tm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift5_Tm1
            // 
            this.txtShift5_Tm1.Location = new System.Drawing.Point(490, 144);
            this.txtShift5_Tm1.Name = "txtShift5_Tm1";
            this.txtShift5_Tm1.Size = new System.Drawing.Size(60, 21);
            this.txtShift5_Tm1.TabIndex = 25;
            this.txtShift5_Tm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift4_Tm2
            // 
            this.txtShift4_Tm2.Location = new System.Drawing.Point(576, 118);
            this.txtShift4_Tm2.Name = "txtShift4_Tm2";
            this.txtShift4_Tm2.Size = new System.Drawing.Size(60, 21);
            this.txtShift4_Tm2.TabIndex = 22;
            this.txtShift4_Tm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift4_Tm1
            // 
            this.txtShift4_Tm1.Location = new System.Drawing.Point(490, 118);
            this.txtShift4_Tm1.Name = "txtShift4_Tm1";
            this.txtShift4_Tm1.Size = new System.Drawing.Size(60, 21);
            this.txtShift4_Tm1.TabIndex = 21;
            this.txtShift4_Tm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift3_Tm2
            // 
            this.txtShift3_Tm2.Location = new System.Drawing.Point(576, 92);
            this.txtShift3_Tm2.Name = "txtShift3_Tm2";
            this.txtShift3_Tm2.Size = new System.Drawing.Size(60, 21);
            this.txtShift3_Tm2.TabIndex = 18;
            this.txtShift3_Tm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift3_Tm1
            // 
            this.txtShift3_Tm1.Location = new System.Drawing.Point(490, 92);
            this.txtShift3_Tm1.Name = "txtShift3_Tm1";
            this.txtShift3_Tm1.Size = new System.Drawing.Size(60, 21);
            this.txtShift3_Tm1.TabIndex = 17;
            this.txtShift3_Tm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift2_Tm2
            // 
            this.txtShift2_Tm2.Location = new System.Drawing.Point(576, 66);
            this.txtShift2_Tm2.Name = "txtShift2_Tm2";
            this.txtShift2_Tm2.Size = new System.Drawing.Size(60, 21);
            this.txtShift2_Tm2.TabIndex = 14;
            this.txtShift2_Tm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift1_Tm2
            // 
            this.txtShift1_Tm2.Location = new System.Drawing.Point(576, 40);
            this.txtShift1_Tm2.Name = "txtShift1_Tm2";
            this.txtShift1_Tm2.Size = new System.Drawing.Size(60, 21);
            this.txtShift1_Tm2.TabIndex = 10;
            this.txtShift1_Tm2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift2_Tm1
            // 
            this.txtShift2_Tm1.Location = new System.Drawing.Point(490, 66);
            this.txtShift2_Tm1.Name = "txtShift2_Tm1";
            this.txtShift2_Tm1.Size = new System.Drawing.Size(60, 21);
            this.txtShift2_Tm1.TabIndex = 13;
            this.txtShift2_Tm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtShift1_Tm1
            // 
            this.txtShift1_Tm1.Location = new System.Drawing.Point(490, 40);
            this.txtShift1_Tm1.Name = "txtShift1_Tm1";
            this.txtShift1_Tm1.Size = new System.Drawing.Size(60, 21);
            this.txtShift1_Tm1.TabIndex = 9;
            this.txtShift1_Tm1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbbShift2_Type
            // 
            this.cbbShift2_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift2_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift2_Type.FormattingEnabled = true;
            this.cbbShift2_Type.Location = new System.Drawing.Point(197, 66);
            this.cbbShift2_Type.Name = "cbbShift2_Type";
            this.cbbShift2_Type.Size = new System.Drawing.Size(277, 20);
            this.cbbShift2_Type.TabIndex = 12;
            this.cbbShift2_Type.SelectedIndexChanged += new System.EventHandler(this.cbbShift2_Type_SelectedIndexChanged);
            // 
            // cbbShift2_Work
            // 
            this.cbbShift2_Work.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift2_Work.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift2_Work.FormattingEnabled = true;
            this.cbbShift2_Work.Location = new System.Drawing.Point(81, 66);
            this.cbbShift2_Work.Name = "cbbShift2_Work";
            this.cbbShift2_Work.Size = new System.Drawing.Size(110, 20);
            this.cbbShift2_Work.TabIndex = 11;
            this.cbbShift2_Work.SelectedIndexChanged += new System.EventHandler(this.cbbShift2_Work_SelectedIndexChanged);
            // 
            // cbbShift1_Type
            // 
            this.cbbShift1_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift1_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift1_Type.FormattingEnabled = true;
            this.cbbShift1_Type.Location = new System.Drawing.Point(197, 40);
            this.cbbShift1_Type.Name = "cbbShift1_Type";
            this.cbbShift1_Type.Size = new System.Drawing.Size(277, 20);
            this.cbbShift1_Type.TabIndex = 8;
            this.cbbShift1_Type.SelectedIndexChanged += new System.EventHandler(this.cbbShift1_Type_SelectedIndexChanged);
            // 
            // cbbShift1_Work
            // 
            this.cbbShift1_Work.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbShift1_Work.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbShift1_Work.FormattingEnabled = true;
            this.cbbShift1_Work.Location = new System.Drawing.Point(81, 40);
            this.cbbShift1_Work.Name = "cbbShift1_Work";
            this.cbbShift1_Work.Size = new System.Drawing.Size(110, 20);
            this.cbbShift1_Work.TabIndex = 7;
            this.cbbShift1_Work.SelectedIndexChanged += new System.EventHandler(this.cbbShift1_Work_SelectedIndexChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(526, 599);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 27);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(612, 599);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 27);
            this.btnClose.TabIndex = 18;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnModify
            // 
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnModify.ForeColor = System.Drawing.Color.White;
            this.btnModify.Location = new System.Drawing.Point(440, 599);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 27);
            this.btnModify.TabIndex = 17;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonText = "#등록";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnRegist.ForeColor = System.Drawing.Color.White;
            this.btnRegist.Location = new System.Drawing.Point(354, 599);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(80, 27);
            this.btnRegist.TabIndex = 15;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // RegWorkShiftFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#근태 관리 기준을 설정합니다. 기본 근무 시간 및 근태 처리 기준의 기본사항을 등록합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(653, 65);
            this.ClientSize = new System.Drawing.Size(733, 655);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.grbSetWorkTime);
            this.Controls.Add(this.lblTimeSample);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.grbInputInfo);
            this.Controls.Add(this.grbSetinOut);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegWorkShiftFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegWorkShiftFm";
            this.Load += new System.EventHandler(this.RegWorkShiftFm_Load);
            this.Controls.SetChildIndex(this.grbSetinOut, 0);
            this.Controls.SetChildIndex(this.grbInputInfo, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.lblTimeSample, 0);
            this.Controls.SetChildIndex(this.grbSetWorkTime, 0);
            this.Controls.SetChildIndex(this.btnRegist, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.grbInputInfo.ResumeLayout(false);
            this.grbInputInfo.PerformLayout();
            this.grbSetinOut.ResumeLayout(false);
            this.grbSetinOut.PerformLayout();
            this.grbSetWorkTime.ResumeLayout(false);
            this.grbSetWorkTime.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lsvData;
        private System.Windows.Forms.GroupBox grbInputInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtName;
        private unis.controls.TextBoxEx txtCode;
        private System.Windows.Forms.GroupBox grbSetinOut;
        private System.Windows.Forms.ComboBox cbbInoutMode;
        private System.Windows.Forms.Label lblTimeSample;
        private unis.controls.CheckBoxEx chkIgnoreAbsent;
        private unis.controls.CheckBoxEx chkMultiRange;
        private unis.controls.CheckBoxEx chkLackTime;
        private unis.controls.CheckBoxEx chkLateTime;
        private System.Windows.Forms.TextBox txtLackTime;
        private System.Windows.Forms.TextBox txtLateTime;
        private System.Windows.Forms.TextBox txtRangeTm2;
        private System.Windows.Forms.TextBox txtRangeTm1;
        private System.Windows.Forms.Label lblRangeTime;
        private System.Windows.Forms.Label lblInoutMode;
        private System.Windows.Forms.GroupBox grbSetWorkTime;
        private System.Windows.Forms.Label lblTime2;
        private System.Windows.Forms.Label lblTime1;
        private System.Windows.Forms.Label lblShiftType;
        private System.Windows.Forms.Label lblShiftWork;
        private System.Windows.Forms.ComboBox cbbShift5_Type;
        private System.Windows.Forms.ComboBox cbbShift5_Work;
        private System.Windows.Forms.ComboBox cbbShift4_Type;
        private System.Windows.Forms.ComboBox cbbShift4_Work;
        private System.Windows.Forms.ComboBox cbbShift3_Type;
        private System.Windows.Forms.ComboBox cbbShift3_Work;
        private System.Windows.Forms.TextBox txtShift5_Tm2;
        private System.Windows.Forms.TextBox txtShift5_Tm1;
        private System.Windows.Forms.TextBox txtShift4_Tm2;
        private System.Windows.Forms.TextBox txtShift4_Tm1;
        private System.Windows.Forms.TextBox txtShift3_Tm2;
        private System.Windows.Forms.TextBox txtShift3_Tm1;
        private System.Windows.Forms.TextBox txtShift2_Tm2;
        private System.Windows.Forms.TextBox txtShift1_Tm2;
        private System.Windows.Forms.TextBox txtShift2_Tm1;
        private System.Windows.Forms.TextBox txtShift1_Tm1;
        private System.Windows.Forms.ComboBox cbbShift2_Type;
        private System.Windows.Forms.ComboBox cbbShift2_Work;
        private System.Windows.Forms.ComboBox cbbShift1_Type;
        private System.Windows.Forms.ComboBox cbbShift1_Work;
        private System.Windows.Forms.Label lblFromTo3;
        private System.Windows.Forms.Label lblSet5;
        private System.Windows.Forms.Label lblSet4;
        private System.Windows.Forms.Label lblSet3;
        private System.Windows.Forms.Label lblSet2;
        private System.Windows.Forms.Label lblSet1;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Label lblFromTo1;
        private System.Windows.Forms.Label lblFromTo6;
        private System.Windows.Forms.Label lblFromTo5;
        private System.Windows.Forms.Label lblFromTo4;
        private System.Windows.Forms.Label lblFromTo2;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnModify;
        private unis.controls.ColorButton btnRegist;
        private unis.controls.ColorButton btnDetailInout;
        private unis.controls.ColorButton btnDetailWorkShift;

    }
}