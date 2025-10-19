namespace unis.controls
{
    partial class ImageButton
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
            this.picImg = new System.Windows.Forms.PictureBox();
            this.lblText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picImg)).BeginInit();
            this.SuspendLayout();
            // 
            // picImg
            // 
            this.picImg.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picImg.Location = new System.Drawing.Point(29, 20);
            this.picImg.Name = "picImg";
            this.picImg.Size = new System.Drawing.Size(43, 44);
            this.picImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picImg.TabIndex = 0;
            this.picImg.TabStop = false;
            this.picImg.Click += new System.EventHandler(this.picImg_Click);
            this.picImg.MouseEnter += new System.EventHandler(this.ImageButton_MouseEnter);
            this.picImg.MouseLeave += new System.EventHandler(this.ImageButton_MouseLeave);
            // 
            // lblText
            // 
            this.lblText.BackColor = System.Drawing.Color.Transparent;
            this.lblText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblText.Location = new System.Drawing.Point(0, 78);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(100, 30);
            this.lblText.TabIndex = 1;
            this.lblText.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblText.Click += new System.EventHandler(this.lblText_Click);
            this.lblText.MouseEnter += new System.EventHandler(this.ImageButton_MouseEnter);
            this.lblText.MouseLeave += new System.EventHandler(this.ImageButton_MouseLeave);
            // 
            // ImageButton
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.picImg);
            this.Name = "ImageButton";
            this.Size = new System.Drawing.Size(100, 108);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ImageButton_Paint);
            this.MouseEnter += new System.EventHandler(this.ImageButton_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ImageButton_MouseLeave);
            ((System.ComponentModel.ISupportInitialize)(this.picImg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picImg;
        private System.Windows.Forms.Label lblText;
    }
}
