namespace unis.presentation.view.meal
{
    partial class SearchDeptFm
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
            this.components = new System.ComponentModel.Container();
            this.lbOffice = new System.Windows.Forms.Label();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnReset = new unis.controls.ColorButton();
            this.btnConfig = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnFileSave = new unis.controls.ColorButton();
            this.gbPeriod = new System.Windows.Forms.GroupBox();
            this.lbPeriod = new System.Windows.Forms.Label();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.cbPost = new unis.controls.ComboBoxEx();
            this.cbOffice = new unis.controls.ComboBoxEx();
            this.lbPost = new System.Windows.Forms.Label();
            this.lsvResult = new unis.controls.ListViewEx();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.gbPeriod.SuspendLayout();
            this.ctmPrint.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbOffice
            // 
            this.lbOffice.AutoSize = true;
            this.lbOffice.Location = new System.Drawing.Point(13, 20);
            this.lbOffice.Name = "lbOffice";
            this.lbOffice.Size = new System.Drawing.Size(49, 12);
            this.lbOffice.TabIndex = 8;
            this.lbOffice.Text = "사 업 장";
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
            this.btnSearch.Location = new System.Drawing.Point(653, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 25);
            this.btnSearch.TabIndex = 32;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnReset.Location = new System.Drawing.Point(671, 51);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(30, 20);
            this.btnReset.TabIndex = 31;
            this.btnReset.Visible = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnConfig
            // 
            this.btnConfig.AccessibleDescription = "";
            this.btnConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnConfig.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnConfig.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnConfig.ButtonText = "#설정";
            this.btnConfig.ButtonTextColor = System.Drawing.Color.White;
            this.btnConfig.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnConfig.Location = new System.Drawing.Point(825, 12);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(80, 25);
            this.btnConfig.TabIndex = 31;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.AccessibleDescription = "";
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonText = "#인쇄";
            this.btnPrint.ButtonTextColor = System.Drawing.Color.White;
            this.btnPrint.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnPrint.Location = new System.Drawing.Point(739, 12);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(80, 25);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(825, 43);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 25);
            this.btnClose.TabIndex = 31;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnFileSave
            // 
            this.btnFileSave.AccessibleDescription = "";
            this.btnFileSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFileSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFileSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnFileSave.ButtonText = "#파일저정";
            this.btnFileSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnFileSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnFileSave.Location = new System.Drawing.Point(739, 43);
            this.btnFileSave.Name = "btnFileSave";
            this.btnFileSave.Size = new System.Drawing.Size(80, 25);
            this.btnFileSave.TabIndex = 31;
            this.btnFileSave.Click += new System.EventHandler(this.btnFileSave_Click);
            // 
            // gbPeriod
            // 
            this.gbPeriod.Controls.Add(this.lbPeriod);
            this.gbPeriod.Controls.Add(this.dtEnd);
            this.gbPeriod.Controls.Add(this.dtStart);
            this.gbPeriod.Location = new System.Drawing.Point(322, 10);
            this.gbPeriod.Name = "gbPeriod";
            this.gbPeriod.Size = new System.Drawing.Size(248, 67);
            this.gbPeriod.TabIndex = 10;
            this.gbPeriod.TabStop = false;
            this.gbPeriod.Text = "조회 기간 지정";
            // 
            // lbPeriod
            // 
            this.lbPeriod.AutoSize = true;
            this.lbPeriod.Location = new System.Drawing.Point(116, 31);
            this.lbPeriod.Name = "lbPeriod";
            this.lbPeriod.Size = new System.Drawing.Size(14, 12);
            this.lbPeriod.TabIndex = 1;
            this.lbPeriod.Text = "~";
            // 
            // dtEnd
            // 
            this.dtEnd.CustomFormat = "";
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtEnd.Location = new System.Drawing.Point(134, 27);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(106, 21);
            this.dtEnd.TabIndex = 0;
            // 
            // dtStart
            // 
            this.dtStart.CustomFormat = "";
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtStart.Location = new System.Drawing.Point(6, 27);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(106, 21);
            this.dtStart.TabIndex = 0;
            // 
            // cbPost
            // 
            this.cbPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPost.FormattingEnabled = true;
            this.cbPost.Location = new System.Drawing.Point(115, 42);
            this.cbPost.Name = "cbPost";
            this.cbPost.Size = new System.Drawing.Size(193, 20);
            this.cbPost.TabIndex = 9;
            // 
            // cbOffice
            // 
            this.cbOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOffice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbOffice.FormattingEnabled = true;
            this.cbOffice.Location = new System.Drawing.Point(115, 16);
            this.cbOffice.Name = "cbOffice";
            this.cbOffice.Size = new System.Drawing.Size(193, 20);
            this.cbOffice.TabIndex = 9;
            // 
            // lbPost
            // 
            this.lbPost.AutoSize = true;
            this.lbPost.Location = new System.Drawing.Point(13, 47);
            this.lbPost.Name = "lbPost";
            this.lbPost.Size = new System.Drawing.Size(33, 12);
            this.lbPost.TabIndex = 8;
            this.lbPost.Text = "부 서";
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.FullRowSelect = true;
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvResult.Location = new System.Drawing.Point(40, 229);
            this.lsvResult.Message = null;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(921, 439);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 10;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // ctmPrint
            // 
            this.ctmPrint.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPreview,
            this.mnuPageSetup,
            this.mnuPrint});
            this.ctmPrint.Name = "ctmPrint";
            this.ctmPrint.Size = new System.Drawing.Size(132, 70);
            // 
            // mnuPreview
            // 
            this.mnuPreview.Image = global::unis.presentation.Properties.Resources.page_preview;
            this.mnuPreview.Name = "mnuPreview";
            this.mnuPreview.Size = new System.Drawing.Size(131, 22);
            this.mnuPreview.Text = "Preview";
            this.mnuPreview.Click += new System.EventHandler(this.mnuPreview_Click);
            // 
            // mnuPageSetup
            // 
            this.mnuPageSetup.Image = global::unis.presentation.Properties.Resources.page_setup;
            this.mnuPageSetup.Name = "mnuPageSetup";
            this.mnuPageSetup.Size = new System.Drawing.Size(131, 22);
            this.mnuPageSetup.Text = "PageSetup";
            this.mnuPageSetup.Click += new System.EventHandler(this.mnuPageSetup_Click);
            // 
            // mnuPrint
            // 
            this.mnuPrint.Image = global::unis.presentation.Properties.Resources.printer;
            this.mnuPrint.Name = "mnuPrint";
            this.mnuPrint.Size = new System.Drawing.Size(131, 22);
            this.mnuPrint.Text = "Print";
            this.mnuPrint.Click += new System.EventHandler(this.mnuPrint_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.btnConfig);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.lbOffice);
            this.panel1.Controls.Add(this.lbPost);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.cbOffice);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.cbPost);
            this.panel1.Controls.Add(this.btnFileSave);
            this.panel1.Controls.Add(this.gbPeriod);
            this.panel1.Location = new System.Drawing.Point(40, 125);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(920, 98);
            this.panel1.TabIndex = 11;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(40, 672);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 12);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "[Status]";
            // 
            // SearchDeptFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "정해진 기간 동안의 부서별 끼니별 합계 및 총합계를 출력합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(920, 65);
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lsvResult);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "SearchDeptFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchDeptFm";
            this.Move += new System.EventHandler(this.SearchDeptFm_Move);
            this.Resize += new System.EventHandler(this.SearchDeptFm_Resize);
            this.Controls.SetChildIndex(this.lsvResult, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.gbPeriod.ResumeLayout(false);
            this.gbPeriod.PerformLayout();
            this.ctmPrint.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbOffice;
        private System.Windows.Forms.GroupBox gbPeriod;
        private System.Windows.Forms.Label lbPeriod;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.DateTimePicker dtStart;
        private unis.controls.ComboBoxEx cbPost;
        private unis.controls.ComboBoxEx cbOffice;
        private System.Windows.Forms.Label lbPost;
        private unis.controls.ListViewEx lsvResult;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem mnuPreview;
        private System.Windows.Forms.ToolStripMenuItem mnuPageSetup;
        private System.Windows.Forms.ToolStripMenuItem mnuPrint;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnConfig;
        private unis.controls.ColorButton btnFileSave;
        private unis.controls.ColorButton btnReset;
        private unis.controls.ColorButton btnPrint;
        private unis.controls.ColorButton btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblStatus;
    }
}