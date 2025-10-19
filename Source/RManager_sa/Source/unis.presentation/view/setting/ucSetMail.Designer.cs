namespace unis.presentation.view.setting
{
    partial class ucSetMail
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
            this.chkUseMail = new unis.controls.CheckBoxEx();
            this.chkAttachPicture = new unis.controls.CheckBoxEx();
            this.cbbSetSecurity = new System.Windows.Forms.ComboBox();
            this.lblSetSecurity = new System.Windows.Forms.Label();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.chkDuress = new unis.controls.CheckBoxEx();
            this.chkMatchingFail = new unis.controls.CheckBoxEx();
            this.chkEmergency = new unis.controls.CheckBoxEx();
            this.chkBlacklist = new unis.controls.CheckBoxEx();
            this.chkLockError = new unis.controls.CheckBoxEx();
            this.chkDoorPick = new unis.controls.CheckBoxEx();
            this.chkExternal = new unis.controls.CheckBoxEx();
            this.chkNotClose = new unis.controls.CheckBoxEx();
            this.chkCoverOpen = new unis.controls.CheckBoxEx();
            this.chkDisconnect = new unis.controls.CheckBoxEx();
            this.grbMailConfig = new unis.controls.GradationGroupBox();
            this.txtPort = new unis.controls.TextBoxEx();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.txtBCC = new System.Windows.Forms.TextBox();
            this.txtCC = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.txtSender = new System.Windows.Forms.TextBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblBCC = new System.Windows.Forms.Label();
            this.lblCC = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblAddrSample = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.lblSender = new System.Windows.Forms.Label();
            this.lblPwd = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.taskPane1 = new XPExplorerBar.TaskPane();
            this.expando_basic = new XPExplorerBar.Expando();
            this.expando_acu = new XPExplorerBar.Expando();
            this.chkMedical = new unis.controls.CheckBoxEx();
            this.chkFireAlarms = new unis.controls.CheckBoxEx();
            this.chkPanicAlarms = new unis.controls.CheckBoxEx();
            this.chkBurglarAlarms = new unis.controls.CheckBoxEx();
            this.chkGeneralAlarms = new unis.controls.CheckBoxEx();
            this.chkHourNonBurglary = new unis.controls.CheckBoxEx();
            this.chkSystemPeripheralTroubles = new unis.controls.CheckBoxEx();
            this.chkSounderTroubles = new unis.controls.CheckBoxEx();
            this.chkSystemTroubles = new unis.controls.CheckBoxEx();
            this.chkFireSupervisory = new unis.controls.CheckBoxEx();
            this.chkCommDisables = new unis.controls.CheckBoxEx();
            this.chkSystemPeripheralDisables = new unis.controls.CheckBoxEx();
            this.chkSounderDisables = new unis.controls.CheckBoxEx();
            this.chkSystemDisables = new unis.controls.CheckBoxEx();
            this.chkAccessControl = new unis.controls.CheckBoxEx();
            this.chkRemoteAccess = new unis.controls.CheckBoxEx();
            this.chkOpenClose = new unis.controls.CheckBoxEx();
            this.chkSensor = new unis.controls.CheckBoxEx();
            this.chkProtectionLoop = new unis.controls.CheckBoxEx();
            this.chkCommTroubles = new unis.controls.CheckBoxEx();
            this.chkMiscellaneous = new unis.controls.CheckBoxEx();
            this.chkSpecialCodes = new unis.controls.CheckBoxEx();
            this.chkPersonnelMonitoring = new unis.controls.CheckBoxEx();
            this.chkScheduling = new unis.controls.CheckBoxEx();
            this.chkEventLog = new unis.controls.CheckBoxEx();
            this.chkTestMisc = new unis.controls.CheckBoxEx();
            this.chkBypasses = new unis.controls.CheckBoxEx();
            this.chkExpand = new unis.controls.CheckBoxEx();
            this.chkNoPermission = new unis.controls.CheckBoxEx();
            this.grbMailConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).BeginInit();
            this.taskPane1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_basic)).BeginInit();
            this.expando_basic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_acu)).BeginInit();
            this.expando_acu.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkUseMail
            // 
            this.chkUseMail.AutoSize = true;
            this.chkUseMail.BackColor = System.Drawing.Color.Transparent;
            this.chkUseMail.Checked = false;
            this.chkUseMail.CheckedImg = null;
            this.chkUseMail.CheckText = "#메일 서비스 사용함";
            this.chkUseMail.Location = new System.Drawing.Point(15, 17);
            this.chkUseMail.Name = "chkUseMail";
            this.chkUseMail.NotCheckedImg = null;
            this.chkUseMail.Size = new System.Drawing.Size(137, 19);
            this.chkUseMail.TabIndex = 0;
            this.chkUseMail.CheckedChanged += new System.EventHandler(this.chkUseMail_CheckedChanged);
            this.chkUseMail.MouseEnter += new System.EventHandler(this.chkUseMail_MouseEnter);
            // 
            // chkAttachPicture
            // 
            this.chkAttachPicture.AutoSize = true;
            this.chkAttachPicture.BackColor = System.Drawing.Color.Transparent;
            this.chkAttachPicture.Checked = false;
            this.chkAttachPicture.CheckedImg = null;
            this.chkAttachPicture.CheckText = "#사진 첨부함";
            this.chkAttachPicture.Location = new System.Drawing.Point(177, 17);
            this.chkAttachPicture.Name = "chkAttachPicture";
            this.chkAttachPicture.NotCheckedImg = null;
            this.chkAttachPicture.Size = new System.Drawing.Size(97, 19);
            this.chkAttachPicture.TabIndex = 1;
            this.chkAttachPicture.CheckedChanged += new System.EventHandler(this.chkAttachPicture_CheckedChanged);
            this.chkAttachPicture.MouseEnter += new System.EventHandler(this.chkAttachPicture_MouseEnter);
            // 
            // cbbSetSecurity
            // 
            this.cbbSetSecurity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSetSecurity.FormattingEnabled = true;
            this.cbbSetSecurity.Location = new System.Drawing.Point(441, 17);
            this.cbbSetSecurity.Name = "cbbSetSecurity";
            this.cbbSetSecurity.Size = new System.Drawing.Size(121, 20);
            this.cbbSetSecurity.TabIndex = 2;
            this.cbbSetSecurity.SelectedIndexChanged += new System.EventHandler(this.cbbSetSecurity_SelectedIndexChanged);
            this.cbbSetSecurity.MouseEnter += new System.EventHandler(this.cbbSetSecurity_MouseEnter);
            // 
            // lblSetSecurity
            // 
            this.lblSetSecurity.AutoSize = true;
            this.lblSetSecurity.Location = new System.Drawing.Point(347, 18);
            this.lblSetSecurity.Name = "lblSetSecurity";
            this.lblSetSecurity.Size = new System.Drawing.Size(63, 12);
            this.lblSetSecurity.TabIndex = 5;
            this.lblSetSecurity.Text = "#보안 형태";
            this.lblSetSecurity.MouseEnter += new System.EventHandler(this.cbbSetSecurity_MouseEnter);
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
            this.lblMessage.Size = new System.Drawing.Size(703, 50);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // chkDuress
            // 
            this.chkDuress.AutoSize = true;
            this.chkDuress.BackColor = System.Drawing.Color.Transparent;
            this.chkDuress.Checked = false;
            this.chkDuress.CheckedImg = null;
            this.chkDuress.CheckText = "#협박지문";
            this.chkDuress.Location = new System.Drawing.Point(195, 123);
            this.chkDuress.Name = "chkDuress";
            this.chkDuress.NotCheckedImg = null;
            this.chkDuress.Size = new System.Drawing.Size(85, 19);
            this.chkDuress.TabIndex = 21;
            this.chkDuress.CheckedChanged += new System.EventHandler(this.chkDuress_CheckedChanged);
            // 
            // chkMatchingFail
            // 
            this.chkMatchingFail.AutoSize = true;
            this.chkMatchingFail.BackColor = System.Drawing.Color.Transparent;
            this.chkMatchingFail.Checked = false;
            this.chkMatchingFail.CheckedImg = null;
            this.chkMatchingFail.CheckText = "#인증 실패";
            this.chkMatchingFail.Location = new System.Drawing.Point(195, 79);
            this.chkMatchingFail.Name = "chkMatchingFail";
            this.chkMatchingFail.NotCheckedImg = null;
            this.chkMatchingFail.Size = new System.Drawing.Size(88, 19);
            this.chkMatchingFail.TabIndex = 20;
            this.chkMatchingFail.CheckedChanged += new System.EventHandler(this.chkMatchingFail_CheckedChanged);
            // 
            // chkEmergency
            // 
            this.chkEmergency.AutoSize = true;
            this.chkEmergency.BackColor = System.Drawing.Color.Transparent;
            this.chkEmergency.Checked = false;
            this.chkEmergency.CheckedImg = null;
            this.chkEmergency.CheckText = "#상황 감지";
            this.chkEmergency.Location = new System.Drawing.Point(15, 145);
            this.chkEmergency.Name = "chkEmergency";
            this.chkEmergency.NotCheckedImg = null;
            this.chkEmergency.Size = new System.Drawing.Size(88, 19);
            this.chkEmergency.TabIndex = 17;
            this.chkEmergency.CheckedChanged += new System.EventHandler(this.chkEmergency_CheckedChanged);
            // 
            // chkBlacklist
            // 
            this.chkBlacklist.AutoSize = true;
            this.chkBlacklist.BackColor = System.Drawing.Color.Transparent;
            this.chkBlacklist.Checked = false;
            this.chkBlacklist.CheckedImg = null;
            this.chkBlacklist.CheckText = "#블랙리스트 인증시도";
            this.chkBlacklist.Location = new System.Drawing.Point(195, 57);
            this.chkBlacklist.Name = "chkBlacklist";
            this.chkBlacklist.NotCheckedImg = null;
            this.chkBlacklist.Size = new System.Drawing.Size(149, 19);
            this.chkBlacklist.TabIndex = 19;
            this.chkBlacklist.CheckedChanged += new System.EventHandler(this.chkBlacklist_CheckedChanged);
            // 
            // chkLockError
            // 
            this.chkLockError.AutoSize = true;
            this.chkLockError.BackColor = System.Drawing.Color.Transparent;
            this.chkLockError.Checked = false;
            this.chkLockError.CheckedImg = null;
            this.chkLockError.CheckText = "#도어락 고장";
            this.chkLockError.Location = new System.Drawing.Point(15, 123);
            this.chkLockError.Name = "chkLockError";
            this.chkLockError.NotCheckedImg = null;
            this.chkLockError.Size = new System.Drawing.Size(100, 19);
            this.chkLockError.TabIndex = 16;
            this.chkLockError.CheckedChanged += new System.EventHandler(this.chkLockError_CheckedChanged);
            // 
            // chkDoorPick
            // 
            this.chkDoorPick.AutoSize = true;
            this.chkDoorPick.BackColor = System.Drawing.Color.Transparent;
            this.chkDoorPick.Checked = false;
            this.chkDoorPick.CheckedImg = null;
            this.chkDoorPick.CheckText = "#강제 침입";
            this.chkDoorPick.Location = new System.Drawing.Point(15, 79);
            this.chkDoorPick.Name = "chkDoorPick";
            this.chkDoorPick.NotCheckedImg = null;
            this.chkDoorPick.Size = new System.Drawing.Size(88, 19);
            this.chkDoorPick.TabIndex = 14;
            this.chkDoorPick.CheckedChanged += new System.EventHandler(this.chkDoorPick_CheckedChanged);
            // 
            // chkExternal
            // 
            this.chkExternal.AutoSize = true;
            this.chkExternal.BackColor = System.Drawing.Color.Transparent;
            this.chkExternal.Checked = false;
            this.chkExternal.CheckedImg = null;
            this.chkExternal.CheckText = "#외부 신호";
            this.chkExternal.Location = new System.Drawing.Point(195, 35);
            this.chkExternal.Name = "chkExternal";
            this.chkExternal.NotCheckedImg = null;
            this.chkExternal.Size = new System.Drawing.Size(88, 19);
            this.chkExternal.TabIndex = 18;
            this.chkExternal.CheckedChanged += new System.EventHandler(this.chkExternal_CheckedChanged);
            // 
            // chkNotClose
            // 
            this.chkNotClose.AutoSize = true;
            this.chkNotClose.BackColor = System.Drawing.Color.Transparent;
            this.chkNotClose.Checked = false;
            this.chkNotClose.CheckedImg = null;
            this.chkNotClose.CheckText = "#문열림 방지";
            this.chkNotClose.Location = new System.Drawing.Point(15, 101);
            this.chkNotClose.Name = "chkNotClose";
            this.chkNotClose.NotCheckedImg = null;
            this.chkNotClose.Size = new System.Drawing.Size(100, 19);
            this.chkNotClose.TabIndex = 15;
            this.chkNotClose.CheckedChanged += new System.EventHandler(this.chkNotClose_CheckedChanged);
            // 
            // chkCoverOpen
            // 
            this.chkCoverOpen.AutoSize = true;
            this.chkCoverOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkCoverOpen.Checked = false;
            this.chkCoverOpen.CheckedImg = null;
            this.chkCoverOpen.CheckText = "#단말기 분리";
            this.chkCoverOpen.Location = new System.Drawing.Point(15, 57);
            this.chkCoverOpen.Name = "chkCoverOpen";
            this.chkCoverOpen.NotCheckedImg = null;
            this.chkCoverOpen.Size = new System.Drawing.Size(100, 19);
            this.chkCoverOpen.TabIndex = 13;
            this.chkCoverOpen.CheckedChanged += new System.EventHandler(this.chkCoverOpen_CheckedChanged);
            // 
            // chkDisconnect
            // 
            this.chkDisconnect.AutoSize = true;
            this.chkDisconnect.BackColor = System.Drawing.Color.Transparent;
            this.chkDisconnect.Checked = false;
            this.chkDisconnect.CheckedImg = null;
            this.chkDisconnect.CheckText = "#단말기 단절";
            this.chkDisconnect.Location = new System.Drawing.Point(15, 35);
            this.chkDisconnect.Name = "chkDisconnect";
            this.chkDisconnect.NotCheckedImg = null;
            this.chkDisconnect.Size = new System.Drawing.Size(100, 19);
            this.chkDisconnect.TabIndex = 12;
            this.chkDisconnect.CheckedChanged += new System.EventHandler(this.chkDisconnect_CheckedChanged);
            // 
            // grbMailConfig
            // 
            this.grbMailConfig.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbMailConfig.BackgroundColor = System.Drawing.Color.White;
            this.grbMailConfig.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbMailConfig.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbMailConfig.BorderColor = System.Drawing.Color.Silver;
            this.grbMailConfig.BorderThickness = 1F;
            this.grbMailConfig.Controls.Add(this.txtPort);
            this.grbMailConfig.Controls.Add(this.txtServer);
            this.grbMailConfig.Controls.Add(this.txtBCC);
            this.grbMailConfig.Controls.Add(this.txtCC);
            this.grbMailConfig.Controls.Add(this.txtTo);
            this.grbMailConfig.Controls.Add(this.txtSender);
            this.grbMailConfig.Controls.Add(this.txtPwd);
            this.grbMailConfig.Controls.Add(this.txtFrom);
            this.grbMailConfig.Controls.Add(this.txtID);
            this.grbMailConfig.Controls.Add(this.lblBCC);
            this.grbMailConfig.Controls.Add(this.lblCC);
            this.grbMailConfig.Controls.Add(this.lblTo);
            this.grbMailConfig.Controls.Add(this.lblAddrSample);
            this.grbMailConfig.Controls.Add(this.lblFrom);
            this.grbMailConfig.Controls.Add(this.lblID);
            this.grbMailConfig.Controls.Add(this.lblSender);
            this.grbMailConfig.Controls.Add(this.lblPwd);
            this.grbMailConfig.Controls.Add(this.lblPort);
            this.grbMailConfig.Controls.Add(this.lblServer);
            this.grbMailConfig.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbMailConfig.GroupImage = null;
            this.grbMailConfig.GroupTitle = "# 메일 설정 값";
            this.grbMailConfig.Location = new System.Drawing.Point(15, 44);
            this.grbMailConfig.Name = "grbMailConfig";
            this.grbMailConfig.Padding = new System.Windows.Forms.Padding(20);
            this.grbMailConfig.PaintGroupBox = false;
            this.grbMailConfig.RoundCorners = 5;
            this.grbMailConfig.ShadowColor = System.Drawing.Color.Silver;
            this.grbMailConfig.ShadowControl = true;
            this.grbMailConfig.ShadowThickness = 3;
            this.grbMailConfig.Size = new System.Drawing.Size(681, 225);
            this.grbMailConfig.TabIndex = 1;
            this.grbMailConfig.MouseEnter += new System.EventHandler(this.ucSetMail_MouseEnter);
            // 
            // txtPort
            // 
            this.txtPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPort.ExceptChar = null;
            this.txtPort.Location = new System.Drawing.Point(447, 33);
            this.txtPort.MaxLength = 5;
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(105, 21);
            this.txtPort.TabIndex = 4;
            this.txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPort.WaterMarkContensText = "";
            this.txtPort.TextChanged += new System.EventHandler(this.txtPort_TextChanged);
            this.txtPort.MouseEnter += new System.EventHandler(this.txtPort_MouseEnter);
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(135, 33);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(176, 21);
            this.txtServer.TabIndex = 3;
            this.txtServer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtServer.TextChanged += new System.EventHandler(this.txtServer_TextChanged);
            this.txtServer.MouseEnter += new System.EventHandler(this.txtServer_MouseEnter);
            // 
            // txtBCC
            // 
            this.txtBCC.Location = new System.Drawing.Point(135, 187);
            this.txtBCC.Name = "txtBCC";
            this.txtBCC.Size = new System.Drawing.Size(417, 21);
            this.txtBCC.TabIndex = 11;
            this.txtBCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBCC.TextChanged += new System.EventHandler(this.txtBCC_TextChanged);
            this.txtBCC.MouseEnter += new System.EventHandler(this.txtBCC_MouseEnter);
            // 
            // txtCC
            // 
            this.txtCC.Location = new System.Drawing.Point(135, 160);
            this.txtCC.Name = "txtCC";
            this.txtCC.Size = new System.Drawing.Size(417, 21);
            this.txtCC.TabIndex = 10;
            this.txtCC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCC.TextChanged += new System.EventHandler(this.txtCC_TextChanged);
            this.txtCC.MouseEnter += new System.EventHandler(this.txtCC_MouseEnter);
            // 
            // txtTo
            // 
            this.txtTo.Location = new System.Drawing.Point(135, 133);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(417, 21);
            this.txtTo.TabIndex = 9;
            this.txtTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTo.TextChanged += new System.EventHandler(this.txtTo_TextChanged);
            this.txtTo.MouseEnter += new System.EventHandler(this.txtTo_MouseEnter);
            // 
            // txtSender
            // 
            this.txtSender.Location = new System.Drawing.Point(447, 106);
            this.txtSender.Name = "txtSender";
            this.txtSender.Size = new System.Drawing.Size(105, 21);
            this.txtSender.TabIndex = 8;
            this.txtSender.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSender.TextChanged += new System.EventHandler(this.txtSender_TextChanged);
            this.txtSender.MouseEnter += new System.EventHandler(this.txtSender_MouseEnter);
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(447, 58);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(105, 21);
            this.txtPwd.TabIndex = 6;
            this.txtPwd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPwd.TextChanged += new System.EventHandler(this.txtPwd_TextChanged);
            this.txtPwd.MouseEnter += new System.EventHandler(this.txtPwd_MouseEnter);
            // 
            // txtFrom
            // 
            this.txtFrom.Location = new System.Drawing.Point(135, 106);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(176, 21);
            this.txtFrom.TabIndex = 7;
            this.txtFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFrom.TextChanged += new System.EventHandler(this.txtFrom_TextChanged);
            this.txtFrom.MouseEnter += new System.EventHandler(this.txtFrom_MouseEnter);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(135, 58);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(176, 21);
            this.txtID.TabIndex = 5;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtID.TextChanged += new System.EventHandler(this.txtID_TextChanged);
            this.txtID.MouseEnter += new System.EventHandler(this.txtID_MouseEnter);
            // 
            // lblBCC
            // 
            this.lblBCC.AutoSize = true;
            this.lblBCC.Location = new System.Drawing.Point(18, 191);
            this.lblBCC.Name = "lblBCC";
            this.lblBCC.Size = new System.Drawing.Size(63, 12);
            this.lblBCC.TabIndex = 1;
            this.lblBCC.Text = "#숨은 참조";
            this.lblBCC.MouseEnter += new System.EventHandler(this.txtBCC_MouseEnter);
            // 
            // lblCC
            // 
            this.lblCC.AutoSize = true;
            this.lblCC.Location = new System.Drawing.Point(19, 164);
            this.lblCC.Name = "lblCC";
            this.lblCC.Size = new System.Drawing.Size(63, 12);
            this.lblCC.TabIndex = 1;
            this.lblCC.Text = "#수신 참조";
            this.lblCC.MouseEnter += new System.EventHandler(this.txtCC_MouseEnter);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(19, 137);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(63, 12);
            this.lblTo.TabIndex = 1;
            this.lblTo.Text = "#받는 사람";
            this.lblTo.MouseEnter += new System.EventHandler(this.txtTo_MouseEnter);
            // 
            // lblAddrSample
            // 
            this.lblAddrSample.AutoSize = true;
            this.lblAddrSample.Location = new System.Drawing.Point(137, 92);
            this.lblAddrSample.Name = "lblAddrSample";
            this.lblAddrSample.Size = new System.Drawing.Size(63, 12);
            this.lblAddrSample.TabIndex = 1;
            this.lblAddrSample.Text = "#접속 포트";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(19, 110);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(63, 12);
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "#보낸 사람";
            this.lblFrom.MouseEnter += new System.EventHandler(this.txtFrom_MouseEnter);
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(19, 62);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(50, 12);
            this.lblID.TabIndex = 1;
            this.lblID.Text = "#접속 ID";
            this.lblID.MouseEnter += new System.EventHandler(this.txtID_MouseEnter);
            // 
            // lblSender
            // 
            this.lblSender.AutoSize = true;
            this.lblSender.Location = new System.Drawing.Point(350, 110);
            this.lblSender.Name = "lblSender";
            this.lblSender.Size = new System.Drawing.Size(63, 12);
            this.lblSender.TabIndex = 1;
            this.lblSender.Text = "#표시 이름";
            this.lblSender.MouseEnter += new System.EventHandler(this.txtSender_MouseEnter);
            // 
            // lblPwd
            // 
            this.lblPwd.AutoSize = true;
            this.lblPwd.Location = new System.Drawing.Point(350, 62);
            this.lblPwd.Name = "lblPwd";
            this.lblPwd.Size = new System.Drawing.Size(63, 12);
            this.lblPwd.TabIndex = 1;
            this.lblPwd.Text = "#비밀 번호";
            this.lblPwd.MouseEnter += new System.EventHandler(this.txtPwd_MouseEnter);
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(350, 37);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(63, 12);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "#메일 포트";
            this.lblPort.MouseEnter += new System.EventHandler(this.txtPort_MouseEnter);
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(19, 37);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(63, 12);
            this.lblServer.TabIndex = 1;
            this.lblServer.Text = "#메일 서버";
            this.lblServer.MouseEnter += new System.EventHandler(this.txtServer_MouseEnter);
            // 
            // taskPane1
            // 
            this.taskPane1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.taskPane1.AutoScroll = true;
            this.taskPane1.AutoScrollMargin = new System.Drawing.Size(12, 12);
            this.taskPane1.CustomSettings.GradientEndColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.CustomSettings.GradientStartColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.Expandos.AddRange(new XPExplorerBar.Expando[] {
            this.expando_basic,
            this.expando_acu});
            this.taskPane1.Location = new System.Drawing.Point(15, 275);
            this.taskPane1.Name = "taskPane1";
            this.taskPane1.Size = new System.Drawing.Size(682, 221);
            this.taskPane1.TabIndex = 17;
            this.taskPane1.Text = "taskPane1";
            // 
            // expando_basic
            // 
            this.expando_basic.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_basic.Animate = true;
            this.expando_basic.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_basic.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_basic.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_basic.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_basic.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_basic.CustomHeaderSettings.TitleGradient = true;
            this.expando_basic.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_basic.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_basic.ExpandedHeight = 170;
            this.expando_basic.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_basic.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkDisconnect,
            this.chkCoverOpen,
            this.chkNotClose,
            this.chkExternal,
            this.chkDoorPick,
            this.chkLockError,
            this.chkBlacklist,
            this.chkEmergency,
            this.chkMatchingFail,
            this.chkDuress,
            this.chkNoPermission});
            this.expando_basic.Location = new System.Drawing.Point(12, 12);
            this.expando_basic.Name = "expando_basic";
            this.expando_basic.Size = new System.Drawing.Size(641, 170);
            this.expando_basic.SpecialGroup = true;
            this.expando_basic.TabIndex = 0;
            this.expando_basic.Text = "#기본 알람 선택";
            this.expando_basic.MouseEnter += new System.EventHandler(this.ucSetMail_MouseEnter);
            // 
            // expando_acu
            // 
            this.expando_acu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_acu.Animate = true;
            this.expando_acu.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_acu.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_acu.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_acu.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_acu.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_acu.CustomHeaderSettings.TitleGradient = true;
            this.expando_acu.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_acu.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_acu.ExpandedHeight = 230;
            this.expando_acu.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_acu.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkMedical,
            this.chkFireAlarms,
            this.chkPanicAlarms,
            this.chkBurglarAlarms,
            this.chkGeneralAlarms,
            this.chkHourNonBurglary,
            this.chkSystemPeripheralTroubles,
            this.chkSounderTroubles,
            this.chkSystemTroubles,
            this.chkFireSupervisory,
            this.chkCommDisables,
            this.chkSystemPeripheralDisables,
            this.chkSounderDisables,
            this.chkSystemDisables,
            this.chkAccessControl,
            this.chkRemoteAccess,
            this.chkOpenClose,
            this.chkSensor,
            this.chkProtectionLoop,
            this.chkCommTroubles,
            this.chkMiscellaneous,
            this.chkSpecialCodes,
            this.chkPersonnelMonitoring,
            this.chkScheduling,
            this.chkEventLog,
            this.chkTestMisc,
            this.chkBypasses,
            this.chkExpand});
            this.expando_acu.Location = new System.Drawing.Point(12, 194);
            this.expando_acu.Name = "expando_acu";
            this.expando_acu.Size = new System.Drawing.Size(641, 230);
            this.expando_acu.SpecialGroup = true;
            this.expando_acu.TabIndex = 1;
            this.expando_acu.Text = "#ACU 알람 선택";
            this.expando_acu.MouseEnter += new System.EventHandler(this.ucSetMail_MouseEnter);
            // 
            // chkMedical
            // 
            this.chkMedical.AutoSize = true;
            this.chkMedical.BackColor = System.Drawing.Color.Transparent;
            this.chkMedical.Checked = false;
            this.chkMedical.CheckedImg = null;
            this.chkMedical.CheckText = "Medical";
            this.chkMedical.Location = new System.Drawing.Point(9, 31);
            this.chkMedical.Name = "chkMedical";
            this.chkMedical.NotCheckedImg = null;
            this.chkMedical.Size = new System.Drawing.Size(88, 18);
            this.chkMedical.TabIndex = 29;
            this.chkMedical.CheckedChanged += new System.EventHandler(this.chkMedical_CheckedChanged);
            // 
            // chkFireAlarms
            // 
            this.chkFireAlarms.AutoSize = true;
            this.chkFireAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkFireAlarms.Checked = false;
            this.chkFireAlarms.CheckedImg = null;
            this.chkFireAlarms.CheckText = "FIRE ALARMS";
            this.chkFireAlarms.Location = new System.Drawing.Point(9, 49);
            this.chkFireAlarms.Name = "chkFireAlarms";
            this.chkFireAlarms.NotCheckedImg = null;
            this.chkFireAlarms.Size = new System.Drawing.Size(95, 18);
            this.chkFireAlarms.TabIndex = 30;
            this.chkFireAlarms.CheckedChanged += new System.EventHandler(this.chkFireAlarms_CheckedChanged);
            // 
            // chkPanicAlarms
            // 
            this.chkPanicAlarms.AutoSize = true;
            this.chkPanicAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkPanicAlarms.Checked = false;
            this.chkPanicAlarms.CheckedImg = null;
            this.chkPanicAlarms.CheckText = "PANIC ALARMS";
            this.chkPanicAlarms.Location = new System.Drawing.Point(9, 67);
            this.chkPanicAlarms.Name = "chkPanicAlarms";
            this.chkPanicAlarms.NotCheckedImg = null;
            this.chkPanicAlarms.Size = new System.Drawing.Size(103, 18);
            this.chkPanicAlarms.TabIndex = 31;
            this.chkPanicAlarms.CheckedChanged += new System.EventHandler(this.chkPanicAlarms_CheckedChanged);
            // 
            // chkBurglarAlarms
            // 
            this.chkBurglarAlarms.AutoSize = true;
            this.chkBurglarAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkBurglarAlarms.Checked = false;
            this.chkBurglarAlarms.CheckedImg = null;
            this.chkBurglarAlarms.CheckText = "BURGLAR ALARMS";
            this.chkBurglarAlarms.Location = new System.Drawing.Point(9, 85);
            this.chkBurglarAlarms.Name = "chkBurglarAlarms";
            this.chkBurglarAlarms.NotCheckedImg = null;
            this.chkBurglarAlarms.Size = new System.Drawing.Size(118, 18);
            this.chkBurglarAlarms.TabIndex = 32;
            this.chkBurglarAlarms.CheckedChanged += new System.EventHandler(this.chkBurglarAlarms_CheckedChanged);
            // 
            // chkGeneralAlarms
            // 
            this.chkGeneralAlarms.AutoSize = true;
            this.chkGeneralAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkGeneralAlarms.Checked = false;
            this.chkGeneralAlarms.CheckedImg = null;
            this.chkGeneralAlarms.CheckText = "GENERAL ALARMS";
            this.chkGeneralAlarms.Location = new System.Drawing.Point(9, 103);
            this.chkGeneralAlarms.Name = "chkGeneralAlarms";
            this.chkGeneralAlarms.NotCheckedImg = null;
            this.chkGeneralAlarms.Size = new System.Drawing.Size(118, 18);
            this.chkGeneralAlarms.TabIndex = 33;
            this.chkGeneralAlarms.CheckedChanged += new System.EventHandler(this.chkGeneralAlarms_CheckedChanged);
            // 
            // chkHourNonBurglary
            // 
            this.chkHourNonBurglary.AutoSize = true;
            this.chkHourNonBurglary.BackColor = System.Drawing.Color.Transparent;
            this.chkHourNonBurglary.Checked = false;
            this.chkHourNonBurglary.CheckedImg = null;
            this.chkHourNonBurglary.CheckText = "24 HOUR NON-BURGLARY";
            this.chkHourNonBurglary.Location = new System.Drawing.Point(9, 121);
            this.chkHourNonBurglary.Name = "chkHourNonBurglary";
            this.chkHourNonBurglary.NotCheckedImg = null;
            this.chkHourNonBurglary.Size = new System.Drawing.Size(154, 18);
            this.chkHourNonBurglary.TabIndex = 34;
            this.chkHourNonBurglary.CheckedChanged += new System.EventHandler(this.chkHourNonBurglary_CheckedChanged);
            // 
            // chkSystemPeripheralTroubles
            // 
            this.chkSystemPeripheralTroubles.AutoSize = true;
            this.chkSystemPeripheralTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemPeripheralTroubles.Checked = false;
            this.chkSystemPeripheralTroubles.CheckedImg = null;
            this.chkSystemPeripheralTroubles.CheckText = "SYSTEM PERIPHERAL TROUBLES";
            this.chkSystemPeripheralTroubles.Location = new System.Drawing.Point(9, 193);
            this.chkSystemPeripheralTroubles.Name = "chkSystemPeripheralTroubles";
            this.chkSystemPeripheralTroubles.NotCheckedImg = null;
            this.chkSystemPeripheralTroubles.Size = new System.Drawing.Size(185, 18);
            this.chkSystemPeripheralTroubles.TabIndex = 38;
            this.chkSystemPeripheralTroubles.CheckedChanged += new System.EventHandler(this.chkSystemPeripheralTroubles_CheckedChanged);
            // 
            // chkSounderTroubles
            // 
            this.chkSounderTroubles.AutoSize = true;
            this.chkSounderTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSounderTroubles.Checked = false;
            this.chkSounderTroubles.CheckedImg = null;
            this.chkSounderTroubles.CheckText = "SOUNDER/RELAY TROUBLES";
            this.chkSounderTroubles.Location = new System.Drawing.Point(9, 175);
            this.chkSounderTroubles.Name = "chkSounderTroubles";
            this.chkSounderTroubles.NotCheckedImg = null;
            this.chkSounderTroubles.Size = new System.Drawing.Size(166, 18);
            this.chkSounderTroubles.TabIndex = 37;
            this.chkSounderTroubles.CheckedChanged += new System.EventHandler(this.chkSounderTroubles_CheckedChanged);
            // 
            // chkSystemTroubles
            // 
            this.chkSystemTroubles.AutoSize = true;
            this.chkSystemTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemTroubles.Checked = false;
            this.chkSystemTroubles.CheckedImg = null;
            this.chkSystemTroubles.CheckText = "SYSTEM TROUBLES";
            this.chkSystemTroubles.Location = new System.Drawing.Point(9, 157);
            this.chkSystemTroubles.Name = "chkSystemTroubles";
            this.chkSystemTroubles.NotCheckedImg = null;
            this.chkSystemTroubles.Size = new System.Drawing.Size(121, 18);
            this.chkSystemTroubles.TabIndex = 36;
            this.chkSystemTroubles.CheckedChanged += new System.EventHandler(this.chkSystemTroubles_CheckedChanged);
            // 
            // chkFireSupervisory
            // 
            this.chkFireSupervisory.AutoSize = true;
            this.chkFireSupervisory.BackColor = System.Drawing.Color.Transparent;
            this.chkFireSupervisory.Checked = false;
            this.chkFireSupervisory.CheckedImg = null;
            this.chkFireSupervisory.CheckText = "FIRE SUPERVISORY";
            this.chkFireSupervisory.Location = new System.Drawing.Point(9, 139);
            this.chkFireSupervisory.Name = "chkFireSupervisory";
            this.chkFireSupervisory.NotCheckedImg = null;
            this.chkFireSupervisory.Size = new System.Drawing.Size(124, 18);
            this.chkFireSupervisory.TabIndex = 35;
            this.chkFireSupervisory.CheckedChanged += new System.EventHandler(this.chkFireSupervisory_CheckedChanged);
            // 
            // chkCommDisables
            // 
            this.chkCommDisables.AutoSize = true;
            this.chkCommDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkCommDisables.Checked = false;
            this.chkCommDisables.CheckedImg = null;
            this.chkCommDisables.CheckText = "COMMUNICATION DISABLES";
            this.chkCommDisables.Location = new System.Drawing.Point(226, 193);
            this.chkCommDisables.Name = "chkCommDisables";
            this.chkCommDisables.NotCheckedImg = null;
            this.chkCommDisables.Size = new System.Drawing.Size(185, 18);
            this.chkCommDisables.TabIndex = 48;
            this.chkCommDisables.CheckedChanged += new System.EventHandler(this.chkCommDisables_CheckedChanged);
            // 
            // chkSystemPeripheralDisables
            // 
            this.chkSystemPeripheralDisables.AutoSize = true;
            this.chkSystemPeripheralDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemPeripheralDisables.Checked = false;
            this.chkSystemPeripheralDisables.CheckedImg = null;
            this.chkSystemPeripheralDisables.CheckText = "SYSTEM PERIPHERAL DISABLES";
            this.chkSystemPeripheralDisables.Location = new System.Drawing.Point(226, 175);
            this.chkSystemPeripheralDisables.Name = "chkSystemPeripheralDisables";
            this.chkSystemPeripheralDisables.NotCheckedImg = null;
            this.chkSystemPeripheralDisables.Size = new System.Drawing.Size(181, 18);
            this.chkSystemPeripheralDisables.TabIndex = 47;
            this.chkSystemPeripheralDisables.CheckedChanged += new System.EventHandler(this.chkSystemPeripheralDisables_CheckedChanged);
            // 
            // chkSounderDisables
            // 
            this.chkSounderDisables.AutoSize = true;
            this.chkSounderDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSounderDisables.Checked = false;
            this.chkSounderDisables.CheckedImg = null;
            this.chkSounderDisables.CheckText = "SOUNDER/RELAY DISABLES";
            this.chkSounderDisables.Location = new System.Drawing.Point(226, 157);
            this.chkSounderDisables.Name = "chkSounderDisables";
            this.chkSounderDisables.NotCheckedImg = null;
            this.chkSounderDisables.Size = new System.Drawing.Size(162, 18);
            this.chkSounderDisables.TabIndex = 46;
            this.chkSounderDisables.CheckedChanged += new System.EventHandler(this.chkSounderDisables_CheckedChanged);
            // 
            // chkSystemDisables
            // 
            this.chkSystemDisables.AutoSize = true;
            this.chkSystemDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemDisables.Checked = false;
            this.chkSystemDisables.CheckedImg = null;
            this.chkSystemDisables.CheckText = "SYSTEM DISABLES";
            this.chkSystemDisables.Location = new System.Drawing.Point(226, 139);
            this.chkSystemDisables.Name = "chkSystemDisables";
            this.chkSystemDisables.NotCheckedImg = null;
            this.chkSystemDisables.Size = new System.Drawing.Size(124, 18);
            this.chkSystemDisables.TabIndex = 45;
            this.chkSystemDisables.CheckedChanged += new System.EventHandler(this.chkSystemDisables_CheckedChanged);
            // 
            // chkAccessControl
            // 
            this.chkAccessControl.AutoSize = true;
            this.chkAccessControl.BackColor = System.Drawing.Color.Transparent;
            this.chkAccessControl.Checked = false;
            this.chkAccessControl.CheckedImg = null;
            this.chkAccessControl.CheckText = "ACCESS CONTROL";
            this.chkAccessControl.Location = new System.Drawing.Point(226, 121);
            this.chkAccessControl.Name = "chkAccessControl";
            this.chkAccessControl.NotCheckedImg = null;
            this.chkAccessControl.Size = new System.Drawing.Size(154, 18);
            this.chkAccessControl.TabIndex = 44;
            this.chkAccessControl.CheckedChanged += new System.EventHandler(this.chkAccessControl_CheckedChanged);
            // 
            // chkRemoteAccess
            // 
            this.chkRemoteAccess.AutoSize = true;
            this.chkRemoteAccess.BackColor = System.Drawing.Color.Transparent;
            this.chkRemoteAccess.Checked = false;
            this.chkRemoteAccess.CheckedImg = null;
            this.chkRemoteAccess.CheckText = "REMOTE ACCESS";
            this.chkRemoteAccess.Location = new System.Drawing.Point(226, 103);
            this.chkRemoteAccess.Name = "chkRemoteAccess";
            this.chkRemoteAccess.NotCheckedImg = null;
            this.chkRemoteAccess.Size = new System.Drawing.Size(118, 18);
            this.chkRemoteAccess.TabIndex = 43;
            this.chkRemoteAccess.CheckedChanged += new System.EventHandler(this.chkRemoteAccess_CheckedChanged);
            // 
            // chkOpenClose
            // 
            this.chkOpenClose.AutoSize = true;
            this.chkOpenClose.BackColor = System.Drawing.Color.Transparent;
            this.chkOpenClose.Checked = false;
            this.chkOpenClose.CheckedImg = null;
            this.chkOpenClose.CheckText = "OPEN/CLOSE";
            this.chkOpenClose.Location = new System.Drawing.Point(226, 85);
            this.chkOpenClose.Name = "chkOpenClose";
            this.chkOpenClose.NotCheckedImg = null;
            this.chkOpenClose.Size = new System.Drawing.Size(118, 18);
            this.chkOpenClose.TabIndex = 42;
            this.chkOpenClose.CheckedChanged += new System.EventHandler(this.chkOpenClose_CheckedChanged);
            // 
            // chkSensor
            // 
            this.chkSensor.AutoSize = true;
            this.chkSensor.BackColor = System.Drawing.Color.Transparent;
            this.chkSensor.Checked = false;
            this.chkSensor.CheckedImg = null;
            this.chkSensor.CheckText = "SENSOR";
            this.chkSensor.Location = new System.Drawing.Point(226, 67);
            this.chkSensor.Name = "chkSensor";
            this.chkSensor.NotCheckedImg = null;
            this.chkSensor.Size = new System.Drawing.Size(103, 18);
            this.chkSensor.TabIndex = 41;
            this.chkSensor.CheckedChanged += new System.EventHandler(this.chkSensor_CheckedChanged);
            // 
            // chkProtectionLoop
            // 
            this.chkProtectionLoop.AutoSize = true;
            this.chkProtectionLoop.BackColor = System.Drawing.Color.Transparent;
            this.chkProtectionLoop.Checked = false;
            this.chkProtectionLoop.CheckedImg = null;
            this.chkProtectionLoop.CheckText = "PROTECTION LOOP";
            this.chkProtectionLoop.Location = new System.Drawing.Point(226, 49);
            this.chkProtectionLoop.Name = "chkProtectionLoop";
            this.chkProtectionLoop.NotCheckedImg = null;
            this.chkProtectionLoop.Size = new System.Drawing.Size(124, 18);
            this.chkProtectionLoop.TabIndex = 40;
            this.chkProtectionLoop.CheckedChanged += new System.EventHandler(this.chkProtectionLoop_CheckedChanged);
            // 
            // chkCommTroubles
            // 
            this.chkCommTroubles.AutoSize = true;
            this.chkCommTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkCommTroubles.Checked = false;
            this.chkCommTroubles.CheckedImg = null;
            this.chkCommTroubles.CheckText = "COMMUNICATION TROUBLES";
            this.chkCommTroubles.Location = new System.Drawing.Point(226, 31);
            this.chkCommTroubles.Name = "chkCommTroubles";
            this.chkCommTroubles.NotCheckedImg = null;
            this.chkCommTroubles.Size = new System.Drawing.Size(171, 18);
            this.chkCommTroubles.TabIndex = 39;
            this.chkCommTroubles.CheckedChanged += new System.EventHandler(this.chkCommTroubles_CheckedChanged);
            // 
            // chkMiscellaneous
            // 
            this.chkMiscellaneous.AutoSize = true;
            this.chkMiscellaneous.BackColor = System.Drawing.Color.Transparent;
            this.chkMiscellaneous.Checked = false;
            this.chkMiscellaneous.CheckedImg = null;
            this.chkMiscellaneous.CheckText = "Miscellaneous";
            this.chkMiscellaneous.Location = new System.Drawing.Point(435, 139);
            this.chkMiscellaneous.Name = "chkMiscellaneous";
            this.chkMiscellaneous.NotCheckedImg = null;
            this.chkMiscellaneous.Size = new System.Drawing.Size(124, 18);
            this.chkMiscellaneous.TabIndex = 55;
            this.chkMiscellaneous.CheckedChanged += new System.EventHandler(this.chkMiscellaneous_CheckedChanged);
            // 
            // chkSpecialCodes
            // 
            this.chkSpecialCodes.AutoSize = true;
            this.chkSpecialCodes.BackColor = System.Drawing.Color.Transparent;
            this.chkSpecialCodes.Checked = false;
            this.chkSpecialCodes.CheckedImg = null;
            this.chkSpecialCodes.CheckText = "SPECIAL CODES";
            this.chkSpecialCodes.Location = new System.Drawing.Point(435, 121);
            this.chkSpecialCodes.Name = "chkSpecialCodes";
            this.chkSpecialCodes.NotCheckedImg = null;
            this.chkSpecialCodes.Size = new System.Drawing.Size(154, 18);
            this.chkSpecialCodes.TabIndex = 54;
            this.chkSpecialCodes.CheckedChanged += new System.EventHandler(this.chkSpecialCodes_CheckedChanged);
            // 
            // chkPersonnelMonitoring
            // 
            this.chkPersonnelMonitoring.AutoSize = true;
            this.chkPersonnelMonitoring.BackColor = System.Drawing.Color.Transparent;
            this.chkPersonnelMonitoring.Checked = false;
            this.chkPersonnelMonitoring.CheckedImg = null;
            this.chkPersonnelMonitoring.CheckText = "PERSONNEL MONITORING";
            this.chkPersonnelMonitoring.Location = new System.Drawing.Point(435, 103);
            this.chkPersonnelMonitoring.Name = "chkPersonnelMonitoring";
            this.chkPersonnelMonitoring.NotCheckedImg = null;
            this.chkPersonnelMonitoring.Size = new System.Drawing.Size(156, 18);
            this.chkPersonnelMonitoring.TabIndex = 53;
            this.chkPersonnelMonitoring.CheckedChanged += new System.EventHandler(this.chkPersonnelMonitoring_CheckedChanged);
            // 
            // chkScheduling
            // 
            this.chkScheduling.AutoSize = true;
            this.chkScheduling.BackColor = System.Drawing.Color.Transparent;
            this.chkScheduling.Checked = false;
            this.chkScheduling.CheckedImg = null;
            this.chkScheduling.CheckText = "SCHEDULING";
            this.chkScheduling.Location = new System.Drawing.Point(435, 85);
            this.chkScheduling.Name = "chkScheduling";
            this.chkScheduling.NotCheckedImg = null;
            this.chkScheduling.Size = new System.Drawing.Size(118, 18);
            this.chkScheduling.TabIndex = 52;
            this.chkScheduling.CheckedChanged += new System.EventHandler(this.chkScheduling_CheckedChanged);
            // 
            // chkEventLog
            // 
            this.chkEventLog.AutoSize = true;
            this.chkEventLog.BackColor = System.Drawing.Color.Transparent;
            this.chkEventLog.Checked = false;
            this.chkEventLog.CheckedImg = null;
            this.chkEventLog.CheckText = "EVENT LOG";
            this.chkEventLog.Location = new System.Drawing.Point(435, 67);
            this.chkEventLog.Name = "chkEventLog";
            this.chkEventLog.NotCheckedImg = null;
            this.chkEventLog.Size = new System.Drawing.Size(103, 18);
            this.chkEventLog.TabIndex = 51;
            this.chkEventLog.CheckedChanged += new System.EventHandler(this.chkEventLog_CheckedChanged);
            // 
            // chkTestMisc
            // 
            this.chkTestMisc.AutoSize = true;
            this.chkTestMisc.BackColor = System.Drawing.Color.Transparent;
            this.chkTestMisc.Checked = false;
            this.chkTestMisc.CheckedImg = null;
            this.chkTestMisc.CheckText = "TEST / MISC";
            this.chkTestMisc.Location = new System.Drawing.Point(435, 49);
            this.chkTestMisc.Name = "chkTestMisc";
            this.chkTestMisc.NotCheckedImg = null;
            this.chkTestMisc.Size = new System.Drawing.Size(124, 18);
            this.chkTestMisc.TabIndex = 50;
            this.chkTestMisc.CheckedChanged += new System.EventHandler(this.chkTestMisc_CheckedChanged);
            // 
            // chkBypasses
            // 
            this.chkBypasses.AutoSize = true;
            this.chkBypasses.BackColor = System.Drawing.Color.Transparent;
            this.chkBypasses.Checked = false;
            this.chkBypasses.CheckedImg = null;
            this.chkBypasses.CheckText = "BYPASSES";
            this.chkBypasses.Location = new System.Drawing.Point(435, 31);
            this.chkBypasses.Name = "chkBypasses";
            this.chkBypasses.NotCheckedImg = null;
            this.chkBypasses.Size = new System.Drawing.Size(171, 18);
            this.chkBypasses.TabIndex = 49;
            this.chkBypasses.CheckedChanged += new System.EventHandler(this.chkBypasses_CheckedChanged);
            // 
            // chkExpand
            // 
            this.chkExpand.AutoSize = true;
            this.chkExpand.BackColor = System.Drawing.Color.Transparent;
            this.chkExpand.Checked = false;
            this.chkExpand.CheckedImg = null;
            this.chkExpand.CheckText = "Expand";
            this.chkExpand.Location = new System.Drawing.Point(435, 157);
            this.chkExpand.Name = "chkExpand";
            this.chkExpand.NotCheckedImg = null;
            this.chkExpand.Size = new System.Drawing.Size(124, 18);
            this.chkExpand.TabIndex = 56;
            this.chkExpand.CheckedChanged += new System.EventHandler(this.chkExpand_CheckedChanged);
            // 
            // chkNoPermission
            // 
            this.chkNoPermission.AutoSize = true;
            this.chkNoPermission.BackColor = System.Drawing.Color.Transparent;
            this.chkNoPermission.Checked = false;
            this.chkNoPermission.CheckedImg = null;
            this.chkNoPermission.CheckText = "#권한 없음";
            this.chkNoPermission.Location = new System.Drawing.Point(195, 101);
            this.chkNoPermission.Name = "chkNoPermission";
            this.chkNoPermission.NotCheckedImg = null;
            this.chkNoPermission.Size = new System.Drawing.Size(88, 19);
            this.chkNoPermission.TabIndex = 20;
            this.chkNoPermission.CheckedChanged += new System.EventHandler(this.chkNoPermission_CheckedChanged);
            // 
            // ucSetMail
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.taskPane1);
            this.Controls.Add(this.lblSetSecurity);
            this.Controls.Add(this.cbbSetSecurity);
            this.Controls.Add(this.chkAttachPicture);
            this.Controls.Add(this.chkUseMail);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grbMailConfig);
            this.Name = "ucSetMail";
            this.Size = new System.Drawing.Size(703, 552);
            this.MouseEnter += new System.EventHandler(this.ucSetMail_MouseEnter);
            this.grbMailConfig.ResumeLayout(false);
            this.grbMailConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).EndInit();
            this.taskPane1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expando_basic)).EndInit();
            this.expando_basic.ResumeLayout(false);
            this.expando_basic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_acu)).EndInit();
            this.expando_acu.ResumeLayout(false);
            this.expando_acu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.GradationGroupBox grbMailConfig;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblServer;
        private unis.controls.TextBoxEx txtPort;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.TextBox txtBCC;
        private System.Windows.Forms.TextBox txtCC;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.TextBox txtSender;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Label lblBCC;
        private System.Windows.Forms.Label lblCC;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblAddrSample;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.Label lblPwd;
        private System.Windows.Forms.Label lblPort;
        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.CheckBoxEx chkUseMail;
        private unis.controls.CheckBoxEx chkAttachPicture;
        private System.Windows.Forms.ComboBox cbbSetSecurity;
        private System.Windows.Forms.Label lblSetSecurity;
        private unis.controls.CheckBoxEx chkMatchingFail;
        private unis.controls.CheckBoxEx chkEmergency;
        private unis.controls.CheckBoxEx chkBlacklist;
        private unis.controls.CheckBoxEx chkLockError;
        private unis.controls.CheckBoxEx chkDoorPick;
        private unis.controls.CheckBoxEx chkExternal;
        private unis.controls.CheckBoxEx chkNotClose;
        private unis.controls.CheckBoxEx chkCoverOpen;
        private unis.controls.CheckBoxEx chkDisconnect;
        private unis.controls.CheckBoxEx chkDuress;
        private XPExplorerBar.TaskPane taskPane1;
        private XPExplorerBar.Expando expando_basic;
        private XPExplorerBar.Expando expando_acu;
        private controls.CheckBoxEx chkMedical;
        private controls.CheckBoxEx chkFireAlarms;
        private controls.CheckBoxEx chkPanicAlarms;
        private controls.CheckBoxEx chkBurglarAlarms;
        private controls.CheckBoxEx chkGeneralAlarms;
        private controls.CheckBoxEx chkHourNonBurglary;
        private controls.CheckBoxEx chkSystemPeripheralTroubles;
        private controls.CheckBoxEx chkSounderTroubles;
        private controls.CheckBoxEx chkSystemTroubles;
        private controls.CheckBoxEx chkFireSupervisory;
        private controls.CheckBoxEx chkCommDisables;
        private controls.CheckBoxEx chkSystemPeripheralDisables;
        private controls.CheckBoxEx chkSounderDisables;
        private controls.CheckBoxEx chkSystemDisables;
        private controls.CheckBoxEx chkAccessControl;
        private controls.CheckBoxEx chkRemoteAccess;
        private controls.CheckBoxEx chkOpenClose;
        private controls.CheckBoxEx chkSensor;
        private controls.CheckBoxEx chkProtectionLoop;
        private controls.CheckBoxEx chkCommTroubles;
        private controls.CheckBoxEx chkMiscellaneous;
        private controls.CheckBoxEx chkSpecialCodes;
        private controls.CheckBoxEx chkPersonnelMonitoring;
        private controls.CheckBoxEx chkScheduling;
        private controls.CheckBoxEx chkEventLog;
        private controls.CheckBoxEx chkTestMisc;
        private controls.CheckBoxEx chkBypasses;
        private controls.CheckBoxEx chkExpand;
        private controls.CheckBoxEx chkNoPermission;

    }
}
