namespace unis.presentation.view.work.wizard
{
    partial class ucSetExpansionTime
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
            this.components = new System.ComponentModel.Container();
            unis.controls.GradientModeLineColor gradientModeLineColor1 = new unis.controls.GradientModeLineColor();
            unis.controls.LineValue lineValue1 = new unis.controls.LineValue();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSetExpansionTime));
            this.chkTimeBeforeShift = new unis.controls.CheckBoxEx();
            this.chkOvertime = new unis.controls.CheckBoxEx();
            this.chkNightShift = new unis.controls.CheckBoxEx();
            this.chkOffDay = new unis.controls.CheckBoxEx();
            this.tsTimeBeforeShift1 = new unis.controls.ucTimeSet2();
            this.tsTimeBeforeShift2 = new unis.controls.ucTimeSet2();
            this.tsOvertime1 = new unis.controls.ucTimeSet2();
            this.tsOvertime2 = new unis.controls.ucTimeSet2();
            this.tsNightShift1 = new unis.controls.ucTimeSet2();
            this.tsNightShift2 = new unis.controls.ucTimeSet2();
            this.tsOffDay1 = new unis.controls.ucTimeSet2();
            this.tsOffDay2 = new unis.controls.ucTimeSet2();
            this.timeLine = new unis.controls.ucTimeLine();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblEndTime = new unis.controls.PictureBoxEx();
            this.lblSetTime = new unis.controls.PictureBoxEx();
            this.lblStartTime = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEndTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSetTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStartTime)).BeginInit();
            this.SuspendLayout();
            // 
            // chkTimeBeforeShift
            // 
            this.chkTimeBeforeShift.BackColor = System.Drawing.Color.Transparent;
            this.chkTimeBeforeShift.Checked = false;
            this.chkTimeBeforeShift.CheckedImg = null;
            this.chkTimeBeforeShift.CheckText = "#조기근무 시간";
            this.chkTimeBeforeShift.Location = new System.Drawing.Point(74, 84);
            this.chkTimeBeforeShift.Name = "chkTimeBeforeShift";
            this.chkTimeBeforeShift.NotCheckedImg = null;
            this.chkTimeBeforeShift.Size = new System.Drawing.Size(16, 16);
            this.chkTimeBeforeShift.TabIndex = 0;
            // 
            // chkOvertime
            // 
            this.chkOvertime.BackColor = System.Drawing.Color.Transparent;
            this.chkOvertime.Checked = false;
            this.chkOvertime.CheckedImg = null;
            this.chkOvertime.CheckText = "#연장근무 시간";
            this.chkOvertime.Location = new System.Drawing.Point(74, 131);
            this.chkOvertime.Name = "chkOvertime";
            this.chkOvertime.NotCheckedImg = null;
            this.chkOvertime.Size = new System.Drawing.Size(16, 16);
            this.chkOvertime.TabIndex = 0;
            // 
            // chkNightShift
            // 
            this.chkNightShift.BackColor = System.Drawing.Color.Transparent;
            this.chkNightShift.Checked = false;
            this.chkNightShift.CheckedImg = null;
            this.chkNightShift.CheckText = "#야간근무 시간";
            this.chkNightShift.Location = new System.Drawing.Point(74, 178);
            this.chkNightShift.Name = "chkNightShift";
            this.chkNightShift.NotCheckedImg = null;
            this.chkNightShift.Size = new System.Drawing.Size(16, 16);
            this.chkNightShift.TabIndex = 0;
            // 
            // chkOffDay
            // 
            this.chkOffDay.BackColor = System.Drawing.Color.Transparent;
            this.chkOffDay.Checked = false;
            this.chkOffDay.CheckedImg = null;
            this.chkOffDay.CheckText = "#휴일근무 시간";
            this.chkOffDay.Location = new System.Drawing.Point(74, 225);
            this.chkOffDay.Name = "chkOffDay";
            this.chkOffDay.NotCheckedImg = null;
            this.chkOffDay.Size = new System.Drawing.Size(16, 16);
            this.chkOffDay.TabIndex = 0;
            // 
            // tsTimeBeforeShift1
            // 
            this.tsTimeBeforeShift1.Location = new System.Drawing.Point(291, 78);
            this.tsTimeBeforeShift1.Name = "tsTimeBeforeShift1";
            this.tsTimeBeforeShift1.Size = new System.Drawing.Size(137, 32);
            this.tsTimeBeforeShift1.TabIndex = 1;
            this.tsTimeBeforeShift1.Time = " 00:00";
            // 
            // tsTimeBeforeShift2
            // 
            this.tsTimeBeforeShift2.Location = new System.Drawing.Point(483, 78);
            this.tsTimeBeforeShift2.Name = "tsTimeBeforeShift2";
            this.tsTimeBeforeShift2.Size = new System.Drawing.Size(137, 32);
            this.tsTimeBeforeShift2.TabIndex = 2;
            this.tsTimeBeforeShift2.Time = " 00:00";
            // 
            // tsOvertime1
            // 
            this.tsOvertime1.Location = new System.Drawing.Point(291, 125);
            this.tsOvertime1.Name = "tsOvertime1";
            this.tsOvertime1.Size = new System.Drawing.Size(137, 32);
            this.tsOvertime1.TabIndex = 3;
            this.tsOvertime1.Time = " 00:00";
            // 
            // tsOvertime2
            // 
            this.tsOvertime2.Location = new System.Drawing.Point(483, 125);
            this.tsOvertime2.Name = "tsOvertime2";
            this.tsOvertime2.Size = new System.Drawing.Size(137, 32);
            this.tsOvertime2.TabIndex = 4;
            this.tsOvertime2.Time = " 00:00";
            // 
            // tsNightShift1
            // 
            this.tsNightShift1.Location = new System.Drawing.Point(291, 172);
            this.tsNightShift1.Name = "tsNightShift1";
            this.tsNightShift1.Size = new System.Drawing.Size(137, 32);
            this.tsNightShift1.TabIndex = 5;
            this.tsNightShift1.Time = " 00:00";
            // 
            // tsNightShift2
            // 
            this.tsNightShift2.Location = new System.Drawing.Point(483, 172);
            this.tsNightShift2.Name = "tsNightShift2";
            this.tsNightShift2.Size = new System.Drawing.Size(137, 32);
            this.tsNightShift2.TabIndex = 6;
            this.tsNightShift2.Time = " 00:00";
            // 
            // tsOffDay1
            // 
            this.tsOffDay1.Location = new System.Drawing.Point(291, 219);
            this.tsOffDay1.Name = "tsOffDay1";
            this.tsOffDay1.Size = new System.Drawing.Size(137, 32);
            this.tsOffDay1.TabIndex = 7;
            this.tsOffDay1.Time = " 00:00";
            // 
            // tsOffDay2
            // 
            this.tsOffDay2.Location = new System.Drawing.Point(483, 219);
            this.tsOffDay2.Name = "tsOffDay2";
            this.tsOffDay2.Size = new System.Drawing.Size(137, 32);
            this.tsOffDay2.TabIndex = 8;
            this.tsOffDay2.Time = " 00:00";
            // 
            // timeLine
            // 
            this.timeLine.BackColor = System.Drawing.Color.White;
            this.timeLine.Cursor = System.Windows.Forms.Cursors.VSplit;
            //this.timeLine.Font = new System.Drawing.Font("굴림", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.timeLine.IntervalDisplay = true;
            this.timeLine.IsSetAllow = false;
            gradientModeLineColor1.GradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(175)))), ((int)(((byte)(225)))));
            gradientModeLineColor1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            gradientModeLineColor1.GradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(150)))), ((int)(((byte)(200)))));
            gradientModeLineColor1.Name = null;
            this.timeLine.LineColors = new unis.controls.GradientModeLineColor[] {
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
            this.timeLine.LineValues = new unis.controls.LineValue[] {
        lineValue1};
            this.timeLine.Location = new System.Drawing.Point(5, 275);
            this.timeLine.Margin = new System.Windows.Forms.Padding(2);
            this.timeLine.Name = "timeLine";
            this.timeLine.OutLineDisplay = true;
            this.timeLine.RectColor = System.Drawing.Color.WhiteSmoke;
            this.timeLine.Size = new System.Drawing.Size(604, 38);
            this.timeLine.SplitColor = System.Drawing.Color.Silver;
            this.timeLine.TabIndex = 10;
            this.timeLine.TimeCount = 12;
            this.timeLine.TimeDisplay = true;
            this.timeLine.UnitTime = 60;
            this.timeLine.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::unis.presentation.Properties.Resources.bg_time2;
            this.pictureBox1.Location = new System.Drawing.Point(5, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(679, 267);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            // 
            // lblEndTime
            // 
            this.lblEndTime.BackColor = System.Drawing.Color.Transparent;
            this.lblEndTime.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.lblEndTime.ButtonDown = null;
            this.lblEndTime.ButtonEnter = null;
            this.lblEndTime.ButtonLeave = null;
            this.lblEndTime.ButtonText = "#퇴근 시간";
            this.lblEndTime.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEndTime.ButtonTextColor = System.Drawing.Color.Empty;
            this.lblEndTime.ButtonTextSize = 10;
            this.lblEndTime.ButtonUp = null;
            this.lblEndTime.Image = global::unis.presentation.Properties.Resources.worktime_textbox;
            this.lblEndTime.Location = new System.Drawing.Point(459, 29);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(187, 40);
            this.lblEndTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lblEndTime.TabIndex = 11;
            this.lblEndTime.TabStop = false;
            // 
            // lblSetTime
            // 
            this.lblSetTime.BackColor = System.Drawing.Color.Transparent;
            this.lblSetTime.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.lblSetTime.ButtonDown = null;
            this.lblSetTime.ButtonEnter = null;
            this.lblSetTime.ButtonLeave = null;
            this.lblSetTime.ButtonText = "#시간 설정";
            this.lblSetTime.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSetTime.ButtonTextColor = System.Drawing.Color.Empty;
            this.lblSetTime.ButtonTextSize = 10;
            this.lblSetTime.ButtonUp = null;
            this.lblSetTime.Image = global::unis.presentation.Properties.Resources.worktime_textbox;
            this.lblSetTime.Location = new System.Drawing.Point(42, 29);
            this.lblSetTime.Name = "lblSetTime";
            this.lblSetTime.Size = new System.Drawing.Size(187, 40);
            this.lblSetTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lblSetTime.TabIndex = 12;
            this.lblSetTime.TabStop = false;
            // 
            // lblStartTime
            // 
            this.lblStartTime.BackColor = System.Drawing.Color.Transparent;
            this.lblStartTime.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.lblStartTime.ButtonDown = null;
            this.lblStartTime.ButtonEnter = null;
            this.lblStartTime.ButtonLeave = null;
            this.lblStartTime.ButtonText = "#출근 시간";
            this.lblStartTime.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStartTime.ButtonTextColor = System.Drawing.Color.Empty;
            this.lblStartTime.ButtonTextSize = 10;
            this.lblStartTime.ButtonUp = null;
            this.lblStartTime.Image = global::unis.presentation.Properties.Resources.worktime_textbox;
            this.lblStartTime.Location = new System.Drawing.Point(266, 29);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(187, 40);
            this.lblStartTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lblStartTime.TabIndex = 12;
            this.lblStartTime.TabStop = false;
            // 
            // ucSetExpansionTime
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblEndTime);
            this.Controls.Add(this.lblSetTime);
            this.Controls.Add(this.lblStartTime);
            this.Controls.Add(this.timeLine);
            this.Controls.Add(this.tsOffDay2);
            this.Controls.Add(this.tsOffDay1);
            this.Controls.Add(this.tsNightShift2);
            this.Controls.Add(this.tsNightShift1);
            this.Controls.Add(this.tsOvertime2);
            this.Controls.Add(this.tsOvertime1);
            this.Controls.Add(this.tsTimeBeforeShift2);
            this.Controls.Add(this.tsTimeBeforeShift1);
            this.Controls.Add(this.chkOffDay);
            this.Controls.Add(this.chkNightShift);
            this.Controls.Add(this.chkOvertime);
            this.Controls.Add(this.chkTimeBeforeShift);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ucSetExpansionTime";
            this.Size = new System.Drawing.Size(690, 300);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEndTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblSetTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStartTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public controls.CheckBoxEx chkTimeBeforeShift;
        public controls.CheckBoxEx chkOvertime;
        public controls.CheckBoxEx chkNightShift;
        public controls.CheckBoxEx chkOffDay;
        public controls.ucTimeSet2 tsTimeBeforeShift1;
        public controls.ucTimeSet2 tsTimeBeforeShift2;
        public controls.ucTimeSet2 tsOvertime1;
        public controls.ucTimeSet2 tsOvertime2;
        public controls.ucTimeSet2 tsNightShift1;
        public controls.ucTimeSet2 tsNightShift2;
        public controls.ucTimeSet2 tsOffDay1;
        public controls.ucTimeSet2 tsOffDay2;
        private controls.ucTimeLine timeLine;
        private controls.PictureBoxEx lblEndTime;
        private controls.PictureBoxEx lblStartTime;
        private controls.PictureBoxEx lblSetTime;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
