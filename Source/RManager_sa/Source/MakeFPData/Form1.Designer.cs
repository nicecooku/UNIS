namespace MakeFPData
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnFind = new System.Windows.Forms.Button();
            this.lsvFileData = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblPath = new System.Windows.Forms.Label();
            this.chkAutoSync = new System.Windows.Forms.CheckBox();
            this.btnImportDB = new System.Windows.Forms.Button();
            this.btnExportDB = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblExPanel = new System.Windows.Forms.Label();
            this.txtAuthIP = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAuthPort = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAuthReConn = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtDBPwd = new System.Windows.Forms.TextBox();
            this.txtDBID = new System.Windows.Forms.TextBox();
            this.txtODBC = new System.Windows.Forms.TextBox();
            this.txtDBPort = new System.Windows.Forms.TextBox();
            this.btnDBReConn = new System.Windows.Forms.Button();
            this.txtDBIP = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.chkCreateUser = new System.Windows.Forms.CheckBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lsbLog = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkAutoID = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtAutoCreateCount = new System.Windows.Forms.TextBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.chkAutoCreateFP = new System.Windows.Forms.CheckBox();
            this.grbDBtoFile = new System.Windows.Forms.GroupBox();
            this.btnSearchDB = new System.Windows.Forms.Button();
            this.lsvDBData = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblTStatus = new System.Windows.Forms.Label();
            this.progressBar3 = new System.Windows.Forms.ProgressBar();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnStopTerminal = new System.Windows.Forms.Button();
            this.btnAddTerminal = new System.Windows.Forms.Button();
            this.txtTID_End = new System.Windows.Forms.TextBox();
            this.txtTID_Start = new System.Windows.Forms.TextBox();
            this.rdbUNISv3 = new System.Windows.Forms.RadioButton();
            this.rdbUNISv4 = new System.Windows.Forms.RadioButton();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.rdbFA = new System.Windows.Forms.RadioButton();
            this.rdbFP = new System.Windows.Forms.RadioButton();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtPwd = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.btnPwd = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.grbDBtoFile.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(46, 46);
            this.txtPath.Name = "txtPath";
            this.txtPath.ReadOnly = true;
            this.txtPath.Size = new System.Drawing.Size(200, 21);
            this.txtPath.TabIndex = 0;
            // 
            // btnFind
            // 
            this.btnFind.Location = new System.Drawing.Point(253, 45);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(75, 23);
            this.btnFind.TabIndex = 1;
            this.btnFind.Text = "Find";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lsvFileData
            // 
            this.lsvFileData.CheckBoxes = true;
            this.lsvFileData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lsvFileData.FullRowSelect = true;
            this.lsvFileData.GridLines = true;
            this.lsvFileData.Location = new System.Drawing.Point(10, 74);
            this.lsvFileData.Name = "lsvFileData";
            this.lsvFileData.Size = new System.Drawing.Size(318, 293);
            this.lsvFileData.TabIndex = 2;
            this.lsvFileData.UseCompatibleStateImageBehavior = false;
            this.lsvFileData.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "UID";
            this.columnHeader1.Width = 108;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "FPNo";
            this.columnHeader2.Width = 48;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "File";
            this.columnHeader3.Width = 104;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Status";
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(10, 50);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(30, 12);
            this.lblPath.TabIndex = 3;
            this.lblPath.Text = "Path";
            // 
            // chkAutoSync
            // 
            this.chkAutoSync.AutoSize = true;
            this.chkAutoSync.Location = new System.Drawing.Point(13, 412);
            this.chkAutoSync.Name = "chkAutoSync";
            this.chkAutoSync.Size = new System.Drawing.Size(269, 16);
            this.chkAutoSync.TabIndex = 4;
            this.chkAutoSync.Text = "Automatically upload log data from terminal";
            this.chkAutoSync.UseVisualStyleBackColor = true;
            // 
            // btnImportDB
            // 
            this.btnImportDB.Location = new System.Drawing.Point(10, 482);
            this.btnImportDB.Name = "btnImportDB";
            this.btnImportDB.Size = new System.Drawing.Size(318, 40);
            this.btnImportDB.TabIndex = 5;
            this.btnImportDB.Text = "File -> DB";
            this.btnImportDB.UseVisualStyleBackColor = true;
            this.btnImportDB.Click += new System.EventHandler(this.btnImportDB_Click);
            // 
            // btnExportDB
            // 
            this.btnExportDB.Location = new System.Drawing.Point(6, 482);
            this.btnExportDB.Name = "btnExportDB";
            this.btnExportDB.Size = new System.Drawing.Size(318, 40);
            this.btnExportDB.TabIndex = 5;
            this.btnExportDB.Text = "DB -> File";
            this.btnExportDB.UseVisualStyleBackColor = true;
            this.btnExportDB.Click += new System.EventHandler(this.btnExportDB_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 675);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1007, 12);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "[Status]";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExPanel
            // 
            this.lblExPanel.BackColor = System.Drawing.SystemColors.Control;
            this.lblExPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblExPanel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblExPanel.Location = new System.Drawing.Point(1007, 0);
            this.lblExPanel.Name = "lblExPanel";
            this.lblExPanel.Size = new System.Drawing.Size(20, 687);
            this.lblExPanel.TabIndex = 7;
            this.lblExPanel.Text = ">>";
            this.lblExPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExPanel.Click += new System.EventHandler(this.lblExPanel_Click);
            this.lblExPanel.MouseEnter += new System.EventHandler(this.lblExPanel_MouseEnter);
            this.lblExPanel.MouseLeave += new System.EventHandler(this.lblExPanel_MouseLeave);
            // 
            // txtAuthIP
            // 
            this.txtAuthIP.Location = new System.Drawing.Point(79, 24);
            this.txtAuthIP.Name = "txtAuthIP";
            this.txtAuthIP.Size = new System.Drawing.Size(126, 21);
            this.txtAuthIP.TabIndex = 8;
            this.txtAuthIP.Text = "127.0.0.1";
            this.txtAuthIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtAuthPort);
            this.groupBox1.Controls.Add(this.txtAuthIP);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnAuthReConn);
            this.groupBox1.Location = new System.Drawing.Point(713, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(298, 87);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Auth Server";
            // 
            // txtAuthPort
            // 
            this.txtAuthPort.Location = new System.Drawing.Point(79, 51);
            this.txtAuthPort.Name = "txtAuthPort";
            this.txtAuthPort.Size = new System.Drawing.Size(126, 21);
            this.txtAuthPort.TabIndex = 8;
            this.txtAuthPort.Text = "9871";
            this.txtAuthPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(27, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "Port";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 12);
            this.label3.TabIndex = 3;
            this.label3.Text = "IP";
            // 
            // btnAuthReConn
            // 
            this.btnAuthReConn.Location = new System.Drawing.Point(211, 24);
            this.btnAuthReConn.Name = "btnAuthReConn";
            this.btnAuthReConn.Size = new System.Drawing.Size(68, 23);
            this.btnAuthReConn.TabIndex = 5;
            this.btnAuthReConn.Text = "Reconn";
            this.btnAuthReConn.UseVisualStyleBackColor = true;
            this.btnAuthReConn.Click += new System.EventHandler(this.btnAuthReConn_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtDBPwd);
            this.groupBox2.Controls.Add(this.txtDBID);
            this.groupBox2.Controls.Add(this.txtODBC);
            this.groupBox2.Controls.Add(this.txtDBPort);
            this.groupBox2.Controls.Add(this.btnDBReConn);
            this.groupBox2.Controls.Add(this.txtDBIP);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(713, 114);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(298, 175);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DB Server";
            // 
            // txtDBPwd
            // 
            this.txtDBPwd.Location = new System.Drawing.Point(79, 132);
            this.txtDBPwd.Name = "txtDBPwd";
            this.txtDBPwd.PasswordChar = '*';
            this.txtDBPwd.Size = new System.Drawing.Size(126, 21);
            this.txtDBPwd.TabIndex = 8;
            this.txtDBPwd.Text = "unisamho";
            this.txtDBPwd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDBID
            // 
            this.txtDBID.Location = new System.Drawing.Point(79, 105);
            this.txtDBID.Name = "txtDBID";
            this.txtDBID.Size = new System.Drawing.Size(126, 21);
            this.txtDBID.TabIndex = 8;
            this.txtDBID.Text = "unisuser";
            this.txtDBID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtODBC
            // 
            this.txtODBC.Location = new System.Drawing.Point(79, 78);
            this.txtODBC.Name = "txtODBC";
            this.txtODBC.Size = new System.Drawing.Size(126, 21);
            this.txtODBC.TabIndex = 8;
            this.txtODBC.Text = "UNIS";
            this.txtODBC.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDBPort
            // 
            this.txtDBPort.Location = new System.Drawing.Point(79, 51);
            this.txtDBPort.Name = "txtDBPort";
            this.txtDBPort.Size = new System.Drawing.Size(126, 21);
            this.txtDBPort.TabIndex = 8;
            this.txtDBPort.Text = "9872";
            this.txtDBPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnDBReConn
            // 
            this.btnDBReConn.Location = new System.Drawing.Point(211, 24);
            this.btnDBReConn.Name = "btnDBReConn";
            this.btnDBReConn.Size = new System.Drawing.Size(68, 23);
            this.btnDBReConn.TabIndex = 5;
            this.btnDBReConn.Text = "Reconn";
            this.btnDBReConn.UseVisualStyleBackColor = true;
            this.btnDBReConn.Click += new System.EventHandler(this.btnDBReConn_Click);
            // 
            // txtDBIP
            // 
            this.txtDBIP.Location = new System.Drawing.Point(79, 24);
            this.txtDBIP.Name = "txtDBIP";
            this.txtDBIP.Size = new System.Drawing.Size(126, 21);
            this.txtDBIP.TabIndex = 8;
            this.txtDBIP.Text = "127.0.0.1";
            this.txtDBIP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 12);
            this.label9.TabIndex = 3;
            this.label9.Text = "Password";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 109);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(16, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "ID";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 82);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 12);
            this.label7.TabIndex = 3;
            this.label7.Text = "ODBC";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 12);
            this.label6.TabIndex = 3;
            this.label6.Text = "Port";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(16, 12);
            this.label5.TabIndex = 3;
            this.label5.Text = "IP";
            // 
            // chkCreateUser
            // 
            this.chkCreateUser.AutoSize = true;
            this.chkCreateUser.Checked = true;
            this.chkCreateUser.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCreateUser.Location = new System.Drawing.Point(12, 390);
            this.chkCreateUser.Name = "chkCreateUser";
            this.chkCreateUser.Size = new System.Drawing.Size(252, 16);
            this.chkCreateUser.TabIndex = 4;
            this.chkCreateUser.Text = "해당된 아이디 사용자 없을 경우 자동 생성";
            this.chkCreateUser.UseVisualStyleBackColor = true;
            this.chkCreateUser.Visible = false;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(10, 368);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(318, 16);
            this.progressBar1.TabIndex = 10;
            // 
            // lsbLog
            // 
            this.lsbLog.FormattingEnabled = true;
            this.lsbLog.ItemHeight = 12;
            this.lsbLog.Location = new System.Drawing.Point(713, 311);
            this.lsbLog.Name = "lsbLog";
            this.lsbLog.Size = new System.Drawing.Size(298, 184);
            this.lsbLog.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(715, 295);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "<Audit log>";
            // 
            // chkAutoID
            // 
            this.chkAutoID.AutoSize = true;
            this.chkAutoID.Location = new System.Drawing.Point(13, 434);
            this.chkAutoID.Name = "chkAutoID";
            this.chkAutoID.Size = new System.Drawing.Size(295, 16);
            this.chkAutoID.TabIndex = 4;
            this.chkAutoID.Text = "ID automatically generated (sequentially from 1)";
            this.chkAutoID.UseVisualStyleBackColor = true;
            this.chkAutoID.CheckedChanged += new System.EventHandler(this.chkAutoID_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblCount);
            this.groupBox3.Controls.Add(this.txtAutoCreateCount);
            this.groupBox3.Controls.Add(this.radioButton2);
            this.groupBox3.Controls.Add(this.radioButton1);
            this.groupBox3.Controls.Add(this.txtPath);
            this.groupBox3.Controls.Add(this.btnFind);
            this.groupBox3.Controls.Add(this.lsvFileData);
            this.groupBox3.Controls.Add(this.progressBar1);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.lblPath);
            this.groupBox3.Controls.Add(this.chkAutoSync);
            this.groupBox3.Controls.Add(this.chkAutoCreateFP);
            this.groupBox3.Controls.Add(this.chkAutoID);
            this.groupBox3.Controls.Add(this.chkCreateUser);
            this.groupBox3.Controls.Add(this.btnImportDB);
            this.groupBox3.Location = new System.Drawing.Point(12, 54);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(338, 534);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "File to DB";
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Enabled = false;
            this.lblCount.Location = new System.Drawing.Point(206, 458);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(46, 12);
            this.lblCount.TabIndex = 13;
            this.lblCount.Text = "Count :";
            // 
            // txtAutoCreateCount
            // 
            this.txtAutoCreateCount.Enabled = false;
            this.txtAutoCreateCount.Location = new System.Drawing.Point(257, 454);
            this.txtAutoCreateCount.Name = "txtAutoCreateCount";
            this.txtAutoCreateCount.Size = new System.Drawing.Size(67, 21);
            this.txtAutoCreateCount.TabIndex = 12;
            this.txtAutoCreateCount.Text = "0";
            this.txtAutoCreateCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(208, 21);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(107, 16);
            this.radioButton2.TabIndex = 11;
            this.radioButton2.Text = "[Random].min";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(58, 21);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(148, 16);
            this.radioButton1.TabIndex = 11;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "XXXXXXXX-XX-X.min";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "Format";
            // 
            // chkAutoCreateFP
            // 
            this.chkAutoCreateFP.AutoSize = true;
            this.chkAutoCreateFP.Enabled = false;
            this.chkAutoCreateFP.Location = new System.Drawing.Point(13, 456);
            this.chkAutoCreateFP.Name = "chkAutoCreateFP";
            this.chkAutoCreateFP.Size = new System.Drawing.Size(185, 16);
            this.chkAutoCreateFP.TabIndex = 4;
            this.chkAutoCreateFP.Text = "Add generated automatically";
            this.chkAutoCreateFP.UseVisualStyleBackColor = true;
            this.chkAutoCreateFP.CheckedChanged += new System.EventHandler(this.chkAutoCreateFP_CheckedChanged);
            // 
            // grbDBtoFile
            // 
            this.grbDBtoFile.Controls.Add(this.btnExportDB);
            this.grbDBtoFile.Controls.Add(this.btnSearchDB);
            this.grbDBtoFile.Controls.Add(this.lsvDBData);
            this.grbDBtoFile.Controls.Add(this.progressBar2);
            this.grbDBtoFile.Enabled = false;
            this.grbDBtoFile.Location = new System.Drawing.Point(356, 54);
            this.grbDBtoFile.Name = "grbDBtoFile";
            this.grbDBtoFile.Size = new System.Drawing.Size(338, 534);
            this.grbDBtoFile.TabIndex = 13;
            this.grbDBtoFile.TabStop = false;
            this.grbDBtoFile.Text = "DB to File";
            // 
            // btnSearchDB
            // 
            this.btnSearchDB.Location = new System.Drawing.Point(249, 19);
            this.btnSearchDB.Name = "btnSearchDB";
            this.btnSearchDB.Size = new System.Drawing.Size(75, 23);
            this.btnSearchDB.TabIndex = 1;
            this.btnSearchDB.Text = "Search";
            this.btnSearchDB.UseVisualStyleBackColor = true;
            this.btnSearchDB.Click += new System.EventHandler(this.btnSearchDB_Click);
            // 
            // lsvDBData
            // 
            this.lsvDBData.CheckBoxes = true;
            this.lsvDBData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.lsvDBData.FullRowSelect = true;
            this.lsvDBData.GridLines = true;
            this.lsvDBData.Location = new System.Drawing.Point(6, 48);
            this.lsvDBData.Name = "lsvDBData";
            this.lsvDBData.Size = new System.Drawing.Size(318, 409);
            this.lsvDBData.TabIndex = 2;
            this.lsvDBData.UseCompatibleStateImageBehavior = false;
            this.lsvDBData.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "UID";
            this.columnHeader5.Width = 108;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "FPNo";
            this.columnHeader6.Width = 48;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "File";
            this.columnHeader7.Width = 104;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Status";
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(6, 460);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(318, 16);
            this.progressBar2.TabIndex = 10;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblTStatus);
            this.groupBox5.Controls.Add(this.progressBar3);
            this.groupBox5.Controls.Add(this.label11);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.btnStopTerminal);
            this.groupBox5.Controls.Add(this.btnAddTerminal);
            this.groupBox5.Controls.Add(this.txtTID_End);
            this.groupBox5.Controls.Add(this.txtTID_Start);
            this.groupBox5.Location = new System.Drawing.Point(12, 594);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(682, 73);
            this.groupBox5.TabIndex = 14;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Terminal registration";
            // 
            // lblTStatus
            // 
            this.lblTStatus.AutoSize = true;
            this.lblTStatus.Location = new System.Drawing.Point(567, 39);
            this.lblTStatus.Name = "lblTStatus";
            this.lblTStatus.Size = new System.Drawing.Size(41, 12);
            this.lblTStatus.TabIndex = 4;
            this.lblTStatus.Text = "Skip : ";
            // 
            // progressBar3
            // 
            this.progressBar3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBar3.Location = new System.Drawing.Point(3, 54);
            this.progressBar3.Name = "progressBar3";
            this.progressBar3.Size = new System.Drawing.Size(676, 16);
            this.progressBar3.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(161, 28);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(14, 12);
            this.label11.TabIndex = 2;
            this.label11.Text = "~";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(11, 28);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(24, 12);
            this.label10.TabIndex = 2;
            this.label10.Text = "TID";
            // 
            // btnStopTerminal
            // 
            this.btnStopTerminal.Enabled = false;
            this.btnStopTerminal.Location = new System.Drawing.Point(382, 23);
            this.btnStopTerminal.Name = "btnStopTerminal";
            this.btnStopTerminal.Size = new System.Drawing.Size(75, 23);
            this.btnStopTerminal.TabIndex = 1;
            this.btnStopTerminal.Text = "Stop";
            this.btnStopTerminal.UseVisualStyleBackColor = true;
            this.btnStopTerminal.Click += new System.EventHandler(this.btnStopTerminal_Click);
            // 
            // btnAddTerminal
            // 
            this.btnAddTerminal.Location = new System.Drawing.Point(301, 23);
            this.btnAddTerminal.Name = "btnAddTerminal";
            this.btnAddTerminal.Size = new System.Drawing.Size(75, 23);
            this.btnAddTerminal.TabIndex = 1;
            this.btnAddTerminal.Text = "Add";
            this.btnAddTerminal.UseVisualStyleBackColor = true;
            this.btnAddTerminal.Click += new System.EventHandler(this.btnAddTerminal_Click);
            // 
            // txtTID_End
            // 
            this.txtTID_End.Location = new System.Drawing.Point(188, 24);
            this.txtTID_End.Name = "txtTID_End";
            this.txtTID_End.Size = new System.Drawing.Size(100, 21);
            this.txtTID_End.TabIndex = 0;
            this.txtTID_End.Text = "100";
            this.txtTID_End.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTID_Start
            // 
            this.txtTID_Start.Location = new System.Drawing.Point(48, 24);
            this.txtTID_Start.Name = "txtTID_Start";
            this.txtTID_Start.Size = new System.Drawing.Size(100, 21);
            this.txtTID_Start.TabIndex = 0;
            this.txtTID_Start.Text = "1";
            this.txtTID_Start.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rdbUNISv3
            // 
            this.rdbUNISv3.AutoSize = true;
            this.rdbUNISv3.Checked = true;
            this.rdbUNISv3.Location = new System.Drawing.Point(10, 15);
            this.rdbUNISv3.Name = "rdbUNISv3";
            this.rdbUNISv3.Size = new System.Drawing.Size(63, 16);
            this.rdbUNISv3.TabIndex = 15;
            this.rdbUNISv3.TabStop = true;
            this.rdbUNISv3.Text = "UNISv3";
            this.rdbUNISv3.UseVisualStyleBackColor = true;
            // 
            // rdbUNISv4
            // 
            this.rdbUNISv4.AutoSize = true;
            this.rdbUNISv4.Location = new System.Drawing.Point(84, 15);
            this.rdbUNISv4.Name = "rdbUNISv4";
            this.rdbUNISv4.Size = new System.Drawing.Size(63, 16);
            this.rdbUNISv4.TabIndex = 15;
            this.rdbUNISv4.Text = "UNISv4";
            this.rdbUNISv4.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.rdbFA);
            this.groupBox6.Controls.Add(this.rdbFP);
            this.groupBox6.Location = new System.Drawing.Point(200, 7);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(150, 40);
            this.groupBox6.TabIndex = 16;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Data";
            // 
            // rdbFA
            // 
            this.rdbFA.AutoSize = true;
            this.rdbFA.Location = new System.Drawing.Point(65, 16);
            this.rdbFA.Name = "rdbFA";
            this.rdbFA.Size = new System.Drawing.Size(38, 16);
            this.rdbFA.TabIndex = 0;
            this.rdbFA.Text = "FA";
            this.rdbFA.UseVisualStyleBackColor = true;
            // 
            // rdbFP
            // 
            this.rdbFP.AutoSize = true;
            this.rdbFP.Checked = true;
            this.rdbFP.Location = new System.Drawing.Point(11, 16);
            this.rdbFP.Name = "rdbFP";
            this.rdbFP.Size = new System.Drawing.Size(38, 16);
            this.rdbFP.TabIndex = 0;
            this.rdbFP.TabStop = true;
            this.rdbFP.Text = "FP";
            this.rdbFP.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.rdbUNISv3);
            this.groupBox7.Controls.Add(this.rdbUNISv4);
            this.groupBox7.Location = new System.Drawing.Point(12, 7);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(175, 40);
            this.groupBox7.TabIndex = 17;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Version";
            // 
            // txtPwd
            // 
            this.txtPwd.Location = new System.Drawing.Point(497, 25);
            this.txtPwd.Name = "txtPwd";
            this.txtPwd.PasswordChar = '*';
            this.txtPwd.Size = new System.Drawing.Size(112, 21);
            this.txtPwd.TabIndex = 18;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(461, 29);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(30, 12);
            this.label12.TabIndex = 19;
            this.label12.Text = "Pwd";
            // 
            // btnPwd
            // 
            this.btnPwd.Location = new System.Drawing.Point(618, 24);
            this.btnPwd.Name = "btnPwd";
            this.btnPwd.Size = new System.Drawing.Size(75, 23);
            this.btnPwd.TabIndex = 20;
            this.btnPwd.Text = "Ok";
            this.btnPwd.UseVisualStyleBackColor = true;
            this.btnPwd.Click += new System.EventHandler(this.btnPwd_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1027, 687);
            this.Controls.Add(this.btnPwd);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.groupBox7);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.grbDBtoFile);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lsbLog);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblExPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Regstry Terminal & User";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.grbDBtoFile.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.ListView lsvFileData;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.CheckBox chkAutoSync;
        private System.Windows.Forms.Button btnImportDB;
        private System.Windows.Forms.Button btnExportDB;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblExPanel;
        private System.Windows.Forms.TextBox txtAuthIP;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtAuthPort;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtDBPwd;
        private System.Windows.Forms.TextBox txtDBID;
        private System.Windows.Forms.TextBox txtODBC;
        private System.Windows.Forms.TextBox txtDBPort;
        private System.Windows.Forms.TextBox txtDBIP;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAuthReConn;
        private System.Windows.Forms.Button btnDBReConn;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox chkCreateUser;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ListBox lsbLog;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.CheckBox chkAutoID;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox grbDBtoFile;
        private System.Windows.Forms.Button btnSearchDB;
        private System.Windows.Forms.ListView lsvDBData;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtAutoCreateCount;
        private System.Windows.Forms.CheckBox chkAutoCreateFP;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnAddTerminal;
        private System.Windows.Forms.TextBox txtTID_End;
        private System.Windows.Forms.TextBox txtTID_Start;
        private System.Windows.Forms.Label lblTStatus;
        private System.Windows.Forms.ProgressBar progressBar3;
        private System.Windows.Forms.RadioButton rdbUNISv3;
        private System.Windows.Forms.RadioButton rdbUNISv4;
        private System.Windows.Forms.Button btnStopTerminal;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.RadioButton rdbFA;
        private System.Windows.Forms.RadioButton rdbFP;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txtPwd;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnPwd;
    }
}

