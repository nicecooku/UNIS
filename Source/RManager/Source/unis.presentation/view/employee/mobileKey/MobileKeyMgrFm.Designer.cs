namespace unis.presentation.view.employee.mobileKey
{
    partial class MobileKeyMgrFm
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
            this.tab_batch = new unis.controls.CustomTabButton();
            this.tab_history = new unis.controls.CustomTabButton();
            this.SuspendLayout();
            // 
            // customTabControl1
            // 
            this.customTabControl1.BackColor = System.Drawing.Color.Transparent;
            this.customTabControl1.Location = new System.Drawing.Point(42, 124);
            this.customTabControl1.Name = "customTabControl1";
            this.customTabControl1.SelectedIndex = 0;
            this.customTabControl1.Size = new System.Drawing.Size(810, 540);
            this.customTabControl1.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.customTabControl1.TabColor_BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.customTabControl1.TabColor_BackColorClick = System.Drawing.Color.Black;
            this.customTabControl1.TabColor_textColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.customTabControl1.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.customTabControl1.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabHeight = 30;
            this.customTabControl1.TabIndex = 10;
            this.customTabControl1.Tabs = new unis.controls.CustomTabButton[] {
        this.tab_batch,
        this.tab_history};
            this.customTabControl1.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.customTabControl1.TabWidth = 170;
            // 
            // tab_batch
            // 
            this.tab_batch.BackColor = System.Drawing.Color.Black;
            this.tab_batch.IsClick = true;
            this.tab_batch.Location = new System.Drawing.Point(0, 0);
            this.tab_batch.Name = "tab_batch";
            this.tab_batch.Size = new System.Drawing.Size(170, 30);
            this.tab_batch.TabButtonText = "Text";
            this.tab_batch.TabIndex = 0;
            this.tab_batch.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_batch.Tag = 0;
            // 
            // tab_history
            // 
            this.tab_history.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_history.IsClick = false;
            this.tab_history.Location = new System.Drawing.Point(170, 0);
            this.tab_history.Name = "tab_history";
            this.tab_history.Size = new System.Drawing.Size(170, 30);
            this.tab_history.TabButtonText = "Text";
            this.tab_history.TabIndex = 0;
            this.tab_history.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_history.Tag = 1;
            // 
            // MobileKeyMgrFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(813, 60);
            this.ClientSize = new System.Drawing.Size(893, 684);
            this.Controls.Add(this.customTabControl1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "MobileKeyMgrFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MobileKeyMgrFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MobileKeyMgrFm_FormClosing);
            this.Controls.SetChildIndex(this.customTabControl1, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.CustomTabControl customTabControl1;
        private controls.CustomTabButton tab_batch;
        private controls.CustomTabButton tab_history;
    }
}