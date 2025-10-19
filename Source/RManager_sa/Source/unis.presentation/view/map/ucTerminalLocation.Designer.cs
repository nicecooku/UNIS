namespace unis.presentation.view.map
{
    partial class ucTerminalLocation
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
            this.lblTerminalLocation = new System.Windows.Forms.Label();
            this.pnlMain = new unis.controls.PanelEx();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTerminalLocation
            // 
            this.lblTerminalLocation.AutoSize = true;
            this.lblTerminalLocation.BackColor = System.Drawing.Color.Transparent;
            this.lblTerminalLocation.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblTerminalLocation.Location = new System.Drawing.Point(10, 10);
            this.lblTerminalLocation.Name = "lblTerminalLocation";
            this.lblTerminalLocation.Size = new System.Drawing.Size(149, 12);
            this.lblTerminalLocation.TabIndex = 0;
            this.lblTerminalLocation.Text = "#Terminal Position Image";
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.pnlMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlMain.Controls.Add(this.lblTerminalLocation);
            this.pnlMain.Location = new System.Drawing.Point(8, 8);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(584, 384);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseMove);
            this.pnlMain.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlMain_MouseClick);
            this.pnlMain.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseDown);
            this.pnlMain.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseUp);
            // 
            // ucTerminalLocation
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(129)))), ((int)(((byte)(129)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.pnlMain);
            this.Name = "ucTerminalLocation";
            this.Size = new System.Drawing.Size(600, 400);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseMove);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseDown);
            this.Resize += new System.EventHandler(this.ucTerminalLocation_Resize);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucTerminalLocation_MouseUp);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTerminalLocation;
        public unis.controls.PanelEx pnlMain;
    }
}
