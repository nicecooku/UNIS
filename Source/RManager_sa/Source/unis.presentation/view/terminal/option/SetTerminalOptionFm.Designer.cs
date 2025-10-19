namespace unis.presentation.view.terminal
{
    partial class SetTerminalOptionFm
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
            this.tab_general = new unis.controls.CustomTabButton();
            this.tab_network = new unis.controls.CustomTabButton();
            this.tab_lock = new unis.controls.CustomTabButton();
            this.tab_holiday = new unis.controls.CustomTabButton();
            this.tab_siren = new unis.controls.CustomTabButton();
            this.tab_mealtime = new unis.controls.CustomTabButton();
            this.tab_voip = new unis.controls.CustomTabButton();
            this.btnSet = new unis.controls.ColorButton();
            this.btnOtherSet = new unis.controls.ColorButton();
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
            this.lblTerminal.Size = new System.Drawing.Size(38, 12);
            this.lblTerminal.TabIndex = 3;
            this.lblTerminal.Text = "label1";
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
        this.tab_general,
        this.tab_network,
        this.tab_lock,
        this.tab_holiday,
        this.tab_siren,
        this.tab_mealtime,
        this.tab_voip};
            this.customTabControl1.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.customTabControl1.TabWidth = 100;
            this.customTabControl1.SelectedIndexChanged += new unis.controls.CustomTabControl.SelectedIndexChangedEvent(this.customTabControl1_SelectedIndexChanged);
            // 
            // tab_general
            // 
            this.tab_general.BackColor = System.Drawing.Color.Black;
            this.tab_general.IsClick = true;
            this.tab_general.Location = new System.Drawing.Point(0, 0);
            this.tab_general.Name = "tab_general";
            this.tab_general.Size = new System.Drawing.Size(100, 30);
            this.tab_general.TabButtonText = "#기본 옵션";
            this.tab_general.TabIndex = 0;
            this.tab_general.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_general.Tag = 0;
            // 
            // tab_network
            // 
            this.tab_network.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_network.IsClick = false;
            this.tab_network.Location = new System.Drawing.Point(100, 0);
            this.tab_network.Name = "tab_network";
            this.tab_network.Size = new System.Drawing.Size(100, 30);
            this.tab_network.TabButtonText = "#네트워크";
            this.tab_network.TabIndex = 0;
            this.tab_network.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_network.Tag = 1;
            // 
            // tab_lock
            // 
            this.tab_lock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_lock.IsClick = false;
            this.tab_lock.Location = new System.Drawing.Point(500, 0);
            this.tab_lock.Name = "tab_lock";
            this.tab_lock.Size = new System.Drawing.Size(100, 30);
            this.tab_lock.TabButtonText = "#잠금";
            this.tab_lock.TabIndex = 0;
            this.tab_lock.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_lock.Tag = 2;
            // 
            // tab_holiday
            // 
            this.tab_holiday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_holiday.IsClick = false;
            this.tab_holiday.Location = new System.Drawing.Point(298, 0);
            this.tab_holiday.Name = "tab_holiday";
            this.tab_holiday.Size = new System.Drawing.Size(100, 30);
            this.tab_holiday.TabButtonText = "#공휴일";
            this.tab_holiday.TabIndex = 0;
            this.tab_holiday.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_holiday.Tag = 3;
            // 
            // tab_siren
            // 
            this.tab_siren.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_siren.IsClick = false;
            this.tab_siren.Location = new System.Drawing.Point(400, 0);
            this.tab_siren.Name = "tab_siren";
            this.tab_siren.Size = new System.Drawing.Size(100, 30);
            this.tab_siren.TabButtonText = "#싸이렌";
            this.tab_siren.TabIndex = 0;
            this.tab_siren.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_siren.Tag = 4;
            // 
            // tab_mealtime
            // 
            this.tab_mealtime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_mealtime.IsClick = false;
            this.tab_mealtime.Location = new System.Drawing.Point(200, 0);
            this.tab_mealtime.Name = "tab_mealtime";
            this.tab_mealtime.Size = new System.Drawing.Size(100, 30);
            this.tab_mealtime.TabButtonText = "#식수시간 설정";
            this.tab_mealtime.TabIndex = 0;
            this.tab_mealtime.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_mealtime.Tag = 5;
            // 
            // tab_voip
            // 
            this.tab_voip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.tab_voip.IsClick = false;
            this.tab_voip.Location = new System.Drawing.Point(600, 0);
            this.tab_voip.Name = "tab_voip";
            this.tab_voip.Size = new System.Drawing.Size(100, 30);
            this.tab_voip.TabButtonText = "VOIP";
            this.tab_voip.TabIndex = 0;
            this.tab_voip.TabSeparationColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(107)))), ((int)(((byte)(107)))));
            this.tab_voip.Tag = 6;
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
            this.btnSet.Location = new System.Drawing.Point(446, 606);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(110, 27);
            this.btnSet.TabIndex = 32;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // btnOtherSet
            // 
            this.btnOtherSet.AccessibleDescription = "";
            this.btnOtherSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOtherSet.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOtherSet.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnOtherSet.ButtonText = "#다른 장치에 적용";
            this.btnOtherSet.ButtonTextColor = System.Drawing.Color.White;
            this.btnOtherSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnOtherSet.Location = new System.Drawing.Point(562, 606);
            this.btnOtherSet.Name = "btnOtherSet";
            this.btnOtherSet.Size = new System.Drawing.Size(172, 27);
            this.btnOtherSet.TabIndex = 31;
            this.btnOtherSet.Click += new System.EventHandler(this.btnOtherSet_Click);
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
            this.btnGet.Location = new System.Drawing.Point(330, 606);
            this.btnGet.Name = "btnGet";
            this.btnGet.Size = new System.Drawing.Size(110, 27);
            this.btnGet.TabIndex = 31;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            // 
            // SetTerminalOptionFm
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
            this.Controls.Add(this.btnOtherSet);
            this.Controls.Add(this.customTabControl1);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.cbbTerminal);
            this.Controls.Add(this.lblMsg);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetTerminalOptionFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "#단말기 옵션 설정";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetTerminalOptionFm_FormClosing);
            this.Load += new System.EventHandler(this.SetTerminalOptionFm_Load);
            this.Controls.SetChildIndex(this.lblMsg, 0);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.lblTerminal, 0);
            this.Controls.SetChildIndex(this.customTabControl1, 0);
            this.Controls.SetChildIndex(this.btnOtherSet, 0);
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
        private unis.controls.CustomTabButton tab_general;
        private unis.controls.CustomTabButton tab_network;
        private unis.controls.CustomTabButton tab_lock;
        private unis.controls.CustomTabButton tab_holiday;
        private unis.controls.CustomTabButton tab_siren;
        private unis.controls.CustomTabButton tab_mealtime;
        private unis.controls.CustomTabButton tab_voip;
        private unis.controls.ColorButton btnSet;
        private unis.controls.ColorButton btnOtherSet;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnGet;
    }
}
