namespace unis.presentation.view.setting
{
    partial class ucSetConnection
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
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbDBInfo = new unis.controls.GradationGroupBox();
            this.txtUdbServerPort = new unis.controls.TextBoxEx();
            this.txtUdbServerIp = new unis.controls.IPAddressControl();
            this.grbDBConnInfo = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lsvDB = new unis.controls.ListViewEx();
            this.col_db = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_use = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_pw = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_encrypt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbbDatabase = new System.Windows.Forms.ComboBox();
            this.btnDBApply = new unis.controls.RibbonButton();
            this.chkEncrypt = new unis.controls.CheckBoxEx();
            this.txtODBCName = new unis.controls.TextBoxEx();
            this.txtDBLogonPw = new unis.controls.TextBoxEx();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.lblODBCName = new System.Windows.Forms.Label();
            this.lblDBLogonPw = new System.Windows.Forms.Label();
            this.lblDBLogonID = new System.Windows.Forms.Label();
            this.txtLogonID = new unis.controls.TextBoxEx();
            this.lblUnisServerPort = new System.Windows.Forms.Label();
            this.lblUnisServerIP = new System.Windows.Forms.Label();
            this.grbServiceMgr = new unis.controls.GradationGroupBox();
            this.txtServiceMgrIP = new unis.controls.IPAddressControl();
            this.lblServiceMgrPort = new System.Windows.Forms.Label();
            this.lblServiceMgrIP = new System.Windows.Forms.Label();
            this.txtServiceMrgPort = new unis.controls.TextBoxEx();
            this.grbServerInfo = new unis.controls.GradationGroupBox();
            this.txtUnisServerIp = new unis.controls.IPAddressControl();
            this.lblUDBServerPort = new System.Windows.Forms.Label();
            this.lblUDBServerIp = new System.Windows.Forms.Label();
            this.txtUnisServerPort = new unis.controls.TextBoxEx();
            this.grbDBInfo.SuspendLayout();
            this.grbDBConnInfo.SuspendLayout();
            this.grbServiceMgr.SuspendLayout();
            this.grbServerInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 502);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(720, 50);
            this.lblMessage.TabIndex = 1;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // grbDBInfo
            // 
            this.grbDBInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbDBInfo.BackgroundColor = System.Drawing.Color.White;
            this.grbDBInfo.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbDBInfo.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbDBInfo.BorderColor = System.Drawing.Color.Silver;
            this.grbDBInfo.BorderThickness = 1F;
            this.grbDBInfo.Controls.Add(this.txtUdbServerPort);
            this.grbDBInfo.Controls.Add(this.txtUdbServerIp);
            this.grbDBInfo.Controls.Add(this.grbDBConnInfo);
            this.grbDBInfo.Controls.Add(this.lblUnisServerPort);
            this.grbDBInfo.Controls.Add(this.lblUnisServerIP);
            this.grbDBInfo.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbDBInfo.GroupImage = null;
            this.grbDBInfo.GroupTitle = "# 데이터베이스 서버";
            this.grbDBInfo.Location = new System.Drawing.Point(10, 119);
            this.grbDBInfo.Name = "grbDBInfo";
            this.grbDBInfo.Padding = new System.Windows.Forms.Padding(20);
            this.grbDBInfo.PaintGroupBox = false;
            this.grbDBInfo.RoundCorners = 5;
            this.grbDBInfo.ShadowColor = System.Drawing.Color.Silver;
            this.grbDBInfo.ShadowControl = true;
            this.grbDBInfo.ShadowThickness = 3;
            this.grbDBInfo.Size = new System.Drawing.Size(700, 349);
            this.grbDBInfo.TabIndex = 0;
            this.grbDBInfo.MouseEnter += new System.EventHandler(this.ucSetConnection_MouseEnter);
            // 
            // txtUdbServerPort
            // 
            this.txtUdbServerPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtUdbServerPort.ExceptChar = null;
            this.txtUdbServerPort.Location = new System.Drawing.Point(140, 63);
            this.txtUdbServerPort.MaxLength = 5;
            this.txtUdbServerPort.Name = "txtUdbServerPort";
            this.txtUdbServerPort.Size = new System.Drawing.Size(176, 21);
            this.txtUdbServerPort.TabIndex = 4;
            this.txtUdbServerPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUdbServerPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtUdbServerPort.WaterMarkContensText = "";
            this.txtUdbServerPort.TextChanged += new System.EventHandler(this.txtUdbServerPort_TextChanged);
            this.txtUdbServerPort.MouseEnter += new System.EventHandler(this.txtUdbServerPort_MouseEnter);
            // 
            // txtUdbServerIp
            // 
            this.txtUdbServerIp.AllowInternalTab = false;
            this.txtUdbServerIp.AutoHeight = true;
            this.txtUdbServerIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtUdbServerIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtUdbServerIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUdbServerIp.FieldCount = 4;
            this.txtUdbServerIp.Location = new System.Drawing.Point(140, 33);
            this.txtUdbServerIp.Name = "txtUdbServerIp";
            this.txtUdbServerIp.ReadOnly = false;
            this.txtUdbServerIp.Size = new System.Drawing.Size(176, 21);
            this.txtUdbServerIp.TabIndex = 3;
            this.txtUdbServerIp.Text = "...";
            this.txtUdbServerIp.TextChanged += new System.EventHandler(this.txtUdbServerIp_TextChanged);
            this.txtUdbServerIp.MouseEnter += new System.EventHandler(this.txtUdbServerIp_MouseEnter);
            // 
            // grbDBConnInfo
            // 
            this.grbDBConnInfo.Controls.Add(this.lblStatus);
            this.grbDBConnInfo.Controls.Add(this.lsvDB);
            this.grbDBConnInfo.Controls.Add(this.cbbDatabase);
            this.grbDBConnInfo.Controls.Add(this.btnDBApply);
            this.grbDBConnInfo.Controls.Add(this.chkEncrypt);
            this.grbDBConnInfo.Controls.Add(this.txtODBCName);
            this.grbDBConnInfo.Controls.Add(this.txtDBLogonPw);
            this.grbDBConnInfo.Controls.Add(this.lblDatabase);
            this.grbDBConnInfo.Controls.Add(this.lblODBCName);
            this.grbDBConnInfo.Controls.Add(this.lblDBLogonPw);
            this.grbDBConnInfo.Controls.Add(this.lblDBLogonID);
            this.grbDBConnInfo.Controls.Add(this.txtLogonID);
            this.grbDBConnInfo.Location = new System.Drawing.Point(11, 100);
            this.grbDBConnInfo.Name = "grbDBConnInfo";
            this.grbDBConnInfo.Size = new System.Drawing.Size(677, 226);
            this.grbDBConnInfo.TabIndex = 0;
            this.grbDBConnInfo.TabStop = false;
            this.grbDBConnInfo.Text = "#데이터베이스 정보";
            this.grbDBConnInfo.MouseHover += new System.EventHandler(this.grbDBConnInfo_MouseHover);
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(13, 185);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(292, 33);
            this.lblStatus.TabIndex = 0;
            // 
            // lsvDB
            // 
            this.lsvDB.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_db,
            this.col_use,
            this.col_name,
            this.col_id,
            this.col_pw,
            this.col_encrypt});
            this.lsvDB.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvDB.FullRowSelect = true;
            this.lsvDB.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(58)))), ((int)(((byte)(72)))));
            this.lsvDB.Location = new System.Drawing.Point(311, 20);
            this.lsvDB.Message = null;
            this.lsvDB.Name = "lsvDB";
            this.lsvDB.Size = new System.Drawing.Size(355, 200);
            this.lsvDB.SortList = false;
            this.lsvDB.TabIndex = 12;
            this.lsvDB.UseCompatibleStateImageBehavior = false;
            this.lsvDB.View = System.Windows.Forms.View.Details;
            this.lsvDB.SelectedIndexChanged += new System.EventHandler(this.lsvDB_SelectedIndexChanged);
            // 
            // col_db
            // 
            this.col_db.Text = "#DB Name";
            this.col_db.Width = 110;
            // 
            // col_use
            // 
            this.col_use.Text = "IsUsed";
            // 
            // col_name
            // 
            this.col_name.Text = "#ODBC Name";
            this.col_name.Width = 80;
            // 
            // col_id
            // 
            this.col_id.Text = "#Logon ID";
            this.col_id.Width = 80;
            // 
            // col_pw
            // 
            this.col_pw.Text = "#Logon Pw";
            this.col_pw.Width = 0;
            // 
            // col_encrypt
            // 
            this.col_encrypt.Text = "#IsEncrypt";
            // 
            // cbbDatabase
            // 
            this.cbbDatabase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDatabase.FormattingEnabled = true;
            this.cbbDatabase.Location = new System.Drawing.Point(129, 20);
            this.cbbDatabase.Name = "cbbDatabase";
            this.cbbDatabase.Size = new System.Drawing.Size(176, 20);
            this.cbbDatabase.TabIndex = 5;
            this.cbbDatabase.Visible = false;
            this.cbbDatabase.SelectedIndexChanged += new System.EventHandler(this.cbbDatabase_SelectedIndexChanged);
            // 
            // btnDBApply
            // 
            this.btnDBApply.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnDBApply.BackColor = System.Drawing.Color.Transparent;
            this.btnDBApply.ColorBase = System.Drawing.Color.LightGray;
            this.btnDBApply.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnDBApply.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnDBApply.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnDBApply.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDBApply.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnDBApply.FadingSpeed = 35;
            this.btnDBApply.FlatAppearance.BorderSize = 0;
            this.btnDBApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDBApply.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnDBApply.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnDBApply.ImageOffset = 0;
            this.btnDBApply.IsPressed = false;
            this.btnDBApply.KeepPress = false;
            this.btnDBApply.Location = new System.Drawing.Point(233, 148);
            this.btnDBApply.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDBApply.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDBApply.Name = "btnDBApply";
            this.btnDBApply.Radius = 6;
            this.btnDBApply.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDBApply.Size = new System.Drawing.Size(72, 23);
            this.btnDBApply.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDBApply.SplitDistance = 0;
            this.btnDBApply.TabIndex = 10;
            this.btnDBApply.Text = "#적용";
            this.btnDBApply.Title = "";
            this.btnDBApply.UseVisualStyleBackColor = true;
            this.btnDBApply.Click += new System.EventHandler(this.btnDBApply_Click);
            this.btnDBApply.MouseEnter += new System.EventHandler(this.btnDBApply_MouseEnter);
            // 
            // chkEncrypt
            // 
            this.chkEncrypt.BackColor = System.Drawing.Color.Transparent;
            this.chkEncrypt.Checked = false;
            this.chkEncrypt.CheckedImg = null;
            this.chkEncrypt.CheckText = "#Encrypt Logon ID/Pw";
            this.chkEncrypt.Location = new System.Drawing.Point(15, 135);
            this.chkEncrypt.Name = "chkEncrypt";
            this.chkEncrypt.NotCheckedImg = null;
            this.chkEncrypt.Size = new System.Drawing.Size(154, 16);
            this.chkEncrypt.TabIndex = 9;
            // 
            // txtODBCName
            // 
            this.txtODBCName.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtODBCName.ExceptChar = null;
            this.txtODBCName.Location = new System.Drawing.Point(129, 46);
            this.txtODBCName.MaxLength = 32;
            this.txtODBCName.Name = "txtODBCName";
            this.txtODBCName.Size = new System.Drawing.Size(176, 21);
            this.txtODBCName.TabIndex = 6;
            this.txtODBCName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtODBCName.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtODBCName.WaterMarkContensText = "";
            // 
            // txtDBLogonPw
            // 
            this.txtDBLogonPw.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtDBLogonPw.ExceptChar = null;
            this.txtDBLogonPw.Location = new System.Drawing.Point(129, 100);
            this.txtDBLogonPw.MaxLength = 24;
            this.txtDBLogonPw.Name = "txtDBLogonPw";
            this.txtDBLogonPw.PasswordChar = '*';
            this.txtDBLogonPw.Size = new System.Drawing.Size(176, 21);
            this.txtDBLogonPw.TabIndex = 8;
            this.txtDBLogonPw.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDBLogonPw.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDBLogonPw.WaterMarkContensText = "";
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(13, 28);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(58, 12);
            this.lblDatabase.TabIndex = 0;
            this.lblDatabase.Text = "Database";
            this.lblDatabase.Visible = false;
            // 
            // lblODBCName
            // 
            this.lblODBCName.AutoSize = true;
            this.lblODBCName.Location = new System.Drawing.Point(13, 50);
            this.lblODBCName.Name = "lblODBCName";
            this.lblODBCName.Size = new System.Drawing.Size(83, 12);
            this.lblODBCName.TabIndex = 0;
            this.lblODBCName.Text = "#ODBC Name";
            // 
            // lblDBLogonPw
            // 
            this.lblDBLogonPw.AutoSize = true;
            this.lblDBLogonPw.Location = new System.Drawing.Point(13, 104);
            this.lblDBLogonPw.Name = "lblDBLogonPw";
            this.lblDBLogonPw.Size = new System.Drawing.Size(68, 12);
            this.lblDBLogonPw.TabIndex = 0;
            this.lblDBLogonPw.Text = "#Logon Pw";
            // 
            // lblDBLogonID
            // 
            this.lblDBLogonID.AutoSize = true;
            this.lblDBLogonID.Location = new System.Drawing.Point(13, 77);
            this.lblDBLogonID.Name = "lblDBLogonID";
            this.lblDBLogonID.Size = new System.Drawing.Size(61, 12);
            this.lblDBLogonID.TabIndex = 0;
            this.lblDBLogonID.Text = "#Logon ID";
            // 
            // txtLogonID
            // 
            this.txtLogonID.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtLogonID.ExceptChar = null;
            this.txtLogonID.Location = new System.Drawing.Point(129, 73);
            this.txtLogonID.MaxLength = 24;
            this.txtLogonID.Name = "txtLogonID";
            this.txtLogonID.Size = new System.Drawing.Size(176, 21);
            this.txtLogonID.TabIndex = 7;
            this.txtLogonID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLogonID.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtLogonID.WaterMarkContensText = "";
            // 
            // lblUnisServerPort
            // 
            this.lblUnisServerPort.AutoSize = true;
            this.lblUnisServerPort.Location = new System.Drawing.Point(24, 67);
            this.lblUnisServerPort.Name = "lblUnisServerPort";
            this.lblUnisServerPort.Size = new System.Drawing.Size(63, 12);
            this.lblUnisServerPort.TabIndex = 0;
            this.lblUnisServerPort.Text = "#접속 포트";
            this.lblUnisServerPort.MouseEnter += new System.EventHandler(this.txtUnisServerPort_MouseEnter);
            // 
            // lblUnisServerIP
            // 
            this.lblUnisServerIP.AutoSize = true;
            this.lblUnisServerIP.Location = new System.Drawing.Point(24, 37);
            this.lblUnisServerIP.Name = "lblUnisServerIP";
            this.lblUnisServerIP.Size = new System.Drawing.Size(75, 12);
            this.lblUnisServerIP.TabIndex = 0;
            this.lblUnisServerIP.Text = "#아이피 주소";
            this.lblUnisServerIP.MouseEnter += new System.EventHandler(this.txtUnisServerIp_MouseEnter);
            // 
            // grbServiceMgr
            // 
            this.grbServiceMgr.BackgroundColor = System.Drawing.Color.White;
            this.grbServiceMgr.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbServiceMgr.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbServiceMgr.BorderColor = System.Drawing.Color.Silver;
            this.grbServiceMgr.BorderThickness = 1F;
            this.grbServiceMgr.Controls.Add(this.txtServiceMgrIP);
            this.grbServiceMgr.Controls.Add(this.lblServiceMgrPort);
            this.grbServiceMgr.Controls.Add(this.lblServiceMgrIP);
            this.grbServiceMgr.Controls.Add(this.txtServiceMrgPort);
            this.grbServiceMgr.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbServiceMgr.GroupImage = null;
            this.grbServiceMgr.GroupTitle = "# 서비스 관리자";
            this.grbServiceMgr.Location = new System.Drawing.Point(358, 10);
            this.grbServiceMgr.Name = "grbServiceMgr";
            this.grbServiceMgr.Padding = new System.Windows.Forms.Padding(20);
            this.grbServiceMgr.PaintGroupBox = false;
            this.grbServiceMgr.RoundCorners = 5;
            this.grbServiceMgr.ShadowColor = System.Drawing.Color.Silver;
            this.grbServiceMgr.ShadowControl = true;
            this.grbServiceMgr.ShadowThickness = 3;
            this.grbServiceMgr.Size = new System.Drawing.Size(344, 103);
            this.grbServiceMgr.TabIndex = 0;
            this.grbServiceMgr.MouseEnter += new System.EventHandler(this.ucSetConnection_MouseEnter);
            // 
            // txtServiceMgrIP
            // 
            this.txtServiceMgrIP.AllowInternalTab = false;
            this.txtServiceMgrIP.AutoHeight = true;
            this.txtServiceMgrIP.BackColor = System.Drawing.SystemColors.Window;
            this.txtServiceMgrIP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtServiceMgrIP.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtServiceMgrIP.Enabled = false;
            this.txtServiceMgrIP.FieldCount = 4;
            this.txtServiceMgrIP.Location = new System.Drawing.Point(140, 33);
            this.txtServiceMgrIP.Name = "txtServiceMgrIP";
            this.txtServiceMgrIP.ReadOnly = false;
            this.txtServiceMgrIP.Size = new System.Drawing.Size(176, 21);
            this.txtServiceMgrIP.TabIndex = 13;
            this.txtServiceMgrIP.Text = "...";
            this.txtServiceMgrIP.TextChanged += new System.EventHandler(this.txtUnisServerIp_TextChanged);
            this.txtServiceMgrIP.MouseEnter += new System.EventHandler(this.txtUnisServerIp_MouseEnter);
            // 
            // lblServiceMgrPort
            // 
            this.lblServiceMgrPort.AutoSize = true;
            this.lblServiceMgrPort.Location = new System.Drawing.Point(24, 67);
            this.lblServiceMgrPort.Name = "lblServiceMgrPort";
            this.lblServiceMgrPort.Size = new System.Drawing.Size(63, 12);
            this.lblServiceMgrPort.TabIndex = 0;
            this.lblServiceMgrPort.Text = "#접속 포트";
            this.lblServiceMgrPort.MouseEnter += new System.EventHandler(this.txtUdbServerPort_MouseEnter);
            // 
            // lblServiceMgrIP
            // 
            this.lblServiceMgrIP.AutoSize = true;
            this.lblServiceMgrIP.Enabled = false;
            this.lblServiceMgrIP.Location = new System.Drawing.Point(24, 37);
            this.lblServiceMgrIP.Name = "lblServiceMgrIP";
            this.lblServiceMgrIP.Size = new System.Drawing.Size(75, 12);
            this.lblServiceMgrIP.TabIndex = 0;
            this.lblServiceMgrIP.Text = "#아이피 주소";
            this.lblServiceMgrIP.MouseEnter += new System.EventHandler(this.txtUdbServerIp_MouseEnter);
            // 
            // txtServiceMrgPort
            // 
            this.txtServiceMrgPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtServiceMrgPort.ExceptChar = null;
            this.txtServiceMrgPort.Location = new System.Drawing.Point(140, 63);
            this.txtServiceMrgPort.MaxLength = 5;
            this.txtServiceMrgPort.Name = "txtServiceMrgPort";
            this.txtServiceMrgPort.Size = new System.Drawing.Size(176, 21);
            this.txtServiceMrgPort.TabIndex = 14;
            this.txtServiceMrgPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtServiceMrgPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtServiceMrgPort.WaterMarkContensText = "";
            this.txtServiceMrgPort.TextChanged += new System.EventHandler(this.txtServiceMrgPort_TextChanged);
            this.txtServiceMrgPort.MouseEnter += new System.EventHandler(this.txtUnisServerPort_MouseEnter);
            // 
            // grbServerInfo
            // 
            this.grbServerInfo.BackgroundColor = System.Drawing.Color.White;
            this.grbServerInfo.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbServerInfo.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbServerInfo.BorderColor = System.Drawing.Color.Silver;
            this.grbServerInfo.BorderThickness = 1F;
            this.grbServerInfo.Controls.Add(this.txtUnisServerIp);
            this.grbServerInfo.Controls.Add(this.lblUDBServerPort);
            this.grbServerInfo.Controls.Add(this.lblUDBServerIp);
            this.grbServerInfo.Controls.Add(this.txtUnisServerPort);
            this.grbServerInfo.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbServerInfo.GroupImage = null;
            this.grbServerInfo.GroupTitle = "# 인증 서버";
            this.grbServerInfo.Location = new System.Drawing.Point(10, 10);
            this.grbServerInfo.Name = "grbServerInfo";
            this.grbServerInfo.Padding = new System.Windows.Forms.Padding(20);
            this.grbServerInfo.PaintGroupBox = false;
            this.grbServerInfo.RoundCorners = 5;
            this.grbServerInfo.ShadowColor = System.Drawing.Color.Silver;
            this.grbServerInfo.ShadowControl = true;
            this.grbServerInfo.ShadowThickness = 3;
            this.grbServerInfo.Size = new System.Drawing.Size(344, 103);
            this.grbServerInfo.TabIndex = 0;
            this.grbServerInfo.MouseEnter += new System.EventHandler(this.ucSetConnection_MouseEnter);
            // 
            // txtUnisServerIp
            // 
            this.txtUnisServerIp.AllowInternalTab = false;
            this.txtUnisServerIp.AutoHeight = true;
            this.txtUnisServerIp.BackColor = System.Drawing.SystemColors.Window;
            this.txtUnisServerIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.txtUnisServerIp.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUnisServerIp.FieldCount = 4;
            this.txtUnisServerIp.Location = new System.Drawing.Point(140, 33);
            this.txtUnisServerIp.Name = "txtUnisServerIp";
            this.txtUnisServerIp.ReadOnly = false;
            this.txtUnisServerIp.Size = new System.Drawing.Size(176, 21);
            this.txtUnisServerIp.TabIndex = 1;
            this.txtUnisServerIp.Text = "...";
            this.txtUnisServerIp.TextChanged += new System.EventHandler(this.txtUnisServerIp_TextChanged);
            this.txtUnisServerIp.MouseEnter += new System.EventHandler(this.txtUnisServerIp_MouseEnter);
            // 
            // lblUDBServerPort
            // 
            this.lblUDBServerPort.AutoSize = true;
            this.lblUDBServerPort.Location = new System.Drawing.Point(24, 67);
            this.lblUDBServerPort.Name = "lblUDBServerPort";
            this.lblUDBServerPort.Size = new System.Drawing.Size(63, 12);
            this.lblUDBServerPort.TabIndex = 0;
            this.lblUDBServerPort.Text = "#접속 포트";
            this.lblUDBServerPort.MouseEnter += new System.EventHandler(this.txtUdbServerPort_MouseEnter);
            // 
            // lblUDBServerIp
            // 
            this.lblUDBServerIp.AutoSize = true;
            this.lblUDBServerIp.Location = new System.Drawing.Point(24, 37);
            this.lblUDBServerIp.Name = "lblUDBServerIp";
            this.lblUDBServerIp.Size = new System.Drawing.Size(75, 12);
            this.lblUDBServerIp.TabIndex = 0;
            this.lblUDBServerIp.Text = "#아이피 주소";
            this.lblUDBServerIp.MouseEnter += new System.EventHandler(this.txtUdbServerIp_MouseEnter);
            // 
            // txtUnisServerPort
            // 
            this.txtUnisServerPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtUnisServerPort.ExceptChar = null;
            this.txtUnisServerPort.Location = new System.Drawing.Point(140, 63);
            this.txtUnisServerPort.MaxLength = 5;
            this.txtUnisServerPort.Name = "txtUnisServerPort";
            this.txtUnisServerPort.Size = new System.Drawing.Size(176, 21);
            this.txtUnisServerPort.TabIndex = 2;
            this.txtUnisServerPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUnisServerPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtUnisServerPort.WaterMarkContensText = "";
            this.txtUnisServerPort.TextChanged += new System.EventHandler(this.txtUnisServerPort_TextChanged);
            this.txtUnisServerPort.MouseEnter += new System.EventHandler(this.txtUnisServerPort_MouseEnter);
            // 
            // ucSetConnection
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grbDBInfo);
            this.Controls.Add(this.grbServiceMgr);
            this.Controls.Add(this.grbServerInfo);
            this.Name = "ucSetConnection";
            this.Size = new System.Drawing.Size(720, 552);
            this.MouseEnter += new System.EventHandler(this.ucSetConnection_MouseEnter);
            this.grbDBInfo.ResumeLayout(false);
            this.grbDBInfo.PerformLayout();
            this.grbDBConnInfo.ResumeLayout(false);
            this.grbDBConnInfo.PerformLayout();
            this.grbServiceMgr.ResumeLayout(false);
            this.grbServiceMgr.PerformLayout();
            this.grbServerInfo.ResumeLayout(false);
            this.grbServerInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.GradationGroupBox grbServerInfo;
        private unis.controls.TextBoxEx txtUdbServerPort;
        private System.Windows.Forms.Label lblUDBServerPort;
        private System.Windows.Forms.Label lblUDBServerIp;
        private unis.controls.GradationGroupBox grbDBInfo;
        private unis.controls.TextBoxEx txtUnisServerPort;
        private System.Windows.Forms.Label lblUnisServerPort;
        private System.Windows.Forms.Label lblUnisServerIP;
        private unis.controls.RibbonLabel lblMessage;
        private System.Windows.Forms.GroupBox grbDBConnInfo;
        private unis.controls.TextBoxEx txtODBCName;
        private unis.controls.TextBoxEx txtDBLogonPw;
        private System.Windows.Forms.Label lblODBCName;
        private System.Windows.Forms.Label lblDBLogonPw;
        private System.Windows.Forms.Label lblDBLogonID;
        private unis.controls.TextBoxEx txtLogonID;
        public controls.IPAddressControl txtUdbServerIp;
        public controls.IPAddressControl txtUnisServerIp;
        private controls.CheckBoxEx chkEncrypt;
        private controls.RibbonButton btnDBApply;
        private System.Windows.Forms.ComboBox cbbDatabase;
        private System.Windows.Forms.Label lblDatabase;
        private controls.ListViewEx lsvDB;
        private System.Windows.Forms.ColumnHeader col_db;
        private System.Windows.Forms.ColumnHeader col_use;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_pw;
        private System.Windows.Forms.ColumnHeader col_encrypt;
        private System.Windows.Forms.Label lblStatus;
        private controls.GradationGroupBox grbServiceMgr;
        public controls.IPAddressControl txtServiceMgrIP;
        private System.Windows.Forms.Label lblServiceMgrPort;
        private System.Windows.Forms.Label lblServiceMgrIP;
        private controls.TextBoxEx txtServiceMrgPort;
    }
}
