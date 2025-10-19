namespace unis.controls
{
    partial class PopupHelpCtrl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // PopupHelpCtrl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::unis.controls.Resource.icon_question;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.DoubleBuffered = true;
            this.MaximumSize = new System.Drawing.Size(25, 25);
            this.MinimumSize = new System.Drawing.Size(15, 15);
            this.Name = "PopupHelpCtrl";
            this.Size = new System.Drawing.Size(15, 15);
            this.EnabledChanged += new System.EventHandler(this.CBPopupHelpCtrl_EnabledChanged);
            this.MouseEnter += new System.EventHandler(this.PopupHelpCtrl_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.PopupHelpCtrl_MouseLeave);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
