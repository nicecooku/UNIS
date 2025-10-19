namespace unis.presentation.view.setting
{
    partial class ucSetAlarmPopup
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
            this.lblMaxCount = new System.Windows.Forms.Label();
            this.lblWndSize = new System.Windows.Forms.Label();
            this.lblCloseTime = new System.Windows.Forms.Label();
            this.lblSec = new System.Windows.Forms.Label();
            this.taskPane1 = new XPExplorerBar.TaskPane();
            this.expando_basic = new XPExplorerBar.Expando();
            this.chkMatchingFail = new unis.controls.CheckBoxEx();
            this.chkNotClose = new unis.controls.CheckBoxEx();
            this.chkDisconnect = new unis.controls.CheckBoxEx();
            this.chkLockError = new unis.controls.CheckBoxEx();
            this.chkCoverOpen = new unis.controls.CheckBoxEx();
            this.chkDoorPick = new unis.controls.CheckBoxEx();
            this.chkBlacklist = new unis.controls.CheckBoxEx();
            this.chkDuressFinger = new unis.controls.CheckBoxEx();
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
            this.grbSound = new unis.controls.GradationGroupBox();
            this.rdbSound = new System.Windows.Forms.RadioButton();
            this.rdbBuzz = new System.Windows.Forms.RadioButton();
            this.rdbNoUse = new System.Windows.Forms.RadioButton();
            this.btnFind = new unis.controls.RibbonButton();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.lblFileName = new System.Windows.Forms.Label();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.txtCloseTime = new unis.controls.TextBoxEx();
            this.txtWndSize = new unis.controls.TextBoxEx();
            this.txtMaxCount = new unis.controls.TextBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).BeginInit();
            this.taskPane1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_basic)).BeginInit();
            this.expando_basic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_acu)).BeginInit();
            this.expando_acu.SuspendLayout();
            this.grbSound.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMaxCount
            // 
            this.lblMaxCount.AutoSize = true;
            this.lblMaxCount.Location = new System.Drawing.Point(15, 15);
            this.lblMaxCount.Name = "lblMaxCount";
            this.lblMaxCount.Size = new System.Drawing.Size(168, 12);
            this.lblMaxCount.TabIndex = 7;
            this.lblMaxCount.Text = "#최대 팝업 경고창 개수(0~50)";
            // 
            // lblWndSize
            // 
            this.lblWndSize.AutoSize = true;
            this.lblWndSize.Location = new System.Drawing.Point(15, 42);
            this.lblWndSize.Name = "lblWndSize";
            this.lblWndSize.Size = new System.Drawing.Size(134, 12);
            this.lblWndSize.TabIndex = 7;
            this.lblWndSize.Text = "#팝업 경고창 크기(0~2)";
            // 
            // lblCloseTime
            // 
            this.lblCloseTime.AutoSize = true;
            this.lblCloseTime.Location = new System.Drawing.Point(15, 69);
            this.lblCloseTime.Name = "lblCloseTime";
            this.lblCloseTime.Size = new System.Drawing.Size(146, 12);
            this.lblCloseTime.TabIndex = 7;
            this.lblCloseTime.Text = "#경고창 유지 시간(0~600)";
            // 
            // lblSec
            // 
            this.lblSec.AutoSize = true;
            this.lblSec.Location = new System.Drawing.Point(345, 69);
            this.lblSec.Name = "lblSec";
            this.lblSec.Size = new System.Drawing.Size(26, 12);
            this.lblSec.TabIndex = 7;
            this.lblSec.Text = "sec";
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
            this.taskPane1.Location = new System.Drawing.Point(10, 214);
            this.taskPane1.Name = "taskPane1";
            this.taskPane1.Size = new System.Drawing.Size(689, 282);
            this.taskPane1.TabIndex = 16;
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
            this.expando_basic.ExpandedHeight = 130;
            this.expando_basic.Font = new System.Drawing.Font("Tahoma", 8.25F);
            this.expando_basic.Items.AddRange(new System.Windows.Forms.Control[] {
            this.chkMatchingFail,
            this.chkNotClose,
            this.chkDisconnect,
            this.chkLockError,
            this.chkCoverOpen,
            this.chkDoorPick,
            this.chkBlacklist,
            this.chkDuressFinger});
            this.expando_basic.Location = new System.Drawing.Point(12, 12);
            this.expando_basic.Name = "expando_basic";
            this.expando_basic.Size = new System.Drawing.Size(648, 130);
            this.expando_basic.SpecialGroup = true;
            this.expando_basic.TabIndex = 0;
            this.expando_basic.Text = "#기본 알람 선택";
            // 
            // chkMatchingFail
            // 
            this.chkMatchingFail.AutoSize = true;
            this.chkMatchingFail.BackColor = System.Drawing.Color.Transparent;
            this.chkMatchingFail.Checked = false;
            this.chkMatchingFail.CheckedImg = null;
            this.chkMatchingFail.CheckText = "#인증 실패";
            this.chkMatchingFail.Location = new System.Drawing.Point(15, 35);
            this.chkMatchingFail.Name = "chkMatchingFail";
            this.chkMatchingFail.NotCheckedImg = null;
            this.chkMatchingFail.Size = new System.Drawing.Size(88, 19);
            this.chkMatchingFail.TabIndex = 0;
            this.chkMatchingFail.CheckedChanged += new System.EventHandler(this.chkMatchingFail_CheckedChanged);
            this.chkMatchingFail.MouseEnter += new System.EventHandler(this.chkMatchingFail_MouseEnter);
            // 
            // chkNotClose
            // 
            this.chkNotClose.AutoSize = true;
            this.chkNotClose.BackColor = System.Drawing.Color.Transparent;
            this.chkNotClose.Checked = false;
            this.chkNotClose.CheckedImg = null;
            this.chkNotClose.CheckText = "#문열림 방치";
            this.chkNotClose.Location = new System.Drawing.Point(205, 35);
            this.chkNotClose.Name = "chkNotClose";
            this.chkNotClose.NotCheckedImg = null;
            this.chkNotClose.Size = new System.Drawing.Size(100, 19);
            this.chkNotClose.TabIndex = 0;
            this.chkNotClose.CheckedChanged += new System.EventHandler(this.chkNotClose_CheckedChanged);
            this.chkNotClose.MouseEnter += new System.EventHandler(this.chkNotClose_MouseEnter);
            // 
            // chkDisconnect
            // 
            this.chkDisconnect.AutoSize = true;
            this.chkDisconnect.BackColor = System.Drawing.Color.Transparent;
            this.chkDisconnect.Checked = false;
            this.chkDisconnect.CheckedImg = null;
            this.chkDisconnect.CheckText = "#단말기 단절";
            this.chkDisconnect.Location = new System.Drawing.Point(15, 57);
            this.chkDisconnect.Name = "chkDisconnect";
            this.chkDisconnect.NotCheckedImg = null;
            this.chkDisconnect.Size = new System.Drawing.Size(100, 19);
            this.chkDisconnect.TabIndex = 0;
            this.chkDisconnect.CheckedChanged += new System.EventHandler(this.chkDisconnect_CheckedChanged);
            this.chkDisconnect.MouseEnter += new System.EventHandler(this.chkDisconnect_MouseEnter);
            // 
            // chkLockError
            // 
            this.chkLockError.AutoSize = true;
            this.chkLockError.BackColor = System.Drawing.Color.Transparent;
            this.chkLockError.Checked = false;
            this.chkLockError.CheckedImg = null;
            this.chkLockError.CheckText = "#도어락 고장";
            this.chkLockError.Location = new System.Drawing.Point(205, 57);
            this.chkLockError.Name = "chkLockError";
            this.chkLockError.NotCheckedImg = null;
            this.chkLockError.Size = new System.Drawing.Size(100, 19);
            this.chkLockError.TabIndex = 0;
            this.chkLockError.CheckedChanged += new System.EventHandler(this.chkLockError_CheckedChanged);
            this.chkLockError.MouseEnter += new System.EventHandler(this.chkLockError_MouseEnter);
            // 
            // chkCoverOpen
            // 
            this.chkCoverOpen.AutoSize = true;
            this.chkCoverOpen.BackColor = System.Drawing.Color.Transparent;
            this.chkCoverOpen.Checked = false;
            this.chkCoverOpen.CheckedImg = null;
            this.chkCoverOpen.CheckText = "#단말기 분리";
            this.chkCoverOpen.Location = new System.Drawing.Point(15, 79);
            this.chkCoverOpen.Name = "chkCoverOpen";
            this.chkCoverOpen.NotCheckedImg = null;
            this.chkCoverOpen.Size = new System.Drawing.Size(100, 19);
            this.chkCoverOpen.TabIndex = 0;
            this.chkCoverOpen.CheckedChanged += new System.EventHandler(this.chkCoverOpen_CheckedChanged);
            this.chkCoverOpen.MouseEnter += new System.EventHandler(this.chkCoverOpen_MouseEnter);
            // 
            // chkDoorPick
            // 
            this.chkDoorPick.AutoSize = true;
            this.chkDoorPick.BackColor = System.Drawing.Color.Transparent;
            this.chkDoorPick.Checked = false;
            this.chkDoorPick.CheckedImg = null;
            this.chkDoorPick.CheckText = "#강제 침입";
            this.chkDoorPick.Location = new System.Drawing.Point(15, 101);
            this.chkDoorPick.Name = "chkDoorPick";
            this.chkDoorPick.NotCheckedImg = null;
            this.chkDoorPick.Size = new System.Drawing.Size(88, 19);
            this.chkDoorPick.TabIndex = 0;
            this.chkDoorPick.CheckedChanged += new System.EventHandler(this.chkDoorPick_CheckedChanged);
            this.chkDoorPick.MouseEnter += new System.EventHandler(this.chkDoorPick_MouseEnter);
            // 
            // chkBlacklist
            // 
            this.chkBlacklist.AutoSize = true;
            this.chkBlacklist.BackColor = System.Drawing.Color.Transparent;
            this.chkBlacklist.Checked = false;
            this.chkBlacklist.CheckedImg = null;
            this.chkBlacklist.CheckText = "#블랙리스트 인증시도";
            this.chkBlacklist.Location = new System.Drawing.Point(205, 79);
            this.chkBlacklist.Name = "chkBlacklist";
            this.chkBlacklist.NotCheckedImg = null;
            this.chkBlacklist.Size = new System.Drawing.Size(149, 19);
            this.chkBlacklist.TabIndex = 0;
            this.chkBlacklist.CheckedChanged += new System.EventHandler(this.chkBlacklist_CheckedChanged);
            this.chkBlacklist.MouseEnter += new System.EventHandler(this.chkBlacklist_MouseEnter);
            // 
            // chkDuressFinger
            // 
            this.chkDuressFinger.AutoSize = true;
            this.chkDuressFinger.BackColor = System.Drawing.Color.Transparent;
            this.chkDuressFinger.Checked = false;
            this.chkDuressFinger.CheckedImg = null;
            this.chkDuressFinger.CheckText = "#협박지문";
            this.chkDuressFinger.Location = new System.Drawing.Point(205, 99);
            this.chkDuressFinger.Name = "chkDuressFinger";
            this.chkDuressFinger.NotCheckedImg = null;
            this.chkDuressFinger.Size = new System.Drawing.Size(85, 19);
            this.chkDuressFinger.TabIndex = 0;
            this.chkDuressFinger.CheckedChanged += new System.EventHandler(this.chkDuressFinger_CheckedChanged);
            this.chkDuressFinger.MouseEnter += new System.EventHandler(this.chkDuressFinger_MouseEnter);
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
            this.expando_acu.ExpandedHeight = 210;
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
            this.expando_acu.Location = new System.Drawing.Point(12, 154);
            this.expando_acu.Name = "expando_acu";
            this.expando_acu.Size = new System.Drawing.Size(648, 210);
            this.expando_acu.SpecialGroup = true;
            this.expando_acu.TabIndex = 1;
            this.expando_acu.Text = "#ACU 알람 선택";
            // 
            // chkMedical
            // 
            this.chkMedical.AutoSize = true;
            this.chkMedical.BackColor = System.Drawing.Color.Transparent;
            this.chkMedical.Checked = false;
            this.chkMedical.CheckedImg = null;
            this.chkMedical.CheckText = "Medical";
            this.chkMedical.Location = new System.Drawing.Point(14, 30);
            this.chkMedical.Name = "chkMedical";
            this.chkMedical.NotCheckedImg = null;
            this.chkMedical.Size = new System.Drawing.Size(88, 18);
            this.chkMedical.TabIndex = 1;
            this.chkMedical.CheckedChanged += new System.EventHandler(this.chkMedical_CheckedChanged);
            // 
            // chkFireAlarms
            // 
            this.chkFireAlarms.AutoSize = true;
            this.chkFireAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkFireAlarms.Checked = false;
            this.chkFireAlarms.CheckedImg = null;
            this.chkFireAlarms.CheckText = "FIRE ALARMS";
            this.chkFireAlarms.Location = new System.Drawing.Point(14, 48);
            this.chkFireAlarms.Name = "chkFireAlarms";
            this.chkFireAlarms.NotCheckedImg = null;
            this.chkFireAlarms.Size = new System.Drawing.Size(95, 18);
            this.chkFireAlarms.TabIndex = 2;
            this.chkFireAlarms.CheckedChanged += new System.EventHandler(this.chkFireAlarms_CheckedChanged);
            // 
            // chkPanicAlarms
            // 
            this.chkPanicAlarms.AutoSize = true;
            this.chkPanicAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkPanicAlarms.Checked = false;
            this.chkPanicAlarms.CheckedImg = null;
            this.chkPanicAlarms.CheckText = "PANIC ALARMS";
            this.chkPanicAlarms.Location = new System.Drawing.Point(14, 66);
            this.chkPanicAlarms.Name = "chkPanicAlarms";
            this.chkPanicAlarms.NotCheckedImg = null;
            this.chkPanicAlarms.Size = new System.Drawing.Size(103, 18);
            this.chkPanicAlarms.TabIndex = 3;
            this.chkPanicAlarms.CheckedChanged += new System.EventHandler(this.chkPanicAlarms_CheckedChanged);
            // 
            // chkBurglarAlarms
            // 
            this.chkBurglarAlarms.AutoSize = true;
            this.chkBurglarAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkBurglarAlarms.Checked = false;
            this.chkBurglarAlarms.CheckedImg = null;
            this.chkBurglarAlarms.CheckText = "BURGLAR ALARMS";
            this.chkBurglarAlarms.Location = new System.Drawing.Point(14, 84);
            this.chkBurglarAlarms.Name = "chkBurglarAlarms";
            this.chkBurglarAlarms.NotCheckedImg = null;
            this.chkBurglarAlarms.Size = new System.Drawing.Size(118, 18);
            this.chkBurglarAlarms.TabIndex = 4;
            this.chkBurglarAlarms.CheckedChanged += new System.EventHandler(this.chkBurglarAlarms_CheckedChanged);
            // 
            // chkGeneralAlarms
            // 
            this.chkGeneralAlarms.AutoSize = true;
            this.chkGeneralAlarms.BackColor = System.Drawing.Color.Transparent;
            this.chkGeneralAlarms.Checked = false;
            this.chkGeneralAlarms.CheckedImg = null;
            this.chkGeneralAlarms.CheckText = "GENERAL ALARMS";
            this.chkGeneralAlarms.Location = new System.Drawing.Point(14, 102);
            this.chkGeneralAlarms.Name = "chkGeneralAlarms";
            this.chkGeneralAlarms.NotCheckedImg = null;
            this.chkGeneralAlarms.Size = new System.Drawing.Size(118, 18);
            this.chkGeneralAlarms.TabIndex = 5;
            this.chkGeneralAlarms.CheckedChanged += new System.EventHandler(this.chkGeneralAlarms_CheckedChanged);
            // 
            // chkHourNonBurglary
            // 
            this.chkHourNonBurglary.AutoSize = true;
            this.chkHourNonBurglary.BackColor = System.Drawing.Color.Transparent;
            this.chkHourNonBurglary.Checked = false;
            this.chkHourNonBurglary.CheckedImg = null;
            this.chkHourNonBurglary.CheckText = "24 HOUR NON-BURGLARY";
            this.chkHourNonBurglary.Location = new System.Drawing.Point(14, 120);
            this.chkHourNonBurglary.Name = "chkHourNonBurglary";
            this.chkHourNonBurglary.NotCheckedImg = null;
            this.chkHourNonBurglary.Size = new System.Drawing.Size(154, 18);
            this.chkHourNonBurglary.TabIndex = 6;
            this.chkHourNonBurglary.CheckedChanged += new System.EventHandler(this.chkHourNonBurglary_CheckedChanged);
            // 
            // chkSystemPeripheralTroubles
            // 
            this.chkSystemPeripheralTroubles.AutoSize = true;
            this.chkSystemPeripheralTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemPeripheralTroubles.Checked = false;
            this.chkSystemPeripheralTroubles.CheckedImg = null;
            this.chkSystemPeripheralTroubles.CheckText = "SYSTEM PERIPHERAL TROUBLES";
            this.chkSystemPeripheralTroubles.Location = new System.Drawing.Point(14, 192);
            this.chkSystemPeripheralTroubles.Name = "chkSystemPeripheralTroubles";
            this.chkSystemPeripheralTroubles.NotCheckedImg = null;
            this.chkSystemPeripheralTroubles.Size = new System.Drawing.Size(185, 18);
            this.chkSystemPeripheralTroubles.TabIndex = 10;
            this.chkSystemPeripheralTroubles.CheckedChanged += new System.EventHandler(this.chkSystemPeripheralTroubles_CheckedChanged);
            // 
            // chkSounderTroubles
            // 
            this.chkSounderTroubles.AutoSize = true;
            this.chkSounderTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSounderTroubles.Checked = false;
            this.chkSounderTroubles.CheckedImg = null;
            this.chkSounderTroubles.CheckText = "SOUNDER/RELAY TROUBLES";
            this.chkSounderTroubles.Location = new System.Drawing.Point(14, 174);
            this.chkSounderTroubles.Name = "chkSounderTroubles";
            this.chkSounderTroubles.NotCheckedImg = null;
            this.chkSounderTroubles.Size = new System.Drawing.Size(166, 18);
            this.chkSounderTroubles.TabIndex = 9;
            this.chkSounderTroubles.CheckedChanged += new System.EventHandler(this.chkSounderTroubles_CheckedChanged);
            // 
            // chkSystemTroubles
            // 
            this.chkSystemTroubles.AutoSize = true;
            this.chkSystemTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemTroubles.Checked = false;
            this.chkSystemTroubles.CheckedImg = null;
            this.chkSystemTroubles.CheckText = "SYSTEM TROUBLES";
            this.chkSystemTroubles.Location = new System.Drawing.Point(14, 156);
            this.chkSystemTroubles.Name = "chkSystemTroubles";
            this.chkSystemTroubles.NotCheckedImg = null;
            this.chkSystemTroubles.Size = new System.Drawing.Size(121, 18);
            this.chkSystemTroubles.TabIndex = 8;
            this.chkSystemTroubles.CheckedChanged += new System.EventHandler(this.chkSystemTroubles_CheckedChanged);
            // 
            // chkFireSupervisory
            // 
            this.chkFireSupervisory.AutoSize = true;
            this.chkFireSupervisory.BackColor = System.Drawing.Color.Transparent;
            this.chkFireSupervisory.Checked = false;
            this.chkFireSupervisory.CheckedImg = null;
            this.chkFireSupervisory.CheckText = "FIRE SUPERVISORY";
            this.chkFireSupervisory.Location = new System.Drawing.Point(14, 138);
            this.chkFireSupervisory.Name = "chkFireSupervisory";
            this.chkFireSupervisory.NotCheckedImg = null;
            this.chkFireSupervisory.Size = new System.Drawing.Size(124, 18);
            this.chkFireSupervisory.TabIndex = 7;
            this.chkFireSupervisory.CheckedChanged += new System.EventHandler(this.chkFireSupervisory_CheckedChanged);
            // 
            // chkCommDisables
            // 
            this.chkCommDisables.AutoSize = true;
            this.chkCommDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkCommDisables.Checked = false;
            this.chkCommDisables.CheckedImg = null;
            this.chkCommDisables.CheckText = "COMMUNICATION DISABLES";
            this.chkCommDisables.Location = new System.Drawing.Point(231, 192);
            this.chkCommDisables.Name = "chkCommDisables";
            this.chkCommDisables.NotCheckedImg = null;
            this.chkCommDisables.Size = new System.Drawing.Size(185, 18);
            this.chkCommDisables.TabIndex = 20;
            this.chkCommDisables.CheckedChanged += new System.EventHandler(this.chkCommDisables_CheckedChanged);
            // 
            // chkSystemPeripheralDisables
            // 
            this.chkSystemPeripheralDisables.AutoSize = true;
            this.chkSystemPeripheralDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemPeripheralDisables.Checked = false;
            this.chkSystemPeripheralDisables.CheckedImg = null;
            this.chkSystemPeripheralDisables.CheckText = "SYSTEM PERIPHERAL DISABLES";
            this.chkSystemPeripheralDisables.Location = new System.Drawing.Point(231, 174);
            this.chkSystemPeripheralDisables.Name = "chkSystemPeripheralDisables";
            this.chkSystemPeripheralDisables.NotCheckedImg = null;
            this.chkSystemPeripheralDisables.Size = new System.Drawing.Size(181, 18);
            this.chkSystemPeripheralDisables.TabIndex = 19;
            this.chkSystemPeripheralDisables.CheckedChanged += new System.EventHandler(this.chkSystemPeripheralDisables_CheckedChanged);
            // 
            // chkSounderDisables
            // 
            this.chkSounderDisables.AutoSize = true;
            this.chkSounderDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSounderDisables.Checked = false;
            this.chkSounderDisables.CheckedImg = null;
            this.chkSounderDisables.CheckText = "SOUNDER/RELAY DISABLES";
            this.chkSounderDisables.Location = new System.Drawing.Point(231, 156);
            this.chkSounderDisables.Name = "chkSounderDisables";
            this.chkSounderDisables.NotCheckedImg = null;
            this.chkSounderDisables.Size = new System.Drawing.Size(162, 18);
            this.chkSounderDisables.TabIndex = 18;
            this.chkSounderDisables.CheckedChanged += new System.EventHandler(this.chkSounderDisables_CheckedChanged);
            // 
            // chkSystemDisables
            // 
            this.chkSystemDisables.AutoSize = true;
            this.chkSystemDisables.BackColor = System.Drawing.Color.Transparent;
            this.chkSystemDisables.Checked = false;
            this.chkSystemDisables.CheckedImg = null;
            this.chkSystemDisables.CheckText = "SYSTEM DISABLES";
            this.chkSystemDisables.Location = new System.Drawing.Point(231, 138);
            this.chkSystemDisables.Name = "chkSystemDisables";
            this.chkSystemDisables.NotCheckedImg = null;
            this.chkSystemDisables.Size = new System.Drawing.Size(124, 18);
            this.chkSystemDisables.TabIndex = 17;
            this.chkSystemDisables.CheckedChanged += new System.EventHandler(this.chkSystemDisables_CheckedChanged);
            // 
            // chkAccessControl
            // 
            this.chkAccessControl.AutoSize = true;
            this.chkAccessControl.BackColor = System.Drawing.Color.Transparent;
            this.chkAccessControl.Checked = false;
            this.chkAccessControl.CheckedImg = null;
            this.chkAccessControl.CheckText = "ACCESS CONTROL";
            this.chkAccessControl.Location = new System.Drawing.Point(231, 120);
            this.chkAccessControl.Name = "chkAccessControl";
            this.chkAccessControl.NotCheckedImg = null;
            this.chkAccessControl.Size = new System.Drawing.Size(154, 18);
            this.chkAccessControl.TabIndex = 16;
            this.chkAccessControl.CheckedChanged += new System.EventHandler(this.chkAccessControl_CheckedChanged);
            // 
            // chkRemoteAccess
            // 
            this.chkRemoteAccess.AutoSize = true;
            this.chkRemoteAccess.BackColor = System.Drawing.Color.Transparent;
            this.chkRemoteAccess.Checked = false;
            this.chkRemoteAccess.CheckedImg = null;
            this.chkRemoteAccess.CheckText = "REMOTE ACCESS";
            this.chkRemoteAccess.Location = new System.Drawing.Point(231, 102);
            this.chkRemoteAccess.Name = "chkRemoteAccess";
            this.chkRemoteAccess.NotCheckedImg = null;
            this.chkRemoteAccess.Size = new System.Drawing.Size(118, 18);
            this.chkRemoteAccess.TabIndex = 15;
            this.chkRemoteAccess.CheckedChanged += new System.EventHandler(this.chkRemoteAccess_CheckedChanged);
            // 
            // chkOpenClose
            // 
            this.chkOpenClose.AutoSize = true;
            this.chkOpenClose.BackColor = System.Drawing.Color.Transparent;
            this.chkOpenClose.Checked = false;
            this.chkOpenClose.CheckedImg = null;
            this.chkOpenClose.CheckText = "OPEN/CLOSE";
            this.chkOpenClose.Location = new System.Drawing.Point(231, 84);
            this.chkOpenClose.Name = "chkOpenClose";
            this.chkOpenClose.NotCheckedImg = null;
            this.chkOpenClose.Size = new System.Drawing.Size(118, 18);
            this.chkOpenClose.TabIndex = 14;
            this.chkOpenClose.CheckedChanged += new System.EventHandler(this.chkOpenClose_CheckedChanged);
            // 
            // chkSensor
            // 
            this.chkSensor.AutoSize = true;
            this.chkSensor.BackColor = System.Drawing.Color.Transparent;
            this.chkSensor.Checked = false;
            this.chkSensor.CheckedImg = null;
            this.chkSensor.CheckText = "SENSOR";
            this.chkSensor.Location = new System.Drawing.Point(231, 66);
            this.chkSensor.Name = "chkSensor";
            this.chkSensor.NotCheckedImg = null;
            this.chkSensor.Size = new System.Drawing.Size(103, 18);
            this.chkSensor.TabIndex = 13;
            this.chkSensor.CheckedChanged += new System.EventHandler(this.chkSensor_CheckedChanged);
            // 
            // chkProtectionLoop
            // 
            this.chkProtectionLoop.AutoSize = true;
            this.chkProtectionLoop.BackColor = System.Drawing.Color.Transparent;
            this.chkProtectionLoop.Checked = false;
            this.chkProtectionLoop.CheckedImg = null;
            this.chkProtectionLoop.CheckText = "PROTECTION LOOP";
            this.chkProtectionLoop.Location = new System.Drawing.Point(231, 48);
            this.chkProtectionLoop.Name = "chkProtectionLoop";
            this.chkProtectionLoop.NotCheckedImg = null;
            this.chkProtectionLoop.Size = new System.Drawing.Size(124, 18);
            this.chkProtectionLoop.TabIndex = 12;
            this.chkProtectionLoop.CheckedChanged += new System.EventHandler(this.chkProtectionLoop_CheckedChanged);
            // 
            // chkCommTroubles
            // 
            this.chkCommTroubles.AutoSize = true;
            this.chkCommTroubles.BackColor = System.Drawing.Color.Transparent;
            this.chkCommTroubles.Checked = false;
            this.chkCommTroubles.CheckedImg = null;
            this.chkCommTroubles.CheckText = "COMMUNICATION TROUBLES";
            this.chkCommTroubles.Location = new System.Drawing.Point(231, 30);
            this.chkCommTroubles.Name = "chkCommTroubles";
            this.chkCommTroubles.NotCheckedImg = null;
            this.chkCommTroubles.Size = new System.Drawing.Size(171, 18);
            this.chkCommTroubles.TabIndex = 11;
            this.chkCommTroubles.CheckedChanged += new System.EventHandler(this.chkCommTroubles_CheckedChanged);
            // 
            // chkMiscellaneous
            // 
            this.chkMiscellaneous.AutoSize = true;
            this.chkMiscellaneous.BackColor = System.Drawing.Color.Transparent;
            this.chkMiscellaneous.Checked = false;
            this.chkMiscellaneous.CheckedImg = null;
            this.chkMiscellaneous.CheckText = "Miscellaneous";
            this.chkMiscellaneous.Location = new System.Drawing.Point(440, 138);
            this.chkMiscellaneous.Name = "chkMiscellaneous";
            this.chkMiscellaneous.NotCheckedImg = null;
            this.chkMiscellaneous.Size = new System.Drawing.Size(124, 18);
            this.chkMiscellaneous.TabIndex = 27;
            this.chkMiscellaneous.CheckedChanged += new System.EventHandler(this.chkMiscellaneous_CheckedChanged);
            // 
            // chkSpecialCodes
            // 
            this.chkSpecialCodes.AutoSize = true;
            this.chkSpecialCodes.BackColor = System.Drawing.Color.Transparent;
            this.chkSpecialCodes.Checked = false;
            this.chkSpecialCodes.CheckedImg = null;
            this.chkSpecialCodes.CheckText = "SPECIAL CODES";
            this.chkSpecialCodes.Location = new System.Drawing.Point(440, 120);
            this.chkSpecialCodes.Name = "chkSpecialCodes";
            this.chkSpecialCodes.NotCheckedImg = null;
            this.chkSpecialCodes.Size = new System.Drawing.Size(154, 18);
            this.chkSpecialCodes.TabIndex = 26;
            this.chkSpecialCodes.CheckedChanged += new System.EventHandler(this.chkSpecialCodes_CheckedChanged);
            // 
            // chkPersonnelMonitoring
            // 
            this.chkPersonnelMonitoring.AutoSize = true;
            this.chkPersonnelMonitoring.BackColor = System.Drawing.Color.Transparent;
            this.chkPersonnelMonitoring.Checked = false;
            this.chkPersonnelMonitoring.CheckedImg = null;
            this.chkPersonnelMonitoring.CheckText = "PERSONNEL MONITORING";
            this.chkPersonnelMonitoring.Location = new System.Drawing.Point(440, 102);
            this.chkPersonnelMonitoring.Name = "chkPersonnelMonitoring";
            this.chkPersonnelMonitoring.NotCheckedImg = null;
            this.chkPersonnelMonitoring.Size = new System.Drawing.Size(156, 18);
            this.chkPersonnelMonitoring.TabIndex = 25;
            this.chkPersonnelMonitoring.CheckedChanged += new System.EventHandler(this.chkPersonnelMonitoring_CheckedChanged);
            // 
            // chkScheduling
            // 
            this.chkScheduling.AutoSize = true;
            this.chkScheduling.BackColor = System.Drawing.Color.Transparent;
            this.chkScheduling.Checked = false;
            this.chkScheduling.CheckedImg = null;
            this.chkScheduling.CheckText = "SCHEDULING";
            this.chkScheduling.Location = new System.Drawing.Point(440, 84);
            this.chkScheduling.Name = "chkScheduling";
            this.chkScheduling.NotCheckedImg = null;
            this.chkScheduling.Size = new System.Drawing.Size(118, 18);
            this.chkScheduling.TabIndex = 24;
            this.chkScheduling.CheckedChanged += new System.EventHandler(this.chkScheduling_CheckedChanged);
            // 
            // chkEventLog
            // 
            this.chkEventLog.AutoSize = true;
            this.chkEventLog.BackColor = System.Drawing.Color.Transparent;
            this.chkEventLog.Checked = false;
            this.chkEventLog.CheckedImg = null;
            this.chkEventLog.CheckText = "EVENT LOG";
            this.chkEventLog.Location = new System.Drawing.Point(440, 66);
            this.chkEventLog.Name = "chkEventLog";
            this.chkEventLog.NotCheckedImg = null;
            this.chkEventLog.Size = new System.Drawing.Size(103, 18);
            this.chkEventLog.TabIndex = 23;
            this.chkEventLog.CheckedChanged += new System.EventHandler(this.chkEventLog_CheckedChanged);
            // 
            // chkTestMisc
            // 
            this.chkTestMisc.AutoSize = true;
            this.chkTestMisc.BackColor = System.Drawing.Color.Transparent;
            this.chkTestMisc.Checked = false;
            this.chkTestMisc.CheckedImg = null;
            this.chkTestMisc.CheckText = "TEST / MISC";
            this.chkTestMisc.Location = new System.Drawing.Point(440, 48);
            this.chkTestMisc.Name = "chkTestMisc";
            this.chkTestMisc.NotCheckedImg = null;
            this.chkTestMisc.Size = new System.Drawing.Size(124, 18);
            this.chkTestMisc.TabIndex = 22;
            this.chkTestMisc.CheckedChanged += new System.EventHandler(this.chkTestMisc_CheckedChanged);
            // 
            // chkBypasses
            // 
            this.chkBypasses.AutoSize = true;
            this.chkBypasses.BackColor = System.Drawing.Color.Transparent;
            this.chkBypasses.Checked = false;
            this.chkBypasses.CheckedImg = null;
            this.chkBypasses.CheckText = "BYPASSES";
            this.chkBypasses.Location = new System.Drawing.Point(440, 30);
            this.chkBypasses.Name = "chkBypasses";
            this.chkBypasses.NotCheckedImg = null;
            this.chkBypasses.Size = new System.Drawing.Size(171, 18);
            this.chkBypasses.TabIndex = 21;
            this.chkBypasses.CheckedChanged += new System.EventHandler(this.chkBypasses_CheckedChanged);
            // 
            // chkExpand
            // 
            this.chkExpand.AutoSize = true;
            this.chkExpand.BackColor = System.Drawing.Color.Transparent;
            this.chkExpand.Checked = false;
            this.chkExpand.CheckedImg = null;
            this.chkExpand.CheckText = "Expand";
            this.chkExpand.Location = new System.Drawing.Point(440, 156);
            this.chkExpand.Name = "chkExpand";
            this.chkExpand.NotCheckedImg = null;
            this.chkExpand.Size = new System.Drawing.Size(124, 18);
            this.chkExpand.TabIndex = 28;
            this.chkExpand.CheckedChanged += new System.EventHandler(this.chkExpand_CheckedChanged);
            // 
            // grbSound
            // 
            this.grbSound.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbSound.BackgroundColor = System.Drawing.Color.White;
            this.grbSound.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbSound.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbSound.BorderColor = System.Drawing.Color.Silver;
            this.grbSound.BorderThickness = 1F;
            this.grbSound.Controls.Add(this.rdbSound);
            this.grbSound.Controls.Add(this.rdbBuzz);
            this.grbSound.Controls.Add(this.rdbNoUse);
            this.grbSound.Controls.Add(this.btnFind);
            this.grbSound.Controls.Add(this.txtFileName);
            this.grbSound.Controls.Add(this.lblFileName);
            this.grbSound.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbSound.GroupImage = null;
            this.grbSound.GroupTitle = "# 경고음 설정";
            this.grbSound.Location = new System.Drawing.Point(10, 97);
            this.grbSound.Name = "grbSound";
            this.grbSound.Padding = new System.Windows.Forms.Padding(20);
            this.grbSound.PaintGroupBox = false;
            this.grbSound.RoundCorners = 5;
            this.grbSound.ShadowColor = System.Drawing.Color.Silver;
            this.grbSound.ShadowControl = true;
            this.grbSound.ShadowThickness = 3;
            this.grbSound.Size = new System.Drawing.Size(689, 103);
            this.grbSound.TabIndex = 8;
            // 
            // rdbSound
            // 
            this.rdbSound.AutoSize = true;
            this.rdbSound.Location = new System.Drawing.Point(280, 38);
            this.rdbSound.Name = "rdbSound";
            this.rdbSound.Size = new System.Drawing.Size(65, 16);
            this.rdbSound.TabIndex = 4;
            this.rdbSound.TabStop = true;
            this.rdbSound.Text = "#사운드";
            this.rdbSound.UseVisualStyleBackColor = true;
            this.rdbSound.CheckedChanged += new System.EventHandler(this.rdbSound_CheckedChanged);
            this.rdbSound.MouseEnter += new System.EventHandler(this.rdbSound_MouseEnter);
            // 
            // rdbBuzz
            // 
            this.rdbBuzz.AutoSize = true;
            this.rdbBuzz.Location = new System.Drawing.Point(163, 38);
            this.rdbBuzz.Name = "rdbBuzz";
            this.rdbBuzz.Size = new System.Drawing.Size(65, 16);
            this.rdbBuzz.TabIndex = 4;
            this.rdbBuzz.TabStop = true;
            this.rdbBuzz.Text = "#부저음";
            this.rdbBuzz.UseVisualStyleBackColor = true;
            this.rdbBuzz.CheckedChanged += new System.EventHandler(this.rdbBuzz_CheckedChanged);
            this.rdbBuzz.MouseEnter += new System.EventHandler(this.rdbBuzz_MouseEnter);
            // 
            // rdbNoUse
            // 
            this.rdbNoUse.AutoSize = true;
            this.rdbNoUse.Location = new System.Drawing.Point(30, 38);
            this.rdbNoUse.Name = "rdbNoUse";
            this.rdbNoUse.Size = new System.Drawing.Size(81, 16);
            this.rdbNoUse.TabIndex = 4;
            this.rdbNoUse.TabStop = true;
            this.rdbNoUse.Text = "#사용 안함";
            this.rdbNoUse.UseVisualStyleBackColor = true;
            this.rdbNoUse.CheckedChanged += new System.EventHandler(this.rdbNoUse_CheckedChanged);
            this.rdbNoUse.MouseEnter += new System.EventHandler(this.rdbNoUse_MouseEnter);
            // 
            // btnFind
            // 
            this.btnFind.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnFind.BackColor = System.Drawing.Color.Transparent;
            this.btnFind.ColorBase = System.Drawing.Color.LightGray;
            this.btnFind.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnFind.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnFind.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnFind.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnFind.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnFind.FadingSpeed = 35;
            this.btnFind.FlatAppearance.BorderSize = 0;
            this.btnFind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFind.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnFind.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnFind.ImageOffset = 0;
            this.btnFind.IsPressed = false;
            this.btnFind.KeepPress = false;
            this.btnFind.Location = new System.Drawing.Point(457, 62);
            this.btnFind.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnFind.MenuPos = new System.Drawing.Point(0, 0);
            this.btnFind.Name = "btnFind";
            this.btnFind.Radius = 6;
            this.btnFind.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnFind.Size = new System.Drawing.Size(75, 23);
            this.btnFind.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnFind.SplitDistance = 0;
            this.btnFind.TabIndex = 3;
            this.btnFind.Text = "btnFind";
            this.btnFind.Title = "";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(140, 63);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.ReadOnly = true;
            this.txtFileName.Size = new System.Drawing.Size(311, 21);
            this.txtFileName.TabIndex = 2;
            this.txtFileName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFileName.MouseEnter += new System.EventHandler(this.txtFileName_MouseEnter);
            // 
            // lblFileName
            // 
            this.lblFileName.AutoSize = true;
            this.lblFileName.Location = new System.Drawing.Point(24, 67);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(47, 12);
            this.lblFileName.TabIndex = 1;
            this.lblFileName.Text = "#파일명";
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
            this.lblMessage.TabIndex = 6;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // txtCloseTime
            // 
            this.txtCloseTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtCloseTime.ExceptChar = null;
            this.txtCloseTime.Location = new System.Drawing.Point(233, 65);
            this.txtCloseTime.MaxLength = 3;
            this.txtCloseTime.Name = "txtCloseTime";
            this.txtCloseTime.Size = new System.Drawing.Size(100, 21);
            this.txtCloseTime.TabIndex = 0;
            this.txtCloseTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCloseTime.TextChanged += new System.EventHandler(this.txtCloseTime_TextChanged);
            this.txtCloseTime.MouseEnter += new System.EventHandler(this.txtCloseTime_MouseEnter);
            // 
            // txtWndSize
            // 
            this.txtWndSize.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtWndSize.ExceptChar = null;
            this.txtWndSize.Location = new System.Drawing.Point(233, 38);
            this.txtWndSize.MaxLength = 1;
            this.txtWndSize.Name = "txtWndSize";
            this.txtWndSize.Size = new System.Drawing.Size(100, 21);
            this.txtWndSize.TabIndex = 0;
            this.txtWndSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWndSize.TextChanged += new System.EventHandler(this.txtWndSize_TextChanged);
            this.txtWndSize.MouseEnter += new System.EventHandler(this.txtWndSize_MouseEnter);
            // 
            // txtMaxCount
            // 
            this.txtMaxCount.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMaxCount.ExceptChar = null;
            this.txtMaxCount.Location = new System.Drawing.Point(233, 11);
            this.txtMaxCount.MaxLength = 2;
            this.txtMaxCount.Name = "txtMaxCount";
            this.txtMaxCount.Size = new System.Drawing.Size(100, 21);
            this.txtMaxCount.TabIndex = 0;
            this.txtMaxCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxCount.TextChanged += new System.EventHandler(this.txtMaxCount_TextChanged);
            this.txtMaxCount.MouseEnter += new System.EventHandler(this.txtMaxCount_MouseEnter);
            // 
            // ucSetAlarmPopup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.taskPane1);
            this.Controls.Add(this.grbSound);
            this.Controls.Add(this.lblSec);
            this.Controls.Add(this.lblCloseTime);
            this.Controls.Add(this.lblWndSize);
            this.Controls.Add(this.lblMaxCount);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtCloseTime);
            this.Controls.Add(this.txtWndSize);
            this.Controls.Add(this.txtMaxCount);
            this.Name = "ucSetAlarmPopup";
            this.Size = new System.Drawing.Size(720, 552);
            ((System.ComponentModel.ISupportInitialize)(this.taskPane1)).EndInit();
            this.taskPane1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.expando_basic)).EndInit();
            this.expando_basic.ResumeLayout(false);
            this.expando_basic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expando_acu)).EndInit();
            this.expando_acu.ResumeLayout(false);
            this.expando_acu.PerformLayout();
            this.grbSound.ResumeLayout(false);
            this.grbSound.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.TextBoxEx txtMaxCount;
        private unis.controls.TextBoxEx txtWndSize;
        private unis.controls.TextBoxEx txtCloseTime;
        private unis.controls.RibbonLabel lblMessage;
        private System.Windows.Forms.Label lblMaxCount;
        private System.Windows.Forms.Label lblWndSize;
        private System.Windows.Forms.Label lblCloseTime;
        private unis.controls.GradationGroupBox grbSound;
        private System.Windows.Forms.RadioButton rdbSound;
        private System.Windows.Forms.RadioButton rdbBuzz;
        private System.Windows.Forms.RadioButton rdbNoUse;
        private unis.controls.RibbonButton btnFind;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Label lblFileName;
        private unis.controls.CheckBoxEx chkBlacklist;
        private unis.controls.CheckBoxEx chkDoorPick;
        private unis.controls.CheckBoxEx chkCoverOpen;
        private unis.controls.CheckBoxEx chkLockError;
        private unis.controls.CheckBoxEx chkDisconnect;
        private unis.controls.CheckBoxEx chkNotClose;
        private unis.controls.CheckBoxEx chkMatchingFail;
        private System.Windows.Forms.Label lblSec;
        private unis.controls.CheckBoxEx chkDuressFinger;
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

    }
}
