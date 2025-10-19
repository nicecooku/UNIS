namespace unis.presentation.view.work
{
    partial class SetDetailInoutFm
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
            this.txtRangeTm2 = new System.Windows.Forms.TextBox();
            this.txtRangeTm1 = new System.Windows.Forms.TextBox();
            this.grbAutoRecord = new System.Windows.Forms.GroupBox();
            this.chkAutoOut = new unis.controls.CheckBoxEx();
            this.chkAutoIn = new unis.controls.CheckBoxEx();
            this.txtAutoOutTime = new System.Windows.Forms.TextBox();
            this.txtAutoInTime = new System.Windows.Forms.TextBox();
            this.grbExceptRecord = new System.Windows.Forms.GroupBox();
            this.lblExceptInMode = new System.Windows.Forms.Label();
            this.lblExceptRtnMode = new System.Windows.Forms.Label();
            this.cbbExceptInMode = new System.Windows.Forms.ComboBox();
            this.cbbExceptRtnMode = new System.Windows.Forms.ComboBox();
            this.chkExceptOut = new unis.controls.CheckBoxEx();
            this.chkExceptExit = new unis.controls.CheckBoxEx();
            this.grbExceptTime = new System.Windows.Forms.GroupBox();
            this.lblFromTo5 = new System.Windows.Forms.Label();
            this.lblFromTo4 = new System.Windows.Forms.Label();
            this.lblFromTo3 = new System.Windows.Forms.Label();
            this.chkExcept5 = new unis.controls.CheckBoxEx();
            this.chkExcept4 = new unis.controls.CheckBoxEx();
            this.chkExcept3 = new unis.controls.CheckBoxEx();
            this.chkExcept2 = new unis.controls.CheckBoxEx();
            this.chkExcept1 = new unis.controls.CheckBoxEx();
            this.lblFromTo2 = new System.Windows.Forms.Label();
            this.lblFromTo1 = new System.Windows.Forms.Label();
            this.txtExcept5Tm2 = new System.Windows.Forms.TextBox();
            this.txtExcept4Tm2 = new System.Windows.Forms.TextBox();
            this.txtExcept3Tm2 = new System.Windows.Forms.TextBox();
            this.txtExcept2Tm2 = new System.Windows.Forms.TextBox();
            this.txtExcept1Tm2 = new System.Windows.Forms.TextBox();
            this.txtExcept5Tm1 = new System.Windows.Forms.TextBox();
            this.txtExcept4Tm1 = new System.Windows.Forms.TextBox();
            this.txtExcept3Tm1 = new System.Windows.Forms.TextBox();
            this.txtExcept2Tm1 = new System.Windows.Forms.TextBox();
            this.txtExcept1Tm1 = new System.Windows.Forms.TextBox();
            this.grbMultiRange = new System.Windows.Forms.GroupBox();
            this.chkRange4 = new unis.controls.CheckBoxEx();
            this.chkRange3 = new unis.controls.CheckBoxEx();
            this.chkRange2 = new unis.controls.CheckBoxEx();
            this.chkRange1 = new unis.controls.CheckBoxEx();
            this.lblFromTo9 = new System.Windows.Forms.Label();
            this.lblFromTo8 = new System.Windows.Forms.Label();
            this.lblFromTo7 = new System.Windows.Forms.Label();
            this.lblFromTo6 = new System.Windows.Forms.Label();
            this.txtRange4Tm2 = new System.Windows.Forms.TextBox();
            this.txtRange3Tm2 = new System.Windows.Forms.TextBox();
            this.txtRange2Tm2 = new System.Windows.Forms.TextBox();
            this.txtRange1Tm2 = new System.Windows.Forms.TextBox();
            this.txtRange4Tm1 = new System.Windows.Forms.TextBox();
            this.txtRange3Tm1 = new System.Windows.Forms.TextBox();
            this.txtRange2Tm1 = new System.Windows.Forms.TextBox();
            this.txtRange1Tm1 = new System.Windows.Forms.TextBox();
            this.lblRangeTime = new System.Windows.Forms.Label();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.grbAutoRecord.SuspendLayout();
            this.grbExceptRecord.SuspendLayout();
            this.grbExceptTime.SuspendLayout();
            this.grbMultiRange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // txtRangeTm2
            // 
            this.txtRangeTm2.Location = new System.Drawing.Point(259, 129);
            this.txtRangeTm2.Name = "txtRangeTm2";
            this.txtRangeTm2.Size = new System.Drawing.Size(44, 21);
            this.txtRangeTm2.TabIndex = 8;
            // 
            // txtRangeTm1
            // 
            this.txtRangeTm1.Location = new System.Drawing.Point(194, 129);
            this.txtRangeTm1.Name = "txtRangeTm1";
            this.txtRangeTm1.Size = new System.Drawing.Size(44, 21);
            this.txtRangeTm1.TabIndex = 8;
            // 
            // grbAutoRecord
            // 
            this.grbAutoRecord.Controls.Add(this.chkAutoOut);
            this.grbAutoRecord.Controls.Add(this.chkAutoIn);
            this.grbAutoRecord.Controls.Add(this.txtAutoOutTime);
            this.grbAutoRecord.Controls.Add(this.txtAutoInTime);
            this.grbAutoRecord.Location = new System.Drawing.Point(40, 156);
            this.grbAutoRecord.Name = "grbAutoRecord";
            this.grbAutoRecord.Size = new System.Drawing.Size(277, 97);
            this.grbAutoRecord.TabIndex = 9;
            this.grbAutoRecord.TabStop = false;
            this.grbAutoRecord.Text = "#자동 기록 생성";
            // 
            // chkAutoOut
            // 
            this.chkAutoOut.AutoSize = true;
            this.chkAutoOut.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoOut.Checked = false;
            this.chkAutoOut.CheckedImg = null;
            this.chkAutoOut.CheckText = "#퇴근 자동 생성";
            this.chkAutoOut.Location = new System.Drawing.Point(17, 49);
            this.chkAutoOut.Name = "chkAutoOut";
            this.chkAutoOut.NotCheckedImg = null;
            this.chkAutoOut.Size = new System.Drawing.Size(113, 18);
            this.chkAutoOut.TabIndex = 1;
            this.chkAutoOut.CheckedChanged += new System.EventHandler(this.chkAutoOut_CheckedChanged);
            // 
            // chkAutoIn
            // 
            this.chkAutoIn.AutoSize = true;
            this.chkAutoIn.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoIn.Checked = false;
            this.chkAutoIn.CheckedImg = null;
            this.chkAutoIn.CheckText = "#출근 자동 생성";
            this.chkAutoIn.Location = new System.Drawing.Point(17, 22);
            this.chkAutoIn.Name = "chkAutoIn";
            this.chkAutoIn.NotCheckedImg = null;
            this.chkAutoIn.Size = new System.Drawing.Size(113, 18);
            this.chkAutoIn.TabIndex = 1;
            this.chkAutoIn.CheckedChanged += new System.EventHandler(this.chkAutoIn_CheckedChanged);
            // 
            // txtAutoOutTime
            // 
            this.txtAutoOutTime.Location = new System.Drawing.Point(152, 47);
            this.txtAutoOutTime.Name = "txtAutoOutTime";
            this.txtAutoOutTime.Size = new System.Drawing.Size(100, 21);
            this.txtAutoOutTime.TabIndex = 0;
            // 
            // txtAutoInTime
            // 
            this.txtAutoInTime.Location = new System.Drawing.Point(152, 20);
            this.txtAutoInTime.Name = "txtAutoInTime";
            this.txtAutoInTime.Size = new System.Drawing.Size(100, 21);
            this.txtAutoInTime.TabIndex = 0;
            // 
            // grbExceptRecord
            // 
            this.grbExceptRecord.Controls.Add(this.lblExceptInMode);
            this.grbExceptRecord.Controls.Add(this.lblExceptRtnMode);
            this.grbExceptRecord.Controls.Add(this.cbbExceptInMode);
            this.grbExceptRecord.Controls.Add(this.cbbExceptRtnMode);
            this.grbExceptRecord.Controls.Add(this.chkExceptOut);
            this.grbExceptRecord.Controls.Add(this.chkExceptExit);
            this.grbExceptRecord.Location = new System.Drawing.Point(323, 132);
            this.grbExceptRecord.Name = "grbExceptRecord";
            this.grbExceptRecord.Size = new System.Drawing.Size(277, 121);
            this.grbExceptRecord.TabIndex = 10;
            this.grbExceptRecord.TabStop = false;
            this.grbExceptRecord.Text = "#기록 제외 시간 설정";
            // 
            // lblExceptInMode
            // 
            this.lblExceptInMode.AutoSize = true;
            this.lblExceptInMode.Location = new System.Drawing.Point(18, 90);
            this.lblExceptInMode.Name = "lblExceptInMode";
            this.lblExceptInMode.Size = new System.Drawing.Size(63, 12);
            this.lblExceptInMode.TabIndex = 2;
            this.lblExceptInMode.Text = "#출근 모드";
            // 
            // lblExceptRtnMode
            // 
            this.lblExceptRtnMode.AutoSize = true;
            this.lblExceptRtnMode.Location = new System.Drawing.Point(18, 43);
            this.lblExceptRtnMode.Name = "lblExceptRtnMode";
            this.lblExceptRtnMode.Size = new System.Drawing.Size(63, 12);
            this.lblExceptRtnMode.TabIndex = 2;
            this.lblExceptRtnMode.Text = "#복귀 모드";
            // 
            // cbbExceptInMode
            // 
            this.cbbExceptInMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbExceptInMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbExceptInMode.FormattingEnabled = true;
            this.cbbExceptInMode.Location = new System.Drawing.Point(130, 87);
            this.cbbExceptInMode.Name = "cbbExceptInMode";
            this.cbbExceptInMode.Size = new System.Drawing.Size(121, 20);
            this.cbbExceptInMode.TabIndex = 1;
            // 
            // cbbExceptRtnMode
            // 
            this.cbbExceptRtnMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbExceptRtnMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbExceptRtnMode.FormattingEnabled = true;
            this.cbbExceptRtnMode.Location = new System.Drawing.Point(130, 40);
            this.cbbExceptRtnMode.Name = "cbbExceptRtnMode";
            this.cbbExceptRtnMode.Size = new System.Drawing.Size(121, 20);
            this.cbbExceptRtnMode.TabIndex = 1;
            // 
            // chkExceptOut
            // 
            this.chkExceptOut.AutoSize = true;
            this.chkExceptOut.BackColor = System.Drawing.Color.Transparent;
            this.chkExceptOut.Checked = false;
            this.chkExceptOut.CheckedImg = null;
            this.chkExceptOut.CheckText = "#중퇴 시간 제외";
            this.chkExceptOut.Location = new System.Drawing.Point(18, 67);
            this.chkExceptOut.Name = "chkExceptOut";
            this.chkExceptOut.NotCheckedImg = null;
            this.chkExceptOut.Size = new System.Drawing.Size(113, 18);
            this.chkExceptOut.TabIndex = 0;
            this.chkExceptOut.CheckedChanged += new System.EventHandler(this.chkExceptOut_CheckedChanged);
            // 
            // chkExceptExit
            // 
            this.chkExceptExit.AutoSize = true;
            this.chkExceptExit.BackColor = System.Drawing.Color.Transparent;
            this.chkExceptExit.Checked = false;
            this.chkExceptExit.CheckedImg = null;
            this.chkExceptExit.CheckText = "#외출 시간 제외";
            this.chkExceptExit.Location = new System.Drawing.Point(18, 20);
            this.chkExceptExit.Name = "chkExceptExit";
            this.chkExceptExit.NotCheckedImg = null;
            this.chkExceptExit.Size = new System.Drawing.Size(113, 18);
            this.chkExceptExit.TabIndex = 0;
            this.chkExceptExit.CheckedChanged += new System.EventHandler(this.chkExceptExit_CheckedChanged);
            // 
            // grbExceptTime
            // 
            this.grbExceptTime.Controls.Add(this.lblFromTo5);
            this.grbExceptTime.Controls.Add(this.lblFromTo4);
            this.grbExceptTime.Controls.Add(this.lblFromTo3);
            this.grbExceptTime.Controls.Add(this.chkExcept5);
            this.grbExceptTime.Controls.Add(this.chkExcept4);
            this.grbExceptTime.Controls.Add(this.chkExcept3);
            this.grbExceptTime.Controls.Add(this.chkExcept2);
            this.grbExceptTime.Controls.Add(this.chkExcept1);
            this.grbExceptTime.Controls.Add(this.lblFromTo2);
            this.grbExceptTime.Controls.Add(this.lblFromTo1);
            this.grbExceptTime.Controls.Add(this.txtExcept5Tm2);
            this.grbExceptTime.Controls.Add(this.txtExcept4Tm2);
            this.grbExceptTime.Controls.Add(this.txtExcept3Tm2);
            this.grbExceptTime.Controls.Add(this.txtExcept2Tm2);
            this.grbExceptTime.Controls.Add(this.txtExcept1Tm2);
            this.grbExceptTime.Controls.Add(this.txtExcept5Tm1);
            this.grbExceptTime.Controls.Add(this.txtExcept4Tm1);
            this.grbExceptTime.Controls.Add(this.txtExcept3Tm1);
            this.grbExceptTime.Controls.Add(this.txtExcept2Tm1);
            this.grbExceptTime.Controls.Add(this.txtExcept1Tm1);
            this.grbExceptTime.Location = new System.Drawing.Point(40, 269);
            this.grbExceptTime.Name = "grbExceptTime";
            this.grbExceptTime.Size = new System.Drawing.Size(277, 158);
            this.grbExceptTime.TabIndex = 11;
            this.grbExceptTime.TabStop = false;
            this.grbExceptTime.Text = "#고정 제외 시간 설정";
            // 
            // lblFromTo5
            // 
            this.lblFromTo5.AutoSize = true;
            this.lblFromTo5.Location = new System.Drawing.Point(185, 127);
            this.lblFromTo5.Name = "lblFromTo5";
            this.lblFromTo5.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo5.TabIndex = 1;
            this.lblFromTo5.Text = "~";
            // 
            // lblFromTo4
            // 
            this.lblFromTo4.AutoSize = true;
            this.lblFromTo4.Location = new System.Drawing.Point(185, 100);
            this.lblFromTo4.Name = "lblFromTo4";
            this.lblFromTo4.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo4.TabIndex = 1;
            this.lblFromTo4.Text = "~";
            // 
            // lblFromTo3
            // 
            this.lblFromTo3.AutoSize = true;
            this.lblFromTo3.Location = new System.Drawing.Point(185, 73);
            this.lblFromTo3.Name = "lblFromTo3";
            this.lblFromTo3.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo3.TabIndex = 1;
            this.lblFromTo3.Text = "~";
            // 
            // chkExcept5
            // 
            this.chkExcept5.AutoSize = true;
            this.chkExcept5.BackColor = System.Drawing.Color.Transparent;
            this.chkExcept5.Checked = false;
            this.chkExcept5.CheckedImg = null;
            this.chkExcept5.CheckText = "#제외5";
            this.chkExcept5.Location = new System.Drawing.Point(17, 128);
            this.chkExcept5.Name = "chkExcept5";
            this.chkExcept5.NotCheckedImg = null;
            this.chkExcept5.Size = new System.Drawing.Size(63, 18);
            this.chkExcept5.TabIndex = 2;
            this.chkExcept5.CheckedChanged += new System.EventHandler(this.chkExcept5_CheckedChanged);
            // 
            // chkExcept4
            // 
            this.chkExcept4.AutoSize = true;
            this.chkExcept4.BackColor = System.Drawing.Color.Transparent;
            this.chkExcept4.Checked = false;
            this.chkExcept4.CheckedImg = null;
            this.chkExcept4.CheckText = "#제외4";
            this.chkExcept4.Location = new System.Drawing.Point(17, 101);
            this.chkExcept4.Name = "chkExcept4";
            this.chkExcept4.NotCheckedImg = null;
            this.chkExcept4.Size = new System.Drawing.Size(63, 18);
            this.chkExcept4.TabIndex = 2;
            this.chkExcept4.CheckedChanged += new System.EventHandler(this.chkExcept4_CheckedChanged);
            // 
            // chkExcept3
            // 
            this.chkExcept3.AutoSize = true;
            this.chkExcept3.BackColor = System.Drawing.Color.Transparent;
            this.chkExcept3.Checked = false;
            this.chkExcept3.CheckedImg = null;
            this.chkExcept3.CheckText = "#제외3";
            this.chkExcept3.Location = new System.Drawing.Point(17, 74);
            this.chkExcept3.Name = "chkExcept3";
            this.chkExcept3.NotCheckedImg = null;
            this.chkExcept3.Size = new System.Drawing.Size(63, 18);
            this.chkExcept3.TabIndex = 2;
            this.chkExcept3.CheckedChanged += new System.EventHandler(this.chkExcept3_CheckedChanged);
            // 
            // chkExcept2
            // 
            this.chkExcept2.AutoSize = true;
            this.chkExcept2.BackColor = System.Drawing.Color.Transparent;
            this.chkExcept2.Checked = false;
            this.chkExcept2.CheckedImg = null;
            this.chkExcept2.CheckText = "#제외2";
            this.chkExcept2.Location = new System.Drawing.Point(17, 47);
            this.chkExcept2.Name = "chkExcept2";
            this.chkExcept2.NotCheckedImg = null;
            this.chkExcept2.Size = new System.Drawing.Size(63, 18);
            this.chkExcept2.TabIndex = 2;
            this.chkExcept2.CheckedChanged += new System.EventHandler(this.chkExcept2_CheckedChanged);
            // 
            // chkExcept1
            // 
            this.chkExcept1.AutoSize = true;
            this.chkExcept1.BackColor = System.Drawing.Color.Transparent;
            this.chkExcept1.Checked = false;
            this.chkExcept1.CheckedImg = null;
            this.chkExcept1.CheckText = "#제외1";
            this.chkExcept1.Location = new System.Drawing.Point(17, 20);
            this.chkExcept1.Name = "chkExcept1";
            this.chkExcept1.NotCheckedImg = null;
            this.chkExcept1.Size = new System.Drawing.Size(63, 18);
            this.chkExcept1.TabIndex = 2;
            this.chkExcept1.CheckedChanged += new System.EventHandler(this.chkExcept1_CheckedChanged);
            // 
            // lblFromTo2
            // 
            this.lblFromTo2.AutoSize = true;
            this.lblFromTo2.Location = new System.Drawing.Point(185, 46);
            this.lblFromTo2.Name = "lblFromTo2";
            this.lblFromTo2.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo2.TabIndex = 1;
            this.lblFromTo2.Text = "~";
            // 
            // lblFromTo1
            // 
            this.lblFromTo1.AutoSize = true;
            this.lblFromTo1.Location = new System.Drawing.Point(185, 19);
            this.lblFromTo1.Name = "lblFromTo1";
            this.lblFromTo1.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo1.TabIndex = 1;
            this.lblFromTo1.Text = "~";
            // 
            // txtExcept5Tm2
            // 
            this.txtExcept5Tm2.Location = new System.Drawing.Point(205, 127);
            this.txtExcept5Tm2.Name = "txtExcept5Tm2";
            this.txtExcept5Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtExcept5Tm2.TabIndex = 0;
            // 
            // txtExcept4Tm2
            // 
            this.txtExcept4Tm2.Location = new System.Drawing.Point(205, 100);
            this.txtExcept4Tm2.Name = "txtExcept4Tm2";
            this.txtExcept4Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtExcept4Tm2.TabIndex = 0;
            // 
            // txtExcept3Tm2
            // 
            this.txtExcept3Tm2.Location = new System.Drawing.Point(205, 73);
            this.txtExcept3Tm2.Name = "txtExcept3Tm2";
            this.txtExcept3Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtExcept3Tm2.TabIndex = 0;
            // 
            // txtExcept2Tm2
            // 
            this.txtExcept2Tm2.Location = new System.Drawing.Point(205, 46);
            this.txtExcept2Tm2.Name = "txtExcept2Tm2";
            this.txtExcept2Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtExcept2Tm2.TabIndex = 0;
            // 
            // txtExcept1Tm2
            // 
            this.txtExcept1Tm2.Location = new System.Drawing.Point(205, 19);
            this.txtExcept1Tm2.Name = "txtExcept1Tm2";
            this.txtExcept1Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtExcept1Tm2.TabIndex = 0;
            // 
            // txtExcept5Tm1
            // 
            this.txtExcept5Tm1.Location = new System.Drawing.Point(131, 127);
            this.txtExcept5Tm1.Name = "txtExcept5Tm1";
            this.txtExcept5Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtExcept5Tm1.TabIndex = 0;
            // 
            // txtExcept4Tm1
            // 
            this.txtExcept4Tm1.Location = new System.Drawing.Point(131, 100);
            this.txtExcept4Tm1.Name = "txtExcept4Tm1";
            this.txtExcept4Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtExcept4Tm1.TabIndex = 0;
            // 
            // txtExcept3Tm1
            // 
            this.txtExcept3Tm1.Location = new System.Drawing.Point(131, 73);
            this.txtExcept3Tm1.Name = "txtExcept3Tm1";
            this.txtExcept3Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtExcept3Tm1.TabIndex = 0;
            // 
            // txtExcept2Tm1
            // 
            this.txtExcept2Tm1.Location = new System.Drawing.Point(131, 46);
            this.txtExcept2Tm1.Name = "txtExcept2Tm1";
            this.txtExcept2Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtExcept2Tm1.TabIndex = 0;
            // 
            // txtExcept1Tm1
            // 
            this.txtExcept1Tm1.Location = new System.Drawing.Point(131, 19);
            this.txtExcept1Tm1.Name = "txtExcept1Tm1";
            this.txtExcept1Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtExcept1Tm1.TabIndex = 0;
            // 
            // grbMultiRange
            // 
            this.grbMultiRange.Controls.Add(this.chkRange4);
            this.grbMultiRange.Controls.Add(this.chkRange3);
            this.grbMultiRange.Controls.Add(this.chkRange2);
            this.grbMultiRange.Controls.Add(this.chkRange1);
            this.grbMultiRange.Controls.Add(this.lblFromTo9);
            this.grbMultiRange.Controls.Add(this.lblFromTo8);
            this.grbMultiRange.Controls.Add(this.lblFromTo7);
            this.grbMultiRange.Controls.Add(this.lblFromTo6);
            this.grbMultiRange.Controls.Add(this.txtRange4Tm2);
            this.grbMultiRange.Controls.Add(this.txtRange3Tm2);
            this.grbMultiRange.Controls.Add(this.txtRange2Tm2);
            this.grbMultiRange.Controls.Add(this.txtRange1Tm2);
            this.grbMultiRange.Controls.Add(this.txtRange4Tm1);
            this.grbMultiRange.Controls.Add(this.txtRange3Tm1);
            this.grbMultiRange.Controls.Add(this.txtRange2Tm1);
            this.grbMultiRange.Controls.Add(this.txtRange1Tm1);
            this.grbMultiRange.Location = new System.Drawing.Point(323, 269);
            this.grbMultiRange.Name = "grbMultiRange";
            this.grbMultiRange.Size = new System.Drawing.Size(277, 158);
            this.grbMultiRange.TabIndex = 11;
            this.grbMultiRange.TabStop = false;
            this.grbMultiRange.Text = "#다중 출퇴근 구간 설정";
            // 
            // chkRange4
            // 
            this.chkRange4.AutoSize = true;
            this.chkRange4.BackColor = System.Drawing.Color.Transparent;
            this.chkRange4.Checked = false;
            this.chkRange4.CheckedImg = null;
            this.chkRange4.CheckText = "#구간4";
            this.chkRange4.Location = new System.Drawing.Point(18, 101);
            this.chkRange4.Name = "chkRange4";
            this.chkRange4.NotCheckedImg = null;
            this.chkRange4.Size = new System.Drawing.Size(63, 18);
            this.chkRange4.TabIndex = 2;
            this.chkRange4.CheckedChanged += new System.EventHandler(this.chkRange4_CheckedChanged);
            // 
            // chkRange3
            // 
            this.chkRange3.AutoSize = true;
            this.chkRange3.BackColor = System.Drawing.Color.Transparent;
            this.chkRange3.Checked = false;
            this.chkRange3.CheckedImg = null;
            this.chkRange3.CheckText = "#구간3";
            this.chkRange3.Location = new System.Drawing.Point(18, 74);
            this.chkRange3.Name = "chkRange3";
            this.chkRange3.NotCheckedImg = null;
            this.chkRange3.Size = new System.Drawing.Size(63, 18);
            this.chkRange3.TabIndex = 2;
            this.chkRange3.CheckedChanged += new System.EventHandler(this.chkRange3_CheckedChanged);
            // 
            // chkRange2
            // 
            this.chkRange2.AutoSize = true;
            this.chkRange2.BackColor = System.Drawing.Color.Transparent;
            this.chkRange2.Checked = false;
            this.chkRange2.CheckedImg = null;
            this.chkRange2.CheckText = "#구간2";
            this.chkRange2.Location = new System.Drawing.Point(18, 47);
            this.chkRange2.Name = "chkRange2";
            this.chkRange2.NotCheckedImg = null;
            this.chkRange2.Size = new System.Drawing.Size(63, 18);
            this.chkRange2.TabIndex = 2;
            this.chkRange2.CheckedChanged += new System.EventHandler(this.chkRange2_CheckedChanged);
            // 
            // chkRange1
            // 
            this.chkRange1.AutoSize = true;
            this.chkRange1.BackColor = System.Drawing.Color.Transparent;
            this.chkRange1.Checked = false;
            this.chkRange1.CheckedImg = null;
            this.chkRange1.CheckText = "#구간1";
            this.chkRange1.Location = new System.Drawing.Point(18, 20);
            this.chkRange1.Name = "chkRange1";
            this.chkRange1.NotCheckedImg = null;
            this.chkRange1.Size = new System.Drawing.Size(63, 18);
            this.chkRange1.TabIndex = 2;
            this.chkRange1.CheckedChanged += new System.EventHandler(this.chkRange1_CheckedChanged);
            // 
            // lblFromTo9
            // 
            this.lblFromTo9.AutoSize = true;
            this.lblFromTo9.Location = new System.Drawing.Point(185, 101);
            this.lblFromTo9.Name = "lblFromTo9";
            this.lblFromTo9.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo9.TabIndex = 1;
            this.lblFromTo9.Text = "~";
            // 
            // lblFromTo8
            // 
            this.lblFromTo8.AutoSize = true;
            this.lblFromTo8.Location = new System.Drawing.Point(184, 74);
            this.lblFromTo8.Name = "lblFromTo8";
            this.lblFromTo8.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo8.TabIndex = 1;
            this.lblFromTo8.Text = "~";
            // 
            // lblFromTo7
            // 
            this.lblFromTo7.AutoSize = true;
            this.lblFromTo7.Location = new System.Drawing.Point(185, 47);
            this.lblFromTo7.Name = "lblFromTo7";
            this.lblFromTo7.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo7.TabIndex = 1;
            this.lblFromTo7.Text = "~";
            // 
            // lblFromTo6
            // 
            this.lblFromTo6.AutoSize = true;
            this.lblFromTo6.Location = new System.Drawing.Point(184, 20);
            this.lblFromTo6.Name = "lblFromTo6";
            this.lblFromTo6.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo6.TabIndex = 1;
            this.lblFromTo6.Text = "~";
            // 
            // txtRange4Tm2
            // 
            this.txtRange4Tm2.Location = new System.Drawing.Point(204, 101);
            this.txtRange4Tm2.Name = "txtRange4Tm2";
            this.txtRange4Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtRange4Tm2.TabIndex = 0;
            // 
            // txtRange3Tm2
            // 
            this.txtRange3Tm2.Location = new System.Drawing.Point(204, 74);
            this.txtRange3Tm2.Name = "txtRange3Tm2";
            this.txtRange3Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtRange3Tm2.TabIndex = 0;
            // 
            // txtRange2Tm2
            // 
            this.txtRange2Tm2.Location = new System.Drawing.Point(204, 47);
            this.txtRange2Tm2.Name = "txtRange2Tm2";
            this.txtRange2Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtRange2Tm2.TabIndex = 0;
            // 
            // txtRange1Tm2
            // 
            this.txtRange1Tm2.Location = new System.Drawing.Point(204, 20);
            this.txtRange1Tm2.Name = "txtRange1Tm2";
            this.txtRange1Tm2.Size = new System.Drawing.Size(48, 21);
            this.txtRange1Tm2.TabIndex = 0;
            // 
            // txtRange4Tm1
            // 
            this.txtRange4Tm1.Location = new System.Drawing.Point(130, 101);
            this.txtRange4Tm1.Name = "txtRange4Tm1";
            this.txtRange4Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtRange4Tm1.TabIndex = 0;
            // 
            // txtRange3Tm1
            // 
            this.txtRange3Tm1.Location = new System.Drawing.Point(130, 74);
            this.txtRange3Tm1.Name = "txtRange3Tm1";
            this.txtRange3Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtRange3Tm1.TabIndex = 0;
            // 
            // txtRange2Tm1
            // 
            this.txtRange2Tm1.Location = new System.Drawing.Point(130, 47);
            this.txtRange2Tm1.Name = "txtRange2Tm1";
            this.txtRange2Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtRange2Tm1.TabIndex = 0;
            // 
            // txtRange1Tm1
            // 
            this.txtRange1Tm1.Location = new System.Drawing.Point(130, 20);
            this.txtRange1Tm1.Name = "txtRange1Tm1";
            this.txtRange1Tm1.Size = new System.Drawing.Size(48, 21);
            this.txtRange1Tm1.TabIndex = 0;
            // 
            // lblRangeTime
            // 
            this.lblRangeTime.AutoSize = true;
            this.lblRangeTime.Location = new System.Drawing.Point(45, 132);
            this.lblRangeTime.Name = "lblRangeTime";
            this.lblRangeTime.Size = new System.Drawing.Size(119, 12);
            this.lblRangeTime.TabIndex = 2;
            this.lblRangeTime.Text = "#당일 근태 처리 구간";
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(239, 132);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 1;
            this.lblFromTo.Text = "~";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#닫기";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(500, 442);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 27);
            this.btnCancel.TabIndex = 34;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#설정";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(394, 442);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 27);
            this.btnApply.TabIndex = 33;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // SetDetailInoutFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "근무시간 등록 설정 중 출/퇴근 자동 생성 , 기록 제외 시간 설정, 고정 제외 시간 설정, 다중 출퇴근 구간 설정을 합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(560, 65);
            this.ClientSize = new System.Drawing.Size(640, 494);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.grbAutoRecord);
            this.Controls.Add(this.lblRangeTime);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.grbExceptRecord);
            this.Controls.Add(this.grbExceptTime);
            this.Controls.Add(this.grbMultiRange);
            this.Controls.Add(this.txtRangeTm2);
            this.Controls.Add(this.txtRangeTm1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetDetailInoutFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetDetailInoutFm";
            this.Load += new System.EventHandler(this.SetDetailInoutFm_Load);
            this.Controls.SetChildIndex(this.txtRangeTm1, 0);
            this.Controls.SetChildIndex(this.txtRangeTm2, 0);
            this.Controls.SetChildIndex(this.grbMultiRange, 0);
            this.Controls.SetChildIndex(this.grbExceptTime, 0);
            this.Controls.SetChildIndex(this.grbExceptRecord, 0);
            this.Controls.SetChildIndex(this.lblFromTo, 0);
            this.Controls.SetChildIndex(this.lblRangeTime, 0);
            this.Controls.SetChildIndex(this.grbAutoRecord, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.grbAutoRecord.ResumeLayout(false);
            this.grbAutoRecord.PerformLayout();
            this.grbExceptRecord.ResumeLayout(false);
            this.grbExceptRecord.PerformLayout();
            this.grbExceptTime.ResumeLayout(false);
            this.grbExceptTime.PerformLayout();
            this.grbMultiRange.ResumeLayout(false);
            this.grbMultiRange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtRangeTm2;
        private System.Windows.Forms.TextBox txtRangeTm1;
        private System.Windows.Forms.GroupBox grbAutoRecord;
        private System.Windows.Forms.TextBox txtAutoInTime;
        private unis.controls.CheckBoxEx chkAutoOut;
        private unis.controls.CheckBoxEx chkAutoIn;
        private System.Windows.Forms.TextBox txtAutoOutTime;
        private System.Windows.Forms.GroupBox grbExceptRecord;
        private System.Windows.Forms.Label lblExceptInMode;
        private System.Windows.Forms.Label lblExceptRtnMode;
        private System.Windows.Forms.ComboBox cbbExceptInMode;
        private System.Windows.Forms.ComboBox cbbExceptRtnMode;
        private unis.controls.CheckBoxEx chkExceptOut;
        private unis.controls.CheckBoxEx chkExceptExit;
        private System.Windows.Forms.GroupBox grbExceptTime;
        private System.Windows.Forms.Label lblFromTo5;
        private System.Windows.Forms.Label lblFromTo4;
        private System.Windows.Forms.Label lblFromTo3;
        private System.Windows.Forms.Label lblFromTo2;
        private System.Windows.Forms.Label lblFromTo1;
        private System.Windows.Forms.TextBox txtExcept5Tm2;
        private System.Windows.Forms.TextBox txtExcept4Tm2;
        private System.Windows.Forms.TextBox txtExcept3Tm2;
        private System.Windows.Forms.TextBox txtExcept2Tm2;
        private System.Windows.Forms.TextBox txtExcept1Tm2;
        private System.Windows.Forms.TextBox txtExcept5Tm1;
        private System.Windows.Forms.TextBox txtExcept4Tm1;
        private System.Windows.Forms.TextBox txtExcept3Tm1;
        private System.Windows.Forms.TextBox txtExcept2Tm1;
        private System.Windows.Forms.TextBox txtExcept1Tm1;
        private System.Windows.Forms.GroupBox grbMultiRange;
        private System.Windows.Forms.Label lblFromTo9;
        private System.Windows.Forms.Label lblFromTo8;
        private System.Windows.Forms.Label lblFromTo7;
        private System.Windows.Forms.Label lblFromTo6;
        private System.Windows.Forms.TextBox txtRange4Tm2;
        private System.Windows.Forms.TextBox txtRange3Tm2;
        private System.Windows.Forms.TextBox txtRange2Tm2;
        private System.Windows.Forms.TextBox txtRange1Tm2;
        private System.Windows.Forms.TextBox txtRange4Tm1;
        private System.Windows.Forms.TextBox txtRange3Tm1;
        private System.Windows.Forms.TextBox txtRange2Tm1;
        private System.Windows.Forms.TextBox txtRange1Tm1;
        private System.Windows.Forms.Label lblRangeTime;
        private System.Windows.Forms.Label lblFromTo;
        private unis.controls.CheckBoxEx chkExcept5;
        private unis.controls.CheckBoxEx chkExcept4;
        private unis.controls.CheckBoxEx chkExcept3;
        private unis.controls.CheckBoxEx chkExcept2;
        private unis.controls.CheckBoxEx chkExcept1;
        private unis.controls.CheckBoxEx chkRange4;
        private unis.controls.CheckBoxEx chkRange3;
        private unis.controls.CheckBoxEx chkRange2;
        private unis.controls.CheckBoxEx chkRange1;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnApply;
    }
}