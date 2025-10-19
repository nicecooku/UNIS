namespace unis.presentation.view.meal
{
    partial class ucMealView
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
            this.pnlCalendar = new System.Windows.Forms.Panel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSkipCalendar = new System.Windows.Forms.Panel();
            this.pnlYoil = new System.Windows.Forms.Panel();
            this.refreshPictureBox2 = new unis.controls.PictureBoxEx();
            this.lblYear = new System.Windows.Forms.Label();
            this.refreshPictureBox1 = new unis.controls.PictureBoxEx();
            this.btnUpYear = new unis.controls.RibbonButton();
            this.btnUpMonth = new unis.controls.RibbonButton();
            this.btnDownMonth = new unis.controls.RibbonButton();
            this.btnDownYear = new unis.controls.RibbonButton();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlDayOfWeek = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnShwoSlideMenu = new unis.controls.PictureBoxEx();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnHome = new unis.controls.PictureBoxEx();
            this.btnRegMealPay = new unis.controls.LabelEx();
            this.btnRegMealsCode = new unis.controls.LabelEx();
            this.btnSetMeal = new unis.controls.LabelEx();
            this.btnSetCode = new unis.controls.LabelEx();
            this.btnSearchUser = new unis.controls.LabelEx();
            this.btnSearchDept = new unis.controls.LabelEx();
            this.btnWizard = new unis.controls.LabelEx();
            this.btnSearchHistroy = new unis.controls.LabelEx();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.btnProcMeal = new unis.controls.LabelEx();
            this.SetMealMenu = new unis.presentation.view.meal.ucSetMealMenu();
            this.tableMain.SuspendLayout();
            this.pnlSkipCalendar.SuspendLayout();
            this.pnlYoil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox1)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCalendar
            // 
            this.pnlCalendar.BackColor = System.Drawing.SystemColors.Control;
            this.pnlCalendar.Location = new System.Drawing.Point(61, 96);
            this.pnlCalendar.Name = "pnlCalendar";
            this.pnlCalendar.Size = new System.Drawing.Size(750, 269);
            this.pnlCalendar.TabIndex = 0;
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
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 229F));
            this.tableMain.Size = new System.Drawing.Size(859, 548);
            this.tableMain.TabIndex = 2;
            // 
            // pnlSkipCalendar
            // 
            this.pnlSkipCalendar.Controls.Add(this.pnlYoil);
            this.pnlSkipCalendar.Controls.Add(this.btnUpYear);
            this.pnlSkipCalendar.Controls.Add(this.btnUpMonth);
            this.pnlSkipCalendar.Controls.Add(this.btnDownMonth);
            this.pnlSkipCalendar.Controls.Add(this.btnDownYear);
            this.pnlSkipCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSkipCalendar.Location = new System.Drawing.Point(3, 3);
            this.pnlSkipCalendar.Name = "pnlSkipCalendar";
            this.pnlSkipCalendar.Size = new System.Drawing.Size(853, 84);
            this.pnlSkipCalendar.TabIndex = 2;
            // 
            // pnlYoil
            // 
            this.pnlYoil.Controls.Add(this.refreshPictureBox2);
            this.pnlYoil.Controls.Add(this.lblYear);
            this.pnlYoil.Controls.Add(this.refreshPictureBox1);
            this.pnlYoil.Location = new System.Drawing.Point(19, 15);
            this.pnlYoil.Name = "pnlYoil";
            this.pnlYoil.Size = new System.Drawing.Size(420, 50);
            this.pnlYoil.TabIndex = 3;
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
            this.btnUpYear.Location = new System.Drawing.Point(791, 15);
            this.btnUpYear.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnUpYear.MenuPos = new System.Drawing.Point(0, 0);
            this.btnUpYear.Name = "btnUpYear";
            this.btnUpYear.Radius = 6;
            this.btnUpYear.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnUpYear.Size = new System.Drawing.Size(50, 25);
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
            this.btnUpMonth.Location = new System.Drawing.Point(741, 15);
            this.btnUpMonth.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnUpMonth.MenuPos = new System.Drawing.Point(0, 0);
            this.btnUpMonth.Name = "btnUpMonth";
            this.btnUpMonth.Radius = 6;
            this.btnUpMonth.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnUpMonth.Size = new System.Drawing.Size(50, 25);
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
            this.btnDownMonth.Location = new System.Drawing.Point(691, 15);
            this.btnDownMonth.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDownMonth.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDownMonth.Name = "btnDownMonth";
            this.btnDownMonth.Radius = 6;
            this.btnDownMonth.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDownMonth.Size = new System.Drawing.Size(50, 25);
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
            this.btnDownYear.Location = new System.Drawing.Point(641, 15);
            this.btnDownYear.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDownYear.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDownYear.Name = "btnDownYear";
            this.btnDownYear.Radius = 6;
            this.btnDownYear.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDownYear.Size = new System.Drawing.Size(50, 25);
            this.btnDownYear.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDownYear.SplitDistance = 0;
            this.btnDownYear.TabIndex = 0;
            this.btnDownYear.Text = "#<<";
            this.btnDownYear.Title = "";
            this.btnDownYear.UseVisualStyleBackColor = true;
            this.btnDownYear.Visible = false;
            this.btnDownYear.Click += new System.EventHandler(this.btnDownYear_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(70)))));
            this.pnlMain.Controls.Add(this.pnlDayOfWeek);
            this.pnlMain.Controls.Add(this.pnlCalendar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(3, 93);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(853, 452);
            this.pnlMain.TabIndex = 3;
            // 
            // pnlDayOfWeek
            // 
            this.pnlDayOfWeek.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlDayOfWeek.Location = new System.Drawing.Point(61, 26);
            this.pnlDayOfWeek.Name = "pnlDayOfWeek";
            this.pnlDayOfWeek.Size = new System.Drawing.Size(560, 40);
            this.pnlDayOfWeek.TabIndex = 1;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop.Controls.Add(this.btnShwoSlideMenu);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.btnHome);
            this.pnlTop.Controls.Add(this.btnRegMealPay);
            this.pnlTop.Controls.Add(this.btnRegMealsCode);
            this.pnlTop.Controls.Add(this.btnSetMeal);
            this.pnlTop.Controls.Add(this.btnSetCode);
            this.pnlTop.Controls.Add(this.btnSearchUser);
            this.pnlTop.Controls.Add(this.btnSearchDept);
            this.pnlTop.Controls.Add(this.btnWizard);
            this.pnlTop.Controls.Add(this.btnProcMeal);
            this.pnlTop.Controls.Add(this.btnSearchHistroy);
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
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(49, 19);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(129, 19);
            this.lblTitle.TabIndex = 6;
            this.lblTitle.Text = "사용자 리스트";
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
            // btnRegMealPay
            // 
            this.btnRegMealPay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegMealPay.AutoSize = true;
            this.btnRegMealPay.BackColor = System.Drawing.Color.Transparent;
            this.btnRegMealPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegMealPay.ForeColor = System.Drawing.Color.Black;
            this.btnRegMealPay.Location = new System.Drawing.Point(868, 22);
            this.btnRegMealPay.Name = "btnRegMealPay";
            this.btnRegMealPay.Size = new System.Drawing.Size(75, 12);
            this.btnRegMealPay.TabIndex = 0;
            this.btnRegMealPay.Text = "#식단가 설정";
            this.btnRegMealPay.TextColor = System.Drawing.Color.White;
            this.btnRegMealPay.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegMealPay.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRegMealPay.TextLength = 9F;
            this.btnRegMealPay.Visible = false;
            this.btnRegMealPay.Click += new System.EventHandler(this.btnRegMealPay_Click);
            // 
            // btnRegMealsCode
            // 
            this.btnRegMealsCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegMealsCode.AutoSize = true;
            this.btnRegMealsCode.BackColor = System.Drawing.Color.Transparent;
            this.btnRegMealsCode.ForeColor = System.Drawing.Color.Black;
            this.btnRegMealsCode.Location = new System.Drawing.Point(791, 26);
            this.btnRegMealsCode.Name = "btnRegMealsCode";
            this.btnRegMealsCode.Size = new System.Drawing.Size(63, 12);
            this.btnRegMealsCode.TabIndex = 0;
            this.btnRegMealsCode.Text = "#식수 코드";
            this.btnRegMealsCode.TextColor = System.Drawing.Color.White;
            this.btnRegMealsCode.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegMealsCode.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRegMealsCode.TextLength = 9F;
            this.btnRegMealsCode.Visible = false;
            this.btnRegMealsCode.Click += new System.EventHandler(this.btnRegMealsCode_Click);
            // 
            // btnSetMeal
            // 
            this.btnSetMeal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetMeal.AutoSize = true;
            this.btnSetMeal.ForeColor = System.Drawing.Color.Black;
            this.btnSetMeal.Location = new System.Drawing.Point(708, 19);
            this.btnSetMeal.Name = "btnSetMeal";
            this.btnSetMeal.Size = new System.Drawing.Size(63, 12);
            this.btnSetMeal.TabIndex = 0;
            this.btnSetMeal.Text = "#코드 설정";
            this.btnSetMeal.TextColor = System.Drawing.Color.White;
            this.btnSetMeal.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetMeal.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetMeal.TextLength = 9F;
            this.btnSetMeal.Click += new System.EventHandler(this.btnSetMeal_Click);
            this.btnSetMeal.MouseEnter += new System.EventHandler(this.btnSetMeal_MouseEnter);
            this.btnSetMeal.MouseLeave += new System.EventHandler(this.btnSetMeal_MouseLeave);
            // 
            // btnSetCode
            // 
            this.btnSetCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetCode.AutoSize = true;
            this.btnSetCode.ForeColor = System.Drawing.Color.Black;
            this.btnSetCode.Location = new System.Drawing.Point(791, 10);
            this.btnSetCode.Name = "btnSetCode";
            this.btnSetCode.Size = new System.Drawing.Size(63, 12);
            this.btnSetCode.TabIndex = 0;
            this.btnSetCode.Text = "#끼니 코드";
            this.btnSetCode.TextColor = System.Drawing.Color.White;
            this.btnSetCode.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetCode.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetCode.TextLength = 9F;
            this.btnSetCode.Visible = false;
            this.btnSetCode.Click += new System.EventHandler(this.btnSetCode_Click);
            // 
            // btnSearchUser
            // 
            this.btnSearchUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchUser.AutoSize = true;
            this.btnSearchUser.ForeColor = System.Drawing.Color.Black;
            this.btnSearchUser.Location = new System.Drawing.Point(599, 19);
            this.btnSearchUser.Name = "btnSearchUser";
            this.btnSearchUser.Size = new System.Drawing.Size(103, 12);
            this.btnSearchUser.TabIndex = 0;
            this.btnSearchUser.Text = "#개인별 식수 조회";
            this.btnSearchUser.TextColor = System.Drawing.Color.White;
            this.btnSearchUser.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchUser.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSearchUser.TextLength = 9F;
            this.btnSearchUser.Click += new System.EventHandler(this.btnSearchUser_Click);
            // 
            // btnSearchDept
            // 
            this.btnSearchDept.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchDept.AutoSize = true;
            this.btnSearchDept.ForeColor = System.Drawing.Color.Black;
            this.btnSearchDept.Location = new System.Drawing.Point(475, 19);
            this.btnSearchDept.Name = "btnSearchDept";
            this.btnSearchDept.Size = new System.Drawing.Size(103, 12);
            this.btnSearchDept.TabIndex = 5;
            this.btnSearchDept.Text = "#부서별 식수 조회";
            this.btnSearchDept.TextColor = System.Drawing.Color.White;
            this.btnSearchDept.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchDept.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSearchDept.TextLength = 9F;
            this.btnSearchDept.Click += new System.EventHandler(this.btnSearchDept_Click);
            // 
            // btnWizard
            // 
            this.btnWizard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWizard.AutoSize = true;
            this.btnWizard.ForeColor = System.Drawing.Color.Black;
            this.btnWizard.Location = new System.Drawing.Point(868, 7);
            this.btnWizard.Name = "btnWizard";
            this.btnWizard.Size = new System.Drawing.Size(75, 12);
            this.btnWizard.TabIndex = 0;
            this.btnWizard.Text = "#설정 마법사";
            this.btnWizard.TextColor = System.Drawing.Color.White;
            this.btnWizard.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWizard.TextEnterColor = System.Drawing.Color.Empty;
            this.btnWizard.TextLength = 9F;
            this.btnWizard.Visible = false;
            this.btnWizard.Click += new System.EventHandler(this.btnWizard_Click);
            // 
            // btnSearchHistroy
            // 
            this.btnSearchHistroy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchHistroy.AutoSize = true;
            this.btnSearchHistroy.ForeColor = System.Drawing.Color.Black;
            this.btnSearchHistroy.Location = new System.Drawing.Point(365, 19);
            this.btnSearchHistroy.Name = "btnSearchHistroy";
            this.btnSearchHistroy.Size = new System.Drawing.Size(91, 12);
            this.btnSearchHistroy.TabIndex = 0;
            this.btnSearchHistroy.Text = "#식수 기록 조회";
            this.btnSearchHistroy.TextColor = System.Drawing.Color.White;
            this.btnSearchHistroy.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchHistroy.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSearchHistroy.TextLength = 9F;
            this.btnSearchHistroy.Click += new System.EventHandler(this.btnSearchHistroy_Click);
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.CalendarDimensions = new System.Drawing.Size(2, 1);
            this.monthCalendar1.Location = new System.Drawing.Point(22, 136);
            this.monthCalendar1.MaxSelectionCount = 1;
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.ShowToday = false;
            this.monthCalendar1.TabIndex = 4;
            this.monthCalendar1.Visible = false;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            this.monthCalendar1.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateSelected);
            // 
            // btnProcMeal
            // 
            this.btnProcMeal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcMeal.AutoSize = true;
            this.btnProcMeal.ForeColor = System.Drawing.Color.Black;
            this.btnProcMeal.Location = new System.Drawing.Point(268, 19);
            this.btnProcMeal.Name = "btnProcMeal";
            this.btnProcMeal.Size = new System.Drawing.Size(91, 12);
            this.btnProcMeal.TabIndex = 0;
            this.btnProcMeal.Text = "#식수 수동 처리";
            this.btnProcMeal.TextColor = System.Drawing.Color.White;
            this.btnProcMeal.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnProcMeal.TextEnterColor = System.Drawing.Color.Empty;
            this.btnProcMeal.TextLength = 9F;
            this.btnProcMeal.Click += new System.EventHandler(this.btnProcMeal_Click);
            // 
            // SetMealMenu
            // 
            this.SetMealMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.SetMealMenu.Location = new System.Drawing.Point(815, 99);
            this.SetMealMenu.Name = "SetMealMenu";
            this.SetMealMenu.Size = new System.Drawing.Size(616, 45);
            this.SetMealMenu.TabIndex = 5;
            this.SetMealMenu.TabStop = false;
            this.SetMealMenu.Visible = false;
            // 
            // ucMealView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.SetMealMenu);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.tableMain);
            this.Controls.Add(this.pnlTop);
            this.Name = "ucMealView";
            this.Size = new System.Drawing.Size(1013, 739);
            this.Resize += new System.EventHandler(this.ucMealView_Resize);
            this.tableMain.ResumeLayout(false);
            this.pnlSkipCalendar.ResumeLayout(false);
            this.pnlYoil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.refreshPictureBox1)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnShwoSlideMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnHome)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonButton btnUpYear;
        private System.Windows.Forms.Panel pnlCalendar;
        private unis.controls.RibbonButton btnUpMonth;
        private unis.controls.RibbonButton btnDownMonth;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.Panel pnlDayOfWeek;
        private System.Windows.Forms.Panel pnlSkipCalendar;
        private System.Windows.Forms.Label lblYear;
        private unis.controls.RibbonButton btnDownYear;
        private System.Windows.Forms.Panel pnlTop;
        private unis.controls.PictureBoxEx btnHome;
        private System.Windows.Forms.Label lblTitle;
        private unis.controls.PictureBoxEx btnShwoSlideMenu;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlYoil;
        private unis.controls.PictureBoxEx refreshPictureBox2;
        private unis.controls.PictureBoxEx refreshPictureBox1;
        public unis.controls.LabelEx btnRegMealPay;
        public unis.controls.LabelEx btnRegMealsCode;
        public unis.controls.LabelEx btnSetCode;
        public unis.controls.LabelEx btnSearchUser;
        public unis.controls.LabelEx btnSearchDept;
        public unis.controls.LabelEx btnSearchHistroy;
        public unis.controls.LabelEx btnWizard;
        public unis.controls.LabelEx btnSetMeal;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private ucSetMealMenu SetMealMenu;
        public controls.LabelEx btnProcMeal;
    }
}
