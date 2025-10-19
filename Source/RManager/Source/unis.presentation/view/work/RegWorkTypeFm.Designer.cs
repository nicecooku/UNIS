
namespace unis.presentation.view.work
{
    partial class RegWorkTypeFm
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
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbInputInfo = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.grbSetHoliday = new System.Windows.Forms.GroupBox();
            this.lblHolidayShift = new System.Windows.Forms.Label();
            this.lblHolidayCode = new System.Windows.Forms.Label();
            this.cbbHolidayShift = new System.Windows.Forms.ComboBox();
            this.cbbHolidayCode = new System.Windows.Forms.ComboBox();
            this.grbSetSchedule = new System.Windows.Forms.GroupBox();
            this.lblSpinCount = new System.Windows.Forms.Label();
            this.lblBasicDay = new System.Windows.Forms.Label();
            this.cbbSpinCount = new System.Windows.Forms.ComboBox();
            this.dtpBasicDay = new System.Windows.Forms.DateTimePicker();
            this.lsvSchedule = new unis.controls.ListViewEx();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_yoil = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_specify = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_input = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbDetailWorkTime = new System.Windows.Forms.GroupBox();
            this.btnDetailWorkTime6 = new System.Windows.Forms.Button();
            this.btnDetailWorkTime5 = new System.Windows.Forms.Button();
            this.btnDetailWorkTime4 = new System.Windows.Forms.Button();
            this.btnDetailWorkTime3 = new System.Windows.Forms.Button();
            this.btnDetailWorkTime2 = new System.Windows.Forms.Button();
            this.btnDetailWorkTime1 = new System.Windows.Forms.Button();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnRegist = new unis.controls.ColorButton();
            this.grbInputInfo.SuspendLayout();
            this.grbSetHoliday.SuspendLayout();
            this.grbSetSchedule.SuspendLayout();
            this.grbDetailWorkTime.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.Location = new System.Drawing.Point(40, 125);
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(204, 218);
            this.lsvData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvData.TabIndex = 8;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Width = 65;
            // 
            // col_name
            // 
            this.col_name.Width = 107;
            // 
            // grbInputInfo
            // 
            this.grbInputInfo.Controls.Add(this.lblName);
            this.grbInputInfo.Controls.Add(this.lblCode);
            this.grbInputInfo.Controls.Add(this.txtName);
            this.grbInputInfo.Controls.Add(this.txtCode);
            this.grbInputInfo.Location = new System.Drawing.Point(250, 125);
            this.grbInputInfo.Name = "grbInputInfo";
            this.grbInputInfo.Size = new System.Drawing.Size(363, 54);
            this.grbInputInfo.TabIndex = 9;
            this.grbInputInfo.TabStop = false;
            this.grbInputInfo.Text = "#입력 정보";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(193, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "#이름";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(6, 23);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "#코드";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(257, 20);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 21);
            this.txtName.TabIndex = 1;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(73, 20);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 21);
            this.txtCode.TabIndex = 0;
            // 
            // grbSetHoliday
            // 
            this.grbSetHoliday.Controls.Add(this.lblHolidayShift);
            this.grbSetHoliday.Controls.Add(this.lblHolidayCode);
            this.grbSetHoliday.Controls.Add(this.cbbHolidayShift);
            this.grbSetHoliday.Controls.Add(this.cbbHolidayCode);
            this.grbSetHoliday.Location = new System.Drawing.Point(250, 185);
            this.grbSetHoliday.Name = "grbSetHoliday";
            this.grbSetHoliday.Size = new System.Drawing.Size(363, 77);
            this.grbSetHoliday.TabIndex = 10;
            this.grbSetHoliday.TabStop = false;
            this.grbSetHoliday.Text = "#적용 공휴일";
            // 
            // lblHolidayShift
            // 
            this.lblHolidayShift.AutoSize = true;
            this.lblHolidayShift.Location = new System.Drawing.Point(8, 49);
            this.lblHolidayShift.Name = "lblHolidayShift";
            this.lblHolidayShift.Size = new System.Drawing.Size(103, 12);
            this.lblHolidayShift.TabIndex = 1;
            this.lblHolidayShift.Text = "#공휴일 적용 근무";
            // 
            // lblHolidayCode
            // 
            this.lblHolidayCode.AutoSize = true;
            this.lblHolidayCode.Location = new System.Drawing.Point(8, 27);
            this.lblHolidayCode.Name = "lblHolidayCode";
            this.lblHolidayCode.Size = new System.Drawing.Size(103, 12);
            this.lblHolidayCode.TabIndex = 1;
            this.lblHolidayCode.Text = "#적용 공휴일 코드";
            // 
            // cbbHolidayShift
            // 
            this.cbbHolidayShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbHolidayShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbHolidayShift.FormattingEnabled = true;
            this.cbbHolidayShift.Location = new System.Drawing.Point(140, 46);
            this.cbbHolidayShift.Name = "cbbHolidayShift";
            this.cbbHolidayShift.Size = new System.Drawing.Size(217, 20);
            this.cbbHolidayShift.TabIndex = 3;
            // 
            // cbbHolidayCode
            // 
            this.cbbHolidayCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbHolidayCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbHolidayCode.FormattingEnabled = true;
            this.cbbHolidayCode.Location = new System.Drawing.Point(140, 20);
            this.cbbHolidayCode.Name = "cbbHolidayCode";
            this.cbbHolidayCode.Size = new System.Drawing.Size(217, 20);
            this.cbbHolidayCode.TabIndex = 2;
            // 
            // grbSetSchedule
            // 
            this.grbSetSchedule.Controls.Add(this.lblSpinCount);
            this.grbSetSchedule.Controls.Add(this.lblBasicDay);
            this.grbSetSchedule.Controls.Add(this.cbbSpinCount);
            this.grbSetSchedule.Controls.Add(this.dtpBasicDay);
            this.grbSetSchedule.Controls.Add(this.lsvSchedule);
            this.grbSetSchedule.Location = new System.Drawing.Point(250, 268);
            this.grbSetSchedule.Name = "grbSetSchedule";
            this.grbSetSchedule.Size = new System.Drawing.Size(363, 279);
            this.grbSetSchedule.TabIndex = 11;
            this.grbSetSchedule.TabStop = false;
            this.grbSetSchedule.Text = "#근무 일정 셋팅";
            // 
            // lblSpinCount
            // 
            this.lblSpinCount.AutoSize = true;
            this.lblSpinCount.Location = new System.Drawing.Point(195, 23);
            this.lblSpinCount.Name = "lblSpinCount";
            this.lblSpinCount.Size = new System.Drawing.Size(63, 12);
            this.lblSpinCount.TabIndex = 3;
            this.lblSpinCount.Text = "#설정 일수";
            // 
            // lblBasicDay
            // 
            this.lblBasicDay.AutoSize = true;
            this.lblBasicDay.Location = new System.Drawing.Point(8, 26);
            this.lblBasicDay.Name = "lblBasicDay";
            this.lblBasicDay.Size = new System.Drawing.Size(63, 12);
            this.lblBasicDay.TabIndex = 3;
            this.lblBasicDay.Text = "#기준 일자";
            // 
            // cbbSpinCount
            // 
            this.cbbSpinCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSpinCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbSpinCount.FormattingEnabled = true;
            this.cbbSpinCount.Location = new System.Drawing.Point(283, 20);
            this.cbbSpinCount.Name = "cbbSpinCount";
            this.cbbSpinCount.Size = new System.Drawing.Size(74, 20);
            this.cbbSpinCount.TabIndex = 5;
            this.cbbSpinCount.SelectedIndexChanged += new System.EventHandler(this.cbbSpinCount_SelectedIndexChanged);
            // 
            // dtpBasicDay
            // 
            this.dtpBasicDay.CustomFormat = "yyyy-MM-dd";
            this.dtpBasicDay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBasicDay.Location = new System.Drawing.Point(81, 20);
            this.dtpBasicDay.Name = "dtpBasicDay";
            this.dtpBasicDay.Size = new System.Drawing.Size(100, 21);
            this.dtpBasicDay.TabIndex = 4;
            this.dtpBasicDay.ValueChanged += new System.EventHandler(this.dtpBasicDay_ValueChanged);
            // 
            // lsvSchedule
            // 
            this.lsvSchedule.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_date,
            this.col_yoil,
            this.col_specify,
            this.col_input});
            this.lsvSchedule.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvSchedule.FullRowSelect = true;
            this.lsvSchedule.GridLinesColor = System.Drawing.Color.White;
            this.lsvSchedule.Location = new System.Drawing.Point(10, 47);
            this.lsvSchedule.Message = null;
            this.lsvSchedule.Name = "lsvSchedule";
            this.lsvSchedule.Size = new System.Drawing.Size(347, 221);
            this.lsvSchedule.SortList = false;
            this.lsvSchedule.TabIndex = 0;
            this.lsvSchedule.UseCompatibleStateImageBehavior = false;
            this.lsvSchedule.View = System.Windows.Forms.View.Details;
            // 
            // col_date
            // 
            this.col_date.Width = 81;
            // 
            // col_specify
            // 
            this.col_specify.Width = 128;
            // 
            // grbDetailWorkTime
            // 
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime6);
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime5);
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime4);
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime3);
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime2);
            this.grbDetailWorkTime.Controls.Add(this.btnDetailWorkTime1);
            this.grbDetailWorkTime.Location = new System.Drawing.Point(40, 349);
            this.grbDetailWorkTime.Name = "grbDetailWorkTime";
            this.grbDetailWorkTime.Size = new System.Drawing.Size(204, 198);
            this.grbDetailWorkTime.TabIndex = 12;
            this.grbDetailWorkTime.TabStop = false;
            this.grbDetailWorkTime.Text = "#근무별 처리 상세 설정";
            // 
            // btnDetailWorkTime6
            // 
            this.btnDetailWorkTime6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime6.Location = new System.Drawing.Point(6, 162);
            this.btnDetailWorkTime6.Name = "btnDetailWorkTime6";
            this.btnDetailWorkTime6.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime6.TabIndex = 0;
            this.btnDetailWorkTime6.Text = "#초과 근무 상세 설정";
            this.btnDetailWorkTime6.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime6.Click += new System.EventHandler(this.btnDetailWorkTime6_Click);
            // 
            // btnDetailWorkTime5
            // 
            this.btnDetailWorkTime5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime5.Location = new System.Drawing.Point(6, 133);
            this.btnDetailWorkTime5.Name = "btnDetailWorkTime5";
            this.btnDetailWorkTime5.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime5.TabIndex = 0;
            this.btnDetailWorkTime5.Text = "#휴일 근무 상세 설정";
            this.btnDetailWorkTime5.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime5.Click += new System.EventHandler(this.btnDetailWorkTime5_Click);
            // 
            // btnDetailWorkTime4
            // 
            this.btnDetailWorkTime4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime4.Location = new System.Drawing.Point(6, 104);
            this.btnDetailWorkTime4.Name = "btnDetailWorkTime4";
            this.btnDetailWorkTime4.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime4.TabIndex = 0;
            this.btnDetailWorkTime4.Text = "#야간 근무 상세 설정";
            this.btnDetailWorkTime4.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime4.Click += new System.EventHandler(this.btnDetailWorkTime4_Click);
            // 
            // btnDetailWorkTime3
            // 
            this.btnDetailWorkTime3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime3.Location = new System.Drawing.Point(6, 76);
            this.btnDetailWorkTime3.Name = "btnDetailWorkTime3";
            this.btnDetailWorkTime3.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime3.TabIndex = 0;
            this.btnDetailWorkTime3.Text = "#연장 근무 상세 설정";
            this.btnDetailWorkTime3.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime3.Click += new System.EventHandler(this.btnDetailWorkTime3_Click);
            // 
            // btnDetailWorkTime2
            // 
            this.btnDetailWorkTime2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime2.Location = new System.Drawing.Point(6, 47);
            this.btnDetailWorkTime2.Name = "btnDetailWorkTime2";
            this.btnDetailWorkTime2.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime2.TabIndex = 0;
            this.btnDetailWorkTime2.Text = "#조기 근무 상세 설정";
            this.btnDetailWorkTime2.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime2.Click += new System.EventHandler(this.btnDetailWorkTime2_Click);
            // 
            // btnDetailWorkTime1
            // 
            this.btnDetailWorkTime1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetailWorkTime1.Location = new System.Drawing.Point(6, 18);
            this.btnDetailWorkTime1.Name = "btnDetailWorkTime1";
            this.btnDetailWorkTime1.Size = new System.Drawing.Size(192, 25);
            this.btnDetailWorkTime1.TabIndex = 0;
            this.btnDetailWorkTime1.Text = "#기본 근무 상세 설정";
            this.btnDetailWorkTime1.UseVisualStyleBackColor = true;
            this.btnDetailWorkTime1.Click += new System.EventHandler(this.btnDetailWorkTime1_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(447, 553);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 27);
            this.btnDelete.TabIndex = 20;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(533, 553);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 27);
            this.btnClose.TabIndex = 22;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnModify
            // 
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnModify.ForeColor = System.Drawing.Color.White;
            this.btnModify.Location = new System.Drawing.Point(361, 553);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 27);
            this.btnModify.TabIndex = 21;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonText = "#등록";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnRegist.ForeColor = System.Drawing.Color.White;
            this.btnRegist.Location = new System.Drawing.Point(275, 553);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(80, 27);
            this.btnRegist.TabIndex = 19;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // RegWorkTypeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "등록한 근무시간등록의 코드를 이용하여 순환되는 근무일에 대한 고유 형태의 근무 일정을 등록합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(573, 65);
            this.ClientSize = new System.Drawing.Size(653, 607);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.grbInputInfo);
            this.Controls.Add(this.grbSetHoliday);
            this.Controls.Add(this.grbSetSchedule);
            this.Controls.Add(this.grbDetailWorkTime);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegWorkTypeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegWorkTypeFm";
            this.Controls.SetChildIndex(this.grbDetailWorkTime, 0);
            this.Controls.SetChildIndex(this.grbSetSchedule, 0);
            this.Controls.SetChildIndex(this.grbSetHoliday, 0);
            this.Controls.SetChildIndex(this.grbInputInfo, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.btnRegist, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.grbInputInfo.ResumeLayout(false);
            this.grbInputInfo.PerformLayout();
            this.grbSetHoliday.ResumeLayout(false);
            this.grbSetHoliday.PerformLayout();
            this.grbSetSchedule.ResumeLayout(false);
            this.grbSetSchedule.PerformLayout();
            this.grbDetailWorkTime.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvData;
        private System.Windows.Forms.GroupBox grbInputInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.GroupBox grbSetHoliday;
        private System.Windows.Forms.Label lblHolidayShift;
        private System.Windows.Forms.Label lblHolidayCode;
        private System.Windows.Forms.ComboBox cbbHolidayShift;
        private System.Windows.Forms.ComboBox cbbHolidayCode;
        private System.Windows.Forms.GroupBox grbSetSchedule;
        private unis.controls.ListViewEx lsvSchedule;
        private System.Windows.Forms.Label lblSpinCount;
        private System.Windows.Forms.Label lblBasicDay;
        private System.Windows.Forms.ComboBox cbbSpinCount;
        private System.Windows.Forms.DateTimePicker dtpBasicDay;
        private System.Windows.Forms.GroupBox grbDetailWorkTime;
        private System.Windows.Forms.Button btnDetailWorkTime6;
        private System.Windows.Forms.Button btnDetailWorkTime5;
        private System.Windows.Forms.Button btnDetailWorkTime4;
        private System.Windows.Forms.Button btnDetailWorkTime3;
        private System.Windows.Forms.Button btnDetailWorkTime2;
        private System.Windows.Forms.Button btnDetailWorkTime1;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_yoil;
        private System.Windows.Forms.ColumnHeader col_specify;
        private System.Windows.Forms.ColumnHeader col_input;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnModify;
        private unis.controls.ColorButton btnRegist;
    }
}