namespace BEManager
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
            this.txtCardNumber = new System.Windows.Forms.TextBox();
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAdvanced = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new BEManager.ucColorButton();
            this.btnEnrollEx = new BEManager.ucColorButton();
            this.btnEnroll = new BEManager.ucColorButton();
            this.grbFP.SuspendLayout();
            this.grbCard.SuspendLayout();
            this.grbPw.SuspendLayout();
            this.grbPicture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserPicture)).BeginInit();
            this.grbFace.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUserID
            // 
            this.txtUserID.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserID.Location = new System.Drawing.Point(163, 118);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.ReadOnly = true;
            this.txtUserID.Size = new System.Drawing.Size(162, 22);
            this.txtUserID.TabIndex = 0;
            // 
            // txtUserName
            // 
            this.txtUserName.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(163, 145);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.ReadOnly = true;
            this.txtUserName.Size = new System.Drawing.Size(162, 22);
            this.txtUserName.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "User ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 14);
            this.label3.TabIndex = 2;
            this.label3.Text = "User Name";
            // 
            // cbbRegLevel
            // 
            this.cbbRegLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbRegLevel.FormattingEnabled = true;
            this.cbbRegLevel.Location = new System.Drawing.Point(110, 23);
            this.cbbRegLevel.Name = "cbbRegLevel";
            this.cbbRegLevel.Size = new System.Drawing.Size(121, 20);
            this.cbbRegLevel.TabIndex = 44;
            this.cbbRegLevel.SelectedIndexChanged += new System.EventHandler(this.cbbRegLevel_SelectedIndexChanged);
            // 
            // lblRegLevel
            // 
            this.lblRegLevel.AutoSize = true;
            this.lblRegLevel.Location = new System.Drawing.Point(19, 27);
            this.lblRegLevel.Name = "lblRegLevel";
            this.lblRegLevel.Size = new System.Drawing.Size(85, 12);
            this.lblRegLevel.TabIndex = 42;
            this.lblRegLevel.Text = "Registry Level";
            // 
            // cbbVerifyLevel
            // 
            this.cbbVerifyLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbVerifyLevel.FormattingEnabled = true;
            this.cbbVerifyLevel.Location = new System.Drawing.Point(318, 23);
            this.cbbVerifyLevel.Name = "cbbVerifyLevel";
            this.cbbVerifyLevel.Size = new System.Drawing.Size(121, 20);
            this.cbbVerifyLevel.TabIndex = 45;
            // 
            // lblAuthenLevel
            // 
            this.lblAuthenLevel.AutoSize = true;
            this.lblAuthenLevel.Location = new System.Drawing.Point(239, 27);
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
            this.grbFP.Location = new System.Drawing.Point(354, 144);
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
            this.chkIdentify.Location = new System.Drawing.Point(19, 53);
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
            this.grbCard.Controls.Add(this.txtCardNumber);
            this.grbCard.Controls.Add(this.lsbCard);
            this.grbCard.Enabled = false;
            this.grbCard.Location = new System.Drawing.Point(354, 232);
            this.grbCard.Name = "grbCard";
            this.grbCard.Size = new System.Drawing.Size(469, 89);
            this.grbCard.TabIndex = 47;
            this.grbCard.TabStop = false;
            this.grbCard.Text = "Card Infomation";
            // 
            // btnDelCard
            // 
            this.btnDelCard.Location = new System.Drawing.Point(240, 65);
            this.btnDelCard.Name = "btnDelCard";
            this.btnDelCard.Size = new System.Drawing.Size(75, 23);
            this.btnDelCard.TabIndex = 3;
            this.btnDelCard.Text = "Delete";
            this.btnDelCard.UseVisualStyleBackColor = true;
            this.btnDelCard.Click += new System.EventHandler(this.btnDelCard_Click);
            // 
            // btnAddCard
            // 
            this.btnAddCard.Location = new System.Drawing.Point(240, 36);
            this.btnAddCard.Name = "btnAddCard";
            this.btnAddCard.Size = new System.Drawing.Size(75, 23);
            this.btnAddCard.TabIndex = 3;
            this.btnAddCard.Text = "Add";
            this.btnAddCard.UseVisualStyleBackColor = true;
            this.btnAddCard.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnReadCard
            // 
            this.btnReadCard.Location = new System.Drawing.Point(159, 36);
            this.btnReadCard.Name = "btnReadCard";
            this.btnReadCard.Size = new System.Drawing.Size(75, 23);
            this.btnReadCard.TabIndex = 3;
            this.btnReadCard.Text = "Read";
            this.btnReadCard.UseVisualStyleBackColor = true;
            this.btnReadCard.Click += new System.EventHandler(this.btnReadCard_Click);
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Location = new System.Drawing.Point(19, 36);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(131, 21);
            this.txtCardNumber.TabIndex = 2;
            // 
            // lsbCard
            // 
            this.lsbCard.FormattingEnabled = true;
            this.lsbCard.ItemHeight = 12;
            this.lsbCard.Location = new System.Drawing.Point(321, 36);
            this.lsbCard.Name = "lsbCard";
            this.lsbCard.Size = new System.Drawing.Size(131, 52);
            this.lsbCard.TabIndex = 1;
            this.lsbCard.SelectedIndexChanged += new System.EventHandler(this.lsbCard_SelectedIndexChanged);
            // 
            // grbPw
            // 
            this.grbPw.Controls.Add(this.lblTConfirmPwd);
            this.grbPw.Controls.Add(this.lblTInputPwd);
            this.grbPw.Controls.Add(this.txtTConfirmPwd);
            this.grbPw.Controls.Add(this.txtTInputPwd);
            this.grbPw.Enabled = false;
            this.grbPw.Location = new System.Drawing.Point(354, 329);
            this.grbPw.Name = "grbPw";
            this.grbPw.Size = new System.Drawing.Size(469, 64);
            this.grbPw.TabIndex = 48;
            this.grbPw.TabStop = false;
            this.grbPw.Text = "PIN Infomation";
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
            this.grbPicture.Location = new System.Drawing.Point(1040, 33);
            this.grbPicture.Name = "grbPicture";
            this.grbPicture.Size = new System.Drawing.Size(172, 212);
            this.grbPicture.TabIndex = 49;
            this.grbPicture.TabStop = false;
            this.grbPicture.Text = "Picture Infomation";
            // 
            // picUserPicture
            // 
            this.picUserPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUserPicture.Location = new System.Drawing.Point(9, 28);
            this.picUserPicture.Name = "picUserPicture";
            this.picUserPicture.Size = new System.Drawing.Size(154, 145);
            this.picUserPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picUserPicture.TabIndex = 0;
            this.picUserPicture.TabStop = false;
            // 
            // btnDeletePicture
            // 
            this.btnDeletePicture.Location = new System.Drawing.Point(87, 179);
            this.btnDeletePicture.Name = "btnDeletePicture";
            this.btnDeletePicture.Size = new System.Drawing.Size(75, 23);
            this.btnDeletePicture.TabIndex = 3;
            this.btnDeletePicture.Text = "Delete";
            this.btnDeletePicture.UseVisualStyleBackColor = true;
            this.btnDeletePicture.Click += new System.EventHandler(this.btnDeletePicture_Click);
            // 
            // btnAddPicture
            // 
            this.btnAddPicture.Location = new System.Drawing.Point(6, 179);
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
            this.chkAdminUser.Location = new System.Drawing.Point(354, 412);
            this.chkAdminUser.Name = "chkAdminUser";
            this.chkAdminUser.Size = new System.Drawing.Size(90, 16);
            this.chkAdminUser.TabIndex = 50;
            this.chkAdminUser.Text = "Admin User";
            this.chkAdminUser.UseVisualStyleBackColor = true;
            this.chkAdminUser.Visible = false;
            this.chkAdminUser.CheckedChanged += new System.EventHandler(this.chkAdminUser_CheckedChanged);
            // 
            // grbFace
            // 
            this.grbFace.Controls.Add(this.chkFaceIndentify);
            this.grbFace.Controls.Add(this.btnDeleteFace);
            this.grbFace.Controls.Add(this.btnAddFace);
            this.grbFace.Controls.Add(this.btnRegFace);
            this.grbFace.Enabled = false;
            this.grbFace.Location = new System.Drawing.Point(1233, 72);
            this.grbFace.Name = "grbFace";
            this.grbFace.Size = new System.Drawing.Size(469, 68);
            this.grbFace.TabIndex = 51;
            this.grbFace.TabStop = false;
            this.grbFace.Text = "Face Infomation";
            this.grbFace.Visible = false;
            // 
            // chkFaceIndentify
            // 
            this.chkFaceIndentify.AutoSize = true;
            this.chkFaceIndentify.Checked = true;
            this.chkFaceIndentify.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFaceIndentify.Location = new System.Drawing.Point(21, 31);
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
            this.btnDeleteFace.Location = new System.Drawing.Point(322, 24);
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
            this.btnAddFace.Location = new System.Drawing.Point(241, 24);
            this.btnAddFace.Name = "btnAddFace";
            this.btnAddFace.Size = new System.Drawing.Size(75, 23);
            this.btnAddFace.TabIndex = 3;
            this.btnAddFace.Text = "Add";
            this.btnAddFace.UseVisualStyleBackColor = true;
            this.btnAddFace.Click += new System.EventHandler(this.btnAddFace_Click);
            // 
            // btnRegFace
            // 
            this.btnRegFace.Location = new System.Drawing.Point(159, 24);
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
            this.groupBox5.Location = new System.Drawing.Point(354, 53);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(469, 85);
            this.groupBox5.TabIndex = 52;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Authentication Type";
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.Location = new System.Drawing.Point(318, 57);
            this.chkFace.Name = "chkFace";
            this.chkFace.Size = new System.Drawing.Size(52, 16);
            this.chkFace.TabIndex = 46;
            this.chkFace.Text = "Face";
            this.chkFace.UseVisualStyleBackColor = true;
            this.chkFace.Visible = false;
            this.chkFace.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkPw
            // 
            this.chkPw.AutoSize = true;
            this.chkPw.Location = new System.Drawing.Point(210, 57);
            this.chkPw.Name = "chkPw";
            this.chkPw.Size = new System.Drawing.Size(44, 16);
            this.chkPw.TabIndex = 46;
            this.chkPw.Text = "PIN";
            this.chkPw.UseVisualStyleBackColor = true;
            this.chkPw.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.Location = new System.Drawing.Point(132, 57);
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
            this.chkFP.Location = new System.Drawing.Point(21, 57);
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
            this.label1.Location = new System.Drawing.Point(19, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 12);
            this.label1.TabIndex = 42;
            this.label1.Text = "Combination";
            // 
            // cbbAuthCombination
            // 
            this.cbbAuthCombination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAuthCombination.FormattingEnabled = true;
            this.cbbAuthCombination.Location = new System.Drawing.Point(110, 22);
            this.cbbAuthCombination.Name = "cbbAuthCombination";
            this.cbbAuthCombination.Size = new System.Drawing.Size(121, 20);
            this.cbbAuthCombination.TabIndex = 44;
            this.cbbAuthCombination.SelectedIndexChanged += new System.EventHandler(this.cbbRegLevel_SelectedIndexChanged);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.pnlTop.Location = new System.Drawing.Point(1037, 286);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(28, 40);
            this.pnlTop.TabIndex = 53;
            this.pnlTop.Visible = false;
            this.pnlTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.pnlTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseMove);
            // 
            // picLogo
            // 
            this.picLogo.Image = global::BEManager.Properties.Resources.AVIGILON_LOGO;
            this.picLogo.Location = new System.Drawing.Point(1037, 251);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(158, 24);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseDown);
            this.picLogo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTop_MouseMove);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label4.Location = new System.Drawing.Point(244, 469);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 14);
            this.label4.TabIndex = 54;
            this.label4.Text = "Powered by Virdi";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(105, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 19);
            this.label5.TabIndex = 56;
            this.label5.Text = "USER REGISTRATION";
            // 
            // button1
            // 
            this.button1.Image = global::BEManager.Properties.Resources.fp30;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(22, 312);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(303, 43);
            this.button1.TabIndex = 57;
            this.button1.Text = "Fingerprint";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnEnroll_Click);
            // 
            // btnAdvanced
            // 
            this.btnAdvanced.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAdvanced.Location = new System.Drawing.Point(22, 361);
            this.btnAdvanced.Name = "btnAdvanced";
            this.btnAdvanced.Size = new System.Drawing.Size(303, 43);
            this.btnAdvanced.TabIndex = 57;
            this.btnAdvanced.Text = "Advanced Enroll >>";
            this.btnAdvanced.UseVisualStyleBackColor = true;
            this.btnAdvanced.Click += new System.EventHandler(this.btnEnrollEx_Click);
            // 
            // button3
            // 
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.Location = new System.Drawing.Point(22, 410);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(303, 43);
            this.button3.TabIndex = 57;
            this.button3.Text = "Cancel";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(657, 412);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(166, 36);
            this.btnSave.TabIndex = 58;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnClose.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1033, 436);
            this.btnClose.MouseDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(68)))), ((int)(((byte)(113)))));
            this.btnClose.MouseEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(170)))));
            this.btnClose.MouseLeaveColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(303, 43);
            this.btnClose.TabIndex = 55;
            this.btnClose.Tag = "";
            this.btnClose.Text = "Cancel";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.Visible = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnEnrollEx
            // 
            this.btnEnrollEx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnEnrollEx.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnrollEx.ForeColor = System.Drawing.Color.White;
            this.btnEnrollEx.Location = new System.Drawing.Point(1033, 385);
            this.btnEnrollEx.MouseDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(68)))), ((int)(((byte)(113)))));
            this.btnEnrollEx.MouseEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(170)))));
            this.btnEnrollEx.MouseLeaveColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnEnrollEx.Name = "btnEnrollEx";
            this.btnEnrollEx.Size = new System.Drawing.Size(303, 43);
            this.btnEnrollEx.TabIndex = 55;
            this.btnEnrollEx.Tag = "";
            this.btnEnrollEx.Text = "Advanced Enroll >>";
            this.btnEnrollEx.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEnrollEx.Visible = false;
            this.btnEnrollEx.Click += new System.EventHandler(this.btnEnrollEx_Click);
            // 
            // btnEnroll
            // 
            this.btnEnroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnEnroll.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnroll.ForeColor = System.Drawing.Color.White;
            this.btnEnroll.Location = new System.Drawing.Point(1033, 334);
            this.btnEnroll.MouseDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(68)))), ((int)(((byte)(113)))));
            this.btnEnroll.MouseEnterColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(170)))));
            this.btnEnroll.MouseLeaveColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(93)))), ((int)(((byte)(170)))));
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(303, 43);
            this.btnEnroll.TabIndex = 55;
            this.btnEnroll.Tag = "";
            this.btnEnroll.Text = "Enroll";
            this.btnEnroll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEnroll.Visible = false;
            this.btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            // 
            // RegUserFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(840, 491);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnAdvanced);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnEnrollEx);
            this.Controls.Add(this.btnEnroll);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.grbFace);
            this.Controls.Add(this.chkAdminUser);
            this.Controls.Add(this.grbPicture);
            this.Controls.Add(this.grbPw);
            this.Controls.Add(this.grbCard);
            this.Controls.Add(this.grbFP);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.txtUserID);
            this.DoubleBuffered = true;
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
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.RegUserFm_Paint);
            this.Resize += new System.EventHandler(this.RegUserFm_Resize);
            this.Controls.SetChildIndex(this.txtUserID, 0);
            this.Controls.SetChildIndex(this.txtUserName, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.grbFP, 0);
            this.Controls.SetChildIndex(this.grbCard, 0);
            this.Controls.SetChildIndex(this.grbPw, 0);
            this.Controls.SetChildIndex(this.grbPicture, 0);
            this.Controls.SetChildIndex(this.chkAdminUser, 0);
            this.Controls.SetChildIndex(this.grbFace, 0);
            this.Controls.SetChildIndex(this.groupBox5, 0);
            this.Controls.SetChildIndex(this.pnlTop, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.btnEnroll, 0);
            this.Controls.SetChildIndex(this.btnEnrollEx, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.btnAdvanced, 0);
            this.Controls.SetChildIndex(this.button3, 0);
            this.Controls.SetChildIndex(this.picLogo, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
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
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtUserID;
        public System.Windows.Forms.TextBox txtUserName;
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
        private System.Windows.Forms.TextBox txtCardNumber;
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
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label4;
        private ucColorButton btnEnroll;
        private ucColorButton btnEnrollEx;
        private ucColorButton btnClose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnAdvanced;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSave;

    }
}