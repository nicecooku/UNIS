namespace unis.presentation.view.work
{
    partial class TransWorkResultFm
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
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.rdbWorkResult = new System.Windows.Forms.RadioButton();
            this.rdbSummary = new System.Windows.Forms.RadioButton();
            this.rdbExceptRecord = new System.Windows.Forms.RadioButton();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblSendData = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnSend = new unis.controls.PictureBoxEx();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(108, 40);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(98, 21);
            this.dtpStart.TabIndex = 0;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(227, 40);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(98, 21);
            this.dtpEnd.TabIndex = 0;
            // 
            // rdbWorkResult
            // 
            this.rdbWorkResult.AutoSize = true;
            this.rdbWorkResult.Checked = true;
            this.rdbWorkResult.Location = new System.Drawing.Point(108, 84);
            this.rdbWorkResult.Name = "rdbWorkResult";
            this.rdbWorkResult.Size = new System.Drawing.Size(109, 16);
            this.rdbWorkResult.TabIndex = 1;
            this.rdbWorkResult.TabStop = true;
            this.rdbWorkResult.Text = "#근태 결과 전송";
            this.rdbWorkResult.UseVisualStyleBackColor = true;
            // 
            // rdbSummary
            // 
            this.rdbSummary.AutoSize = true;
            this.rdbSummary.Location = new System.Drawing.Point(108, 106);
            this.rdbSummary.Name = "rdbSummary";
            this.rdbSummary.Size = new System.Drawing.Size(109, 16);
            this.rdbSummary.TabIndex = 1;
            this.rdbSummary.Text = "#근태 집계 전송";
            this.rdbSummary.UseVisualStyleBackColor = true;
            // 
            // rdbExceptRecord
            // 
            this.rdbExceptRecord.AutoSize = true;
            this.rdbExceptRecord.Location = new System.Drawing.Point(108, 128);
            this.rdbExceptRecord.Name = "rdbExceptRecord";
            this.rdbExceptRecord.Size = new System.Drawing.Size(109, 16);
            this.rdbExceptRecord.TabIndex = 1;
            this.rdbExceptRecord.Text = "#제외 기록 전송";
            this.rdbExceptRecord.UseVisualStyleBackColor = true;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(16, 44);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(63, 12);
            this.lblPeriod.TabIndex = 2;
            this.lblPeriod.Text = "#기간 지정";
            // 
            // lblSendData
            // 
            this.lblSendData.AutoSize = true;
            this.lblSendData.Location = new System.Drawing.Point(16, 84);
            this.lblSendData.Name = "lblSendData";
            this.lblSendData.Size = new System.Drawing.Size(63, 12);
            this.lblSendData.TabIndex = 2;
            this.lblSendData.Text = "#전송 자료";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(209, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "~";
            // 
            // progressBar1
            // 
            this.progressBar1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar1.Location = new System.Drawing.Point(3, 155);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(445, 20);
            this.progressBar1.TabIndex = 3;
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
            this.btnClose.Location = new System.Drawing.Point(359, 75);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 34;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.Transparent;
            this.btnSend.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSend.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSend.ButtonEnter = null;
            this.btnSend.ButtonLeave = null;
            this.btnSend.ButtonText = "#전송";
            this.btnSend.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.ButtonTextColor = System.Drawing.Color.White;
            this.btnSend.ButtonTextSize = 9;
            this.btnSend.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSend.Location = new System.Drawing.Point(359, 44);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(80, 25);
            this.btnSend.TabIndex = 33;
            this.btnSend.TabStop = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Location = new System.Drawing.Point(9, 160);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(21, 12);
            this.lblStatus.TabIndex = 35;
            this.lblStatus.Text = "0%";
            // 
            // TransWorkResultFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(451, 178);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblSendData);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.rdbExceptRecord);
            this.Controls.Add(this.rdbSummary);
            this.Controls.Add(this.rdbWorkResult);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.dtpStart);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "TransWorkResultFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TransWorkResultFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TransWorkResultFm_FormClosing);
            this.Load += new System.EventHandler(this.TransWorkResultFm_Load);
            this.Controls.SetChildIndex(this.dtpStart, 0);
            this.Controls.SetChildIndex(this.dtpEnd, 0);
            this.Controls.SetChildIndex(this.rdbWorkResult, 0);
            this.Controls.SetChildIndex(this.rdbSummary, 0);
            this.Controls.SetChildIndex(this.rdbExceptRecord, 0);
            this.Controls.SetChildIndex(this.lblPeriod, 0);
            this.Controls.SetChildIndex(this.lblSendData, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.progressBar1, 0);
            this.Controls.SetChildIndex(this.btnSend, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSend)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.RadioButton rdbWorkResult;
        private System.Windows.Forms.RadioButton rdbSummary;
        private System.Windows.Forms.RadioButton rdbExceptRecord;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblSendData;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ProgressBar progressBar1;
        private controls.PictureBoxEx btnClose;
        private controls.PictureBoxEx btnSend;
        private System.Windows.Forms.Label lblStatus;
    }
}