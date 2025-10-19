namespace unis.presentation.view.meal
{
    partial class ProcEmployeeMealFm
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
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnProcess = new unis.controls.PictureBoxEx();
            this.grbSetPeriod = new System.Windows.Forms.GroupBox();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_empNumber = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_mealCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).BeginInit();
            this.grbSetPeriod.SuspendLayout();
            this.SuspendLayout();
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
            this.btnClose.Location = new System.Drawing.Point(500, 142);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 36;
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
            this.btnProcess.Location = new System.Drawing.Point(413, 142);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(80, 25);
            this.btnProcess.TabIndex = 35;
            this.btnProcess.TabStop = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // grbSetPeriod
            // 
            this.grbSetPeriod.Controls.Add(this.dtpEnd);
            this.grbSetPeriod.Controls.Add(this.dtpStart);
            this.grbSetPeriod.Controls.Add(this.lblFromTo);
            this.grbSetPeriod.Location = new System.Drawing.Point(40, 127);
            this.grbSetPeriod.Name = "grbSetPeriod";
            this.grbSetPeriod.Size = new System.Drawing.Size(359, 49);
            this.grbSetPeriod.TabIndex = 33;
            this.grbSetPeriod.TabStop = false;
            this.grbSetPeriod.Text = "#작업 기간 설정";
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(184, 19);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(90, 21);
            this.dtpEnd.TabIndex = 0;
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(64, 19);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(90, 21);
            this.dtpStart.TabIndex = 0;
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(160, 25);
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
            this.col_mealCode,
            this.col_result,
            this.col_remark});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvData.Location = new System.Drawing.Point(40, 182);
            this.lsvData.Message = null;
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(548, 496);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 34;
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
            // col_mealCode
            // 
            this.col_mealCode.Text = "#work code";
            this.col_mealCode.Width = 100;
            // 
            // col_result
            // 
            this.col_result.Text = "# result";
            this.col_result.Width = 93;
            // 
            // col_remark
            // 
            this.col_remark.Width = 0;
            // 
            // ProcEmployeeMealFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BasicStyleTopSize = new System.Drawing.Size(548, 65);
            this.ClientSize = new System.Drawing.Size(628, 701);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.grbSetPeriod);
            this.Controls.Add(this.lsvData);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ProcEmployeeMealFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ProcEmployeeMealFm";
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.grbSetPeriod, 0);
            this.Controls.SetChildIndex(this.btnProcess, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).EndInit();
            this.grbSetPeriod.ResumeLayout(false);
            this.grbSetPeriod.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private controls.PictureBoxEx btnClose;
        private controls.PictureBoxEx btnProcess;
        private System.Windows.Forms.GroupBox grbSetPeriod;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblFromTo;
        private controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_empNumber;
        private System.Windows.Forms.ColumnHeader col_mealCode;
        private System.Windows.Forms.ColumnHeader col_result;
        private System.Windows.Forms.ColumnHeader col_remark;
    }
}