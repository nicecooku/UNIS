namespace unis.presentation.view.terminal
{
    partial class InfoTerminalFm_Basic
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InfoTerminalFm_Basic));
            this.lblAntipassback = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.lblCurTime = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.chkTimezone = new unis.controls.CheckBoxEx();
            this.lblRemoteCtrl = new System.Windows.Forms.Label();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.lblRemark = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblInstallType = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.grbAntipassback = new System.Windows.Forms.Panel();
            this.lblAreaOut = new System.Windows.Forms.Label();
            this.lblAreaIn = new System.Windows.Forms.Label();
            this.chkSoftPassback = new unis.controls.CheckBoxEx();
            this.cbbAreaOut = new unis.controls.ComboBoxEx();
            this.cbbAreaIn = new unis.controls.ComboBoxEx();
            this.grbFunction = new System.Windows.Forms.Panel();
            this.chkWork = new unis.controls.CheckBoxEx();
            this.chkSchool = new unis.controls.CheckBoxEx();
            this.chkMeal = new unis.controls.CheckBoxEx();
            this.dtpRegDate = new System.Windows.Forms.DateTimePicker();
            this.cbbInstallType = new unis.controls.ComboBoxEx();
            this.cbbTimezone = new unis.controls.ComboBoxEx();
            this.cbbType = new unis.controls.ComboBoxEx();
            this.cbbRemoteCtrl = new unis.controls.ComboBoxEx();
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.grbAdmin = new System.Windows.Forms.Panel();
            this.btnLeftAll = new unis.controls.PictureBoxEx();
            this.btnRightAll = new unis.controls.PictureBoxEx();
            this.btnLeft = new unis.controls.PictureBoxEx();
            this.btnRight = new unis.controls.PictureBoxEx();
            this.lblSelectAdmin = new System.Windows.Forms.Label();
            this.lblAbleAdmin = new System.Windows.Forms.Label();
            this.lsvSelect = new System.Windows.Forms.ListView();
            this.colSelectID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSelectName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvAble = new System.Windows.Forms.ListView();
            this.colAbleID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colAbleName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.localtimer = new System.Windows.Forms.Timer(this.components);
            this.cbbPassback = new unis.controls.ComboBoxEx();
            this.lblPassback = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnProcess = new unis.controls.PictureBoxEx();
            this.lblBasicInfo = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtDVRIP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbDVRCh2 = new unis.controls.ComboBoxEx();
            this.cbbDVRID = new unis.controls.ComboBoxEx();
            this.cbbDVRCh1 = new unis.controls.ComboBoxEx();
            this.lblDvrSet = new System.Windows.Forms.Label();
            this.btnSetReader = new unis.controls.ColorButton();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.grbAntipassback.SuspendLayout();
            this.grbFunction.SuspendLayout();
            this.grbAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAntipassback
            // 
            this.lblAntipassback.AutoSize = true;
            this.lblAntipassback.Location = new System.Drawing.Point(671, 222);
            this.lblAntipassback.Name = "lblAntipassback";
            this.lblAntipassback.Size = new System.Drawing.Size(71, 12);
            this.lblAntipassback.TabIndex = 0;
            this.lblAntipassback.Text = "#안티패스백";
            // 
            // lblFunction
            // 
            this.lblFunction.AutoSize = true;
            this.lblFunction.Location = new System.Drawing.Point(323, 19);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(63, 12);
            this.lblFunction.TabIndex = 0;
            this.lblFunction.Text = "#기능 구분";
            // 
            // lblCurTime
            // 
            this.lblCurTime.AutoSize = true;
            this.lblCurTime.Location = new System.Drawing.Point(115, 263);
            this.lblCurTime.Name = "lblCurTime";
            this.lblCurTime.Size = new System.Drawing.Size(91, 12);
            this.lblCurTime.TabIndex = 0;
            this.lblCurTime.Text = "[Current Time]";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(13, 217);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(35, 12);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "#타입";
            // 
            // chkTimezone
            // 
            this.chkTimezone.AutoSize = true;
            this.chkTimezone.BackColor = System.Drawing.Color.Transparent;
            this.chkTimezone.Checked = false;
            this.chkTimezone.CheckedImg = null;
            this.chkTimezone.CheckText = "#타임존";
            this.chkTimezone.Location = new System.Drawing.Point(15, 242);
            this.chkTimezone.Name = "chkTimezone";
            this.chkTimezone.NotCheckedImg = null;
            this.chkTimezone.Size = new System.Drawing.Size(74, 21);
            this.chkTimezone.TabIndex = 9;
            // 
            // lblRemoteCtrl
            // 
            this.lblRemoteCtrl.AutoSize = true;
            this.lblRemoteCtrl.Location = new System.Drawing.Point(13, 191);
            this.lblRemoteCtrl.Name = "lblRemoteCtrl";
            this.lblRemoteCtrl.Size = new System.Drawing.Size(103, 12);
            this.lblRemoteCtrl.TabIndex = 0;
            this.lblRemoteCtrl.Text = "#출입문 원격 제어";
            // 
            // lblRegDate
            // 
            this.lblRegDate.AutoSize = true;
            this.lblRegDate.Location = new System.Drawing.Point(13, 167);
            this.lblRegDate.Name = "lblRegDate";
            this.lblRegDate.Size = new System.Drawing.Size(63, 12);
            this.lblRegDate.TabIndex = 0;
            this.lblRegDate.Text = "#등록 일시";
            // 
            // lblRemark
            // 
            this.lblRemark.AutoSize = true;
            this.lblRemark.Location = new System.Drawing.Point(321, 99);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(59, 12);
            this.lblRemark.TabIndex = 0;
            this.lblRemark.Text = "#기타사항";
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(13, 137);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(35, 12);
            this.lblLocation.TabIndex = 0;
            this.lblLocation.Text = "#위치";
            // 
            // lblInstallType
            // 
            this.lblInstallType.AutoSize = true;
            this.lblInstallType.Location = new System.Drawing.Point(13, 111);
            this.lblInstallType.Name = "lblInstallType";
            this.lblInstallType.Size = new System.Drawing.Size(63, 12);
            this.lblInstallType.TabIndex = 0;
            this.lblInstallType.Text = "#설치 유형";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(13, 85);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 12);
            this.lblBranch.TabIndex = 0;
            this.lblBranch.Text = "#사업장";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(13, 58);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "#이름";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(13, 31);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(22, 12);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "#ID";
            // 
            // grbAntipassback
            // 
            this.grbAntipassback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.grbAntipassback.Controls.Add(this.lblAreaOut);
            this.grbAntipassback.Controls.Add(this.lblAreaIn);
            this.grbAntipassback.Controls.Add(this.chkSoftPassback);
            this.grbAntipassback.Controls.Add(this.cbbAreaOut);
            this.grbAntipassback.Controls.Add(this.cbbAreaIn);
            this.grbAntipassback.Location = new System.Drawing.Point(671, 236);
            this.grbAntipassback.Name = "grbAntipassback";
            this.grbAntipassback.Size = new System.Drawing.Size(290, 109);
            this.grbAntipassback.TabIndex = 0;
            // 
            // lblAreaOut
            // 
            this.lblAreaOut.AutoSize = true;
            this.lblAreaOut.Location = new System.Drawing.Point(6, 49);
            this.lblAreaOut.Name = "lblAreaOut";
            this.lblAreaOut.Size = new System.Drawing.Size(63, 12);
            this.lblAreaOut.TabIndex = 5;
            this.lblAreaOut.Text = "#구역 출구";
            // 
            // lblAreaIn
            // 
            this.lblAreaIn.AutoSize = true;
            this.lblAreaIn.Location = new System.Drawing.Point(6, 23);
            this.lblAreaIn.Name = "lblAreaIn";
            this.lblAreaIn.Size = new System.Drawing.Size(63, 12);
            this.lblAreaIn.TabIndex = 5;
            this.lblAreaIn.Text = "#구역 입구";
            // 
            // chkSoftPassback
            // 
            this.chkSoftPassback.AutoSize = true;
            this.chkSoftPassback.BackColor = System.Drawing.Color.Transparent;
            this.chkSoftPassback.Checked = false;
            this.chkSoftPassback.CheckedImg = null;
            this.chkSoftPassback.CheckText = "";
            this.chkSoftPassback.Location = new System.Drawing.Point(6, 79);
            this.chkSoftPassback.Name = "chkSoftPassback";
            this.chkSoftPassback.NotCheckedImg = null;
            this.chkSoftPassback.Size = new System.Drawing.Size(110, 18);
            this.chkSoftPassback.TabIndex = 16;
            // 
            // cbbAreaOut
            // 
            this.cbbAreaOut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAreaOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbAreaOut.FormattingEnabled = true;
            this.cbbAreaOut.Location = new System.Drawing.Point(117, 46);
            this.cbbAreaOut.Name = "cbbAreaOut";
            this.cbbAreaOut.Size = new System.Drawing.Size(144, 20);
            this.cbbAreaOut.TabIndex = 15;
            // 
            // cbbAreaIn
            // 
            this.cbbAreaIn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAreaIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbAreaIn.FormattingEnabled = true;
            this.cbbAreaIn.Location = new System.Drawing.Point(117, 20);
            this.cbbAreaIn.Name = "cbbAreaIn";
            this.cbbAreaIn.Size = new System.Drawing.Size(144, 20);
            this.cbbAreaIn.TabIndex = 14;
            // 
            // grbFunction
            // 
            this.grbFunction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.grbFunction.Controls.Add(this.chkWork);
            this.grbFunction.Controls.Add(this.chkSchool);
            this.grbFunction.Controls.Add(this.chkMeal);
            this.grbFunction.Location = new System.Drawing.Point(323, 32);
            this.grbFunction.Name = "grbFunction";
            this.grbFunction.Size = new System.Drawing.Size(290, 48);
            this.grbFunction.TabIndex = 0;
            // 
            // chkWork
            // 
            this.chkWork.AutoSize = true;
            this.chkWork.BackColor = System.Drawing.Color.Transparent;
            this.chkWork.Checked = false;
            this.chkWork.CheckedImg = ((System.Drawing.Image)(resources.GetObject("chkWork.CheckedImg")));
            this.chkWork.CheckText = "#근태관리";
            this.chkWork.Location = new System.Drawing.Point(13, 20);
            this.chkWork.Name = "chkWork";
            this.chkWork.NotCheckedImg = ((System.Drawing.Image)(resources.GetObject("chkWork.NotCheckedImg")));
            this.chkWork.Size = new System.Drawing.Size(90, 23);
            this.chkWork.TabIndex = 11;
            // 
            // chkSchool
            // 
            this.chkSchool.AutoSize = true;
            this.chkSchool.BackColor = System.Drawing.Color.Transparent;
            this.chkSchool.Checked = false;
            this.chkSchool.CheckedImg = null;
            this.chkSchool.CheckText = "#학사관리";
            this.chkSchool.Location = new System.Drawing.Point(197, 20);
            this.chkSchool.Name = "chkSchool";
            this.chkSchool.NotCheckedImg = null;
            this.chkSchool.Size = new System.Drawing.Size(90, 21);
            this.chkSchool.TabIndex = 13;
            // 
            // chkMeal
            // 
            this.chkMeal.AutoSize = true;
            this.chkMeal.BackColor = System.Drawing.Color.Transparent;
            this.chkMeal.Checked = false;
            this.chkMeal.CheckedImg = ((System.Drawing.Image)(resources.GetObject("chkMeal.CheckedImg")));
            this.chkMeal.CheckText = "#식수관리";
            this.chkMeal.Location = new System.Drawing.Point(105, 20);
            this.chkMeal.Name = "chkMeal";
            this.chkMeal.NotCheckedImg = ((System.Drawing.Image)(resources.GetObject("chkMeal.NotCheckedImg")));
            this.chkMeal.Size = new System.Drawing.Size(90, 23);
            this.chkMeal.TabIndex = 12;
            // 
            // dtpRegDate
            // 
            this.dtpRegDate.CustomFormat = "yyyy/MM/dd HH:mm:ss";
            this.dtpRegDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegDate.Location = new System.Drawing.Point(117, 161);
            this.dtpRegDate.Name = "dtpRegDate";
            this.dtpRegDate.Size = new System.Drawing.Size(185, 21);
            this.dtpRegDate.TabIndex = 6;
            // 
            // cbbInstallType
            // 
            this.cbbInstallType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbInstallType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbInstallType.FormattingEnabled = true;
            this.cbbInstallType.Location = new System.Drawing.Point(117, 108);
            this.cbbInstallType.Name = "cbbInstallType";
            this.cbbInstallType.Size = new System.Drawing.Size(185, 20);
            this.cbbInstallType.TabIndex = 4;
            // 
            // cbbTimezone
            // 
            this.cbbTimezone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTimezone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTimezone.FormattingEnabled = true;
            this.cbbTimezone.Location = new System.Drawing.Point(117, 240);
            this.cbbTimezone.Name = "cbbTimezone";
            this.cbbTimezone.Size = new System.Drawing.Size(495, 20);
            this.cbbTimezone.TabIndex = 10;
            this.cbbTimezone.SelectedIndexChanged += new System.EventHandler(this.cbbTimezone_SelectedIndexChanged);
            // 
            // cbbType
            // 
            this.cbbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbType.FormattingEnabled = true;
            this.cbbType.Location = new System.Drawing.Point(117, 214);
            this.cbbType.Name = "cbbType";
            this.cbbType.Size = new System.Drawing.Size(185, 20);
            this.cbbType.TabIndex = 8;
            this.cbbType.SelectedIndexChanged += new System.EventHandler(this.cbbType_SelectedIndexChanged);
            // 
            // cbbRemoteCtrl
            // 
            this.cbbRemoteCtrl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbRemoteCtrl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbRemoteCtrl.FormattingEnabled = true;
            this.cbbRemoteCtrl.Location = new System.Drawing.Point(117, 188);
            this.cbbRemoteCtrl.Name = "cbbRemoteCtrl";
            this.cbbRemoteCtrl.Size = new System.Drawing.Size(185, 20);
            this.cbbRemoteCtrl.TabIndex = 7;
            // 
            // cbbBranch
            // 
            this.cbbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(117, 82);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(185, 20);
            this.cbbBranch.TabIndex = 3;
            this.cbbBranch.SelectedIndexChanged += new System.EventHandler(this.cbbBranch_SelectedIndexChanged);
            // 
            // txtRemark
            // 
            this.txtRemark.Location = new System.Drawing.Point(400, 96);
            this.txtRemark.MaxLength = 255;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(211, 21);
            this.txtRemark.TabIndex = 17;
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(117, 134);
            this.txtLocation.MaxLength = 30;
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(185, 21);
            this.txtLocation.TabIndex = 5;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(117, 55);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(185, 21);
            this.txtName.TabIndex = 2;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(117, 28);
            this.txtID.MaxLength = 8;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(185, 21);
            this.txtID.TabIndex = 1;
            // 
            // grbAdmin
            // 
            this.grbAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.grbAdmin.Controls.Add(this.btnLeftAll);
            this.grbAdmin.Controls.Add(this.btnRightAll);
            this.grbAdmin.Controls.Add(this.btnLeft);
            this.grbAdmin.Controls.Add(this.btnRight);
            this.grbAdmin.Controls.Add(this.lblSelectAdmin);
            this.grbAdmin.Controls.Add(this.lblAbleAdmin);
            this.grbAdmin.Controls.Add(this.lsvSelect);
            this.grbAdmin.Controls.Add(this.lsvAble);
            this.grbAdmin.Location = new System.Drawing.Point(8, 286);
            this.grbAdmin.Name = "grbAdmin";
            this.grbAdmin.Size = new System.Drawing.Size(613, 177);
            this.grbAdmin.TabIndex = 0;
            this.grbAdmin.Text = "#단말기 관리자 지정";
            // 
            // btnLeftAll
            // 
            this.btnLeftAll.BackColor = System.Drawing.Color.Transparent;
            this.btnLeftAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_04;
            this.btnLeftAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeftAll.ButtonDown = null;
            this.btnLeftAll.ButtonEnter = null;
            this.btnLeftAll.ButtonLeave = null;
            this.btnLeftAll.ButtonText = "";
            this.btnLeftAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeftAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeftAll.ButtonTextSize = 1;
            this.btnLeftAll.ButtonUp = null;
            this.btnLeftAll.Location = new System.Drawing.Point(293, 131);
            this.btnLeftAll.Name = "btnLeftAll";
            this.btnLeftAll.Size = new System.Drawing.Size(31, 23);
            this.btnLeftAll.TabIndex = 3;
            this.btnLeftAll.TabStop = false;
            this.btnLeftAll.Click += new System.EventHandler(this.btnLeftAll_Click);
            // 
            // btnRightAll
            // 
            this.btnRightAll.BackColor = System.Drawing.Color.Transparent;
            this.btnRightAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_03;
            this.btnRightAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRightAll.ButtonDown = null;
            this.btnRightAll.ButtonEnter = null;
            this.btnRightAll.ButtonLeave = null;
            this.btnRightAll.ButtonText = "";
            this.btnRightAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRightAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRightAll.ButtonTextSize = 1;
            this.btnRightAll.ButtonUp = null;
            this.btnRightAll.Location = new System.Drawing.Point(293, 105);
            this.btnRightAll.Name = "btnRightAll";
            this.btnRightAll.Size = new System.Drawing.Size(31, 23);
            this.btnRightAll.TabIndex = 3;
            this.btnRightAll.TabStop = false;
            this.btnRightAll.Click += new System.EventHandler(this.btnRightAll_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.BackColor = System.Drawing.Color.Transparent;
            this.btnLeft.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_02;
            this.btnLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeft.ButtonDown = null;
            this.btnLeft.ButtonEnter = null;
            this.btnLeft.ButtonLeave = null;
            this.btnLeft.ButtonText = "";
            this.btnLeft.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeft.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeft.ButtonTextSize = 1;
            this.btnLeft.ButtonUp = null;
            this.btnLeft.Location = new System.Drawing.Point(293, 73);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(31, 23);
            this.btnLeft.TabIndex = 3;
            this.btnLeft.TabStop = false;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.Color.Transparent;
            this.btnRight.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_01;
            this.btnRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRight.ButtonDown = null;
            this.btnRight.ButtonEnter = null;
            this.btnRight.ButtonLeave = null;
            this.btnRight.ButtonText = "";
            this.btnRight.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRight.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRight.ButtonTextSize = 1;
            this.btnRight.ButtonUp = null;
            this.btnRight.Location = new System.Drawing.Point(293, 47);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(31, 23);
            this.btnRight.TabIndex = 3;
            this.btnRight.TabStop = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // lblSelectAdmin
            // 
            this.lblSelectAdmin.AutoSize = true;
            this.lblSelectAdmin.Location = new System.Drawing.Point(328, 17);
            this.lblSelectAdmin.Name = "lblSelectAdmin";
            this.lblSelectAdmin.Size = new System.Drawing.Size(81, 12);
            this.lblSelectAdmin.TabIndex = 0;
            this.lblSelectAdmin.Text = "선택된 관리자";
            // 
            // lblAbleAdmin
            // 
            this.lblAbleAdmin.AutoSize = true;
            this.lblAbleAdmin.Location = new System.Drawing.Point(7, 17);
            this.lblAbleAdmin.Name = "lblAbleAdmin";
            this.lblAbleAdmin.Size = new System.Drawing.Size(97, 12);
            this.lblAbleAdmin.TabIndex = 0;
            this.lblAbleAdmin.Text = "관리 가능 관리자";
            // 
            // lsvSelect
            // 
            this.lsvSelect.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSelectID,
            this.colSelectName});
            this.lsvSelect.FullRowSelect = true;
            this.lsvSelect.GridLines = true;
            this.lsvSelect.Location = new System.Drawing.Point(330, 32);
            this.lsvSelect.Name = "lsvSelect";
            this.lsvSelect.Size = new System.Drawing.Size(277, 139);
            this.lsvSelect.TabIndex = 0;
            this.lsvSelect.UseCompatibleStateImageBehavior = false;
            this.lsvSelect.View = System.Windows.Forms.View.Details;
            // 
            // colSelectName
            // 
            this.colSelectName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colSelectName.Width = 200;
            // 
            // lsvAble
            // 
            this.lsvAble.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAbleID,
            this.colAbleName});
            this.lsvAble.FullRowSelect = true;
            this.lsvAble.GridLines = true;
            this.lsvAble.Location = new System.Drawing.Point(9, 32);
            this.lsvAble.Name = "lsvAble";
            this.lsvAble.Size = new System.Drawing.Size(277, 139);
            this.lsvAble.TabIndex = 0;
            this.lsvAble.UseCompatibleStateImageBehavior = false;
            this.lsvAble.View = System.Windows.Forms.View.Details;
            // 
            // colAbleName
            // 
            this.colAbleName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colAbleName.Width = 200;
            // 
            // localtimer
            // 
            this.localtimer.Enabled = true;
            this.localtimer.Interval = 1000;
            this.localtimer.Tick += new System.EventHandler(this.localtimer_Tick);
            // 
            // cbbPassback
            // 
            this.cbbPassback.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPassback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbPassback.FormattingEnabled = true;
            this.cbbPassback.Location = new System.Drawing.Point(94, 681);
            this.cbbPassback.Name = "cbbPassback";
            this.cbbPassback.Size = new System.Drawing.Size(185, 20);
            this.cbbPassback.TabIndex = 0;
            this.cbbPassback.Visible = false;
            // 
            // lblPassback
            // 
            this.lblPassback.AutoSize = true;
            this.lblPassback.Location = new System.Drawing.Point(34, 684);
            this.lblPassback.Name = "lblPassback";
            this.lblPassback.Size = new System.Drawing.Size(35, 12);
            this.lblPassback.TabIndex = 0;
            this.lblPassback.Text = "#타입";
            this.lblPassback.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(553, 608);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 22;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProcess.BackColor = System.Drawing.Color.Transparent;
            this.btnProcess.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnProcess.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnProcess.ButtonEnter = null;
            this.btnProcess.ButtonLeave = null;
            this.btnProcess.ButtonText = "#프로세스";
            this.btnProcess.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnProcess.ButtonTextColor = System.Drawing.Color.White;
            this.btnProcess.ButtonTextSize = 9;
            this.btnProcess.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnProcess.Location = new System.Drawing.Point(447, 608);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(100, 27);
            this.btnProcess.TabIndex = 21;
            this.btnProcess.TabStop = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // lblBasicInfo
            // 
            this.lblBasicInfo.AutoSize = true;
            this.lblBasicInfo.Location = new System.Drawing.Point(13, 10);
            this.lblBasicInfo.Name = "lblBasicInfo";
            this.lblBasicInfo.Size = new System.Drawing.Size(63, 12);
            this.lblBasicInfo.TabIndex = 0;
            this.lblBasicInfo.Text = "#기본 정보";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.panel1.Controls.Add(this.txtDVRIP);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cbbDVRCh2);
            this.panel1.Controls.Add(this.cbbDVRID);
            this.panel1.Controls.Add(this.cbbDVRCh1);
            this.panel1.Location = new System.Drawing.Point(667, 432);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(613, 45);
            this.panel1.TabIndex = 23;
            // 
            // txtDVRIP
            // 
            this.txtDVRIP.Location = new System.Drawing.Point(212, 12);
            this.txtDVRIP.Name = "txtDVRIP";
            this.txtDVRIP.Size = new System.Drawing.Size(110, 21);
            this.txtDVRIP.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(472, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 12);
            this.label1.TabIndex = 5;
            this.label1.Text = "CH2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(164, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 12);
            this.label4.TabIndex = 5;
            this.label4.Text = "DVR IP";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "DVR ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(335, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 12);
            this.label2.TabIndex = 5;
            this.label2.Text = "CH1";
            // 
            // cbbDVRCh2
            // 
            this.cbbDVRCh2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDVRCh2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbDVRCh2.FormattingEnabled = true;
            this.cbbDVRCh2.Location = new System.Drawing.Point(502, 12);
            this.cbbDVRCh2.Name = "cbbDVRCh2";
            this.cbbDVRCh2.Size = new System.Drawing.Size(100, 20);
            this.cbbDVRCh2.TabIndex = 15;
            // 
            // cbbDVRID
            // 
            this.cbbDVRID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDVRID.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbDVRID.FormattingEnabled = true;
            this.cbbDVRID.Location = new System.Drawing.Point(53, 12);
            this.cbbDVRID.Name = "cbbDVRID";
            this.cbbDVRID.Size = new System.Drawing.Size(100, 20);
            this.cbbDVRID.TabIndex = 14;
            this.cbbDVRID.SelectedIndexChanged += new System.EventHandler(this.cbbDVRID_SelectedIndexChanged);
            // 
            // cbbDVRCh1
            // 
            this.cbbDVRCh1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDVRCh1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbDVRCh1.FormattingEnabled = true;
            this.cbbDVRCh1.Location = new System.Drawing.Point(364, 12);
            this.cbbDVRCh1.Name = "cbbDVRCh1";
            this.cbbDVRCh1.Size = new System.Drawing.Size(100, 20);
            this.cbbDVRCh1.TabIndex = 14;
            // 
            // lblDvrSet
            // 
            this.lblDvrSet.AutoSize = true;
            this.lblDvrSet.Location = new System.Drawing.Point(665, 414);
            this.lblDvrSet.Name = "lblDvrSet";
            this.lblDvrSet.Size = new System.Drawing.Size(77, 12);
            this.lblDvrSet.TabIndex = 0;
            this.lblDvrSet.Text = "#DVR Setting";
            // 
            // btnSetReader
            // 
            this.btnSetReader.AccessibleDescription = "";
            this.btnSetReader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetReader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetReader.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSetReader.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSetReader.ButtonText = "#리더설정";
            this.btnSetReader.ButtonTextColor = System.Drawing.Color.White;
            this.btnSetReader.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSetReader.Location = new System.Drawing.Point(351, 608);
            this.btnSetReader.Name = "btnSetReader";
            this.btnSetReader.Size = new System.Drawing.Size(90, 27);
            this.btnSetReader.TabIndex = 51;
            this.btnSetReader.Visible = false;
            this.btnSetReader.Click += new System.EventHandler(this.btnSetReader_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.lblBasicInfo);
            this.pnlMain.Controls.Add(this.cbbRemoteCtrl);
            this.pnlMain.Controls.Add(this.cbbBranch);
            this.pnlMain.Controls.Add(this.cbbType);
            this.pnlMain.Controls.Add(this.txtRemark);
            this.pnlMain.Controls.Add(this.cbbTimezone);
            this.pnlMain.Controls.Add(this.lblFunction);
            this.pnlMain.Controls.Add(this.txtLocation);
            this.pnlMain.Controls.Add(this.cbbInstallType);
            this.pnlMain.Controls.Add(this.lblCurTime);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblType);
            this.pnlMain.Controls.Add(this.dtpRegDate);
            this.pnlMain.Controls.Add(this.txtID);
            this.pnlMain.Controls.Add(this.chkTimezone);
            this.pnlMain.Controls.Add(this.grbFunction);
            this.pnlMain.Controls.Add(this.grbAdmin);
            this.pnlMain.Controls.Add(this.lblRemoteCtrl);
            this.pnlMain.Controls.Add(this.lblID);
            this.pnlMain.Controls.Add(this.lblName);
            this.pnlMain.Controls.Add(this.lblRegDate);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.lblRemark);
            this.pnlMain.Controls.Add(this.lblInstallType);
            this.pnlMain.Controls.Add(this.lblLocation);
            this.pnlMain.Location = new System.Drawing.Point(40, 123);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(625, 480);
            this.pnlMain.TabIndex = 52;
            // 
            // InfoTerminalFm_Basic
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(620, 65);
            this.ClientSize = new System.Drawing.Size(700, 654);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnSetReader);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.lblDvrSet);
            this.Controls.Add(this.lblPassback);
            this.Controls.Add(this.cbbPassback);
            this.Controls.Add(this.lblAntipassback);
            this.Controls.Add(this.grbAntipassback);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MaximumSize = new System.Drawing.Size(700, 720);
            this.MinimumSize = new System.Drawing.Size(500, 500);
            this.Name = "InfoTerminalFm_Basic";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoTerminalFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.InfoTerminalFm_FormClosing);
            this.Load += new System.EventHandler(this.InfoTerminalFm_Load);
            this.Move += new System.EventHandler(this.InfoTerminalFm_Move);
            this.Resize += new System.EventHandler(this.InfoTerminalFm_Resize);
            this.Controls.SetChildIndex(this.grbAntipassback, 0);
            this.Controls.SetChildIndex(this.lblAntipassback, 0);
            this.Controls.SetChildIndex(this.cbbPassback, 0);
            this.Controls.SetChildIndex(this.lblPassback, 0);
            this.Controls.SetChildIndex(this.lblDvrSet, 0);
            this.Controls.SetChildIndex(this.btnProcess, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.btnSetReader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.grbAntipassback.ResumeLayout(false);
            this.grbAntipassback.PerformLayout();
            this.grbFunction.ResumeLayout(false);
            this.grbFunction.PerformLayout();
            this.grbAdmin.ResumeLayout(false);
            this.grbAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnProcess)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel grbAntipassback;
        private System.Windows.Forms.Panel grbFunction;
        private unis.controls.CheckBoxEx chkSchool;
        private unis.controls.CheckBoxEx chkMeal;
        private unis.controls.CheckBoxEx chkWork;
        private System.Windows.Forms.DateTimePicker dtpRegDate;
        private unis.controls.ComboBoxEx cbbInstallType;
        private unis.controls.ComboBoxEx cbbTimezone;
        private unis.controls.ComboBoxEx cbbType;
        private unis.controls.ComboBoxEx cbbRemoteCtrl;
        private unis.controls.ComboBoxEx cbbBranch;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblCurTime;
        private System.Windows.Forms.Label lblType;
        private unis.controls.CheckBoxEx chkTimezone;
        private System.Windows.Forms.Label lblRemoteCtrl;
        private System.Windows.Forms.Label lblRegDate;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblInstallType;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblAreaOut;
        private System.Windows.Forms.Label lblAreaIn;
        private unis.controls.CheckBoxEx chkSoftPassback;
        private unis.controls.ComboBoxEx cbbAreaOut;
        private unis.controls.ComboBoxEx cbbAreaIn;
        private System.Windows.Forms.Panel grbAdmin;
        private System.Windows.Forms.ListView lsvSelect;
        private System.Windows.Forms.ListView lsvAble;
        private System.Windows.Forms.Label lblAbleAdmin;
        private System.Windows.Forms.Label lblSelectAdmin;
        private System.Windows.Forms.Timer localtimer;
        private unis.controls.ComboBoxEx cbbPassback;
        private System.Windows.Forms.Label lblPassback;
        private System.Windows.Forms.ColumnHeader colSelectID;
        private System.Windows.Forms.ColumnHeader colSelectName;
        private System.Windows.Forms.ColumnHeader colAbleID;
        private System.Windows.Forms.ColumnHeader colAbleName;
        private unis.controls.PictureBoxEx btnRight;
        private unis.controls.PictureBoxEx btnLeft;
        private unis.controls.PictureBoxEx btnRightAll;
        private unis.controls.PictureBoxEx btnLeftAll;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Label lblAntipassback;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnProcess;
        private System.Windows.Forms.Label lblBasicInfo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private unis.controls.ComboBoxEx cbbDVRCh2;
        private unis.controls.ComboBoxEx cbbDVRID;
        private unis.controls.ComboBoxEx cbbDVRCh1;
        private System.Windows.Forms.TextBox txtDVRIP;
        private System.Windows.Forms.Label lblDvrSet;
        private controls.ColorButton btnSetReader;
        private System.Windows.Forms.Panel pnlMain;
    }
}