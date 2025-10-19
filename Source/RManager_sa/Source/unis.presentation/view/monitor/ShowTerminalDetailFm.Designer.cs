namespace unis.presentation.view.monitor
{
    partial class ShowTerminalDetailFm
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
            this.tmrHide = new System.Windows.Forms.Timer(this.components);
            this.tmrShow = new System.Windows.Forms.Timer(this.components);
            this.lbTitle = new System.Windows.Forms.Label();
            this.lblTID = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblMacAddress = new System.Windows.Forms.Label();
            this.txtTID = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.Label();
            this.txtMacAddr = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.txtVersion = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ptbClose = new System.Windows.Forms.PictureBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.txtBranch = new System.Windows.Forms.Label();
            this.lblInstallType = new System.Windows.Forms.Label();
            this.txtInstallType = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.txtFunction = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.Label();
            this.lblTimezone = new System.Windows.Forms.Label();
            this.txtTimezone = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbClose)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrHide
            // 
            this.tmrHide.Interval = 1;
            this.tmrHide.Tick += new System.EventHandler(this.tmrHide_Tick);
            // 
            // tmrShow
            // 
            this.tmrShow.Enabled = true;
            this.tmrShow.Interval = 10;
            this.tmrShow.Tick += new System.EventHandler(this.tmrShow_Tick);
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.BackColor = System.Drawing.Color.Transparent;
            //this.lbTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lbTitle.Location = new System.Drawing.Point(31, 8);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(125, 14);
            this.lbTitle.TabIndex = 4;
            this.lbTitle.Text = "Terminal Infomaion";
            // 
            // lblTID
            // 
            this.lblTID.AutoSize = true;
            this.lblTID.BackColor = System.Drawing.Color.Transparent;
            //this.lblTID.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblTID.Location = new System.Drawing.Point(21, 49);
            this.lblTID.Name = "lblTID";
            this.lblTID.Size = new System.Drawing.Size(69, 14);
            this.lblTID.TabIndex = 6;
            this.lblTID.Text = "Terminal ID";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            //this.lblName.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblName.Location = new System.Drawing.Point(21, 72);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(38, 14);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "Name";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.BackColor = System.Drawing.Color.Transparent;
            //this.lblIP.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblIP.Location = new System.Drawing.Point(21, 95);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(61, 14);
            this.lblIP.TabIndex = 6;
            this.lblIP.Text = "IPAddress";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            //this.lblStatus.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblStatus.Location = new System.Drawing.Point(21, 165);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 14);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status";
            // 
            // lblMacAddress
            // 
            this.lblMacAddress.AutoSize = true;
            this.lblMacAddress.BackColor = System.Drawing.Color.Transparent;
            //this.lblMacAddress.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblMacAddress.Location = new System.Drawing.Point(21, 118);
            this.lblMacAddress.Name = "lblMacAddress";
            this.lblMacAddress.Size = new System.Drawing.Size(71, 14);
            this.lblMacAddress.TabIndex = 6;
            this.lblMacAddress.Text = "MacAddress";
            // 
            // txtTID
            // 
            this.txtTID.AutoSize = true;
            this.txtTID.BackColor = System.Drawing.Color.Transparent;
            //this.txtTID.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtTID.Location = new System.Drawing.Point(143, 49);
            this.txtTID.Name = "txtTID";
            this.txtTID.Size = new System.Drawing.Size(46, 14);
            this.txtTID.TabIndex = 6;
            this.txtTID.Text = "[None]";
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.BackColor = System.Drawing.Color.Transparent;
            //this.txtName.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtName.Location = new System.Drawing.Point(143, 72);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(46, 14);
            this.txtName.TabIndex = 6;
            this.txtName.Text = "[None]";
            // 
            // txtIP
            // 
            this.txtIP.AutoSize = true;
            this.txtIP.BackColor = System.Drawing.Color.Transparent;
            //this.txtIP.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtIP.Location = new System.Drawing.Point(143, 95);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(46, 14);
            this.txtIP.TabIndex = 6;
            this.txtIP.Text = "[None]";
            // 
            // txtStatus
            // 
            this.txtStatus.AutoSize = true;
            this.txtStatus.BackColor = System.Drawing.Color.Transparent;
            //this.txtStatus.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtStatus.Location = new System.Drawing.Point(143, 165);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(46, 14);
            this.txtStatus.TabIndex = 6;
            this.txtStatus.Text = "[None]";
            // 
            // txtMacAddr
            // 
            this.txtMacAddr.AutoSize = true;
            this.txtMacAddr.BackColor = System.Drawing.Color.Transparent;
            //this.txtMacAddr.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtMacAddr.Location = new System.Drawing.Point(143, 118);
            this.txtMacAddr.Name = "txtMacAddr";
            this.txtMacAddr.Size = new System.Drawing.Size(46, 14);
            this.txtMacAddr.TabIndex = 6;
            this.txtMacAddr.Text = "[None]";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            //this.lblVersion.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblVersion.Location = new System.Drawing.Point(21, 141);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(47, 14);
            this.lblVersion.TabIndex = 6;
            this.lblVersion.Text = "Version";
            // 
            // txtVersion
            // 
            this.txtVersion.AutoSize = true;
            this.txtVersion.BackColor = System.Drawing.Color.Transparent;
            //this.txtVersion.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtVersion.Location = new System.Drawing.Point(143, 141);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(46, 14);
            this.txtVersion.TabIndex = 6;
            this.txtVersion.Text = "[None]";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Location = new System.Drawing.Point(2, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(24, 24);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // ptbClose
            // 
            this.ptbClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ptbClose.BackColor = System.Drawing.Color.Transparent;
            this.ptbClose.Image = global::unis.presentation.Properties.Resources.exit1;
            this.ptbClose.Location = new System.Drawing.Point(300, 3);
            this.ptbClose.Name = "ptbClose";
            this.ptbClose.Size = new System.Drawing.Size(20, 20);
            this.ptbClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbClose.TabIndex = 1;
            this.ptbClose.TabStop = false;
            this.ptbClose.Click += new System.EventHandler(this.ptbClose_Click);
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.Transparent;
            //this.lblBranch.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblBranch.Location = new System.Drawing.Point(21, 214);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(44, 14);
            this.lblBranch.TabIndex = 6;
            this.lblBranch.Text = "Branch";
            // 
            // txtBranch
            // 
            this.txtBranch.AutoSize = true;
            this.txtBranch.BackColor = System.Drawing.Color.Transparent;
            //this.txtBranch.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtBranch.Location = new System.Drawing.Point(143, 214);
            this.txtBranch.Name = "txtBranch";
            this.txtBranch.Size = new System.Drawing.Size(46, 14);
            this.txtBranch.TabIndex = 6;
            this.txtBranch.Text = "[None]";
            // 
            // lblInstallType
            // 
            this.lblInstallType.AutoSize = true;
            this.lblInstallType.BackColor = System.Drawing.Color.Transparent;
            //this.lblInstallType.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblInstallType.Location = new System.Drawing.Point(21, 237);
            this.lblInstallType.Name = "lblInstallType";
            this.lblInstallType.Size = new System.Drawing.Size(66, 14);
            this.lblInstallType.TabIndex = 6;
            this.lblInstallType.Text = "InstallType";
            // 
            // txtInstallType
            // 
            this.txtInstallType.AutoSize = true;
            this.txtInstallType.BackColor = System.Drawing.Color.Transparent;
            //this.txtInstallType.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtInstallType.Location = new System.Drawing.Point(143, 237);
            this.txtInstallType.Name = "txtInstallType";
            this.txtInstallType.Size = new System.Drawing.Size(46, 14);
            this.txtInstallType.TabIndex = 6;
            this.txtInstallType.Text = "[None]";
            // 
            // lblFunction
            // 
            this.lblFunction.AutoSize = true;
            this.lblFunction.BackColor = System.Drawing.Color.Transparent;
            //this.lblFunction.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblFunction.Location = new System.Drawing.Point(21, 260);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(54, 14);
            this.lblFunction.TabIndex = 6;
            this.lblFunction.Text = "Function";
            // 
            // txtFunction
            // 
            this.txtFunction.AutoSize = true;
            this.txtFunction.BackColor = System.Drawing.Color.Transparent;
            //this.txtFunction.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtFunction.Location = new System.Drawing.Point(143, 260);
            this.txtFunction.Name = "txtFunction";
            this.txtFunction.Size = new System.Drawing.Size(46, 14);
            this.txtFunction.TabIndex = 6;
            this.txtFunction.Text = "[None]";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            //this.lblType.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblType.Location = new System.Drawing.Point(21, 330);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(35, 14);
            this.lblType.TabIndex = 6;
            this.lblType.Text = "Type";
            // 
            // txtType
            // 
            this.txtType.AutoSize = true;
            this.txtType.BackColor = System.Drawing.Color.Transparent;
            //this.txtType.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtType.Location = new System.Drawing.Point(143, 330);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(46, 14);
            this.txtType.TabIndex = 6;
            this.txtType.Text = "[None]";
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.BackColor = System.Drawing.Color.Transparent;
            //this.lblLocation.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblLocation.Location = new System.Drawing.Point(21, 283);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(53, 14);
            this.lblLocation.TabIndex = 6;
            this.lblLocation.Text = "Location";
            // 
            // txtLocation
            // 
            this.txtLocation.AutoSize = true;
            this.txtLocation.BackColor = System.Drawing.Color.Transparent;
            //this.txtLocation.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtLocation.Location = new System.Drawing.Point(143, 283);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(46, 14);
            this.txtLocation.TabIndex = 6;
            this.txtLocation.Text = "[None]";
            // 
            // lblTimezone
            // 
            this.lblTimezone.AutoSize = true;
            this.lblTimezone.BackColor = System.Drawing.Color.Transparent;
            //this.lblTimezone.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblTimezone.Location = new System.Drawing.Point(21, 306);
            this.lblTimezone.Name = "lblTimezone";
            this.lblTimezone.Size = new System.Drawing.Size(60, 14);
            this.lblTimezone.TabIndex = 6;
            this.lblTimezone.Text = "Timezone";
            // 
            // txtTimezone
            // 
            this.txtTimezone.AutoSize = true;
            this.txtTimezone.BackColor = System.Drawing.Color.Transparent;
            //this.txtTimezone.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtTimezone.Location = new System.Drawing.Point(143, 306);
            this.txtTimezone.Name = "txtTimezone";
            this.txtTimezone.Size = new System.Drawing.Size(46, 14);
            this.txtTimezone.TabIndex = 6;
            this.txtTimezone.Text = "[None]";
            // 
            // ShowTerminalDetailFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(217)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(323, 370);
            this.Controls.Add(this.txtTimezone);
            this.Controls.Add(this.txtVersion);
            this.Controls.Add(this.lblTimezone);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.txtMacAddr);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.lblMacAddress);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtFunction);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.lblIP);
            this.Controls.Add(this.txtInstallType);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblInstallType);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtBranch);
            this.Controls.Add(this.txtTID);
            this.Controls.Add(this.lblBranch);
            this.Controls.Add(this.lblTID);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.ptbClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ShowTerminalDetailFm";
            this.Opacity = 0D;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Terminal infomation";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.AlarmMessageFm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ShowTerminalDetailFm_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ShowTerminalDetailFm_MouseDown);
            this.MouseEnter += new System.EventHandler(this.ShowTerminalDetailFm_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ShowTerminalDetailFm_MouseLeave);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ShowTerminalDetailFm_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ptbClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmrHide;
        private System.Windows.Forms.Timer tmrShow;
        private System.Windows.Forms.PictureBox ptbClose;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblMacAddress;
        private System.Windows.Forms.Label txtTID;
        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.Label txtIP;
        private System.Windows.Forms.Label txtStatus;
        private System.Windows.Forms.Label txtMacAddr;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label txtVersion;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label txtBranch;
        private System.Windows.Forms.Label lblInstallType;
        private System.Windows.Forms.Label txtInstallType;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Label txtFunction;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label txtType;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label txtLocation;
        private System.Windows.Forms.Label lblTimezone;
        private System.Windows.Forms.Label txtTimezone;
    }
}