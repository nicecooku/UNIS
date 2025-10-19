namespace unis.presentation.view.menu
{
    partial class ucLogAuthLog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucLogAuthLog));
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.cbbTarget = new System.Windows.Forms.ComboBox();
            this.cbbKey = new System.Windows.Forms.ComboBox();
            this.cbbResult = new System.Windows.Forms.ComboBox();
            this.cbbMode = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblFind = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.imgListLog = new System.Windows.Forms.ImageList(this.components);
            this.lsvData = new unis.controls.ListViewEx();
            this.col_recFile = new System.Windows.Forms.ColumnHeader();
            this.col_time = new System.Windows.Forms.ColumnHeader();
            this.col_terminal = new System.Windows.Forms.ColumnHeader();
            this.col_userID = new System.Windows.Forms.ColumnHeader();
            this.col_userName = new System.Windows.Forms.ColumnHeader();
            this.col_uniqueID = new System.Windows.Forms.ColumnHeader();
            this.col_class = new System.Windows.Forms.ColumnHeader();
            this.col_mode = new System.Windows.Forms.ColumnHeader();
            this.col_type = new System.Windows.Forms.ColumnHeader();
            this.col_result = new System.Windows.Forms.ColumnHeader();
            this.col_property = new System.Windows.Forms.ColumnHeader();
            this.col_extDevice = new System.Windows.Forms.ColumnHeader();
            this.btnPrint = new unis.controls.RibbonButton();
            this.btnSave = new unis.controls.RibbonButton();
            this.btnDelete = new unis.controls.RibbonButton();
            this.btnSearch = new unis.controls.RibbonButton();
            this.ctmPrint.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartDate.Location = new System.Drawing.Point(91, 3);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.ShowCheckBox = true;
            this.dtpStartDate.Size = new System.Drawing.Size(147, 21);
            this.dtpStartDate.TabIndex = 0;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndDate.Location = new System.Drawing.Point(262, 3);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.ShowCheckBox = true;
            this.dtpEndDate.Size = new System.Drawing.Size(147, 21);
            this.dtpEndDate.TabIndex = 0;
            // 
            // cbbTarget
            // 
            this.cbbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTarget.FormattingEnabled = true;
            this.cbbTarget.Location = new System.Drawing.Point(91, 30);
            this.cbbTarget.Name = "cbbTarget";
            this.cbbTarget.Size = new System.Drawing.Size(130, 20);
            this.cbbTarget.TabIndex = 1;
            this.cbbTarget.SelectedIndexChanged += new System.EventHandler(this.cbbTarget_SelectedIndexChanged);
            // 
            // cbbKey
            // 
            this.cbbKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbKey.FormattingEnabled = true;
            this.cbbKey.Location = new System.Drawing.Point(331, 30);
            this.cbbKey.Name = "cbbKey";
            this.cbbKey.Size = new System.Drawing.Size(130, 20);
            this.cbbKey.TabIndex = 1;
            // 
            // cbbResult
            // 
            this.cbbResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbResult.FormattingEnabled = true;
            this.cbbResult.Location = new System.Drawing.Point(91, 56);
            this.cbbResult.Name = "cbbResult";
            this.cbbResult.Size = new System.Drawing.Size(130, 20);
            this.cbbResult.TabIndex = 1;
            // 
            // cbbMode
            // 
            this.cbbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMode.FormattingEnabled = true;
            this.cbbMode.Location = new System.Drawing.Point(331, 56);
            this.cbbMode.Name = "cbbMode";
            this.cbbMode.Size = new System.Drawing.Size(130, 20);
            this.cbbMode.TabIndex = 1;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(13, 11);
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
            this.lblFromTo.Location = new System.Drawing.Point(242, 9);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 2;
            this.lblFromTo.Text = "~";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Location = new System.Drawing.Point(231, 34);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(59, 12);
            this.lblDetail.TabIndex = 2;
            this.lblDetail.Text = "#세부지정";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(231, 60);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(35, 12);
            this.lblMode.TabIndex = 2;
            this.lblMode.Text = "#모드";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(470, 34);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 2;
            this.lblFind.Text = "#검색";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(512, 30);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(77, 21);
            this.textBox1.TabIndex = 5;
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
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_recFile,
            this.col_time,
            this.col_terminal,
            this.col_userID,
            this.col_userName,
            this.col_uniqueID,
            this.col_class,
            this.col_mode,
            this.col_type,
            this.col_result,
            this.col_property,
            this.col_extDevice});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.White;
            this.lsvData.Location = new System.Drawing.Point(5, 92);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(792, 405);
            this.lsvData.SmallImageList = this.imgListLog;
            this.lsvData.SortList = false;
            this.lsvData.TabIndex = 4;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            this.lsvData.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsvData_MouseClick);
            // 
            // col_recFile
            // 
            this.col_recFile.Text = "#";
            this.col_recFile.Width = 30;
            // 
            // col_time
            // 
            this.col_time.Text = "#발생 시각";
            this.col_time.Width = 100;
            // 
            // col_terminal
            // 
            this.col_terminal.Text = "#단말기 ID";
            this.col_terminal.Width = 100;
            // 
            // col_userID
            // 
            this.col_userID.Text = "#사용자 ID";
            this.col_userID.Width = 100;
            // 
            // col_userName
            // 
            this.col_userName.Text = "#이름";
            this.col_userName.Width = 100;
            // 
            // col_uniqueID
            // 
            this.col_uniqueID.Text = "#사원번호";
            this.col_uniqueID.Width = 100;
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
            // col_result
            // 
            this.col_result.Text = "#결과";
            // 
            // col_property
            // 
            this.col_property.Text = "#속성";
            // 
            // col_extDevice
            // 
            this.col_extDevice.Text = "#외부 장비";
            // 
            // btnPrint
            // 
            this.btnPrint.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.ColorBase = System.Drawing.Color.Silver;
            this.btnPrint.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnPrint.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnPrint.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnPrint.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPrint.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnPrint.FadingSpeed = 35;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnPrint.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnPrint.ImageOffset = 0;
            this.btnPrint.IsPressed = false;
            this.btnPrint.KeepPress = false;
            this.btnPrint.Location = new System.Drawing.Point(695, 40);
            this.btnPrint.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnPrint.MenuPos = new System.Drawing.Point(0, 0);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Radius = 6;
            this.btnPrint.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnPrint.Size = new System.Drawing.Size(92, 23);
            this.btnPrint.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnPrint.SplitDistance = 0;
            this.btnPrint.TabIndex = 3;
            this.btnPrint.Text = "#인쇄";
            this.btnPrint.Title = "";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSave
            // 
            this.btnSave.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.ColorBase = System.Drawing.Color.Silver;
            this.btnSave.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnSave.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnSave.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnSave.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSave.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnSave.FadingSpeed = 35;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnSave.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnSave.ImageOffset = 0;
            this.btnSave.IsPressed = false;
            this.btnSave.KeepPress = false;
            this.btnSave.Location = new System.Drawing.Point(597, 40);
            this.btnSave.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnSave.MenuPos = new System.Drawing.Point(0, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Radius = 6;
            this.btnSave.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnSave.Size = new System.Drawing.Size(92, 23);
            this.btnSave.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnSave.SplitDistance = 0;
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "#저장";
            this.btnSave.Title = "";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.ColorBase = System.Drawing.Color.Silver;
            this.btnDelete.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnDelete.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnDelete.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnDelete.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDelete.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnDelete.FadingSpeed = 35;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnDelete.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnDelete.ImageOffset = 0;
            this.btnDelete.IsPressed = false;
            this.btnDelete.KeepPress = false;
            this.btnDelete.Location = new System.Drawing.Point(695, 11);
            this.btnDelete.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDelete.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Radius = 6;
            this.btnDelete.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDelete.Size = new System.Drawing.Size(92, 23);
            this.btnDelete.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDelete.SplitDistance = 0;
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "#삭제";
            this.btnDelete.Title = "";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnSearch.ColorBase = System.Drawing.Color.Silver;
            this.btnSearch.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnSearch.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnSearch.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnSearch.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSearch.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnSearch.FadingSpeed = 35;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnSearch.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnSearch.ImageOffset = 0;
            this.btnSearch.IsPressed = false;
            this.btnSearch.KeepPress = false;
            this.btnSearch.Location = new System.Drawing.Point(597, 11);
            this.btnSearch.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnSearch.MenuPos = new System.Drawing.Point(0, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Radius = 6;
            this.btnSearch.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnSearch.Size = new System.Drawing.Size(92, 23);
            this.btnSearch.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnSearch.SplitDistance = 0;
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "#조회";
            this.btnSearch.Title = "";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // ucLogAuthLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSearch);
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
            this.Name = "ucLogAuthLog";
            this.Size = new System.Drawing.Size(800, 500);
            this.ctmPrint.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.ComboBox cbbTarget;
        private System.Windows.Forms.ComboBox cbbKey;
        private System.Windows.Forms.ComboBox cbbResult;
        private System.Windows.Forms.ComboBox cbbMode;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblFind;
        private unis.controls.RibbonButton btnSearch;
        private unis.controls.RibbonButton btnDelete;
        private unis.controls.RibbonButton btnSave;
        private unis.controls.RibbonButton btnPrint;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ColumnHeader col_recFile;
        private System.Windows.Forms.ColumnHeader col_time;
        private System.Windows.Forms.ColumnHeader col_terminal;
        private System.Windows.Forms.ColumnHeader col_userID;
        private System.Windows.Forms.ColumnHeader col_userName;
        private System.Windows.Forms.ColumnHeader col_uniqueID;
        private System.Windows.Forms.ColumnHeader col_class;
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
    }
}
