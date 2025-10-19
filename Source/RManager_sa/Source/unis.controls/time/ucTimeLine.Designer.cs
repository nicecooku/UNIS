namespace unis.controls
{
    partial class ucTimeLine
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmInit = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmShowValue = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmTimeDisplay = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmIntervalDisplay = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmOutlineDisplay = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmInit,
            this.ctmShowValue,
            this.viewToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(139, 70);
            // 
            // ctmInit
            // 
            this.ctmInit.Name = "ctmInit";
            this.ctmInit.Size = new System.Drawing.Size(138, 22);
            this.ctmInit.Text = "&Initialize";
            this.ctmInit.Click += new System.EventHandler(this.ctmInit_Click);
            // 
            // ctmShowValue
            // 
            this.ctmShowValue.Name = "ctmShowValue";
            this.ctmShowValue.Size = new System.Drawing.Size(138, 22);
            this.ctmShowValue.Text = "&Show Value";
            this.ctmShowValue.Click += new System.EventHandler(this.ctmShowValue_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmTimeDisplay,
            this.ctmIntervalDisplay,
            this.ctmOutlineDisplay});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.viewToolStripMenuItem.Text = "&Display";
            // 
            // ctmTimeDisplay
            // 
            this.ctmTimeDisplay.Name = "ctmTimeDisplay";
            this.ctmTimeDisplay.Size = new System.Drawing.Size(113, 22);
            this.ctmTimeDisplay.Text = "&Time";
            this.ctmTimeDisplay.Click += new System.EventHandler(this.ctmTimeDisplay_Click);
            // 
            // ctmIntervalDisplay
            // 
            this.ctmIntervalDisplay.Name = "ctmIntervalDisplay";
            this.ctmIntervalDisplay.Size = new System.Drawing.Size(113, 22);
            this.ctmIntervalDisplay.Text = "&Interval";
            this.ctmIntervalDisplay.Click += new System.EventHandler(this.ctmIntervalDisplay_Click);
            // 
            // ctmOutlineDisplay
            // 
            this.ctmOutlineDisplay.Name = "ctmOutlineDisplay";
            this.ctmOutlineDisplay.Size = new System.Drawing.Size(113, 22);
            this.ctmOutlineDisplay.Text = "&Outline";
            this.ctmOutlineDisplay.Click += new System.EventHandler(this.ctmOutlineDisplay_Click);
            // 
            // ucTimeLine
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AliceBlue;
            
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.DoubleBuffered = true;
            this.Name = "ucTimeLine";
            this.Size = new System.Drawing.Size(300, 30);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucTimeLine_Paint);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ucTimeLine_MouseMove);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ucTimeLine_MouseClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucTimeLine_MouseDown);
            this.Resize += new System.EventHandler(this.ucTimeLine_Resize);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucTimeLine_MouseUp);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ctmInit;
        private System.Windows.Forms.ToolStripMenuItem ctmShowValue;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ctmTimeDisplay;
        private System.Windows.Forms.ToolStripMenuItem ctmIntervalDisplay;
        private System.Windows.Forms.ToolStripMenuItem ctmOutlineDisplay;
    }
}
