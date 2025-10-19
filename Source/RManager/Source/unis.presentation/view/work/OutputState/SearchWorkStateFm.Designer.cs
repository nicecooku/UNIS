namespace unis.presentation.view.work
{
    partial class SearchWorkStateFm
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
            this.tabMain = new unis.controls.CustomTabControl();
            this.tab_inout = new unis.controls.CustomTabButton();
            this.tab_late = new unis.controls.CustomTabButton();
            this.tab_lack = new unis.controls.CustomTabButton();
            this.tab_absent = new unis.controls.CustomTabButton();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabMain.BackColor = System.Drawing.Color.Transparent;
            this.tabMain.Location = new System.Drawing.Point(40, 125);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(919, 562);
            this.tabMain.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.tabMain.TabColor_BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tabMain.TabColor_BackColorClick = System.Drawing.Color.Black;
            this.tabMain.TabColor_textColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.tabMain.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.tabMain.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.tabMain.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.tabMain.TabHeight = 30;
            this.tabMain.TabIndex = 9;
            this.tabMain.Tabs = new unis.controls.CustomTabButton[] {
        this.tab_inout,
        this.tab_late,
        this.tab_lack,
        this.tab_absent};
            this.tabMain.TabSeparationColor = System.Drawing.Color.Gray;
            this.tabMain.TabWidth = 200;
            // 
            // tab_inout
            // 
            this.tab_inout.BackColor = System.Drawing.Color.Black;
            this.tab_inout.IsClick = true;
            this.tab_inout.Location = new System.Drawing.Point(0, 0);
            this.tab_inout.Name = "tab_inout";
            this.tab_inout.Size = new System.Drawing.Size(200, 30);
            this.tab_inout.TabButtonText = "Text";
            this.tab_inout.TabIndex = 0;
            this.tab_inout.TabSeparationColor = System.Drawing.Color.Gray;
            this.tab_inout.Tag = 0;
            // 
            // tab_late
            // 
            this.tab_late.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_late.IsClick = false;
            this.tab_late.Location = new System.Drawing.Point(200, 0);
            this.tab_late.Name = "tab_late";
            this.tab_late.Size = new System.Drawing.Size(200, 30);
            this.tab_late.TabButtonText = "Text";
            this.tab_late.TabIndex = 0;
            this.tab_late.TabSeparationColor = System.Drawing.Color.Gray;
            this.tab_late.Tag = 1;
            // 
            // tab_lack
            // 
            this.tab_lack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_lack.IsClick = false;
            this.tab_lack.Location = new System.Drawing.Point(400, 0);
            this.tab_lack.Name = "tab_lack";
            this.tab_lack.Size = new System.Drawing.Size(200, 30);
            this.tab_lack.TabButtonText = "Text";
            this.tab_lack.TabIndex = 0;
            this.tab_lack.TabSeparationColor = System.Drawing.Color.Gray;
            this.tab_lack.Tag = 2;
            // 
            // tab_absent
            // 
            this.tab_absent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_absent.IsClick = false;
            this.tab_absent.Location = new System.Drawing.Point(600, 0);
            this.tab_absent.Name = "tab_absent";
            this.tab_absent.Size = new System.Drawing.Size(200, 30);
            this.tab_absent.TabButtonText = "Text";
            this.tab_absent.TabIndex = 0;
            this.tab_absent.TabSeparationColor = System.Drawing.Color.Gray;
            this.tab_absent.Tag = 3;
            // 
            // SearchWorkStateFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(920, 65);
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "SearchWorkStateFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchWorkStateFm";
            this.Controls.SetChildIndex(this.tabMain, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.CustomTabControl tabMain;
        private unis.controls.CustomTabButton tab_late;
        private unis.controls.CustomTabButton tab_lack;
        private unis.controls.CustomTabButton tab_absent;
        private controls.CustomTabButton tab_inout;
    }
}