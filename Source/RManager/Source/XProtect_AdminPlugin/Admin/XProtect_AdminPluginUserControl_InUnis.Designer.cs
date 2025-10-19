namespace XProtect_AdminPlugin.Admin
{
    partial class XProtect_AdminPluginUserControl_InUnis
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(XProtect_AdminPluginUserControl));
            this.txtAuthHost = new System.Windows.Forms.TextBox();
            this.grbAuth = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAuthPort = new System.Windows.Forms.TextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_connect = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkMasterLogin = new System.Windows.Forms.CheckBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtUserPwd = new System.Windows.Forms.TextBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.grbDB = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDBLogonPwd = new System.Windows.Forms.TextBox();
            this.txtDBLogonID = new System.Windows.Forms.TextBox();
            this.txtODBCName = new System.Windows.Forms.TextBox();
            this.txtDBPort = new System.Windows.Forms.TextBox();
            this.txtDBHost = new System.Windows.Forms.TextBox();
            this.tab_user = new System.Windows.Forms.TabPage();
            this.btnDelUser = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.lsvUsers = new System.Windows.Forms.ListView();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_empID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_location = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_branch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dept = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_title = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_authority = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_AccGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tab_terminal = new System.Windows.Forms.TabPage();
            this.txtType = new System.Windows.Forms.Label();
            this.txtVersion = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblIP = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.btnDelTerminal = new System.Windows.Forms.Button();
            this.btnAddTerminal = new System.Windows.Forms.Button();
            this.trvTerminal = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tab_infomation = new System.Windows.Forms.TabPage();
            this.lsvMsg = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbAuth.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tab_connect.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.grbDB.SuspendLayout();
            this.tab_user.SuspendLayout();
            this.tab_terminal.SuspendLayout();
            this.tab_infomation.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAuthHost
            // 
            this.txtAuthHost.Location = new System.Drawing.Point(134, 20);
            this.txtAuthHost.Name = "txtAuthHost";
            this.txtAuthHost.Size = new System.Drawing.Size(179, 21);
            this.txtAuthHost.TabIndex = 5;
            this.txtAuthHost.Text = "127.0.0.1";
            // 
            // grbAuth
            // 
            this.grbAuth.Controls.Add(this.label2);
            this.grbAuth.Controls.Add(this.label1);
            this.grbAuth.Controls.Add(this.txtAuthPort);
            this.grbAuth.Controls.Add(this.txtAuthHost);
            this.grbAuth.Location = new System.Drawing.Point(387, 16);
            this.grbAuth.Name = "grbAuth";
            this.grbAuth.Size = new System.Drawing.Size(333, 92);
            this.grbAuth.TabIndex = 0;
            this.grbAuth.TabStop = false;
            this.grbAuth.Text = "Authentication Server";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Host";
            // 
            // txtAuthPort
            // 
            this.txtAuthPort.Location = new System.Drawing.Point(134, 47);
            this.txtAuthPort.Name = "txtAuthPort";
            this.txtAuthPort.Size = new System.Drawing.Size(179, 21);
            this.txtAuthPort.TabIndex = 6;
            this.txtAuthPort.Text = "9871";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_connect);
            this.tabControl1.Controls.Add(this.tab_user);
            this.tabControl1.Controls.Add(this.tab_terminal);
            this.tabControl1.Controls.Add(this.tab_infomation);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(838, 493);
            this.tabControl1.TabIndex = 2;
            // 
            // tab_connect
            // 
            this.tab_connect.Controls.Add(this.groupBox3);
            this.tab_connect.Controls.Add(this.grbDB);
            this.tab_connect.Controls.Add(this.grbAuth);
            this.tab_connect.Location = new System.Drawing.Point(4, 22);
            this.tab_connect.Name = "tab_connect";
            this.tab_connect.Padding = new System.Windows.Forms.Padding(3);
            this.tab_connect.Size = new System.Drawing.Size(830, 467);
            this.tab_connect.TabIndex = 0;
            this.tab_connect.Text = "Connection";
            this.tab_connect.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.groupBox3.Controls.Add(this.chkMasterLogin);
            this.groupBox3.Controls.Add(this.btnConnect);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtUserPwd);
            this.groupBox3.Controls.Add(this.txtUserID);
            this.groupBox3.Location = new System.Drawing.Point(28, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(333, 266);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Login";
            // 
            // chkMasterLogin
            // 
            this.chkMasterLogin.AutoSize = true;
            this.chkMasterLogin.Location = new System.Drawing.Point(134, 66);
            this.chkMasterLogin.Name = "chkMasterLogin";
            this.chkMasterLogin.Size = new System.Drawing.Size(63, 16);
            this.chkMasterLogin.TabIndex = 1;
            this.chkMasterLogin.Text = "Master";
            this.chkMasterLogin.UseVisualStyleBackColor = true;
            this.chkMasterLogin.CheckedChanged += new System.EventHandler(this.chkMasterLogin_CheckedChanged);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(180, 152);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(133, 23);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(17, 118);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 12);
            this.label9.TabIndex = 1;
            this.label9.Text = "User Password";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(46, 12);
            this.label10.TabIndex = 1;
            this.label10.Text = "User ID";
            // 
            // txtUserPwd
            // 
            this.txtUserPwd.Location = new System.Drawing.Point(134, 115);
            this.txtUserPwd.Name = "txtUserPwd";
            this.txtUserPwd.PasswordChar = '*';
            this.txtUserPwd.Size = new System.Drawing.Size(179, 21);
            this.txtUserPwd.TabIndex = 3;
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(134, 88);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(179, 21);
            this.txtUserID.TabIndex = 2;
            // 
            // grbDB
            // 
            this.grbDB.Controls.Add(this.label5);
            this.grbDB.Controls.Add(this.label4);
            this.grbDB.Controls.Add(this.label3);
            this.grbDB.Controls.Add(this.label7);
            this.grbDB.Controls.Add(this.label8);
            this.grbDB.Controls.Add(this.txtDBLogonPwd);
            this.grbDB.Controls.Add(this.txtDBLogonID);
            this.grbDB.Controls.Add(this.txtODBCName);
            this.grbDB.Controls.Add(this.txtDBPort);
            this.grbDB.Controls.Add(this.txtDBHost);
            this.grbDB.Location = new System.Drawing.Point(387, 125);
            this.grbDB.Name = "grbDB";
            this.grbDB.Size = new System.Drawing.Size(333, 157);
            this.grbDB.TabIndex = 0;
            this.grbDB.TabStop = false;
            this.grbDB.Text = "Database Server";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 12);
            this.label5.TabIndex = 1;
            this.label5.Text = "Logon Pwd";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 12);
            this.label4.TabIndex = 1;
            this.label4.Text = "Logon ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "ODBC Name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(27, 12);
            this.label7.TabIndex = 1;
            this.label7.Text = "Port";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 12);
            this.label8.TabIndex = 1;
            this.label8.Text = "Host";
            // 
            // txtDBLogonPwd
            // 
            this.txtDBLogonPwd.Location = new System.Drawing.Point(134, 128);
            this.txtDBLogonPwd.Name = "txtDBLogonPwd";
            this.txtDBLogonPwd.PasswordChar = '*';
            this.txtDBLogonPwd.Size = new System.Drawing.Size(179, 21);
            this.txtDBLogonPwd.TabIndex = 11;
            this.txtDBLogonPwd.Text = "unisamho";
            // 
            // txtDBLogonID
            // 
            this.txtDBLogonID.Location = new System.Drawing.Point(134, 101);
            this.txtDBLogonID.Name = "txtDBLogonID";
            this.txtDBLogonID.Size = new System.Drawing.Size(179, 21);
            this.txtDBLogonID.TabIndex = 10;
            this.txtDBLogonID.Text = "unisuser";
            // 
            // txtODBCName
            // 
            this.txtODBCName.Location = new System.Drawing.Point(134, 74);
            this.txtODBCName.Name = "txtODBCName";
            this.txtODBCName.Size = new System.Drawing.Size(179, 21);
            this.txtODBCName.TabIndex = 9;
            this.txtODBCName.Text = "UNIS";
            // 
            // txtDBPort
            // 
            this.txtDBPort.Location = new System.Drawing.Point(134, 47);
            this.txtDBPort.Name = "txtDBPort";
            this.txtDBPort.Size = new System.Drawing.Size(179, 21);
            this.txtDBPort.TabIndex = 8;
            this.txtDBPort.Text = "9872";
            // 
            // txtDBHost
            // 
            this.txtDBHost.Location = new System.Drawing.Point(134, 20);
            this.txtDBHost.Name = "txtDBHost";
            this.txtDBHost.Size = new System.Drawing.Size(179, 21);
            this.txtDBHost.TabIndex = 7;
            this.txtDBHost.Text = "127.0.0.1";
            // 
            // tab_user
            // 
            this.tab_user.Controls.Add(this.btnDelUser);
            this.tab_user.Controls.Add(this.btnAddUser);
            this.tab_user.Controls.Add(this.lsvUsers);
            this.tab_user.Location = new System.Drawing.Point(4, 22);
            this.tab_user.Name = "tab_user";
            this.tab_user.Padding = new System.Windows.Forms.Padding(3);
            this.tab_user.Size = new System.Drawing.Size(830, 467);
            this.tab_user.TabIndex = 1;
            this.tab_user.Text = "Users";
            this.tab_user.UseVisualStyleBackColor = true;
            // 
            // btnDelUser
            // 
            this.btnDelUser.Location = new System.Drawing.Point(162, 16);
            this.btnDelUser.Name = "btnDelUser";
            this.btnDelUser.Size = new System.Drawing.Size(138, 28);
            this.btnDelUser.TabIndex = 0;
            this.btnDelUser.Text = "Delete Selected User";
            this.btnDelUser.UseVisualStyleBackColor = true;
            this.btnDelUser.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(18, 16);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(138, 28);
            this.btnAddUser.TabIndex = 0;
            this.btnAddUser.Text = "Add New User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lsvUsers
            // 
            this.lsvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvUsers.CheckBoxes = true;
            this.lsvUsers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_empID,
            this.col_location,
            this.col_branch,
            this.col_dept,
            this.col_title,
            this.col_authority,
            this.col_AccGroup});
            this.lsvUsers.FullRowSelect = true;
            this.lsvUsers.Location = new System.Drawing.Point(6, 57);
            this.lsvUsers.Name = "lsvUsers";
            this.lsvUsers.Size = new System.Drawing.Size(818, 404);
            this.lsvUsers.TabIndex = 0;
            this.lsvUsers.UseCompatibleStateImageBehavior = false;
            this.lsvUsers.View = System.Windows.Forms.View.Details;
            this.lsvUsers.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsvUsers_MouseDoubleClick);
            // 
            // col_check
            // 
            this.col_check.Text = "C";
            // 
            // col_id
            // 
            this.col_id.Text = "ID";
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "Name";
            this.col_name.Width = 100;
            // 
            // col_empID
            // 
            this.col_empID.Text = "Employee ID";
            this.col_empID.Width = 100;
            // 
            // col_location
            // 
            this.col_location.Text = "Location";
            this.col_location.Width = 100;
            // 
            // col_branch
            // 
            this.col_branch.Text = "Branch";
            this.col_branch.Width = 100;
            // 
            // col_dept
            // 
            this.col_dept.Text = "Department";
            this.col_dept.Width = 100;
            // 
            // col_title
            // 
            this.col_title.Text = "Title";
            this.col_title.Width = 100;
            // 
            // col_authority
            // 
            this.col_authority.Text = "Authority";
            this.col_authority.Width = 100;
            // 
            // col_AccGroup
            // 
            this.col_AccGroup.Text = "Access Group";
            this.col_AccGroup.Width = 100;
            // 
            // tab_terminal
            // 
            this.tab_terminal.Controls.Add(this.txtType);
            this.tab_terminal.Controls.Add(this.txtVersion);
            this.tab_terminal.Controls.Add(this.txtIP);
            this.tab_terminal.Controls.Add(this.txtName);
            this.tab_terminal.Controls.Add(this.txtID);
            this.tab_terminal.Controls.Add(this.lblType);
            this.tab_terminal.Controls.Add(this.lblVersion);
            this.tab_terminal.Controls.Add(this.lblIP);
            this.tab_terminal.Controls.Add(this.lblName);
            this.tab_terminal.Controls.Add(this.lblID);
            this.tab_terminal.Controls.Add(this.btnDelTerminal);
            this.tab_terminal.Controls.Add(this.btnAddTerminal);
            this.tab_terminal.Controls.Add(this.trvTerminal);
            this.tab_terminal.Location = new System.Drawing.Point(4, 22);
            this.tab_terminal.Name = "tab_terminal";
            this.tab_terminal.Size = new System.Drawing.Size(830, 467);
            this.tab_terminal.TabIndex = 3;
            this.tab_terminal.Text = "terminal";
            this.tab_terminal.UseVisualStyleBackColor = true;
            // 
            // txtType
            // 
            this.txtType.AutoSize = true;
            this.txtType.Location = new System.Drawing.Point(310, 234);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(47, 12);
            this.txtType.TabIndex = 0;
            this.txtType.Text = "[None]";
            // 
            // txtVersion
            // 
            this.txtVersion.AutoSize = true;
            this.txtVersion.Location = new System.Drawing.Point(310, 201);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(47, 12);
            this.txtVersion.TabIndex = 0;
            this.txtVersion.Text = "[None]";
            // 
            // txtIP
            // 
            this.txtIP.AutoSize = true;
            this.txtIP.Location = new System.Drawing.Point(310, 168);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(47, 12);
            this.txtIP.TabIndex = 0;
            this.txtIP.Text = "[None]";
            // 
            // txtName
            // 
            this.txtName.AutoSize = true;
            this.txtName.Location = new System.Drawing.Point(310, 135);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(47, 12);
            this.txtName.TabIndex = 0;
            this.txtName.Text = "[None]";
            // 
            // txtID
            // 
            this.txtID.AutoSize = true;
            this.txtID.Location = new System.Drawing.Point(310, 102);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(47, 12);
            this.txtID.TabIndex = 0;
            this.txtID.Text = "[None]";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(241, 234);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(34, 12);
            this.lblType.TabIndex = 0;
            this.lblType.Text = "Type";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Location = new System.Drawing.Point(241, 201);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(48, 12);
            this.lblVersion.TabIndex = 0;
            this.lblVersion.Text = "Version";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Location = new System.Drawing.Point(241, 168);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(49, 12);
            this.lblIP.TabIndex = 0;
            this.lblIP.Text = "IPAddre";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(241, 135);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(39, 12);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Name";
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(241, 102);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(16, 12);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "ID";
            // 
            // btnDelTerminal
            // 
            this.btnDelTerminal.Location = new System.Drawing.Point(428, 22);
            this.btnDelTerminal.Name = "btnDelTerminal";
            this.btnDelTerminal.Size = new System.Drawing.Size(155, 28);
            this.btnDelTerminal.TabIndex = 0;
            this.btnDelTerminal.Text = "Delete Selected Terminal";
            this.btnDelTerminal.UseVisualStyleBackColor = true;
            this.btnDelTerminal.Click += new System.EventHandler(this.btnDelTerminal_Click);
            // 
            // btnAddTerminal
            // 
            this.btnAddTerminal.Location = new System.Drawing.Point(267, 22);
            this.btnAddTerminal.Name = "btnAddTerminal";
            this.btnAddTerminal.Size = new System.Drawing.Size(155, 28);
            this.btnAddTerminal.TabIndex = 0;
            this.btnAddTerminal.Text = "Add Terminal";
            this.btnAddTerminal.UseVisualStyleBackColor = true;
            this.btnAddTerminal.Click += new System.EventHandler(this.btnAddTerminal_Click);
            // 
            // trvTerminal
            // 
            this.trvTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.trvTerminal.ImageIndex = 0;
            this.trvTerminal.ImageList = this.imageList1;
            this.trvTerminal.Location = new System.Drawing.Point(3, 3);
            this.trvTerminal.Name = "trvTerminal";
            this.trvTerminal.SelectedImageIndex = 0;
            this.trvTerminal.Size = new System.Drawing.Size(215, 461);
            this.trvTerminal.TabIndex = 0;
            this.trvTerminal.MouseClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseClick);
            this.trvTerminal.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.trvTerminal_MouseDoubleClick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "dot.png");
            this.imageList1.Images.SetKeyName(1, "select.png");
            this.imageList1.Images.SetKeyName(2, "state_disconnect_1.png");
            this.imageList1.Images.SetKeyName(3, "state_connect_1.png");
            this.imageList1.Images.SetKeyName(4, "state_tlock_1.png");
            this.imageList1.Images.SetKeyName(5, "state_shutdown_1.png");
            this.imageList1.Images.SetKeyName(6, "state_open_1.png");
            this.imageList1.Images.SetKeyName(7, "state_close_1.png");
            this.imageList1.Images.SetKeyName(8, "state_unlock_1.png");
            this.imageList1.Images.SetKeyName(9, "state_notclose_1.png");
            this.imageList1.Images.SetKeyName(10, "state_doorPick_1.png");
            this.imageList1.Images.SetKeyName(11, "state_lockError_1.png");
            this.imageList1.Images.SetKeyName(12, "state_cover_1.png");
            this.imageList1.Images.SetKeyName(13, "state_check_1.png");
            this.imageList1.Images.SetKeyName(14, "state_fire_1.png");
            this.imageList1.Images.SetKeyName(15, "state_panic_1.png");
            this.imageList1.Images.SetKeyName(16, "state_crisis_1.png");
            this.imageList1.Images.SetKeyName(17, "dot.png");
            // 
            // tab_infomation
            // 
            this.tab_infomation.Controls.Add(this.lsvMsg);
            this.tab_infomation.Location = new System.Drawing.Point(4, 22);
            this.tab_infomation.Name = "tab_infomation";
            this.tab_infomation.Padding = new System.Windows.Forms.Padding(3);
            this.tab_infomation.Size = new System.Drawing.Size(830, 467);
            this.tab_infomation.TabIndex = 2;
            this.tab_infomation.Text = "Information";
            this.tab_infomation.UseVisualStyleBackColor = true;
            // 
            // lsvMsg
            // 
            this.lsvMsg.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lsvMsg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMsg.Location = new System.Drawing.Point(3, 3);
            this.lsvMsg.Name = "lsvMsg";
            this.lsvMsg.Size = new System.Drawing.Size(824, 461);
            this.lsvMsg.TabIndex = 0;
            this.lsvMsg.UseCompatibleStateImageBehavior = false;
            this.lsvMsg.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Type";
            this.columnHeader1.Width = 104;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Message";
            this.columnHeader2.Width = 676;
            // 
            // XProtect_AdminPluginUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.tabControl1);
            this.Name = "XProtect_AdminPluginUserControl";
            this.Size = new System.Drawing.Size(838, 493);
            this.grbAuth.ResumeLayout(false);
            this.grbAuth.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tab_connect.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.grbDB.ResumeLayout(false);
            this.grbDB.PerformLayout();
            this.tab_user.ResumeLayout(false);
            this.tab_terminal.ResumeLayout(false);
            this.tab_terminal.PerformLayout();
            this.tab_infomation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtAuthHost;
        private System.Windows.Forms.GroupBox grbAuth;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAuthPort;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_connect;
        private System.Windows.Forms.TabPage tab_user;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtUserPwd;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.GroupBox grbDB;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDBPort;
        private System.Windows.Forms.TextBox txtDBHost;
        private System.Windows.Forms.Button btnDelUser;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.ListView lsvUsers;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_empID;
        private System.Windows.Forms.ColumnHeader col_location;
        private System.Windows.Forms.ColumnHeader col_branch;
        private System.Windows.Forms.ColumnHeader col_dept;
        private System.Windows.Forms.ColumnHeader col_title;
        private System.Windows.Forms.ColumnHeader col_authority;
        private System.Windows.Forms.ColumnHeader col_AccGroup;
        private System.Windows.Forms.TabPage tab_infomation;
        private System.Windows.Forms.ListView lsvMsg;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDBLogonPwd;
        private System.Windows.Forms.TextBox txtDBLogonID;
        private System.Windows.Forms.TextBox txtODBCName;
        private System.Windows.Forms.CheckBox chkMasterLogin;
        private System.Windows.Forms.TabPage tab_terminal;
        private System.Windows.Forms.TreeView trvTerminal;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnDelTerminal;
        private System.Windows.Forms.Button btnAddTerminal;
        private System.Windows.Forms.Label txtType;
        private System.Windows.Forms.Label txtVersion;
        private System.Windows.Forms.Label txtIP;
        private System.Windows.Forms.Label txtName;
        private System.Windows.Forms.Label txtID;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblID;

    }
}
