namespace unis.presentation.popup
{
    partial class PopupNotifierFm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        /// 
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tmrAnimation = new System.Windows.Forms.Timer(this.components);
            this.tmrWait = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tmrAnimation
            // 
            this.tmrAnimation.Interval = 1000;
            this.tmrAnimation.Tick += new System.EventHandler(this.tmrAnimation_Tick);
            // 
            // tmrWait
            // 
            this.tmrWait.Interval = 1000;
            this.tmrWait.Tick += new System.EventHandler(this.tmrWait_Tick);
            // 
            // PopupNotifierFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(280, 66);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PopupNotifierFm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PopupNotifierFm_FormClosed);
            this.VisibleChanged += new System.EventHandler(this.PopupNotifierFm_VisibleChanged);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.PopupNotifierFm_Paint);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.PopupNotifierFm_MouseClick);
            this.MouseEnter += new System.EventHandler(this.PopupNotifierFm_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.PopupNotifierFm_MouseLeave);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PopupNotifierFm_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PopupNotifierFm_MouseUp);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer tmrAnimation;
        private System.Windows.Forms.Timer tmrWait;
    }
}