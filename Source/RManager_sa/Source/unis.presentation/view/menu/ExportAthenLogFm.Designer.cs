namespace unis.presentation.view.menu
{
    partial class ExportAthenLogFm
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
            this.lblPeriod = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.cbbResult = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.prbProcess = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCreate = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnCreate)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(81, 39);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(170, 21);
            this.dtpStart.TabIndex = 1;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(26, 43);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(29, 12);
            this.lblPeriod.TabIndex = 2;
            this.lblPeriod.Text = "기간";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(282, 39);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(170, 21);
            this.dtpEnd.TabIndex = 1;
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(257, 43);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 2;
            this.lblFromTo.Text = "~";
            // 
            // cbbResult
            // 
            this.cbbResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbResult.FormattingEnabled = true;
            this.cbbResult.Location = new System.Drawing.Point(81, 63);
            this.cbbResult.Name = "cbbResult";
            this.cbbResult.Size = new System.Drawing.Size(121, 20);
            this.cbbResult.TabIndex = 4;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(26, 67);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(29, 12);
            this.lblResult.TabIndex = 2;
            this.lblResult.Text = "결과";
            // 
            // prbProcess
            // 
            this.prbProcess.Location = new System.Drawing.Point(3, 119);
            this.prbProcess.Name = "prbProcess";
            this.prbProcess.Size = new System.Drawing.Size(567, 20);
            this.prbProcess.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(26, 89);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(25, 12);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "     ";
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.Transparent;
            this.btnCreate.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnCreate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCreate.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnCreate.ButtonEnter = null;
            this.btnCreate.ButtonLeave = null;
            this.btnCreate.ButtonText = "#프로세스";
            this.btnCreate.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCreate.ButtonTextColor = System.Drawing.Color.White;
            this.btnCreate.ButtonTextSize = 9;
            this.btnCreate.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnCreate.Location = new System.Drawing.Point(461, 37);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 24);
            this.btnCreate.TabIndex = 20;
            this.btnCreate.TabStop = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // ExportAthenLogFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(573, 142);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cbbResult);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.prbProcess);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ExportAthenLogFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ExportAthenLogFm";
            this.Controls.SetChildIndex(this.prbProcess, 0);
            this.Controls.SetChildIndex(this.dtpStart, 0);
            this.Controls.SetChildIndex(this.dtpEnd, 0);
            this.Controls.SetChildIndex(this.lblPeriod, 0);
            this.Controls.SetChildIndex(this.lblResult, 0);
            this.Controls.SetChildIndex(this.lblFromTo, 0);
            this.Controls.SetChildIndex(this.cbbResult, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.btnCreate, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnCreate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.ComboBox cbbResult;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.ProgressBar prbProcess;
        private System.Windows.Forms.Label lblStatus;
        private unis.controls.PictureBoxEx btnCreate;
    }
}