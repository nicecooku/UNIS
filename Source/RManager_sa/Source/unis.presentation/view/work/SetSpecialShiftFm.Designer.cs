namespace unis.presentation.view.work
{
    partial class SetSpecialShiftFm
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
            this.btnReset = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnSaveFile = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.cbbDept = new unis.controls.ComboBoxEx();
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.txtPeriod = new unis.controls.TextBoxEx();
            this.lsvResult = new unis.controls.ListViewEx();
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_branch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dept = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_tna = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPagePrint = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.ctmPrint.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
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
            this.btnReset.Location = new System.Drawing.Point(720, 41);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(30, 20);
            this.btnReset.TabIndex = 0;
            this.btnReset.Visible = false;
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
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonText = "#인쇄";
            this.btnPrint.ButtonTextColor = System.Drawing.Color.White;
            this.btnPrint.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(852, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 25);
            this.btnPrint.TabIndex = 0;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonText = "#파일 저장";
            this.btnSaveFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSaveFile.ForeColor = System.Drawing.Color.White;
            this.btnSaveFile.Location = new System.Drawing.Point(756, 36);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(90, 25);
            this.btnSaveFile.TabIndex = 0;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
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
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(5, 40);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(63, 12);
            this.lblDept.TabIndex = 0;
            this.lblDept.Text = "#소속 부서";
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
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(343, 22);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(98, 21);
            this.dtpStart.TabIndex = 1;
            // 
            // cbbDept
            // 
            this.cbbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbDept.FormattingEnabled = true;
            this.cbbDept.Location = new System.Drawing.Point(95, 36);
            this.cbbDept.Name = "cbbDept";
            this.cbbDept.Size = new System.Drawing.Size(170, 20);
            this.cbbDept.TabIndex = 0;
            // 
            // cbbBranch
            // 
            this.cbbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(95, 10);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(170, 20);
            this.cbbBranch.TabIndex = 0;
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(282, 26);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(47, 12);
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "#시작일";
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(456, 26);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(63, 12);
            this.lblPeriod.TabIndex = 0;
            this.lblPeriod.Text = "#기간 지정";
            // 
            // txtPeriod
            // 
            this.txtPeriod.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPeriod.ExceptChar = null;
            this.txtPeriod.Location = new System.Drawing.Point(539, 22);
            this.txtPeriod.MaxLength = 3;
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.Size = new System.Drawing.Size(57, 21);
            this.txtPeriod.TabIndex = 1;
            this.txtPeriod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPeriod.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPeriod.WaterMarkContensText = "";
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_branch,
            this.col_dept,
            this.col_tna});
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.FullRowSelect = true;
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(222)))), ((int)(((byte)(222)))));
            this.lsvResult.Location = new System.Drawing.Point(40, 192);
            this.lsvResult.Message = null;
            this.lsvResult.MultiSelect = false;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(944, 479);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 0;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // col_id
            // 
            this.col_id.Text = "#id";
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 100;
            // 
            // col_unique
            // 
            this.col_unique.Text = "#unique";
            this.col_unique.Width = 100;
            // 
            // col_branch
            // 
            this.col_branch.Text = "#branch";
            this.col_branch.Width = 100;
            // 
            // col_dept
            // 
            this.col_dept.Text = "#department";
            this.col_dept.Width = 100;
            // 
            // col_tna
            // 
            this.col_tna.Text = "#tna";
            this.col_tna.Width = 100;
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
            // pnlTop
            // 
            this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTop.AutoScroll = true;
            this.pnlTop.Controls.Add(this.lblBranch);
            this.pnlTop.Controls.Add(this.cbbBranch);
            this.pnlTop.Controls.Add(this.txtPeriod);
            this.pnlTop.Controls.Add(this.cbbDept);
            this.pnlTop.Controls.Add(this.lblPeriod);
            this.pnlTop.Controls.Add(this.lblDept);
            this.pnlTop.Controls.Add(this.dtpStart);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Controls.Add(this.lblStartDate);
            this.pnlTop.Controls.Add(this.btnSaveFile);
            this.pnlTop.Controls.Add(this.btnReset);
            this.pnlTop.Controls.Add(this.btnPrint);
            this.pnlTop.Controls.Add(this.btnClose);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Location = new System.Drawing.Point(40, 124);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(945, 65);
            this.pnlTop.TabIndex = 9;
            // 
            // SetSpecialShiftFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(944, 65);
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lsvResult);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "SetSpecialShiftFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetSpecialShiftFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetSpecialShiftFm_FormClosing);
            this.Load += new System.EventHandler(this.SetSpecialShiftFm_Load);
            this.Controls.SetChildIndex(this.lsvResult, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.ctmPrint.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private controls.ColorButton btnReset;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnSearch;
        private controls.ColorButton btnPrint;
        private controls.ColorButton btnSaveFile;
        private controls.ColorButton btnSave;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private unis.controls.ComboBoxEx cbbDept;
        private unis.controls.ComboBoxEx cbbBranch;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblPeriod;
        private controls.TextBoxEx txtPeriod;
        private controls.ListViewEx lsvResult;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem ctmPreview;
        private System.Windows.Forms.ToolStripMenuItem ctmPageSetup;
        private System.Windows.Forms.ToolStripMenuItem ctmPagePrint;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_branch;
        private System.Windows.Forms.ColumnHeader col_dept;
        private System.Windows.Forms.ColumnHeader col_tna;
        private System.Windows.Forms.Panel pnlTop;
    }
}