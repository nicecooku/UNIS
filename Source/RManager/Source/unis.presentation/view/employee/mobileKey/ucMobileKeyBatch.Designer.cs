namespace unis.presentation.view.employee.mobileKey
{
    partial class ucMobileKeyBatch
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.rdbNewImKey = new System.Windows.Forms.RadioButton();
            this.rdbLimit1Month = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblCondition = new System.Windows.Forms.Label();
            this.btnSearch = new unis.controls.ColorButton();
            this.lsvUser = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_phone = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_period = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_keyno = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnApply = new unis.controls.ColorButton();
            this.lblstatus = new System.Windows.Forms.Label();
            this.lblLimitDate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rdbNewImKey
            // 
            this.rdbNewImKey.AutoSize = true;
            this.rdbNewImKey.Location = new System.Drawing.Point(134, 35);
            this.rdbNewImKey.Name = "rdbNewImKey";
            this.rdbNewImKey.Size = new System.Drawing.Size(105, 16);
            this.rdbNewImKey.TabIndex = 2;
            this.rdbNewImKey.Text = "#미발급 사용자";
            this.rdbNewImKey.UseVisualStyleBackColor = true;
            // 
            // rdbLimit1Month
            // 
            this.rdbLimit1Month.AutoSize = true;
            this.rdbLimit1Month.Checked = true;
            this.rdbLimit1Month.Location = new System.Drawing.Point(10, 35);
            this.rdbLimit1Month.Name = "rdbLimit1Month";
            this.rdbLimit1Month.Size = new System.Drawing.Size(75, 16);
            this.rdbLimit1Month.TabIndex = 1;
            this.rdbLimit1Month.TabStop = true;
            this.rdbLimit1Month.Text = "#1달 이내";
            this.rdbLimit1Month.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(548, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "~";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd HH:MM";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(403, 30);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(139, 21);
            this.dtpStart.TabIndex = 0;
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(10, 12);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(63, 12);
            this.lblCondition.TabIndex = 0;
            this.lblCondition.Text = "#조건 지정";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(265, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lsvUser
            // 
            this.lsvUser.Alignment = System.Windows.Forms.ListViewAlignment.Default;
            this.lsvUser.CheckBoxes = true;
            this.lsvUser.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_code,
            this.col_phone,
            this.col_period,
            this.col_status,
            this.col_keyno});
            this.lsvUser.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUser.FullRowSelect = true;
            this.lsvUser.GridLines = true;
            this.lsvUser.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvUser.Location = new System.Drawing.Point(3, 70);
            this.lsvUser.Message = null;
            this.lsvUser.MultiSelect = false;
            this.lsvUser.Name = "lsvUser";
            this.lsvUser.Size = new System.Drawing.Size(794, 407);
            this.lsvUser.SortList = false;
            this.lsvUser.TabIndex = 0;
            this.lsvUser.UseCompatibleStateImageBehavior = false;
            this.lsvUser.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 30;
            // 
            // col_id
            // 
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Width = 100;
            // 
            // col_unique
            // 
            this.col_unique.Width = 100;
            // 
            // col_code
            // 
            this.col_code.Width = 100;
            // 
            // col_phone
            // 
            this.col_phone.Width = 100;
            // 
            // col_period
            // 
            this.col_period.Width = 100;
            // 
            // col_status
            // 
            this.col_status.Width = 100;
            // 
            // col_keyno
            // 
            this.col_keyno.Width = 0;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(688, 30);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 23);
            this.btnApply.TabIndex = 0;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblstatus
            // 
            this.lblstatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblstatus.Location = new System.Drawing.Point(0, 480);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(800, 20);
            this.lblstatus.TabIndex = 29;
            this.lblstatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLimitDate
            // 
            this.lblLimitDate.AutoSize = true;
            this.lblLimitDate.Location = new System.Drawing.Point(567, 35);
            this.lblLimitDate.Name = "lblLimitDate";
            this.lblLimitDate.Size = new System.Drawing.Size(45, 12);
            this.lblLimitDate.TabIndex = 0;
            this.lblLimitDate.Text = "#1년 후";
            // 
            // ucMobileKeyBatch
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblLimitDate);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.rdbNewImKey);
            this.Controls.Add(this.rdbLimit1Month);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lsvUser);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.dtpStart);
            this.Name = "ucMobileKeyBatch";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.ColorButton btnSearch;
        private System.Windows.Forms.RadioButton rdbNewImKey;
        private System.Windows.Forms.RadioButton rdbLimit1Month;
        private System.Windows.Forms.Label label1;
        private controls.ListViewEx lsvUser;
        private controls.ColorButton btnApply;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_phone;
        private System.Windows.Forms.ColumnHeader col_period;
        private System.Windows.Forms.ColumnHeader col_status;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Label lblLimitDate;
        private System.Windows.Forms.ColumnHeader col_keyno;

    }
}
