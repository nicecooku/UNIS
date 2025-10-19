namespace unis.controls
{
    partial class ColumnHeaderEx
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
            this.lblText = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblText
            // 
            this.lblText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(52)))), ((int)(((byte)(66)))));
            this.lblText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblText.ForeColor = System.Drawing.Color.White;
            this.lblText.Location = new System.Drawing.Point(0, 0);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(102, 28);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "HeaderText";
            this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblText.MouseLeave += new System.EventHandler(this.ColumnHeaderEx_MouseLeave);
            this.lblText.Paint += new System.Windows.Forms.PaintEventHandler(this.lblText_Paint);
            this.lblText.MouseEnter += new System.EventHandler(this.ColumnHeaderEx_MouseEnter);
            // 
            // ColumnHeaderEx
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(53)))), ((int)(((byte)(67)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.lblText);
            this.Name = "ColumnHeaderEx";
            this.Size = new System.Drawing.Size(102, 28);
            this.MouseLeave += new System.EventHandler(this.ColumnHeaderEx_MouseLeave);
            this.MouseEnter += new System.EventHandler(this.ColumnHeaderEx_MouseEnter);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label lblText;
    }
}
