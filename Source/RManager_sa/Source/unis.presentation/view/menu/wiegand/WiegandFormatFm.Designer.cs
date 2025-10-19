namespace unis.presentation.view.menu.wiegand
{
    partial class WiegandFormatFm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.customTabControl1 = new unis.controls.CustomTabControl();
            this.customTabButton1 = new unis.controls.CustomTabButton();
            this.customTabButton2 = new unis.controls.CustomTabButton();
            this.SuspendLayout();
            // 
            // customTabControl1
            // 
            this.customTabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.customTabControl1.BackColor = System.Drawing.Color.Transparent;
            this.customTabControl1.Location = new System.Drawing.Point(40, 120);
            this.customTabControl1.Name = "customTabControl1";
            this.customTabControl1.SelectedIndex = 0;
            this.customTabControl1.Size = new System.Drawing.Size(720, 462);
            this.customTabControl1.TabColor = System.Drawing.Color.White;
            this.customTabControl1.TabColor_BackColor = System.Drawing.Color.Silver;
            this.customTabControl1.TabColor_BackColorClick = System.Drawing.Color.White;
            this.customTabControl1.TabColor_textColor = System.Drawing.Color.Black;
            this.customTabControl1.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(177)))), ((int)(((byte)(244)))));
            this.customTabControl1.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.customTabControl1.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(178)))), ((int)(((byte)(242)))));
            this.customTabControl1.TabHeight = 30;
            this.customTabControl1.TabIndex = 0;
            this.customTabControl1.Tabs = new unis.controls.CustomTabButton[] {
        this.customTabButton1,
        this.customTabButton2};
            this.customTabControl1.TabSeparationColor = System.Drawing.Color.Empty;
            this.customTabControl1.TabWidth = 125;
            this.customTabControl1.onClickTab += new unis.controls.CustomTabControl.ClickTabDelegate(this.customTabControl1_onClickTab);
            // 
            // customTabButton1
            // 
            this.customTabButton1.BackColor = System.Drawing.Color.White;
            this.customTabButton1.IsClick = true;
            this.customTabButton1.Location = new System.Drawing.Point(0, 0);
            this.customTabButton1.Name = "customTabButton1";
            this.customTabButton1.Size = new System.Drawing.Size(125, 30);
            this.customTabButton1.TabButtonText = "Wiegand Out";
            this.customTabButton1.TabIndex = 0;
            this.customTabButton1.TabSeparationColor = System.Drawing.Color.Empty;
            this.customTabButton1.Tag = 0;
            // 
            // customTabButton2
            // 
            this.customTabButton2.BackColor = System.Drawing.Color.Silver;
            this.customTabButton2.IsClick = false;
            this.customTabButton2.Location = new System.Drawing.Point(125, 0);
            this.customTabButton2.Name = "customTabButton2";
            this.customTabButton2.Size = new System.Drawing.Size(125, 30);
            this.customTabButton2.TabButtonText = "Wiegand In";
            this.customTabButton2.TabIndex = 0;
            this.customTabButton2.TabSeparationColor = System.Drawing.Color.Empty;
            this.customTabButton2.Tag = 1;
            // 
            // WiegandFormatFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(720, 60);
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.customTabControl1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "WiegandFormatFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Wiegand Format";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.WiegandFormatFm_FormClosing);
            this.Load += new System.EventHandler(this.WiegandFormatFm_Load);
            this.Controls.SetChildIndex(this.customTabControl1, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.CustomTabControl customTabControl1;
        private controls.CustomTabButton customTabButton1;
        private controls.CustomTabButton customTabButton2;
    }
}