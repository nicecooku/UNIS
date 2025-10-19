namespace QEManager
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
            this.taskPane1 = new XPExplorerBar.TaskPane();
            this.expando_finger = new XPExplorerBar.Expando();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtUDB_ODBC = new System.Windows.Forms.TextBox();
            this.txtUDB_Pwd = new System.Windows.Forms.TextBox();
            this.txtUDB_Id = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.expando_paxton = new XPExplorerBar.Expando();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtNet2_ID = new System.Windows.Forms.TextBox();
            this.txtNet2_Pwd = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNet2_IPAddre = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtNet2_Port = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).BeginInit();
            this.taskPane1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_finger)).BeginInit();
            this.expando_finger.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_paxton)).BeginInit();
            this.expando_paxton.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUDBIP
            // 
            this.txtUDBIP.Location = new System.Drawing.Point(92, 20);
            this.txtUDBIP.Name = "txtUDBIP";
            this.txtUDBIP.Size = new System.Drawing.Size(150, 21);
            this.txtUDBIP.TabIndex = 3;
            // 
            // txtUDBPort
            // 
            this.txtUDBPort.Location = new System.Drawing.Point(92, 48);
            this.txtUDBPort.Name = "txtUDBPort";
            this.txtUDBPort.Size = new System.Drawing.Size(150, 21);
            this.txtUDBPort.TabIndex = 4;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Location = new System.Drawing.Point(95, 20);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(150, 21);
            this.txtServerIP.TabIndex = 1;
            // 
            // txtServerPort
            // 
            this.txtServerPort.Location = new System.Drawing.Point(95, 48);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(150, 21);
            this.txtServerPort.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Server Port";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Server IP";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "UDB Port";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "UDB IP";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(625, 424);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(100, 25);
            this.btnOk.TabIndex = 12;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(731, 424);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 25);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // taskPane1
            // 
            this.taskPane1.AutoScroll = true;
            this.taskPane1.AutoScrollMargin = new System.Drawing.Size(12, 12);
            this.taskPane1.CustomSettings.GradientEndColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.CustomSettings.GradientStartColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.Expandos.AddRange(new XPExplorerBar.Expando[] {
            this.expando_finger,
            this.expando_paxton});
            this.taskPane1.Location = new System.Drawing.Point(12, 33);
            this.taskPane1.Name = "taskPane1";
            this.taskPane1.Size = new System.Drawing.Size(831, 376);
            this.taskPane1.TabIndex = 0;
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
            this.expando_finger.ExpandedHeight = 160;
            this.expando_finger.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_finger.Items.AddRange(new System.Windows.Forms.Control[] {
            this.groupBox2,
            this.groupBox3});
            this.expando_finger.Location = new System.Drawing.Point(12, 12);
            this.expando_finger.Name = "expando_finger";
            this.expando_finger.Size = new System.Drawing.Size(807, 160);
            this.expando_finger.SpecialGroup = true;
            this.expando_finger.TabIndex = 0;
            this.expando_finger.Text = "UNIS Connect Info";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtUDB_ODBC);
            this.groupBox2.Controls.Add(this.txtUDB_Pwd);
            this.groupBox2.Controls.Add(this.txtUDB_Id);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtUDBIP);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtUDBPort);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(285, 35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(515, 113);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "UDB Server";
            // 
            // txtUDB_ODBC
            // 
            this.txtUDB_ODBC.Location = new System.Drawing.Point(344, 21);
            this.txtUDB_ODBC.Name = "txtUDB_ODBC";
            this.txtUDB_ODBC.Size = new System.Drawing.Size(150, 21);
            this.txtUDB_ODBC.TabIndex = 5;
            this.txtUDB_ODBC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtUDB_Pwd
            // 
            this.txtUDB_Pwd.Location = new System.Drawing.Point(344, 76);
            this.txtUDB_Pwd.Name = "txtUDB_Pwd";
            this.txtUDB_Pwd.PasswordChar = '*';
            this.txtUDB_Pwd.Size = new System.Drawing.Size(150, 21);
            this.txtUDB_Pwd.TabIndex = 7;
            this.txtUDB_Pwd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtUDB_Id
            // 
            this.txtUDB_Id.Location = new System.Drawing.Point(344, 49);
            this.txtUDB_Id.Name = "txtUDB_Id";
            this.txtUDB_Id.Size = new System.Drawing.Size(150, 21);
            this.txtUDB_Id.TabIndex = 6;
            this.txtUDB_Id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(281, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "DB Pwd";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(281, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(34, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "DB ID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(281, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "ODBC";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtServerIP);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txtServerPort);
            this.groupBox3.Location = new System.Drawing.Point(14, 35);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(265, 113);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "UNIS Server";
            // 
            // expando_paxton
            // 
            this.expando_paxton.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_paxton.Animate = true;
            this.expando_paxton.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_paxton.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_paxton.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_paxton.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_paxton.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_paxton.CustomHeaderSettings.TitleGradient = true;
            this.expando_paxton.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_paxton.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_paxton.ExpandedHeight = 180;
            this.expando_paxton.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_paxton.Items.AddRange(new System.Windows.Forms.Control[] {
            this.groupBox1});
            this.expando_paxton.Location = new System.Drawing.Point(12, 184);
            this.expando_paxton.Name = "expando_paxton";
            this.expando_paxton.Size = new System.Drawing.Size(807, 180);
            this.expando_paxton.SpecialGroup = true;
            this.expando_paxton.TabIndex = 0;
            this.expando_paxton.Text = "Paxton Info";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtNet2_ID);
            this.groupBox1.Controls.Add(this.txtNet2_Pwd);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtNet2_IPAddre);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtNet2_Port);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Location = new System.Drawing.Point(14, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 136);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Net2 Connect Info";
            // 
            // txtNet2_ID
            // 
            this.txtNet2_ID.Location = new System.Drawing.Point(95, 75);
            this.txtNet2_ID.Name = "txtNet2_ID";
            this.txtNet2_ID.Size = new System.Drawing.Size(150, 21);
            this.txtNet2_ID.TabIndex = 10;
            // 
            // txtNet2_Pwd
            // 
            this.txtNet2_Pwd.Location = new System.Drawing.Point(95, 103);
            this.txtNet2_Pwd.Name = "txtNet2_Pwd";
            this.txtNet2_Pwd.PasswordChar = '*';
            this.txtNet2_Pwd.Size = new System.Drawing.Size(150, 21);
            this.txtNet2_Pwd.TabIndex = 11;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(16, 52);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(27, 13);
            this.label12.TabIndex = 2;
            this.label12.Text = "Port";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(16, 79);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(18, 13);
            this.label9.TabIndex = 2;
            this.label9.Text = "ID";
            // 
            // txtNet2_IPAddre
            // 
            this.txtNet2_IPAddre.Location = new System.Drawing.Point(95, 20);
            this.txtNet2_IPAddre.Name = "txtNet2_IPAddre";
            this.txtNet2_IPAddre.Size = new System.Drawing.Size(150, 21);
            this.txtNet2_IPAddre.TabIndex = 8;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 107);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 2;
            this.label10.Text = "Password";
            // 
            // txtNet2_Port
            // 
            this.txtNet2_Port.Location = new System.Drawing.Point(95, 48);
            this.txtNet2_Port.Name = "txtNet2_Port";
            this.txtNet2_Port.Size = new System.Drawing.Size(150, 21);
            this.txtNet2_Port.TabIndex = 9;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(16, 24);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(59, 13);
            this.label11.TabIndex = 2;
            this.label11.Text = "IP Address";
            // 
            // EnvironmentFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 462);
            this.Controls.Add(this.taskPane1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "EnvironmentFm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Environments";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.EnvironmentFm_Load);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.taskPane1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).EndInit();
            this.taskPane1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expando_finger)).EndInit();
            this.expando_finger.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_paxton)).EndInit();
            this.expando_paxton.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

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
        private XPExplorerBar.TaskPane taskPane1;
        private XPExplorerBar.Expando expando_finger;
        private XPExplorerBar.Expando expando_paxton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtNet2_ID;
        private System.Windows.Forms.TextBox txtNet2_Pwd;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtNet2_IPAddre;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtNet2_Port;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtUDB_ODBC;
        private System.Windows.Forms.TextBox txtUDB_Pwd;
        private System.Windows.Forms.TextBox txtUDB_Id;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}