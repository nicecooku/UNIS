namespace unis.presentation.view.menu
{
    partial class SetmobileKeyRenewalListFm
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
            this.lblSearchInfo = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.chkAutoUpdate = new unis.controls.CheckBoxEx();
            this.cbbUpdate = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblSetting = new System.Windows.Forms.Label();
            this.lblRenewal = new System.Windows.Forms.Label();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnApply = new unis.controls.ColorButton();
            this.lsvRenewal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_tel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_issueCnt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_period = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_autoRenewal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_keyNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_uuid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnManualSync = new unis.controls.ColorButton();
            this.label6 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSearchInfo
            // 
            this.lblSearchInfo.AutoSize = true;
            this.lblSearchInfo.Location = new System.Drawing.Point(49, 126);
            this.lblSearchInfo.Name = "lblSearchInfo";
            this.lblSearchInfo.Size = new System.Drawing.Size(63, 12);
            this.lblSearchInfo.TabIndex = 0;
            this.lblSearchInfo.Text = "#기간 지정";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(192, 150);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(120, 21);
            this.dtpStart.TabIndex = 1;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(338, 150);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(120, 21);
            this.dtpEnd.TabIndex = 2;
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(192, 177);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(120, 21);
            this.txtTel.TabIndex = 3;
            // 
            // chkAutoUpdate
            // 
            this.chkAutoUpdate.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoUpdate.Checked = false;
            this.chkAutoUpdate.CheckedImg = null;
            this.chkAutoUpdate.CheckText = "#자동 갱신";
            this.chkAutoUpdate.Location = new System.Drawing.Point(338, 181);
            this.chkAutoUpdate.Name = "chkAutoUpdate";
            this.chkAutoUpdate.NotCheckedImg = null;
            this.chkAutoUpdate.Size = new System.Drawing.Size(206, 17);
            this.chkAutoUpdate.TabIndex = 4;
            // 
            // cbbUpdate
            // 
            this.cbbUpdate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbUpdate.FormattingEnabled = true;
            this.cbbUpdate.Location = new System.Drawing.Point(192, 255);
            this.cbbUpdate.Name = "cbbUpdate";
            this.cbbUpdate.Size = new System.Drawing.Size(121, 20);
            this.cbbUpdate.TabIndex = 5;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(68, 156);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(75, 12);
            this.lblPeriod.TabIndex = 0;
            this.lblPeriod.Text = "#만료일 범위";
            // 
            // lblTel
            // 
            this.lblTel.AutoSize = true;
            this.lblTel.Location = new System.Drawing.Point(68, 181);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(59, 12);
            this.lblTel.TabIndex = 0;
            this.lblTel.Text = "#전화번호";
            // 
            // lblSetting
            // 
            this.lblSetting.AutoSize = true;
            this.lblSetting.Location = new System.Drawing.Point(49, 226);
            this.lblSetting.Name = "lblSetting";
            this.lblSetting.Size = new System.Drawing.Size(63, 12);
            this.lblSetting.TabIndex = 0;
            this.lblSetting.Text = "#자동 갱신";
            // 
            // lblRenewal
            // 
            this.lblRenewal.AutoSize = true;
            this.lblRenewal.Location = new System.Drawing.Point(68, 258);
            this.lblRenewal.Name = "lblRenewal";
            this.lblRenewal.Size = new System.Drawing.Size(63, 12);
            this.lblRenewal.TabIndex = 0;
            this.lblRenewal.Text = "#자동 갱신";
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
            this.btnSearch.Location = new System.Drawing.Point(464, 149);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 22);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnModify.Location = new System.Drawing.Point(329, 255);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 22);
            this.btnModify.TabIndex = 0;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(415, 255);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(80, 22);
            this.btnApply.TabIndex = 0;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lsvRenewal
            // 
            this.lsvRenewal.CheckBoxes = true;
            this.lsvRenewal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_tel,
            this.col_issueCnt,
            this.col_period,
            this.col_autoRenewal,
            this.col_status,
            this.col_keyNo,
            this.col_uuid});
            this.lsvRenewal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvRenewal.FullRowSelect = true;
            this.lsvRenewal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvRenewal.Location = new System.Drawing.Point(40, 293);
            this.lsvRenewal.Message = null;
            this.lsvRenewal.MultiSelect = false;
            this.lsvRenewal.Name = "lsvRenewal";
            this.lsvRenewal.Size = new System.Drawing.Size(700, 267);
            this.lsvRenewal.SortList = false;
            this.lsvRenewal.TabIndex = 0;
            this.lsvRenewal.UseCompatibleStateImageBehavior = false;
            this.lsvRenewal.View = System.Windows.Forms.View.Details;
            this.lsvRenewal.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvRenewal_MouseClick);
            // 
            // col_check
            // 
            this.col_check.Text = "#c";
            this.col_check.Width = 30;
            // 
            // col_id
            // 
            this.col_id.Text = "#아이디";
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.Width = 100;
            // 
            // col_tel
            // 
            this.col_tel.Text = "#전화번호";
            this.col_tel.Width = 100;
            // 
            // col_issueCnt
            // 
            this.col_issueCnt.Text = "#발급 차수";
            this.col_issueCnt.Width = 72;
            // 
            // col_period
            // 
            this.col_period.Text = "#규제 기간 설정";
            this.col_period.Width = 100;
            // 
            // col_autoRenewal
            // 
            this.col_autoRenewal.Text = "#자동 갱신";
            this.col_autoRenewal.Width = 100;
            // 
            // col_status
            // 
            this.col_status.Text = "#상태";
            this.col_status.Width = 73;
            // 
            // col_keyNo
            // 
            this.col_keyNo.Width = 0;
            // 
            // col_uuid
            // 
            this.col_uuid.Width = 0;
            // 
            // btnManualSync
            // 
            this.btnManualSync.AccessibleDescription = "";
            this.btnManualSync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnManualSync.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnManualSync.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnManualSync.ButtonText = "#수동 동기화";
            this.btnManualSync.ButtonTextColor = System.Drawing.Color.White;
            this.btnManualSync.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnManualSync.Location = new System.Drawing.Point(586, 148);
            this.btnManualSync.Name = "btnManualSync";
            this.btnManualSync.Size = new System.Drawing.Size(137, 25);
            this.btnManualSync.TabIndex = 0;
            this.btnManualSync.Click += new System.EventHandler(this.btnManualSync_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(318, 156);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(14, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "~";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(14, 562);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(750, 14);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // SetmobileKeyRenewalListFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(699, 60);
            this.ClientSize = new System.Drawing.Size(779, 590);
            this.Controls.Add(this.lsvRenewal);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnManualSync);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cbbUpdate);
            this.Controls.Add(this.chkAutoUpdate);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblRenewal);
            this.Controls.Add(this.lblSetting);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.lblSearchInfo);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetmobileKeyRenewalListFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetmobileKeyRenewalListFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetmobileKeyRenewalListFm_FormClosing);
            this.Controls.SetChildIndex(this.lblSearchInfo, 0);
            this.Controls.SetChildIndex(this.lblPeriod, 0);
            this.Controls.SetChildIndex(this.lblTel, 0);
            this.Controls.SetChildIndex(this.lblSetting, 0);
            this.Controls.SetChildIndex(this.lblRenewal, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.dtpStart, 0);
            this.Controls.SetChildIndex(this.dtpEnd, 0);
            this.Controls.SetChildIndex(this.txtTel, 0);
            this.Controls.SetChildIndex(this.chkAutoUpdate, 0);
            this.Controls.SetChildIndex(this.cbbUpdate, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.btnManualSync, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.lsvRenewal, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSearchInfo;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.TextBox txtTel;
        private controls.CheckBoxEx chkAutoUpdate;
        private System.Windows.Forms.ComboBox cbbUpdate;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label lblSetting;
        private System.Windows.Forms.Label lblRenewal;
        private controls.ColorButton btnSearch;
        private controls.ColorButton btnModify;
        private controls.ColorButton btnApply;
        private controls.ListViewEx lsvRenewal;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_tel;
        private System.Windows.Forms.ColumnHeader col_issueCnt;
        private System.Windows.Forms.ColumnHeader col_period;
        private System.Windows.Forms.ColumnHeader col_autoRenewal;
        private System.Windows.Forms.ColumnHeader col_status;
        private controls.ColorButton btnManualSync;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ColumnHeader col_keyNo;
        private System.Windows.Forms.ColumnHeader col_uuid;
        private System.Windows.Forms.Label lblStatus;
    }
}