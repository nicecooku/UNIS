namespace unis.presentation.view.menu
{
    partial class ucLogAuthResult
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucLogAuthResult));
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.cbbTarget = new System.Windows.Forms.ComboBox();
            this.cbbKey = new unis.controls.ComboBoxEx();
            this.cbbResult = new System.Windows.Forms.ComboBox();
            this.cbbMode = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblFind = new System.Windows.Forms.Label();
            this.txtDetailFind = new System.Windows.Forms.TextBox();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.imgListLog = new System.Windows.Forms.ImageList(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.btnUploadLogToTerminal = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_terminal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_userID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_userName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_uniqueID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_site = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_class = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_mode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_cardNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_property = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_extDevice = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_coordinate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSaveEx = new unis.controls.ColorButton();
            this.ctmPrint.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartDate.Location = new System.Drawing.Point(91, 4);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.ShowCheckBox = true;
            this.dtpStartDate.Size = new System.Drawing.Size(161, 21);
            this.dtpStartDate.TabIndex = 0;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndDate.Location = new System.Drawing.Point(278, 4);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.ShowCheckBox = true;
            this.dtpEndDate.Size = new System.Drawing.Size(161, 21);
            this.dtpEndDate.TabIndex = 0;
            // 
            // cbbTarget
            // 
            this.cbbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTarget.FormattingEnabled = true;
            this.cbbTarget.Location = new System.Drawing.Point(91, 29);
            this.cbbTarget.Name = "cbbTarget";
            this.cbbTarget.Size = new System.Drawing.Size(130, 20);
            this.cbbTarget.TabIndex = 1;
            this.cbbTarget.SelectedIndexChanged += new System.EventHandler(this.cbbTarget_SelectedIndexChanged);
            // 
            // cbbKey
            // 
            this.cbbKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbKey.FormattingEnabled = true;
            this.cbbKey.Location = new System.Drawing.Point(331, 29);
            this.cbbKey.Name = "cbbKey";
            this.cbbKey.Size = new System.Drawing.Size(130, 20);
            this.cbbKey.TabIndex = 1;
            this.cbbKey.SelectedIndexChanged += new System.EventHandler(this.cbbKey_SelectedIndexChanged);
            // 
            // cbbResult
            // 
            this.cbbResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbResult.FormattingEnabled = true;
            this.cbbResult.Location = new System.Drawing.Point(91, 55);
            this.cbbResult.Name = "cbbResult";
            this.cbbResult.Size = new System.Drawing.Size(130, 20);
            this.cbbResult.TabIndex = 1;
            this.cbbResult.SelectedIndexChanged += new System.EventHandler(this.cbbResult_SelectedIndexChanged);
            // 
            // cbbMode
            // 
            this.cbbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMode.FormattingEnabled = true;
            this.cbbMode.Location = new System.Drawing.Point(331, 55);
            this.cbbMode.Name = "cbbMode";
            this.cbbMode.Size = new System.Drawing.Size(130, 20);
            this.cbbMode.TabIndex = 1;
            this.cbbMode.SelectedIndexChanged += new System.EventHandler(this.cbbMode_SelectedIndexChanged);
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(13, 8);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(63, 12);
            this.lblPeriod.TabIndex = 2;
            this.lblPeriod.Text = "#기간 지정";
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.Location = new System.Drawing.Point(13, 33);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(63, 12);
            this.lblCondition.TabIndex = 2;
            this.lblCondition.Text = "#조건 지정";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(13, 59);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(35, 12);
            this.lblResult.TabIndex = 2;
            this.lblResult.Text = "#결과";
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(258, 8);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 2;
            this.lblFromTo.Text = "~";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Location = new System.Drawing.Point(231, 33);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(59, 12);
            this.lblDetail.TabIndex = 2;
            this.lblDetail.Text = "#세부지정";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(231, 59);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(35, 12);
            this.lblMode.TabIndex = 2;
            this.lblMode.Text = "#모드";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(470, 33);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 2;
            this.lblFind.Text = "#검색";
            // 
            // txtDetailFind
            // 
            this.txtDetailFind.Location = new System.Drawing.Point(512, 29);
            this.txtDetailFind.MaxLength = 30;
            this.txtDetailFind.Name = "txtDetailFind";
            this.txtDetailFind.Size = new System.Drawing.Size(77, 21);
            this.txtDetailFind.TabIndex = 5;
            this.txtDetailFind.TextChanged += new System.EventHandler(this.txtDetailFind_TextChanged);
            // 
            // ctmPrint
            // 
            this.ctmPrint.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPreview,
            this.mnuPageSetup,
            this.mnuPrint});
            this.ctmPrint.Name = "contextMenuStrip1";
            this.ctmPrint.Size = new System.Drawing.Size(132, 70);
            // 
            // mnuPreview
            // 
            this.mnuPreview.Image = global::unis.presentation.Properties.Resources.page_preview;
            this.mnuPreview.Name = "mnuPreview";
            this.mnuPreview.Size = new System.Drawing.Size(131, 22);
            this.mnuPreview.Text = "Pre&View";
            this.mnuPreview.Click += new System.EventHandler(this.mnuPreview_Click);
            // 
            // mnuPageSetup
            // 
            this.mnuPageSetup.Image = global::unis.presentation.Properties.Resources.page_setup;
            this.mnuPageSetup.Name = "mnuPageSetup";
            this.mnuPageSetup.Size = new System.Drawing.Size(131, 22);
            this.mnuPageSetup.Text = "Page&Setup";
            this.mnuPageSetup.Click += new System.EventHandler(this.mnuPageSetup_Click);
            // 
            // mnuPrint
            // 
            this.mnuPrint.Image = global::unis.presentation.Properties.Resources.printer;
            this.mnuPrint.Name = "mnuPrint";
            this.mnuPrint.Size = new System.Drawing.Size(131, 22);
            this.mnuPrint.Text = "&Print";
            this.mnuPrint.Click += new System.EventHandler(this.mnuPrint_Click);
            // 
            // imgListLog
            // 
            this.imgListLog.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgListLog.ImageStream")));
            this.imgListLog.TransparentColor = System.Drawing.Color.Transparent;
            this.imgListLog.Images.SetKeyName(0, "tnl_came.ico");
            this.imgListLog.Images.SetKeyName(1, "date.png");
            // 
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 5000;
            this.toolTip.InitialDelay = 100;
            this.toolTip.ReshowDelay = 100;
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
            this.btnUploadLogToTerminal.Location = new System.Drawing.Point(787, 476);
            this.btnUploadLogToTerminal.Name = "btnUploadLogToTerminal";
            this.btnUploadLogToTerminal.Size = new System.Drawing.Size(148, 25);
            this.btnUploadLogToTerminal.TabIndex = 53;
            this.btnUploadLogToTerminal.Click += new System.EventHandler(this.btnUploadLogToTerminal_Click);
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
            this.btnSearch.Location = new System.Drawing.Point(653, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 42;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnPrint.Location = new System.Drawing.Point(845, 8);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 25);
            this.btnPrint.TabIndex = 41;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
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
            this.btnDelete.Location = new System.Drawing.Point(845, 39);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.btnSave.Location = new System.Drawing.Point(749, 8);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.TabIndex = 41;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.CheckBoxes = true;
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_date,
            this.col_time,
            this.col_terminal,
            this.col_userID,
            this.col_userName,
            this.col_uniqueID,
            this.col_site,
            this.col_class,
            this.col_mode,
            this.col_type,
            this.col_cardNo,
            this.col_result,
            this.col_property,
            this.col_extDevice,
            this.col_coordinate});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvData.HideSelection = false;
            this.lsvData.Location = new System.Drawing.Point(3, 92);
            this.lsvData.Message = "There are no items to show in this view";
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(932, 382);
            this.lsvData.SmallImageList = this.imgListLog;
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 4;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.SelectedIndexChanged += new System.EventHandler(this.lsvData_SelectedIndexChanged);
            this.lsvData.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvData_MouseClick);
            this.lsvData.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvData_MouseDoubleClick);
            // 
            // col_check
            // 
            this.col_check.Text = "#Check";
            this.col_check.Width = 50;
            // 
            // col_date
            // 
            this.col_date.Text = "#발생 일자";
            this.col_date.Width = 90;
            // 
            // col_time
            // 
            this.col_time.Text = "#발생 시각";
            this.col_time.Width = 90;
            // 
            // col_terminal
            // 
            this.col_terminal.Text = "#단말기 ID";
            this.col_terminal.Width = 150;
            // 
            // col_userID
            // 
            this.col_userID.Text = "#사용자 ID";
            this.col_userID.Width = 80;
            // 
            // col_userName
            // 
            this.col_userName.Text = "#이름";
            this.col_userName.Width = 100;
            // 
            // col_uniqueID
            // 
            this.col_uniqueID.Text = "#사원번호";
            this.col_uniqueID.Width = 80;
            // 
            // col_site
            // 
            this.col_site.Text = "#사업장";
            this.col_site.Width = 150;
            // 
            // col_class
            // 
            this.col_class.Text = "#구분";
            // 
            // col_mode
            // 
            this.col_mode.Text = "#모드";
            // 
            // col_type
            // 
            this.col_type.Text = "#타입";
            // 
            // col_cardNo
            // 
            this.col_cardNo.Text = "#카드번호";
            this.col_cardNo.Width = 80;
            // 
            // col_result
            // 
            this.col_result.Text = "#결과";
            this.col_result.Width = 120;
            // 
            // col_property
            // 
            this.col_property.Text = "#속성";
            // 
            // col_extDevice
            // 
            this.col_extDevice.Text = "#외부 장비";
            this.col_extDevice.Width = 120;
            // 
            // col_coordinate
            // 
            this.col_coordinate.Text = "#위성좌표";
            this.col_coordinate.Width = 100;
            // 
            // btnSaveEx
            // 
            this.btnSaveEx.AccessibleDescription = "";
            this.btnSaveEx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveEx.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveEx.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveEx.ButtonText = "#저장";
            this.btnSaveEx.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveEx.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSaveEx.Location = new System.Drawing.Point(749, 39);
            this.btnSaveEx.Name = "btnSaveEx";
            this.btnSaveEx.Size = new System.Drawing.Size(90, 25);
            this.btnSaveEx.TabIndex = 41;
            this.btnSaveEx.Click += new System.EventHandler(this.btnSaveEx_Click);
            // 
            // ucLogAuthResult
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnUploadLogToTerminal);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSaveEx);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtDetailFind);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblFind);
            this.Controls.Add(this.lblDetail);
            this.Controls.Add(this.lblCondition);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.cbbMode);
            this.Controls.Add(this.cbbResult);
            this.Controls.Add(this.cbbKey);
            this.Controls.Add(this.cbbTarget);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Name = "ucLogAuthResult";
            this.Size = new System.Drawing.Size(940, 500);
            this.ctmPrint.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.ComboBox cbbTarget;
        private unis.controls.ComboBoxEx cbbKey;
        private System.Windows.Forms.ComboBox cbbResult;
        private System.Windows.Forms.ComboBox cbbMode;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.TextBox txtDetailFind;
        private System.Windows.Forms.ColumnHeader col_time;
        private System.Windows.Forms.ColumnHeader col_terminal;
        private System.Windows.Forms.ColumnHeader col_userID;
        private System.Windows.Forms.ColumnHeader col_userName;
        private System.Windows.Forms.ColumnHeader col_uniqueID;
        private System.Windows.Forms.ColumnHeader col_class;
        private System.Windows.Forms.ColumnHeader col_site;
        private System.Windows.Forms.ColumnHeader col_mode;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.ColumnHeader col_result;
        private System.Windows.Forms.ColumnHeader col_property;
        private System.Windows.Forms.ColumnHeader col_extDevice;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem mnuPreview;
        private System.Windows.Forms.ToolStripMenuItem mnuPageSetup;
        private System.Windows.Forms.ToolStripMenuItem mnuPrint;
        private System.Windows.Forms.ImageList imgListLog;
        private System.Windows.Forms.ToolTip toolTip;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnSave;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnPrint;
        private controls.ColorButton btnUploadLogToTerminal;
        private System.Windows.Forms.ColumnHeader col_coordinate;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_date;
        private controls.ColorButton btnSaveEx;
        private System.Windows.Forms.ColumnHeader col_cardNo;
    }
}
