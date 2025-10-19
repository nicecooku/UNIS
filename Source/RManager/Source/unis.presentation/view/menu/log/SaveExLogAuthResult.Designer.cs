namespace unis.presentation.view.menu.log
{
    partial class SaveExLogAuthResult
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
            this.lblSaveFieldOrder = new System.Windows.Forms.Label();
            this.lsvSelect = new System.Windows.Forms.ListView();
            this.col_SelectColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvAble = new System.Windows.Forms.ListView();
            this.col_ableColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbSaveOption = new System.Windows.Forms.GroupBox();
            this.lblIn = new System.Windows.Forms.Label();
            this.lblOut = new System.Windows.Forms.Label();
            this.txtMode_In = new System.Windows.Forms.TextBox();
            this.txtMode_Out = new System.Windows.Forms.TextBox();
            this.btnApply = new unis.controls.ColorButton();
            this.lblLeave = new System.Windows.Forms.Label();
            this.btnUp = new System.Windows.Forms.PictureBox();
            this.lblAttend = new System.Windows.Forms.Label();
            this.btnDown = new System.Windows.Forms.PictureBox();
            this.chkDistinct = new System.Windows.Forms.CheckBox();
            this.chkSaveOnlyInOut = new System.Windows.Forms.CheckBox();
            this.chkSaveOnlySuccess = new System.Windows.Forms.CheckBox();
            this.btnLeftAll = new unis.controls.PictureBoxEx();
            this.chkAuthModeSub = new System.Windows.Forms.CheckBox();
            this.chkLastFieldInsert = new System.Windows.Forms.CheckBox();
            this.chkFieldSeparation = new System.Windows.Forms.CheckBox();
            this.chkTerminalIDnName = new System.Windows.Forms.CheckBox();
            this.btnRightAll = new unis.controls.PictureBoxEx();
            this.txtMode_Leave = new System.Windows.Forms.TextBox();
            this.txtMode_Attend = new System.Windows.Forms.TextBox();
            this.btnLeft = new unis.controls.PictureBoxEx();
            this.chkSecond = new System.Windows.Forms.CheckBox();
            this.chkMin = new System.Windows.Forms.CheckBox();
            this.txtLastFieldInsert = new System.Windows.Forms.TextBox();
            this.chkHour = new System.Windows.Forms.CheckBox();
            this.txtFieldSeparation = new System.Windows.Forms.TextBox();
            this.chkTimeSep = new System.Windows.Forms.CheckBox();
            this.txtTerminalSep = new System.Windows.Forms.TextBox();
            this.btnRight = new unis.controls.PictureBoxEx();
            this.txtTimeSep = new System.Windows.Forms.TextBox();
            this.chkDateSep = new System.Windows.Forms.CheckBox();
            this.txtDateSep = new System.Windows.Forms.TextBox();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSave = new unis.controls.PictureBoxEx();
            this.lsvData = new unis.controls.ListViewEx();
            this.grbSaveOption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSaveFieldOrder
            // 
            this.lblSaveFieldOrder.AutoSize = true;
            this.lblSaveFieldOrder.Location = new System.Drawing.Point(6, 25);
            this.lblSaveFieldOrder.Name = "lblSaveFieldOrder";
            this.lblSaveFieldOrder.Size = new System.Drawing.Size(107, 12);
            this.lblSaveFieldOrder.TabIndex = 5;
            this.lblSaveFieldOrder.Text = "#저장 필드 및 순서";
            // 
            // lsvSelect
            // 
            this.lsvSelect.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_SelectColumn});
            this.lsvSelect.FullRowSelect = true;
            this.lsvSelect.GridLines = true;
            this.lsvSelect.Location = new System.Drawing.Point(168, 42);
            this.lsvSelect.Name = "lsvSelect";
            this.lsvSelect.Size = new System.Drawing.Size(111, 300);
            this.lsvSelect.TabIndex = 6;
            this.lsvSelect.UseCompatibleStateImageBehavior = false;
            this.lsvSelect.View = System.Windows.Forms.View.Details;
            // 
            // col_SelectColumn
            // 
            this.col_SelectColumn.Text = "#선택된 필드";
            this.col_SelectColumn.Width = 100;
            // 
            // lsvAble
            // 
            this.lsvAble.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_ableColumn});
            this.lsvAble.FullRowSelect = true;
            this.lsvAble.GridLines = true;
            this.lsvAble.Location = new System.Drawing.Point(8, 42);
            this.lsvAble.Name = "lsvAble";
            this.lsvAble.Size = new System.Drawing.Size(111, 300);
            this.lsvAble.TabIndex = 7;
            this.lsvAble.UseCompatibleStateImageBehavior = false;
            this.lsvAble.View = System.Windows.Forms.View.Details;
            // 
            // col_ableColumn
            // 
            this.col_ableColumn.Text = "#선택 가능 필드";
            this.col_ableColumn.Width = 100;
            // 
            // grbSaveOption
            // 
            this.grbSaveOption.Controls.Add(this.lblIn);
            this.grbSaveOption.Controls.Add(this.lblOut);
            this.grbSaveOption.Controls.Add(this.txtMode_In);
            this.grbSaveOption.Controls.Add(this.txtMode_Out);
            this.grbSaveOption.Controls.Add(this.btnApply);
            this.grbSaveOption.Controls.Add(this.lblLeave);
            this.grbSaveOption.Controls.Add(this.btnUp);
            this.grbSaveOption.Controls.Add(this.lblAttend);
            this.grbSaveOption.Controls.Add(this.btnDown);
            this.grbSaveOption.Controls.Add(this.chkDistinct);
            this.grbSaveOption.Controls.Add(this.chkSaveOnlyInOut);
            this.grbSaveOption.Controls.Add(this.lblSaveFieldOrder);
            this.grbSaveOption.Controls.Add(this.chkSaveOnlySuccess);
            this.grbSaveOption.Controls.Add(this.btnLeftAll);
            this.grbSaveOption.Controls.Add(this.chkAuthModeSub);
            this.grbSaveOption.Controls.Add(this.lsvAble);
            this.grbSaveOption.Controls.Add(this.chkLastFieldInsert);
            this.grbSaveOption.Controls.Add(this.chkFieldSeparation);
            this.grbSaveOption.Controls.Add(this.chkTerminalIDnName);
            this.grbSaveOption.Controls.Add(this.btnRightAll);
            this.grbSaveOption.Controls.Add(this.txtMode_Leave);
            this.grbSaveOption.Controls.Add(this.lsvSelect);
            this.grbSaveOption.Controls.Add(this.txtMode_Attend);
            this.grbSaveOption.Controls.Add(this.btnLeft);
            this.grbSaveOption.Controls.Add(this.chkSecond);
            this.grbSaveOption.Controls.Add(this.chkMin);
            this.grbSaveOption.Controls.Add(this.txtLastFieldInsert);
            this.grbSaveOption.Controls.Add(this.chkHour);
            this.grbSaveOption.Controls.Add(this.txtFieldSeparation);
            this.grbSaveOption.Controls.Add(this.chkTimeSep);
            this.grbSaveOption.Controls.Add(this.txtTerminalSep);
            this.grbSaveOption.Controls.Add(this.btnRight);
            this.grbSaveOption.Controls.Add(this.txtTimeSep);
            this.grbSaveOption.Controls.Add(this.chkDateSep);
            this.grbSaveOption.Controls.Add(this.txtDateSep);
            this.grbSaveOption.Location = new System.Drawing.Point(12, 38);
            this.grbSaveOption.Name = "grbSaveOption";
            this.grbSaveOption.Size = new System.Drawing.Size(664, 354);
            this.grbSaveOption.TabIndex = 12;
            this.grbSaveOption.TabStop = false;
            this.grbSaveOption.Text = "#저장 옵션";
            // 
            // lblIn
            // 
            this.lblIn.AutoSize = true;
            this.lblIn.Location = new System.Drawing.Point(389, 218);
            this.lblIn.Name = "lblIn";
            this.lblIn.Size = new System.Drawing.Size(35, 12);
            this.lblIn.TabIndex = 43;
            this.lblIn.Text = "#복귀";
            // 
            // lblOut
            // 
            this.lblOut.AutoSize = true;
            this.lblOut.Location = new System.Drawing.Point(389, 195);
            this.lblOut.Name = "lblOut";
            this.lblOut.Size = new System.Drawing.Size(35, 12);
            this.lblOut.TabIndex = 44;
            this.lblOut.Text = "#외출";
            // 
            // txtMode_In
            // 
            this.txtMode_In.Location = new System.Drawing.Point(485, 214);
            this.txtMode_In.Name = "txtMode_In";
            this.txtMode_In.Size = new System.Drawing.Size(69, 21);
            this.txtMode_In.TabIndex = 46;
            this.txtMode_In.Text = "D";
            this.txtMode_In.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMode_Out
            // 
            this.txtMode_Out.Location = new System.Drawing.Point(485, 191);
            this.txtMode_Out.Name = "txtMode_Out";
            this.txtMode_Out.Size = new System.Drawing.Size(69, 21);
            this.txtMode_Out.TabIndex = 45;
            this.txtMode_Out.Text = "C";
            this.txtMode_Out.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(566, 27);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 42;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblLeave
            // 
            this.lblLeave.AutoSize = true;
            this.lblLeave.Location = new System.Drawing.Point(389, 172);
            this.lblLeave.Name = "lblLeave";
            this.lblLeave.Size = new System.Drawing.Size(35, 12);
            this.lblLeave.TabIndex = 2;
            this.lblLeave.Text = "#퇴근";
            // 
            // btnUp
            // 
            this.btnUp.Image = global::unis.presentation.Properties.Resources.up;
            this.btnUp.Location = new System.Drawing.Point(285, 57);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(25, 25);
            this.btnUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnUp.TabIndex = 13;
            this.btnUp.TabStop = false;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // lblAttend
            // 
            this.lblAttend.AutoSize = true;
            this.lblAttend.Location = new System.Drawing.Point(389, 149);
            this.lblAttend.Name = "lblAttend";
            this.lblAttend.Size = new System.Drawing.Size(35, 12);
            this.lblAttend.TabIndex = 2;
            this.lblAttend.Text = "#출근";
            // 
            // btnDown
            // 
            this.btnDown.Image = global::unis.presentation.Properties.Resources.down;
            this.btnDown.Location = new System.Drawing.Point(285, 84);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(25, 25);
            this.btnDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnDown.TabIndex = 12;
            this.btnDown.TabStop = false;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // chkDistinct
            // 
            this.chkDistinct.AutoSize = true;
            this.chkDistinct.Location = new System.Drawing.Point(343, 285);
            this.chkDistinct.Name = "chkDistinct";
            this.chkDistinct.Size = new System.Drawing.Size(110, 16);
            this.chkDistinct.TabIndex = 13;
            this.chkDistinct.Text = "#중복 인증 제거";
            this.chkDistinct.UseVisualStyleBackColor = true;
            // 
            // chkSaveOnlyInOut
            // 
            this.chkSaveOnlyInOut.AutoSize = true;
            this.chkSaveOnlyInOut.Location = new System.Drawing.Point(343, 263);
            this.chkSaveOnlyInOut.Name = "chkSaveOnlyInOut";
            this.chkSaveOnlyInOut.Size = new System.Drawing.Size(110, 16);
            this.chkSaveOnlyInOut.TabIndex = 13;
            this.chkSaveOnlyInOut.Text = "#출,퇴근만 저장";
            this.chkSaveOnlyInOut.UseVisualStyleBackColor = true;
            // 
            // chkSaveOnlySuccess
            // 
            this.chkSaveOnlySuccess.AutoSize = true;
            this.chkSaveOnlySuccess.Location = new System.Drawing.Point(343, 241);
            this.chkSaveOnlySuccess.Name = "chkSaveOnlySuccess";
            this.chkSaveOnlySuccess.Size = new System.Drawing.Size(122, 16);
            this.chkSaveOnlySuccess.TabIndex = 12;
            this.chkSaveOnlySuccess.Text = "#인증 성공만 저장";
            this.chkSaveOnlySuccess.UseVisualStyleBackColor = true;
            // 
            // btnLeftAll
            // 
            this.btnLeftAll.BackColor = System.Drawing.Color.Transparent;
            this.btnLeftAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_04;
            this.btnLeftAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeftAll.ButtonDown = null;
            this.btnLeftAll.ButtonEnter = null;
            this.btnLeftAll.ButtonLeave = null;
            this.btnLeftAll.ButtonText = "";
            this.btnLeftAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeftAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeftAll.ButtonTextSize = 1;
            this.btnLeftAll.ButtonUp = null;
            this.btnLeftAll.Location = new System.Drawing.Point(131, 169);
            this.btnLeftAll.Name = "btnLeftAll";
            this.btnLeftAll.Size = new System.Drawing.Size(31, 23);
            this.btnLeftAll.TabIndex = 8;
            this.btnLeftAll.TabStop = false;
            this.btnLeftAll.Click += new System.EventHandler(this.btnLeftAll_Click);
            // 
            // chkAuthModeSub
            // 
            this.chkAuthModeSub.AutoSize = true;
            this.chkAuthModeSub.Checked = true;
            this.chkAuthModeSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAuthModeSub.Location = new System.Drawing.Point(343, 128);
            this.chkAuthModeSub.Name = "chkAuthModeSub";
            this.chkAuthModeSub.Size = new System.Drawing.Size(110, 16);
            this.chkAuthModeSub.TabIndex = 9;
            this.chkAuthModeSub.Text = "#인증 모드 치환";
            this.chkAuthModeSub.UseVisualStyleBackColor = true;
            this.chkAuthModeSub.CheckedChanged += new System.EventHandler(this.chkAuthModeSub_CheckedChanged);
            // 
            // chkLastFieldInsert
            // 
            this.chkLastFieldInsert.AutoSize = true;
            this.chkLastFieldInsert.Location = new System.Drawing.Point(343, 329);
            this.chkLastFieldInsert.Name = "chkLastFieldInsert";
            this.chkLastFieldInsert.Size = new System.Drawing.Size(122, 16);
            this.chkLastFieldInsert.TabIndex = 7;
            this.chkLastFieldInsert.Text = "#마지막 필드 삽입";
            this.chkLastFieldInsert.UseVisualStyleBackColor = true;
            this.chkLastFieldInsert.CheckedChanged += new System.EventHandler(this.chkLastFieldInsert_CheckedChanged);
            // 
            // chkFieldSeparation
            // 
            this.chkFieldSeparation.AutoSize = true;
            this.chkFieldSeparation.Location = new System.Drawing.Point(343, 307);
            this.chkFieldSeparation.Name = "chkFieldSeparation";
            this.chkFieldSeparation.Size = new System.Drawing.Size(140, 16);
            this.chkFieldSeparation.TabIndex = 7;
            this.chkFieldSeparation.Text = "#필드 구분(기호삽입)";
            this.chkFieldSeparation.UseVisualStyleBackColor = true;
            this.chkFieldSeparation.CheckedChanged += new System.EventHandler(this.chkFieldSeparation_CheckedChanged);
            // 
            // chkTerminalIDnName
            // 
            this.chkTerminalIDnName.AutoSize = true;
            this.chkTerminalIDnName.Location = new System.Drawing.Point(343, 101);
            this.chkTerminalIDnName.Name = "chkTerminalIDnName";
            this.chkTerminalIDnName.Size = new System.Drawing.Size(113, 16);
            this.chkTerminalIDnName.TabIndex = 7;
            this.chkTerminalIDnName.Text = "#단말기 ID & 이름";
            this.chkTerminalIDnName.UseVisualStyleBackColor = true;
            this.chkTerminalIDnName.CheckedChanged += new System.EventHandler(this.chkTerminalIDnName_CheckedChanged);
            // 
            // btnRightAll
            // 
            this.btnRightAll.BackColor = System.Drawing.Color.Transparent;
            this.btnRightAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_03;
            this.btnRightAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRightAll.ButtonDown = null;
            this.btnRightAll.ButtonEnter = null;
            this.btnRightAll.ButtonLeave = null;
            this.btnRightAll.ButtonText = "";
            this.btnRightAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRightAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRightAll.ButtonTextSize = 1;
            this.btnRightAll.ButtonUp = null;
            this.btnRightAll.Location = new System.Drawing.Point(131, 143);
            this.btnRightAll.Name = "btnRightAll";
            this.btnRightAll.Size = new System.Drawing.Size(31, 23);
            this.btnRightAll.TabIndex = 9;
            this.btnRightAll.TabStop = false;
            this.btnRightAll.Click += new System.EventHandler(this.btnRightAll_Click);
            // 
            // txtMode_Leave
            // 
            this.txtMode_Leave.Location = new System.Drawing.Point(485, 168);
            this.txtMode_Leave.Name = "txtMode_Leave";
            this.txtMode_Leave.Size = new System.Drawing.Size(69, 21);
            this.txtMode_Leave.TabIndex = 11;
            this.txtMode_Leave.Text = "B";
            this.txtMode_Leave.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMode_Attend
            // 
            this.txtMode_Attend.Location = new System.Drawing.Point(485, 145);
            this.txtMode_Attend.Name = "txtMode_Attend";
            this.txtMode_Attend.Size = new System.Drawing.Size(69, 21);
            this.txtMode_Attend.TabIndex = 10;
            this.txtMode_Attend.Text = "A";
            this.txtMode_Attend.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnLeft
            // 
            this.btnLeft.BackColor = System.Drawing.Color.Transparent;
            this.btnLeft.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_02;
            this.btnLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeft.ButtonDown = null;
            this.btnLeft.ButtonEnter = null;
            this.btnLeft.ButtonLeave = null;
            this.btnLeft.ButtonText = "";
            this.btnLeft.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeft.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeft.ButtonTextSize = 1;
            this.btnLeft.ButtonUp = null;
            this.btnLeft.Location = new System.Drawing.Point(131, 111);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(31, 23);
            this.btnLeft.TabIndex = 10;
            this.btnLeft.TabStop = false;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // chkSecond
            // 
            this.chkSecond.AutoSize = true;
            this.chkSecond.Location = new System.Drawing.Point(485, 71);
            this.chkSecond.Name = "chkSecond";
            this.chkSecond.Size = new System.Drawing.Size(42, 16);
            this.chkSecond.TabIndex = 6;
            this.chkSecond.Text = "#초";
            this.chkSecond.UseVisualStyleBackColor = true;
            // 
            // chkMin
            // 
            this.chkMin.AutoSize = true;
            this.chkMin.Location = new System.Drawing.Point(427, 71);
            this.chkMin.Name = "chkMin";
            this.chkMin.Size = new System.Drawing.Size(42, 16);
            this.chkMin.TabIndex = 5;
            this.chkMin.Text = "#분";
            this.chkMin.UseVisualStyleBackColor = true;
            // 
            // txtLastFieldInsert
            // 
            this.txtLastFieldInsert.Location = new System.Drawing.Point(542, 327);
            this.txtLastFieldInsert.Name = "txtLastFieldInsert";
            this.txtLastFieldInsert.Size = new System.Drawing.Size(69, 21);
            this.txtLastFieldInsert.TabIndex = 8;
            this.txtLastFieldInsert.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkHour
            // 
            this.chkHour.AutoSize = true;
            this.chkHour.Location = new System.Drawing.Point(369, 71);
            this.chkHour.Name = "chkHour";
            this.chkHour.Size = new System.Drawing.Size(42, 16);
            this.chkHour.TabIndex = 4;
            this.chkHour.Text = "#시";
            this.chkHour.UseVisualStyleBackColor = true;
            // 
            // txtFieldSeparation
            // 
            this.txtFieldSeparation.Location = new System.Drawing.Point(542, 305);
            this.txtFieldSeparation.Name = "txtFieldSeparation";
            this.txtFieldSeparation.Size = new System.Drawing.Size(69, 21);
            this.txtFieldSeparation.TabIndex = 8;
            this.txtFieldSeparation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkTimeSep
            // 
            this.chkTimeSep.AutoSize = true;
            this.chkTimeSep.Location = new System.Drawing.Point(343, 49);
            this.chkTimeSep.Name = "chkTimeSep";
            this.chkTimeSep.Size = new System.Drawing.Size(122, 16);
            this.chkTimeSep.TabIndex = 2;
            this.chkTimeSep.Text = "#시간 구분자 넣기";
            this.chkTimeSep.UseVisualStyleBackColor = true;
            this.chkTimeSep.CheckedChanged += new System.EventHandler(this.chkTimeSep_CheckedChanged);
            // 
            // txtTerminalSep
            // 
            this.txtTerminalSep.Location = new System.Drawing.Point(485, 99);
            this.txtTerminalSep.Name = "txtTerminalSep";
            this.txtTerminalSep.Size = new System.Drawing.Size(69, 21);
            this.txtTerminalSep.TabIndex = 8;
            this.txtTerminalSep.Text = ":";
            this.txtTerminalSep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.Color.Transparent;
            this.btnRight.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_01;
            this.btnRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRight.ButtonDown = null;
            this.btnRight.ButtonEnter = null;
            this.btnRight.ButtonLeave = null;
            this.btnRight.ButtonText = "";
            this.btnRight.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRight.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRight.ButtonTextSize = 1;
            this.btnRight.ButtonUp = null;
            this.btnRight.Location = new System.Drawing.Point(131, 85);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(31, 23);
            this.btnRight.TabIndex = 11;
            this.btnRight.TabStop = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // txtTimeSep
            // 
            this.txtTimeSep.Location = new System.Drawing.Point(485, 47);
            this.txtTimeSep.Name = "txtTimeSep";
            this.txtTimeSep.Size = new System.Drawing.Size(69, 21);
            this.txtTimeSep.TabIndex = 3;
            this.txtTimeSep.Text = ":";
            this.txtTimeSep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkDateSep
            // 
            this.chkDateSep.AutoSize = true;
            this.chkDateSep.Location = new System.Drawing.Point(343, 27);
            this.chkDateSep.Name = "chkDateSep";
            this.chkDateSep.Size = new System.Drawing.Size(122, 16);
            this.chkDateSep.TabIndex = 0;
            this.chkDateSep.Text = "#날짜 구분자 넣기";
            this.chkDateSep.UseVisualStyleBackColor = true;
            this.chkDateSep.CheckedChanged += new System.EventHandler(this.chkDateSep_CheckedChanged);
            // 
            // txtDateSep
            // 
            this.txtDateSep.Location = new System.Drawing.Point(485, 25);
            this.txtDateSep.Name = "txtDateSep";
            this.txtDateSep.Size = new System.Drawing.Size(69, 21);
            this.txtDateSep.TabIndex = 1;
            this.txtDateSep.Text = "-";
            this.txtDateSep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(572, 436);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 32;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSave.ButtonEnter = null;
            this.btnSave.ButtonLeave = null;
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextSize = 9;
            this.btnSave.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSave.Location = new System.Drawing.Point(572, 403);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 27);
            this.btnSave.TabIndex = 31;
            this.btnSave.TabStop = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lsvData
            // 
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvData.Location = new System.Drawing.Point(12, 395);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(550, 264);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 14;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // SaveExLogAuthResult
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(689, 668);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.grbSaveOption);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SaveExLogAuthResult";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SaveExLogAuthResult";
            this.Load += new System.EventHandler(this.SaveExLogAuthResult_Load);
            this.Controls.SetChildIndex(this.grbSaveOption, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.grbSaveOption.ResumeLayout(false);
            this.grbSaveOption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private controls.PictureBoxEx btnLeftAll;
        private controls.PictureBoxEx btnRightAll;
        private controls.PictureBoxEx btnLeft;
        private controls.PictureBoxEx btnRight;
        private System.Windows.Forms.Label lblSaveFieldOrder;
        private System.Windows.Forms.ListView lsvSelect;
        private System.Windows.Forms.ColumnHeader col_SelectColumn;
        private System.Windows.Forms.ListView lsvAble;
        private System.Windows.Forms.ColumnHeader col_ableColumn;
        private System.Windows.Forms.GroupBox grbSaveOption;
        private System.Windows.Forms.CheckBox chkTerminalIDnName;
        private System.Windows.Forms.CheckBox chkTimeSep;
        private System.Windows.Forms.TextBox txtTimeSep;
        private System.Windows.Forms.CheckBox chkDateSep;
        private System.Windows.Forms.TextBox txtDateSep;
        private System.Windows.Forms.Label lblLeave;
        private System.Windows.Forms.Label lblAttend;
        private System.Windows.Forms.CheckBox chkSaveOnlySuccess;
        private System.Windows.Forms.CheckBox chkAuthModeSub;
        private System.Windows.Forms.TextBox txtMode_Leave;
        private System.Windows.Forms.TextBox txtMode_Attend;
        private System.Windows.Forms.TextBox txtTerminalSep;
        private System.Windows.Forms.CheckBox chkSaveOnlyInOut;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.PictureBox btnDown;
        private controls.PictureBoxEx btnClose;
        private controls.PictureBoxEx btnSave;
        private System.Windows.Forms.PictureBox btnUp;
        private controls.ColorButton btnApply;
        private System.Windows.Forms.CheckBox chkSecond;
        private System.Windows.Forms.CheckBox chkMin;
        private System.Windows.Forms.CheckBox chkHour;
        private System.Windows.Forms.CheckBox chkDistinct;
        private System.Windows.Forms.Label lblIn;
        private System.Windows.Forms.Label lblOut;
        private System.Windows.Forms.TextBox txtMode_In;
        private System.Windows.Forms.TextBox txtMode_Out;
        private System.Windows.Forms.CheckBox chkFieldSeparation;
        private System.Windows.Forms.TextBox txtFieldSeparation;
        private System.Windows.Forms.CheckBox chkLastFieldInsert;
        private System.Windows.Forms.TextBox txtLastFieldInsert;
    }
}