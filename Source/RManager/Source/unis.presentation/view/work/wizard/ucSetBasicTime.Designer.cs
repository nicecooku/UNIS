namespace unis.presentation.view.work.wizard
{
    partial class ucSetBasicTime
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
            this.lblWorktimeInfo = new System.Windows.Forms.Label();
            this.tsEnd = new unis.controls.ucTimeSet1();
            this.tsStart = new unis.controls.ucTimeSet1();
            this.picClickInfo = new System.Windows.Forms.PictureBox();
            this.lblEndTime = new unis.controls.PictureBoxEx();
            this.lblStartTime = new unis.controls.PictureBoxEx();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer_msg = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picClickInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEndTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStartTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWorktimeInfo
            // 
            this.lblWorktimeInfo.AutoSize = true;
            this.lblWorktimeInfo.Location = new System.Drawing.Point(503, 233);
            this.lblWorktimeInfo.Name = "lblWorktimeInfo";
            this.lblWorktimeInfo.Size = new System.Drawing.Size(123, 12);
            this.lblWorktimeInfo.TabIndex = 4;
            this.lblWorktimeInfo.Text = "# - 전일 . 금일 + 익일";
            // 
            // tsEnd
            // 
            this.tsEnd.Location = new System.Drawing.Point(402, 132);
            this.tsEnd.Name = "tsEnd";
            this.tsEnd.Size = new System.Drawing.Size(167, 45);
            this.tsEnd.TabIndex = 0;
            this.tsEnd.Time = " 00:00";
            // 
            // tsStart
            // 
            this.tsStart.Location = new System.Drawing.Point(122, 132);
            this.tsStart.Name = "tsStart";
            this.tsStart.Size = new System.Drawing.Size(164, 45);
            this.tsStart.TabIndex = 0;
            this.tsStart.Time = " 00:00";
            // 
            // picClickInfo
            // 
            this.picClickInfo.BackColor = System.Drawing.Color.Transparent;
            this.picClickInfo.Image = global::unis.presentation.Properties.Resources.worktime_clickinfo;
            this.picClickInfo.Location = new System.Drawing.Point(37, 86);
            this.picClickInfo.Name = "picClickInfo";
            this.picClickInfo.Size = new System.Drawing.Size(73, 73);
            this.picClickInfo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picClickInfo.TabIndex = 8;
            this.picClickInfo.TabStop = false;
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
            this.lblEndTime.Location = new System.Drawing.Point(392, 81);
            this.lblEndTime.Name = "lblEndTime";
            this.lblEndTime.Size = new System.Drawing.Size(187, 40);
            this.lblEndTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lblEndTime.TabIndex = 7;
            this.lblEndTime.TabStop = false;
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
            this.lblStartTime.Location = new System.Drawing.Point(112, 81);
            this.lblStartTime.Name = "lblStartTime";
            this.lblStartTime.Size = new System.Drawing.Size(187, 40);
            this.lblStartTime.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.lblStartTime.TabIndex = 7;
            this.lblStartTime.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::unis.presentation.Properties.Resources.worktime_info;
            this.pictureBox2.Location = new System.Drawing.Point(445, 231);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(52, 14);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::unis.presentation.Properties.Resources.bg_time;
            this.pictureBox1.Location = new System.Drawing.Point(58, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(570, 180);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // timer_msg
            // 
            this.timer_msg.Interval = 2000;
            this.timer_msg.Tick += new System.EventHandler(this.timer_msg_Tick);
            // 
            // ucSetBasicTime
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.picClickInfo);
            this.Controls.Add(this.lblEndTime);
            this.Controls.Add(this.lblStartTime);
            this.Controls.Add(this.lblWorktimeInfo);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.tsEnd);
            this.Controls.Add(this.tsStart);
            this.Controls.Add(this.pictureBox1);
            this.Name = "ucSetBasicTime";
            this.Size = new System.Drawing.Size(690, 300);
            ((System.ComponentModel.ISupportInitialize)(this.picClickInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblEndTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lblStartTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public controls.ucTimeSet1 tsStart;
        public controls.ucTimeSet1 tsEnd;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblWorktimeInfo;
        private controls.PictureBoxEx lblStartTime;
        private controls.PictureBoxEx lblEndTime;
        private System.Windows.Forms.PictureBox picClickInfo;
        private System.Windows.Forms.Timer timer_msg;
    }
}
