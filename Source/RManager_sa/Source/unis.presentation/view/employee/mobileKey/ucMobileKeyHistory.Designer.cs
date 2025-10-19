namespace unis.presentation.view.employee.mobileKey
{
    partial class ucMobileKeyHistory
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
            this.lblName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblstatus = new System.Windows.Forms.Label();
            this.btnIssueHistory = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.lsvLog = new unis.controls.ListViewEx();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_pheon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_period = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_email = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_uuid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(256, 35);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "#이름";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 35);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(75, 12);
            this.lblPhone.TabIndex = 0;
            this.lblPhone.Text = "#휴대폰 번호";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(306, 32);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(169, 21);
            this.txtName.TabIndex = 2;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(109, 32);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(132, 21);
            this.txtPhone.TabIndex = 1;
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(12, 12);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(63, 12);
            this.lblCondition.TabIndex = 0;
            this.lblCondition.Text = "#조건 지정";
            // 
            // lblstatus
            // 
            this.lblstatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblstatus.Location = new System.Drawing.Point(0, 480);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(800, 20);
            this.lblstatus.TabIndex = 30;
            this.lblstatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnIssueHistory
            // 
            this.btnIssueHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnIssueHistory.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnIssueHistory.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnIssueHistory.ButtonText = "#발급이력 조회";
            this.btnIssueHistory.ButtonTextColor = System.Drawing.Color.White;
            this.btnIssueHistory.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnIssueHistory.ForeColor = System.Drawing.Color.White;
            this.btnIssueHistory.Location = new System.Drawing.Point(674, 30);
            this.btnIssueHistory.Name = "btnIssueHistory";
            this.btnIssueHistory.Size = new System.Drawing.Size(100, 23);
            this.btnIssueHistory.TabIndex = 0;
            this.btnIssueHistory.Click += new System.EventHandler(this.btnIssueHistory_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#사용자 조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(484, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 23);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lsvLog
            // 
            this.lsvLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_pheon,
            this.col_period,
            this.col_email,
            this.col_status,
            this.col_uuid});
            this.lsvLog.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvLog.FullRowSelect = true;
            this.lsvLog.GridLines = true;
            this.lsvLog.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvLog.Location = new System.Drawing.Point(3, 70);
            this.lsvLog.Message = null;
            this.lsvLog.MultiSelect = false;
            this.lsvLog.Name = "lsvLog";
            this.lsvLog.Size = new System.Drawing.Size(794, 407);
            this.lsvLog.SortList = false;
            this.lsvLog.TabIndex = 0;
            this.lsvLog.UseCompatibleStateImageBehavior = false;
            this.lsvLog.View = System.Windows.Forms.View.Details;
            this.lsvLog.SelectedIndexChanged += new System.EventHandler(this.lsvLog_SelectedIndexChanged);
            // 
            // col_id
            // 
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Width = 100;
            // 
            // col_pheon
            // 
            this.col_pheon.Width = 100;
            // 
            // col_period
            // 
            this.col_period.Width = 100;
            // 
            // col_email
            // 
            this.col_email.Width = 100;
            // 
            // col_status
            // 
            this.col_status.Width = 100;
            // 
            // col_uuid
            // 
            this.col_uuid.Width = 0;
            // 
            // ucMobileKeyHistory
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.btnIssueHistory);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lsvLog);
            this.Name = "ucMobileKeyHistory";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private controls.ListViewEx lsvLog;
        private controls.ColorButton btnSearch;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.ColumnHeader col_period;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_pheon;
        private System.Windows.Forms.ColumnHeader col_status;
        private System.Windows.Forms.ColumnHeader col_uuid;
        private System.Windows.Forms.Label lblstatus;
        private controls.ColorButton btnIssueHistory;
        private System.Windows.Forms.ColumnHeader col_email;
    }
}
