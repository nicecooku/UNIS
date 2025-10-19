namespace unis.presentation.view.employee
{
    partial class InfoUserVoipFm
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
            this.chkUsed = new unis.controls.CheckBoxEx();
            this.grbPermission = new System.Windows.Forms.GroupBox();
            this.chkAutoAnswer = new unis.controls.CheckBoxEx();
            this.chkDoorOpen = new unis.controls.CheckBoxEx();
            this.grbSipAddr1 = new System.Windows.Forms.GroupBox();
            this.lblRingCount1 = new System.Windows.Forms.Label();
            this.nudRingCount1 = new System.Windows.Forms.NumericUpDown();
            this.cbbSIpAddr1 = new System.Windows.Forms.ComboBox();
            this.txtLoginID1 = new System.Windows.Forms.TextBox();
            this.grbSIpAddr2 = new System.Windows.Forms.GroupBox();
            this.lblRingCount2 = new System.Windows.Forms.Label();
            this.nudRingCount2 = new System.Windows.Forms.NumericUpDown();
            this.cbbSIpAddr2 = new System.Windows.Forms.ComboBox();
            this.txtLoginId2 = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.grbPermission.SuspendLayout();
            this.grbSipAddr1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRingCount1)).BeginInit();
            this.grbSIpAddr2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRingCount2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // chkUsed
            // 
            this.chkUsed.AutoSize = true;
            this.chkUsed.BackColor = System.Drawing.Color.Transparent;
            this.chkUsed.Checked = false;
            this.chkUsed.CheckedImg = null;
            this.chkUsed.CheckText = "#Use";
            this.chkUsed.Location = new System.Drawing.Point(58, 126);
            this.chkUsed.Name = "chkUsed";
            this.chkUsed.NotCheckedImg = null;
            this.chkUsed.Size = new System.Drawing.Size(55, 18);
            this.chkUsed.TabIndex = 8;
            this.chkUsed.CheckedChanged += new System.EventHandler(this.chkUsed_CheckedChanged);
            // 
            // grbPermission
            // 
            this.grbPermission.Controls.Add(this.chkAutoAnswer);
            this.grbPermission.Controls.Add(this.chkDoorOpen);
            this.grbPermission.Location = new System.Drawing.Point(41, 159);
            this.grbPermission.Name = "grbPermission";
            this.grbPermission.Size = new System.Drawing.Size(185, 81);
            this.grbPermission.TabIndex = 9;
            this.grbPermission.TabStop = false;
            this.grbPermission.Text = "#Permission";
            // 
            // chkAutoAnswer
            // 
            this.chkAutoAnswer.AutoSize = true;
            this.chkAutoAnswer.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoAnswer.Checked = false;
            this.chkAutoAnswer.CheckedImg = null;
            this.chkAutoAnswer.CheckText = "#Auto Answer";
            this.chkAutoAnswer.Location = new System.Drawing.Point(17, 51);
            this.chkAutoAnswer.Name = "chkAutoAnswer";
            this.chkAutoAnswer.NotCheckedImg = null;
            this.chkAutoAnswer.Size = new System.Drawing.Size(105, 18);
            this.chkAutoAnswer.TabIndex = 8;
            // 
            // chkDoorOpen
            // 
            this.chkDoorOpen.AutoSize = true;
            this.chkDoorOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkDoorOpen.Checked = false;
            this.chkDoorOpen.CheckedImg = null;
            this.chkDoorOpen.CheckText = "#Door Open";
            this.chkDoorOpen.Location = new System.Drawing.Point(17, 29);
            this.chkDoorOpen.Name = "chkDoorOpen";
            this.chkDoorOpen.NotCheckedImg = null;
            this.chkDoorOpen.Size = new System.Drawing.Size(93, 18);
            this.chkDoorOpen.TabIndex = 8;
            // 
            // grbSipAddr1
            // 
            this.grbSipAddr1.Controls.Add(this.lblRingCount1);
            this.grbSipAddr1.Controls.Add(this.nudRingCount1);
            this.grbSipAddr1.Controls.Add(this.cbbSIpAddr1);
            this.grbSipAddr1.Controls.Add(this.txtLoginID1);
            this.grbSipAddr1.Location = new System.Drawing.Point(232, 159);
            this.grbSipAddr1.Name = "grbSipAddr1";
            this.grbSipAddr1.Size = new System.Drawing.Size(184, 81);
            this.grbSipAddr1.TabIndex = 10;
            this.grbSipAddr1.TabStop = false;
            this.grbSipAddr1.Text = "#SIP Address1";
            // 
            // lblRingCount1
            // 
            this.lblRingCount1.AutoSize = true;
            this.lblRingCount1.Location = new System.Drawing.Point(24, 57);
            this.lblRingCount1.Name = "lblRingCount1";
            this.lblRingCount1.Size = new System.Drawing.Size(73, 12);
            this.lblRingCount1.TabIndex = 3;
            this.lblRingCount1.Text = "#Ring Count";
            // 
            // nudRingCount1
            // 
            this.nudRingCount1.Location = new System.Drawing.Point(17, 72);
            this.nudRingCount1.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudRingCount1.Name = "nudRingCount1";
            this.nudRingCount1.Size = new System.Drawing.Size(120, 21);
            this.nudRingCount1.TabIndex = 2;
            this.nudRingCount1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbbSIpAddr1
            // 
            this.cbbSIpAddr1.FormattingEnabled = true;
            this.cbbSIpAddr1.Location = new System.Drawing.Point(6, 61);
            this.cbbSIpAddr1.Name = "cbbSIpAddr1";
            this.cbbSIpAddr1.Size = new System.Drawing.Size(151, 20);
            this.cbbSIpAddr1.TabIndex = 1;
            // 
            // txtLoginID1
            // 
            this.txtLoginID1.Location = new System.Drawing.Point(18, 35);
            this.txtLoginID1.Name = "txtLoginID1";
            this.txtLoginID1.Size = new System.Drawing.Size(156, 21);
            this.txtLoginID1.TabIndex = 0;
            this.txtLoginID1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grbSIpAddr2
            // 
            this.grbSIpAddr2.Controls.Add(this.lblRingCount2);
            this.grbSIpAddr2.Controls.Add(this.nudRingCount2);
            this.grbSIpAddr2.Controls.Add(this.cbbSIpAddr2);
            this.grbSIpAddr2.Controls.Add(this.txtLoginId2);
            this.grbSIpAddr2.Location = new System.Drawing.Point(42, 168);
            this.grbSIpAddr2.Name = "grbSIpAddr2";
            this.grbSIpAddr2.Size = new System.Drawing.Size(382, 95);
            this.grbSIpAddr2.TabIndex = 10;
            this.grbSIpAddr2.TabStop = false;
            this.grbSIpAddr2.Text = "#SIP Address2";
            // 
            // lblRingCount2
            // 
            this.lblRingCount2.AutoSize = true;
            this.lblRingCount2.Location = new System.Drawing.Point(24, 57);
            this.lblRingCount2.Name = "lblRingCount2";
            this.lblRingCount2.Size = new System.Drawing.Size(73, 12);
            this.lblRingCount2.TabIndex = 3;
            this.lblRingCount2.Text = "#Ring Count";
            // 
            // nudRingCount2
            // 
            this.nudRingCount2.Location = new System.Drawing.Point(124, 55);
            this.nudRingCount2.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudRingCount2.Name = "nudRingCount2";
            this.nudRingCount2.Size = new System.Drawing.Size(120, 21);
            this.nudRingCount2.TabIndex = 2;
            this.nudRingCount2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbbSIpAddr2
            // 
            this.cbbSIpAddr2.FormattingEnabled = true;
            this.cbbSIpAddr2.Location = new System.Drawing.Point(124, 29);
            this.cbbSIpAddr2.Name = "cbbSIpAddr2";
            this.cbbSIpAddr2.Size = new System.Drawing.Size(239, 20);
            this.cbbSIpAddr2.TabIndex = 1;
            // 
            // txtLoginId2
            // 
            this.txtLoginId2.Location = new System.Drawing.Point(17, 29);
            this.txtLoginId2.Name = "txtLoginId2";
            this.txtLoginId2.Size = new System.Drawing.Size(100, 21);
            this.txtLoginId2.TabIndex = 0;
            this.txtLoginId2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(45, 347);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 12);
            this.lblMessage.TabIndex = 12;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#취소 ";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(315, 256);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 27);
            this.btnCancel.TabIndex = 22;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용 ";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(209, 256);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 27);
            this.btnApply.TabIndex = 21;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // InfoUserVoipFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(376, 65);
            this.ClientSize = new System.Drawing.Size(456, 310);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.chkUsed);
            this.Controls.Add(this.grbPermission);
            this.Controls.Add(this.grbSipAddr1);
            this.Controls.Add(this.grbSIpAddr2);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoUserVoipFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoUserVoipFm";
            this.Load += new System.EventHandler(this.InfoUserVoipFm_Load);
            this.Controls.SetChildIndex(this.grbSIpAddr2, 0);
            this.Controls.SetChildIndex(this.grbSipAddr1, 0);
            this.Controls.SetChildIndex(this.grbPermission, 0);
            this.Controls.SetChildIndex(this.chkUsed, 0);
            this.Controls.SetChildIndex(this.lblMessage, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.grbPermission.ResumeLayout(false);
            this.grbPermission.PerformLayout();
            this.grbSipAddr1.ResumeLayout(false);
            this.grbSipAddr1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRingCount1)).EndInit();
            this.grbSIpAddr2.ResumeLayout(false);
            this.grbSIpAddr2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudRingCount2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.CheckBoxEx chkUsed;
        private System.Windows.Forms.GroupBox grbPermission;
        private unis.controls.CheckBoxEx chkAutoAnswer;
        private unis.controls.CheckBoxEx chkDoorOpen;
        private System.Windows.Forms.GroupBox grbSipAddr1;
        private System.Windows.Forms.Label lblRingCount1;
        private System.Windows.Forms.NumericUpDown nudRingCount1;
        private System.Windows.Forms.ComboBox cbbSIpAddr1;
        private System.Windows.Forms.TextBox txtLoginID1;
        private System.Windows.Forms.GroupBox grbSIpAddr2;
        private System.Windows.Forms.Label lblRingCount2;
        private System.Windows.Forms.NumericUpDown nudRingCount2;
        private System.Windows.Forms.ComboBox cbbSIpAddr2;
        private System.Windows.Forms.TextBox txtLoginId2;
        private System.Windows.Forms.Label lblMessage;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnApply;
    }
}