namespace unis.presentation
{
    partial class ucSlideBtn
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
            this.picIcon = new System.Windows.Forms.PictureBox();
            this.lblText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // picIcon
            // 
            this.picIcon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.picIcon.Location = new System.Drawing.Point(16, 16);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(37, 37);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picIcon.TabIndex = 0;
            this.picIcon.TabStop = false;
            this.picIcon.Click += new System.EventHandler(this.picIcon_Click);
            this.picIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.picIcon_MouseClick);
            this.picIcon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseDown);
            this.picIcon.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseUp);
            this.picIcon.MouseEnter += new System.EventHandler(this.picIcon_MouseEnter);
            // 
            // lblText
            // 
            this.lblText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.lblText.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblText.ForeColor = System.Drawing.Color.White;
            this.lblText.Location = new System.Drawing.Point(53, 16);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(161, 37);
            this.lblText.TabIndex = 1;
            this.lblText.Text = "Sample Text";
            this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblText.MouseLeave += new System.EventHandler(this.lblText_MouseLeave);
            this.lblText.Click += new System.EventHandler(this.lblText_Click);
            this.lblText.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lblText_MouseClick);
            this.lblText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseDown);
            this.lblText.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseUp);
            this.lblText.MouseEnter += new System.EventHandler(this.lblText_MouseEnter);
            // 
            // ucSlideBtn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.picIcon);
            this.Name = "ucSlideBtn";
            this.Size = new System.Drawing.Size(219, 70);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucSlideBtn_Paint);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseDown);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucSlideBtn_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.PictureBox picIcon;
    }
}
