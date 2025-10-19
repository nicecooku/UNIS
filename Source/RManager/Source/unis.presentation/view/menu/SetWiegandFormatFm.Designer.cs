namespace unis.presentation.view.menu
{
    partial class SetWiegandFormatFm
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
            this.grbOut = new System.Windows.Forms.GroupBox();
            this.btnOutFromTerminal = new unis.controls.ColorButton();
            this.btnOutToTerminal = new unis.controls.ColorButton();
            this.grbIn = new System.Windows.Forms.GroupBox();
            this.btnInToTerminal = new unis.controls.ColorButton();
            this.btnInFromTerminal = new unis.controls.ColorButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbbTerminal = new System.Windows.Forms.ComboBox();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.btnWiegandFormat = new unis.controls.ColorButton();
            this.grbOut.SuspendLayout();
            this.grbIn.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbOut
            // 
            this.grbOut.Controls.Add(this.btnOutFromTerminal);
            this.grbOut.Controls.Add(this.btnOutToTerminal);
            this.grbOut.Location = new System.Drawing.Point(40, 239);
            this.grbOut.Name = "grbOut";
            this.grbOut.Size = new System.Drawing.Size(200, 100);
            this.grbOut.TabIndex = 9;
            this.grbOut.TabStop = false;
            this.grbOut.Text = "Set Wiegand Out Format";
            // 
            // btnOutFromTerminal
            // 
            this.btnOutFromTerminal.AccessibleDescription = "";
            this.btnOutFromTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOutFromTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOutFromTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnOutFromTerminal.ButtonText = "Read from Terminal";
            this.btnOutFromTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnOutFromTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnOutFromTerminal.Location = new System.Drawing.Point(9, 28);
            this.btnOutFromTerminal.Name = "btnOutFromTerminal";
            this.btnOutFromTerminal.Size = new System.Drawing.Size(180, 25);
            this.btnOutFromTerminal.TabIndex = 63;
            this.btnOutFromTerminal.Click += new System.EventHandler(this.btnOutFromTerminal_Click);
            // 
            // btnOutToTerminal
            // 
            this.btnOutToTerminal.AccessibleDescription = "";
            this.btnOutToTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOutToTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOutToTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnOutToTerminal.ButtonText = "Send to Terminal";
            this.btnOutToTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnOutToTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnOutToTerminal.Location = new System.Drawing.Point(9, 59);
            this.btnOutToTerminal.Name = "btnOutToTerminal";
            this.btnOutToTerminal.Size = new System.Drawing.Size(180, 25);
            this.btnOutToTerminal.TabIndex = 64;
            this.btnOutToTerminal.Click += new System.EventHandler(this.btnOutToTerminal_Click);
            // 
            // grbIn
            // 
            this.grbIn.Controls.Add(this.btnInToTerminal);
            this.grbIn.Controls.Add(this.btnInFromTerminal);
            this.grbIn.Location = new System.Drawing.Point(246, 239);
            this.grbIn.Name = "grbIn";
            this.grbIn.Size = new System.Drawing.Size(200, 100);
            this.grbIn.TabIndex = 10;
            this.grbIn.TabStop = false;
            this.grbIn.Text = "Set Wiegand In Format";
            // 
            // btnInToTerminal
            // 
            this.btnInToTerminal.AccessibleDescription = "";
            this.btnInToTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInToTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInToTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnInToTerminal.ButtonText = "Send to Terminal";
            this.btnInToTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnInToTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnInToTerminal.Location = new System.Drawing.Point(10, 59);
            this.btnInToTerminal.Name = "btnInToTerminal";
            this.btnInToTerminal.Size = new System.Drawing.Size(180, 25);
            this.btnInToTerminal.TabIndex = 64;
            this.btnInToTerminal.Click += new System.EventHandler(this.btnInToTerminal_Click);
            // 
            // btnInFromTerminal
            // 
            this.btnInFromTerminal.AccessibleDescription = "";
            this.btnInFromTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInFromTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnInFromTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnInFromTerminal.ButtonText = "Read from Terminal";
            this.btnInFromTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnInFromTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnInFromTerminal.Location = new System.Drawing.Point(10, 28);
            this.btnInFromTerminal.Name = "btnInFromTerminal";
            this.btnInFromTerminal.Size = new System.Drawing.Size(180, 25);
            this.btnInFromTerminal.TabIndex = 63;
            this.btnInFromTerminal.Click += new System.EventHandler(this.btnInFromTerminal_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(31, 346);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(427, 15);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(128, 194);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(250, 20);
            this.cbbTerminal.Sorted = true;
            this.cbbTerminal.TabIndex = 12;
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(55, 197);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(55, 12);
            this.lblTerminal.TabIndex = 13;
            this.lblTerminal.Text = "Terminal";
            // 
            // timer_event
            // 
            this.timer_event.Interval = 10000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // btnWiegandFormat
            // 
            this.btnWiegandFormat.AccessibleDescription = "";
            this.btnWiegandFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnWiegandFormat.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnWiegandFormat.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnWiegandFormat.ButtonText = "Wiegand Formant Setting";
            this.btnWiegandFormat.ButtonTextColor = System.Drawing.Color.White;
            this.btnWiegandFormat.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnWiegandFormat.Location = new System.Drawing.Point(66, 134);
            this.btnWiegandFormat.Name = "btnWiegandFormat";
            this.btnWiegandFormat.Size = new System.Drawing.Size(350, 40);
            this.btnWiegandFormat.TabIndex = 62;
            this.btnWiegandFormat.Click += new System.EventHandler(this.btnWiegandFormat_Click);
            // 
            // SetWiegandFormatFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "Set wiegend in & out format and import and export from the terminal";
            this.BasicStyleTopSize = new System.Drawing.Size(410, 65);
            this.ClientSize = new System.Drawing.Size(490, 377);
            this.Controls.Add(this.btnWiegandFormat);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.cbbTerminal);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grbIn);
            this.Controls.Add(this.grbOut);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetWiegandFormatFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Set Wiegand";
            this.Controls.SetChildIndex(this.grbOut, 0);
            this.Controls.SetChildIndex(this.grbIn, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.lblTerminal, 0);
            this.Controls.SetChildIndex(this.btnWiegandFormat, 0);
            this.grbOut.ResumeLayout(false);
            this.grbIn.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grbOut;
        private System.Windows.Forms.GroupBox grbIn;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbbTerminal;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.Timer timer_event;
        private unis.controls.ColorButton btnWiegandFormat;
        private unis.controls.ColorButton btnOutFromTerminal;
        private unis.controls.ColorButton btnOutToTerminal;
        private unis.controls.ColorButton btnInToTerminal;
        private unis.controls.ColorButton btnInFromTerminal;

    }
}