namespace BEManager
{
    partial class StatusFm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatusFm));
            this.btnPing = new System.Windows.Forms.Button();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtUDBServer = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblUDB = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.picDB = new System.Windows.Forms.PictureBox();
            this.picServer = new System.Windows.Forms.PictureBox();
            this.lblVersion = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picServer)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPing
            // 
            this.btnPing.Location = new System.Drawing.Point(182, 20);
            this.btnPing.Name = "btnPing";
            this.btnPing.Size = new System.Drawing.Size(75, 23);
            this.btnPing.TabIndex = 2;
            this.btnPing.Text = "Ping Test";
            this.btnPing.UseVisualStyleBackColor = true;
            this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(94, 57);
            this.txtServer.Name = "txtServer";
            this.txtServer.ReadOnly = true;
            this.txtServer.Size = new System.Drawing.Size(171, 21);
            this.txtServer.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "UNIS_Server";
            // 
            // txtUDBServer
            // 
            this.txtUDBServer.Location = new System.Drawing.Point(94, 84);
            this.txtUDBServer.Name = "txtUDBServer";
            this.txtUDBServer.ReadOnly = true;
            this.txtUDBServer.Size = new System.Drawing.Size(171, 21);
            this.txtUDBServer.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "UDB Server";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtServer);
            this.groupBox1.Controls.Add(this.btnPing);
            this.groupBox1.Controls.Add(this.txtUDBServer);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(31, 116);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(284, 119);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ping Test";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "ICMP Echo Reply Time";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblUDB
            // 
            this.lblUDB.AutoSize = true;
            this.lblUDB.ForeColor = System.Drawing.Color.Black;
            this.lblUDB.Location = new System.Drawing.Point(49, 73);
            this.lblUDB.Name = "lblUDB";
            this.lblUDB.Size = new System.Drawing.Size(98, 12);
            this.lblUDB.TabIndex = 6;
            this.lblUDB.Text = "Database Server";
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.ForeColor = System.Drawing.Color.Black;
            this.lblServer.Location = new System.Drawing.Point(49, 51);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(124, 12);
            this.lblServer.TabIndex = 5;
            this.lblServer.Text = "Authentication Server";
            // 
            // picDB
            // 
            this.picDB.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
            this.picDB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picDB.Location = new System.Drawing.Point(35, 73);
            this.picDB.Name = "picDB";
            this.picDB.Size = new System.Drawing.Size(12, 12);
            this.picDB.TabIndex = 7;
            this.picDB.TabStop = false;
            // 
            // picServer
            // 
            this.picServer.BackgroundImage = global::BEManager.Properties.Resources.icon_red_light;
            this.picServer.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picServer.Location = new System.Drawing.Point(35, 51);
            this.picServer.Name = "picServer";
            this.picServer.Size = new System.Drawing.Size(12, 12);
            this.picServer.TabIndex = 8;
            this.picServer.TabStop = false;
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(214, 243);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(101, 12);
            this.lblVersion.TabIndex = 9;
            this.lblVersion.Text = "Standard v1.0.0.1";
            // 
            // StatusFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 265);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.picDB);
            this.Controls.Add(this.picServer);
            this.Controls.Add(this.lblUDB);
            this.Controls.Add(this.lblServer);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "StatusFm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Server Status";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.StatusFm_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.lblServer, 0);
            this.Controls.SetChildIndex(this.lblUDB, 0);
            this.Controls.SetChildIndex(this.picServer, 0);
            this.Controls.SetChildIndex(this.picDB, 0);
            this.Controls.SetChildIndex(this.lblVersion, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picServer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUDBServer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox picDB;
        private System.Windows.Forms.PictureBox picServer;
        private System.Windows.Forms.Label lblUDB;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblVersion;
    }
}