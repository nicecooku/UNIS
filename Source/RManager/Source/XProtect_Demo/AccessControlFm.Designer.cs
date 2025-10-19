namespace XProtect_Demo
{
    partial class AccessControlFm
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
            this.txtIPAddress = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grbAC = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lsvEvent = new System.Windows.Forms.ListView();
            this.btnEventRefresh = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtTID = new System.Windows.Forms.TextBox();
            this.lsvDoor = new System.Windows.Forms.ListView();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnHoldOpen = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnUnlock = new System.Windows.Forms.Button();
            this.btnLock = new System.Windows.Forms.Button();
            this.btnDoorRefresh = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lsvUser = new System.Windows.Forms.ListView();
            this.btnUserRefresh = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.grbAC.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtIPAddress
            // 
            this.txtIPAddress.Location = new System.Drawing.Point(84, 22);
            this.txtIPAddress.Name = "txtIPAddress";
            this.txtIPAddress.Size = new System.Drawing.Size(197, 21);
            this.txtIPAddress.TabIndex = 0;
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(84, 49);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(197, 21);
            this.txtPort.TabIndex = 0;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(84, 76);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(197, 21);
            this.txtUserName.TabIndex = 0;
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(84, 103);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.Size = new System.Drawing.Size(197, 21);
            this.txtPwd.TabIndex = 0;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(299, 20);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(105, 23);
            this.btnConnect.TabIndex = 1;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnTestConnect_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "IPAddress";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Port";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "Username";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "Password";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtIPAddress);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtPort);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtUserName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtPwd);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(754, 138);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // grbAC
            // 
            this.grbAC.Controls.Add(this.tabControl1);
            this.grbAC.Enabled = false;
            this.grbAC.Location = new System.Drawing.Point(12, 156);
            this.grbAC.Name = "grbAC";
            this.grbAC.Size = new System.Drawing.Size(754, 334);
            this.grbAC.TabIndex = 4;
            this.grbAC.TabStop = false;
            this.grbAC.Text = "groupBox2";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 17);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(748, 314);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lsvEvent);
            this.tabPage1.Controls.Add(this.btnEventRefresh);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(740, 288);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Events";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lsvEvent
            // 
            this.lsvEvent.Location = new System.Drawing.Point(6, 6);
            this.lsvEvent.Name = "lsvEvent";
            this.lsvEvent.Size = new System.Drawing.Size(420, 249);
            this.lsvEvent.TabIndex = 2;
            this.lsvEvent.UseCompatibleStateImageBehavior = false;
            // 
            // btnEventRefresh
            // 
            this.btnEventRefresh.Location = new System.Drawing.Point(608, 6);
            this.btnEventRefresh.Name = "btnEventRefresh";
            this.btnEventRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnEventRefresh.TabIndex = 0;
            this.btnEventRefresh.Text = "Refresh";
            this.btnEventRefresh.UseVisualStyleBackColor = true;
            this.btnEventRefresh.Click += new System.EventHandler(this.btnEventRefresh_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtTID);
            this.tabPage2.Controls.Add(this.lsvDoor);
            this.tabPage2.Controls.Add(this.btnClose);
            this.tabPage2.Controls.Add(this.btnHoldOpen);
            this.tabPage2.Controls.Add(this.btnOpen);
            this.tabPage2.Controls.Add(this.btnUnlock);
            this.tabPage2.Controls.Add(this.btnLock);
            this.tabPage2.Controls.Add(this.btnDoorRefresh);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(740, 288);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Doors";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtTID
            // 
            this.txtTID.Location = new System.Drawing.Point(441, 97);
            this.txtTID.Name = "txtTID";
            this.txtTID.Size = new System.Drawing.Size(100, 21);
            this.txtTID.TabIndex = 3;
            // 
            // lsvDoor
            // 
            this.lsvDoor.Location = new System.Drawing.Point(6, 6);
            this.lsvDoor.Name = "lsvDoor";
            this.lsvDoor.Size = new System.Drawing.Size(420, 249);
            this.lsvDoor.TabIndex = 2;
            this.lsvDoor.UseCompatibleStateImageBehavior = false;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(572, 211);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close ";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // btnHoldOpen
            // 
            this.btnHoldOpen.Location = new System.Drawing.Point(572, 182);
            this.btnHoldOpen.Name = "btnHoldOpen";
            this.btnHoldOpen.Size = new System.Drawing.Size(75, 23);
            this.btnHoldOpen.TabIndex = 0;
            this.btnHoldOpen.Text = "HoldOpen";
            this.btnHoldOpen.UseVisualStyleBackColor = true;
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(572, 153);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(75, 23);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // btnUnlock
            // 
            this.btnUnlock.Location = new System.Drawing.Point(572, 124);
            this.btnUnlock.Name = "btnUnlock";
            this.btnUnlock.Size = new System.Drawing.Size(75, 23);
            this.btnUnlock.TabIndex = 0;
            this.btnUnlock.Text = "Unlock";
            this.btnUnlock.UseVisualStyleBackColor = true;
            this.btnUnlock.Click += new System.EventHandler(this.btnUnlock_Click);
            // 
            // btnLock
            // 
            this.btnLock.Location = new System.Drawing.Point(572, 95);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new System.Drawing.Size(75, 23);
            this.btnLock.TabIndex = 0;
            this.btnLock.Text = "Lock";
            this.btnLock.UseVisualStyleBackColor = true;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);
            // 
            // btnDoorRefresh
            // 
            this.btnDoorRefresh.Location = new System.Drawing.Point(659, 6);
            this.btnDoorRefresh.Name = "btnDoorRefresh";
            this.btnDoorRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnDoorRefresh.TabIndex = 0;
            this.btnDoorRefresh.Text = "Refresh";
            this.btnDoorRefresh.UseVisualStyleBackColor = true;
            this.btnDoorRefresh.Click += new System.EventHandler(this.btnDoorRefresh_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lsvUser);
            this.tabPage3.Controls.Add(this.btnUserRefresh);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(740, 288);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Users";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lsvUser
            // 
            this.lsvUser.Location = new System.Drawing.Point(6, 6);
            this.lsvUser.Name = "lsvUser";
            this.lsvUser.Size = new System.Drawing.Size(420, 249);
            this.lsvUser.TabIndex = 1;
            this.lsvUser.UseCompatibleStateImageBehavior = false;
            // 
            // btnUserRefresh
            // 
            this.btnUserRefresh.Location = new System.Drawing.Point(608, 6);
            this.btnUserRefresh.Name = "btnUserRefresh";
            this.btnUserRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnUserRefresh.TabIndex = 0;
            this.btnUserRefresh.Text = "Refresh";
            this.btnUserRefresh.UseVisualStyleBackColor = true;
            this.btnUserRefresh.Click += new System.EventHandler(this.btnUserRefresh_Click);
            // 
            // AccessControlFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 493);
            this.Controls.Add(this.grbAC);
            this.Controls.Add(this.groupBox1);
            this.Name = "AccessControlFm";
            this.Text = "AccessControl Demo";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grbAC.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox grbAC;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ListView lsvEvent;
        private System.Windows.Forms.Button btnEventRefresh;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ListView lsvDoor;
        private System.Windows.Forms.Button btnDoorRefresh;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ListView lsvUser;
        private System.Windows.Forms.Button btnUserRefresh;
        private System.Windows.Forms.TextBox txtTID;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnHoldOpen;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnUnlock;
        private System.Windows.Forms.Button btnLock;
    }
}