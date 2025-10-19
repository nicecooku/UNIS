namespace unis.presentation.view.work.wizard
{
    partial class ucSetSchedule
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
            this.lblSpinCount = new System.Windows.Forms.Label();
            this.lblBasicDay = new System.Windows.Forms.Label();
            this.cbbSpinCount = new System.Windows.Forms.ComboBox();
            this.dtpBasicDay = new System.Windows.Forms.DateTimePicker();
            this.lsvSchedule = new unis.controls.ListViewEx();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_yoil = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_specify = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_input = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lblSpinCount
            // 
            this.lblSpinCount.AutoSize = true;
            this.lblSpinCount.Location = new System.Drawing.Point(268, 17);
            this.lblSpinCount.Name = "lblSpinCount";
            this.lblSpinCount.Size = new System.Drawing.Size(63, 12);
            this.lblSpinCount.TabIndex = 3;
            this.lblSpinCount.Text = "#설정 일수";
            // 
            // lblBasicDay
            // 
            this.lblBasicDay.AutoSize = true;
            this.lblBasicDay.Location = new System.Drawing.Point(81, 20);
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
            this.cbbSpinCount.Location = new System.Drawing.Point(356, 14);
            this.cbbSpinCount.Name = "cbbSpinCount";
            this.cbbSpinCount.Size = new System.Drawing.Size(74, 20);
            this.cbbSpinCount.TabIndex = 2;
            this.cbbSpinCount.SelectedIndexChanged += new System.EventHandler(this.cbbSpinCount_SelectedIndexChanged);
            // 
            // dtpBasicDay
            // 
            this.dtpBasicDay.CustomFormat = "yyyy-MM-dd";
            this.dtpBasicDay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBasicDay.Location = new System.Drawing.Point(154, 14);
            this.dtpBasicDay.Name = "dtpBasicDay";
            this.dtpBasicDay.Size = new System.Drawing.Size(100, 21);
            this.dtpBasicDay.TabIndex = 1;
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
            this.lsvSchedule.Location = new System.Drawing.Point(83, 46);
            this.lsvSchedule.Message = null;
            this.lsvSchedule.MultiSelect = false;
            this.lsvSchedule.Name = "lsvSchedule";
            this.lsvSchedule.Size = new System.Drawing.Size(525, 237);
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
            this.col_specify.Width = 231;
            // 
            // col_input
            // 
            this.col_input.Width = 0;
            // 
            // ucSetSchedule
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblSpinCount);
            this.Controls.Add(this.lblBasicDay);
            this.Controls.Add(this.cbbSpinCount);
            this.Controls.Add(this.lsvSchedule);
            this.Controls.Add(this.dtpBasicDay);
            this.Name = "ucSetSchedule";
            this.Size = new System.Drawing.Size(690, 300);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSpinCount;
        private System.Windows.Forms.Label lblBasicDay;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_yoil;
        private System.Windows.Forms.ColumnHeader col_specify;
        private System.Windows.Forms.ColumnHeader col_input;
        public System.Windows.Forms.ComboBox cbbSpinCount;
        public System.Windows.Forms.DateTimePicker dtpBasicDay;
        public controls.ListViewEx lsvSchedule;

    }
}
