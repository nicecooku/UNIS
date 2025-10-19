namespace unis.presentation.view.setting
{
    partial class SetDDNSFm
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblContractNo = new System.Windows.Forms.Label();
            this.lblUpdate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblHost = new System.Windows.Forms.Label();
            this.cbbUpdateTerm = new System.Windows.Forms.ComboBox();
            this.txtContractNo = new System.Windows.Forms.TextBox();
            this.txtHostName = new System.Windows.Forms.TextBox();
            this.chkUse = new unis.controls.CheckBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnInit = new unis.controls.ColorButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblContractNo);
            this.panel1.Controls.Add(this.lblUpdate);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblHost);
            this.panel1.Controls.Add(this.cbbUpdateTerm);
            this.panel1.Controls.Add(this.txtContractNo);
            this.panel1.Controls.Add(this.txtHostName);
            this.panel1.Location = new System.Drawing.Point(12, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(342, 160);
            this.panel1.TabIndex = 0;
            // 
            // lblContractNo
            // 
            this.lblContractNo.AutoSize = true;
            this.lblContractNo.Location = new System.Drawing.Point(4, 105);
            this.lblContractNo.Name = "lblContractNo";
            this.lblContractNo.Size = new System.Drawing.Size(74, 12);
            this.lblContractNo.TabIndex = 2;
            this.lblContractNo.Text = "#ContractNo";
            // 
            // lblUpdate
            // 
            this.lblUpdate.AutoSize = true;
            this.lblUpdate.Location = new System.Drawing.Point(4, 62);
            this.lblUpdate.Name = "lblUpdate";
            this.lblUpdate.Size = new System.Drawing.Size(84, 12);
            this.lblUpdate.TabIndex = 2;
            this.lblUpdate.Text = "#Update Term";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(175, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = ".unioncomm.co.kr";
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(4, 17);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(87, 12);
            this.lblHost.TabIndex = 2;
            this.lblHost.Text = "#lblHost Name";
            // 
            // cbbUpdateTerm
            // 
            this.cbbUpdateTerm.FormattingEnabled = true;
            this.cbbUpdateTerm.Items.AddRange(new object[] {
            "10 min",
            "20 min",
            "1 hour",
            "2 hour",
            "5 hour",
            "12 hour"});
            this.cbbUpdateTerm.Location = new System.Drawing.Point(48, 79);
            this.cbbUpdateTerm.Name = "cbbUpdateTerm";
            this.cbbUpdateTerm.Size = new System.Drawing.Size(121, 20);
            this.cbbUpdateTerm.TabIndex = 1;
            // 
            // txtContractNo
            // 
            this.txtContractNo.Location = new System.Drawing.Point(48, 123);
            this.txtContractNo.Name = "txtContractNo";
            this.txtContractNo.Size = new System.Drawing.Size(121, 21);
            this.txtContractNo.TabIndex = 0;
            // 
            // txtHostName
            // 
            this.txtHostName.Location = new System.Drawing.Point(48, 34);
            this.txtHostName.MaxLength = 9;
            this.txtHostName.Name = "txtHostName";
            this.txtHostName.Size = new System.Drawing.Size(121, 21);
            this.txtHostName.TabIndex = 0;
            // 
            // chkUse
            // 
            this.chkUse.BackColor = System.Drawing.Color.Transparent;
            this.chkUse.Checked = false;
            this.chkUse.CheckedImg = null;
            this.chkUse.CheckText = "#Enable";
            this.chkUse.Location = new System.Drawing.Point(12, 31);
            this.chkUse.Name = "chkUse";
            this.chkUse.NotCheckedImg = null;
            this.chkUse.Size = new System.Drawing.Size(16, 16);
            this.chkUse.TabIndex = 1;
            this.chkUse.CheckedChanged += new System.EventHandler(this.chkUse_CheckedChanged);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(274, 219);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 23;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(188, 219);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(80, 25);
            this.btnApply.TabIndex = 22;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnInit
            // 
            this.btnInit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInit.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInit.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnInit.ButtonText = "#초기화";
            this.btnInit.ButtonTextColor = System.Drawing.Color.White;
            this.btnInit.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnInit.ForeColor = System.Drawing.Color.White;
            this.btnInit.Location = new System.Drawing.Point(102, 219);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(80, 25);
            this.btnInit.TabIndex = 21;
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(3, 250);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(360, 23);
            this.lblStatus.TabIndex = 24;
            // 
            // SetDDNSFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(366, 276);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnInit);
            this.Controls.Add(this.chkUse);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetDDNSFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetDDNSFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetDDNSFm_FormClosing);
            this.Load += new System.EventHandler(this.SetDDNSFm_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.chkUse, 0);
            this.Controls.SetChildIndex(this.btnInit, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbbUpdateTerm;
        private System.Windows.Forms.TextBox txtHostName;
        private System.Windows.Forms.Label lblContractNo;
        private System.Windows.Forms.Label lblUpdate;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtContractNo;
        private System.Windows.Forms.Label label4;
        private unis.controls.CheckBoxEx chkUse;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.ColorButton btnInit;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblStatus;
    }
}