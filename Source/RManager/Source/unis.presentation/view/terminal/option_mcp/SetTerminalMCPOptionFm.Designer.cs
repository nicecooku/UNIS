namespace unis.presentation.view.terminal
{
    partial class SetTerminalMCPOptionFm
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
            this.lblTerminal = new System.Windows.Forms.Label();
            this.cbbTerminal = new System.Windows.Forms.ComboBox();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.lblMsg = new System.Windows.Forms.Label();
            this.customTabControl1 = new unis.controls.CustomTabControl();
            this.tab_reader = new unis.controls.CustomTabButton();
            this.tab_partition = new unis.controls.CustomTabButton();
            this.tab_zone = new unis.controls.CustomTabButton();
            this.tab_inout = new unis.controls.CustomTabButton();
            this.tab_lockSetting = new unis.controls.CustomTabButton();
            this.tab_network = new unis.controls.CustomTabButton();
            this.tab_system = new unis.controls.CustomTabButton();
            this.tab_lock = new unis.controls.CustomTabButton();
            this.tab_holiday = new unis.controls.CustomTabButton();
            this.tab_schedules = new unis.controls.CustomTabButton();
            this.btnSet = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnGet = new unis.controls.ColorButton();
            this.SuspendLayout();
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.ForeColor = System.Drawing.Color.Black;
            this.lblTerminal.Location = new System.Drawing.Point(54, 125);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(47, 12);
            this.lblTerminal.TabIndex = 3;
            this.lblTerminal.Text = "#단말기";
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(132, 120);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(287, 20);
            this.cbbTerminal.Sorted = true;
            this.cbbTerminal.TabIndex = 2;
            this.cbbTerminal.SelectedIndexChanged += new System.EventHandler(this.cbbTerminal_SelectedIndexChanged);
            // 
            // timer_event
            // 
            this.timer_event.Interval = 5000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // lblMsg
            // 
            this.lblMsg.Location = new System.Drawing.Point(35, 639);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(830, 15);
            this.lblMsg.TabIndex = 8;
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // customTabControl1
            // 
            this.customTabControl1.BackColor = System.Drawing.Color.Transparent;
            this.customTabControl1.Location = new System.Drawing.Point(40, 154);
            this.customTabControl1.Name = "customTabControl1";
            this.customTabControl1.SelectedIndex = 0;
            this.customTabControl1.Size = new System.Drawing.Size(810, 440);
            this.customTabControl1.TabColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(203)))), ((int)(((byte)(209)))));
            this.customTabControl1.TabColor_BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.customTabControl1.TabColor_BackColorClick = System.Drawing.Color.Black;
            this.customTabControl1.TabColor_textColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(178)))), ((int)(((byte)(178)))));
            this.customTabControl1.TabColor_textColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabColor_TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(103)))), ((int)(((byte)(103)))));
            this.customTabControl1.TabColor_TopColorClick = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(205)))), ((int)(((byte)(0)))));
            this.customTabControl1.TabHeight = 30;
            this.customTabControl1.TabIndex = 9;
            this.customTabControl1.Tabs = new unis.controls.CustomTabButton[] {
        this.tab_reader,
        this.tab_partition,
        this.tab_zone,
        this.tab_inout,
        this.tab_lockSetting,
        this.tab_network,
        this.tab_system,
        this.tab_lock,
        this.tab_holiday,
        this.tab_schedules};
            this.customTabControl1.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.customTabControl1.TabWidth = 80;
            this.customTabControl1.SelectedIndexChanged += new unis.controls.CustomTabControl.SelectedIndexChangedEvent(this.customTabControl1_SelectedIndexChanged);
            // 
            // tab_reader
            // 
            this.tab_reader.BackColor = System.Drawing.Color.Black;
            this.tab_reader.IsClick = true;
            this.tab_reader.Location = new System.Drawing.Point(0, 0);
            this.tab_reader.Name = "tab_reader";
            this.tab_reader.Size = new System.Drawing.Size(80, 30);
            this.tab_reader.TabButtonText = "#리더";
            this.tab_reader.TabIndex = 0;
            this.tab_reader.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_reader.Tag = 0;
            // 
            // tab_partition
            // 
            this.tab_partition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_partition.IsClick = false;
            this.tab_partition.Location = new System.Drawing.Point(80, 0);
            this.tab_partition.Name = "tab_partition";
            this.tab_partition.Size = new System.Drawing.Size(80, 30);
            this.tab_partition.TabButtonText = "#파티션";
            this.tab_partition.TabIndex = 0;
            this.tab_partition.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_partition.Tag = 1;
            // 
            // tab_zone
            // 
            this.tab_zone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_zone.IsClick = false;
            this.tab_zone.Location = new System.Drawing.Point(160, 0);
            this.tab_zone.Name = "tab_zone";
            this.tab_zone.Size = new System.Drawing.Size(80, 30);
            this.tab_zone.TabButtonText = "#지역";
            this.tab_zone.TabIndex = 0;
            this.tab_zone.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_zone.Tag = 2;
            // 
            // tab_inout
            // 
            this.tab_inout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_inout.IsClick = false;
            this.tab_inout.Location = new System.Drawing.Point(240, 0);
            this.tab_inout.Name = "tab_inout";
            this.tab_inout.Size = new System.Drawing.Size(80, 30);
            this.tab_inout.TabButtonText = "#입/출력";
            this.tab_inout.TabIndex = 0;
            this.tab_inout.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_inout.Tag = 3;
            // 
            // tab_lockSetting
            // 
            this.tab_lockSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_lockSetting.IsClick = false;
            this.tab_lockSetting.Location = new System.Drawing.Point(320, 0);
            this.tab_lockSetting.Name = "tab_lockSetting";
            this.tab_lockSetting.Size = new System.Drawing.Size(80, 30);
            this.tab_lockSetting.TabButtonText = "#잠금설정";
            this.tab_lockSetting.TabIndex = 0;
            this.tab_lockSetting.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_lockSetting.Tag = 4;
            // 
            // tab_network
            // 
            this.tab_network.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_network.IsClick = false;
            this.tab_network.Location = new System.Drawing.Point(400, 0);
            this.tab_network.Name = "tab_network";
            this.tab_network.Size = new System.Drawing.Size(80, 30);
            this.tab_network.TabButtonText = "#네트워크";
            this.tab_network.TabIndex = 0;
            this.tab_network.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_network.Tag = 5;
            // 
            // tab_system
            // 
            this.tab_system.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_system.IsClick = false;
            this.tab_system.Location = new System.Drawing.Point(480, 0);
            this.tab_system.Name = "tab_system";
            this.tab_system.Size = new System.Drawing.Size(80, 30);
            this.tab_system.TabButtonText = "#시스템";
            this.tab_system.TabIndex = 0;
            this.tab_system.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_system.Tag = 6;
            // 
            // tab_lock
            // 
            this.tab_lock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_lock.IsClick = false;
            this.tab_lock.Location = new System.Drawing.Point(560, 0);
            this.tab_lock.Name = "tab_lock";
            this.tab_lock.Size = new System.Drawing.Size(80, 30);
            this.tab_lock.TabButtonText = "#잠금";
            this.tab_lock.TabIndex = 0;
            this.tab_lock.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_lock.Tag = 7;
            // 
            // tab_holiday
            // 
            this.tab_holiday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_holiday.IsClick = false;
            this.tab_holiday.Location = new System.Drawing.Point(640, 0);
            this.tab_holiday.Name = "tab_holiday";
            this.tab_holiday.Size = new System.Drawing.Size(80, 30);
            this.tab_holiday.TabButtonText = "#공휴일";
            this.tab_holiday.TabIndex = 0;
            this.tab_holiday.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_holiday.Tag = 8;
            // 
            // tab_schedules
            // 
            this.tab_schedules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_schedules.IsClick = false;
            this.tab_schedules.Location = new System.Drawing.Point(720, 0);
            this.tab_schedules.Name = "tab_schedules";
            this.tab_schedules.Size = new System.Drawing.Size(80, 30);
            this.tab_schedules.TabButtonText = "#일정";
            this.tab_schedules.TabIndex = 0;
            this.tab_schedules.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_schedules.Tag = 9;
            // 
            // btnSet
            // 
            this.btnSet.AccessibleDescription = "";
            this.btnSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonText = "#적용";
            this.btnSet.ButtonTextColor = System.Drawing.Color.White;
            this.btnSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSet.Location = new System.Drawing.Point(624, 606);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(110, 27);
            this.btnSet.TabIndex = 32;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(740, 606);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 27);
            this.btnClose.TabIndex = 31;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnGet
            // 
            this.btnGet.AccessibleDescription = "";
            this.btnGet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGet.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGet.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnGet.ButtonText = "#새로 고침";
            this.btnGet.ButtonTextColor = System.Drawing.Color.White;
            this.btnGet.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnGet.Location = new System.Drawing.Point(508, 606);
            this.btnGet.Name = "btnGet";
            this.btnGet.Size = new System.Drawing.Size(110, 27);
            this.btnGet.TabIndex = 31;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            // 
            // SetTerminalMCPOptionFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BasicStyleMessage = "단말기가 연결 상태일 때 단말기의 옵션 설정을 확인하고, 적용합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(812, 50);
            this.ClientSize = new System.Drawing.Size(892, 669);
            this.Controls.Add(this.btnSet);
            this.Controls.Add(this.btnGet);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.customTabControl1);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.cbbTerminal);
            this.Controls.Add(this.lblMsg);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetTerminalMCPOptionFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "#단말기 옵션 설정";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetTerminalOptionFm_FormClosing);
            this.Load += new System.EventHandler(this.SetTerminalOptionFm_Load);
            this.Move += new System.EventHandler(this.SetTerminalMCPOptionFm_Move);
            this.Resize += new System.EventHandler(this.SetTerminalMCPOptionFm_Resize);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.lblTerminal, 0);
            this.Controls.SetChildIndex(this.customTabControl1, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnGet, 0);
            this.Controls.SetChildIndex(this.btnSet, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.ComboBox cbbTerminal;
        private System.Windows.Forms.Timer timer_event;
        private System.Windows.Forms.Label lblMsg;
        private unis.controls.CustomTabControl customTabControl1;
        private unis.controls.CustomTabButton tab_reader;
        private unis.controls.CustomTabButton tab_partition;
        private unis.controls.CustomTabButton tab_zone;
        private unis.controls.CustomTabButton tab_inout;
        private unis.controls.CustomTabButton tab_lockSetting;
        private unis.controls.CustomTabButton tab_network;
        private unis.controls.CustomTabButton tab_system;
        private unis.controls.ColorButton btnSet;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnGet;
        private controls.CustomTabButton tab_lock;
        private controls.CustomTabButton tab_holiday;
        private controls.CustomTabButton tab_schedules;
    }
}
