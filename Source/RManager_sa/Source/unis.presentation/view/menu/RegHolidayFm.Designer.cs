namespace unis.presentation.view.menu
{
    partial class RegHolidayFm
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
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lsvData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_codeName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbHoliday = new System.Windows.Forms.GroupBox();
            this.btnDelDate = new unis.presentation.ucSubBtn();
            this.btnModifyDate = new unis.presentation.ucSubBtn();
            this.btnAddDate = new unis.presentation.ucSubBtn();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtDateName = new System.Windows.Forms.TextBox();
            this.lblHolName = new System.Windows.Forms.Label();
            this.lsvHoliday = new System.Windows.Forms.ListView();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dateName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnModify = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnRegist = new unis.controls.ColorButton();
            this.grbProfile = new System.Windows.Forms.GroupBox();
            this.grbHoliday.SuspendLayout();
            this.grbProfile.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(105, 18);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(162, 21);
            this.txtCode.TabIndex = 8;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(105, 45);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(162, 21);
            this.txtName.TabIndex = 8;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(29, 21);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 9;
            this.lblCode.Text = "#코드";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(29, 48);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 9;
            this.lblName.Text = "#이름";
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_codeName});
            this.lsvData.FullRowSelect = true;
            this.lsvData.Location = new System.Drawing.Point(13, 90);
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(260, 222);
            this.lsvData.TabIndex = 10;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Width = 70;
            // 
            // col_codeName
            // 
            this.col_codeName.Width = 180;
            // 
            // grbHoliday
            // 
            this.grbHoliday.Controls.Add(this.btnDelDate);
            this.grbHoliday.Controls.Add(this.btnModifyDate);
            this.grbHoliday.Controls.Add(this.btnAddDate);
            this.grbHoliday.Controls.Add(this.dtpDate);
            this.grbHoliday.Controls.Add(this.lblDate);
            this.grbHoliday.Controls.Add(this.txtDateName);
            this.grbHoliday.Controls.Add(this.lblHolName);
            this.grbHoliday.Controls.Add(this.lsvHoliday);
            this.grbHoliday.Location = new System.Drawing.Point(346, 131);
            this.grbHoliday.Name = "grbHoliday";
            this.grbHoliday.Size = new System.Drawing.Size(349, 327);
            this.grbHoliday.TabIndex = 11;
            this.grbHoliday.TabStop = false;
            this.grbHoliday.Text = "#공휴일";
            // 
            // btnDelDate
            // 
            this.btnDelDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelDate.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelDate.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnDelDate.ButtonText = "#삭제";
            this.btnDelDate.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelDate.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelDate.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnDelDate.Location = new System.Drawing.Point(262, 48);
            this.btnDelDate.Name = "btnDelDate";
            this.btnDelDate.Size = new System.Drawing.Size(75, 23);
            this.btnDelDate.TabIndex = 21;
            this.btnDelDate.Click += new System.EventHandler(this.btnDelDate_Click);
            // 
            // btnModifyDate
            // 
            this.btnModifyDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModifyDate.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModifyDate.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnModifyDate.ButtonText = "#수정";
            this.btnModifyDate.ButtonTextColor = System.Drawing.Color.White;
            this.btnModifyDate.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModifyDate.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnModifyDate.Location = new System.Drawing.Point(262, 19);
            this.btnModifyDate.Name = "btnModifyDate";
            this.btnModifyDate.Size = new System.Drawing.Size(75, 23);
            this.btnModifyDate.TabIndex = 20;
            this.btnModifyDate.Click += new System.EventHandler(this.btnModifyDate_Click);
            // 
            // btnAddDate
            // 
            this.btnAddDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnAddDate.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnAddDate.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(131)))), ((int)(((byte)(241)))));
            this.btnAddDate.ButtonText = "#추가";
            this.btnAddDate.ButtonTextColor = System.Drawing.Color.White;
            this.btnAddDate.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnAddDate.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnAddDate.Location = new System.Drawing.Point(181, 19);
            this.btnAddDate.Name = "btnAddDate";
            this.btnAddDate.Size = new System.Drawing.Size(75, 23);
            this.btnAddDate.TabIndex = 19;
            this.btnAddDate.Click += new System.EventHandler(this.btnAddDate_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "yyyy/MM/dd";
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(67, 21);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(98, 21);
            this.dtpDate.TabIndex = 0;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 27);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(35, 12);
            this.lblDate.TabIndex = 9;
            this.lblDate.Text = "#날짜";
            // 
            // txtDateName
            // 
            this.txtDateName.Location = new System.Drawing.Point(67, 48);
            this.txtDateName.MaxLength = 30;
            this.txtDateName.Name = "txtDateName";
            this.txtDateName.Size = new System.Drawing.Size(100, 21);
            this.txtDateName.TabIndex = 8;
            // 
            // lblHolName
            // 
            this.lblHolName.AutoSize = true;
            this.lblHolName.Location = new System.Drawing.Point(13, 51);
            this.lblHolName.Name = "lblHolName";
            this.lblHolName.Size = new System.Drawing.Size(35, 12);
            this.lblHolName.TabIndex = 9;
            this.lblHolName.Text = "#이름";
            // 
            // lsvHoliday
            // 
            this.lsvHoliday.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_date,
            this.col_dateName});
            this.lsvHoliday.FullRowSelect = true;
            this.lsvHoliday.Location = new System.Drawing.Point(14, 90);
            this.lsvHoliday.Name = "lsvHoliday";
            this.lsvHoliday.Size = new System.Drawing.Size(323, 223);
            this.lsvHoliday.TabIndex = 10;
            this.lsvHoliday.UseCompatibleStateImageBehavior = false;
            this.lsvHoliday.View = System.Windows.Forms.View.Details;
            this.lsvHoliday.SelectedIndexChanged += new System.EventHandler(this.lsvHoliday_SelectedIndexChanged);
            // 
            // col_date
            // 
            this.col_date.Width = 80;
            // 
            // col_dateName
            // 
            this.col_dateName.Width = 230;
            // 
            // btnModify
            // 
            this.btnModify.AccessibleDescription = "";
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModify.Location = new System.Drawing.Point(137, 476);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(90, 27);
            this.btnModify.TabIndex = 68;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#종료";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(593, 476);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 27);
            this.btnClose.TabIndex = 67;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(233, 476);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 27);
            this.btnDelete.TabIndex = 66;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.AccessibleDescription = "";
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonText = "#추가";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegist.Location = new System.Drawing.Point(41, 476);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(90, 27);
            this.btnRegist.TabIndex = 69;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // grbProfile
            // 
            this.grbProfile.Controls.Add(this.lsvData);
            this.grbProfile.Controls.Add(this.txtName);
            this.grbProfile.Controls.Add(this.lblName);
            this.grbProfile.Controls.Add(this.lblCode);
            this.grbProfile.Controls.Add(this.txtCode);
            this.grbProfile.Location = new System.Drawing.Point(41, 131);
            this.grbProfile.Name = "grbProfile";
            this.grbProfile.Size = new System.Drawing.Size(286, 327);
            this.grbProfile.TabIndex = 22;
            this.grbProfile.TabStop = false;
            this.grbProfile.Text = "#프로파일";
            // 
            // RegHolidayFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "공휴일을 등록합니다. 설정된 공휴일은 출입통제와 근태관리에서 사용됩니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(653, 65);
            this.ClientSize = new System.Drawing.Size(733, 535);
            this.Controls.Add(this.grbProfile);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.grbHoliday);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegHolidayFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegHolidayFm";
            this.Controls.SetChildIndex(this.grbHoliday, 0);
            this.Controls.SetChildIndex(this.btnRegist, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.grbProfile, 0);
            this.grbHoliday.ResumeLayout(false);
            this.grbHoliday.PerformLayout();
            this.grbProfile.ResumeLayout(false);
            this.grbProfile.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.ListView lsvData;
        private System.Windows.Forms.GroupBox grbHoliday;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtDateName;
        private System.Windows.Forms.Label lblHolName;
        private System.Windows.Forms.ListView lsvHoliday;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_codeName;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_dateName;
        private unis.controls.ColorButton btnModify;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnRegist;
        private ucSubBtn btnDelDate;
        private ucSubBtn btnModifyDate;
        private ucSubBtn btnAddDate;
        private System.Windows.Forms.GroupBox grbProfile;
    }
}