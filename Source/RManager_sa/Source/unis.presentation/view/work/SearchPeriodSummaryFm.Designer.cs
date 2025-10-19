namespace unis.presentation.view.work
{
    partial class SearchPeriodSummaryFm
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
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.cbbDept = new unis.controls.ComboBoxEx();
            this.grbPeriod = new System.Windows.Forms.GroupBox();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPagePrint = new System.Windows.Forms.ToolStripMenuItem();
            this.lsvResult = new unis.controls.ListViewEx();
            this.cbbWeek = new unis.controls.ComboBoxEx();
            this.lblWeek = new System.Windows.Forms.Label();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSet = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.grbPeriod.SuspendLayout();
            this.ctmPrint.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbBranch
            // 
            this.cbbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(95, 10);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(170, 20);
            this.cbbBranch.TabIndex = 8;
            // 
            // cbbDept
            // 
            this.cbbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbDept.FormattingEnabled = true;
            this.cbbDept.Location = new System.Drawing.Point(95, 36);
            this.cbbDept.Name = "cbbDept";
            this.cbbDept.Size = new System.Drawing.Size(170, 20);
            this.cbbDept.TabIndex = 8;
            // 
            // grbPeriod
            // 
            this.grbPeriod.Controls.Add(this.dtpStart);
            this.grbPeriod.Location = new System.Drawing.Point(275, 9);
            this.grbPeriod.Name = "grbPeriod";
            this.grbPeriod.Size = new System.Drawing.Size(230, 48);
            this.grbPeriod.TabIndex = 9;
            this.grbPeriod.TabStop = false;
            this.grbPeriod.Text = "#조회 기간 지정";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "                    yyyy/MMMM";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(14, 19);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(203, 21);
            this.dtpStart.TabIndex = 10;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(5, 14);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 12);
            this.lblBranch.TabIndex = 13;
            this.lblBranch.Text = "#사업장";
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(5, 40);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(59, 12);
            this.lblDept.TabIndex = 13;
            this.lblDept.Text = "#소속부서";
            // 
            // btnReset
            // 
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReset.Font = new System.Drawing.Font("굴림", 7F);
            this.btnReset.Location = new System.Drawing.Point(720, 43);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(30, 17);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "<>";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // ctmPrint
            // 
            this.ctmPrint.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctmPreview,
            this.ctmPageSetup,
            this.ctmPagePrint});
            this.ctmPrint.Name = "contextMenuStrip1";
            this.ctmPrint.Size = new System.Drawing.Size(132, 70);
            // 
            // ctmPreview
            // 
            this.ctmPreview.Image = global::unis.presentation.Properties.Resources.page_preview;
            this.ctmPreview.Name = "ctmPreview";
            this.ctmPreview.Size = new System.Drawing.Size(131, 22);
            this.ctmPreview.Text = "Pre&View";
            this.ctmPreview.Click += new System.EventHandler(this.mnuPreview_Click);
            // 
            // ctmPageSetup
            // 
            this.ctmPageSetup.Image = global::unis.presentation.Properties.Resources.page_setup;
            this.ctmPageSetup.Name = "ctmPageSetup";
            this.ctmPageSetup.Size = new System.Drawing.Size(131, 22);
            this.ctmPageSetup.Text = "Page&Setup";
            this.ctmPageSetup.Click += new System.EventHandler(this.mnuPageSetup_Click);
            // 
            // ctmPagePrint
            // 
            this.ctmPagePrint.Image = global::unis.presentation.Properties.Resources.printer;
            this.ctmPagePrint.Name = "ctmPagePrint";
            this.ctmPagePrint.Size = new System.Drawing.Size(131, 22);
            this.ctmPagePrint.Text = "&Print";
            this.ctmPagePrint.Click += new System.EventHandler(this.mnuPrint_Click);
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.FullRowSelect = true;
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lsvResult.Location = new System.Drawing.Point(40, 192);
            this.lsvResult.Message = null;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(946, 477);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 12;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // cbbWeek
            // 
            this.cbbWeek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbWeek.FormattingEnabled = true;
            this.cbbWeek.Location = new System.Drawing.Point(514, 30);
            this.cbbWeek.Name = "cbbWeek";
            this.cbbWeek.Size = new System.Drawing.Size(57, 20);
            this.cbbWeek.TabIndex = 15;
            // 
            // lblWeek
            // 
            this.lblWeek.AutoSize = true;
            this.lblWeek.Location = new System.Drawing.Point(577, 35);
            this.lblWeek.Name = "lblWeek";
            this.lblWeek.Size = new System.Drawing.Size(23, 12);
            this.lblWeek.TabIndex = 16;
            this.lblWeek.Text = "#주";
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
            this.btnSearch.Location = new System.Drawing.Point(660, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 51;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnClose.Location = new System.Drawing.Point(852, 36);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 50;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSet
            // 
            this.btnSet.AccessibleDescription = "";
            this.btnSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonText = "#설정";
            this.btnSet.ButtonTextColor = System.Drawing.Color.White;
            this.btnSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSet.Location = new System.Drawing.Point(852, 5);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(90, 25);
            this.btnSet.TabIndex = 48;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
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
            this.btnPrint.Location = new System.Drawing.Point(756, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 25);
            this.btnPrint.TabIndex = 47;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSave
            // 
            this.btnSave.AccessibleDescription = "";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSave.Location = new System.Drawing.Point(756, 36);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 49;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(38, 672);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(13, 12);
            this.lblStatus.TabIndex = 52;
            this.lblStatus.Text = "..";
            // 
            // pnlTop
            // 
            this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTop.AutoScroll = true;
            this.pnlTop.Controls.Add(this.lblBranch);
            this.pnlTop.Controls.Add(this.cbbDept);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.cbbBranch);
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.grbPeriod);
            this.pnlTop.Controls.Add(this.btnSet);
            this.pnlTop.Controls.Add(this.lblDept);
            this.pnlTop.Controls.Add(this.btnPrint);
            this.pnlTop.Controls.Add(this.btnReset);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.cbbWeek);
            this.pnlTop.Controls.Add(this.lblWeek);
            this.pnlTop.Location = new System.Drawing.Point(40, 124);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(945, 65);
            this.pnlTop.TabIndex = 53;
            // 
            // SearchPeriodSummaryFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "집계 처리한 결과를 기간별로 조회 합니다. 조회된 내용을 파일로 저장, 인쇄 할 수 있습니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(944, 65);
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lsvResult);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "SearchPeriodSummaryFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchPeriodSummary";
            this.Controls.SetChildIndex(this.lsvResult, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.grbPeriod.ResumeLayout(false);
            this.ctmPrint.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ComboBoxEx cbbBranch;
        private unis.controls.ComboBoxEx cbbDept;
        private System.Windows.Forms.GroupBox grbPeriod;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private unis.controls.ListViewEx lsvResult;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem ctmPreview;
        private System.Windows.Forms.ToolStripMenuItem ctmPageSetup;
        private System.Windows.Forms.ToolStripMenuItem ctmPagePrint;
        private unis.controls.ComboBoxEx cbbWeek;
        private System.Windows.Forms.Label lblWeek;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnSet;
        private unis.controls.ColorButton btnPrint;
        private unis.controls.ColorButton btnSave;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlTop;

    }
}