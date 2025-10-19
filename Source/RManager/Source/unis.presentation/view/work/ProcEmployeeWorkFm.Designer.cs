namespace unis.presentation.view.work
{
    partial class ProcEmployeeWorkFm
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
            this.grbSetPeriod = new System.Windows.Forms.GroupBox();
            this.chkIgnoreModifiedRecord = new unis.controls.CheckBoxEx();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_empNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_workCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnProcess = new unis.controls.PictureBoxEx();
            this.grbSetPeriod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).BeginInit();
            this.SuspendLayout();
            // 
            // grbSetPeriod
            // 
            this.grbSetPeriod.Controls.Add(this.chkIgnoreModifiedRecord);
            this.grbSetPeriod.Controls.Add(this.dtpEnd);
            this.grbSetPeriod.Controls.Add(this.dtpStart);
            this.grbSetPeriod.Controls.Add(this.lblFromTo);
            this.grbSetPeriod.Location = new System.Drawing.Point(40, 127);
            this.grbSetPeriod.Name = "grbSetPeriod";
            this.grbSetPeriod.Size = new System.Drawing.Size(322, 85);
            this.grbSetPeriod.TabIndex = 9;
            this.grbSetPeriod.TabStop = false;
            this.grbSetPeriod.Text = "#작업 기간 설정";
            // 
            // chkIgnoreModifiedRecord
            // 
            this.chkIgnoreModifiedRecord.AutoSize = true;
            this.chkIgnoreModifiedRecord.BackColor = System.Drawing.Color.Transparent;
            this.chkIgnoreModifiedRecord.Checked = false;
            this.chkIgnoreModifiedRecord.CheckedImg = null;
            this.chkIgnoreModifiedRecord.CheckText = "#수정 기록 무시함";
            this.chkIgnoreModifiedRecord.Location = new System.Drawing.Point(17, 56);
            this.chkIgnoreModifiedRecord.Name = "chkIgnoreModifiedRecord";
            this.chkIgnoreModifiedRecord.NotCheckedImg = null;
            this.chkIgnoreModifiedRecord.Size = new System.Drawing.Size(125, 18);
            this.chkIgnoreModifiedRecord.TabIndex = 11;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(137, 29);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(90, 21);
            this.dtpEnd.TabIndex = 0;
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(17, 29);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(90, 21);
            this.dtpStart.TabIndex = 0;
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(113, 35);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 10;
            this.lblFromTo.Text = "~";
            // 
            // lsvData
            // 
            this.lsvData.CheckBoxes = true;
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_empNumber,
            this.col_workCode,
            this.col_result});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvData.Location = new System.Drawing.Point(40, 218);
            this.lsvData.Message = null;
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(504, 460);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 10;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Text = "#check";
            this.col_check.Width = 30;
            // 
            // col_id
            // 
            this.col_id.Text = "# id";
            this.col_id.Width = 81;
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 90;
            // 
            // col_empNumber
            // 
            this.col_empNumber.Text = "#employee number";
            this.col_empNumber.Width = 100;
            // 
            // col_workCode
            // 
            this.col_workCode.Text = "#work code";
            this.col_workCode.Width = 100;
            // 
            // col_result
            // 
            this.col_result.Text = "# result";
            this.col_result.Width = 93;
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
            this.btnClose.Location = new System.Drawing.Point(462, 139);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 32;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.Transparent;
            this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnProcess.ButtonEnter = null;
            this.btnProcess.ButtonLeave = null;
            this.btnProcess.ButtonText = "#처리";
            this.btnProcess.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnProcess.ButtonTextColor = System.Drawing.Color.White;
            this.btnProcess.ButtonTextSize = 9;
            this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.Location = new System.Drawing.Point(375, 139);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(80, 25);
            this.btnProcess.TabIndex = 31;
            this.btnProcess.TabStop = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // ProcEmployeeWorkFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "등록된 설정 값을 기준으로 근태를 계산, 적용합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(503, 65);
            this.ClientSize = new System.Drawing.Size(583, 701);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.grbSetPeriod);
            this.Controls.Add(this.lsvData);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ProcEmployeeWorkFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ProcEmployeeWorkFm";
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.grbSetPeriod, 0);
            this.Controls.SetChildIndex(this.btnProcess, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.grbSetPeriod.ResumeLayout(false);
            this.grbSetPeriod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbSetPeriod;
        private unis.controls.CheckBoxEx chkIgnoreModifiedRecord;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblFromTo;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_empNumber;
        private System.Windows.Forms.ColumnHeader col_workCode;
        private System.Windows.Forms.ColumnHeader col_result;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnProcess;
    }
}