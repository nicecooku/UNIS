namespace unis.presentation.view.work
{
    partial class ucCalendarWorkDay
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
            this.lblDay = new System.Windows.Forms.Label();
            this.lblRemaindResult = new System.Windows.Forms.Label();
            this.lblOutResult = new System.Windows.Forms.Label();
            this.lblInResult = new System.Windows.Forms.Label();
            this.lblLate = new System.Windows.Forms.Label();
            this.lblAbsent = new System.Windows.Forms.Label();
            this.lblAttend = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblDay
            // 
            this.lblDay.AutoSize = true;
            this.lblDay.BackColor = System.Drawing.Color.Transparent;
            this.lblDay.Font = new System.Drawing.Font("굴림", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblDay.ForeColor = System.Drawing.Color.White;
            this.lblDay.Location = new System.Drawing.Point(10, 10);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(0, 15);
            this.lblDay.TabIndex = 10;
            // 
            // lblRemaindResult
            // 
            this.lblRemaindResult.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblRemaindResult.AutoSize = true;
            this.lblRemaindResult.BackColor = System.Drawing.Color.Transparent;
            this.lblRemaindResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(171)))), ((int)(((byte)(111)))));
            this.lblRemaindResult.Location = new System.Drawing.Point(72, 47);
            this.lblRemaindResult.Name = "lblRemaindResult";
            this.lblRemaindResult.Size = new System.Drawing.Size(11, 12);
            this.lblRemaindResult.TabIndex = 8;
            this.lblRemaindResult.Text = "0";
            this.lblRemaindResult.Click += new System.EventHandler(this.lblRemaindResult_Click);
            // 
            // lblOutResult
            // 
            this.lblOutResult.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblOutResult.AutoSize = true;
            this.lblOutResult.BackColor = System.Drawing.Color.Transparent;
            this.lblOutResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(234)))), ((int)(((byte)(9)))));
            this.lblOutResult.Location = new System.Drawing.Point(72, 31);
            this.lblOutResult.Name = "lblOutResult";
            this.lblOutResult.Size = new System.Drawing.Size(11, 12);
            this.lblOutResult.TabIndex = 9;
            this.lblOutResult.Text = "0";
            this.lblOutResult.Click += new System.EventHandler(this.lblOutResult_Click);
            // 
            // lblInResult
            // 
            this.lblInResult.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblInResult.AutoSize = true;
            this.lblInResult.BackColor = System.Drawing.Color.Transparent;
            this.lblInResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(148)))), ((int)(((byte)(254)))));
            this.lblInResult.Location = new System.Drawing.Point(72, 15);
            this.lblInResult.Name = "lblInResult";
            this.lblInResult.Size = new System.Drawing.Size(11, 12);
            this.lblInResult.TabIndex = 7;
            this.lblInResult.Text = "0";
            this.lblInResult.Click += new System.EventHandler(this.lblInResult_Click);
            // 
            // lblLate
            // 
            this.lblLate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblLate.AutoSize = true;
            this.lblLate.BackColor = System.Drawing.Color.Transparent;
            this.lblLate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblLate.Location = new System.Drawing.Point(10, 47);
            this.lblLate.Name = "lblLate";
            this.lblLate.Size = new System.Drawing.Size(35, 12);
            this.lblLate.TabIndex = 4;
            this.lblLate.Text = "#Late";
            this.lblLate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAbsent
            // 
            this.lblAbsent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAbsent.AutoSize = true;
            this.lblAbsent.BackColor = System.Drawing.Color.Transparent;
            this.lblAbsent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblAbsent.Location = new System.Drawing.Point(10, 31);
            this.lblAbsent.Name = "lblAbsent";
            this.lblAbsent.Size = new System.Drawing.Size(50, 12);
            this.lblAbsent.TabIndex = 6;
            this.lblAbsent.Text = "#Absent";
            this.lblAbsent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAttend
            // 
            this.lblAttend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblAttend.AutoSize = true;
            this.lblAttend.BackColor = System.Drawing.Color.Transparent;
            this.lblAttend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(127)))), ((int)(((byte)(127)))));
            this.lblAttend.Location = new System.Drawing.Point(10, 15);
            this.lblAttend.Name = "lblAttend";
            this.lblAttend.Size = new System.Drawing.Size(46, 12);
            this.lblAttend.TabIndex = 5;
            this.lblAttend.Text = "#Attend";
            this.lblAttend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblMsg.Location = new System.Drawing.Point(37, 26);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(42, 12);
            this.lblMsg.TabIndex = 11;
            this.lblMsg.Text = "[msg]";
            // 
            // ucCalendarWorkDay
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(33)))), ((int)(((byte)(39)))));
            this.Controls.Add(this.lblDay);
            this.Controls.Add(this.lblRemaindResult);
            this.Controls.Add(this.lblOutResult);
            this.Controls.Add(this.lblInResult);
            this.Controls.Add(this.lblLate);
            this.Controls.Add(this.lblAbsent);
            this.Controls.Add(this.lblAttend);
            this.Controls.Add(this.lblMsg);
            this.Name = "ucCalendarWorkDay";
            this.Size = new System.Drawing.Size(90, 70);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucCalendarWorkDay_Paint);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucCalendarWorkDay_MouseClick);
            this.MouseEnter += new System.EventHandler(this.ucCalendarWorkDay_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ucCalendarWorkDay_MouseLeave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lblDay;
        public System.Windows.Forms.Label lblRemaindResult;
        public System.Windows.Forms.Label lblOutResult;
        public System.Windows.Forms.Label lblInResult;
        public System.Windows.Forms.Label lblLate;
        public System.Windows.Forms.Label lblAbsent;
        public System.Windows.Forms.Label lblAttend;
        private System.Windows.Forms.Label lblMsg;
    }
}
