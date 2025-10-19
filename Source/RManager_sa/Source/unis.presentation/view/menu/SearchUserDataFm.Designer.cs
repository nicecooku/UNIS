namespace unis.presentation.view.menu
{
    partial class SearchUserDataFm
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
            this.components = new System.ComponentModel.Container();
            this.cbbTarget = new System.Windows.Forms.ComboBox();
            this.cbbDetail = new unis.controls.ComboBoxEx();
            this.cbbCode = new unis.controls.ComboBoxEx();
            this.lblTarget = new System.Windows.Forms.Label();
            this.lblDetail = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grbAuthType = new System.Windows.Forms.GroupBox();
            this.chkMobileKey = new System.Windows.Forms.CheckBox();
            this.chkCard = new System.Windows.Forms.CheckBox();
            this.chkFpCard = new System.Windows.Forms.CheckBox();
            this.chkFace = new System.Windows.Forms.CheckBox();
            this.chkPW = new System.Windows.Forms.CheckBox();
            this.chkFP = new System.Windows.Forms.CheckBox();
            this.lblCombination = new System.Windows.Forms.Label();
            this.cbAndor = new System.Windows.Forms.ComboBox();
            this.chkAllSearch = new System.Windows.Forms.CheckBox();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSendTerminal = new unis.controls.ColorButton();
            this.btnExportToUSB = new unis.controls.ColorButton();
            this.btnSaveFile = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.lsvData = new unis.controls.ListViewEx();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkIncludeAuthData = new System.Windows.Forms.CheckBox();
            this.cbbName = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.chkIris = new System.Windows.Forms.CheckBox();
            this.grbAuthType.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbTarget
            // 
            this.cbbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTarget.FormattingEnabled = true;
            this.cbbTarget.Location = new System.Drawing.Point(102, 10);
            this.cbbTarget.Name = "cbbTarget";
            this.cbbTarget.Size = new System.Drawing.Size(121, 20);
            this.cbbTarget.TabIndex = 5;
            this.cbbTarget.SelectedIndexChanged += new System.EventHandler(this.cbbTarget_SelectedIndexChanged);
            // 
            // cbbDetail
            // 
            this.cbbDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDetail.FormattingEnabled = true;
            this.cbbDetail.Location = new System.Drawing.Point(102, 39);
            this.cbbDetail.Name = "cbbDetail";
            this.cbbDetail.Size = new System.Drawing.Size(121, 20);
            this.cbbDetail.TabIndex = 5;
            this.cbbDetail.SelectedIndexChanged += new System.EventHandler(this.cbbDetail_SelectedIndexChanged);
            // 
            // cbbCode
            // 
            this.cbbCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCode.FormattingEnabled = true;
            this.cbbCode.Location = new System.Drawing.Point(286, 39);
            this.cbbCode.Name = "cbbCode";
            this.cbbCode.Size = new System.Drawing.Size(182, 20);
            this.cbbCode.Sorted = true;
            this.cbbCode.TabIndex = 5;
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(7, 14);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(63, 12);
            this.lblTarget.TabIndex = 6;
            this.lblTarget.Text = "#조건 지정";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Location = new System.Drawing.Point(7, 42);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(63, 12);
            this.lblDetail.TabIndex = 6;
            this.lblDetail.Text = "#세부 지정";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(238, 43);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 6;
            this.lblCode.Text = "#코드";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(40, 740);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(41, 12);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Ready";
            // 
            // grbAuthType
            // 
            this.grbAuthType.Controls.Add(this.chkIris);
            this.grbAuthType.Controls.Add(this.chkMobileKey);
            this.grbAuthType.Controls.Add(this.chkCard);
            this.grbAuthType.Controls.Add(this.chkFpCard);
            this.grbAuthType.Controls.Add(this.chkFace);
            this.grbAuthType.Controls.Add(this.chkPW);
            this.grbAuthType.Controls.Add(this.chkFP);
            this.grbAuthType.Controls.Add(this.lblCombination);
            this.grbAuthType.Controls.Add(this.cbAndor);
            this.grbAuthType.Controls.Add(this.chkAllSearch);
            this.grbAuthType.Location = new System.Drawing.Point(477, 3);
            this.grbAuthType.Name = "grbAuthType";
            this.grbAuthType.Size = new System.Drawing.Size(533, 72);
            this.grbAuthType.TabIndex = 62;
            this.grbAuthType.TabStop = false;
            // 
            // chkMobileKey
            // 
            this.chkMobileKey.AutoSize = true;
            this.chkMobileKey.Location = new System.Drawing.Point(396, 50);
            this.chkMobileKey.Name = "chkMobileKey";
            this.chkMobileKey.Size = new System.Drawing.Size(84, 16);
            this.chkMobileKey.TabIndex = 3;
            this.chkMobileKey.Text = "MobileKey";
            this.chkMobileKey.UseVisualStyleBackColor = true;
            this.chkMobileKey.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkCard
            // 
            this.chkCard.AutoSize = true;
            this.chkCard.Location = new System.Drawing.Point(342, 50);
            this.chkCard.Name = "chkCard";
            this.chkCard.Size = new System.Drawing.Size(51, 16);
            this.chkCard.TabIndex = 3;
            this.chkCard.Text = "Card";
            this.chkCard.UseVisualStyleBackColor = true;
            this.chkCard.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkFpCard
            // 
            this.chkFpCard.AutoSize = true;
            this.chkFpCard.Location = new System.Drawing.Point(258, 50);
            this.chkFpCard.Name = "chkFpCard";
            this.chkFpCard.Size = new System.Drawing.Size(72, 16);
            this.chkFpCard.TabIndex = 3;
            this.chkFpCard.Text = "FP_Card";
            this.chkFpCard.UseVisualStyleBackColor = true;
            this.chkFpCard.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkFace
            // 
            this.chkFace.AutoSize = true;
            this.chkFace.Location = new System.Drawing.Point(192, 50);
            this.chkFace.Name = "chkFace";
            this.chkFace.Size = new System.Drawing.Size(52, 16);
            this.chkFace.TabIndex = 3;
            this.chkFace.Text = "Face";
            this.chkFace.UseVisualStyleBackColor = true;
            this.chkFace.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkPW
            // 
            this.chkPW.AutoSize = true;
            this.chkPW.Location = new System.Drawing.Point(102, 50);
            this.chkPW.Name = "chkPW";
            this.chkPW.Size = new System.Drawing.Size(81, 16);
            this.chkPW.TabIndex = 3;
            this.chkPW.Text = "Password";
            this.chkPW.UseVisualStyleBackColor = true;
            this.chkPW.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // chkFP
            // 
            this.chkFP.AutoSize = true;
            this.chkFP.Location = new System.Drawing.Point(16, 50);
            this.chkFP.Name = "chkFP";
            this.chkFP.Size = new System.Drawing.Size(83, 16);
            this.chkFP.TabIndex = 3;
            this.chkFP.Text = "Fingerprint";
            this.chkFP.UseVisualStyleBackColor = true;
            this.chkFP.CheckedChanged += new System.EventHandler(this.chkAuthType_CheckedChanged);
            // 
            // lblCombination
            // 
            this.lblCombination.AutoSize = true;
            this.lblCombination.Location = new System.Drawing.Point(14, 26);
            this.lblCombination.Name = "lblCombination";
            this.lblCombination.Size = new System.Drawing.Size(35, 12);
            this.lblCombination.TabIndex = 2;
            this.lblCombination.Text = "#조합";
            // 
            // cbAndor
            // 
            this.cbAndor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAndor.FormattingEnabled = true;
            this.cbAndor.Location = new System.Drawing.Point(110, 22);
            this.cbAndor.Name = "cbAndor";
            this.cbAndor.Size = new System.Drawing.Size(84, 20);
            this.cbAndor.TabIndex = 1;
            // 
            // chkAllSearch
            // 
            this.chkAllSearch.AutoSize = true;
            this.chkAllSearch.Location = new System.Drawing.Point(17, 3);
            this.chkAllSearch.Name = "chkAllSearch";
            this.chkAllSearch.Size = new System.Drawing.Size(98, 16);
            this.chkAllSearch.TabIndex = 0;
            this.chkAllSearch.Text = "chkAllSearch";
            this.chkAllSearch.UseVisualStyleBackColor = true;
            this.chkAllSearch.CheckedChanged += new System.EventHandler(this.chkAllSearch_CheckedChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(943, 261);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(115, 25);
            this.btnDelete.TabIndex = 60;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(943, 385);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(115, 25);
            this.btnClose.TabIndex = 59;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSendTerminal
            // 
            this.btnSendTerminal.AccessibleDescription = "";
            this.btnSendTerminal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSendTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSendTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSendTerminal.ButtonText = "#단말로 전송";
            this.btnSendTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnSendTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSendTerminal.Location = new System.Drawing.Point(943, 354);
            this.btnSendTerminal.Name = "btnSendTerminal";
            this.btnSendTerminal.Size = new System.Drawing.Size(115, 25);
            this.btnSendTerminal.TabIndex = 59;
            this.btnSendTerminal.Click += new System.EventHandler(this.btnSendTerminal_Click);
            // 
            // btnExportToUSB
            // 
            this.btnExportToUSB.AccessibleDescription = "";
            this.btnExportToUSB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportToUSB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnExportToUSB.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnExportToUSB.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnExportToUSB.ButtonText = "#USB로 내보내기";
            this.btnExportToUSB.ButtonTextColor = System.Drawing.Color.White;
            this.btnExportToUSB.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnExportToUSB.Location = new System.Drawing.Point(943, 323);
            this.btnExportToUSB.Name = "btnExportToUSB";
            this.btnExportToUSB.Size = new System.Drawing.Size(115, 25);
            this.btnExportToUSB.TabIndex = 59;
            this.btnExportToUSB.Click += new System.EventHandler(this.btnExportToUSB_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.AccessibleDescription = "";
            this.btnSaveFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonText = "#파일 저장";
            this.btnSaveFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSaveFile.Location = new System.Drawing.Point(943, 292);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(115, 25);
            this.btnSaveFile.TabIndex = 58;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(943, 230);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(115, 25);
            this.btnSearch.TabIndex = 61;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.CheckBoxes = true;
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.White;
            this.lsvData.Location = new System.Drawing.Point(40, 229);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(897, 509);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 7;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.chkIncludeAuthData);
            this.panel1.Controls.Add(this.grbAuthType);
            this.panel1.Controls.Add(this.lblDetail);
            this.panel1.Controls.Add(this.cbbName);
            this.panel1.Controls.Add(this.cbbTarget);
            this.panel1.Controls.Add(this.lblTarget);
            this.panel1.Controls.Add(this.cbbCode);
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Controls.Add(this.lblCode);
            this.panel1.Controls.Add(this.cbbDetail);
            this.panel1.Location = new System.Drawing.Point(40, 120);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1016, 107);
            this.panel1.TabIndex = 63;
            // 
            // chkIncludeAuthData
            // 
            this.chkIncludeAuthData.AutoSize = true;
            this.chkIncludeAuthData.Location = new System.Drawing.Point(9, 71);
            this.chkIncludeAuthData.Name = "chkIncludeAuthData";
            this.chkIncludeAuthData.Size = new System.Drawing.Size(222, 16);
            this.chkIncludeAuthData.TabIndex = 63;
            this.chkIncludeAuthData.Text = "# 데이터 내보내기 시 인증 메체 포함";
            this.chkIncludeAuthData.UseVisualStyleBackColor = true;
            this.chkIncludeAuthData.CheckedChanged += new System.EventHandler(this.chkIncludeAuthData_CheckedChanged);
            // 
            // cbbName
            // 
            this.cbbName.FormattingEnabled = true;
            this.cbbName.Location = new System.Drawing.Point(286, 10);
            this.cbbName.Name = "cbbName";
            this.cbbName.Size = new System.Drawing.Size(182, 20);
            this.cbbName.TabIndex = 5;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(238, 14);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "#이름";
            // 
            // timer_event
            // 
            this.timer_event.Interval = 20000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // chkIris
            // 
            this.chkIris.AutoSize = true;
            this.chkIris.Location = new System.Drawing.Point(481, 50);
            this.chkIris.Name = "chkIris";
            this.chkIris.Size = new System.Drawing.Size(41, 16);
            this.chkIris.TabIndex = 4;
            this.chkIris.Text = "Iris";
            this.chkIris.UseVisualStyleBackColor = true;
            // 
            // SearchUserDataFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(1017, 65);
            this.ClientSize = new System.Drawing.Size(1097, 768);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSendTerminal);
            this.Controls.Add(this.btnExportToUSB);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lsvData);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(1024, 768);
            this.Name = "SearchUserDataFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchDataFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SearchUserDataFm_FormClosing);
            this.Load += new System.EventHandler(this.SearchDataFm_Load);
            this.Move += new System.EventHandler(this.SearchUserDataFm_Move);
            this.Resize += new System.EventHandler(this.SearchUserDataFm_Resize);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.btnSaveFile, 0);
            this.Controls.SetChildIndex(this.btnExportToUSB, 0);
            this.Controls.SetChildIndex(this.btnSendTerminal, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.grbAuthType.ResumeLayout(false);
            this.grbAuthType.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbTarget;
        private unis.controls.ComboBoxEx cbbDetail;
        private unis.controls.ComboBoxEx cbbCode;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.Label lblDetail;
        private System.Windows.Forms.Label lblCode;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.Label lblStatus;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnExportToUSB;
        private unis.controls.ColorButton btnSaveFile;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnSendTerminal;
        private unis.controls.ColorButton btnClose;
        private System.Windows.Forms.GroupBox grbAuthType;
        private System.Windows.Forms.CheckBox chkMobileKey;
        private System.Windows.Forms.CheckBox chkCard;
        private System.Windows.Forms.CheckBox chkFpCard;
        private System.Windows.Forms.CheckBox chkFace;
        private System.Windows.Forms.CheckBox chkPW;
        private System.Windows.Forms.CheckBox chkFP;
        private System.Windows.Forms.Label lblCombination;
        private System.Windows.Forms.ComboBox cbAndor;
        private System.Windows.Forms.CheckBox chkAllSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cbbName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Timer timer_event;
        private System.Windows.Forms.CheckBox chkIncludeAuthData;
        private System.Windows.Forms.CheckBox chkIris;
    }
}