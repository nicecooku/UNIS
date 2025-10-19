namespace unis.presentation.control
{
    partial class TrackControl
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
            this.lblEventTime = new System.Windows.Forms.Label();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.lblZone = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblEventTime
            // 
            this.lblEventTime.AutoSize = true;
            this.lblEventTime.Location = new System.Drawing.Point(5, 9);
            this.lblEventTime.Name = "lblEventTime";
            this.lblEventTime.Size = new System.Drawing.Size(38, 12);
            this.lblEventTime.TabIndex = 0;
            this.lblEventTime.Text = "label1";
            this.lblEventTime.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.TrackControl_MouseDoubleClick);
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(5, 51);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(38, 12);
            this.lblTerminal.TabIndex = 0;
            this.lblTerminal.Text = "label1";
            this.lblTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.TrackControl_MouseDoubleClick);
            // 
            // lblZone
            // 
            this.lblZone.AutoSize = true;
            this.lblZone.Location = new System.Drawing.Point(5, 30);
            this.lblZone.Name = "lblZone";
            this.lblZone.Size = new System.Drawing.Size(38, 12);
            this.lblZone.TabIndex = 0;
            this.lblZone.Text = "label1";
            this.lblZone.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.TrackControl_MouseDoubleClick);
            // 
            // TrackControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.lblZone);
            this.Controls.Add(this.lblEventTime);
            this.Name = "TrackControl";
            this.Size = new System.Drawing.Size(120, 74);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.TrackControl_MouseDoubleClick);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEventTime;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.Label lblZone;
    }
}
