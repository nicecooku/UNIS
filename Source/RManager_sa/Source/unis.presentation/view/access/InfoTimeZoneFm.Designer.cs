namespace unis.presentation.view.access
{
    partial class InfoTimeZoneFm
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
            this.components = new System.ComponentModel.Container();
            unis.controls.GradientModeLineColor gradientModeLineColor1 = new unis.controls.GradientModeLineColor();
            unis.controls.LineValue lineValue1 = new unis.controls.LineValue();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoTimeZoneFm));
            this.lblCode = new System.Windows.Forms.Label();
            this.cbbTimeZoneCode = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.grbTimeInfo = new System.Windows.Forms.GroupBox();
            this.txtTimeRange1 = new unis.controls.StartEndTimeControl();
            this.chkTimeZone12 = new unis.controls.CheckBoxEx();
            this.chkTimeZone8 = new unis.controls.CheckBoxEx();
            this.chkTimeZone4 = new unis.controls.CheckBoxEx();
            this.chkTimeZone11 = new unis.controls.CheckBoxEx();
            this.chkTimeZone10 = new unis.controls.CheckBoxEx();
            this.chkTimeZone7 = new unis.controls.CheckBoxEx();
            this.chkTimeZone6 = new unis.controls.CheckBoxEx();
            this.chkTimeZone9 = new unis.controls.CheckBoxEx();
            this.chkTimeZone3 = new unis.controls.CheckBoxEx();
            this.chkTimeZone5 = new unis.controls.CheckBoxEx();
            this.chkTimeZone2 = new unis.controls.CheckBoxEx();
            this.chkTimeZone1 = new unis.controls.CheckBoxEx();
            this.txtTimeRange12 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange8 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange4 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange11 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange7 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange3 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange10 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange9 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange6 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange5 = new unis.controls.StartEndTimeControl();
            this.txtTimeRange2 = new unis.controls.StartEndTimeControl();
            this.ucTimeLine = new unis.controls.ucTimeLine();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnClear = new unis.controls.ColorButton();
            this.grbAuthType = new System.Windows.Forms.GroupBox();
            this.chkMobileKey = new unis.controls.CheckBoxEx();
            this.chkFace = new unis.controls.CheckBoxEx();
            this.chkCard = new unis.controls.CheckBoxEx();
            this.chkPW = new unis.controls.CheckBoxEx();
            this.chkFPCard = new unis.controls.CheckBoxEx();
            this.chkFP = new unis.controls.CheckBoxEx();
            this.lblCombination = new System.Windows.Forms.Label();
            this.cbAndOr = new System.Windows.Forms.ComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.chkIris = new unis.controls.CheckBoxEx();
            this.grbTimeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.grbAuthType.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(43, 112);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(39, 12);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "#코 드";
            // 
            // cbbTimeZoneCode
            // 
            this.cbbTimeZoneCode.FormattingEnabled = true;
            this.cbbTimeZoneCode.Location = new System.Drawing.Point(126, 109);
            this.cbbTimeZoneCode.MaxLength = 4;
            this.cbbTimeZoneCode.Name = "cbbTimeZoneCode";
            this.cbbTimeZoneCode.Size = new System.Drawing.Size(172, 20);
            this.cbbTimeZoneCode.TabIndex = 1;
            this.cbbTimeZoneCode.SelectedIndexChanged += new System.EventHandler(this.cbCode_SelectedIndexChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(346, 112);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(39, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "#이 름";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(426, 109);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(151, 21);
            this.txtName.TabIndex = 2;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grbTimeInfo
            // 
            this.grbTimeInfo.Controls.Add(this.txtTimeRange1);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone12);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone8);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone4);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone11);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone10);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone7);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone6);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone9);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone3);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone5);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone2);
            this.grbTimeInfo.Controls.Add(this.chkTimeZone1);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange12);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange8);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange4);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange11);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange7);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange3);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange10);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange9);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange6);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange5);
            this.grbTimeInfo.Controls.Add(this.txtTimeRange2);
            this.grbTimeInfo.Location = new System.Drawing.Point(20, 216);
            this.grbTimeInfo.Name = "grbTimeInfo";
            this.grbTimeInfo.Size = new System.Drawing.Size(640, 140);
            this.grbTimeInfo.TabIndex = 4;
            this.grbTimeInfo.TabStop = false;
            this.grbTimeInfo.Text = "#시간대 설정";
            // 
            // txtTimeRange1
            // 
            this.txtTimeRange1.AllowInternalTab = false;
            this.txtTimeRange1.AutoHeight = true;
            this.txtTimeRange1.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange1.FieldCount = 4;
            this.txtTimeRange1.Location = new System.Drawing.Point(92, 25);
            this.txtTimeRange1.Name = "txtTimeRange1";
            this.txtTimeRange1.ReadOnly = false;
            this.txtTimeRange1.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange1.TabIndex = 21;
            this.txtTimeRange1.Text = "00:00~00:00";
            this.txtTimeRange1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange1_KeyPress);
            this.txtTimeRange1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtTimeRange1_MouseDown);
            // 
            // chkTimeZone12
            // 
            this.chkTimeZone12.AutoSize = true;
            this.chkTimeZone12.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone12.Checked = false;
            this.chkTimeZone12.CheckedImg = null;
            this.chkTimeZone12.CheckText = "Zone 12";
            this.chkTimeZone12.Location = new System.Drawing.Point(425, 106);
            this.chkTimeZone12.Name = "chkTimeZone12";
            this.chkTimeZone12.NotCheckedImg = null;
            this.chkTimeZone12.Size = new System.Drawing.Size(75, 19);
            this.chkTimeZone12.TabIndex = 1;
            // 
            // chkTimeZone8
            // 
            this.chkTimeZone8.AutoSize = true;
            this.chkTimeZone8.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone8.Checked = false;
            this.chkTimeZone8.CheckedImg = null;
            this.chkTimeZone8.CheckText = "Zone 8";
            this.chkTimeZone8.Location = new System.Drawing.Point(225, 106);
            this.chkTimeZone8.Name = "chkTimeZone8";
            this.chkTimeZone8.NotCheckedImg = null;
            this.chkTimeZone8.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone8.TabIndex = 1;
            // 
            // chkTimeZone4
            // 
            this.chkTimeZone4.AutoSize = true;
            this.chkTimeZone4.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone4.Checked = false;
            this.chkTimeZone4.CheckedImg = null;
            this.chkTimeZone4.CheckText = "Zone 4";
            this.chkTimeZone4.Location = new System.Drawing.Point(9, 106);
            this.chkTimeZone4.Name = "chkTimeZone4";
            this.chkTimeZone4.NotCheckedImg = null;
            this.chkTimeZone4.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone4.TabIndex = 1;
            // 
            // chkTimeZone11
            // 
            this.chkTimeZone11.AutoSize = true;
            this.chkTimeZone11.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone11.Checked = false;
            this.chkTimeZone11.CheckedImg = null;
            this.chkTimeZone11.CheckText = "Zone 11";
            this.chkTimeZone11.Location = new System.Drawing.Point(425, 80);
            this.chkTimeZone11.Name = "chkTimeZone11";
            this.chkTimeZone11.NotCheckedImg = null;
            this.chkTimeZone11.Size = new System.Drawing.Size(75, 19);
            this.chkTimeZone11.TabIndex = 1;
            // 
            // chkTimeZone10
            // 
            this.chkTimeZone10.AutoSize = true;
            this.chkTimeZone10.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone10.Checked = false;
            this.chkTimeZone10.CheckedImg = null;
            this.chkTimeZone10.CheckText = "Zone 10";
            this.chkTimeZone10.Location = new System.Drawing.Point(425, 54);
            this.chkTimeZone10.Name = "chkTimeZone10";
            this.chkTimeZone10.NotCheckedImg = null;
            this.chkTimeZone10.Size = new System.Drawing.Size(75, 19);
            this.chkTimeZone10.TabIndex = 1;
            // 
            // chkTimeZone7
            // 
            this.chkTimeZone7.AutoSize = true;
            this.chkTimeZone7.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone7.Checked = false;
            this.chkTimeZone7.CheckedImg = null;
            this.chkTimeZone7.CheckText = "Zone 7";
            this.chkTimeZone7.Location = new System.Drawing.Point(225, 80);
            this.chkTimeZone7.Name = "chkTimeZone7";
            this.chkTimeZone7.NotCheckedImg = null;
            this.chkTimeZone7.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone7.TabIndex = 1;
            // 
            // chkTimeZone6
            // 
            this.chkTimeZone6.AutoSize = true;
            this.chkTimeZone6.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone6.Checked = false;
            this.chkTimeZone6.CheckedImg = null;
            this.chkTimeZone6.CheckText = "Zone 6";
            this.chkTimeZone6.Location = new System.Drawing.Point(225, 54);
            this.chkTimeZone6.Name = "chkTimeZone6";
            this.chkTimeZone6.NotCheckedImg = null;
            this.chkTimeZone6.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone6.TabIndex = 1;
            // 
            // chkTimeZone9
            // 
            this.chkTimeZone9.AutoSize = true;
            this.chkTimeZone9.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone9.Checked = false;
            this.chkTimeZone9.CheckedImg = null;
            this.chkTimeZone9.CheckText = "Zone 9";
            this.chkTimeZone9.Location = new System.Drawing.Point(425, 27);
            this.chkTimeZone9.Name = "chkTimeZone9";
            this.chkTimeZone9.NotCheckedImg = null;
            this.chkTimeZone9.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone9.TabIndex = 1;
            // 
            // chkTimeZone3
            // 
            this.chkTimeZone3.AutoSize = true;
            this.chkTimeZone3.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone3.Checked = false;
            this.chkTimeZone3.CheckedImg = null;
            this.chkTimeZone3.CheckText = "Zone 3";
            this.chkTimeZone3.Location = new System.Drawing.Point(9, 80);
            this.chkTimeZone3.Name = "chkTimeZone3";
            this.chkTimeZone3.NotCheckedImg = null;
            this.chkTimeZone3.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone3.TabIndex = 1;
            // 
            // chkTimeZone5
            // 
            this.chkTimeZone5.AutoSize = true;
            this.chkTimeZone5.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone5.Checked = false;
            this.chkTimeZone5.CheckedImg = null;
            this.chkTimeZone5.CheckText = "Zone 5";
            this.chkTimeZone5.Location = new System.Drawing.Point(225, 27);
            this.chkTimeZone5.Name = "chkTimeZone5";
            this.chkTimeZone5.NotCheckedImg = null;
            this.chkTimeZone5.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone5.TabIndex = 1;
            // 
            // chkTimeZone2
            // 
            this.chkTimeZone2.AutoSize = true;
            this.chkTimeZone2.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone2.Checked = false;
            this.chkTimeZone2.CheckedImg = null;
            this.chkTimeZone2.CheckText = "Zone 2";
            this.chkTimeZone2.Location = new System.Drawing.Point(9, 54);
            this.chkTimeZone2.Name = "chkTimeZone2";
            this.chkTimeZone2.NotCheckedImg = null;
            this.chkTimeZone2.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone2.TabIndex = 1;
            // 
            // chkTimeZone1
            // 
            this.chkTimeZone1.AutoSize = true;
            this.chkTimeZone1.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeZone1.Checked = false;
            this.chkTimeZone1.CheckedImg = null;
            this.chkTimeZone1.CheckText = "Zone 1";
            this.chkTimeZone1.Location = new System.Drawing.Point(9, 27);
            this.chkTimeZone1.Name = "chkTimeZone1";
            this.chkTimeZone1.NotCheckedImg = null;
            this.chkTimeZone1.Size = new System.Drawing.Size(69, 19);
            this.chkTimeZone1.TabIndex = 1;
            // 
            // txtTimeRange12
            // 
            this.txtTimeRange12.AllowInternalTab = false;
            this.txtTimeRange12.AutoHeight = true;
            this.txtTimeRange12.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange12.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange12.FieldCount = 4;
            this.txtTimeRange12.Location = new System.Drawing.Point(509, 103);
            this.txtTimeRange12.Name = "txtTimeRange12";
            this.txtTimeRange12.ReadOnly = false;
            this.txtTimeRange12.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange12.TabIndex = 0;
            this.txtTimeRange12.Text = "00:00~00:00";
            this.txtTimeRange12.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange12_KeyPress);
            // 
            // txtTimeRange8
            // 
            this.txtTimeRange8.AllowInternalTab = false;
            this.txtTimeRange8.AutoHeight = true;
            this.txtTimeRange8.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange8.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange8.FieldCount = 4;
            this.txtTimeRange8.Location = new System.Drawing.Point(309, 105);
            this.txtTimeRange8.Name = "txtTimeRange8";
            this.txtTimeRange8.ReadOnly = false;
            this.txtTimeRange8.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange8.TabIndex = 0;
            this.txtTimeRange8.Text = "00:00~00:00";
            this.txtTimeRange8.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange8_KeyPress);
            // 
            // txtTimeRange4
            // 
            this.txtTimeRange4.AllowInternalTab = false;
            this.txtTimeRange4.AutoHeight = true;
            this.txtTimeRange4.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange4.FieldCount = 4;
            this.txtTimeRange4.Location = new System.Drawing.Point(92, 103);
            this.txtTimeRange4.Name = "txtTimeRange4";
            this.txtTimeRange4.ReadOnly = false;
            this.txtTimeRange4.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange4.TabIndex = 0;
            this.txtTimeRange4.Text = "00:00~00:00";
            this.txtTimeRange4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange4_KeyPress);
            this.txtTimeRange4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtTimeRange4_MouseDown);
            // 
            // txtTimeRange11
            // 
            this.txtTimeRange11.AllowInternalTab = false;
            this.txtTimeRange11.AutoHeight = true;
            this.txtTimeRange11.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange11.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange11.FieldCount = 4;
            this.txtTimeRange11.Location = new System.Drawing.Point(509, 77);
            this.txtTimeRange11.Name = "txtTimeRange11";
            this.txtTimeRange11.ReadOnly = false;
            this.txtTimeRange11.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange11.TabIndex = 0;
            this.txtTimeRange11.Text = "00:00~00:00";
            this.txtTimeRange11.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange11_KeyPress);
            // 
            // txtTimeRange7
            // 
            this.txtTimeRange7.AllowInternalTab = false;
            this.txtTimeRange7.AutoHeight = true;
            this.txtTimeRange7.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange7.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange7.FieldCount = 4;
            this.txtTimeRange7.Location = new System.Drawing.Point(309, 77);
            this.txtTimeRange7.Name = "txtTimeRange7";
            this.txtTimeRange7.ReadOnly = false;
            this.txtTimeRange7.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange7.TabIndex = 0;
            this.txtTimeRange7.Text = "00:00~00:00";
            this.txtTimeRange7.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange7_KeyPress);
            // 
            // txtTimeRange3
            // 
            this.txtTimeRange3.AllowInternalTab = false;
            this.txtTimeRange3.AutoHeight = true;
            this.txtTimeRange3.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange3.FieldCount = 4;
            this.txtTimeRange3.Location = new System.Drawing.Point(92, 77);
            this.txtTimeRange3.Name = "txtTimeRange3";
            this.txtTimeRange3.ReadOnly = false;
            this.txtTimeRange3.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange3.TabIndex = 0;
            this.txtTimeRange3.Text = "00:00~00:00";
            this.txtTimeRange3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange3_KeyPress);
            this.txtTimeRange3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtTimeRange3_MouseDown);
            // 
            // txtTimeRange10
            // 
            this.txtTimeRange10.AllowInternalTab = false;
            this.txtTimeRange10.AutoHeight = true;
            this.txtTimeRange10.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange10.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange10.FieldCount = 4;
            this.txtTimeRange10.Location = new System.Drawing.Point(509, 51);
            this.txtTimeRange10.Name = "txtTimeRange10";
            this.txtTimeRange10.ReadOnly = false;
            this.txtTimeRange10.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange10.TabIndex = 0;
            this.txtTimeRange10.Text = "00:00~00:00";
            this.txtTimeRange10.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange10_KeyPress);
            // 
            // txtTimeRange9
            // 
            this.txtTimeRange9.AllowInternalTab = false;
            this.txtTimeRange9.AutoHeight = true;
            this.txtTimeRange9.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange9.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange9.FieldCount = 4;
            this.txtTimeRange9.Location = new System.Drawing.Point(509, 25);
            this.txtTimeRange9.Name = "txtTimeRange9";
            this.txtTimeRange9.ReadOnly = false;
            this.txtTimeRange9.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange9.TabIndex = 0;
            this.txtTimeRange9.Text = "00:00~00:00";
            this.txtTimeRange9.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange9_KeyPress);
            // 
            // txtTimeRange6
            // 
            this.txtTimeRange6.AllowInternalTab = false;
            this.txtTimeRange6.AutoHeight = true;
            this.txtTimeRange6.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange6.FieldCount = 4;
            this.txtTimeRange6.Location = new System.Drawing.Point(309, 51);
            this.txtTimeRange6.Name = "txtTimeRange6";
            this.txtTimeRange6.ReadOnly = false;
            this.txtTimeRange6.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange6.TabIndex = 0;
            this.txtTimeRange6.Text = "00:00~00:00";
            this.txtTimeRange6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange6_KeyPress);
            // 
            // txtTimeRange5
            // 
            this.txtTimeRange5.AllowInternalTab = false;
            this.txtTimeRange5.AutoHeight = true;
            this.txtTimeRange5.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange5.FieldCount = 4;
            this.txtTimeRange5.Location = new System.Drawing.Point(309, 25);
            this.txtTimeRange5.Name = "txtTimeRange5";
            this.txtTimeRange5.ReadOnly = false;
            this.txtTimeRange5.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange5.TabIndex = 0;
            this.txtTimeRange5.Text = "00:00~00:00";
            this.txtTimeRange5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange5_KeyPress);
            // 
            // txtTimeRange2
            // 
            this.txtTimeRange2.AllowInternalTab = false;
            this.txtTimeRange2.AutoHeight = true;
            this.txtTimeRange2.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeRange2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtTimeRange2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeRange2.FieldCount = 4;
            this.txtTimeRange2.Location = new System.Drawing.Point(92, 51);
            this.txtTimeRange2.Name = "txtTimeRange2";
            this.txtTimeRange2.ReadOnly = false;
            this.txtTimeRange2.Size = new System.Drawing.Size(93, 21);
            this.txtTimeRange2.TabIndex = 0;
            this.txtTimeRange2.Text = "00:00~00:00";
            this.txtTimeRange2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTimeRange2_KeyPress);
            this.txtTimeRange2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtTimeRange2_MouseDown);
            // 
            // ucTimeLine
            // 
            this.ucTimeLine.BackColor = System.Drawing.Color.White;
            this.ucTimeLine.Cursor = System.Windows.Forms.Cursors.VSplit;
            this.ucTimeLine.IntervalDisplay = true;
            this.ucTimeLine.IsSetAllow = true;
            gradientModeLineColor1.GradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            gradientModeLineColor1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            gradientModeLineColor1.GradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            gradientModeLineColor1.Name = null;
            this.ucTimeLine.LineColors = new unis.controls.GradientModeLineColor[] {
        gradientModeLineColor1};
            lineValue1.ColorIndex = 0;
            lineValue1.Rect = new System.Drawing.RectangleF[] {
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect1"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect2"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect3"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect4"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect5"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect6"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect7"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect8"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect9"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect10"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect11")))};
            this.ucTimeLine.LineValues = new unis.controls.LineValue[] {
        lineValue1};
            this.ucTimeLine.Location = new System.Drawing.Point(20, 361);
            this.ucTimeLine.Margin = new System.Windows.Forms.Padding(2);
            this.ucTimeLine.Name = "ucTimeLine";
            this.ucTimeLine.OutLineDisplay = true;
            this.ucTimeLine.RectColor = System.Drawing.Color.WhiteSmoke;
            this.ucTimeLine.ShowContextMenu = true;
            this.ucTimeLine.Size = new System.Drawing.Size(640, 41);
            this.ucTimeLine.SplitColor = System.Drawing.Color.Silver;
            this.ucTimeLine.TabIndex = 0;
            this.ucTimeLine.TimeCount = 12;
            this.ucTimeLine.TimeDisplay = true;
            this.ucTimeLine.UnitTime = 60;
            this.ucTimeLine.onChangedValue += new unis.controls.ucTimeLine.ChangedValueDelegate(this.ucTimeLine_onChangedValue_1);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClose.BackgroundImage")));
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = ((System.Drawing.Image)(resources.GetObject("btnClose.ButtonDown")));
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = ((System.Drawing.Image)(resources.GetObject("btnClose.ButtonUp")));
            this.btnClose.Location = new System.Drawing.Point(558, 198);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 16;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnApply.BackgroundImage")));
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = ((System.Drawing.Image)(resources.GetObject("btnApply.ButtonDown")));
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = ((System.Drawing.Image)(resources.GetObject("btnApply.ButtonUp")));
            this.btnApply.Location = new System.Drawing.Point(558, 167);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 25);
            this.btnApply.TabIndex = 15;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btOK_Click);
            // 
            // btnClear
            // 
            this.btnClear.AccessibleDescription = "";
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnClear.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnClear.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(80)))), ((int)(((byte)(133)))));
            this.btnClear.ButtonText = "#초기화";
            this.btnClear.ButtonTextColor = System.Drawing.Color.White;
            this.btnClear.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClear.Location = new System.Drawing.Point(558, 136);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 25);
            this.btnClear.TabIndex = 19;
            this.btnClear.Click += new System.EventHandler(this.btClear_Click);
            // 
            // grbAuthType
            // 
            this.grbAuthType.Controls.Add(this.chkMobileKey);
            this.grbAuthType.Controls.Add(this.chkFace);
            this.grbAuthType.Controls.Add(this.chkCard);
            this.grbAuthType.Controls.Add(this.chkPW);
            this.grbAuthType.Controls.Add(this.chkFPCard);
            this.grbAuthType.Controls.Add(this.chkFP);
            this.grbAuthType.Controls.Add(this.lblCombination);
            this.grbAuthType.Controls.Add(this.cbAndOr);
            this.grbAuthType.Location = new System.Drawing.Point(20, 136);
            this.grbAuthType.Name = "grbAuthType";
            this.grbAuthType.Size = new System.Drawing.Size(532, 74);
            this.grbAuthType.TabIndex = 20;
            this.grbAuthType.TabStop = false;
            this.grbAuthType.Text = "#인증 방식";
            // 
            // chkMobileKey
            // 
            this.chkMobileKey.AutoSize = true;
            this.chkMobileKey.BackColor = System.Drawing.Color.Transparent;
            this.chkMobileKey.Checked = false;
            this.chkMobileKey.CheckedImg = null;
            this.chkMobileKey.CheckText = "MobileKey";
            this.chkMobileKey.Location = new System.Drawing.Point(385, 48);
            this.chkMobileKey.Name = "chkMobileKey";
            this.chkMobileKey.NotCheckedImg = null;
            this.chkMobileKey.Size = new System.Drawing.Size(87, 18);
            this.chkMobileKey.TabIndex = 2;
            this.chkMobileKey.CheckedChanged += new System.EventHandler(this.chkMobileKey_CheckedChanged);
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.BackColor = System.Drawing.Color.Transparent;
            this.chkFace.Checked = false;
            this.chkFace.CheckedImg = null;
            this.chkFace.CheckText = "Face";
            this.chkFace.Location = new System.Drawing.Point(324, 48);
            this.chkFace.Name = "chkFace";
            this.chkFace.NotCheckedImg = null;
            this.chkFace.Size = new System.Drawing.Size(55, 18);
            this.chkFace.TabIndex = 2;
            this.chkFace.CheckedChanged += new System.EventHandler(this.chkFace_CheckedChanged);
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.BackColor = System.Drawing.Color.Transparent;
            this.chkCard.Checked = false;
            this.chkCard.CheckedImg = null;
            this.chkCard.CheckText = "Card";
            this.chkCard.Location = new System.Drawing.Point(266, 48);
            this.chkCard.Name = "chkCard";
            this.chkCard.NotCheckedImg = null;
            this.chkCard.Size = new System.Drawing.Size(54, 18);
            this.chkCard.TabIndex = 2;
            this.chkCard.CheckedChanged += new System.EventHandler(this.chkCard_CheckedChanged);
            // 
            // chkPW
            // 
            this.chkPW.AutoSize = true;
            this.chkPW.BackColor = System.Drawing.Color.Transparent;
            this.chkPW.Checked = false;
            this.chkPW.CheckedImg = null;
            this.chkPW.CheckText = "Password";
            this.chkPW.Location = new System.Drawing.Point(180, 48);
            this.chkPW.Name = "chkPW";
            this.chkPW.NotCheckedImg = null;
            this.chkPW.Size = new System.Drawing.Size(84, 18);
            this.chkPW.TabIndex = 2;
            this.chkPW.CheckedChanged += new System.EventHandler(this.chkPW_CheckedChanged);
            // 
            // chkFPCard
            // 
            this.chkFPCard.AutoSize = true;
            this.chkFPCard.BackColor = System.Drawing.Color.Transparent;
            this.chkFPCard.Checked = false;
            this.chkFPCard.CheckedImg = null;
            this.chkFPCard.CheckText = "FP_Card";
            this.chkFPCard.Location = new System.Drawing.Point(98, 48);
            this.chkFPCard.Name = "chkFPCard";
            this.chkFPCard.NotCheckedImg = null;
            this.chkFPCard.Size = new System.Drawing.Size(75, 18);
            this.chkFPCard.TabIndex = 2;
            this.chkFPCard.CheckedChanged += new System.EventHandler(this.chkFPCard_CheckedChanged);
            // 
            // chkFP
            // 
            this.chkFP.AutoSize = true;
            this.chkFP.BackColor = System.Drawing.Color.Transparent;
            this.chkFP.Checked = false;
            this.chkFP.CheckedImg = null;
            this.chkFP.CheckText = "Fingerprint";
            this.chkFP.Location = new System.Drawing.Point(9, 48);
            this.chkFP.Name = "chkFP";
            this.chkFP.NotCheckedImg = null;
            this.chkFP.Size = new System.Drawing.Size(86, 18);
            this.chkFP.TabIndex = 2;
            this.chkFP.CheckedChanged += new System.EventHandler(this.chkFP_CheckedChanged);
            // 
            // lblCombination
            // 
            this.lblCombination.AutoSize = true;
            this.lblCombination.Location = new System.Drawing.Point(8, 24);
            this.lblCombination.Name = "lblCombination";
            this.lblCombination.Size = new System.Drawing.Size(35, 12);
            this.lblCombination.TabIndex = 1;
            this.lblCombination.Text = "#조합";
            // 
            // cbAndOr
            // 
            this.cbAndOr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAndOr.FormattingEnabled = true;
            this.cbAndOr.Location = new System.Drawing.Point(94, 20);
            this.cbAndOr.Name = "cbAndOr";
            this.cbAndOr.Size = new System.Drawing.Size(121, 20);
            this.cbAndOr.TabIndex = 0;
            // 
            // chkIris
            // 
            this.chkIris.AutoSize = true;
            this.chkIris.BackColor = System.Drawing.Color.Transparent;
            this.chkIris.Checked = false;
            this.chkIris.CheckedImg = null;
            this.chkIris.CheckText = "Iris";
            this.chkIris.Location = new System.Drawing.Point(492, 184);
            this.chkIris.Name = "chkIris";
            this.chkIris.NotCheckedImg = null;
            this.chkIris.Size = new System.Drawing.Size(57, 18);
            this.chkIris.TabIndex = 3;
            this.chkIris.CheckedChanged += new System.EventHandler(this.chkIris_CheckedChanged);
            // 
            // InfoTimeZoneFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "코드별로 하루 중 출입 가능한 최대 12개의 시간대를 설정합니다. ";
            this.BasicStyleTopSize = new System.Drawing.Size(623, 45);
            this.ClientSize = new System.Drawing.Size(703, 424);
            this.Controls.Add(this.chkIris);
            this.Controls.Add(this.grbAuthType);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.ucTimeLine);
            this.Controls.Add(this.grbTimeInfo);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cbbTimeZoneCode);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCode);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoTimeZoneFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoTimeZoneFm";
            this.Load += new System.EventHandler(this.InfoTimeZoneFm_Load);
            this.Controls.SetChildIndex(this.lblCode, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.cbbTimeZoneCode, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.grbTimeInfo, 0);
            this.Controls.SetChildIndex(this.ucTimeLine, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnClear, 0);
            this.Controls.SetChildIndex(this.grbAuthType, 0);
            this.Controls.SetChildIndex(this.chkIris, 0);
            this.grbTimeInfo.ResumeLayout(false);
            this.grbTimeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.grbAuthType.ResumeLayout(false);
            this.grbAuthType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.ComboBox cbbTimeZoneCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox grbTimeInfo;
        private unis.controls.ucTimeLine ucTimeLine;
        private controls.StartEndTimeControl txtTimeRange12;
        private controls.StartEndTimeControl txtTimeRange8;
        private controls.StartEndTimeControl txtTimeRange4;
        private controls.StartEndTimeControl txtTimeRange11;
        private controls.StartEndTimeControl txtTimeRange7;
        private controls.StartEndTimeControl txtTimeRange3;
        private controls.StartEndTimeControl txtTimeRange10;
        private controls.StartEndTimeControl txtTimeRange9;
        private controls.StartEndTimeControl txtTimeRange6;
        private controls.StartEndTimeControl txtTimeRange5;
        private controls.StartEndTimeControl txtTimeRange2;
        private unis.controls.CheckBoxEx chkTimeZone1;
        private unis.controls.CheckBoxEx chkTimeZone2;
        private unis.controls.CheckBoxEx chkTimeZone12;
        private unis.controls.CheckBoxEx chkTimeZone8;
        private unis.controls.CheckBoxEx chkTimeZone4;
        private unis.controls.CheckBoxEx chkTimeZone11;
        private unis.controls.CheckBoxEx chkTimeZone10;
        private unis.controls.CheckBoxEx chkTimeZone7;
        private unis.controls.CheckBoxEx chkTimeZone6;
        private unis.controls.CheckBoxEx chkTimeZone9;
        private unis.controls.CheckBoxEx chkTimeZone3;
        private unis.controls.CheckBoxEx chkTimeZone5;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.ColorButton btnClear;
        private System.Windows.Forms.GroupBox grbAuthType;
        private unis.controls.CheckBoxEx chkFP;
        private System.Windows.Forms.Label lblCombination;
        private System.Windows.Forms.ComboBox cbAndOr;
        private unis.controls.CheckBoxEx chkMobileKey;
        private unis.controls.CheckBoxEx chkFace;
        private unis.controls.CheckBoxEx chkCard;
        private unis.controls.CheckBoxEx chkPW;
        private unis.controls.CheckBoxEx chkFPCard;
        private controls.StartEndTimeControl txtTimeRange1;
        private System.Windows.Forms.ToolTip toolTip1;
        private controls.CheckBoxEx chkIris;
    }
}