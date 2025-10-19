namespace unis.presentation.view.menu
{
    partial class InOutBoardFm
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
            this.splitContainer_main = new System.Windows.Forms.SplitContainer();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.pnlMoveTrackMain = new System.Windows.Forms.Panel();
            this.btnImgSave = new System.Windows.Forms.PictureBox();
            this.lblDuress = new System.Windows.Forms.Label();
            this.lblSoftPass = new System.Windows.Forms.Label();
            this.lblSucess = new System.Windows.Forms.Label();
            this.pnlDuress = new System.Windows.Forms.Panel();
            this.pnlSoftPass = new System.Windows.Forms.Panel();
            this.pnlSuccess = new System.Windows.Forms.Panel();
            this.pnlMoveTrack = new System.Windows.Forms.Panel();
            this.btnSearch = new unis.controls.ColorButton();
            this.pnlYoil = new System.Windows.Forms.Panel();
            this.btnNextYoil = new unis.controls.PictureBoxEx();
            this.lblYear = new System.Windows.Forms.Label();
            this.btnPrevYoil = new unis.controls.PictureBoxEx();
            this.lsvAntiCode = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_count = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblMoveTrack = new System.Windows.Forms.Label();
            this.lblAnti = new System.Windows.Forms.Label();
            this.btnPrint = new unis.controls.ColorButton();
            this.btnSave = new unis.controls.ColorButton();
            this.btnFind = new unis.controls.ColorButton();
            this.lsvUsers = new unis.controls.ListViewEx();
            this.col_usrCheck = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_usrID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_usrName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_usrUnique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_location = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_usrBranch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_usrAccGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblUsers = new System.Windows.Forms.Label();
            this.ctmPrint = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuPreview = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPageSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPrint = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer_main.Panel1.SuspendLayout();
            this.splitContainer_main.Panel2.SuspendLayout();
            this.splitContainer_main.SuspendLayout();
            this.pnlMoveTrackMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnImgSave)).BeginInit();
            this.pnlYoil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnNextYoil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevYoil)).BeginInit();
            this.ctmPrint.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer_main
            // 
            this.splitContainer_main.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer_main.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.splitContainer_main.Location = new System.Drawing.Point(36, 123);
            this.splitContainer_main.Name = "splitContainer_main";
            this.splitContainer_main.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer_main.Panel1
            // 
            this.splitContainer_main.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.splitContainer_main.Panel1.Controls.Add(this.monthCalendar1);
            this.splitContainer_main.Panel1.Controls.Add(this.pnlMoveTrackMain);
            this.splitContainer_main.Panel1.Controls.Add(this.btnSearch);
            this.splitContainer_main.Panel1.Controls.Add(this.pnlYoil);
            this.splitContainer_main.Panel1.Controls.Add(this.lsvAntiCode);
            this.splitContainer_main.Panel1.Controls.Add(this.lblMoveTrack);
            this.splitContainer_main.Panel1.Controls.Add(this.lblAnti);
            // 
            // splitContainer_main.Panel2
            // 
            this.splitContainer_main.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.splitContainer_main.Panel2.Controls.Add(this.btnPrint);
            this.splitContainer_main.Panel2.Controls.Add(this.btnSave);
            this.splitContainer_main.Panel2.Controls.Add(this.btnFind);
            this.splitContainer_main.Panel2.Controls.Add(this.lsvUsers);
            this.splitContainer_main.Panel2.Controls.Add(this.lblUsers);
            this.splitContainer_main.Size = new System.Drawing.Size(820, 560);
            this.splitContainer_main.SplitterDistance = 270;
            this.splitContainer_main.TabIndex = 0;
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.monthCalendar1.Location = new System.Drawing.Point(565, 38);
            this.monthCalendar1.MaxSelectionCount = 1;
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 1;
            this.monthCalendar1.Visible = false;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // pnlMoveTrackMain
            // 
            this.pnlMoveTrackMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMoveTrackMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(129)))), ((int)(((byte)(129)))));
            this.pnlMoveTrackMain.Controls.Add(this.btnImgSave);
            this.pnlMoveTrackMain.Controls.Add(this.lblDuress);
            this.pnlMoveTrackMain.Controls.Add(this.lblSoftPass);
            this.pnlMoveTrackMain.Controls.Add(this.lblSucess);
            this.pnlMoveTrackMain.Controls.Add(this.pnlDuress);
            this.pnlMoveTrackMain.Controls.Add(this.pnlSoftPass);
            this.pnlMoveTrackMain.Controls.Add(this.pnlSuccess);
            this.pnlMoveTrackMain.Controls.Add(this.pnlMoveTrack);
            this.pnlMoveTrackMain.Location = new System.Drawing.Point(351, 40);
            this.pnlMoveTrackMain.Name = "pnlMoveTrackMain";
            this.pnlMoveTrackMain.Size = new System.Drawing.Size(457, 223);
            this.pnlMoveTrackMain.TabIndex = 19;
            // 
            // btnImgSave
            // 
            this.btnImgSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImgSave.BackColor = System.Drawing.Color.Transparent;
            this.btnImgSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImgSave.Image = global::unis.presentation.Properties.Resources.FloppyDisk;
            this.btnImgSave.Location = new System.Drawing.Point(434, 3);
            this.btnImgSave.Name = "btnImgSave";
            this.btnImgSave.Size = new System.Drawing.Size(20, 20);
            this.btnImgSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnImgSave.TabIndex = 34;
            this.btnImgSave.TabStop = false;
            this.btnImgSave.Click += new System.EventHandler(this.btnImgSave_Click);
            // 
            // lblDuress
            // 
            this.lblDuress.AutoSize = true;
            this.lblDuress.Location = new System.Drawing.Point(242, 8);
            this.lblDuress.Name = "lblDuress";
            this.lblDuress.Size = new System.Drawing.Size(35, 12);
            this.lblDuress.TabIndex = 9;
            this.lblDuress.Text = "#협박";
            // 
            // lblSoftPass
            // 
            this.lblSoftPass.AutoSize = true;
            this.lblSoftPass.Location = new System.Drawing.Point(120, 8);
            this.lblSoftPass.Name = "lblSoftPass";
            this.lblSoftPass.Size = new System.Drawing.Size(83, 12);
            this.lblSoftPass.TabIndex = 9;
            this.lblSoftPass.Text = "#소프트패스백";
            // 
            // lblSucess
            // 
            this.lblSucess.AutoSize = true;
            this.lblSucess.Location = new System.Drawing.Point(30, 8);
            this.lblSucess.Name = "lblSucess";
            this.lblSucess.Size = new System.Drawing.Size(35, 12);
            this.lblSucess.TabIndex = 9;
            this.lblSucess.Text = "#성공";
            // 
            // pnlDuress
            // 
            this.pnlDuress.BackColor = System.Drawing.Color.IndianRed;
            this.pnlDuress.Location = new System.Drawing.Point(221, 6);
            this.pnlDuress.Name = "pnlDuress";
            this.pnlDuress.Size = new System.Drawing.Size(15, 15);
            this.pnlDuress.TabIndex = 8;
            // 
            // pnlSoftPass
            // 
            this.pnlSoftPass.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlSoftPass.Location = new System.Drawing.Point(99, 6);
            this.pnlSoftPass.Name = "pnlSoftPass";
            this.pnlSoftPass.Size = new System.Drawing.Size(15, 15);
            this.pnlSoftPass.TabIndex = 7;
            // 
            // pnlSuccess
            // 
            this.pnlSuccess.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlSuccess.Location = new System.Drawing.Point(9, 6);
            this.pnlSuccess.Name = "pnlSuccess";
            this.pnlSuccess.Size = new System.Drawing.Size(15, 15);
            this.pnlSuccess.TabIndex = 6;
            // 
            // pnlMoveTrack
            // 
            this.pnlMoveTrack.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMoveTrack.AutoScroll = true;
            this.pnlMoveTrack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(79)))), ((int)(((byte)(79)))));
            this.pnlMoveTrack.Location = new System.Drawing.Point(6, 26);
            this.pnlMoveTrack.Name = "pnlMoveTrack";
            this.pnlMoveTrack.Size = new System.Drawing.Size(448, 191);
            this.pnlMoveTrack.TabIndex = 5;
            this.pnlMoveTrack.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMoveTrack_Paint);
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
            this.btnSearch.Location = new System.Drawing.Point(264, 15);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 23);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pnlYoil
            // 
            this.pnlYoil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlYoil.Controls.Add(this.btnNextYoil);
            this.pnlYoil.Controls.Add(this.lblYear);
            this.pnlYoil.Controls.Add(this.btnPrevYoil);
            this.pnlYoil.Location = new System.Drawing.Point(576, 6);
            this.pnlYoil.Name = "pnlYoil";
            this.pnlYoil.Size = new System.Drawing.Size(200, 30);
            this.pnlYoil.TabIndex = 6;
            // 
            // btnNextYoil
            // 
            this.btnNextYoil.BackColor = System.Drawing.Color.Transparent;
            this.btnNextYoil.BackgroundImage = global::unis.presentation.Properties.Resources.bt_calandar_right;
            this.btnNextYoil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNextYoil.ButtonDown = global::unis.presentation.Properties.Resources.bt_calandar_right_click;
            this.btnNextYoil.ButtonEnter = null;
            this.btnNextYoil.ButtonLeave = null;
            this.btnNextYoil.ButtonText = "";
            this.btnNextYoil.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNextYoil.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnNextYoil.ButtonTextSize = 1;
            this.btnNextYoil.ButtonUp = global::unis.presentation.Properties.Resources.bt_calandar_right;
            this.btnNextYoil.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnNextYoil.Location = new System.Drawing.Point(170, 0);
            this.btnNextYoil.Name = "btnNextYoil";
            this.btnNextYoil.Size = new System.Drawing.Size(30, 30);
            this.btnNextYoil.TabIndex = 2;
            this.btnNextYoil.TabStop = false;
            this.btnNextYoil.Click += new System.EventHandler(this.btnNextYoil_Click);
            // 
            // lblYear
            // 
            this.lblYear.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYear.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblYear.ForeColor = System.Drawing.Color.DimGray;
            this.lblYear.Location = new System.Drawing.Point(56, 3);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(88, 25);
            this.lblYear.TabIndex = 1;
            this.lblYear.Text = "1999-1";
            this.lblYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblYear.Click += new System.EventHandler(this.lblYear_Click);
            // 
            // btnPrevYoil
            // 
            this.btnPrevYoil.BackColor = System.Drawing.Color.Transparent;
            this.btnPrevYoil.BackgroundImage = global::unis.presentation.Properties.Resources.bt_calandar_left;
            this.btnPrevYoil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrevYoil.ButtonDown = global::unis.presentation.Properties.Resources.bt_calandar_left_click;
            this.btnPrevYoil.ButtonEnter = null;
            this.btnPrevYoil.ButtonLeave = null;
            this.btnPrevYoil.ButtonText = "";
            this.btnPrevYoil.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPrevYoil.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnPrevYoil.ButtonTextSize = 1;
            this.btnPrevYoil.ButtonUp = global::unis.presentation.Properties.Resources.bt_calandar_left;
            this.btnPrevYoil.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnPrevYoil.Location = new System.Drawing.Point(0, 0);
            this.btnPrevYoil.Name = "btnPrevYoil";
            this.btnPrevYoil.Size = new System.Drawing.Size(30, 30);
            this.btnPrevYoil.TabIndex = 2;
            this.btnPrevYoil.TabStop = false;
            this.btnPrevYoil.Click += new System.EventHandler(this.btnPrevYoil_Click);
            // 
            // lsvAntiCode
            // 
            this.lsvAntiCode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvAntiCode.CheckBoxes = true;
            this.lsvAntiCode.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_code,
            this.col_name,
            this.col_count});
            this.lsvAntiCode.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvAntiCode.FullRowSelect = true;
            this.lsvAntiCode.GridLines = true;
            this.lsvAntiCode.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvAntiCode.HideSelection = false;
            this.lsvAntiCode.Location = new System.Drawing.Point(10, 40);
            this.lsvAntiCode.Message = null;
            this.lsvAntiCode.MultiSelect = false;
            this.lsvAntiCode.Name = "lsvAntiCode";
            this.lsvAntiCode.Size = new System.Drawing.Size(330, 223);
            this.lsvAntiCode.SmallImageList = this.imageList1;
            this.lsvAntiCode.SortList = true;
            this.lsvAntiCode.TabIndex = 4;
            this.lsvAntiCode.UseCompatibleStateImageBehavior = false;
            this.lsvAntiCode.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 30;
            // 
            // col_code
            // 
            this.col_code.Width = 59;
            // 
            // col_name
            // 
            this.col_name.Width = 131;
            // 
            // col_count
            // 
            this.col_count.Width = 74;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(19, 19);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // lblMoveTrack
            // 
            this.lblMoveTrack.AutoSize = true;
            this.lblMoveTrack.ForeColor = System.Drawing.Color.Black;
            this.lblMoveTrack.Location = new System.Drawing.Point(349, 15);
            this.lblMoveTrack.Name = "lblMoveTrack";
            this.lblMoveTrack.Size = new System.Drawing.Size(67, 12);
            this.lblMoveTrack.TabIndex = 3;
            this.lblMoveTrack.Text = "# 경로 추적";
            // 
            // lblAnti
            // 
            this.lblAnti.AutoSize = true;
            this.lblAnti.ForeColor = System.Drawing.Color.Black;
            this.lblAnti.Location = new System.Drawing.Point(10, 15);
            this.lblAnti.Name = "lblAnti";
            this.lblAnti.Size = new System.Drawing.Size(67, 12);
            this.lblAnti.TabIndex = 3;
            this.lblAnti.Text = "# 구역 정보";
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnPrint.ButtonText = "#인쇄";
            this.btnPrint.ButtonTextColor = System.Drawing.Color.White;
            this.btnPrint.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(733, 11);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(75, 23);
            this.btnPrint.TabIndex = 18;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(652, 11);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 18;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnFind
            // 
            this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnFind.ButtonText = "#찾기";
            this.btnFind.ButtonTextColor = System.Drawing.Color.White;
            this.btnFind.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnFind.ForeColor = System.Drawing.Color.White;
            this.btnFind.Location = new System.Drawing.Point(571, 11);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(75, 23);
            this.btnFind.TabIndex = 18;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lsvUsers
            // 
            this.lsvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvUsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_usrCheck,
            this.col_usrID,
            this.col_usrName,
            this.col_usrUnique,
            this.col_type,
            this.col_location,
            this.col_usrBranch,
            this.col_usrAccGroup});
            this.lsvUsers.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUsers.FullRowSelect = true;
            this.lsvUsers.GridLines = true;
            this.lsvUsers.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvUsers.HideSelection = false;
            this.lsvUsers.Location = new System.Drawing.Point(10, 40);
            this.lsvUsers.Message = null;
            this.lsvUsers.MultiSelect = false;
            this.lsvUsers.Name = "lsvUsers";
            this.lsvUsers.Size = new System.Drawing.Size(801, 237);
            this.lsvUsers.SmallImageList = this.imageList1;
            this.lsvUsers.SortList = true;
            this.lsvUsers.TabIndex = 4;
            this.lsvUsers.UseCompatibleStateImageBehavior = false;
            this.lsvUsers.View = System.Windows.Forms.View.Details;
            this.lsvUsers.SelectedIndexChanged += new System.EventHandler(this.lsvUser_SelectedIndexChanged);
            this.lsvUsers.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvUser_MouseDoubleClick);
            // 
            // col_usrCheck
            // 
            this.col_usrCheck.Width = 0;
            // 
            // col_usrID
            // 
            this.col_usrID.Width = 77;
            // 
            // col_usrName
            // 
            this.col_usrName.Width = 123;
            // 
            // col_usrUnique
            // 
            this.col_usrUnique.Width = 121;
            // 
            // col_type
            // 
            this.col_type.Width = 66;
            // 
            // col_location
            // 
            this.col_location.Width = 146;
            // 
            // col_usrBranch
            // 
            this.col_usrBranch.Width = 140;
            // 
            // col_usrAccGroup
            // 
            this.col_usrAccGroup.Width = 145;
            // 
            // lblUsers
            // 
            this.lblUsers.AutoSize = true;
            this.lblUsers.ForeColor = System.Drawing.Color.Black;
            this.lblUsers.Location = new System.Drawing.Point(10, 15);
            this.lblUsers.Name = "lblUsers";
            this.lblUsers.Size = new System.Drawing.Size(127, 12);
            this.lblUsers.TabIndex = 3;
            this.lblUsers.Text = "#구역에 위치한 사용자";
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
            // InOutBoardFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(820, 60);
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.splitContainer_main);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "InOutBoardFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InOutBoardFm";
            this.Load += new System.EventHandler(this.InOutBoardFm_Load);
            this.Move += new System.EventHandler(this.InOutBoardFm_Move);
            this.Resize += new System.EventHandler(this.InOutBoardFm_Resize);
            this.Controls.SetChildIndex(this.splitContainer_main, 0);
            this.splitContainer_main.Panel1.ResumeLayout(false);
            this.splitContainer_main.Panel1.PerformLayout();
            this.splitContainer_main.Panel2.ResumeLayout(false);
            this.splitContainer_main.Panel2.PerformLayout();
            this.splitContainer_main.ResumeLayout(false);
            this.pnlMoveTrackMain.ResumeLayout(false);
            this.pnlMoveTrackMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnImgSave)).EndInit();
            this.pnlYoil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnNextYoil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnPrevYoil)).EndInit();
            this.ctmPrint.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer_main;
        private System.Windows.Forms.Label lblAnti;
        private System.Windows.Forms.Label lblUsers;
        private unis.controls.ListViewEx lsvAntiCode;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_count;
        private unis.controls.ListViewEx lsvUsers;
        private System.Windows.Forms.ColumnHeader col_usrID;
        private System.Windows.Forms.ColumnHeader col_usrName;
        private System.Windows.Forms.ColumnHeader col_usrUnique;
        private System.Windows.Forms.ColumnHeader col_usrBranch;
        private System.Windows.Forms.ColumnHeader col_usrAccGroup;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Panel pnlMoveTrack;
        private System.Windows.Forms.Label lblMoveTrack;
        private System.Windows.Forms.Panel pnlYoil;
        private controls.PictureBoxEx btnNextYoil;
        private System.Windows.Forms.Label lblYear;
        private controls.PictureBoxEx btnPrevYoil;
        private controls.ColorButton btnSearch;
        private controls.ColorButton btnFind;
        private System.Windows.Forms.Panel pnlMoveTrackMain;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_location;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.ColumnHeader col_usrCheck;
        private System.Windows.Forms.Panel pnlSuccess;
        private System.Windows.Forms.Panel pnlDuress;
        private System.Windows.Forms.Panel pnlSoftPass;
        private System.Windows.Forms.Label lblDuress;
        private System.Windows.Forms.Label lblSoftPass;
        private System.Windows.Forms.Label lblSucess;
        private controls.ColorButton btnPrint;
        private controls.ColorButton btnSave;
        private System.Windows.Forms.ContextMenuStrip ctmPrint;
        private System.Windows.Forms.ToolStripMenuItem mnuPreview;
        private System.Windows.Forms.ToolStripMenuItem mnuPageSetup;
        private System.Windows.Forms.ToolStripMenuItem mnuPrint;
        private System.Windows.Forms.PictureBox btnImgSave;
    }
}