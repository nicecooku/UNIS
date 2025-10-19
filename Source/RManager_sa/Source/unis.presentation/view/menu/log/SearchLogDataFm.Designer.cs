namespace unis.presentation.view.menu
{
    partial class SearchLogDataFm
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
            this.tab_authResult = new unis.controls.CustomTabButton();
            this.tab_auditServer = new unis.controls.CustomTabButton();
            this.tab_auditTerminal = new unis.controls.CustomTabButton();
            this.tab_adminLogon = new unis.controls.CustomTabButton();
            this.tab_terminalEvent = new unis.controls.CustomTabButton();
            this.tab_tempRecord = new unis.controls.CustomTabButton();
            this.tab_terminalCmd = new unis.controls.CustomTabButton();
            this.SuspendLayout();
            // 
            // customTabControl1
            // 
            this.customTabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.customTabControl1.BackColor = System.Drawing.Color.Transparent;
            this.customTabControl1.Location = new System.Drawing.Point(40, 110);
            this.customTabControl1.Name = "customTabControl1";
            this.customTabControl1.SelectedIndex = 0;
            this.customTabControl1.Size = new System.Drawing.Size(943, 628);
            this.customTabControl1.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.customTabControl1.TabColor_BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.customTabControl1.TabColor_BackColorClick = System.Drawing.Color.Black;
            this.customTabControl1.TabColor_textColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.customTabControl1.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.customTabControl1.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabHeight = 30;
            this.customTabControl1.TabIndex = 7;
            this.customTabControl1.Tabs = new unis.controls.CustomTabButton[] {
        this.tab_authResult,
        this.tab_auditServer,
        this.tab_auditTerminal,
        this.tab_adminLogon,
        this.tab_terminalEvent,
        this.tab_tempRecord,
        this.tab_terminalCmd};
            this.customTabControl1.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.customTabControl1.TabWidth = 135;
            this.customTabControl1.onClickTab += new unis.controls.CustomTabControl.ClickTabDelegate(this.customTabControl1_onClickTab);
            // 
            // tab_authResult
            // 
            this.tab_authResult.BackColor = System.Drawing.Color.Black;
            this.tab_authResult.IsClick = true;
            this.tab_authResult.Location = new System.Drawing.Point(0, 0);
            this.tab_authResult.Name = "tab_authResult";
            this.tab_authResult.Size = new System.Drawing.Size(135, 30);
            this.tab_authResult.TabButtonText = "Text";
            this.tab_authResult.TabIndex = 0;
            this.tab_authResult.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_authResult.Tag = 0;
            // 
            // tab_auditServer
            // 
            this.tab_auditServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_auditServer.IsClick = false;
            this.tab_auditServer.Location = new System.Drawing.Point(135, 0);
            this.tab_auditServer.Name = "tab_auditServer";
            this.tab_auditServer.Size = new System.Drawing.Size(135, 30);
            this.tab_auditServer.TabButtonText = "Text";
            this.tab_auditServer.TabIndex = 0;
            this.tab_auditServer.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_auditServer.Tag = 1;
            // 
            // tab_auditTerminal
            // 
            this.tab_auditTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_auditTerminal.IsClick = false;
            this.tab_auditTerminal.Location = new System.Drawing.Point(270, 0);
            this.tab_auditTerminal.Name = "tab_auditTerminal";
            this.tab_auditTerminal.Size = new System.Drawing.Size(135, 30);
            this.tab_auditTerminal.TabButtonText = "Text";
            this.tab_auditTerminal.TabIndex = 0;
            this.tab_auditTerminal.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_auditTerminal.Tag = 2;
            // 
            // tab_adminLogon
            // 
            this.tab_adminLogon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_adminLogon.IsClick = false;
            this.tab_adminLogon.Location = new System.Drawing.Point(405, 0);
            this.tab_adminLogon.Name = "tab_adminLogon";
            this.tab_adminLogon.Size = new System.Drawing.Size(135, 30);
            this.tab_adminLogon.TabButtonText = "Text";
            this.tab_adminLogon.TabIndex = 0;
            this.tab_adminLogon.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_adminLogon.Tag = 3;
            // 
            // tab_terminalEvent
            // 
            this.tab_terminalEvent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_terminalEvent.IsClick = false;
            this.tab_terminalEvent.Location = new System.Drawing.Point(540, 0);
            this.tab_terminalEvent.Name = "tab_terminalEvent";
            this.tab_terminalEvent.Size = new System.Drawing.Size(135, 30);
            this.tab_terminalEvent.TabButtonText = "Text";
            this.tab_terminalEvent.TabIndex = 0;
            this.tab_terminalEvent.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_terminalEvent.Tag = 4;
            // 
            // tab_tempRecord
            // 
            this.tab_tempRecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_tempRecord.IsClick = false;
            this.tab_tempRecord.Location = new System.Drawing.Point(675, 0);
            this.tab_tempRecord.Name = "tab_tempRecord";
            this.tab_tempRecord.Size = new System.Drawing.Size(135, 30);
            this.tab_tempRecord.TabButtonText = "Text";
            this.tab_tempRecord.TabIndex = 0;
            this.tab_tempRecord.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_tempRecord.Tag = 5;
            // 
            // tab_terminalCmd
            // 
            this.tab_terminalCmd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_terminalCmd.IsClick = false;
            this.tab_terminalCmd.Location = new System.Drawing.Point(810, 0);
            this.tab_terminalCmd.Name = "tab_terminalCmd";
            this.tab_terminalCmd.Size = new System.Drawing.Size(135, 30);
            this.tab_terminalCmd.TabButtonText = "Text";
            this.tab_terminalCmd.TabIndex = 0;
            this.tab_terminalCmd.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_terminalCmd.Tag = 6;
            // 
            // SearchLogDataFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BasicStyleTopSize = new System.Drawing.Size(944, 50);
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.customTabControl1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(1024, 768);
            this.Name = "SearchLogDataFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchLogDataFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SearchLogDataFm_FormClosing);
            this.Move += new System.EventHandler(this.SearchLogDataFm_Move);
            this.Resize += new System.EventHandler(this.SearchLogDataFm_Resize);
            this.Controls.SetChildIndex(this.customTabControl1, 0);
            this.ResumeLayout(false);

        }

        #endregion

        private controls.CustomTabControl customTabControl1;
        private controls.CustomTabButton tab_authResult;
        private controls.CustomTabButton tab_auditServer;
        private controls.CustomTabButton tab_auditTerminal;
        private controls.CustomTabButton tab_adminLogon;
        private controls.CustomTabButton tab_terminalEvent;
        private controls.CustomTabButton tab_tempRecord;
        private controls.CustomTabButton tab_terminalCmd;
    }
}