namespace unis.presentation.view.work
{
    partial class ucWorkView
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
            this.pnlDayOfWeek = new System.Windows.Forms.Panel();
            this.pnlSkipCalendar = new System.Windows.Forms.Panel();
            this.pnlYoil = new System.Windows.Forms.Panel();
            this.refreshPictureBox2 = new unis.controls.PictureBoxEx();
            this.lblYear = new System.Windows.Forms.Label();
            this.refreshPictureBox1 = new unis.controls.PictureBoxEx();
            this.btnUpYear = new unis.controls.RibbonButton();
            this.btnUpMonth = new unis.controls.RibbonButton();
            this.btnDownMonth = new unis.controls.RibbonButton();
            this.btnDownYear = new unis.controls.RibbonButton();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.btnSendResult = new unis.controls.LabelEx();
            this.btnWorkSummary = new unis.controls.LabelEx();
            this.btnExceptResult = new unis.controls.LabelEx();
            this.btnWorkState = new unis.controls.LabelEx();
            this.btnProcWork = new unis.controls.LabelEx();
            this.btnSpecialShift = new unis.controls.LabelEx();
            this.btnSetWork = new unis.controls.LabelEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlCalendar = new unis.controls.PanelEx();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.ProcWorkSummaryMenu = new unis.presentation.view.work.ucProcWorkSummaryMenu();
            this.ProcWorkMenu = new unis.presentation.view.work.ucProcWorkMenu();
            this.SetWorkMenu = new unis.presentation.view.work.ucSetWorkMenu();
            this.pnlSkipCalendar.SuspendLayout();
            this.pnlYoil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox1)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.tableMain.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDayOfWeek
            // 
            this.pnlDayOfWeek.BackColor = System.Drawing.SystemColors.Control;
            this.pnlDayOfWeek.Location = new System.Drawing.Point(54, 12);
            this.pnlDayOfWeek.Name = "pnlDayOfWeek";
            this.pnlDayOfWeek.Size = new System.Drawing.Size(442, 35);
            this.pnlDayOfWeek.TabIndex = 1;
            // 
            // pnlSkipCalendar
            // 
            this.pnlSkipCalendar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.pnlSkipCalendar.Controls.Add(this.pnlYoil);
            this.pnlSkipCalendar.Controls.Add(this.btnUpYear);
            this.pnlSkipCalendar.Controls.Add(this.btnUpMonth);
            this.pnlSkipCalendar.Controls.Add(this.btnDownMonth);
            this.pnlSkipCalendar.Controls.Add(this.btnDownYear);
            this.pnlSkipCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSkipCalendar.Location = new System.Drawing.Point(3, 3);
            this.pnlSkipCalendar.Name = "pnlSkipCalendar";
            this.pnlSkipCalendar.Size = new System.Drawing.Size(951, 78);
            this.pnlSkipCalendar.TabIndex = 2;
            // 
            // pnlYoil
            // 
            this.pnlYoil.Controls.Add(this.refreshPictureBox2);
            this.pnlYoil.Controls.Add(this.lblYear);
            this.pnlYoil.Controls.Add(this.refreshPictureBox1);
            this.pnlYoil.Location = new System.Drawing.Point(8, 14);
            this.pnlYoil.Name = "pnlYoil";
            this.pnlYoil.Size = new System.Drawing.Size(420, 50);
            this.pnlYoil.TabIndex = 4;
            // 
            // refreshPictureBox2
            // 
            this.refreshPictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.refreshPictureBox2.BackgroundImage = global::unis.presentation.Properties.Resources.bt_calandar_right;
            this.refreshPictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.refreshPictureBox2.ButtonDown = global::unis.presentation.Properties.Resources.bt_calandar_right_click;
            this.refreshPictureBox2.ButtonEnter = null;
            this.refreshPictureBox2.ButtonLeave = null;
            this.refreshPictureBox2.ButtonText = "";
            this.refreshPictureBox2.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.refreshPictureBox2.ButtonTextColor = System.Drawing.Color.Empty;
            this.refreshPictureBox2.ButtonTextSize = 1;
            this.refreshPictureBox2.ButtonUp = global::unis.presentation.Properties.Resources.bt_calandar_right;
            this.refreshPictureBox2.Dock = System.Windows.Forms.DockStyle.Right;
            this.refreshPictureBox2.Location = new System.Drawing.Point(370, 0);
            this.refreshPictureBox2.Name = "refreshPictureBox2";
            this.refreshPictureBox2.Size = new System.Drawing.Size(50, 50);
            this.refreshPictureBox2.TabIndex = 2;
            this.refreshPictureBox2.TabStop = false;
            this.refreshPictureBox2.Click += new System.EventHandler(this.btnUpMonth_Click);
            // 
            // lblYear
            // 
            this.lblYear.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYear.Font = new System.Drawing.Font("굴림", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblYear.ForeColor = System.Drawing.Color.White;
            this.lblYear.Location = new System.Drawing.Point(56, 0);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(308, 50);
            this.lblYear.TabIndex = 1;
            this.lblYear.Text = "1999-1";
            this.lblYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblYear.Click += new System.EventHandler(this.lblYear_Click);
            // 
            // refreshPictureBox1
            // 
            this.refreshPictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.refreshPictureBox1.BackgroundImage = global::unis.presentation.Properties.Resources.bt_calandar_left;
            this.refreshPictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.refreshPictureBox1.ButtonDown = global::unis.presentation.Properties.Resources.bt_calandar_left_click;
            this.refreshPictureBox1.ButtonEnter = null;
            this.refreshPictureBox1.ButtonLeave = null;
            this.refreshPictureBox1.ButtonText = "";
            this.refreshPictureBox1.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.refreshPictureBox1.ButtonTextColor = System.Drawing.Color.Empty;
            this.refreshPictureBox1.ButtonTextSize = 1;
            this.refreshPictureBox1.ButtonUp = global::unis.presentation.Properties.Resources.bt_calandar_left;
            this.refreshPictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.refreshPictureBox1.Location = new System.Drawing.Point(0, 0);
            this.refreshPictureBox1.Name = "refreshPictureBox1";
            this.refreshPictureBox1.Size = new System.Drawing.Size(50, 50);
            this.refreshPictureBox1.TabIndex = 2;
            this.refreshPictureBox1.TabStop = false;
            this.refreshPictureBox1.Click += new System.EventHandler(this.btnDownMonth_Click);
            // 
            // btnUpYear
            // 
            this.btnUpYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpYear.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnUpYear.BackColor = System.Drawing.Color.Transparent;
            this.btnUpYear.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnUpYear.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnUpYear.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnUpYear.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnUpYear.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnUpYear.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnUpYear.FadingSpeed = 35;
            this.btnUpYear.FlatAppearance.BorderSize = 0;
            this.btnUpYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpYear.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnUpYear.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnUpYear.ImageOffset = 0;
            this.btnUpYear.IsPressed = false;
            this.btnUpYear.KeepPress = false;
            this.btnUpYear.Location = new System.Drawing.Point(898, 3);
            this.btnUpYear.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnUpYear.MenuPos = new System.Drawing.Point(0, 0);
            this.btnUpYear.Name = "btnUpYear";
            this.btnUpYear.Radius = 6;
            this.btnUpYear.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnUpYear.Size = new System.Drawing.Size(50, 23);
            this.btnUpYear.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnUpYear.SplitDistance = 0;
            this.btnUpYear.TabIndex = 0;
            this.btnUpYear.Text = "#>>";
            this.btnUpYear.Title = "";
            this.btnUpYear.UseVisualStyleBackColor = true;
            this.btnUpYear.Visible = false;
            this.btnUpYear.Click += new System.EventHandler(this.btnUpYear_Click);
            // 
            // btnUpMonth
            // 
            this.btnUpMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpMonth.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnUpMonth.BackColor = System.Drawing.Color.Transparent;
            this.btnUpMonth.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnUpMonth.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnUpMonth.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnUpMonth.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnUpMonth.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnUpMonth.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnUpMonth.FadingSpeed = 35;
            this.btnUpMonth.FlatAppearance.BorderSize = 0;
            this.btnUpMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpMonth.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnUpMonth.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnUpMonth.ImageOffset = 0;
            this.btnUpMonth.IsPressed = false;
            this.btnUpMonth.KeepPress = false;
            this.btnUpMonth.Location = new System.Drawing.Point(840, 3);
            this.btnUpMonth.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnUpMonth.MenuPos = new System.Drawing.Point(0, 0);
            this.btnUpMonth.Name = "btnUpMonth";
            this.btnUpMonth.Radius = 6;
            this.btnUpMonth.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnUpMonth.Size = new System.Drawing.Size(50, 23);
            this.btnUpMonth.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnUpMonth.SplitDistance = 0;
            this.btnUpMonth.TabIndex = 0;
            this.btnUpMonth.Text = "#>";
            this.btnUpMonth.Title = "";
            this.btnUpMonth.UseVisualStyleBackColor = true;
            this.btnUpMonth.Visible = false;
            this.btnUpMonth.Click += new System.EventHandler(this.btnUpMonth_Click);
            // 
            // btnDownMonth
            // 
            this.btnDownMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDownMonth.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnDownMonth.BackColor = System.Drawing.Color.Transparent;
            this.btnDownMonth.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDownMonth.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnDownMonth.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnDownMonth.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnDownMonth.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDownMonth.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnDownMonth.FadingSpeed = 35;
            this.btnDownMonth.FlatAppearance.BorderSize = 0;
            this.btnDownMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownMonth.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnDownMonth.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnDownMonth.ImageOffset = 0;
            this.btnDownMonth.IsPressed = false;
            this.btnDownMonth.KeepPress = false;
            this.btnDownMonth.Location = new System.Drawing.Point(782, 3);
            this.btnDownMonth.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDownMonth.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDownMonth.Name = "btnDownMonth";
            this.btnDownMonth.Radius = 6;
            this.btnDownMonth.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDownMonth.Size = new System.Drawing.Size(50, 23);
            this.btnDownMonth.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDownMonth.SplitDistance = 0;
            this.btnDownMonth.TabIndex = 0;
            this.btnDownMonth.Text = "#<";
            this.btnDownMonth.Title = "";
            this.btnDownMonth.UseVisualStyleBackColor = true;
            this.btnDownMonth.Visible = false;
            this.btnDownMonth.Click += new System.EventHandler(this.btnDownMonth_Click);
            // 
            // btnDownYear
            // 
            this.btnDownYear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDownYear.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnDownYear.BackColor = System.Drawing.Color.Transparent;
            this.btnDownYear.ColorBase = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDownYear.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnDownYear.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnDownYear.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnDownYear.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDownYear.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnDownYear.FadingSpeed = 35;
            this.btnDownYear.FlatAppearance.BorderSize = 0;
            this.btnDownYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownYear.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnDownYear.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnDownYear.ImageOffset = 0;
            this.btnDownYear.IsPressed = false;
            this.btnDownYear.KeepPress = false;
            this.btnDownYear.Location = new System.Drawing.Point(724, 3);
            this.btnDownYear.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDownYear.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDownYear.Name = "btnDownYear";
            this.btnDownYear.Radius = 6;
            this.btnDownYear.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDownYear.Size = new System.Drawing.Size(50, 23);
            this.btnDownYear.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDownYear.SplitDistance = 0;
            this.btnDownYear.TabIndex = 0;
            this.btnDownYear.Text = "#<<";
            this.btnDownYear.Title = "";
            this.btnDownYear.UseVisualStyleBackColor = true;
            this.btnDownYear.Visible = false;
            this.btnDownYear.Click += new System.EventHandler(this.btnDownYear_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.btnSendResult);
            this.pnlTop.Controls.Add(this.btnWorkSummary);
            this.pnlTop.Controls.Add(this.btnExceptResult);
            this.pnlTop.Controls.Add(this.btnWorkState);
            this.pnlTop.Controls.Add(this.btnProcWork);
            this.pnlTop.Controls.Add(this.btnSpecialShift);
            this.pnlTop.Controls.Add(this.btnSetWork);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1013, 60);
            this.pnlTop.TabIndex = 3;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // btnShwoSlideMenu
            // 
            this.btnShwoSlideMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnShwoSlideMenu.BackgroundImage = global::unis.presentation.Properties.Resources.bt_right_nev;
            this.btnShwoSlideMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnShwoSlideMenu.ButtonDown = global::unis.presentation.Properties.Resources.bt_right_nev_click;
            this.btnShwoSlideMenu.ButtonEnter = null;
            this.btnShwoSlideMenu.ButtonLeave = null;
            this.btnShwoSlideMenu.ButtonText = "";
            this.btnShwoSlideMenu.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnShwoSlideMenu.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnShwoSlideMenu.ButtonTextSize = 1;
            this.btnShwoSlideMenu.ButtonUp = global::unis.presentation.Properties.Resources.bt_right_nev;
            this.btnShwoSlideMenu.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnShwoSlideMenu.Location = new System.Drawing.Point(963, 0);
            this.btnShwoSlideMenu.Name = "btnShwoSlideMenu";
            this.btnShwoSlideMenu.Size = new System.Drawing.Size(50, 60);
            this.btnShwoSlideMenu.TabIndex = 7;
            this.btnShwoSlideMenu.TabStop = false;
            this.btnShwoSlideMenu.Click += new System.EventHandler(this.btnShwoSlideMenu_Click);
            // 
            // btnSendResult
            // 
            this.btnSendResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendResult.AutoSize = true;
            this.btnSendResult.ForeColor = System.Drawing.Color.White;
            this.btnSendResult.Location = new System.Drawing.Point(846, 21);
            this.btnSendResult.Name = "btnSendResult";
            this.btnSendResult.Size = new System.Drawing.Size(91, 12);
            this.btnSendResult.TabIndex = 6;
            this.btnSendResult.Text = "#근태 결과 전송";
            this.btnSendResult.TextColor = System.Drawing.Color.White;
            this.btnSendResult.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSendResult.TextLength = 9F;
            this.btnSendResult.Click += new System.EventHandler(this.btnSendResult_Click);
            // 
            // btnWorkSummary
            // 
            this.btnWorkSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWorkSummary.AutoSize = true;
            this.btnWorkSummary.ForeColor = System.Drawing.Color.White;
            this.btnWorkSummary.Location = new System.Drawing.Point(737, 21);
            this.btnWorkSummary.Name = "btnWorkSummary";
            this.btnWorkSummary.Size = new System.Drawing.Size(91, 12);
            this.btnWorkSummary.TabIndex = 6;
            this.btnWorkSummary.Text = "#근태 집계 관리";
            this.btnWorkSummary.TextColor = System.Drawing.Color.White;
            this.btnWorkSummary.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWorkSummary.TextLength = 9F;
            this.btnWorkSummary.Click += new System.EventHandler(this.btnWorkSummary_Click);
            this.btnWorkSummary.MouseEnter += new System.EventHandler(this.btnWorkSummary_MouseEnter);
            this.btnWorkSummary.MouseLeave += new System.EventHandler(this.btnWorkSummary_MouseLeave);
            // 
            // btnExceptResult
            // 
            this.btnExceptResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExceptResult.AutoSize = true;
            this.btnExceptResult.ForeColor = System.Drawing.Color.White;
            this.btnExceptResult.Location = new System.Drawing.Point(628, 21);
            this.btnExceptResult.Name = "btnExceptResult";
            this.btnExceptResult.Size = new System.Drawing.Size(91, 12);
            this.btnExceptResult.TabIndex = 6;
            this.btnExceptResult.Text = "#제외 기록 조회";
            this.btnExceptResult.TextColor = System.Drawing.Color.White;
            this.btnExceptResult.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnExceptResult.TextLength = 9F;
            this.btnExceptResult.Click += new System.EventHandler(this.btnExceptResult_Click);
            // 
            // btnWorkState
            // 
            this.btnWorkState.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWorkState.AutoSize = true;
            this.btnWorkState.ForeColor = System.Drawing.Color.White;
            this.btnWorkState.Location = new System.Drawing.Point(519, 21);
            this.btnWorkState.Name = "btnWorkState";
            this.btnWorkState.Size = new System.Drawing.Size(91, 12);
            this.btnWorkState.TabIndex = 6;
            this.btnWorkState.Text = "#근무 현황 조회";
            this.btnWorkState.TextColor = System.Drawing.Color.White;
            this.btnWorkState.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWorkState.TextLength = 9F;
            this.btnWorkState.Click += new System.EventHandler(this.btnWorkState_Click);
            // 
            // btnProcWork
            // 
            this.btnProcWork.AccessibleDescription = "";
            this.btnProcWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcWork.AutoSize = true;
            this.btnProcWork.ForeColor = System.Drawing.Color.White;
            this.btnProcWork.Location = new System.Drawing.Point(443, 21);
            this.btnProcWork.Name = "btnProcWork";
            this.btnProcWork.Size = new System.Drawing.Size(63, 12);
            this.btnProcWork.TabIndex = 6;
            this.btnProcWork.Text = "#근태 관리";
            this.btnProcWork.TextColor = System.Drawing.Color.White;
            this.btnProcWork.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnProcWork.TextLength = 9F;
            this.btnProcWork.Click += new System.EventHandler(this.btnProcWork_Click);
            this.btnProcWork.MouseEnter += new System.EventHandler(this.btnProcWork_MouseEnter);
            this.btnProcWork.MouseLeave += new System.EventHandler(this.btnProcWork_MouseLeave);
            // 
            // btnSpecialShift
            // 
            this.btnSpecialShift.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSpecialShift.AutoSize = true;
            this.btnSpecialShift.ForeColor = System.Drawing.Color.White;
            this.btnSpecialShift.Location = new System.Drawing.Point(334, 21);
            this.btnSpecialShift.Name = "btnSpecialShift";
            this.btnSpecialShift.Size = new System.Drawing.Size(91, 12);
            this.btnSpecialShift.TabIndex = 6;
            this.btnSpecialShift.Text = "#특별 근무 지정";
            this.btnSpecialShift.TextColor = System.Drawing.Color.White;
            this.btnSpecialShift.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSpecialShift.TextLength = 9F;
            this.btnSpecialShift.Click += new System.EventHandler(this.btnSpecialShift_Click);
            // 
            // btnSetWork
            // 
            this.btnSetWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetWork.AutoSize = true;
            this.btnSetWork.ForeColor = System.Drawing.Color.White;
            this.btnSetWork.Location = new System.Drawing.Point(258, 21);
            this.btnSetWork.Name = "btnSetWork";
            this.btnSetWork.Size = new System.Drawing.Size(63, 12);
            this.btnSetWork.TabIndex = 6;
            this.btnSetWork.Text = "#근태 설정";
            this.btnSetWork.TextColor = System.Drawing.Color.White;
            this.btnSetWork.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetWork.TextLength = 9F;
            this.btnSetWork.Click += new System.EventHandler(this.btnSetWork_Click);
            this.btnSetWork.MouseEnter += new System.EventHandler(this.btnSetWork_MouseEnter);
            this.btnSetWork.MouseLeave += new System.EventHandler(this.btnSetWork_MouseLeave);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(91, 19);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "근태 관리";
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImage = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.ButtonDown = global::unis.presentation.Properties.Resources.bt_icon_home_click;
            this.btnHome.ButtonEnter = null;
            this.btnHome.ButtonLeave = null;
            this.btnHome.ButtonText = "";
            this.btnHome.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHome.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnHome.ButtonTextSize = 1;
            this.btnHome.ButtonUp = global::unis.presentation.Properties.Resources.bt_icon_home;
            this.btnHome.Location = new System.Drawing.Point(3, 7);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(40, 40);
            this.btnHome.TabIndex = 4;
            this.btnHome.TabStop = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // tableMain
            // 
            this.tableMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(46)))), ((int)(((byte)(55)))));
            this.tableMain.ColumnCount = 1;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Controls.Add(this.pnlSkipCalendar, 0, 0);
            this.tableMain.Controls.Add(this.pnlMain, 0, 1);
            this.tableMain.Location = new System.Drawing.Point(0, 60);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 2;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 123F));
            this.tableMain.Size = new System.Drawing.Size(957, 440);
            this.tableMain.TabIndex = 1;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(70)))));
            this.pnlMain.Controls.Add(this.pnlCalendar);
            this.pnlMain.Controls.Add(this.pnlDayOfWeek);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(3, 87);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(951, 350);
            this.pnlMain.TabIndex = 3;
            // 
            // pnlCalendar
            // 
            this.pnlCalendar.BackColor = System.Drawing.SystemColors.Control;
            this.pnlCalendar.DoubleBuffered = true;
            this.pnlCalendar.Location = new System.Drawing.Point(54, 88);
            this.pnlCalendar.Name = "pnlCalendar";
            this.pnlCalendar.ShowScrollbar = false;
            this.pnlCalendar.Size = new System.Drawing.Size(442, 164);
            this.pnlCalendar.TabIndex = 0;
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.CalendarDimensions = new System.Drawing.Size(2, 1);
            this.monthCalendar1.Location = new System.Drawing.Point(932, 111);
            this.monthCalendar1.MaxSelectionCount = 1;
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.ShowToday = false;
            this.monthCalendar1.ShowTodayCircle = false;
            this.monthCalendar1.TabIndex = 4;
            this.monthCalendar1.TodayDate = new System.DateTime(2015, 11, 5, 0, 0, 0, 0);
            this.monthCalendar1.Visible = false;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            this.monthCalendar1.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateSelected);
            // 
            // ProcWorkSummaryMenu
            // 
            this.ProcWorkSummaryMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.ProcWorkSummaryMenu.Location = new System.Drawing.Point(445, 612);
            this.ProcWorkSummaryMenu.Name = "ProcWorkSummaryMenu";
            this.ProcWorkSummaryMenu.Size = new System.Drawing.Size(424, 45);
            this.ProcWorkSummaryMenu.TabIndex = 0;
            this.ProcWorkSummaryMenu.Visible = false;
            // 
            // ProcWorkMenu
            // 
            this.ProcWorkMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.ProcWorkMenu.Location = new System.Drawing.Point(445, 559);
            this.ProcWorkMenu.Name = "ProcWorkMenu";
            this.ProcWorkMenu.Size = new System.Drawing.Size(424, 45);
            this.ProcWorkMenu.TabIndex = 0;
            this.ProcWorkMenu.Visible = false;
            // 
            // SetWorkMenu
            // 
            this.SetWorkMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.SetWorkMenu.Location = new System.Drawing.Point(445, 506);
            this.SetWorkMenu.Name = "SetWorkMenu";
            this.SetWorkMenu.Size = new System.Drawing.Size(525, 45);
            this.SetWorkMenu.TabIndex = 0;
            this.SetWorkMenu.Visible = false;
            // 
            // ucWorkView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.ProcWorkSummaryMenu);
            this.Controls.Add(this.ProcWorkMenu);
            this.Controls.Add(this.SetWorkMenu);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.tableMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucWorkView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucWorkView_Resize);
            this.pnlSkipCalendar.ResumeLayout(false);
            this.pnlYoil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.tableMain.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.PanelEx pnlCalendar;
        private unis.controls.RibbonButton btnDownMonth;
        private unis.controls.RibbonButton btnUpMonth;
        private System.Windows.Forms.Panel pnlDayOfWeek;
        private unis.controls.RibbonButton btnUpYear;
        private unis.controls.RibbonButton btnDownYear;
        private System.Windows.Forms.Panel pnlSkipCalendar;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.Label lblTitle;
        private unis.controls.LabelEx btnWorkSummary;
        private unis.controls.LabelEx btnProcWork;
        private unis.controls.LabelEx btnSetWork;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        private System.Windows.Forms.Panel pnlYoil;
        private unis.controls.PictureBoxEx refreshPictureBox2;
        private System.Windows.Forms.Label lblYear;
        private unis.controls.PictureBoxEx refreshPictureBox1;
        private System.Windows.Forms.Panel pnlMain;
        public controls.LabelEx btnSpecialShift;
        public controls.LabelEx btnExceptResult;
        public controls.LabelEx btnWorkState;
        public controls.LabelEx btnSendResult;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        public ucSetWorkMenu SetWorkMenu;
        public ucProcWorkMenu ProcWorkMenu;
        public ucProcWorkSummaryMenu ProcWorkSummaryMenu;
    }
}
