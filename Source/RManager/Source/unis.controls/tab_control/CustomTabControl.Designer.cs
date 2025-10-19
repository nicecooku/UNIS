namespace unis.controls
{
    partial class CustomTabControl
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
            this.pnlTabMenu = new System.Windows.Forms.Panel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlMain = new unis.controls.PanelEx();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTabMenu
            // 
            this.pnlTabMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnlTabMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlTabMenu.Name = "pnlTabMenu";
            this.pnlTabMenu.Size = new System.Drawing.Size(300, 40);
            this.pnlTabMenu.TabIndex = 0;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(39)))));
            this.pnlBottom.Controls.Add(this.pnlMain);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(0, 40);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(300, 160);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.DoubleBuffered = true;
            this.pnlMain.Location = new System.Drawing.Point(5, 5);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.ShowScrollbar = false;
            this.pnlMain.Size = new System.Drawing.Size(290, 150);
            this.pnlMain.TabIndex = 0;
            // 
            // CustomTabControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTabMenu);
            this.Name = "CustomTabControl";
            this.Size = new System.Drawing.Size(300, 200);
            this.Load += new System.EventHandler(this.CustomTabControl_Load);
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTabMenu;
        private System.Windows.Forms.Panel pnlBottom;
        private PanelEx pnlMain;
    }
}
