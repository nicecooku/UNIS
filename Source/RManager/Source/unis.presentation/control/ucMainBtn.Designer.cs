namespace unis.controls
{
    partial class ucMainBtn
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
            this.lblText = new System.Windows.Forms.Label();
            this.timer_slide = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblText
            // 
            this.lblText.BackColor = System.Drawing.Color.Transparent;
            this.lblText.ForeColor = System.Drawing.Color.White;
            this.lblText.Location = new System.Drawing.Point(3, 117);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(180, 47);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "버튼에 대한 설명";
            this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblText.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseClick);
            this.lblText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseDown);
            this.lblText.MouseEnter += new System.EventHandler(this.ucMainBtn_MouseEnter);
            this.lblText.MouseLeave += new System.EventHandler(this.ucMainBtn_MouseLeave);
            this.lblText.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseUp);
            // 
            // timer_slide
            // 
            this.timer_slide.Interval = 1;
            this.timer_slide.Tick += new System.EventHandler(this.timer_slide_Tick);
            // 
            // ucMainBtn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.lblText);
            this.DoubleBuffered = true;
            this.Name = "ucMainBtn";
            this.Size = new System.Drawing.Size(186, 151);
            this.Load += new System.EventHandler(this.ucMainBtn_Load);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseDown);
            this.MouseEnter += new System.EventHandler(this.ucMainBtn_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ucMainBtn_MouseLeave);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucMainBtn_MouseUp);
            this.Resize += new System.EventHandler(this.ucMainBtn_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Timer timer_slide;
    }
}
