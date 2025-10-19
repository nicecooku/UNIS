namespace unis.presentation.view.work
{
    partial class ucOutputStateAbsent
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
            this.grbPeriod = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctmPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.ctmPagePrint = new System.Windows.Forms.ToolStripMenuItem();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnSet = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.lsvResult = new unis.controls.ListViewEx();
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.cbbDept = new unis.controls.ComboBoxEx();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.grbPeriod.SuspendLayout();
            this.ctmPrint.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbPeriod
            // 
            this.grbPeriod.Controls.Add(this.label1);
            this.grbPeriod.Controls.Add(this.dtpEnd);
            this.grbPeriod.Controls.Add(this.dtpStart);
            this.grbPeriod.Location = new System.Drawing.Point(292, 10);
            this.grbPeriod.Name = "grbPeriod";
            this.grbPeriod.Size = new System.Drawing.Size(240, 50);
            this.grbPeriod.TabIndex = 9;
            this.grbPeriod.TabStop = false;
            this.grbPeriod.Text = "#조회 기간 지정";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(111, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 12);
            this.label1.TabIndex = 11;
            this.label1.Text = "~";
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(127, 20);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(100, 21);
            this.dtpEnd.TabIndex = 10;
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(6, 20);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(100, 21);
            this.dtpStart.TabIndex = 10;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(11, 16);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 12);
            this.lblBranch.TabIndex = 13;
            this.lblBranch.Text = "#사업장";
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(11, 38);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(59, 12);
            this.lblDept.TabIndex = 13;
            this.lblDept.Text = "#소속부서";
            // 
            // btnReset
            // 
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReset.Font = new System.Drawing.Font("굴림", 7F);
            this.btnReset.Location = new System.Drawing.Point(744, 40);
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
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(588, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 60;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnSet.Location = new System.Drawing.Point(780, 5);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(90, 25);
            this.btnSet.TabIndex = 58;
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
            this.btnPrint.Location = new System.Drawing.Point(684, 5);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 25);
            this.btnPrint.TabIndex = 57;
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
            this.btnSave.Location = new System.Drawing.Point(780, 36);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 59;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lsvResult.Location = new System.Drawing.Point(12, 72);
            this.lsvResult.Message = null;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(878, 460);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 12;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // cbbBranch
            // 
            this.cbbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(101, 10);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(170, 20);
            this.cbbBranch.TabIndex = 8;
            // 
            // cbbDept
            // 
            this.cbbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDept.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbDept.FormattingEnabled = true;
            this.cbbDept.Location = new System.Drawing.Point(101, 36);
            this.cbbDept.Name = "cbbDept";
            this.cbbDept.Size = new System.Drawing.Size(170, 20);
            this.cbbDept.TabIndex = 8;
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(10, 65);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(913, 0);
            this.panel1.TabIndex = 61;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 535);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 12);
            this.lblStatus.TabIndex = 62;
            this.lblStatus.Text = "[Status]";
            // 
            // pnlTop
            // 
            this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTop.AutoScroll = true;
            this.pnlTop.Controls.Add(this.cbbBranch);
            this.pnlTop.Controls.Add(this.cbbDept);
            this.pnlTop.Controls.Add(this.grbPeriod);
            this.pnlTop.Controls.Add(this.lblBranch);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.lblDept);
            this.pnlTop.Controls.Add(this.btnSet);
            this.pnlTop.Controls.Add(this.btnReset);
            this.pnlTop.Controls.Add(this.btnPrint);
            this.pnlTop.Controls.Add(this.btnSave);
            this.pnlTop.Location = new System.Drawing.Point(12, 3);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(878, 65);
            this.pnlTop.TabIndex = 63;
            // 
            // ucOutputStateAbsent
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lsvResult);
            this.Name = "ucOutputStateAbsent";
            this.Size = new System.Drawing.Size(900, 550);
            this.grbPeriod.ResumeLayout(false);
            this.grbPeriod.PerformLayout();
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
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private unis.controls.ListViewEx lsvResult;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem ctmPreview;
        private System.Windows.Forms.ToolStripMenuItem ctmPageSetup;
        private System.Windows.Forms.ToolStripMenuItem ctmPagePrint;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnSet;
        private unis.controls.ColorButton btnPrint;
        private unis.controls.ColorButton btnSave;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlTop;

    }
}