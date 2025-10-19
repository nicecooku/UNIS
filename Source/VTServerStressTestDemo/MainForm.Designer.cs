namespace VTServerStressTestDemo
{
    partial class MainForm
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            VTServerStressTestDemo.ChartPen chartPen1 = new VTServerStressTestDemo.ChartPen();
            VTServerStressTestDemo.ChartPen chartPen2 = new VTServerStressTestDemo.ChartPen();
            VTServerStressTestDemo.ChartPen chartPen3 = new VTServerStressTestDemo.ChartPen();
            VTServerStressTestDemo.ChartPen chartPen4 = new VTServerStressTestDemo.ChartPen();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.txtStartTID = new System.Windows.Forms.TextBox();
            this.txtPollingTime = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_info = new System.Windows.Forms.TabPage();
            this.lsvInfo = new VTServerStressTestDemo.ListViewEx();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tab_speed = new System.Windows.Forms.TabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblAveTime = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblResTime = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.flowChart1 = new VTServerStressTestDemo.FlowChart();
            this.tab_error = new System.Windows.Forms.TabPage();
            this.lsbError = new System.Windows.Forms.ListBox();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.grbServerInfo = new System.Windows.Forms.GroupBox();
            this.grbTerminalInfo = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.chkPollingStatus = new System.Windows.Forms.CheckBox();
            this.txtEndTID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtAuthTime = new System.Windows.Forms.TextBox();
            this.grbAuthInfo = new System.Windows.Forms.GroupBox();
            this.lblFPCount = new System.Windows.Forms.Label();
            this.btnFPFile = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdbN = new System.Windows.Forms.RadioButton();
            this.rdbS = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbFP = new System.Windows.Forms.RadioButton();
            this.rdbCard = new System.Windows.Forms.RadioButton();
            this.btnAuthStop = new System.Windows.Forms.Button();
            this.btnAuthStart = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.timer_poll = new System.Windows.Forms.Timer(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.timer_auth = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.cbbTID = new System.Windows.Forms.ComboBox();
            this.label24 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.btn_ReqMealData = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btnSendStatus = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btnKeybox_confirmKey = new System.Windows.Forms.Button();
            this.txtKeybox_confirmRFID = new System.Windows.Forms.TextBox();
            this.txtKeybox_confirmKey = new System.Windows.Forms.TextBox();
            this.txtKeybox_confirmUID = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtKeybox_confirmTID = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnReqKeyInfo = new System.Windows.Forms.Button();
            this.txtKeybox_reqKeyUID = new System.Windows.Forms.TextBox();
            this.txtKeybox_reqKeyTID = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbbKeybox_alarm = new System.Windows.Forms.ComboBox();
            this.btnSendKeyAlarm = new System.Windows.Forms.Button();
            this.txtKeybox_alarmTID = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkKeybox_eventKeyStatus = new System.Windows.Forms.CheckBox();
            this.btnKeybox_sendKeyEvent = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtKeybox_RFID = new System.Windows.Forms.TextBox();
            this.txtKeybox_Key = new System.Windows.Forms.TextBox();
            this.txtKeybox_CPF = new System.Windows.Forms.TextBox();
            this.txtKeybox_TID = new System.Windows.Forms.TextBox();
            this.txtKeybox_MC = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkKeybox_keyStatus = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKeybox_keyCount = new System.Windows.Forms.TextBox();
            this.btnListClear = new System.Windows.Forms.Button();
            this.btnTimeset = new System.Windows.Forms.Button();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.tabControl1.SuspendLayout();
            this.tab_info.SuspendLayout();
            this.tab_speed.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tab_error.SuspendLayout();
            this.grbServerInfo.SuspendLayout();
            this.grbTerminalInfo.SuspendLayout();
            this.grbAuthInfo.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(615, 22);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(150, 33);
            this.btnStart.TabIndex = 12;
            this.btnStart.Text = "Connect";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(615, 60);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(150, 33);
            this.btnStop.TabIndex = 13;
            this.btnStop.Text = "Disconnect";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // txtStartTID
            // 
            this.txtStartTID.Location = new System.Drawing.Point(147, 34);
            this.txtStartTID.MaxLength = 3;
            this.txtStartTID.Name = "txtStartTID";
            this.txtStartTID.Size = new System.Drawing.Size(50, 21);
            this.txtStartTID.TabIndex = 1;
            this.txtStartTID.Text = "1";
            this.txtStartTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtStartTID.TextChanged += new System.EventHandler(this.txtTerminalID_TextChanged);
            // 
            // txtPollingTime
            // 
            this.txtPollingTime.Location = new System.Drawing.Point(147, 61);
            this.txtPollingTime.Name = "txtPollingTime";
            this.txtPollingTime.Size = new System.Drawing.Size(100, 21);
            this.txtPollingTime.TabIndex = 3;
            this.txtPollingTime.Text = "5";
            this.txtPollingTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Terminal ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "Polling Time (sec)";
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tab_info);
            this.tabControl1.Controls.Add(this.tab_speed);
            this.tabControl1.Controls.Add(this.tab_error);
            this.tabControl1.Location = new System.Drawing.Point(12, 257);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(763, 288);
            this.tabControl1.TabIndex = 6;
            // 
            // tab_info
            // 
            this.tab_info.Controls.Add(this.lsvInfo);
            this.tab_info.Location = new System.Drawing.Point(4, 22);
            this.tab_info.Name = "tab_info";
            this.tab_info.Padding = new System.Windows.Forms.Padding(3);
            this.tab_info.Size = new System.Drawing.Size(755, 262);
            this.tab_info.TabIndex = 0;
            this.tab_info.Text = "Infomation";
            this.tab_info.UseVisualStyleBackColor = true;
            // 
            // lsvInfo
            // 
            this.lsvInfo.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.lsvInfo.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvInfo.FullRowSelect = true;
            this.lsvInfo.GridLines = true;
            this.lsvInfo.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvInfo.Location = new System.Drawing.Point(3, 3);
            this.lsvInfo.Message = null;
            this.lsvInfo.Name = "lsvInfo";
            this.lsvInfo.Size = new System.Drawing.Size(749, 256);
            this.lsvInfo.SortList = false;
            this.lsvInfo.TabIndex = 5;
            this.lsvInfo.UseCompatibleStateImageBehavior = false;
            this.lsvInfo.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Terminal ID";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Message";
            this.columnHeader2.Width = 570;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Time(sec)";
            this.columnHeader3.Width = 85;
            // 
            // tab_speed
            // 
            this.tab_speed.Controls.Add(this.panel3);
            this.tab_speed.Controls.Add(this.flowChart1);
            this.tab_speed.Location = new System.Drawing.Point(4, 22);
            this.tab_speed.Name = "tab_speed";
            this.tab_speed.Padding = new System.Windows.Forms.Padding(3);
            this.tab_speed.Size = new System.Drawing.Size(755, 262);
            this.tab_speed.TabIndex = 2;
            this.tab_speed.Text = "Speed";
            this.tab_speed.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.lblAveTime);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.lblResTime);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(628, 6);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(121, 43);
            this.panel3.TabIndex = 1;
            // 
            // lblAveTime
            // 
            this.lblAveTime.AutoSize = true;
            this.lblAveTime.ForeColor = System.Drawing.Color.Black;
            this.lblAveTime.Location = new System.Drawing.Point(40, 25);
            this.lblAveTime.Name = "lblAveTime";
            this.lblAveTime.Size = new System.Drawing.Size(46, 12);
            this.lblAveTime.TabIndex = 0;
            this.lblAveTime.Text = "[Time]";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label10.Location = new System.Drawing.Point(7, 25);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(30, 12);
            this.label10.TabIndex = 0;
            this.label10.Text = "Ave:";
            // 
            // lblResTime
            // 
            this.lblResTime.AutoSize = true;
            this.lblResTime.ForeColor = System.Drawing.Color.Black;
            this.lblResTime.Location = new System.Drawing.Point(40, 6);
            this.lblResTime.Name = "lblResTime";
            this.lblResTime.Size = new System.Drawing.Size(46, 12);
            this.lblResTime.TabIndex = 0;
            this.lblResTime.Text = "[Time]";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.Lime;
            this.label9.Location = new System.Drawing.Point(7, 6);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(31, 12);
            this.label9.TabIndex = 0;
            this.label9.Text = "Res:";
            // 
            // flowChart1
            // 
            this.flowChart1.ChartStyle.AntiAliasing = true;
            chartPen1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            chartPen1.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            chartPen1.Width = 2F;
            this.flowChart1.ChartStyle.AvgLinePen = chartPen1;
            this.flowChart1.ChartStyle.BackgroundColorBottom = System.Drawing.Color.DarkGreen;
            this.flowChart1.ChartStyle.BackgroundColorTop = System.Drawing.Color.DarkGreen;
            chartPen2.Color = System.Drawing.Color.Lime;
            chartPen2.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            chartPen2.Width = 2F;
            this.flowChart1.ChartStyle.ChartLinePen = chartPen2;
            chartPen3.Color = System.Drawing.Color.Black;
            chartPen3.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            chartPen3.Width = 1F;
            this.flowChart1.ChartStyle.HorizontalGridPen = chartPen3;
            this.flowChart1.ChartStyle.ShowAverageLine = true;
            this.flowChart1.ChartStyle.ShowHorizontalGridLines = true;
            this.flowChart1.ChartStyle.ShowVerticalGridLines = true;
            chartPen4.Color = System.Drawing.Color.Black;
            chartPen4.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            chartPen4.Width = 1F;
            this.flowChart1.ChartStyle.VerticalGridPen = chartPen4;
            this.flowChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowChart1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.World);
            this.flowChart1.Location = new System.Drawing.Point(3, 3);
            this.flowChart1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.flowChart1.Name = "flowChart1";
            this.flowChart1.ScaleMode = VTServerStressTestDemo.ScaleMode.Absolute;
            this.flowChart1.Size = new System.Drawing.Size(749, 256);
            this.flowChart1.TabIndex = 0;
            this.flowChart1.TimerInterval = 100;
            this.flowChart1.TimerMode = VTServerStressTestDemo.TimerMode.Disabled;
            // 
            // tab_error
            // 
            this.tab_error.Controls.Add(this.lsbError);
            this.tab_error.Location = new System.Drawing.Point(4, 22);
            this.tab_error.Name = "tab_error";
            this.tab_error.Padding = new System.Windows.Forms.Padding(3);
            this.tab_error.Size = new System.Drawing.Size(755, 262);
            this.tab_error.TabIndex = 1;
            this.tab_error.Text = "Error";
            this.tab_error.UseVisualStyleBackColor = true;
            // 
            // lsbError
            // 
            this.lsbError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsbError.FormattingEnabled = true;
            this.lsbError.ItemHeight = 12;
            this.lsbError.Location = new System.Drawing.Point(3, 3);
            this.lsbError.Name = "lsbError";
            this.lsbError.Size = new System.Drawing.Size(749, 256);
            this.lsbError.TabIndex = 0;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Location = new System.Drawing.Point(135, 35);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(100, 21);
            this.txtServerIP.TabIndex = 5;
            this.txtServerIP.Text = "127.0.0.1";
            this.txtServerIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "Server IP";
            // 
            // txtServerPort
            // 
            this.txtServerPort.Location = new System.Drawing.Point(135, 62);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(100, 21);
            this.txtServerPort.TabIndex = 6;
            this.txtServerPort.Text = "9870";
            this.txtServerPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "Server Port";
            // 
            // grbServerInfo
            // 
            this.grbServerInfo.Controls.Add(this.txtServerIP);
            this.grbServerInfo.Controls.Add(this.txtServerPort);
            this.grbServerInfo.Controls.Add(this.label5);
            this.grbServerInfo.Controls.Add(this.label6);
            this.grbServerInfo.Location = new System.Drawing.Point(335, 12);
            this.grbServerInfo.Name = "grbServerInfo";
            this.grbServerInfo.Size = new System.Drawing.Size(261, 114);
            this.grbServerInfo.TabIndex = 0;
            this.grbServerInfo.TabStop = false;
            this.grbServerInfo.Text = "Server Infomaion";
            // 
            // grbTerminalInfo
            // 
            this.grbTerminalInfo.Controls.Add(this.label11);
            this.grbTerminalInfo.Controls.Add(this.chkPollingStatus);
            this.grbTerminalInfo.Controls.Add(this.txtEndTID);
            this.grbTerminalInfo.Controls.Add(this.txtStartTID);
            this.grbTerminalInfo.Controls.Add(this.txtPollingTime);
            this.grbTerminalInfo.Controls.Add(this.label1);
            this.grbTerminalInfo.Controls.Add(this.label3);
            this.grbTerminalInfo.Location = new System.Drawing.Point(12, 12);
            this.grbTerminalInfo.Name = "grbTerminalInfo";
            this.grbTerminalInfo.Size = new System.Drawing.Size(317, 114);
            this.grbTerminalInfo.TabIndex = 0;
            this.grbTerminalInfo.TabStop = false;
            this.grbTerminalInfo.Text = "Terminal Infomation";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(202, 38);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(14, 12);
            this.label11.TabIndex = 0;
            this.label11.Text = "~";
            // 
            // chkPollingStatus
            // 
            this.chkPollingStatus.AutoSize = true;
            this.chkPollingStatus.Location = new System.Drawing.Point(17, 89);
            this.chkPollingStatus.Name = "chkPollingStatus";
            this.chkPollingStatus.Size = new System.Drawing.Size(172, 16);
            this.chkPollingStatus.TabIndex = 4;
            this.chkPollingStatus.Text = "Change connection status";
            this.chkPollingStatus.UseVisualStyleBackColor = true;
            // 
            // txtEndTID
            // 
            this.txtEndTID.Location = new System.Drawing.Point(220, 34);
            this.txtEndTID.MaxLength = 3;
            this.txtEndTID.Name = "txtEndTID";
            this.txtEndTID.Size = new System.Drawing.Size(50, 21);
            this.txtEndTID.TabIndex = 2;
            this.txtEndTID.Text = "1";
            this.txtEndTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEndTID.TextChanged += new System.EventHandler(this.txtTerminalID_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(30, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 12);
            this.label7.TabIndex = 0;
            this.label7.Text = "Auth Time (sec)";
            // 
            // txtAuthTime
            // 
            this.txtAuthTime.Location = new System.Drawing.Point(147, 26);
            this.txtAuthTime.Name = "txtAuthTime";
            this.txtAuthTime.Size = new System.Drawing.Size(100, 21);
            this.txtAuthTime.TabIndex = 7;
            this.txtAuthTime.Text = "5";
            this.txtAuthTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // grbAuthInfo
            // 
            this.grbAuthInfo.Controls.Add(this.lblFPCount);
            this.grbAuthInfo.Controls.Add(this.btnFPFile);
            this.grbAuthInfo.Controls.Add(this.panel2);
            this.grbAuthInfo.Controls.Add(this.panel1);
            this.grbAuthInfo.Controls.Add(this.btnAuthStop);
            this.grbAuthInfo.Controls.Add(this.btnAuthStart);
            this.grbAuthInfo.Controls.Add(this.txtAuthTime);
            this.grbAuthInfo.Controls.Add(this.label8);
            this.grbAuthInfo.Controls.Add(this.label4);
            this.grbAuthInfo.Controls.Add(this.label7);
            this.grbAuthInfo.Enabled = false;
            this.grbAuthInfo.Location = new System.Drawing.Point(12, 132);
            this.grbAuthInfo.Name = "grbAuthInfo";
            this.grbAuthInfo.Size = new System.Drawing.Size(584, 119);
            this.grbAuthInfo.TabIndex = 0;
            this.grbAuthInfo.TabStop = false;
            this.grbAuthInfo.Text = "Authentication Infomation";
            // 
            // lblFPCount
            // 
            this.lblFPCount.AutoSize = true;
            this.lblFPCount.Location = new System.Drawing.Point(402, 90);
            this.lblFPCount.Name = "lblFPCount";
            this.lblFPCount.Size = new System.Drawing.Size(69, 12);
            this.lblFPCount.TabIndex = 0;
            this.lblFPCount.Text = "[FP Count]";
            // 
            // btnFPFile
            // 
            this.btnFPFile.Location = new System.Drawing.Point(404, 60);
            this.btnFPFile.Name = "btnFPFile";
            this.btnFPFile.Size = new System.Drawing.Size(75, 23);
            this.btnFPFile.TabIndex = 17;
            this.btnFPFile.Text = "FP File";
            this.btnFPFile.UseVisualStyleBackColor = true;
            this.btnFPFile.Click += new System.EventHandler(this.btnFPFile_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdbN);
            this.panel2.Controls.Add(this.rdbS);
            this.panel2.Location = new System.Drawing.Point(167, 83);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 26);
            this.panel2.TabIndex = 7;
            // 
            // rdbN
            // 
            this.rdbN.AutoSize = true;
            this.rdbN.Location = new System.Drawing.Point(104, 5);
            this.rdbN.Name = "rdbN";
            this.rdbN.Size = new System.Drawing.Size(69, 16);
            this.rdbN.TabIndex = 11;
            this.rdbN.Text = "Network";
            this.rdbN.UseVisualStyleBackColor = true;
            // 
            // rdbS
            // 
            this.rdbS.AutoSize = true;
            this.rdbS.Checked = true;
            this.rdbS.Location = new System.Drawing.Point(7, 5);
            this.rdbS.Name = "rdbS";
            this.rdbS.Size = new System.Drawing.Size(91, 16);
            this.rdbS.TabIndex = 10;
            this.rdbS.TabStop = true;
            this.rdbS.Text = "Stand Alone";
            this.rdbS.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbFP);
            this.panel1.Controls.Add(this.rdbCard);
            this.panel1.Location = new System.Drawing.Point(167, 55);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 26);
            this.panel1.TabIndex = 6;
            // 
            // rdbFP
            // 
            this.rdbFP.AutoSize = true;
            this.rdbFP.Checked = true;
            this.rdbFP.Location = new System.Drawing.Point(7, 5);
            this.rdbFP.Name = "rdbFP";
            this.rdbFP.Size = new System.Drawing.Size(38, 16);
            this.rdbFP.TabIndex = 8;
            this.rdbFP.TabStop = true;
            this.rdbFP.Text = "FP";
            this.rdbFP.UseVisualStyleBackColor = true;
            this.rdbFP.CheckedChanged += new System.EventHandler(this.rdbFP_CheckedChanged);
            // 
            // rdbCard
            // 
            this.rdbCard.AutoSize = true;
            this.rdbCard.Location = new System.Drawing.Point(54, 5);
            this.rdbCard.Name = "rdbCard";
            this.rdbCard.Size = new System.Drawing.Size(50, 16);
            this.rdbCard.TabIndex = 9;
            this.rdbCard.Text = "Card";
            this.rdbCard.UseVisualStyleBackColor = true;
            // 
            // btnAuthStop
            // 
            this.btnAuthStop.Location = new System.Drawing.Point(404, 26);
            this.btnAuthStop.Name = "btnAuthStop";
            this.btnAuthStop.Size = new System.Drawing.Size(75, 23);
            this.btnAuthStop.TabIndex = 16;
            this.btnAuthStop.Text = "Auth Stop";
            this.btnAuthStop.UseVisualStyleBackColor = true;
            this.btnAuthStop.Click += new System.EventHandler(this.btnAuthStop_Click);
            // 
            // btnAuthStart
            // 
            this.btnAuthStart.Location = new System.Drawing.Point(323, 26);
            this.btnAuthStart.Name = "btnAuthStart";
            this.btnAuthStart.Size = new System.Drawing.Size(75, 23);
            this.btnAuthStart.TabIndex = 15;
            this.btnAuthStart.Text = "Auth Start";
            this.btnAuthStart.UseVisualStyleBackColor = true;
            this.btnAuthStart.Click += new System.EventHandler(this.btnAuthStart_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(30, 90);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "Authentication Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "Authentication Mode";
            // 
            // timer_poll
            // 
            this.timer_poll.Interval = 1000;
            this.timer_poll.Tick += new System.EventHandler(this.timer_poll_Tick);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(615, 124);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 33);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // timer_auth
            // 
            this.timer_auth.Interval = 1000;
            this.timer_auth.Tick += new System.EventHandler(this.timer_auth_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(15, 548);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(109, 12);
            this.lblStatus.TabIndex = 10;
            this.lblStatus.Text = "[Status Message]";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(706, 250);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(62, 23);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage2);
            this.tabControl2.Controls.Add(this.tabPage1);
            this.tabControl2.Location = new System.Drawing.Point(781, 22);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(291, 528);
            this.tabControl2.TabIndex = 19;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.cbbTID);
            this.tabPage2.Controls.Add(this.label24);
            this.tabPage2.Controls.Add(this.groupBox8);
            this.tabPage2.Controls.Add(this.groupBox7);
            this.tabPage2.Controls.Add(this.groupBox5);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(283, 502);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Standard";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // cbbTID
            // 
            this.cbbTID.FormattingEnabled = true;
            this.cbbTID.Location = new System.Drawing.Point(66, 13);
            this.cbbTID.Name = "cbbTID";
            this.cbbTID.Size = new System.Drawing.Size(121, 20);
            this.cbbTID.TabIndex = 3;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(26, 16);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(24, 12);
            this.label24.TabIndex = 0;
            this.label24.Text = "TID";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.btn_ReqMealData);
            this.groupBox7.Location = new System.Drawing.Point(6, 189);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(271, 49);
            this.groupBox7.TabIndex = 2;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "CMD_REQUEST_MEAL_DATA";
            // 
            // btn_ReqMealData
            // 
            this.btn_ReqMealData.Location = new System.Drawing.Point(177, 20);
            this.btn_ReqMealData.Name = "btn_ReqMealData";
            this.btn_ReqMealData.Size = new System.Drawing.Size(75, 23);
            this.btn_ReqMealData.TabIndex = 0;
            this.btn_ReqMealData.Text = "Send";
            this.btn_ReqMealData.UseVisualStyleBackColor = true;
            this.btn_ReqMealData.Click += new System.EventHandler(this.btn_ReqMealData_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnSendStatus);
            this.groupBox5.Location = new System.Drawing.Point(6, 40);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(271, 51);
            this.groupBox5.TabIndex = 2;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "CMD_REQUEST_STATUS";
            // 
            // btnSendStatus
            // 
            this.btnSendStatus.Location = new System.Drawing.Point(177, 20);
            this.btnSendStatus.Name = "btnSendStatus";
            this.btnSendStatus.Size = new System.Drawing.Size(75, 23);
            this.btnSendStatus.TabIndex = 0;
            this.btnSendStatus.Text = "Send";
            this.btnSendStatus.UseVisualStyleBackColor = true;
            this.btnSendStatus.Click += new System.EventHandler(this.btnSendStatus_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.AutoScroll = true;
            this.tabPage1.Controls.Add(this.groupBox6);
            this.tabPage1.Controls.Add(this.groupBox4);
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(283, 502);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Russia Keybox";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btnKeybox_confirmKey);
            this.groupBox6.Controls.Add(this.txtKeybox_confirmRFID);
            this.groupBox6.Controls.Add(this.txtKeybox_confirmKey);
            this.groupBox6.Controls.Add(this.txtKeybox_confirmUID);
            this.groupBox6.Controls.Add(this.label23);
            this.groupBox6.Controls.Add(this.txtKeybox_confirmTID);
            this.groupBox6.Controls.Add(this.label22);
            this.groupBox6.Controls.Add(this.label20);
            this.groupBox6.Controls.Add(this.label21);
            this.groupBox6.Location = new System.Drawing.Point(6, 519);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(253, 135);
            this.groupBox6.TabIndex = 3;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "CMD_CONFIRM_KEY_USE";
            // 
            // btnKeybox_confirmKey
            // 
            this.btnKeybox_confirmKey.Location = new System.Drawing.Point(187, 20);
            this.btnKeybox_confirmKey.Name = "btnKeybox_confirmKey";
            this.btnKeybox_confirmKey.Size = new System.Drawing.Size(62, 23);
            this.btnKeybox_confirmKey.TabIndex = 18;
            this.btnKeybox_confirmKey.Text = "Send";
            this.btnKeybox_confirmKey.UseVisualStyleBackColor = true;
            this.btnKeybox_confirmKey.Click += new System.EventHandler(this.btnKeybox_confirmKey_Click);
            // 
            // txtKeybox_confirmRFID
            // 
            this.txtKeybox_confirmRFID.Location = new System.Drawing.Point(85, 101);
            this.txtKeybox_confirmRFID.MaxLength = 10;
            this.txtKeybox_confirmRFID.Name = "txtKeybox_confirmRFID";
            this.txtKeybox_confirmRFID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_confirmRFID.TabIndex = 0;
            this.txtKeybox_confirmRFID.Text = "1111111111";
            this.txtKeybox_confirmRFID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_confirmKey
            // 
            this.txtKeybox_confirmKey.Location = new System.Drawing.Point(85, 74);
            this.txtKeybox_confirmKey.MaxLength = 5;
            this.txtKeybox_confirmKey.Name = "txtKeybox_confirmKey";
            this.txtKeybox_confirmKey.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_confirmKey.TabIndex = 0;
            this.txtKeybox_confirmKey.Text = "1";
            this.txtKeybox_confirmKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_confirmUID
            // 
            this.txtKeybox_confirmUID.Location = new System.Drawing.Point(85, 47);
            this.txtKeybox_confirmUID.MaxLength = 5;
            this.txtKeybox_confirmUID.Name = "txtKeybox_confirmUID";
            this.txtKeybox_confirmUID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_confirmUID.TabIndex = 0;
            this.txtKeybox_confirmUID.Text = "1";
            this.txtKeybox_confirmUID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(9, 105);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(31, 12);
            this.label23.TabIndex = 1;
            this.label23.Text = "RFID";
            // 
            // txtKeybox_confirmTID
            // 
            this.txtKeybox_confirmTID.Location = new System.Drawing.Point(85, 20);
            this.txtKeybox_confirmTID.Name = "txtKeybox_confirmTID";
            this.txtKeybox_confirmTID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_confirmTID.TabIndex = 0;
            this.txtKeybox_confirmTID.Text = "1";
            this.txtKeybox_confirmTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(9, 78);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(27, 12);
            this.label22.TabIndex = 1;
            this.label22.Text = "Key";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(9, 24);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(55, 12);
            this.label20.TabIndex = 1;
            this.label20.Text = "Terminal";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(9, 51);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(24, 12);
            this.label21.TabIndex = 1;
            this.label21.Text = "UID";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnReqKeyInfo);
            this.groupBox4.Controls.Add(this.txtKeybox_reqKeyUID);
            this.groupBox4.Controls.Add(this.txtKeybox_reqKeyTID);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Location = new System.Drawing.Point(6, 436);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(253, 77);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "REQUEST_KEY_INFO";
            // 
            // btnReqKeyInfo
            // 
            this.btnReqKeyInfo.Location = new System.Drawing.Point(187, 20);
            this.btnReqKeyInfo.Name = "btnReqKeyInfo";
            this.btnReqKeyInfo.Size = new System.Drawing.Size(62, 23);
            this.btnReqKeyInfo.TabIndex = 18;
            this.btnReqKeyInfo.Text = "Send";
            this.btnReqKeyInfo.UseVisualStyleBackColor = true;
            this.btnReqKeyInfo.Click += new System.EventHandler(this.btnReqKeyInfo_Click);
            // 
            // txtKeybox_reqKeyUID
            // 
            this.txtKeybox_reqKeyUID.Location = new System.Drawing.Point(85, 47);
            this.txtKeybox_reqKeyUID.MaxLength = 5;
            this.txtKeybox_reqKeyUID.Name = "txtKeybox_reqKeyUID";
            this.txtKeybox_reqKeyUID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_reqKeyUID.TabIndex = 0;
            this.txtKeybox_reqKeyUID.Text = "1";
            this.txtKeybox_reqKeyUID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_reqKeyTID
            // 
            this.txtKeybox_reqKeyTID.Location = new System.Drawing.Point(85, 20);
            this.txtKeybox_reqKeyTID.Name = "txtKeybox_reqKeyTID";
            this.txtKeybox_reqKeyTID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_reqKeyTID.TabIndex = 0;
            this.txtKeybox_reqKeyTID.Text = "1";
            this.txtKeybox_reqKeyTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(9, 24);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(55, 12);
            this.label19.TabIndex = 1;
            this.label19.Text = "Terminal";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(9, 51);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(24, 12);
            this.label17.TabIndex = 1;
            this.label17.Text = "UID";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cbbKeybox_alarm);
            this.groupBox3.Controls.Add(this.btnSendKeyAlarm);
            this.groupBox3.Controls.Add(this.txtKeybox_alarmTID);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Location = new System.Drawing.Point(6, 352);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(253, 78);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "NOTIFY_KEYBOX_ALARM";
            // 
            // cbbKeybox_alarm
            // 
            this.cbbKeybox_alarm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbKeybox_alarm.FormattingEnabled = true;
            this.cbbKeybox_alarm.Location = new System.Drawing.Point(11, 47);
            this.cbbKeybox_alarm.Name = "cbbKeybox_alarm";
            this.cbbKeybox_alarm.Size = new System.Drawing.Size(174, 20);
            this.cbbKeybox_alarm.TabIndex = 0;
            // 
            // btnSendKeyAlarm
            // 
            this.btnSendKeyAlarm.Location = new System.Drawing.Point(187, 20);
            this.btnSendKeyAlarm.Name = "btnSendKeyAlarm";
            this.btnSendKeyAlarm.Size = new System.Drawing.Size(62, 23);
            this.btnSendKeyAlarm.TabIndex = 18;
            this.btnSendKeyAlarm.Text = "Send";
            this.btnSendKeyAlarm.UseVisualStyleBackColor = true;
            this.btnSendKeyAlarm.Click += new System.EventHandler(this.btnSendKeyAlarm_Click);
            // 
            // txtKeybox_alarmTID
            // 
            this.txtKeybox_alarmTID.Location = new System.Drawing.Point(85, 20);
            this.txtKeybox_alarmTID.Name = "txtKeybox_alarmTID";
            this.txtKeybox_alarmTID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_alarmTID.TabIndex = 0;
            this.txtKeybox_alarmTID.Text = "1";
            this.txtKeybox_alarmTID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(9, 24);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(55, 12);
            this.label18.TabIndex = 1;
            this.label18.Text = "Terminal";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkKeybox_eventKeyStatus);
            this.groupBox2.Controls.Add(this.btnKeybox_sendKeyEvent);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtKeybox_RFID);
            this.groupBox2.Controls.Add(this.txtKeybox_Key);
            this.groupBox2.Controls.Add(this.txtKeybox_CPF);
            this.groupBox2.Controls.Add(this.txtKeybox_TID);
            this.groupBox2.Controls.Add(this.txtKeybox_MC);
            this.groupBox2.Location = new System.Drawing.Point(6, 164);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(253, 182);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "CMD_NOTIFY_KEYBOX_STATUS";
            // 
            // chkKeybox_eventKeyStatus
            // 
            this.chkKeybox_eventKeyStatus.AutoSize = true;
            this.chkKeybox_eventKeyStatus.Location = new System.Drawing.Point(11, 156);
            this.chkKeybox_eventKeyStatus.Name = "chkKeybox_eventKeyStatus";
            this.chkKeybox_eventKeyStatus.Size = new System.Drawing.Size(85, 16);
            this.chkKeybox_eventKeyStatus.TabIndex = 2;
            this.chkKeybox_eventKeyStatus.Text = "Key Status";
            this.chkKeybox_eventKeyStatus.UseVisualStyleBackColor = true;
            // 
            // btnKeybox_sendKeyEvent
            // 
            this.btnKeybox_sendKeyEvent.Location = new System.Drawing.Point(187, 20);
            this.btnKeybox_sendKeyEvent.Name = "btnKeybox_sendKeyEvent";
            this.btnKeybox_sendKeyEvent.Size = new System.Drawing.Size(62, 23);
            this.btnKeybox_sendKeyEvent.TabIndex = 18;
            this.btnKeybox_sendKeyEvent.Text = "Send";
            this.btnKeybox_sendKeyEvent.UseVisualStyleBackColor = true;
            this.btnKeybox_sendKeyEvent.Click += new System.EventHandler(this.btnKeybox_sendKeyEvent_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(9, 133);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(31, 12);
            this.label14.TabIndex = 1;
            this.label14.Text = "RFID";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(9, 106);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(27, 12);
            this.label15.TabIndex = 1;
            this.label15.Text = "Key";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(9, 79);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(29, 12);
            this.label13.TabIndex = 1;
            this.label13.Text = "CPF";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(9, 25);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(55, 12);
            this.label16.TabIndex = 1;
            this.label16.Text = "Terminal";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 52);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(25, 12);
            this.label12.TabIndex = 1;
            this.label12.Text = "MC";
            // 
            // txtKeybox_RFID
            // 
            this.txtKeybox_RFID.Location = new System.Drawing.Point(85, 129);
            this.txtKeybox_RFID.MaxLength = 10;
            this.txtKeybox_RFID.Name = "txtKeybox_RFID";
            this.txtKeybox_RFID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_RFID.TabIndex = 0;
            this.txtKeybox_RFID.Text = "1234567890";
            this.txtKeybox_RFID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_Key
            // 
            this.txtKeybox_Key.Location = new System.Drawing.Point(85, 102);
            this.txtKeybox_Key.Name = "txtKeybox_Key";
            this.txtKeybox_Key.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_Key.TabIndex = 0;
            this.txtKeybox_Key.Text = "1";
            this.txtKeybox_Key.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_CPF
            // 
            this.txtKeybox_CPF.Location = new System.Drawing.Point(85, 75);
            this.txtKeybox_CPF.Name = "txtKeybox_CPF";
            this.txtKeybox_CPF.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_CPF.TabIndex = 0;
            this.txtKeybox_CPF.Text = "1";
            this.txtKeybox_CPF.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_TID
            // 
            this.txtKeybox_TID.Location = new System.Drawing.Point(85, 21);
            this.txtKeybox_TID.Name = "txtKeybox_TID";
            this.txtKeybox_TID.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_TID.TabIndex = 0;
            this.txtKeybox_TID.Text = "1";
            this.txtKeybox_TID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtKeybox_MC
            // 
            this.txtKeybox_MC.Location = new System.Drawing.Point(85, 48);
            this.txtKeybox_MC.Name = "txtKeybox_MC";
            this.txtKeybox_MC.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_MC.TabIndex = 0;
            this.txtKeybox_MC.Text = "1";
            this.txtKeybox_MC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkKeybox_keyStatus);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtKeybox_keyCount);
            this.groupBox1.Location = new System.Drawing.Point(6, 83);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(253, 75);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CMD_REQUEST_KEYBOX_STATUS";
            // 
            // chkKeybox_keyStatus
            // 
            this.chkKeybox_keyStatus.AutoSize = true;
            this.chkKeybox_keyStatus.Location = new System.Drawing.Point(9, 51);
            this.chkKeybox_keyStatus.Name = "chkKeybox_keyStatus";
            this.chkKeybox_keyStatus.Size = new System.Drawing.Size(85, 16);
            this.chkKeybox_keyStatus.TabIndex = 2;
            this.chkKeybox_keyStatus.Text = "Key Status";
            this.chkKeybox_keyStatus.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "Key Count";
            // 
            // txtKeybox_keyCount
            // 
            this.txtKeybox_keyCount.Location = new System.Drawing.Point(85, 22);
            this.txtKeybox_keyCount.Name = "txtKeybox_keyCount";
            this.txtKeybox_keyCount.Size = new System.Drawing.Size(100, 21);
            this.txtKeybox_keyCount.TabIndex = 0;
            this.txtKeybox_keyCount.Text = "5";
            this.txtKeybox_keyCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnListClear
            // 
            this.btnListClear.Location = new System.Drawing.Point(642, 250);
            this.btnListClear.Name = "btnListClear";
            this.btnListClear.Size = new System.Drawing.Size(62, 23);
            this.btnListClear.TabIndex = 18;
            this.btnListClear.Text = "&Clear";
            this.btnListClear.UseVisualStyleBackColor = true;
            this.btnListClear.Click += new System.EventHandler(this.btnListClear_Click);
            // 
            // btnTimeset
            // 
            this.btnTimeset.Location = new System.Drawing.Point(177, 15);
            this.btnTimeset.Name = "btnTimeset";
            this.btnTimeset.Size = new System.Drawing.Size(75, 23);
            this.btnTimeset.TabIndex = 4;
            this.btnTimeset.Text = "Send";
            this.btnTimeset.UseVisualStyleBackColor = true;
            this.btnTimeset.Click += new System.EventHandler(this.btnTimeset_Click);
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btnTimeset);
            this.groupBox8.Location = new System.Drawing.Point(6, 97);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(271, 49);
            this.groupBox8.TabIndex = 2;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "CMD_SEND_TIMEREQUIRE";
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1083, 562);
            this.Controls.Add(this.tabControl2);
            this.Controls.Add(this.btnListClear);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grbAuthInfo);
            this.Controls.Add(this.grbTerminalInfo);
            this.Controls.Add(this.grbServerInfo);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Server Stress Test Tool";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tab_info.ResumeLayout(false);
            this.tab_speed.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tab_error.ResumeLayout(false);
            this.grbServerInfo.ResumeLayout(false);
            this.grbServerInfo.PerformLayout();
            this.grbTerminalInfo.ResumeLayout(false);
            this.grbTerminalInfo.PerformLayout();
            this.grbAuthInfo.ResumeLayout(false);
            this.grbAuthInfo.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.TextBox txtStartTID;
        private System.Windows.Forms.TextBox txtPollingTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private ListViewEx lsvInfo;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_info;
        private System.Windows.Forms.TabPage tab_error;
        private System.Windows.Forms.ListBox lsbError;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox grbServerInfo;
        private System.Windows.Forms.GroupBox grbTerminalInfo;
        private System.Windows.Forms.TextBox txtAuthTime;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox grbAuthInfo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.RadioButton rdbN;
        private System.Windows.Forms.RadioButton rdbS;
        private System.Windows.Forms.Timer timer_poll;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAuthStart;
        private System.Windows.Forms.Timer timer_auth;
        private System.Windows.Forms.Button btnAuthStop;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbFP;
        private System.Windows.Forms.RadioButton rdbCard;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnFPFile;
        private System.Windows.Forms.TabPage tab_speed;        
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblAveTime;
        private System.Windows.Forms.Label lblResTime;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.CheckBox chkPollingStatus;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblFPCount;
        private System.Windows.Forms.TextBox txtEndTID;
        private System.Windows.Forms.Label label11;
        private FlowChart flowChart1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkKeybox_keyStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtKeybox_keyCount;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkKeybox_eventKeyStatus;
        private System.Windows.Forms.Button btnKeybox_sendKeyEvent;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtKeybox_RFID;
        private System.Windows.Forms.TextBox txtKeybox_CPF;
        private System.Windows.Forms.TextBox txtKeybox_MC;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtKeybox_Key;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtKeybox_TID;
        private System.Windows.Forms.Button btnListClear;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cbbKeybox_alarm;
        private System.Windows.Forms.Button btnSendKeyAlarm;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnReqKeyInfo;
        private System.Windows.Forms.TextBox txtKeybox_reqKeyUID;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtKeybox_reqKeyTID;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtKeybox_alarmTID;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnKeybox_confirmKey;
        private System.Windows.Forms.TextBox txtKeybox_confirmRFID;
        private System.Windows.Forms.TextBox txtKeybox_confirmKey;
        private System.Windows.Forms.TextBox txtKeybox_confirmUID;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtKeybox_confirmTID;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Button btnSendStatus;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Button btn_ReqMealData;
        private System.Windows.Forms.ComboBox cbbTID;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Button btnTimeset;
        private System.Windows.Forms.GroupBox groupBox8;
    }
}

