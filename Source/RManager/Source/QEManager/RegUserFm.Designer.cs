namespace QEManager
{
    partial class RegUserFm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegUserFm));
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.btnEnroll = new System.Windows.Forms.Button();
            this.btnEnrollEx = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbbRegLevel = new System.Windows.Forms.ComboBox();
            this.lblRegLevel = new System.Windows.Forms.Label();
            this.cbbVerifyLevel = new System.Windows.Forms.ComboBox();
            this.lblAuthenLevel = new System.Windows.Forms.Label();
            this.grbFP = new System.Windows.Forms.GroupBox();
            this.chkIdentify = new System.Windows.Forms.CheckBox();
            this.grbCard = new System.Windows.Forms.GroupBox();
            this.btnDelCard = new System.Windows.Forms.Button();
            this.btnAddCard = new System.Windows.Forms.Button();
            this.btnReadCard = new System.Windows.Forms.Button();
            this.txtReadCard = new System.Windows.Forms.TextBox();
            this.lsbCard = new System.Windows.Forms.ListBox();
            this.grbPw = new System.Windows.Forms.GroupBox();
            this.lblTConfirmPwd = new System.Windows.Forms.Label();
            this.lblTInputPwd = new System.Windows.Forms.Label();
            this.txtTConfirmPwd = new System.Windows.Forms.TextBox();
            this.txtTInputPwd = new System.Windows.Forms.TextBox();
            this.grbPicture = new System.Windows.Forms.GroupBox();
            this.picUserPicture = new System.Windows.Forms.PictureBox();
            this.btnDeletePicture = new System.Windows.Forms.Button();
            this.btnAddPicture = new System.Windows.Forms.Button();
            this.chkAdminUser = new System.Windows.Forms.CheckBox();
            this.grbFace = new System.Windows.Forms.GroupBox();
            this.chkFaceIndentify = new System.Windows.Forms.CheckBox();
            this.btnDeleteFace = new System.Windows.Forms.Button();
            this.btnAddFace = new System.Windows.Forms.Button();
            this.btnRegFace = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.chkFace = new System.Windows.Forms.CheckBox();
            this.chkPw = new System.Windows.Forms.CheckBox();
            this.chkCard = new System.Windows.Forms.CheckBox();
            this.chkFP = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbAuthCombination = new System.Windows.Forms.ComboBox();
            this.grbFP.SuspendLayout();
            this.grbCard.SuspendLayout();
            this.grbPw.SuspendLayout();
            this.grbPicture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserPicture)).BeginInit();
            this.grbFace.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(163, 70);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.ReadOnly = true;
            this.txtUserID.Size = new System.Drawing.Size(162, 21);
            this.txtUserID.TabIndex = 0;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(163, 97);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.ReadOnly = true;
            this.txtUserName.Size = new System.Drawing.Size(162, 21);
            this.txtUserName.TabIndex = 0;
            // 
            // btnEnroll
            // 
            this.btnEnroll.Location = new System.Drawing.Point(22, 203);
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(303, 58);
            this.btnEnroll.TabIndex = 1;
            this.btnEnroll.Text = "Enroll";
            this.btnEnroll.UseVisualStyleBackColor = true;
            this.btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            // 
            // btnEnrollEx
            // 
            this.btnEnrollEx.Location = new System.Drawing.Point(22, 267);
            this.btnEnrollEx.Name = "btnEnrollEx";
            this.btnEnrollEx.Size = new System.Drawing.Size(303, 58);
            this.btnEnrollEx.TabIndex = 2;
            this.btnEnrollEx.Text = "Advanced Enroll >>";
            this.btnEnrollEx.UseVisualStyleBackColor = true;
            this.btnEnrollEx.Click += new System.EventHandler(this.btnEnrollEx_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(22, 331);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(303, 58);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "User ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "User Name";
            // 
            // cbbRegLevel
            // 
            this.cbbRegLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbRegLevel.FormattingEnabled = true;
            this.cbbRegLevel.Location = new System.Drawing.Point(110, 26);
            this.cbbRegLevel.Name = "cbbRegLevel";
            this.cbbRegLevel.Size = new System.Drawing.Size(121, 20);
            this.cbbRegLevel.TabIndex = 44;
            this.cbbRegLevel.SelectedIndexChanged += new System.EventHandler(this.cbbRegLevel_SelectedIndexChanged);
            // 
            // lblRegLevel
            // 
            this.lblRegLevel.AutoSize = true;
            this.lblRegLevel.Location = new System.Drawing.Point(19, 30);
            this.lblRegLevel.Name = "lblRegLevel";
            this.lblRegLevel.Size = new System.Drawing.Size(85, 12);
            this.lblRegLevel.TabIndex = 42;
            this.lblRegLevel.Text = "Registry Level";
            // 
            // cbbVerifyLevel
            // 
            this.cbbVerifyLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbVerifyLevel.FormattingEnabled = true;
            this.cbbVerifyLevel.Location = new System.Drawing.Point(318, 26);
            this.cbbVerifyLevel.Name = "cbbVerifyLevel";
            this.cbbVerifyLevel.Size = new System.Drawing.Size(121, 20);
            this.cbbVerifyLevel.TabIndex = 45;
            // 
            // lblAuthenLevel
            // 
            this.lblAuthenLevel.AutoSize = true;
            this.lblAuthenLevel.Location = new System.Drawing.Point(239, 30);
            this.lblAuthenLevel.Name = "lblAuthenLevel";
            this.lblAuthenLevel.Size = new System.Drawing.Size(71, 12);
            this.lblAuthenLevel.TabIndex = 43;
            this.lblAuthenLevel.Text = "Verify Level";
            // 
            // grbFP
            // 
            this.grbFP.Controls.Add(this.chkIdentify);
            this.grbFP.Controls.Add(this.cbbVerifyLevel);
            this.grbFP.Controls.Add(this.cbbRegLevel);
            this.grbFP.Controls.Add(this.lblAuthenLevel);
            this.grbFP.Controls.Add(this.lblRegLevel);
            this.grbFP.Location = new System.Drawing.Point(354, 134);
            this.grbFP.Name = "grbFP";
            this.grbFP.Size = new System.Drawing.Size(469, 82);
            this.grbFP.TabIndex = 46;
            this.grbFP.TabStop = false;
            this.grbFP.Text = "FP Infomation";
            // 
            // chkIdentify
            // 
            this.chkIdentify.AutoSize = true;
            this.chkIdentify.Checked = true;
            this.chkIdentify.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIdentify.Location = new System.Drawing.Point(19, 56);
            this.chkIdentify.Name = "chkIdentify";
            this.chkIdentify.Size = new System.Drawing.Size(43, 16);
            this.chkIdentify.TabIndex = 46;
            this.chkIdentify.Text = "1:N";
            this.chkIdentify.UseVisualStyleBackColor = true;
            this.chkIdentify.CheckedChanged += new System.EventHandler(this.chkIdentify_CheckedChanged);
            // 
            // grbCard
            // 
            this.grbCard.Controls.Add(this.btnDelCard);
            this.grbCard.Controls.Add(this.btnAddCard);
            this.grbCard.Controls.Add(this.btnReadCard);
            this.grbCard.Controls.Add(this.txtReadCard);
            this.grbCard.Controls.Add(this.lsbCard);
            this.grbCard.Enabled = false;
            this.grbCard.Location = new System.Drawing.Point(354, 222);
            this.grbCard.Name = "grbCard";
            this.grbCard.Size = new System.Drawing.Size(469, 89);
            this.grbCard.TabIndex = 47;
            this.grbCard.TabStop = false;
            this.grbCard.Text = "Card Infomation";
            // 
            // btnDelCard
            // 
            this.btnDelCard.Location = new System.Drawing.Point(240, 55);
            this.btnDelCard.Name = "btnDelCard";
            this.btnDelCard.Size = new System.Drawing.Size(75, 23);
            this.btnDelCard.TabIndex = 3;
            this.btnDelCard.Text = "Delete";
            this.btnDelCard.UseVisualStyleBackColor = true;
            this.btnDelCard.Click += new System.EventHandler(this.btnDelCard_Click);
            // 
            // btnAddCard
            // 
            this.btnAddCard.Location = new System.Drawing.Point(240, 26);
            this.btnAddCard.Name = "btnAddCard";
            this.btnAddCard.Size = new System.Drawing.Size(75, 23);
            this.btnAddCard.TabIndex = 3;
            this.btnAddCard.Text = "Add";
            this.btnAddCard.UseVisualStyleBackColor = true;
            this.btnAddCard.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnReadCard
            // 
            this.btnReadCard.Location = new System.Drawing.Point(159, 26);
            this.btnReadCard.Name = "btnReadCard";
            this.btnReadCard.Size = new System.Drawing.Size(75, 23);
            this.btnReadCard.TabIndex = 3;
            this.btnReadCard.Text = "Read";
            this.btnReadCard.UseVisualStyleBackColor = true;
            this.btnReadCard.Click += new System.EventHandler(this.btnReadCard_Click);
            // 
            // txtReadCard
            // 
            this.txtReadCard.Location = new System.Drawing.Point(19, 26);
            this.txtReadCard.Name = "txtReadCard";
            this.txtReadCard.Size = new System.Drawing.Size(131, 21);
            this.txtReadCard.TabIndex = 2;
            // 
            // lsbCard
            // 
            this.lsbCard.FormattingEnabled = true;
            this.lsbCard.ItemHeight = 12;
            this.lsbCard.Location = new System.Drawing.Point(321, 26);
            this.lsbCard.Name = "lsbCard";
            this.lsbCard.Size = new System.Drawing.Size(131, 52);
            this.lsbCard.TabIndex = 1;
            // 
            // grbPw
            // 
            this.grbPw.Controls.Add(this.lblTConfirmPwd);
            this.grbPw.Controls.Add(this.lblTInputPwd);
            this.grbPw.Controls.Add(this.txtTConfirmPwd);
            this.grbPw.Controls.Add(this.txtTInputPwd);
            this.grbPw.Enabled = false;
            this.grbPw.Location = new System.Drawing.Point(354, 319);
            this.grbPw.Name = "grbPw";
            this.grbPw.Size = new System.Drawing.Size(469, 64);
            this.grbPw.TabIndex = 48;
            this.grbPw.TabStop = false;
            this.grbPw.Text = "Password Infomation";
            // 
            // lblTConfirmPwd
            // 
            this.lblTConfirmPwd.AutoSize = true;
            this.lblTConfirmPwd.Location = new System.Drawing.Point(234, 31);
            this.lblTConfirmPwd.Name = "lblTConfirmPwd";
            this.lblTConfirmPwd.Size = new System.Drawing.Size(49, 12);
            this.lblTConfirmPwd.TabIndex = 45;
            this.lblTConfirmPwd.Text = "Confirm";
            // 
            // lblTInputPwd
            // 
            this.lblTInputPwd.AutoSize = true;
            this.lblTInputPwd.Location = new System.Drawing.Point(19, 31);
            this.lblTInputPwd.Name = "lblTInputPwd";
            this.lblTInputPwd.Size = new System.Drawing.Size(32, 12);
            this.lblTInputPwd.TabIndex = 46;
            this.lblTInputPwd.Text = "Input";
            // 
            // txtTConfirmPwd
            // 
            this.txtTConfirmPwd.Location = new System.Drawing.Point(289, 27);
            this.txtTConfirmPwd.MaxLength = 30;
            this.txtTConfirmPwd.Name = "txtTConfirmPwd";
            this.txtTConfirmPwd.PasswordChar = '*';
            this.txtTConfirmPwd.Size = new System.Drawing.Size(150, 21);
            this.txtTConfirmPwd.TabIndex = 48;
            // 
            // txtTInputPwd
            // 
            this.txtTInputPwd.Location = new System.Drawing.Point(64, 27);
            this.txtTInputPwd.MaxLength = 30;
            this.txtTInputPwd.Name = "txtTInputPwd";
            this.txtTInputPwd.PasswordChar = '*';
            this.txtTInputPwd.Size = new System.Drawing.Size(150, 21);
            this.txtTInputPwd.TabIndex = 47;
            // 
            // grbPicture
            // 
            this.grbPicture.Controls.Add(this.picUserPicture);
            this.grbPicture.Controls.Add(this.btnDeletePicture);
            this.grbPicture.Controls.Add(this.btnAddPicture);
            this.grbPicture.Location = new System.Drawing.Point(829, 43);
            this.grbPicture.Name = "grbPicture";
            this.grbPicture.Size = new System.Drawing.Size(172, 212);
            this.grbPicture.TabIndex = 49;
            this.grbPicture.TabStop = false;
            this.grbPicture.Text = "Picture Infomation";
            // 
            // picUserPicture
            // 
            this.picUserPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUserPicture.Location = new System.Drawing.Point(9, 18);
            this.picUserPicture.Name = "picUserPicture";
            this.picUserPicture.Size = new System.Drawing.Size(154, 145);
            this.picUserPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picUserPicture.TabIndex = 0;
            this.picUserPicture.TabStop = false;
            // 
            // btnDeletePicture
            // 
            this.btnDeletePicture.Location = new System.Drawing.Point(87, 169);
            this.btnDeletePicture.Name = "btnDeletePicture";
            this.btnDeletePicture.Size = new System.Drawing.Size(75, 23);
            this.btnDeletePicture.TabIndex = 3;
            this.btnDeletePicture.Text = "Delete";
            this.btnDeletePicture.UseVisualStyleBackColor = true;
            this.btnDeletePicture.Click += new System.EventHandler(this.btnDeletePicture_Click);
            // 
            // btnAddPicture
            // 
            this.btnAddPicture.Location = new System.Drawing.Point(6, 169);
            this.btnAddPicture.Name = "btnAddPicture";
            this.btnAddPicture.Size = new System.Drawing.Size(75, 23);
            this.btnAddPicture.TabIndex = 3;
            this.btnAddPicture.Text = "Add";
            this.btnAddPicture.UseVisualStyleBackColor = true;
            this.btnAddPicture.Click += new System.EventHandler(this.btnAddPicture_Click);
            // 
            // chkAdminUser
            // 
            this.chkAdminUser.AutoSize = true;
            this.chkAdminUser.Location = new System.Drawing.Point(849, 286);
            this.chkAdminUser.Name = "chkAdminUser";
            this.chkAdminUser.Size = new System.Drawing.Size(90, 16);
            this.chkAdminUser.TabIndex = 50;
            this.chkAdminUser.Text = "Admin User";
            this.chkAdminUser.UseVisualStyleBackColor = true;
            this.chkAdminUser.CheckedChanged += new System.EventHandler(this.chkAdminUser_CheckedChanged);
            // 
            // grbFace
            // 
            this.grbFace.Controls.Add(this.chkFaceIndentify);
            this.grbFace.Controls.Add(this.btnDeleteFace);
            this.grbFace.Controls.Add(this.btnAddFace);
            this.grbFace.Controls.Add(this.btnRegFace);
            this.grbFace.Enabled = false;
            this.grbFace.Location = new System.Drawing.Point(354, 389);
            this.grbFace.Name = "grbFace";
            this.grbFace.Size = new System.Drawing.Size(469, 68);
            this.grbFace.TabIndex = 51;
            this.grbFace.TabStop = false;
            this.grbFace.Text = "Face Infomation";
            // 
            // chkFaceIndentify
            // 
            this.chkFaceIndentify.AutoSize = true;
            this.chkFaceIndentify.Checked = true;
            this.chkFaceIndentify.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFaceIndentify.Location = new System.Drawing.Point(21, 32);
            this.chkFaceIndentify.Name = "chkFaceIndentify";
            this.chkFaceIndentify.Size = new System.Drawing.Size(75, 16);
            this.chkFaceIndentify.TabIndex = 0;
            this.chkFaceIndentify.Text = "1:N Face";
            this.chkFaceIndentify.UseVisualStyleBackColor = true;
            this.chkFaceIndentify.CheckedChanged += new System.EventHandler(this.chkFaceIndentify_CheckedChanged);
            // 
            // btnDeleteFace
            // 
            this.btnDeleteFace.Enabled = false;
            this.btnDeleteFace.Location = new System.Drawing.Point(322, 25);
            this.btnDeleteFace.Name = "btnDeleteFace";
            this.btnDeleteFace.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteFace.TabIndex = 3;
            this.btnDeleteFace.Text = "Delete";
            this.btnDeleteFace.UseVisualStyleBackColor = true;
            this.btnDeleteFace.Click += new System.EventHandler(this.btnDeleteFace_Click);
            // 
            // btnAddFace
            // 
            this.btnAddFace.Enabled = false;
            this.btnAddFace.Location = new System.Drawing.Point(241, 25);
            this.btnAddFace.Name = "btnAddFace";
            this.btnAddFace.Size = new System.Drawing.Size(75, 23);
            this.btnAddFace.TabIndex = 3;
            this.btnAddFace.Text = "Add";
            this.btnAddFace.UseVisualStyleBackColor = true;
            this.btnAddFace.Click += new System.EventHandler(this.btnAddFace_Click);
            // 
            // btnRegFace
            // 
            this.btnRegFace.Location = new System.Drawing.Point(159, 25);
            this.btnRegFace.Name = "btnRegFace";
            this.btnRegFace.Size = new System.Drawing.Size(75, 23);
            this.btnRegFace.TabIndex = 3;
            this.btnRegFace.Text = "Regist";
            this.btnRegFace.UseVisualStyleBackColor = true;
            this.btnRegFace.Click += new System.EventHandler(this.btnRegFace_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.chkFace);
            this.groupBox5.Controls.Add(this.chkPw);
            this.groupBox5.Controls.Add(this.chkCard);
            this.groupBox5.Controls.Add(this.chkFP);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Controls.Add(this.cbbAuthCombination);
            this.groupBox5.Location = new System.Drawing.Point(354, 43);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(469, 85);
            this.groupBox5.TabIndex = 52;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Authentication Type";
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.Location = new System.Drawing.Point(318, 56);
            this.chkFace.Name = "chkFace";
            this.chkFace.Size = new System.Drawing.Size(52, 16);
            this.chkFace.TabIndex = 46;
            this.chkFace.Text = "Face";
            this.chkFace.UseVisualStyleBackColor = true;
            this.chkFace.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkPw
            // 
            this.chkPw.AutoSize = true;
            this.chkPw.Location = new System.Drawing.Point(210, 56);
            this.chkPw.Name = "chkPw";
            this.chkPw.Size = new System.Drawing.Size(81, 16);
            this.chkPw.TabIndex = 46;
            this.chkPw.Text = "Password";
            this.chkPw.UseVisualStyleBackColor = true;
            this.chkPw.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.Location = new System.Drawing.Point(132, 56);
            this.chkCard.Name = "chkCard";
            this.chkCard.Size = new System.Drawing.Size(51, 16);
            this.chkCard.TabIndex = 46;
            this.chkCard.Text = "Card";
            this.chkCard.UseVisualStyleBackColor = true;
            this.chkCard.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkFP
            // 
            this.chkFP.AutoSize = true;
            this.chkFP.Checked = true;
            this.chkFP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFP.Enabled = false;
            this.chkFP.Location = new System.Drawing.Point(21, 56);
            this.chkFP.Name = "chkFP";
            this.chkFP.Size = new System.Drawing.Size(84, 16);
            this.chkFP.TabIndex = 46;
            this.chkFP.Text = "FingerPrint";
            this.chkFP.UseVisualStyleBackColor = true;
            this.chkFP.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 12);
            this.label1.TabIndex = 42;
            this.label1.Text = "Combination";
            // 
            // cbbAuthCombination
            // 
            this.cbbAuthCombination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAuthCombination.FormattingEnabled = true;
            this.cbbAuthCombination.Location = new System.Drawing.Point(110, 21);
            this.cbbAuthCombination.Name = "cbbAuthCombination";
            this.cbbAuthCombination.Size = new System.Drawing.Size(121, 20);
            this.cbbAuthCombination.TabIndex = 44;
            this.cbbAuthCombination.SelectedIndexChanged += new System.EventHandler(this.cbbRegLevel_SelectedIndexChanged);
            // 
            // RegUserFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1012, 470);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.grbFace);
            this.Controls.Add(this.chkAdminUser);
            this.Controls.Add(this.grbPicture);
            this.Controls.Add(this.grbPw);
            this.Controls.Add(this.grbCard);
            this.Controls.Add(this.grbFP);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnEnrollEx);
            this.Controls.Add(this.btnEnroll);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.txtUserID);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RegUserFm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Registration";
            this.TopMost = true;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.RegUserFm_FormClosed);
            this.Load += new System.EventHandler(this.RegUserFm_Load);
            this.Controls.SetChildIndex(this.txtUserID, 0);
            this.Controls.SetChildIndex(this.txtUserName, 0);
            this.Controls.SetChildIndex(this.btnEnroll, 0);
            this.Controls.SetChildIndex(this.btnEnrollEx, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.grbFP, 0);
            this.Controls.SetChildIndex(this.grbCard, 0);
            this.Controls.SetChildIndex(this.grbPw, 0);
            this.Controls.SetChildIndex(this.grbPicture, 0);
            this.Controls.SetChildIndex(this.chkAdminUser, 0);
            this.Controls.SetChildIndex(this.grbFace, 0);
            this.Controls.SetChildIndex(this.groupBox5, 0);
            this.grbFP.ResumeLayout(false);
            this.grbFP.PerformLayout();
            this.grbCard.ResumeLayout(false);
            this.grbCard.PerformLayout();
            this.grbPw.ResumeLayout(false);
            this.grbPw.PerformLayout();
            this.grbPicture.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picUserPicture)).EndInit();
            this.grbFace.ResumeLayout(false);
            this.grbFace.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtUserID;
        public System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.Button btnEnrollEx;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbRegLevel;
        private System.Windows.Forms.Label lblRegLevel;
        private System.Windows.Forms.ComboBox cbbVerifyLevel;
        private System.Windows.Forms.Label lblAuthenLevel;
        private System.Windows.Forms.GroupBox grbFP;
        private System.Windows.Forms.CheckBox chkIdentify;
        private System.Windows.Forms.GroupBox grbCard;
        private System.Windows.Forms.Button btnDelCard;
        private System.Windows.Forms.Button btnAddCard;
        private System.Windows.Forms.Button btnReadCard;
        private System.Windows.Forms.TextBox txtReadCard;
        private System.Windows.Forms.ListBox lsbCard;
        private System.Windows.Forms.GroupBox grbPw;
        private System.Windows.Forms.Label lblTConfirmPwd;
        private System.Windows.Forms.Label lblTInputPwd;
        private System.Windows.Forms.TextBox txtTConfirmPwd;
        private System.Windows.Forms.TextBox txtTInputPwd;
        private System.Windows.Forms.GroupBox grbPicture;
        private System.Windows.Forms.PictureBox picUserPicture;
        private System.Windows.Forms.Button btnDeletePicture;
        private System.Windows.Forms.Button btnAddPicture;
        private System.Windows.Forms.CheckBox chkAdminUser;
        private System.Windows.Forms.GroupBox grbFace;
        private System.Windows.Forms.CheckBox chkFaceIndentify;
        private System.Windows.Forms.Button btnDeleteFace;
        private System.Windows.Forms.Button btnAddFace;
        private System.Windows.Forms.Button btnRegFace;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox chkFace;
        private System.Windows.Forms.CheckBox chkPw;
        private System.Windows.Forms.CheckBox chkCard;
        private System.Windows.Forms.CheckBox chkFP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbAuthCombination;

    }
}