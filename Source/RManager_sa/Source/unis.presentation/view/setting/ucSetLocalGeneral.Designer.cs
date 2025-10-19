namespace unis.presentation.view.setting
{
    partial class ucSetLocalGeneral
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
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.grbMonitor = new unis.controls.GradationGroupBox();
            this.chkTerminalMonitor = new unis.controls.CheckBoxEx();
            this.chkMemSyncMonitor = new unis.controls.CheckBoxEx();
            this.chkClientMonitor = new unis.controls.CheckBoxEx();
            this.grbLimit = new unis.controls.GradationGroupBox();
            this.txtSearchLstMaxCnt = new unis.controls.TextBoxEx();
            this.txtMonitorLstMaxCnt = new unis.controls.TextBoxEx();
            this.lblSearchLstMaxCtn = new System.Windows.Forms.Label();
            this.lblMonitorLstMaxCnt = new System.Windows.Forms.Label();
            this.lblRemoteCtrl = new System.Windows.Forms.Label();
            this.cbbRemoteCtrl = new System.Windows.Forms.ComboBox();
            this.grbGeneral = new unis.controls.GradationGroupBox();
            this.chkMenuCollapsed = new unis.controls.CheckBoxEx();
            this.grbAutoUpInfo = new System.Windows.Forms.GroupBox();
            this.lblExeFile = new System.Windows.Forms.Label();
            this.lblUpdateList = new System.Windows.Forms.Label();
            this.lblIpAddre = new System.Windows.Forms.Label();
            this.txtUpExeFile = new System.Windows.Forms.TextBox();
            this.txtUpList = new System.Windows.Forms.TextBox();
            this.txtUpIpAddress = new System.Windows.Forms.TextBox();
            this.cbbNoAuthLstColor = new unis.controls.ColorComboBox();
            this.cbbFailLstColor = new unis.controls.ColorComboBox();
            this.chkAutoUpdate = new unis.controls.CheckBoxEx();
            this.chkMapDisplayName = new unis.controls.CheckBoxEx();
            this.btnSetFont = new unis.controls.RibbonButton();
            this.lblNoAuthLstColor = new System.Windows.Forms.Label();
            this.txtInitMonitorLstCount = new unis.controls.TextBoxEx();
            this.lblFailLstColor = new System.Windows.Forms.Label();
            this.lblInitMonitorLstCount = new System.Windows.Forms.Label();
            this.txtFont = new System.Windows.Forms.TextBox();
            this.lblFont = new System.Windows.Forms.Label();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cbbEncoding = new System.Windows.Forms.ComboBox();
            this.cbbLanguage = new System.Windows.Forms.ComboBox();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.grbMonitor.SuspendLayout();
            this.grbLimit.SuspendLayout();
            this.grbGeneral.SuspendLayout();
            this.grbAutoUpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbMonitor
            // 
            this.grbMonitor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbMonitor.BackgroundColor = System.Drawing.Color.White;
            this.grbMonitor.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbMonitor.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbMonitor.BorderColor = System.Drawing.Color.Silver;
            this.grbMonitor.BorderThickness = 1F;
            this.grbMonitor.Controls.Add(this.chkTerminalMonitor);
            this.grbMonitor.Controls.Add(this.chkMemSyncMonitor);
            this.grbMonitor.Controls.Add(this.chkClientMonitor);
            this.grbMonitor.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbMonitor.Enabled = false;
            this.grbMonitor.GroupImage = null;
            this.grbMonitor.GroupTitle = "#감시 항목";
            this.grbMonitor.Location = new System.Drawing.Point(10, 406);
            this.grbMonitor.Name = "grbMonitor";
            this.grbMonitor.Padding = new System.Windows.Forms.Padding(20);
            this.grbMonitor.PaintGroupBox = false;
            this.grbMonitor.RoundCorners = 1;
            this.grbMonitor.ShadowColor = System.Drawing.Color.Silver;
            this.grbMonitor.ShadowControl = true;
            this.grbMonitor.ShadowThickness = 3;
            this.grbMonitor.Size = new System.Drawing.Size(681, 90);
            this.grbMonitor.TabIndex = 6;
            this.grbMonitor.MouseEnter += new System.EventHandler(this.ucSetLocalGeneral_MouseEnter);
            // 
            // chkTerminalMonitor
            // 
            this.chkTerminalMonitor.AutoSize = true;
            this.chkTerminalMonitor.BackColor = System.Drawing.Color.Transparent;
            this.chkTerminalMonitor.Checked = false;
            this.chkTerminalMonitor.CheckedImg = null;
            this.chkTerminalMonitor.CheckText = "#단말기 접속 감시 함";
            this.chkTerminalMonitor.Location = new System.Drawing.Point(24, 55);
            this.chkTerminalMonitor.Name = "chkTerminalMonitor";
            this.chkTerminalMonitor.NotCheckedImg = null;
            this.chkTerminalMonitor.Size = new System.Drawing.Size(141, 19);
            this.chkTerminalMonitor.TabIndex = 0;
            this.chkTerminalMonitor.CheckedChanged += new System.EventHandler(this.chkTerminalMonitor_CheckedChanged);
            this.chkTerminalMonitor.MouseEnter += new System.EventHandler(this.chkTerminalMonitor_MouseEnter);
            // 
            // chkMemSyncMonitor
            // 
            this.chkMemSyncMonitor.AutoSize = true;
            this.chkMemSyncMonitor.BackColor = System.Drawing.Color.Transparent;
            this.chkMemSyncMonitor.Checked = false;
            this.chkMemSyncMonitor.CheckedImg = null;
            this.chkMemSyncMonitor.CheckText = "#시스템 동기화 감시 함";
            this.chkMemSyncMonitor.Location = new System.Drawing.Point(305, 33);
            this.chkMemSyncMonitor.Name = "chkMemSyncMonitor";
            this.chkMemSyncMonitor.NotCheckedImg = null;
            this.chkMemSyncMonitor.Size = new System.Drawing.Size(165, 19);
            this.chkMemSyncMonitor.TabIndex = 0;
            this.chkMemSyncMonitor.CheckedChanged += new System.EventHandler(this.chkMemSyncMonitor_CheckedChanged);
            this.chkMemSyncMonitor.MouseEnter += new System.EventHandler(this.chkMemSyncMonitor_MouseEnter);
            // 
            // chkClientMonitor
            // 
            this.chkClientMonitor.AutoSize = true;
            this.chkClientMonitor.BackColor = System.Drawing.Color.Transparent;
            this.chkClientMonitor.Checked = false;
            this.chkClientMonitor.CheckedImg = null;
            this.chkClientMonitor.CheckText = "#원격관리자 접속 감시 함";
            this.chkClientMonitor.Location = new System.Drawing.Point(24, 33);
            this.chkClientMonitor.Name = "chkClientMonitor";
            this.chkClientMonitor.NotCheckedImg = null;
            this.chkClientMonitor.Size = new System.Drawing.Size(165, 19);
            this.chkClientMonitor.TabIndex = 0;
            this.chkClientMonitor.CheckedChanged += new System.EventHandler(this.chkClientMonitor_CheckedChanged);
            this.chkClientMonitor.MouseEnter += new System.EventHandler(this.chkClientMonitor_MouseEnter);
            // 
            // grbLimit
            // 
            this.grbLimit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbLimit.BackgroundColor = System.Drawing.Color.White;
            this.grbLimit.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbLimit.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbLimit.BorderColor = System.Drawing.Color.Silver;
            this.grbLimit.BorderThickness = 1F;
            this.grbLimit.Controls.Add(this.txtSearchLstMaxCnt);
            this.grbLimit.Controls.Add(this.txtMonitorLstMaxCnt);
            this.grbLimit.Controls.Add(this.lblSearchLstMaxCtn);
            this.grbLimit.Controls.Add(this.lblMonitorLstMaxCnt);
            this.grbLimit.Controls.Add(this.lblRemoteCtrl);
            this.grbLimit.Controls.Add(this.cbbRemoteCtrl);
            this.grbLimit.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbLimit.Enabled = false;
            this.grbLimit.GroupImage = null;
            this.grbLimit.GroupTitle = "#제한";
            this.grbLimit.Location = new System.Drawing.Point(10, 274);
            this.grbLimit.Name = "grbLimit";
            this.grbLimit.Padding = new System.Windows.Forms.Padding(20);
            this.grbLimit.PaintGroupBox = false;
            this.grbLimit.RoundCorners = 1;
            this.grbLimit.ShadowColor = System.Drawing.Color.Silver;
            this.grbLimit.ShadowControl = true;
            this.grbLimit.ShadowThickness = 3;
            this.grbLimit.Size = new System.Drawing.Size(681, 126);
            this.grbLimit.TabIndex = 6;
            this.grbLimit.MouseEnter += new System.EventHandler(this.ucSetLocalGeneral_MouseEnter);
            // 
            // txtSearchLstMaxCnt
            // 
            this.txtSearchLstMaxCnt.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtSearchLstMaxCnt.ExceptChar = null;
            this.txtSearchLstMaxCnt.Location = new System.Drawing.Point(390, 87);
            this.txtSearchLstMaxCnt.MaxLength = 7;
            this.txtSearchLstMaxCnt.Name = "txtSearchLstMaxCnt";
            this.txtSearchLstMaxCnt.Size = new System.Drawing.Size(176, 21);
            this.txtSearchLstMaxCnt.TabIndex = 2;
            this.txtSearchLstMaxCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtSearchLstMaxCnt.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtSearchLstMaxCnt.WaterMarkContensText = "";
            this.txtSearchLstMaxCnt.TextChanged += new System.EventHandler(this.txtSearchLstMaxCnt_TextChanged);
            this.txtSearchLstMaxCnt.MouseEnter += new System.EventHandler(this.txtSearchLstMaxCnt_MouseEnter);
            // 
            // txtMonitorLstMaxCnt
            // 
            this.txtMonitorLstMaxCnt.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMonitorLstMaxCnt.ExceptChar = null;
            this.txtMonitorLstMaxCnt.Location = new System.Drawing.Point(390, 60);
            this.txtMonitorLstMaxCnt.MaxLength = 4;
            this.txtMonitorLstMaxCnt.Name = "txtMonitorLstMaxCnt";
            this.txtMonitorLstMaxCnt.Size = new System.Drawing.Size(176, 21);
            this.txtMonitorLstMaxCnt.TabIndex = 2;
            this.txtMonitorLstMaxCnt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonitorLstMaxCnt.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMonitorLstMaxCnt.WaterMarkContensText = "";
            this.txtMonitorLstMaxCnt.TextChanged += new System.EventHandler(this.txtMonitorLstMaxCnt_TextChanged);
            this.txtMonitorLstMaxCnt.MouseEnter += new System.EventHandler(this.txtMonitorLstMaxCnt_MouseEnter);
            // 
            // lblSearchLstMaxCtn
            // 
            this.lblSearchLstMaxCtn.AutoSize = true;
            this.lblSearchLstMaxCtn.Location = new System.Drawing.Point(24, 91);
            this.lblSearchLstMaxCtn.Name = "lblSearchLstMaxCtn";
            this.lblSearchLstMaxCtn.Size = new System.Drawing.Size(131, 12);
            this.lblSearchLstMaxCtn.TabIndex = 1;
            this.lblSearchLstMaxCtn.Text = "#조회 리스트 최대 개수";
            this.lblSearchLstMaxCtn.MouseEnter += new System.EventHandler(this.txtSearchLstMaxCnt_MouseEnter);
            // 
            // lblMonitorLstMaxCnt
            // 
            this.lblMonitorLstMaxCnt.AutoSize = true;
            this.lblMonitorLstMaxCnt.Location = new System.Drawing.Point(24, 64);
            this.lblMonitorLstMaxCnt.Name = "lblMonitorLstMaxCnt";
            this.lblMonitorLstMaxCnt.Size = new System.Drawing.Size(155, 12);
            this.lblMonitorLstMaxCnt.TabIndex = 1;
            this.lblMonitorLstMaxCnt.Text = "#모니터링 리스트 최대 개수";
            this.lblMonitorLstMaxCnt.MouseEnter += new System.EventHandler(this.txtMonitorLstMaxCnt_MouseEnter);
            // 
            // lblRemoteCtrl
            // 
            this.lblRemoteCtrl.AutoSize = true;
            this.lblRemoteCtrl.Location = new System.Drawing.Point(24, 39);
            this.lblRemoteCtrl.Name = "lblRemoteCtrl";
            this.lblRemoteCtrl.Size = new System.Drawing.Size(103, 12);
            this.lblRemoteCtrl.TabIndex = 1;
            this.lblRemoteCtrl.Text = "#출입문 원격 제어";
            this.lblRemoteCtrl.MouseEnter += new System.EventHandler(this.cbbRemoteCtrl_MouseEnter);
            // 
            // cbbRemoteCtrl
            // 
            this.cbbRemoteCtrl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbRemoteCtrl.FormattingEnabled = true;
            this.cbbRemoteCtrl.Location = new System.Drawing.Point(390, 35);
            this.cbbRemoteCtrl.Name = "cbbRemoteCtrl";
            this.cbbRemoteCtrl.Size = new System.Drawing.Size(176, 20);
            this.cbbRemoteCtrl.TabIndex = 0;
            this.cbbRemoteCtrl.SelectedIndexChanged += new System.EventHandler(this.cbbRemoteCtrl_SelectedIndexChanged);
            this.cbbRemoteCtrl.MouseEnter += new System.EventHandler(this.cbbRemoteCtrl_MouseEnter);
            // 
            // grbGeneral
            // 
            this.grbGeneral.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grbGeneral.BackgroundColor = System.Drawing.Color.White;
            this.grbGeneral.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbGeneral.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbGeneral.BorderColor = System.Drawing.Color.Silver;
            this.grbGeneral.BorderThickness = 1F;
            this.grbGeneral.Controls.Add(this.chkMenuCollapsed);
            this.grbGeneral.Controls.Add(this.grbAutoUpInfo);
            this.grbGeneral.Controls.Add(this.cbbNoAuthLstColor);
            this.grbGeneral.Controls.Add(this.cbbFailLstColor);
            this.grbGeneral.Controls.Add(this.chkAutoUpdate);
            this.grbGeneral.Controls.Add(this.chkMapDisplayName);
            this.grbGeneral.Controls.Add(this.btnSetFont);
            this.grbGeneral.Controls.Add(this.lblNoAuthLstColor);
            this.grbGeneral.Controls.Add(this.txtInitMonitorLstCount);
            this.grbGeneral.Controls.Add(this.lblFailLstColor);
            this.grbGeneral.Controls.Add(this.lblInitMonitorLstCount);
            this.grbGeneral.Controls.Add(this.txtFont);
            this.grbGeneral.Controls.Add(this.lblFont);
            this.grbGeneral.Controls.Add(this.lblEncoding);
            this.grbGeneral.Controls.Add(this.lblLanguage);
            this.grbGeneral.Controls.Add(this.cbbEncoding);
            this.grbGeneral.Controls.Add(this.cbbLanguage);
            this.grbGeneral.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbGeneral.Enabled = false;
            this.grbGeneral.GroupImage = null;
            this.grbGeneral.GroupTitle = "#기본 설정";
            this.grbGeneral.Location = new System.Drawing.Point(10, 10);
            this.grbGeneral.Name = "grbGeneral";
            this.grbGeneral.Padding = new System.Windows.Forms.Padding(20);
            this.grbGeneral.PaintGroupBox = false;
            this.grbGeneral.RoundCorners = 1;
            this.grbGeneral.ShadowColor = System.Drawing.Color.Silver;
            this.grbGeneral.ShadowControl = true;
            this.grbGeneral.ShadowThickness = 3;
            this.grbGeneral.Size = new System.Drawing.Size(681, 258);
            this.grbGeneral.TabIndex = 6;
            this.grbGeneral.MouseEnter += new System.EventHandler(this.ucSetLocalGeneral_MouseEnter);
            // 
            // chkMenuCollapsed
            // 
            this.chkMenuCollapsed.AutoSize = true;
            this.chkMenuCollapsed.BackColor = System.Drawing.Color.Transparent;
            this.chkMenuCollapsed.Checked = false;
            this.chkMenuCollapsed.CheckedImg = null;
            this.chkMenuCollapsed.CheckText = "#사이드 메뉴 고정 해제";
            this.chkMenuCollapsed.Location = new System.Drawing.Point(24, 198);
            this.chkMenuCollapsed.Name = "chkMenuCollapsed";
            this.chkMenuCollapsed.NotCheckedImg = null;
            this.chkMenuCollapsed.Size = new System.Drawing.Size(177, 19);
            this.chkMenuCollapsed.TabIndex = 10;
            this.chkMenuCollapsed.CheckedChanged += new System.EventHandler(this.chkMenuCollapsed_CheckedChanged);
            this.chkMenuCollapsed.MouseEnter += new System.EventHandler(this.chkMenuCollapsed_MouseEnter);
            // 
            // grbAutoUpInfo
            // 
            this.grbAutoUpInfo.Controls.Add(this.lblExeFile);
            this.grbAutoUpInfo.Controls.Add(this.lblUpdateList);
            this.grbAutoUpInfo.Controls.Add(this.lblIpAddre);
            this.grbAutoUpInfo.Controls.Add(this.txtUpExeFile);
            this.grbAutoUpInfo.Controls.Add(this.txtUpList);
            this.grbAutoUpInfo.Controls.Add(this.txtUpIpAddress);
            this.grbAutoUpInfo.Location = new System.Drawing.Point(257, 223);
            this.grbAutoUpInfo.Name = "grbAutoUpInfo";
            this.grbAutoUpInfo.Size = new System.Drawing.Size(379, 113);
            this.grbAutoUpInfo.TabIndex = 9;
            this.grbAutoUpInfo.TabStop = false;
            this.grbAutoUpInfo.Text = "#업데이트 정보";
            this.grbAutoUpInfo.Visible = false;
            // 
            // lblExeFile
            // 
            this.lblExeFile.AutoSize = true;
            this.lblExeFile.Location = new System.Drawing.Point(18, 86);
            this.lblExeFile.Name = "lblExeFile";
            this.lblExeFile.Size = new System.Drawing.Size(127, 12);
            this.lblExeFile.TabIndex = 1;
            this.lblExeFile.Text = "#업데이트 후 실행파일";
            // 
            // lblUpdateList
            // 
            this.lblUpdateList.AutoSize = true;
            this.lblUpdateList.Location = new System.Drawing.Point(18, 59);
            this.lblUpdateList.Name = "lblUpdateList";
            this.lblUpdateList.Size = new System.Drawing.Size(87, 12);
            this.lblUpdateList.TabIndex = 1;
            this.lblUpdateList.Text = "#업데이트 목록";
            // 
            // lblIpAddre
            // 
            this.lblIpAddre.AutoSize = true;
            this.lblIpAddre.Location = new System.Drawing.Point(18, 32);
            this.lblIpAddre.Name = "lblIpAddre";
            this.lblIpAddre.Size = new System.Drawing.Size(87, 12);
            this.lblIpAddre.TabIndex = 1;
            this.lblIpAddre.Text = "#업데이트 주소";
            // 
            // txtUpExeFile
            // 
            this.txtUpExeFile.Location = new System.Drawing.Point(160, 83);
            this.txtUpExeFile.Name = "txtUpExeFile";
            this.txtUpExeFile.Size = new System.Drawing.Size(203, 21);
            this.txtUpExeFile.TabIndex = 0;
            this.txtUpExeFile.Text = "UNIS_RManager.exe";
            this.txtUpExeFile.TextChanged += new System.EventHandler(this.txtUpExeFile_TextChanged);
            // 
            // txtUpList
            // 
            this.txtUpList.Location = new System.Drawing.Point(160, 56);
            this.txtUpList.Name = "txtUpList";
            this.txtUpList.Size = new System.Drawing.Size(203, 21);
            this.txtUpList.TabIndex = 0;
            this.txtUpList.Text = "UnisUpdateList.txt";
            this.txtUpList.TextChanged += new System.EventHandler(this.txtUpList_TextChanged);
            // 
            // txtUpIpAddress
            // 
            this.txtUpIpAddress.Location = new System.Drawing.Point(160, 29);
            this.txtUpIpAddress.Name = "txtUpIpAddress";
            this.txtUpIpAddress.Size = new System.Drawing.Size(203, 21);
            this.txtUpIpAddress.TabIndex = 0;
            this.txtUpIpAddress.Text = "http://127.0.0.1/";
            this.txtUpIpAddress.TextChanged += new System.EventHandler(this.txtUpIpAddress_TextChanged);
            // 
            // cbbNoAuthLstColor
            // 
            this.cbbNoAuthLstColor.Extended = true;
            this.cbbNoAuthLstColor.Location = new System.Drawing.Point(395, 146);
            this.cbbNoAuthLstColor.Name = "cbbNoAuthLstColor";
            this.cbbNoAuthLstColor.SelectedColor = System.Drawing.Color.Black;
            this.cbbNoAuthLstColor.Size = new System.Drawing.Size(176, 21);
            this.cbbNoAuthLstColor.TabIndex = 8;
            this.cbbNoAuthLstColor.ColorChanged += new unis.controls.ColorChangedHandler(this.cbbNoAuthLstColor_ColorChanged);
            this.cbbNoAuthLstColor.MouseEnter += new System.EventHandler(this.cbbNoAuthLstColor_MouseEnter);
            // 
            // cbbFailLstColor
            // 
            this.cbbFailLstColor.Extended = true;
            this.cbbFailLstColor.Location = new System.Drawing.Point(395, 123);
            this.cbbFailLstColor.Name = "cbbFailLstColor";
            this.cbbFailLstColor.SelectedColor = System.Drawing.Color.Black;
            this.cbbFailLstColor.Size = new System.Drawing.Size(176, 21);
            this.cbbFailLstColor.TabIndex = 8;
            this.cbbFailLstColor.ColorChanged += new unis.controls.ColorChangedHandler(this.cbbFailLstColor_ColorChanged);
            this.cbbFailLstColor.MouseEnter += new System.EventHandler(this.cbbFailLstColor_MouseEnter);
            // 
            // chkAutoUpdate
            // 
            this.chkAutoUpdate.AutoSize = true;
            this.chkAutoUpdate.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoUpdate.Checked = false;
            this.chkAutoUpdate.CheckedImg = null;
            this.chkAutoUpdate.CheckText = "#자동 업데이트 사용 유무";
            this.chkAutoUpdate.Location = new System.Drawing.Point(304, 198);
            this.chkAutoUpdate.Name = "chkAutoUpdate";
            this.chkAutoUpdate.NotCheckedImg = null;
            this.chkAutoUpdate.Size = new System.Drawing.Size(165, 19);
            this.chkAutoUpdate.TabIndex = 0;
            this.chkAutoUpdate.Visible = false;
            this.chkAutoUpdate.CheckedChanged += new System.EventHandler(this.chkAutoUpdate_CheckedChanged);
            this.chkAutoUpdate.MouseEnter += new System.EventHandler(this.chkAutoUpdate_MouseEnter);
            // 
            // chkMapDisplayName
            // 
            this.chkMapDisplayName.AutoSize = true;
            this.chkMapDisplayName.BackColor = System.Drawing.Color.Transparent;
            this.chkMapDisplayName.Checked = false;
            this.chkMapDisplayName.CheckedImg = null;
            this.chkMapDisplayName.CheckText = "#위치형상화 이름으로 표시";
            this.chkMapDisplayName.Location = new System.Drawing.Point(24, 173);
            this.chkMapDisplayName.Name = "chkMapDisplayName";
            this.chkMapDisplayName.NotCheckedImg = null;
            this.chkMapDisplayName.Size = new System.Drawing.Size(177, 19);
            this.chkMapDisplayName.TabIndex = 0;
            this.chkMapDisplayName.CheckedChanged += new System.EventHandler(this.chkMapDisplayName_CheckedChanged);
            this.chkMapDisplayName.MouseEnter += new System.EventHandler(this.chkMapDisplayName_MouseEnter);
            // 
            // btnSetFont
            // 
            this.btnSetFont.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnSetFont.BackColor = System.Drawing.Color.Transparent;
            this.btnSetFont.ColorBase = System.Drawing.Color.LightGray;
            this.btnSetFont.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnSetFont.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnSetFont.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnSetFont.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSetFont.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnSetFont.FadingSpeed = 35;
            this.btnSetFont.FlatAppearance.BorderSize = 0;
            this.btnSetFont.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetFont.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnSetFont.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnSetFont.ImageOffset = 0;
            this.btnSetFont.IsPressed = false;
            this.btnSetFont.KeepPress = false;
            this.btnSetFont.Location = new System.Drawing.Point(546, 62);
            this.btnSetFont.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnSetFont.MenuPos = new System.Drawing.Point(0, 0);
            this.btnSetFont.Name = "btnSetFont";
            this.btnSetFont.Radius = 6;
            this.btnSetFont.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnSetFont.Size = new System.Drawing.Size(29, 23);
            this.btnSetFont.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnSetFont.SplitDistance = 0;
            this.btnSetFont.TabIndex = 7;
            this.btnSetFont.Text = "...";
            this.btnSetFont.Title = "";
            this.btnSetFont.UseVisualStyleBackColor = true;
            this.btnSetFont.Click += new System.EventHandler(this.btnSetFont_Click);
            this.btnSetFont.MouseEnter += new System.EventHandler(this.txtFont_MouseEnter);
            // 
            // lblNoAuthLstColor
            // 
            this.lblNoAuthLstColor.AutoSize = true;
            this.lblNoAuthLstColor.Location = new System.Drawing.Point(24, 150);
            this.lblNoAuthLstColor.Name = "lblNoAuthLstColor";
            this.lblNoAuthLstColor.Size = new System.Drawing.Size(155, 12);
            this.lblNoAuthLstColor.TabIndex = 1;
            this.lblNoAuthLstColor.Text = "#미인증 사용자 리스트 컬러";
            // 
            // txtInitMonitorLstCount
            // 
            this.txtInitMonitorLstCount.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtInitMonitorLstCount.ExceptChar = null;
            this.txtInitMonitorLstCount.Location = new System.Drawing.Point(395, 98);
            this.txtInitMonitorLstCount.MaxLength = 5;
            this.txtInitMonitorLstCount.Name = "txtInitMonitorLstCount";
            this.txtInitMonitorLstCount.Size = new System.Drawing.Size(176, 21);
            this.txtInitMonitorLstCount.TabIndex = 2;
            this.txtInitMonitorLstCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInitMonitorLstCount.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtInitMonitorLstCount.WaterMarkContensText = "";
            this.txtInitMonitorLstCount.TextChanged += new System.EventHandler(this.txtInitMonitorLstCount_TextChanged);
            this.txtInitMonitorLstCount.MouseEnter += new System.EventHandler(this.txtInitMonitorLstCount_MouseEnter);
            // 
            // lblFailLstColor
            // 
            this.lblFailLstColor.AutoSize = true;
            this.lblFailLstColor.Location = new System.Drawing.Point(24, 127);
            this.lblFailLstColor.Name = "lblFailLstColor";
            this.lblFailLstColor.Size = new System.Drawing.Size(131, 12);
            this.lblFailLstColor.TabIndex = 1;
            this.lblFailLstColor.Text = "#인증 실패 리스트 색상";
            // 
            // lblInitMonitorLstCount
            // 
            this.lblInitMonitorLstCount.AutoSize = true;
            this.lblInitMonitorLstCount.Location = new System.Drawing.Point(24, 102);
            this.lblInitMonitorLstCount.Name = "lblInitMonitorLstCount";
            this.lblInitMonitorLstCount.Size = new System.Drawing.Size(127, 12);
            this.lblInitMonitorLstCount.TabIndex = 1;
            this.lblInitMonitorLstCount.Text = "#최초 모니터링 리스트";
            this.lblInitMonitorLstCount.MouseEnter += new System.EventHandler(this.txtInitMonitorLstCount_MouseEnter);
            // 
            // txtFont
            // 
            this.txtFont.Location = new System.Drawing.Point(140, 63);
            this.txtFont.Name = "txtFont";
            this.txtFont.Size = new System.Drawing.Size(402, 21);
            this.txtFont.TabIndex = 2;
            this.txtFont.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFont.Click += new System.EventHandler(this.txtFont_Click);
            this.txtFont.MouseEnter += new System.EventHandler(this.txtFont_MouseEnter);
            // 
            // lblFont
            // 
            this.lblFont.AutoSize = true;
            this.lblFont.Location = new System.Drawing.Point(24, 67);
            this.lblFont.Name = "lblFont";
            this.lblFont.Size = new System.Drawing.Size(35, 12);
            this.lblFont.TabIndex = 1;
            this.lblFont.Text = "#폰트";
            this.lblFont.MouseEnter += new System.EventHandler(this.txtFont_MouseEnter);
            // 
            // lblEncoding
            // 
            this.lblEncoding.AutoSize = true;
            this.lblEncoding.Location = new System.Drawing.Point(364, 180);
            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.Size = new System.Drawing.Size(47, 12);
            this.lblEncoding.TabIndex = 1;
            this.lblEncoding.Text = "#인코딩";
            this.lblEncoding.Visible = false;
            this.lblEncoding.MouseEnter += new System.EventHandler(this.cbbLanguage_MouseEnter);
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(24, 42);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(35, 12);
            this.lblLanguage.TabIndex = 1;
            this.lblLanguage.Text = "#언어";
            this.lblLanguage.MouseEnter += new System.EventHandler(this.cbbLanguage_MouseEnter);
            // 
            // cbbEncoding
            // 
            this.cbbEncoding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbEncoding.Enabled = false;
            this.cbbEncoding.Location = new System.Drawing.Point(470, 176);
            this.cbbEncoding.Name = "cbbEncoding";
            this.cbbEncoding.Size = new System.Drawing.Size(176, 20);
            this.cbbEncoding.TabIndex = 0;
            this.cbbEncoding.Visible = false;
            this.cbbEncoding.SelectedIndexChanged += new System.EventHandler(this.cbbEncoding_SelectedIndexChanged);
            this.cbbEncoding.MouseEnter += new System.EventHandler(this.cbbEncoding_MouseEnter);
            // 
            // cbbLanguage
            // 
            this.cbbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLanguage.Location = new System.Drawing.Point(140, 38);
            this.cbbLanguage.Name = "cbbLanguage";
            this.cbbLanguage.Size = new System.Drawing.Size(176, 20);
            this.cbbLanguage.TabIndex = 0;
            this.cbbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbbLanguage_SelectedIndexChanged);
            this.cbbLanguage.MouseEnter += new System.EventHandler(this.cbbLanguage_MouseEnter);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 500);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(701, 50);
            this.lblMessage.TabIndex = 5;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // ucSetLocalGeneral
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grbMonitor);
            this.Controls.Add(this.grbLimit);
            this.Controls.Add(this.grbGeneral);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucSetLocalGeneral";
            this.Size = new System.Drawing.Size(701, 550);
            this.grbMonitor.ResumeLayout(false);
            this.grbMonitor.PerformLayout();
            this.grbLimit.ResumeLayout(false);
            this.grbLimit.PerformLayout();
            this.grbGeneral.ResumeLayout(false);
            this.grbGeneral.PerformLayout();
            this.grbAutoUpInfo.ResumeLayout(false);
            this.grbAutoUpInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private System.Windows.Forms.TextBox txtFont;
        private System.Windows.Forms.Label lblFont;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cbbLanguage;
        private unis.controls.RibbonButton btnSetFont;
        private unis.controls.TextBoxEx txtSearchLstMaxCnt;
        private unis.controls.TextBoxEx txtMonitorLstMaxCnt;
        private System.Windows.Forms.Label lblSearchLstMaxCtn;
        private System.Windows.Forms.Label lblMonitorLstMaxCnt;
        private System.Windows.Forms.Label lblRemoteCtrl;
        private System.Windows.Forms.ComboBox cbbRemoteCtrl;
        private unis.controls.CheckBoxEx chkTerminalMonitor;
        private unis.controls.CheckBoxEx chkClientMonitor;
        private unis.controls.CheckBoxEx chkMapDisplayName;
        private unis.controls.CheckBoxEx chkAutoUpdate;
        private unis.controls.TextBoxEx txtInitMonitorLstCount;
        private System.Windows.Forms.Label lblInitMonitorLstCount;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.ComboBox cbbEncoding;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private unis.controls.ColorComboBox cbbNoAuthLstColor;
        private unis.controls.ColorComboBox cbbFailLstColor;
        private System.Windows.Forms.Label lblNoAuthLstColor;
        private System.Windows.Forms.Label lblFailLstColor;
        public controls.GradationGroupBox grbGeneral;
        public controls.GradationGroupBox grbLimit;
        public controls.GradationGroupBox grbMonitor;
        private System.Windows.Forms.GroupBox grbAutoUpInfo;
        private System.Windows.Forms.Label lblExeFile;
        private System.Windows.Forms.Label lblUpdateList;
        private System.Windows.Forms.Label lblIpAddre;
        private System.Windows.Forms.TextBox txtUpExeFile;
        private System.Windows.Forms.TextBox txtUpList;
        private System.Windows.Forms.TextBox txtUpIpAddress;
        private controls.CheckBoxEx chkMenuCollapsed;
        private controls.CheckBoxEx chkMemSyncMonitor;

    }
}
