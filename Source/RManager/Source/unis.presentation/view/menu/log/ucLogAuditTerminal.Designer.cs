namespace unis.presentation.view.menu
{
    partial class ucLogAuditTerminal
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
            this.components = new System.ComponentModel.Container();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_adminName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_tID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.col_adminID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvData = new unis.controls.ListViewEx();
            this.col_content = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.btnSearch = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnUploadLogToTerminal = new unis.controls.ColorButton();
            this.SuspendLayout();
            // 
            // col_date
            // 
            this.col_date.Text = "#지정 날짜";
            this.col_date.Width = 140;
            // 
            // col_adminName
            // 
            this.col_adminName.Text = "#관리자 이름";
            this.col_adminName.Width = 150;
            // 
            // col_tID
            // 
            this.col_tID.Text = "#단말기 아이다";
            this.col_tID.Width = 100;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartDate.Location = new System.Drawing.Point(90, 10);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.ShowCheckBox = true;
            this.dtpStartDate.Size = new System.Drawing.Size(147, 21);
            this.dtpStartDate.TabIndex = 25;
            // 
            // col_adminID
            // 
            this.col_adminID.Text = "#관리자 아이디";
            this.col_adminID.Width = 140;
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_date,
            this.col_tID,
            this.col_adminID,
            this.col_adminName,
            this.col_content});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvData.Location = new System.Drawing.Point(3, 50);
            this.lsvData.Message = "There are no items to show in this view";
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(932, 422);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 30;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_content
            // 
            this.col_content.Text = "#내용";
            this.col_content.Width = 163;
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(241, 14);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 27;
            this.lblFromTo.Text = "~";
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(12, 14);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(63, 12);
            this.lblPeriod.TabIndex = 26;
            this.lblPeriod.Text = "#기간 지정";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndDate.Location = new System.Drawing.Point(261, 10);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.ShowCheckBox = true;
            this.dtpEndDate.Size = new System.Drawing.Size(147, 21);
            this.dtpEndDate.TabIndex = 24;
            // 
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 5000;
            this.toolTip.InitialDelay = 100;
            this.toolTip.ReshowDelay = 100;
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(749, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 52;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(845, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 51;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUploadLogToTerminal
            // 
            this.btnUploadLogToTerminal.AccessibleDescription = "";
            this.btnUploadLogToTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUploadLogToTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnUploadLogToTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnUploadLogToTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnUploadLogToTerminal.ButtonText = "#단말기록받기";
            this.btnUploadLogToTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnUploadLogToTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnUploadLogToTerminal.Location = new System.Drawing.Point(787, 475);
            this.btnUploadLogToTerminal.Name = "btnUploadLogToTerminal";
            this.btnUploadLogToTerminal.Size = new System.Drawing.Size(148, 25);
            this.btnUploadLogToTerminal.TabIndex = 52;
            this.btnUploadLogToTerminal.Click += new System.EventHandler(this.btnUploadLogToTerminal_Click);
            // 
            // ucLogAuditTerminal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnUploadLogToTerminal);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.dtpEndDate);
            this.Name = "ucLogAuditTerminal";
            this.Size = new System.Drawing.Size(940, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_adminName;
        private System.Windows.Forms.ColumnHeader col_tID;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.ColumnHeader col_adminID;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_content;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.ToolTip toolTip;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnDelete;
        private controls.ColorButton btnUploadLogToTerminal;
    }
}
