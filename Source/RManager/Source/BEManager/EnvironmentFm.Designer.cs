namespace BEManager
{
    partial class EnvironmentFm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EnvironmentFm));
            this.txtUDBIP = new System.Windows.Forms.TextBox();
            this.txtUDBPort = new System.Windows.Forms.TextBox();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtWebPort = new System.Windows.Forms.TextBox();
            this.btnCertFind = new System.Windows.Forms.Button();
            this.chkUseSSL = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtWebCertFile = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtWebAddress = new System.Windows.Forms.TextBox();
            this.txtWebCertPwd = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.taskPane1 = new XPExplorerBar.TaskPane();
            this.expando_finger = new XPExplorerBar.Expando();
            this.expando_avigilon = new XPExplorerBar.Expando();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).BeginInit();
            this.taskPane1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_finger)).BeginInit();
            this.expando_finger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_avigilon)).BeginInit();
            this.expando_avigilon.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUDBIP
            // 
            this.txtUDBIP.Location = new System.Drawing.Point(374, 41);
            this.txtUDBIP.Name = "txtUDBIP";
            this.txtUDBIP.Size = new System.Drawing.Size(162, 21);
            this.txtUDBIP.TabIndex = 2;
            // 
            // txtUDBPort
            // 
            this.txtUDBPort.Location = new System.Drawing.Point(374, 69);
            this.txtUDBPort.Name = "txtUDBPort";
            this.txtUDBPort.Size = new System.Drawing.Size(162, 21);
            this.txtUDBPort.TabIndex = 3;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Location = new System.Drawing.Point(99, 40);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(162, 21);
            this.txtServerIP.TabIndex = 0;
            // 
            // txtServerPort
            // 
            this.txtServerPort.Location = new System.Drawing.Point(99, 68);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(162, 21);
            this.txtServerPort.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Server Port";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Server IP";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(295, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "UDB Port";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(295, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "UDB IP";
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(581, 310);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(100, 25);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(687, 310);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 25);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtWebPort);
            this.groupBox2.Location = new System.Drawing.Point(14, 34);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(304, 73);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Web Socket Info";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Server Port";
            // 
            // txtWebPort
            // 
            this.txtWebPort.Location = new System.Drawing.Point(104, 25);
            this.txtWebPort.Name = "txtWebPort";
            this.txtWebPort.Size = new System.Drawing.Size(162, 21);
            this.txtWebPort.TabIndex = 4;
            this.txtWebPort.Text = "9875";
            // 
            // btnCertFind
            // 
            this.btnCertFind.Location = new System.Drawing.Point(1052, 224);
            this.btnCertFind.Name = "btnCertFind";
            this.btnCertFind.Size = new System.Drawing.Size(23, 23);
            this.btnCertFind.TabIndex = 4;
            this.btnCertFind.Text = "...";
            this.btnCertFind.UseVisualStyleBackColor = true;
            this.btnCertFind.Visible = false;
            this.btnCertFind.Click += new System.EventHandler(this.btnCertFind_Click);
            // 
            // chkUseSSL
            // 
            this.chkUseSSL.AutoSize = true;
            this.chkUseSSL.Location = new System.Drawing.Point(798, 282);
            this.chkUseSSL.Name = "chkUseSSL";
            this.chkUseSSL.Size = new System.Drawing.Size(83, 16);
            this.chkUseSSL.TabIndex = 3;
            this.chkUseSSL.Text = "Using SSL";
            this.chkUseSSL.UseVisualStyleBackColor = true;
            this.chkUseSSL.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(795, 256);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 12);
            this.label8.TabIndex = 2;
            this.label8.Text = "Certificate Pwd";
            this.label8.Visible = false;
            // 
            // txtWebCertFile
            // 
            this.txtWebCertFile.Location = new System.Drawing.Point(887, 224);
            this.txtWebCertFile.Name = "txtWebCertFile";
            this.txtWebCertFile.Size = new System.Drawing.Size(162, 21);
            this.txtWebCertFile.TabIndex = 0;
            this.txtWebCertFile.Text = "cert\\avobiometric.loc.pfx";
            this.txtWebCertFile.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(795, 228);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 12);
            this.label7.TabIndex = 2;
            this.label7.Text = "CertificateFile";
            this.label7.Visible = false;
            // 
            // txtWebAddress
            // 
            this.txtWebAddress.Enabled = false;
            this.txtWebAddress.Location = new System.Drawing.Point(887, 197);
            this.txtWebAddress.Name = "txtWebAddress";
            this.txtWebAddress.Size = new System.Drawing.Size(162, 21);
            this.txtWebAddress.TabIndex = 0;
            this.txtWebAddress.Text = "127.0.0.1";
            this.txtWebAddress.Visible = false;
            // 
            // txtWebCertPwd
            // 
            this.txtWebCertPwd.Location = new System.Drawing.Point(887, 252);
            this.txtWebCertPwd.Name = "txtWebCertPwd";
            this.txtWebCertPwd.PasswordChar = '*';
            this.txtWebCertPwd.Size = new System.Drawing.Size(162, 21);
            this.txtWebCertPwd.TabIndex = 1;
            this.txtWebCertPwd.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(795, 201);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 12);
            this.label5.TabIndex = 2;
            this.label5.Text = "Server IP";
            this.label5.Visible = false;
            // 
            // taskPane1
            // 
            this.taskPane1.AutoScroll = true;
            this.taskPane1.AutoScrollMargin = new System.Drawing.Size(12, 12);
            this.taskPane1.CustomSettings.GradientEndColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.CustomSettings.GradientStartColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.Expandos.AddRange(new XPExplorerBar.Expando[] {
            this.expando_finger,
            this.expando_avigilon});
            this.taskPane1.Location = new System.Drawing.Point(12, 33);
            this.taskPane1.Name = "taskPane1";
            this.taskPane1.Size = new System.Drawing.Size(777, 268);
            this.taskPane1.TabIndex = 16;
            this.taskPane1.Text = "taskPane1";
            // 
            // expando_finger
            // 
            this.expando_finger.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_finger.Animate = true;
            this.expando_finger.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_finger.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_finger.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_finger.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_finger.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_finger.CustomHeaderSettings.TitleGradient = true;
            this.expando_finger.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_finger.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_finger.ExpandedHeight = 110;
            this.expando_finger.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_finger.Items.AddRange(new System.Windows.Forms.Control[] {
            this.txtUDBPort,
            this.txtUDBIP,
            this.label1,
            this.txtServerIP,
            this.txtServerPort,
            this.label2,
            this.label3,
            this.label4});
            this.expando_finger.Location = new System.Drawing.Point(12, 12);
            this.expando_finger.Name = "expando_finger";
            this.expando_finger.Size = new System.Drawing.Size(753, 110);
            this.expando_finger.SpecialGroup = true;
            this.expando_finger.TabIndex = 0;
            this.expando_finger.Text = "UNIS Connect Info";
            // 
            // expando_avigilon
            // 
            this.expando_avigilon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_avigilon.Animate = true;
            this.expando_avigilon.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_avigilon.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_avigilon.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_avigilon.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_avigilon.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_avigilon.CustomHeaderSettings.TitleGradient = true;
            this.expando_avigilon.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_avigilon.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_avigilon.ExpandedHeight = 121;
            this.expando_avigilon.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_avigilon.Items.AddRange(new System.Windows.Forms.Control[] {
            this.groupBox2});
            this.expando_avigilon.Location = new System.Drawing.Point(12, 134);
            this.expando_avigilon.Name = "expando_avigilon";
            this.expando_avigilon.Size = new System.Drawing.Size(753, 121);
            this.expando_avigilon.SpecialGroup = true;
            this.expando_avigilon.TabIndex = 0;
            this.expando_avigilon.Text = "Avigilon Info";
            this.expando_avigilon.Visible = false;
            // 
            // EnvironmentFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(801, 348);
            this.Controls.Add(this.taskPane1);
            this.Controls.Add(this.txtWebCertFile);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtWebCertPwd);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.chkUseSSL);
            this.Controls.Add(this.btnCertFind);
            this.Controls.Add(this.txtWebAddress);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EnvironmentFm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Environments";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.EnvironmentFm_Load);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.txtWebAddress, 0);
            this.Controls.SetChildIndex(this.btnCertFind, 0);
            this.Controls.SetChildIndex(this.chkUseSSL, 0);
            this.Controls.SetChildIndex(this.label8, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.txtWebCertPwd, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.txtWebCertFile, 0);
            this.Controls.SetChildIndex(this.taskPane1, 0);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).EndInit();
            this.taskPane1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expando_finger)).EndInit();
            this.expando_finger.ResumeLayout(false);
            this.expando_finger.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_avigilon)).EndInit();
            this.expando_avigilon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtUDBIP;
        private System.Windows.Forms.TextBox txtUDBPort;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtWebCertFile;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtWebAddress;
        private System.Windows.Forms.TextBox txtWebCertPwd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtWebPort;
        private System.Windows.Forms.CheckBox chkUseSSL;
        private XPExplorerBar.TaskPane taskPane1;
        private XPExplorerBar.Expando expando_finger;
        private XPExplorerBar.Expando expando_avigilon;
        private System.Windows.Forms.Button btnCertFind;
    }
}