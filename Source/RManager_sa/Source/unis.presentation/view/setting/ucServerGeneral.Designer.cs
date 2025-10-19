namespace unis.presentation.view.setting
{
    partial class ucServerGeneral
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
            this.taskPane1 = new XPExplorerBar.TaskPane();
            this.expando_user = new XPExplorerBar.Expando();
            this.chkAutoUnique = new unis.controls.CheckBoxEx();
            this.chkOverwirteUser = new unis.controls.CheckBoxEx();
            this.chkAutoSyncUser = new unis.controls.CheckBoxEx();
            this.chkMngBlacklist = new unis.controls.CheckBoxEx();
            this.chkLoginUniqueID = new unis.controls.CheckBoxEx();
            this.chkAutoSyncUserOnlyConnTerminal = new unis.controls.CheckBoxEx();
            this.expando_auth = new XPExplorerBar.Expando();
            this.chkAutoUpload = new unis.controls.CheckBoxEx();
            this.chkSaveOnlySucces = new unis.controls.CheckBoxEx();
            this.expando_door = new XPExplorerBar.Expando();
            this.chkSaveDoorEvent = new unis.controls.CheckBoxEx();
            this.expando_export = new XPExplorerBar.Expando();
            this.chkTransPicture = new unis.controls.CheckBoxEx();
            this.chkIncludeAuthData = new unis.controls.CheckBoxEx();
            this.expando_access = new XPExplorerBar.Expando();
            this.chkAdminRestrict = new unis.controls.CheckBoxEx();
            this.chkDefaultNotAccess = new unis.controls.CheckBoxEx();
            this.lblBlockingTime = new System.Windows.Forms.Label();
            this.txtBlockingTime = new unis.controls.TextBoxEx();
            this.expando_picture = new XPExplorerBar.Expando();
            this.lblPicturePath = new System.Windows.Forms.Label();
            this.txtPicturePath2 = new System.Windows.Forms.TextBox();
            this.lblPicturePath2 = new System.Windows.Forms.Label();
            this.txtPicturePath = new System.Windows.Forms.TextBox();
            this.btnFindPicture = new System.Windows.Forms.Button();
            this.btnFindPicture2 = new System.Windows.Forms.Button();
            this.expando_security = new XPExplorerBar.Expando();
            this.chkEncryptedPacket = new unis.controls.CheckBoxEx();
            this.chkEncryptedUser = new unis.controls.CheckBoxEx();
            this.expando_other = new XPExplorerBar.Expando();
            this.cbbLanguage = new System.Windows.Forms.ComboBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.lblMainLogoPath = new System.Windows.Forms.Label();
            this.btnFindMainLogoPath = new System.Windows.Forms.Button();
            this.pic_LogoPicture = new System.Windows.Forms.PictureBox();
            this.btnDeleteLogoPic = new System.Windows.Forms.Button();
            this.grbCipher = new unis.controls.GradationGroupBox();
            this.chkVidRange = new unis.controls.CheckBoxEx();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblUniqueLength = new System.Windows.Forms.Label();
            this.lblUidLength = new System.Windows.Forms.Label();
            this.lblTidLength = new System.Windows.Forms.Label();
            this.txtTidLength = new unis.controls.TextBoxEx();
            this.txtMaxVid = new unis.controls.TextBoxEx();
            this.txtMinVid = new unis.controls.TextBoxEx();
            this.txtUniqueLength = new unis.controls.TextBoxEx();
            this.txtUidLength = new unis.controls.TextBoxEx();
            this.grbDataSavePeriod = new unis.controls.GradationGroupBox();
            this.lblTCmdSaveDays = new System.Windows.Forms.Label();
            this.lblLogSaveDays = new System.Windows.Forms.Label();
            this.lblAccSaveDays = new System.Windows.Forms.Label();
            this.txtAccSaveDays = new unis.controls.TextBoxEx();
            this.txtTCmdSaveDays = new unis.controls.TextBoxEx();
            this.txtLogSaveDays = new unis.controls.TextBoxEx();
            this.grbTerminal = new unis.controls.GradationGroupBox();
            this.lblPollingTime = new System.Windows.Forms.Label();
            this.lblTerminalPort = new System.Windows.Forms.Label();
            this.txtTerminalPort = new unis.controls.TextBoxEx();
            this.txtPollingtime = new unis.controls.TextBoxEx();
            this.btnDDNS = new unis.controls.RibbonButton();
            this.btnResetConnInfo = new unis.controls.RibbonButton();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbElevatorFloor = new unis.controls.GradationGroupBox();
            this.lblGround = new System.Windows.Forms.Label();
            this.lblbasement = new System.Windows.Forms.Label();
            this.txtBasement = new unis.controls.TextBoxEx();
            this.txtGround = new unis.controls.TextBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).BeginInit();
            this.taskPane1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_user)).BeginInit();
            this.expando_user.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_auth)).BeginInit();
            this.expando_auth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_door)).BeginInit();
            this.expando_door.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_export)).BeginInit();
            this.expando_export.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_access)).BeginInit();
            this.expando_access.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_picture)).BeginInit();
            this.expando_picture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_security)).BeginInit();
            this.expando_security.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_other)).BeginInit();
            this.expando_other.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LogoPicture)).BeginInit();
            this.grbCipher.SuspendLayout();
            this.grbDataSavePeriod.SuspendLayout();
            this.grbTerminal.SuspendLayout();
            this.grbElevatorFloor.SuspendLayout();
            this.SuspendLayout();
            // 
            // taskPane1
            // 
            this.taskPane1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.taskPane1.AutoScroll = true;
            this.taskPane1.AutoScrollMargin = new System.Drawing.Size(5, 12);
            this.taskPane1.CustomSettings.GradientEndColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.CustomSettings.GradientStartColor = System.Drawing.Color.Gainsboro;
            this.taskPane1.Expandos.AddRange(new XPExplorerBar.Expando[] {
            this.expando_user,
            this.expando_auth,
            this.expando_door,
            this.expando_export,
            this.expando_access,
            this.expando_picture,
            this.expando_security,
            this.expando_other});
            this.taskPane1.Location = new System.Drawing.Point(10, 5);
            this.taskPane1.Name = "taskPane1";
            this.taskPane1.Size = new System.Drawing.Size(372, 548);
            this.taskPane1.TabIndex = 16;
            this.taskPane1.Text = "taskPane1";
            // 
            // expando_user
            // 
            this.expando_user.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_user.Animate = true;
            this.expando_user.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_user.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_user.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_user.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_user.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_user.CustomHeaderSettings.TitleGradient = true;
            this.expando_user.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_user.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_user.ExpandedHeight = 160;
            this.expando_user.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_user.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkAutoUnique,
            this.chkOverwirteUser,
            this.chkAutoSyncUser,
            this.chkMngBlacklist,
            this.chkLoginUniqueID,
            this.chkAutoSyncUserOnlyConnTerminal});
            this.expando_user.Location = new System.Drawing.Point(12, 12);
            this.expando_user.Name = "expando_user";
            this.expando_user.Size = new System.Drawing.Size(331, 160);
            this.expando_user.SpecialGroup = true;
            this.expando_user.TabIndex = 0;
            this.expando_user.Text = "#사용자";
            this.expando_user.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkAutoUnique
            // 
            this.chkAutoUnique.AutoSize = true;
            this.chkAutoUnique.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoUnique.Checked = false;
            this.chkAutoUnique.CheckedImg = null;
            this.chkAutoUnique.CheckText = "#사원번호는 사용자ID를 그대로 사용함(자동 생성)";
            this.chkAutoUnique.Location = new System.Drawing.Point(10, 35);
            this.chkAutoUnique.Name = "chkAutoUnique";
            this.chkAutoUnique.NotCheckedImg = null;
            this.chkAutoUnique.Size = new System.Drawing.Size(306, 19);
            this.chkAutoUnique.TabIndex = 1;
            this.chkAutoUnique.CheckedChanged += new System.EventHandler(this.chkAutoUnique_CheckedChanged);
            this.chkAutoUnique.MouseEnter += new System.EventHandler(this.chkAutoUnique_MouseEnter);
            // 
            // chkOverwirteUser
            // 
            this.chkOverwirteUser.AutoSize = true;
            this.chkOverwirteUser.BackColor = System.Drawing.Color.Transparent;
            this.chkOverwirteUser.Checked = false;
            this.chkOverwirteUser.CheckedImg = null;
            this.chkOverwirteUser.CheckText = "#단말기 사용자 업로드 시 덮어쓰기";
            this.chkOverwirteUser.Location = new System.Drawing.Point(10, 54);
            this.chkOverwirteUser.Name = "chkOverwirteUser";
            this.chkOverwirteUser.NotCheckedImg = null;
            this.chkOverwirteUser.Size = new System.Drawing.Size(219, 19);
            this.chkOverwirteUser.TabIndex = 2;
            this.chkOverwirteUser.CheckedChanged += new System.EventHandler(this.chkOverwirteUser_CheckedChanged);
            this.chkOverwirteUser.MouseEnter += new System.EventHandler(this.chkOverwirteUser_MouseEnter);
            // 
            // chkAutoSyncUser
            // 
            this.chkAutoSyncUser.AutoSize = true;
            this.chkAutoSyncUser.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoSyncUser.Checked = false;
            this.chkAutoSyncUser.CheckedImg = null;
            this.chkAutoSyncUser.CheckText = "#사용자 정보 변경 시 단말기로 자동 동기화";
            this.chkAutoSyncUser.Location = new System.Drawing.Point(10, 73);
            this.chkAutoSyncUser.Name = "chkAutoSyncUser";
            this.chkAutoSyncUser.NotCheckedImg = null;
            this.chkAutoSyncUser.Size = new System.Drawing.Size(261, 19);
            this.chkAutoSyncUser.TabIndex = 3;
            this.chkAutoSyncUser.CheckedChanged += new System.EventHandler(this.chkAutoSyncUser_CheckedChanged);
            this.chkAutoSyncUser.MouseEnter += new System.EventHandler(this.chkAutoSyncUser_MouseEnter);
            // 
            // chkMngBlacklist
            // 
            this.chkMngBlacklist.AutoSize = true;
            this.chkMngBlacklist.BackColor = System.Drawing.Color.Transparent;
            this.chkMngBlacklist.Checked = false;
            this.chkMngBlacklist.CheckedImg = null;
            this.chkMngBlacklist.CheckText = "#블랙리스트 관리함";
            this.chkMngBlacklist.Location = new System.Drawing.Point(10, 117);
            this.chkMngBlacklist.Name = "chkMngBlacklist";
            this.chkMngBlacklist.NotCheckedImg = null;
            this.chkMngBlacklist.Size = new System.Drawing.Size(137, 19);
            this.chkMngBlacklist.TabIndex = 5;
            this.chkMngBlacklist.CheckedChanged += new System.EventHandler(this.chkMngBlacklist_CheckedChanged);
            this.chkMngBlacklist.MouseEnter += new System.EventHandler(this.chkMngBlacklist_MouseEnter);
            // 
            // chkLoginUniqueID
            // 
            this.chkLoginUniqueID.AutoSize = true;
            this.chkLoginUniqueID.BackColor = System.Drawing.Color.Transparent;
            this.chkLoginUniqueID.Checked = false;
            this.chkLoginUniqueID.CheckedImg = null;
            this.chkLoginUniqueID.CheckText = "#Unique로 원격 관리자 로그인";
            this.chkLoginUniqueID.Location = new System.Drawing.Point(10, 136);
            this.chkLoginUniqueID.Name = "chkLoginUniqueID";
            this.chkLoginUniqueID.NotCheckedImg = null;
            this.chkLoginUniqueID.Size = new System.Drawing.Size(187, 19);
            this.chkLoginUniqueID.TabIndex = 6;
            this.chkLoginUniqueID.CheckedChanged += new System.EventHandler(this.chkLoginUniqueID_CheckedChanged);
            this.chkLoginUniqueID.MouseEnter += new System.EventHandler(this.chkLoginUniqueID_MouseEnter);
            // 
            // chkAutoSyncUserOnlyConnTerminal
            // 
            this.chkAutoSyncUserOnlyConnTerminal.AutoSize = true;
            this.chkAutoSyncUserOnlyConnTerminal.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoSyncUserOnlyConnTerminal.Checked = false;
            this.chkAutoSyncUserOnlyConnTerminal.CheckedImg = null;
            this.chkAutoSyncUserOnlyConnTerminal.CheckText = "#연결된 단말기만 동기화";
            this.chkAutoSyncUserOnlyConnTerminal.Location = new System.Drawing.Point(33, 92);
            this.chkAutoSyncUserOnlyConnTerminal.Name = "chkAutoSyncUserOnlyConnTerminal";
            this.chkAutoSyncUserOnlyConnTerminal.NotCheckedImg = null;
            this.chkAutoSyncUserOnlyConnTerminal.Size = new System.Drawing.Size(261, 19);
            this.chkAutoSyncUserOnlyConnTerminal.TabIndex = 4;
            this.chkAutoSyncUserOnlyConnTerminal.CheckedChanged += new System.EventHandler(this.chkAutoSynUserOnlyConnTerminal_CheckedChanged);
            this.chkAutoSyncUserOnlyConnTerminal.MouseEnter += new System.EventHandler(this.chkAutoSynUserOnlyConnTerminal_MouseEnter);
            // 
            // expando_auth
            // 
            this.expando_auth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_auth.Animate = true;
            this.expando_auth.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_auth.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_auth.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_auth.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_auth.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_auth.CustomHeaderSettings.TitleGradient = true;
            this.expando_auth.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_auth.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_auth.ExpandedHeight = 81;
            this.expando_auth.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_auth.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkAutoUpload,
            this.chkSaveOnlySucces});
            this.expando_auth.Location = new System.Drawing.Point(12, 184);
            this.expando_auth.Name = "expando_auth";
            this.expando_auth.Size = new System.Drawing.Size(331, 81);
            this.expando_auth.SpecialGroup = true;
            this.expando_auth.TabIndex = 0;
            this.expando_auth.Text = "#인증";
            this.expando_auth.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkAutoUpload
            // 
            this.chkAutoUpload.AutoSize = true;
            this.chkAutoUpload.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoUpload.Checked = false;
            this.chkAutoUpload.CheckedImg = null;
            this.chkAutoUpload.CheckText = "#단말기 인증기록 단말 연결시 자동으로 받기";
            this.chkAutoUpload.Location = new System.Drawing.Point(10, 35);
            this.chkAutoUpload.Name = "chkAutoUpload";
            this.chkAutoUpload.NotCheckedImg = null;
            this.chkAutoUpload.Size = new System.Drawing.Size(273, 19);
            this.chkAutoUpload.TabIndex = 7;
            this.chkAutoUpload.CheckedChanged += new System.EventHandler(this.chkAutoUpload_CheckedChanged);
            this.chkAutoUpload.MouseEnter += new System.EventHandler(this.chkAutoUpload_MouseEnter);
            // 
            // chkSaveOnlySucces
            // 
            this.chkSaveOnlySucces.AutoSize = true;
            this.chkSaveOnlySucces.BackColor = System.Drawing.Color.Transparent;
            this.chkSaveOnlySucces.Checked = false;
            this.chkSaveOnlySucces.CheckedImg = null;
            this.chkSaveOnlySucces.CheckText = "#인증 성공 기록만 저장";
            this.chkSaveOnlySucces.Location = new System.Drawing.Point(10, 54);
            this.chkSaveOnlySucces.Name = "chkSaveOnlySucces";
            this.chkSaveOnlySucces.NotCheckedImg = null;
            this.chkSaveOnlySucces.Size = new System.Drawing.Size(154, 19);
            this.chkSaveOnlySucces.TabIndex = 8;
            this.chkSaveOnlySucces.CheckedChanged += new System.EventHandler(this.chkSaveOnlySucces_CheckedChanged);
            this.chkSaveOnlySucces.MouseEnter += new System.EventHandler(this.chkSaveOnlySucces_MouseEnter);
            // 
            // expando_door
            // 
            this.expando_door.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_door.Animate = true;
            this.expando_door.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_door.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_door.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_door.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_door.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_door.CustomHeaderSettings.TitleGradient = true;
            this.expando_door.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_door.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_door.ExpandedHeight = 62;
            this.expando_door.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_door.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkSaveDoorEvent});
            this.expando_door.Location = new System.Drawing.Point(12, 277);
            this.expando_door.Name = "expando_door";
            this.expando_door.Size = new System.Drawing.Size(331, 62);
            this.expando_door.SpecialGroup = true;
            this.expando_door.TabIndex = 0;
            this.expando_door.Text = "#출입문";
            this.expando_door.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkSaveDoorEvent
            // 
            this.chkSaveDoorEvent.AutoSize = true;
            this.chkSaveDoorEvent.BackColor = System.Drawing.Color.Transparent;
            this.chkSaveDoorEvent.Checked = false;
            this.chkSaveDoorEvent.CheckedImg = null;
            this.chkSaveDoorEvent.CheckText = "#출입문 열림/닫힘 로그 저장함";
            this.chkSaveDoorEvent.Location = new System.Drawing.Point(10, 35);
            this.chkSaveDoorEvent.Name = "chkSaveDoorEvent";
            this.chkSaveDoorEvent.NotCheckedImg = null;
            this.chkSaveDoorEvent.Size = new System.Drawing.Size(195, 19);
            this.chkSaveDoorEvent.TabIndex = 9;
            this.chkSaveDoorEvent.CheckedChanged += new System.EventHandler(this.chkSaveDoorEvent_CheckedChanged);
            this.chkSaveDoorEvent.MouseEnter += new System.EventHandler(this.chkSaveDoorEvent_MouseEnter);
            // 
            // expando_export
            // 
            this.expando_export.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_export.Animate = true;
            this.expando_export.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_export.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_export.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_export.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_export.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_export.CustomHeaderSettings.TitleGradient = true;
            this.expando_export.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_export.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_export.ExpandedHeight = 77;
            this.expando_export.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_export.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkTransPicture,
            this.chkIncludeAuthData});
            this.expando_export.Location = new System.Drawing.Point(12, 351);
            this.expando_export.Name = "expando_export";
            this.expando_export.Size = new System.Drawing.Size(331, 77);
            this.expando_export.SpecialGroup = true;
            this.expando_export.TabIndex = 0;
            this.expando_export.Text = "#데이터 내보내기";
            this.expando_export.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkTransPicture
            // 
            this.chkTransPicture.AutoSize = true;
            this.chkTransPicture.BackColor = System.Drawing.Color.Transparent;
            this.chkTransPicture.Checked = false;
            this.chkTransPicture.CheckedImg = null;
            this.chkTransPicture.CheckText = "#외부 전송 시 사진 이미지 보냄";
            this.chkTransPicture.Location = new System.Drawing.Point(10, 35);
            this.chkTransPicture.Name = "chkTransPicture";
            this.chkTransPicture.NotCheckedImg = null;
            this.chkTransPicture.Size = new System.Drawing.Size(197, 19);
            this.chkTransPicture.TabIndex = 10;
            this.chkTransPicture.CheckedChanged += new System.EventHandler(this.chkTransPicture_CheckedChanged);
            this.chkTransPicture.MouseEnter += new System.EventHandler(this.chkTransPicture_MouseEnter);
            // 
            // chkIncludeAuthData
            // 
            this.chkIncludeAuthData.AutoSize = true;
            this.chkIncludeAuthData.BackColor = System.Drawing.Color.Transparent;
            this.chkIncludeAuthData.Checked = false;
            this.chkIncludeAuthData.CheckedImg = null;
            this.chkIncludeAuthData.CheckText = "#자료 입출력 시 인증매체 포함";
            this.chkIncludeAuthData.Location = new System.Drawing.Point(10, 53);
            this.chkIncludeAuthData.Name = "chkIncludeAuthData";
            this.chkIncludeAuthData.NotCheckedImg = null;
            this.chkIncludeAuthData.Size = new System.Drawing.Size(193, 19);
            this.chkIncludeAuthData.TabIndex = 11;
            this.chkIncludeAuthData.CheckedChanged += new System.EventHandler(this.chkIncludeAuthData_CheckedChanged);
            this.chkIncludeAuthData.MouseEnter += new System.EventHandler(this.chkIncludeAuthData_MouseEnter);
            // 
            // expando_access
            // 
            this.expando_access.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_access.Animate = true;
            this.expando_access.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_access.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_access.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_access.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_access.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_access.CustomHeaderSettings.TitleGradient = true;
            this.expando_access.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_access.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_access.ExpandedHeight = 103;
            this.expando_access.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_access.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkAdminRestrict,
            this.chkDefaultNotAccess,
            this.lblBlockingTime,
            this.txtBlockingTime});
            this.expando_access.Location = new System.Drawing.Point(12, 440);
            this.expando_access.Name = "expando_access";
            this.expando_access.Size = new System.Drawing.Size(331, 103);
            this.expando_access.SpecialGroup = true;
            this.expando_access.TabIndex = 0;
            this.expando_access.Text = "#출입통제";
            this.expando_access.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkAdminRestrict
            // 
            this.chkAdminRestrict.AutoSize = true;
            this.chkAdminRestrict.BackColor = System.Drawing.Color.Transparent;
            this.chkAdminRestrict.Checked = false;
            this.chkAdminRestrict.CheckedImg = null;
            this.chkAdminRestrict.CheckText = "#관리자 출입통제 권한 제한함";
            this.chkAdminRestrict.Location = new System.Drawing.Point(10, 35);
            this.chkAdminRestrict.Name = "chkAdminRestrict";
            this.chkAdminRestrict.NotCheckedImg = null;
            this.chkAdminRestrict.Size = new System.Drawing.Size(190, 19);
            this.chkAdminRestrict.TabIndex = 12;
            this.chkAdminRestrict.CheckedChanged += new System.EventHandler(this.chkAdminRestrict_CheckedChanged);
            this.chkAdminRestrict.MouseEnter += new System.EventHandler(this.chkAdminRestrict_MouseEnter);
            // 
            // chkDefaultNotAccess
            // 
            this.chkDefaultNotAccess.AutoSize = true;
            this.chkDefaultNotAccess.BackColor = System.Drawing.Color.Transparent;
            this.chkDefaultNotAccess.Checked = false;
            this.chkDefaultNotAccess.CheckedImg = null;
            this.chkDefaultNotAccess.CheckText = "#출입통제 미지정자 출입제한";
            this.chkDefaultNotAccess.Location = new System.Drawing.Point(10, 53);
            this.chkDefaultNotAccess.Name = "chkDefaultNotAccess";
            this.chkDefaultNotAccess.NotCheckedImg = null;
            this.chkDefaultNotAccess.Size = new System.Drawing.Size(189, 19);
            this.chkDefaultNotAccess.TabIndex = 13;
            this.chkDefaultNotAccess.CheckedChanged += new System.EventHandler(this.chkDefaultNotAccess_CheckedChanged);
            this.chkDefaultNotAccess.MouseEnter += new System.EventHandler(this.chkDefaultNotAccess_MouseEnter);
            // 
            // lblBlockingTime
            // 
            this.lblBlockingTime.AutoSize = true;
            this.lblBlockingTime.Location = new System.Drawing.Point(12, 77);
            this.lblBlockingTime.Name = "lblBlockingTime";
            this.lblBlockingTime.Size = new System.Drawing.Size(140, 13);
            this.lblBlockingTime.TabIndex = 2;
            this.lblBlockingTime.Text = "#이중 인증 방지 시간(초)";
            this.lblBlockingTime.MouseEnter += new System.EventHandler(this.txtBlockingTime_MouseEnter);
            // 
            // txtBlockingTime
            // 
            this.txtBlockingTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtBlockingTime.ExceptChar = null;
            this.txtBlockingTime.Location = new System.Drawing.Point(195, 73);
            this.txtBlockingTime.MaxLength = 5;
            this.txtBlockingTime.Name = "txtBlockingTime";
            this.txtBlockingTime.Size = new System.Drawing.Size(121, 21);
            this.txtBlockingTime.TabIndex = 14;
            this.txtBlockingTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBlockingTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtBlockingTime.WaterMarkContensText = "";
            this.txtBlockingTime.TextChanged += new System.EventHandler(this.txtBlockingTime_TextChanged);
            this.txtBlockingTime.MouseEnter += new System.EventHandler(this.txtBlockingTime_MouseEnter);
            // 
            // expando_picture
            // 
            this.expando_picture.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_picture.Animate = true;
            this.expando_picture.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_picture.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_picture.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_picture.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_picture.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_picture.CustomHeaderSettings.TitleGradient = true;
            this.expando_picture.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_picture.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_picture.ExpandedHeight = 135;
            this.expando_picture.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_picture.Items.AddRange(new System.Windows.Forms.Control[] {
            this.lblPicturePath,
            this.txtPicturePath2,
            this.lblPicturePath2,
            this.txtPicturePath,
            this.btnFindPicture,
            this.btnFindPicture2});
            this.expando_picture.Location = new System.Drawing.Point(12, 555);
            this.expando_picture.Name = "expando_picture";
            this.expando_picture.Size = new System.Drawing.Size(331, 135);
            this.expando_picture.SpecialGroup = true;
            this.expando_picture.TabIndex = 0;
            this.expando_picture.Text = "#사진 정보";
            this.expando_picture.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // lblPicturePath
            // 
            this.lblPicturePath.AutoSize = true;
            this.lblPicturePath.Location = new System.Drawing.Point(10, 35);
            this.lblPicturePath.Name = "lblPicturePath";
            this.lblPicturePath.Size = new System.Drawing.Size(120, 13);
            this.lblPicturePath.TabIndex = 1;
            this.lblPicturePath.Text = "#사진 로그 저장 경로";
            // 
            // txtPicturePath2
            // 
            this.txtPicturePath2.Location = new System.Drawing.Point(9, 101);
            this.txtPicturePath2.MaxLength = 50;
            this.txtPicturePath2.Name = "txtPicturePath2";
            this.txtPicturePath2.Size = new System.Drawing.Size(262, 21);
            this.txtPicturePath2.TabIndex = 16;
            this.txtPicturePath2.TextChanged += new System.EventHandler(this.txtPicturePath2_TextChanged);
            this.txtPicturePath2.MouseEnter += new System.EventHandler(this.txtPicturePath2_MouseEnter);
            // 
            // lblPicturePath2
            // 
            this.lblPicturePath2.AutoSize = true;
            this.lblPicturePath2.Location = new System.Drawing.Point(10, 83);
            this.lblPicturePath2.Name = "lblPicturePath2";
            this.lblPicturePath2.Size = new System.Drawing.Size(148, 13);
            this.lblPicturePath2.TabIndex = 1;
            this.lblPicturePath2.Text = "#사진(Jpeg)로그 저장 경로";
            // 
            // txtPicturePath
            // 
            this.txtPicturePath.Location = new System.Drawing.Point(9, 54);
            this.txtPicturePath.MaxLength = 50;
            this.txtPicturePath.Name = "txtPicturePath";
            this.txtPicturePath.Size = new System.Drawing.Size(262, 21);
            this.txtPicturePath.TabIndex = 15;
            this.txtPicturePath.TextChanged += new System.EventHandler(this.txtPicturePath_TextChanged);
            this.txtPicturePath.MouseEnter += new System.EventHandler(this.txtPicturePath_MouseEnter);
            // 
            // btnFindPicture
            // 
            this.btnFindPicture.Location = new System.Drawing.Point(277, 53);
            this.btnFindPicture.Name = "btnFindPicture";
            this.btnFindPicture.Size = new System.Drawing.Size(29, 23);
            this.btnFindPicture.TabIndex = 2;
            this.btnFindPicture.Text = "...";
            this.btnFindPicture.UseVisualStyleBackColor = true;
            this.btnFindPicture.Click += new System.EventHandler(this.btnFindPicture_Click);
            this.btnFindPicture.MouseEnter += new System.EventHandler(this.txtPicturePath_MouseEnter);
            // 
            // btnFindPicture2
            // 
            this.btnFindPicture2.Location = new System.Drawing.Point(277, 100);
            this.btnFindPicture2.Name = "btnFindPicture2";
            this.btnFindPicture2.Size = new System.Drawing.Size(29, 23);
            this.btnFindPicture2.TabIndex = 2;
            this.btnFindPicture2.Text = "...";
            this.btnFindPicture2.UseVisualStyleBackColor = true;
            this.btnFindPicture2.Click += new System.EventHandler(this.btnFindPicture2_Click);
            this.btnFindPicture2.MouseEnter += new System.EventHandler(this.txtPicturePath2_MouseEnter);
            // 
            // expando_security
            // 
            this.expando_security.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_security.Animate = true;
            this.expando_security.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_security.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_security.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_security.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_security.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_security.CustomHeaderSettings.TitleGradient = true;
            this.expando_security.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_security.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_security.ExpandedHeight = 77;
            this.expando_security.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_security.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkEncryptedPacket,
            this.chkEncryptedUser});
            this.expando_security.Location = new System.Drawing.Point(12, 702);
            this.expando_security.Name = "expando_security";
            this.expando_security.Size = new System.Drawing.Size(331, 77);
            this.expando_security.SpecialGroup = true;
            this.expando_security.TabIndex = 0;
            this.expando_security.Text = "#보안";
            this.expando_security.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkEncryptedPacket
            // 
            this.chkEncryptedPacket.AutoSize = true;
            this.chkEncryptedPacket.BackColor = System.Drawing.Color.Transparent;
            this.chkEncryptedPacket.Checked = false;
            this.chkEncryptedPacket.CheckedImg = null;
            this.chkEncryptedPacket.CheckText = "#암호화된 패킷 사용";
            this.chkEncryptedPacket.Location = new System.Drawing.Point(10, 35);
            this.chkEncryptedPacket.Name = "chkEncryptedPacket";
            this.chkEncryptedPacket.NotCheckedImg = null;
            this.chkEncryptedPacket.Size = new System.Drawing.Size(139, 19);
            this.chkEncryptedPacket.TabIndex = 17;
            this.chkEncryptedPacket.CheckedChanged += new System.EventHandler(this.chkEncryptedPacket_CheckedChanged);
            this.chkEncryptedPacket.MouseEnter += new System.EventHandler(this.chkEncryptedPacket_MouseEnter);
            // 
            // chkEncryptedUser
            // 
            this.chkEncryptedUser.AutoSize = true;
            this.chkEncryptedUser.BackColor = System.Drawing.Color.Transparent;
            this.chkEncryptedUser.Checked = false;
            this.chkEncryptedUser.CheckedImg = null;
            this.chkEncryptedUser.CheckText = "#사용자 정보 암호화";
            this.chkEncryptedUser.Location = new System.Drawing.Point(10, 53);
            this.chkEncryptedUser.Name = "chkEncryptedUser";
            this.chkEncryptedUser.NotCheckedImg = null;
            this.chkEncryptedUser.Size = new System.Drawing.Size(139, 19);
            this.chkEncryptedUser.TabIndex = 18;
            this.chkEncryptedUser.CheckedChanged += new System.EventHandler(this.chkEncryptedUser_CheckedChanged);
            this.chkEncryptedUser.MouseEnter += new System.EventHandler(this.chkEncryptedUser_MouseEnter);
            // 
            // expando_other
            // 
            this.expando_other.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.expando_other.Animate = true;
            this.expando_other.CustomHeaderSettings.NormalBackColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.NormalBorderColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.NormalGradientEndColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.NormalGradientStartColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.NormalTitleColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.NormalTitleHotColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.SpecialBackColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.SpecialBorderColor = System.Drawing.Color.White;
            this.expando_other.CustomHeaderSettings.SpecialGradientEndColor = System.Drawing.Color.WhiteSmoke;
            this.expando_other.CustomHeaderSettings.SpecialGradientStartColor = System.Drawing.Color.Silver;
            this.expando_other.CustomHeaderSettings.SpecialTitleColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.expando_other.CustomHeaderSettings.SpecialTitleHotColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(94)))), ((int)(((byte)(0)))));
            this.expando_other.CustomHeaderSettings.TitleGradient = true;
            this.expando_other.CustomSettings.NormalBorderColor = System.Drawing.Color.WhiteSmoke;
            this.expando_other.CustomSettings.SpecialBorderColor = System.Drawing.Color.LightGray;
            this.expando_other.ExpandedHeight = 155;
            this.expando_other.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_other.Items.AddRange(new System.Windows.Forms.Control[] {
            this.cbbLanguage,
            this.lblLanguage,
            this.lblMainLogoPath,
            this.btnFindMainLogoPath,
            this.pic_LogoPicture,
            this.btnDeleteLogoPic});
            this.expando_other.Location = new System.Drawing.Point(12, 791);
            this.expando_other.Name = "expando_other";
            this.expando_other.Size = new System.Drawing.Size(331, 155);
            this.expando_other.SpecialGroup = true;
            this.expando_other.TabIndex = 1;
            this.expando_other.Text = "#기타";
            this.expando_other.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // cbbLanguage
            // 
            this.cbbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLanguage.FormattingEnabled = true;
            this.cbbLanguage.Location = new System.Drawing.Point(195, 38);
            this.cbbLanguage.Name = "cbbLanguage";
            this.cbbLanguage.Size = new System.Drawing.Size(121, 21);
            this.cbbLanguage.TabIndex = 19;
            this.cbbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbbLanguage_SelectedIndexChanged);
            this.cbbLanguage.MouseEnter += new System.EventHandler(this.cbbLanguage_MouseEnter);
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(10, 42);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(93, 13);
            this.lblLanguage.TabIndex = 2;
            this.lblLanguage.Text = "#서버 언어 선택";
            this.lblLanguage.MouseEnter += new System.EventHandler(this.cbbLanguage_MouseEnter);
            // 
            // lblMainLogoPath
            // 
            this.lblMainLogoPath.AutoSize = true;
            this.lblMainLogoPath.Location = new System.Drawing.Point(11, 71);
            this.lblMainLogoPath.Name = "lblMainLogoPath";
            this.lblMainLogoPath.Size = new System.Drawing.Size(147, 13);
            this.lblMainLogoPath.TabIndex = 1;
            this.lblMainLogoPath.Text = "#메인 화면 로그 사진 경로";
            // 
            // btnFindMainLogoPath
            // 
            this.btnFindMainLogoPath.Location = new System.Drawing.Point(195, 66);
            this.btnFindMainLogoPath.Name = "btnFindMainLogoPath";
            this.btnFindMainLogoPath.Size = new System.Drawing.Size(29, 23);
            this.btnFindMainLogoPath.TabIndex = 20;
            this.btnFindMainLogoPath.Text = "...";
            this.btnFindMainLogoPath.UseVisualStyleBackColor = true;
            this.btnFindMainLogoPath.Click += new System.EventHandler(this.btnFindMainLogoPath_Click);
            // 
            // pic_LogoPicture
            // 
            this.pic_LogoPicture.Location = new System.Drawing.Point(15, 94);
            this.pic_LogoPicture.Name = "pic_LogoPicture";
            this.pic_LogoPicture.Size = new System.Drawing.Size(100, 50);
            this.pic_LogoPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_LogoPicture.TabIndex = 5;
            this.pic_LogoPicture.TabStop = false;
            // 
            // btnDeleteLogoPic
            // 
            this.btnDeleteLogoPic.Location = new System.Drawing.Point(228, 66);
            this.btnDeleteLogoPic.Name = "btnDeleteLogoPic";
            this.btnDeleteLogoPic.Size = new System.Drawing.Size(51, 23);
            this.btnDeleteLogoPic.TabIndex = 21;
            this.btnDeleteLogoPic.Text = "#삭제";
            this.btnDeleteLogoPic.UseVisualStyleBackColor = true;
            this.btnDeleteLogoPic.Click += new System.EventHandler(this.btnDeleteLogoPic_Click);
            // 
            // grbCipher
            // 
            this.grbCipher.BackgroundColor = System.Drawing.Color.White;
            this.grbCipher.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbCipher.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbCipher.BorderColor = System.Drawing.Color.Silver;
            this.grbCipher.BorderThickness = 1F;
            this.grbCipher.Controls.Add(this.chkVidRange);
            this.grbCipher.Controls.Add(this.lblFromTo);
            this.grbCipher.Controls.Add(this.lblUniqueLength);
            this.grbCipher.Controls.Add(this.lblUidLength);
            this.grbCipher.Controls.Add(this.lblTidLength);
            this.grbCipher.Controls.Add(this.txtTidLength);
            this.grbCipher.Controls.Add(this.txtMaxVid);
            this.grbCipher.Controls.Add(this.txtMinVid);
            this.grbCipher.Controls.Add(this.txtUniqueLength);
            this.grbCipher.Controls.Add(this.txtUidLength);
            this.grbCipher.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbCipher.GroupImage = null;
            this.grbCipher.GroupTitle = "#자릿수 설정";
            this.grbCipher.Location = new System.Drawing.Point(390, 172);
            this.grbCipher.Name = "grbCipher";
            this.grbCipher.Padding = new System.Windows.Forms.Padding(20);
            this.grbCipher.PaintGroupBox = false;
            this.grbCipher.RoundCorners = 1;
            this.grbCipher.ShadowColor = System.Drawing.Color.Silver;
            this.grbCipher.ShadowControl = true;
            this.grbCipher.ShadowThickness = 3;
            this.grbCipher.Size = new System.Drawing.Size(315, 146);
            this.grbCipher.TabIndex = 11;
            this.grbCipher.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // chkVidRange
            // 
            this.chkVidRange.AutoSize = true;
            this.chkVidRange.BackColor = System.Drawing.Color.Transparent;
            this.chkVidRange.Checked = false;
            this.chkVidRange.CheckedImg = null;
            this.chkVidRange.CheckText = "방문객 ID 범위";
            this.chkVidRange.Location = new System.Drawing.Point(17, 113);
            this.chkVidRange.Name = "chkVidRange";
            this.chkVidRange.NotCheckedImg = null;
            this.chkVidRange.Size = new System.Drawing.Size(112, 19);
            this.chkVidRange.TabIndex = 27;
            this.chkVidRange.CheckedChanged += new System.EventHandler(this.chkVidRange_CheckedChanged);
            this.chkVidRange.MouseEnter += new System.EventHandler(this.chkVidRange_MouseEnter);
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Enabled = false;
            this.lblFromTo.Location = new System.Drawing.Point(231, 116);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(11, 12);
            this.lblFromTo.TabIndex = 1;
            this.lblFromTo.Text = "-";
            // 
            // lblUniqueLength
            // 
            this.lblUniqueLength.AutoSize = true;
            this.lblUniqueLength.Location = new System.Drawing.Point(17, 89);
            this.lblUniqueLength.Name = "lblUniqueLength";
            this.lblUniqueLength.Size = new System.Drawing.Size(136, 12);
            this.lblUniqueLength.TabIndex = 1;
            this.lblUniqueLength.Text = "#고유번호 자릿수(1~20)";
            this.lblUniqueLength.MouseEnter += new System.EventHandler(this.txtUniqueLength_MouseEnter);
            // 
            // lblUidLength
            // 
            this.lblUidLength.AutoSize = true;
            this.lblUidLength.Location = new System.Drawing.Point(17, 62);
            this.lblUidLength.Name = "lblUidLength";
            this.lblUidLength.Size = new System.Drawing.Size(133, 12);
            this.lblUidLength.TabIndex = 1;
            this.lblUidLength.Text = "#사용자 ID 자릿수(1~8)";
            this.lblUidLength.MouseEnter += new System.EventHandler(this.txtUidLength_MouseEnter);
            // 
            // lblTidLength
            // 
            this.lblTidLength.AutoSize = true;
            this.lblTidLength.Location = new System.Drawing.Point(17, 35);
            this.lblTidLength.Name = "lblTidLength";
            this.lblTidLength.Size = new System.Drawing.Size(133, 12);
            this.lblTidLength.TabIndex = 1;
            this.lblTidLength.Text = "#단말기 ID 자릿수(1~8)";
            this.lblTidLength.MouseEnter += new System.EventHandler(this.txtTidLength_MouseEnter);
            // 
            // txtTidLength
            // 
            this.txtTidLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtTidLength.ExceptChar = null;
            this.txtTidLength.Location = new System.Drawing.Point(225, 31);
            this.txtTidLength.MaxLength = 1;
            this.txtTidLength.Name = "txtTidLength";
            this.txtTidLength.Size = new System.Drawing.Size(75, 21);
            this.txtTidLength.TabIndex = 24;
            this.txtTidLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTidLength.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtTidLength.WaterMarkContensText = "";
            this.txtTidLength.TextChanged += new System.EventHandler(this.txtTidLength_TextChanged);
            this.txtTidLength.MouseEnter += new System.EventHandler(this.txtTidLength_MouseEnter);
            // 
            // txtMaxVid
            // 
            this.txtMaxVid.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMaxVid.Enabled = false;
            this.txtMaxVid.ExceptChar = null;
            this.txtMaxVid.Location = new System.Drawing.Point(247, 112);
            this.txtMaxVid.MaxLength = 8;
            this.txtMaxVid.Name = "txtMaxVid";
            this.txtMaxVid.Size = new System.Drawing.Size(62, 21);
            this.txtMaxVid.TabIndex = 29;
            this.txtMaxVid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxVid.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMaxVid.WaterMarkContensText = "";
            this.txtMaxVid.TextChanged += new System.EventHandler(this.txtMaxVid_TextChanged);
            this.txtMaxVid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMinVid_KeyPress);
            this.txtMaxVid.MouseEnter += new System.EventHandler(this.txtMaxVid_MouseEnter);
            // 
            // txtMinVid
            // 
            this.txtMinVid.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMinVid.Enabled = false;
            this.txtMinVid.ExceptChar = null;
            this.txtMinVid.Location = new System.Drawing.Point(165, 112);
            this.txtMinVid.MaxLength = 8;
            this.txtMinVid.Name = "txtMinVid";
            this.txtMinVid.Size = new System.Drawing.Size(62, 21);
            this.txtMinVid.TabIndex = 28;
            this.txtMinVid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMinVid.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMinVid.WaterMarkContensText = "";
            this.txtMinVid.TextChanged += new System.EventHandler(this.txtMinVid_TextChanged);
            this.txtMinVid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMinVid_KeyPress);
            this.txtMinVid.MouseEnter += new System.EventHandler(this.txtMinVid_MouseEnter);
            // 
            // txtUniqueLength
            // 
            this.txtUniqueLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtUniqueLength.ExceptChar = null;
            this.txtUniqueLength.Location = new System.Drawing.Point(225, 85);
            this.txtUniqueLength.MaxLength = 2;
            this.txtUniqueLength.Name = "txtUniqueLength";
            this.txtUniqueLength.Size = new System.Drawing.Size(75, 21);
            this.txtUniqueLength.TabIndex = 26;
            this.txtUniqueLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUniqueLength.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtUniqueLength.WaterMarkContensText = "";
            this.txtUniqueLength.TextChanged += new System.EventHandler(this.txtUniqueLength_TextChanged);
            this.txtUniqueLength.MouseEnter += new System.EventHandler(this.txtUniqueLength_MouseEnter);
            // 
            // txtUidLength
            // 
            this.txtUidLength.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtUidLength.ExceptChar = null;
            this.txtUidLength.Location = new System.Drawing.Point(225, 58);
            this.txtUidLength.MaxLength = 1;
            this.txtUidLength.Name = "txtUidLength";
            this.txtUidLength.Size = new System.Drawing.Size(75, 21);
            this.txtUidLength.TabIndex = 25;
            this.txtUidLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUidLength.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtUidLength.WaterMarkContensText = "";
            this.txtUidLength.TextChanged += new System.EventHandler(this.txtUidLength_TextChanged);
            this.txtUidLength.MouseEnter += new System.EventHandler(this.txtUidLength_MouseEnter);
            // 
            // grbDataSavePeriod
            // 
            this.grbDataSavePeriod.BackgroundColor = System.Drawing.Color.White;
            this.grbDataSavePeriod.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbDataSavePeriod.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbDataSavePeriod.BorderColor = System.Drawing.Color.Silver;
            this.grbDataSavePeriod.BorderThickness = 1F;
            this.grbDataSavePeriod.Controls.Add(this.lblTCmdSaveDays);
            this.grbDataSavePeriod.Controls.Add(this.lblLogSaveDays);
            this.grbDataSavePeriod.Controls.Add(this.lblAccSaveDays);
            this.grbDataSavePeriod.Controls.Add(this.txtAccSaveDays);
            this.grbDataSavePeriod.Controls.Add(this.txtTCmdSaveDays);
            this.grbDataSavePeriod.Controls.Add(this.txtLogSaveDays);
            this.grbDataSavePeriod.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbDataSavePeriod.GroupImage = null;
            this.grbDataSavePeriod.GroupTitle = "#자료 보관 기간";
            this.grbDataSavePeriod.Location = new System.Drawing.Point(390, 324);
            this.grbDataSavePeriod.Name = "grbDataSavePeriod";
            this.grbDataSavePeriod.Padding = new System.Windows.Forms.Padding(20);
            this.grbDataSavePeriod.PaintGroupBox = false;
            this.grbDataSavePeriod.RoundCorners = 1;
            this.grbDataSavePeriod.ShadowColor = System.Drawing.Color.Silver;
            this.grbDataSavePeriod.ShadowControl = true;
            this.grbDataSavePeriod.ShadowThickness = 3;
            this.grbDataSavePeriod.Size = new System.Drawing.Size(315, 120);
            this.grbDataSavePeriod.TabIndex = 11;
            this.grbDataSavePeriod.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // lblTCmdSaveDays
            // 
            this.lblTCmdSaveDays.AutoSize = true;
            this.lblTCmdSaveDays.Location = new System.Drawing.Point(17, 90);
            this.lblTCmdSaveDays.Name = "lblTCmdSaveDays";
            this.lblTCmdSaveDays.Size = new System.Drawing.Size(184, 12);
            this.lblTCmdSaveDays.TabIndex = 1;
            this.lblTCmdSaveDays.Text = "#단말기 명령 보관 일 수(0~5000)";
            this.lblTCmdSaveDays.MouseEnter += new System.EventHandler(this.txtTCmdSaveDays_MouseEnter);
            // 
            // lblLogSaveDays
            // 
            this.lblLogSaveDays.AutoSize = true;
            this.lblLogSaveDays.Location = new System.Drawing.Point(17, 63);
            this.lblLogSaveDays.Name = "lblLogSaveDays";
            this.lblLogSaveDays.Size = new System.Drawing.Size(180, 12);
            this.lblLogSaveDays.TabIndex = 1;
            this.lblLogSaveDays.Text = "#이벤트 로그 보관 일수(0~5000)";
            this.lblLogSaveDays.MouseEnter += new System.EventHandler(this.txtLogSaveDays_MouseEnter);
            // 
            // lblAccSaveDays
            // 
            this.lblAccSaveDays.AutoSize = true;
            this.lblAccSaveDays.Location = new System.Drawing.Point(17, 36);
            this.lblAccSaveDays.Name = "lblAccSaveDays";
            this.lblAccSaveDays.Size = new System.Drawing.Size(174, 12);
            this.lblAccSaveDays.TabIndex = 1;
            this.lblAccSaveDays.Text = "#인증 로그 보관 일수(0~50000)";
            this.lblAccSaveDays.MouseEnter += new System.EventHandler(this.txtAccSaveDays_MouseEnter);
            // 
            // txtAccSaveDays
            // 
            this.txtAccSaveDays.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtAccSaveDays.ExceptChar = null;
            this.txtAccSaveDays.Location = new System.Drawing.Point(225, 32);
            this.txtAccSaveDays.MaxLength = 5;
            this.txtAccSaveDays.Name = "txtAccSaveDays";
            this.txtAccSaveDays.Size = new System.Drawing.Size(75, 21);
            this.txtAccSaveDays.TabIndex = 30;
            this.txtAccSaveDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccSaveDays.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtAccSaveDays.WaterMarkContensText = "";
            this.txtAccSaveDays.TextChanged += new System.EventHandler(this.txtAccSaveDays_TextChanged);
            this.txtAccSaveDays.MouseEnter += new System.EventHandler(this.txtAccSaveDays_MouseEnter);
            // 
            // txtTCmdSaveDays
            // 
            this.txtTCmdSaveDays.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtTCmdSaveDays.ExceptChar = null;
            this.txtTCmdSaveDays.Location = new System.Drawing.Point(225, 86);
            this.txtTCmdSaveDays.MaxLength = 4;
            this.txtTCmdSaveDays.Name = "txtTCmdSaveDays";
            this.txtTCmdSaveDays.Size = new System.Drawing.Size(75, 21);
            this.txtTCmdSaveDays.TabIndex = 32;
            this.txtTCmdSaveDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTCmdSaveDays.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtTCmdSaveDays.WaterMarkContensText = "";
            this.txtTCmdSaveDays.TextChanged += new System.EventHandler(this.txtTCmdSaveDays_TextChanged);
            this.txtTCmdSaveDays.MouseEnter += new System.EventHandler(this.txtTCmdSaveDays_MouseEnter);
            // 
            // txtLogSaveDays
            // 
            this.txtLogSaveDays.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtLogSaveDays.ExceptChar = null;
            this.txtLogSaveDays.Location = new System.Drawing.Point(225, 59);
            this.txtLogSaveDays.MaxLength = 4;
            this.txtLogSaveDays.Name = "txtLogSaveDays";
            this.txtLogSaveDays.Size = new System.Drawing.Size(75, 21);
            this.txtLogSaveDays.TabIndex = 31;
            this.txtLogSaveDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtLogSaveDays.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtLogSaveDays.WaterMarkContensText = "";
            this.txtLogSaveDays.TextChanged += new System.EventHandler(this.txtLogSaveDays_TextChanged);
            this.txtLogSaveDays.MouseEnter += new System.EventHandler(this.txtLogSaveDays_MouseEnter);
            // 
            // grbTerminal
            // 
            this.grbTerminal.BackgroundColor = System.Drawing.Color.White;
            this.grbTerminal.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbTerminal.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbTerminal.BorderColor = System.Drawing.Color.Silver;
            this.grbTerminal.BorderThickness = 1F;
            this.grbTerminal.Controls.Add(this.lblPollingTime);
            this.grbTerminal.Controls.Add(this.lblTerminalPort);
            this.grbTerminal.Controls.Add(this.txtTerminalPort);
            this.grbTerminal.Controls.Add(this.txtPollingtime);
            this.grbTerminal.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbTerminal.GroupImage = null;
            this.grbTerminal.GroupTitle = "#단말기 연결 설정";
            this.grbTerminal.Location = new System.Drawing.Point(390, 71);
            this.grbTerminal.Name = "grbTerminal";
            this.grbTerminal.Padding = new System.Windows.Forms.Padding(20);
            this.grbTerminal.PaintGroupBox = false;
            this.grbTerminal.RoundCorners = 1;
            this.grbTerminal.ShadowColor = System.Drawing.Color.Silver;
            this.grbTerminal.ShadowControl = true;
            this.grbTerminal.ShadowThickness = 3;
            this.grbTerminal.Size = new System.Drawing.Size(315, 92);
            this.grbTerminal.TabIndex = 11;
            this.grbTerminal.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // lblPollingTime
            // 
            this.lblPollingTime.AutoSize = true;
            this.lblPollingTime.Location = new System.Drawing.Point(17, 57);
            this.lblPollingTime.Name = "lblPollingTime";
            this.lblPollingTime.Size = new System.Drawing.Size(141, 12);
            this.lblPollingTime.TabIndex = 1;
            this.lblPollingTime.Text = "#연결 상태 체크 간격(초)";
            this.lblPollingTime.MouseEnter += new System.EventHandler(this.txtPollingtime_MouseEnter);
            // 
            // lblTerminalPort
            // 
            this.lblTerminalPort.AutoSize = true;
            this.lblTerminalPort.Location = new System.Drawing.Point(17, 30);
            this.lblTerminalPort.Name = "lblTerminalPort";
            this.lblTerminalPort.Size = new System.Drawing.Size(63, 12);
            this.lblTerminalPort.TabIndex = 1;
            this.lblTerminalPort.Text = "#접속 포트";
            this.lblTerminalPort.MouseEnter += new System.EventHandler(this.txtTerminalPort_MouseEnter);
            // 
            // txtTerminalPort
            // 
            this.txtTerminalPort.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtTerminalPort.ExceptChar = null;
            this.txtTerminalPort.Location = new System.Drawing.Point(225, 26);
            this.txtTerminalPort.MaxLength = 5;
            this.txtTerminalPort.Name = "txtTerminalPort";
            this.txtTerminalPort.Size = new System.Drawing.Size(75, 21);
            this.txtTerminalPort.TabIndex = 22;
            this.txtTerminalPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTerminalPort.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtTerminalPort.WaterMarkContensText = "";
            this.txtTerminalPort.TextChanged += new System.EventHandler(this.txtTerminalPort_TextChanged);
            this.txtTerminalPort.MouseEnter += new System.EventHandler(this.txtTerminalPort_MouseEnter);
            // 
            // txtPollingtime
            // 
            this.txtPollingtime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPollingtime.ExceptChar = null;
            this.txtPollingtime.Location = new System.Drawing.Point(225, 53);
            this.txtPollingtime.MaxLength = 5;
            this.txtPollingtime.Name = "txtPollingtime";
            this.txtPollingtime.Size = new System.Drawing.Size(75, 21);
            this.txtPollingtime.TabIndex = 23;
            this.txtPollingtime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPollingtime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPollingtime.WaterMarkContensText = "";
            this.txtPollingtime.TextChanged += new System.EventHandler(this.txtPollingtime_TextChanged);
            this.txtPollingtime.MouseEnter += new System.EventHandler(this.txtPollingtime_MouseEnter);
            // 
            // btnDDNS
            // 
            this.btnDDNS.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnDDNS.BackColor = System.Drawing.Color.Transparent;
            this.btnDDNS.ColorBase = System.Drawing.Color.LightGray;
            this.btnDDNS.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnDDNS.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnDDNS.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnDDNS.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDDNS.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnDDNS.FadingSpeed = 35;
            this.btnDDNS.FlatAppearance.BorderSize = 0;
            this.btnDDNS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDDNS.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnDDNS.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnDDNS.ImageOffset = 0;
            this.btnDDNS.IsPressed = false;
            this.btnDDNS.KeepPress = false;
            this.btnDDNS.Location = new System.Drawing.Point(390, 34);
            this.btnDDNS.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnDDNS.MenuPos = new System.Drawing.Point(0, 0);
            this.btnDDNS.Name = "btnDDNS";
            this.btnDDNS.Radius = 6;
            this.btnDDNS.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnDDNS.Size = new System.Drawing.Size(315, 25);
            this.btnDDNS.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnDDNS.SplitDistance = 0;
            this.btnDDNS.TabIndex = 4;
            this.btnDDNS.Text = "DDNS";
            this.btnDDNS.Title = "";
            this.btnDDNS.UseVisualStyleBackColor = true;
            this.btnDDNS.Click += new System.EventHandler(this.btnDDNS_Click);
            this.btnDDNS.MouseEnter += new System.EventHandler(this.btnDDNS_MouseEnter);
            // 
            // btnResetConnInfo
            // 
            this.btnResetConnInfo.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnResetConnInfo.BackColor = System.Drawing.Color.Transparent;
            this.btnResetConnInfo.ColorBase = System.Drawing.Color.LightGray;
            this.btnResetConnInfo.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnResetConnInfo.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnResetConnInfo.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnResetConnInfo.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnResetConnInfo.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnResetConnInfo.FadingSpeed = 35;
            this.btnResetConnInfo.FlatAppearance.BorderSize = 0;
            this.btnResetConnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetConnInfo.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnResetConnInfo.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnResetConnInfo.ImageOffset = 0;
            this.btnResetConnInfo.IsPressed = false;
            this.btnResetConnInfo.KeepPress = false;
            this.btnResetConnInfo.Location = new System.Drawing.Point(390, 5);
            this.btnResetConnInfo.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnResetConnInfo.MenuPos = new System.Drawing.Point(0, 0);
            this.btnResetConnInfo.Name = "btnResetConnInfo";
            this.btnResetConnInfo.Radius = 6;
            this.btnResetConnInfo.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnResetConnInfo.Size = new System.Drawing.Size(315, 25);
            this.btnResetConnInfo.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnResetConnInfo.SplitDistance = 0;
            this.btnResetConnInfo.TabIndex = 4;
            this.btnResetConnInfo.Text = "#서버 연결 정보 초기화";
            this.btnResetConnInfo.Title = "";
            this.btnResetConnInfo.UseVisualStyleBackColor = true;
            this.btnResetConnInfo.Click += new System.EventHandler(this.btnResetConnInfo_Click);
            this.btnResetConnInfo.MouseEnter += new System.EventHandler(this.btnResetConnInfo_MouseEnter);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 559);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(727, 50);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // grbElevatorFloor
            // 
            this.grbElevatorFloor.BackgroundColor = System.Drawing.Color.White;
            this.grbElevatorFloor.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbElevatorFloor.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbElevatorFloor.BorderColor = System.Drawing.Color.Silver;
            this.grbElevatorFloor.BorderThickness = 1F;
            this.grbElevatorFloor.Controls.Add(this.lblGround);
            this.grbElevatorFloor.Controls.Add(this.lblbasement);
            this.grbElevatorFloor.Controls.Add(this.txtBasement);
            this.grbElevatorFloor.Controls.Add(this.txtGround);
            this.grbElevatorFloor.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbElevatorFloor.GroupImage = null;
            this.grbElevatorFloor.GroupTitle = "#엘리베이터 층 설정";
            this.grbElevatorFloor.Location = new System.Drawing.Point(390, 451);
            this.grbElevatorFloor.Name = "grbElevatorFloor";
            this.grbElevatorFloor.Padding = new System.Windows.Forms.Padding(20);
            this.grbElevatorFloor.PaintGroupBox = false;
            this.grbElevatorFloor.RoundCorners = 1;
            this.grbElevatorFloor.ShadowColor = System.Drawing.Color.Silver;
            this.grbElevatorFloor.ShadowControl = true;
            this.grbElevatorFloor.ShadowThickness = 3;
            this.grbElevatorFloor.Size = new System.Drawing.Size(315, 91);
            this.grbElevatorFloor.TabIndex = 11;
            this.grbElevatorFloor.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            // 
            // lblGround
            // 
            this.lblGround.AutoSize = true;
            this.lblGround.Location = new System.Drawing.Point(17, 64);
            this.lblGround.Name = "lblGround";
            this.lblGround.Size = new System.Drawing.Size(67, 12);
            this.lblGround.TabIndex = 1;
            this.lblGround.Text = "#지상 층 수";
            // 
            // lblbasement
            // 
            this.lblbasement.AutoSize = true;
            this.lblbasement.Location = new System.Drawing.Point(17, 40);
            this.lblbasement.Name = "lblbasement";
            this.lblbasement.Size = new System.Drawing.Size(67, 12);
            this.lblbasement.TabIndex = 1;
            this.lblbasement.Text = "#지하 층 수";
            // 
            // txtBasement
            // 
            this.txtBasement.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtBasement.ExceptChar = null;
            this.txtBasement.Location = new System.Drawing.Point(225, 35);
            this.txtBasement.MaxLength = 2;
            this.txtBasement.Name = "txtBasement";
            this.txtBasement.Size = new System.Drawing.Size(75, 21);
            this.txtBasement.TabIndex = 30;
            this.txtBasement.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBasement.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtBasement.WaterMarkContensText = "";
            this.txtBasement.TextChanged += new System.EventHandler(this.txtBasement_TextChanged);
            this.txtBasement.MouseEnter += new System.EventHandler(this.txtAccSaveDays_MouseEnter);
            // 
            // txtGround
            // 
            this.txtGround.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtGround.ExceptChar = null;
            this.txtGround.Location = new System.Drawing.Point(225, 59);
            this.txtGround.MaxLength = 2;
            this.txtGround.Name = "txtGround";
            this.txtGround.Size = new System.Drawing.Size(75, 21);
            this.txtGround.TabIndex = 31;
            this.txtGround.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtGround.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtGround.WaterMarkContensText = "";
            this.txtGround.TextChanged += new System.EventHandler(this.txtGround_TextChanged);
            // 
            // ucServerGeneral
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.taskPane1);
            this.Controls.Add(this.grbCipher);
            this.Controls.Add(this.grbElevatorFloor);
            this.Controls.Add(this.grbDataSavePeriod);
            this.Controls.Add(this.grbTerminal);
            this.Controls.Add(this.btnDDNS);
            this.Controls.Add(this.btnResetConnInfo);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucServerGeneral";
            this.Size = new System.Drawing.Size(727, 609);
            this.MouseEnter += new System.EventHandler(this.ucServerGeneral_MouseEnter);
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).EndInit();
            this.taskPane1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expando_user)).EndInit();
            this.expando_user.ResumeLayout(false);
            this.expando_user.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_auth)).EndInit();
            this.expando_auth.ResumeLayout(false);
            this.expando_auth.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_door)).EndInit();
            this.expando_door.ResumeLayout(false);
            this.expando_door.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_export)).EndInit();
            this.expando_export.ResumeLayout(false);
            this.expando_export.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_access)).EndInit();
            this.expando_access.ResumeLayout(false);
            this.expando_access.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_picture)).EndInit();
            this.expando_picture.ResumeLayout(false);
            this.expando_picture.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_security)).EndInit();
            this.expando_security.ResumeLayout(false);
            this.expando_security.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_other)).EndInit();
            this.expando_other.ResumeLayout(false);
            this.expando_other.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_LogoPicture)).EndInit();
            this.grbCipher.ResumeLayout(false);
            this.grbCipher.PerformLayout();
            this.grbDataSavePeriod.ResumeLayout(false);
            this.grbDataSavePeriod.PerformLayout();
            this.grbTerminal.ResumeLayout(false);
            this.grbTerminal.PerformLayout();
            this.grbElevatorFloor.ResumeLayout(false);
            this.grbElevatorFloor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.RibbonButton btnResetConnInfo;
        private unis.controls.CheckBoxEx chkSaveDoorEvent;
        private unis.controls.CheckBoxEx chkSaveOnlySucces;
        private unis.controls.CheckBoxEx chkAutoUpload;
        private unis.controls.CheckBoxEx chkAutoUnique;
        private System.Windows.Forms.Label lblBlockingTime;
        private unis.controls.TextBoxEx txtBlockingTime;
        private unis.controls.CheckBoxEx chkEncryptedUser;
        private unis.controls.CheckBoxEx chkEncryptedPacket;
        private unis.controls.CheckBoxEx chkIncludeAuthData;
        private unis.controls.CheckBoxEx chkMngBlacklist;
        private unis.controls.CheckBoxEx chkAutoSyncUser;
        private unis.controls.CheckBoxEx chkTransPicture;
        private unis.controls.CheckBoxEx chkOverwirteUser;
        private System.Windows.Forms.Button btnFindPicture2;
        private System.Windows.Forms.Button btnFindPicture;
        private System.Windows.Forms.Label lblPicturePath2;
        private System.Windows.Forms.TextBox txtPicturePath2;
        private System.Windows.Forms.Label lblPicturePath;
        private System.Windows.Forms.TextBox txtPicturePath;
        private unis.controls.GradationGroupBox grbTerminal;
        private System.Windows.Forms.Label lblPollingTime;
        private System.Windows.Forms.Label lblTerminalPort;
        private unis.controls.TextBoxEx txtTerminalPort;
        private unis.controls.TextBoxEx txtPollingtime;
        private unis.controls.GradationGroupBox grbCipher;
        private System.Windows.Forms.Label lblUniqueLength;
        private System.Windows.Forms.Label lblUidLength;
        private System.Windows.Forms.Label lblTidLength;
        public unis.controls.TextBoxEx txtTidLength;
        public unis.controls.TextBoxEx txtUniqueLength;
        public unis.controls.TextBoxEx txtUidLength;
        private unis.controls.CheckBoxEx chkVidRange;
        private System.Windows.Forms.Label lblFromTo;
        private unis.controls.TextBoxEx txtMaxVid;
        private unis.controls.TextBoxEx txtMinVid;
        private unis.controls.GradationGroupBox grbDataSavePeriod;
        private System.Windows.Forms.Label lblTCmdSaveDays;
        private System.Windows.Forms.Label lblLogSaveDays;
        private System.Windows.Forms.Label lblAccSaveDays;
        private unis.controls.TextBoxEx txtAccSaveDays;
        private unis.controls.TextBoxEx txtTCmdSaveDays;
        private unis.controls.TextBoxEx txtLogSaveDays;
        private unis.controls.CheckBoxEx chkAdminRestrict;
        private unis.controls.CheckBoxEx chkDefaultNotAccess;
        private unis.controls.RibbonButton btnDDNS;
        private System.Windows.Forms.ComboBox cbbLanguage;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.Button btnFindMainLogoPath;
        private System.Windows.Forms.Label lblMainLogoPath;
        private XPExplorerBar.TaskPane taskPane1;
        private XPExplorerBar.Expando expando_user;
        private XPExplorerBar.Expando expando_auth;
        private XPExplorerBar.Expando expando_door;
        private XPExplorerBar.Expando expando_export;
        private XPExplorerBar.Expando expando_access;
        private XPExplorerBar.Expando expando_other;
        private XPExplorerBar.Expando expando_picture;
        private XPExplorerBar.Expando expando_security;
        private System.Windows.Forms.PictureBox pic_LogoPicture;
        private System.Windows.Forms.Button btnDeleteLogoPic;
        private controls.CheckBoxEx chkLoginUniqueID;
        private controls.CheckBoxEx chkAutoSyncUserOnlyConnTerminal;
        private controls.GradationGroupBox grbElevatorFloor;
        private System.Windows.Forms.Label lblGround;
        private System.Windows.Forms.Label lblbasement;
        private controls.TextBoxEx txtBasement;
        private controls.TextBoxEx txtGround;

    }
}
