namespace unis.presentation.view.work
{
    partial class ModWorkSummaryFm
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
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.cbbDept = new unis.controls.ComboBoxEx();
            this.grbPeriod = new System.Windows.Forms.GroupBox();
            this.lblSumDate = new System.Windows.Forms.Label();
            this.lblSumWeek = new System.Windows.Forms.Label();
            this.dtpSumDate = new System.Windows.Forms.DateTimePicker();
            this.cbbSumWeek = new unis.controls.ComboBoxEx();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.btnSave = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSetting = new unis.controls.ColorButton();
            this.lsvResult = new unis.controls.ListViewEx();
            this.btnReset = new unis.controls.ColorButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.grbPeriod.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbBranch
            // 
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(95, 10);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(170, 20);
            this.cbbBranch.TabIndex = 1;
            // 
            // cbbDept
            // 
            this.cbbDept.FormattingEnabled = true;
            this.cbbDept.Location = new System.Drawing.Point(95, 36);
            this.cbbDept.Name = "cbbDept";
            this.cbbDept.Size = new System.Drawing.Size(170, 20);
            this.cbbDept.TabIndex = 2;
            // 
            // grbPeriod
            // 
            this.grbPeriod.Controls.Add(this.lblSumDate);
            this.grbPeriod.Controls.Add(this.lblSumWeek);
            this.grbPeriod.Controls.Add(this.dtpSumDate);
            this.grbPeriod.Controls.Add(this.cbbSumWeek);
            this.grbPeriod.Location = new System.Drawing.Point(275, 9);
            this.grbPeriod.Name = "grbPeriod";
            this.grbPeriod.Size = new System.Drawing.Size(306, 48);
            this.grbPeriod.TabIndex = 0;
            this.grbPeriod.TabStop = false;
            this.grbPeriod.Text = "#조회 기간 지정";
            // 
            // lblSumDate
            // 
            this.lblSumDate.AutoSize = true;
            this.lblSumDate.Location = new System.Drawing.Point(7, 24);
            this.lblSumDate.Name = "lblSumDate";
            this.lblSumDate.Size = new System.Drawing.Size(63, 12);
            this.lblSumDate.TabIndex = 0;
            this.lblSumDate.Text = "#집계 일자";
            // 
            // lblSumWeek
            // 
            this.lblSumWeek.AutoSize = true;
            this.lblSumWeek.Location = new System.Drawing.Point(263, 25);
            this.lblSumWeek.Name = "lblSumWeek";
            this.lblSumWeek.Size = new System.Drawing.Size(23, 12);
            this.lblSumWeek.TabIndex = 0;
            this.lblSumWeek.Text = "#주";
            // 
            // dtpSumDate
            // 
            this.dtpSumDate.CustomFormat = "yyyy-MMMM";
            this.dtpSumDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSumDate.Location = new System.Drawing.Point(100, 20);
            this.dtpSumDate.Name = "dtpSumDate";
            this.dtpSumDate.Size = new System.Drawing.Size(100, 21);
            this.dtpSumDate.TabIndex = 3;
            // 
            // cbbSumWeek
            // 
            this.cbbSumWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSumWeek.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbSumWeek.FormattingEnabled = true;
            this.cbbSumWeek.Location = new System.Drawing.Point(205, 20);
            this.cbbSumWeek.Name = "cbbSumWeek";
            this.cbbSumWeek.Size = new System.Drawing.Size(50, 20);
            this.cbbSumWeek.TabIndex = 4;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(5, 14);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 12);
            this.lblBranch.TabIndex = 0;
            this.lblBranch.Text = "#사업장";
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(5, 40);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(63, 12);
            this.lblDept.TabIndex = 0;
            this.lblDept.Text = "#소속 부서";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(756, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.btnSearch.Location = new System.Drawing.Point(660, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnClose.Location = new System.Drawing.Point(852, 36);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 0;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetting.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetting.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSetting.ButtonText = "#설정";
            this.btnSetting.ButtonTextColor = System.Drawing.Color.White;
            this.btnSetting.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSetting.ForeColor = System.Drawing.Color.White;
            this.btnSetting.Location = new System.Drawing.Point(852, 5);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(90, 25);
            this.btnSetting.TabIndex = 0;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.FullRowSelect = true;
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(222)))));
            this.lsvResult.Location = new System.Drawing.Point(39, 192);
            this.lsvResult.Message = null;
            this.lsvResult.MultiSelect = false;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(947, 477);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 16;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // btnReset
            // 
            this.btnReset.AccessibleDescription = "";
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnReset.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnReset.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnReset.ButtonText = "<>";
            this.btnReset.ButtonTextColor = System.Drawing.Color.White;
            this.btnReset.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnReset.Location = new System.Drawing.Point(816, 41);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(30, 20);
            this.btnReset.TabIndex = 0;
            this.btnReset.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(39, 741);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 12);
            this.lblStatus.TabIndex = 17;
            this.lblStatus.Text = "[Status]";
            // 
            // pnlTop
            // 
            this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTop.AutoScroll = true;
            this.pnlTop.Controls.Add(this.lblBranch);
            this.pnlTop.Controls.Add(this.cbbBranch);
            this.pnlTop.Controls.Add(this.btnReset);
            this.pnlTop.Controls.Add(this.cbbDept);
            this.pnlTop.Controls.Add(this.grbPeriod);
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.lblDept);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.btnSetting);
            this.pnlTop.Location = new System.Drawing.Point(40, 124);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(945, 65);
            this.pnlTop.TabIndex = 18;
            // 
            // ModWorkSummaryFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(944, 65);
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lsvResult);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "ModWorkSummaryFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ModWorkSummaryFm";
            this.Load += new System.EventHandler(this.ModWorkSummaryFm_Load);
            this.Controls.SetChildIndex(this.lsvResult, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.grbPeriod.ResumeLayout(false);
            this.grbPeriod.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ComboBoxEx cbbBranch;
        private unis.controls.ComboBoxEx cbbDept;
        private System.Windows.Forms.GroupBox grbPeriod;
        private unis.controls.ComboBoxEx cbbSumWeek;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblSumDate;
        private System.Windows.Forms.Label lblSumWeek;
        private System.Windows.Forms.DateTimePicker dtpSumDate;
        private controls.ColorButton btnSave;
        private controls.ColorButton btnSearch;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnSetting;
        private controls.ListViewEx lsvResult;
        private controls.ColorButton btnReset;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlTop;
    }
}