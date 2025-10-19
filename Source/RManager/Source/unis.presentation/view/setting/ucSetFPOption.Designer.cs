namespace unis.presentation.view.setting
{
    partial class ucSetFPOption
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
            this.cbbTemplateFormat = new System.Windows.Forms.ComboBox();
            this.cbbFPRegCount = new System.Windows.Forms.ComboBox();
            this.lblTemplateFormat = new System.Windows.Forms.Label();
            this.lblFPRegCount = new System.Windows.Forms.Label();
            this.lblDownFPMaxCount = new System.Windows.Forms.Label();
            this.lblFPImgSavePath = new System.Windows.Forms.Label();
            this.txtFPSavePath = new System.Windows.Forms.TextBox();
            this.btnSetFPSavePath = new System.Windows.Forms.Button();
            this.cbbDownFPMaxCount = new System.Windows.Forms.ComboBox();
            this.lblDeviceID = new System.Windows.Forms.Label();
            this.txtDeviceID = new System.Windows.Forms.TextBox();
            this.cbbCaptureQulity = new System.Windows.Forms.ComboBox();
            this.lblCaptureQulity = new System.Windows.Forms.Label();
            this.chkSaveAuthorizedFPImg = new unis.controls.CheckBoxEx();
            this.chkFillMaxRegFP = new unis.controls.CheckBoxEx();
            this.chkSaveUnAuthorizedFPImg = new unis.controls.CheckBoxEx();
            this.chkRegSameFP = new unis.controls.CheckBoxEx();
            this.btnSetFPRank = new unis.controls.RibbonButton();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.chkFindUserFromFP = new unis.controls.CheckBoxEx();
            this.cbbLFDLevel = new System.Windows.Forms.ComboBox();
            this.lblLFDLevel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbbTemplateFormat
            // 
            this.cbbTemplateFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTemplateFormat.FormattingEnabled = true;
            this.cbbTemplateFormat.Items.AddRange(new object[] {
            "UNION",
            "ISO Standard",
            "ISO Extended"});
            this.cbbTemplateFormat.Location = new System.Drawing.Point(273, 150);
            this.cbbTemplateFormat.Name = "cbbTemplateFormat";
            this.cbbTemplateFormat.Size = new System.Drawing.Size(127, 20);
            this.cbbTemplateFormat.TabIndex = 5;
            this.cbbTemplateFormat.SelectedIndexChanged += new System.EventHandler(this.cbbTemplateFormat_SelectedIndexChanged);
            this.cbbTemplateFormat.MouseEnter += new System.EventHandler(this.cbbTemplateFormat_MouseEnter);
            // 
            // cbbFPRegCount
            // 
            this.cbbFPRegCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbFPRegCount.FormattingEnabled = true;
            this.cbbFPRegCount.Location = new System.Drawing.Point(273, 176);
            this.cbbFPRegCount.Name = "cbbFPRegCount";
            this.cbbFPRegCount.Size = new System.Drawing.Size(127, 20);
            this.cbbFPRegCount.TabIndex = 5;
            this.cbbFPRegCount.SelectedIndexChanged += new System.EventHandler(this.cbbFPRegCount_SelectedIndexChanged);
            this.cbbFPRegCount.MouseEnter += new System.EventHandler(this.cbbFPRegCount_MouseEnter);
            // 
            // lblTemplateFormat
            // 
            this.lblTemplateFormat.AutoSize = true;
            this.lblTemplateFormat.Location = new System.Drawing.Point(13, 154);
            this.lblTemplateFormat.Name = "lblTemplateFormat";
            this.lblTemplateFormat.Size = new System.Drawing.Size(103, 12);
            this.lblTemplateFormat.TabIndex = 7;
            this.lblTemplateFormat.Text = "#지문 템플릿 포맷";
            this.lblTemplateFormat.MouseEnter += new System.EventHandler(this.cbbTemplateFormat_MouseEnter);
            // 
            // lblFPRegCount
            // 
            this.lblFPRegCount.AutoSize = true;
            this.lblFPRegCount.Location = new System.Drawing.Point(13, 180);
            this.lblFPRegCount.Name = "lblFPRegCount";
            this.lblFPRegCount.Size = new System.Drawing.Size(91, 12);
            this.lblFPRegCount.TabIndex = 7;
            this.lblFPRegCount.Text = "#지문 등록 개수";
            this.lblFPRegCount.MouseEnter += new System.EventHandler(this.cbbFPRegCount_MouseEnter);
            // 
            // lblDownFPMaxCount
            // 
            this.lblDownFPMaxCount.AutoSize = true;
            this.lblDownFPMaxCount.Location = new System.Drawing.Point(13, 206);
            this.lblDownFPMaxCount.Name = "lblDownFPMaxCount";
            this.lblDownFPMaxCount.Size = new System.Drawing.Size(219, 12);
            this.lblDownFPMaxCount.TabIndex = 7;
            this.lblDownFPMaxCount.Text = "#단말기로 다운로드되는 지문 최대 개수";
            this.lblDownFPMaxCount.MouseEnter += new System.EventHandler(this.cbbDownFPMaxCount_MouseEnter);
            // 
            // lblFPImgSavePath
            // 
            this.lblFPImgSavePath.AutoSize = true;
            this.lblFPImgSavePath.Location = new System.Drawing.Point(13, 319);
            this.lblFPImgSavePath.Name = "lblFPImgSavePath";
            this.lblFPImgSavePath.Size = new System.Drawing.Size(131, 12);
            this.lblFPImgSavePath.TabIndex = 7;
            this.lblFPImgSavePath.Text = "#지문 이미지 저장 경로";
            this.lblFPImgSavePath.Visible = false;
            // 
            // txtFPSavePath
            // 
            this.txtFPSavePath.Location = new System.Drawing.Point(15, 334);
            this.txtFPSavePath.Name = "txtFPSavePath";
            this.txtFPSavePath.ReadOnly = true;
            this.txtFPSavePath.Size = new System.Drawing.Size(363, 21);
            this.txtFPSavePath.TabIndex = 8;
            this.txtFPSavePath.Visible = false;
            this.txtFPSavePath.MouseEnter += new System.EventHandler(this.txtFPSavePath_MouseEnter);
            // 
            // btnSetFPSavePath
            // 
            this.btnSetFPSavePath.Location = new System.Drawing.Point(384, 332);
            this.btnSetFPSavePath.Name = "btnSetFPSavePath";
            this.btnSetFPSavePath.Size = new System.Drawing.Size(27, 23);
            this.btnSetFPSavePath.TabIndex = 9;
            this.btnSetFPSavePath.Text = "...";
            this.btnSetFPSavePath.UseVisualStyleBackColor = true;
            this.btnSetFPSavePath.Visible = false;
            this.btnSetFPSavePath.Click += new System.EventHandler(this.btnSetFPSavePath_Click);
            this.btnSetFPSavePath.MouseEnter += new System.EventHandler(this.txtFPSavePath_MouseEnter);
            // 
            // cbbDownFPMaxCount
            // 
            this.cbbDownFPMaxCount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDownFPMaxCount.FormattingEnabled = true;
            this.cbbDownFPMaxCount.Location = new System.Drawing.Point(273, 202);
            this.cbbDownFPMaxCount.Name = "cbbDownFPMaxCount";
            this.cbbDownFPMaxCount.Size = new System.Drawing.Size(127, 20);
            this.cbbDownFPMaxCount.TabIndex = 5;
            this.cbbDownFPMaxCount.SelectedIndexChanged += new System.EventHandler(this.cbbDownFPMaxCount_SelectedIndexChanged);
            this.cbbDownFPMaxCount.MouseEnter += new System.EventHandler(this.cbbDownFPMaxCount_MouseEnter);
            // 
            // lblDeviceID
            // 
            this.lblDeviceID.AutoSize = true;
            this.lblDeviceID.Location = new System.Drawing.Point(13, 398);
            this.lblDeviceID.Name = "lblDeviceID";
            this.lblDeviceID.Size = new System.Drawing.Size(64, 12);
            this.lblDeviceID.TabIndex = 7;
            this.lblDeviceID.Text = "#Device ID";
            this.lblDeviceID.Visible = false;
            // 
            // txtDeviceID
            // 
            this.txtDeviceID.Enabled = false;
            this.txtDeviceID.Location = new System.Drawing.Point(105, 394);
            this.txtDeviceID.Name = "txtDeviceID";
            this.txtDeviceID.Size = new System.Drawing.Size(100, 21);
            this.txtDeviceID.TabIndex = 10;
            this.txtDeviceID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDeviceID.Visible = false;
            this.txtDeviceID.MouseEnter += new System.EventHandler(this.txtDeviceID_MouseEnter);
            // 
            // cbbCaptureQulity
            // 
            this.cbbCaptureQulity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCaptureQulity.FormattingEnabled = true;
            this.cbbCaptureQulity.Location = new System.Drawing.Point(273, 366);
            this.cbbCaptureQulity.Name = "cbbCaptureQulity";
            this.cbbCaptureQulity.Size = new System.Drawing.Size(127, 20);
            this.cbbCaptureQulity.TabIndex = 5;
            this.cbbCaptureQulity.Visible = false;
            this.cbbCaptureQulity.SelectedIndexChanged += new System.EventHandler(this.cbbFPRegCount_SelectedIndexChanged);
            this.cbbCaptureQulity.MouseEnter += new System.EventHandler(this.cbbCaptureQulity_MouseEnter);
            // 
            // lblCaptureQulity
            // 
            this.lblCaptureQulity.AutoSize = true;
            this.lblCaptureQulity.Location = new System.Drawing.Point(13, 370);
            this.lblCaptureQulity.Name = "lblCaptureQulity";
            this.lblCaptureQulity.Size = new System.Drawing.Size(91, 12);
            this.lblCaptureQulity.TabIndex = 7;
            this.lblCaptureQulity.Text = "#Capture Qulity";
            this.lblCaptureQulity.Visible = false;
            // 
            // chkSaveAuthorizedFPImg
            // 
            this.chkSaveAuthorizedFPImg.AutoSize = true;
            this.chkSaveAuthorizedFPImg.BackColor = System.Drawing.Color.Transparent;
            this.chkSaveAuthorizedFPImg.Checked = false;
            this.chkSaveAuthorizedFPImg.CheckedImg = null;
            this.chkSaveAuthorizedFPImg.CheckText = "#인증 성공한 지문 이미지 저장";
            this.chkSaveAuthorizedFPImg.Location = new System.Drawing.Point(15, 295);
            this.chkSaveAuthorizedFPImg.Name = "chkSaveAuthorizedFPImg";
            this.chkSaveAuthorizedFPImg.NotCheckedImg = null;
            this.chkSaveAuthorizedFPImg.Size = new System.Drawing.Size(193, 19);
            this.chkSaveAuthorizedFPImg.TabIndex = 4;
            this.chkSaveAuthorizedFPImg.Visible = false;
            this.chkSaveAuthorizedFPImg.CheckedChanged += new System.EventHandler(this.chkSaveAuthorizedFPImg_CheckedChanged);
            this.chkSaveAuthorizedFPImg.MouseEnter += new System.EventHandler(this.chkSaveAuthorizedFPImg_MouseEnter);
            // 
            // chkFillMaxRegFP
            // 
            this.chkFillMaxRegFP.AutoSize = true;
            this.chkFillMaxRegFP.BackColor = System.Drawing.Color.Transparent;
            this.chkFillMaxRegFP.Checked = false;
            this.chkFillMaxRegFP.CheckedImg = null;
            this.chkFillMaxRegFP.CheckText = "#최대 지문 등록 개수 입력 채움(사원용)";
            this.chkFillMaxRegFP.Location = new System.Drawing.Point(15, 90);
            this.chkFillMaxRegFP.Name = "chkFillMaxRegFP";
            this.chkFillMaxRegFP.NotCheckedImg = null;
            this.chkFillMaxRegFP.Size = new System.Drawing.Size(247, 19);
            this.chkFillMaxRegFP.TabIndex = 4;
            this.chkFillMaxRegFP.CheckedChanged += new System.EventHandler(this.chkFillMaxRegFP_CheckedChanged);
            this.chkFillMaxRegFP.MouseEnter += new System.EventHandler(this.chkFillMaxRegFP_MouseEnter);
            // 
            // chkSaveUnAuthorizedFPImg
            // 
            this.chkSaveUnAuthorizedFPImg.AutoSize = true;
            this.chkSaveUnAuthorizedFPImg.BackColor = System.Drawing.Color.Transparent;
            this.chkSaveUnAuthorizedFPImg.Checked = false;
            this.chkSaveUnAuthorizedFPImg.CheckedImg = null;
            this.chkSaveUnAuthorizedFPImg.CheckText = "#인증 실패한 지문 이미지 저장";
            this.chkSaveUnAuthorizedFPImg.Location = new System.Drawing.Point(15, 273);
            this.chkSaveUnAuthorizedFPImg.Name = "chkSaveUnAuthorizedFPImg";
            this.chkSaveUnAuthorizedFPImg.NotCheckedImg = null;
            this.chkSaveUnAuthorizedFPImg.Size = new System.Drawing.Size(193, 19);
            this.chkSaveUnAuthorizedFPImg.TabIndex = 4;
            this.chkSaveUnAuthorizedFPImg.Visible = false;
            this.chkSaveUnAuthorizedFPImg.CheckedChanged += new System.EventHandler(this.chkSaveUnAuthorizedFPImg_CheckedChanged);
            this.chkSaveUnAuthorizedFPImg.MouseEnter += new System.EventHandler(this.chkSaveUnAuthorizedFPImg_MouseEnter);
            // 
            // chkRegSameFP
            // 
            this.chkRegSameFP.AutoSize = true;
            this.chkRegSameFP.BackColor = System.Drawing.Color.Transparent;
            this.chkRegSameFP.Checked = false;
            this.chkRegSameFP.CheckedImg = null;
            this.chkRegSameFP.CheckText = "#유사지문 등록 허용함";
            this.chkRegSameFP.Location = new System.Drawing.Point(15, 68);
            this.chkRegSameFP.Name = "chkRegSameFP";
            this.chkRegSameFP.NotCheckedImg = null;
            this.chkRegSameFP.Size = new System.Drawing.Size(149, 19);
            this.chkRegSameFP.TabIndex = 4;
            this.chkRegSameFP.CheckedChanged += new System.EventHandler(this.chkRegSameFP_CheckedChanged);
            this.chkRegSameFP.MouseEnter += new System.EventHandler(this.chkRegSameFP_MouseEnter);
            // 
            // btnSetFPRank
            // 
            this.btnSetFPRank.Arrow = unis.controls.RibbonButton.e_arrow.None;
            this.btnSetFPRank.BackColor = System.Drawing.Color.Transparent;
            this.btnSetFPRank.ColorBase = System.Drawing.Color.LightGray;
            this.btnSetFPRank.ColorBaseStroke = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))), ((int)(((byte)(76)))));
            this.btnSetFPRank.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(78)))));
            this.btnSetFPRank.ColorOnStroke = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(177)))), ((int)(((byte)(118)))));
            this.btnSetFPRank.ColorPress = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSetFPRank.ColorPressStroke = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.btnSetFPRank.FadingSpeed = 35;
            this.btnSetFPRank.FlatAppearance.BorderSize = 0;
            this.btnSetFPRank.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetFPRank.GroupPos = unis.controls.RibbonButton.e_groupPos.None;
            this.btnSetFPRank.ImageLocation = unis.controls.RibbonButton.e_imagelocation.Top;
            this.btnSetFPRank.ImageOffset = 0;
            this.btnSetFPRank.IsPressed = false;
            this.btnSetFPRank.KeepPress = false;
            this.btnSetFPRank.Location = new System.Drawing.Point(15, 16);
            this.btnSetFPRank.MaxImageSize = new System.Drawing.Point(0, 0);
            this.btnSetFPRank.MenuPos = new System.Drawing.Point(0, 0);
            this.btnSetFPRank.Name = "btnSetFPRank";
            this.btnSetFPRank.Radius = 6;
            this.btnSetFPRank.ShowBase = unis.controls.RibbonButton.e_showbase.Yes;
            this.btnSetFPRank.Size = new System.Drawing.Size(234, 25);
            this.btnSetFPRank.SplitButton = unis.controls.RibbonButton.e_splitbutton.No;
            this.btnSetFPRank.SplitDistance = 0;
            this.btnSetFPRank.TabIndex = 3;
            this.btnSetFPRank.Text = "#손가락 순위 지정";
            this.btnSetFPRank.Title = "";
            this.btnSetFPRank.UseVisualStyleBackColor = true;
            this.btnSetFPRank.Click += new System.EventHandler(this.btnSetFPRank_Click);
            this.btnSetFPRank.MouseEnter += new System.EventHandler(this.btnSetFPRank_MouseEnter);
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
            this.lblMessage.Size = new System.Drawing.Size(716, 50);
            this.lblMessage.TabIndex = 2;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // chkFindUserFromFP
            // 
            this.chkFindUserFromFP.AutoSize = true;
            this.chkFindUserFromFP.BackColor = System.Drawing.Color.Transparent;
            this.chkFindUserFromFP.Checked = false;
            this.chkFindUserFromFP.CheckedImg = null;
            this.chkFindUserFromFP.CheckText = "#지문으로 사용자 검색";
            this.chkFindUserFromFP.Location = new System.Drawing.Point(15, 115);
            this.chkFindUserFromFP.Name = "chkFindUserFromFP";
            this.chkFindUserFromFP.NotCheckedImg = null;
            this.chkFindUserFromFP.Size = new System.Drawing.Size(193, 19);
            this.chkFindUserFromFP.TabIndex = 4;
            this.chkFindUserFromFP.CheckedChanged += new System.EventHandler(this.chkFindUserFromFP_CheckedChanged);
            this.chkFindUserFromFP.MouseEnter += new System.EventHandler(this.chkFindUserFromFP_MouseEnter);
            // 
            // cbbLFDLevel
            // 
            this.cbbLFDLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLFDLevel.FormattingEnabled = true;
            this.cbbLFDLevel.Items.AddRange(new object[] {
            "None",
            "Touch",
            "Low",
            "High",
            "Highest"});
            this.cbbLFDLevel.Location = new System.Drawing.Point(273, 228);
            this.cbbLFDLevel.Name = "cbbLFDLevel";
            this.cbbLFDLevel.Size = new System.Drawing.Size(127, 20);
            this.cbbLFDLevel.TabIndex = 5;
            this.cbbLFDLevel.SelectedIndexChanged += new System.EventHandler(this.cbbLFDLevel_SelectedIndexChanged);
            // 
            // lblLFDLevel
            // 
            this.lblLFDLevel.AutoSize = true;
            this.lblLFDLevel.Location = new System.Drawing.Point(13, 232);
            this.lblLFDLevel.Name = "lblLFDLevel";
            this.lblLFDLevel.Size = new System.Drawing.Size(71, 12);
            this.lblLFDLevel.TabIndex = 7;
            this.lblLFDLevel.Text = "# LFD Level";
            this.lblLFDLevel.MouseEnter += new System.EventHandler(this.cbbDownFPMaxCount_MouseEnter);
            // 
            // ucSetFPOption
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.txtDeviceID);
            this.Controls.Add(this.btnSetFPSavePath);
            this.Controls.Add(this.txtFPSavePath);
            this.Controls.Add(this.lblFPImgSavePath);
            this.Controls.Add(this.lblLFDLevel);
            this.Controls.Add(this.lblDownFPMaxCount);
            this.Controls.Add(this.lblDeviceID);
            this.Controls.Add(this.lblCaptureQulity);
            this.Controls.Add(this.lblFPRegCount);
            this.Controls.Add(this.lblTemplateFormat);
            this.Controls.Add(this.cbbCaptureQulity);
            this.Controls.Add(this.cbbLFDLevel);
            this.Controls.Add(this.cbbDownFPMaxCount);
            this.Controls.Add(this.cbbFPRegCount);
            this.Controls.Add(this.cbbTemplateFormat);
            this.Controls.Add(this.chkSaveAuthorizedFPImg);
            this.Controls.Add(this.chkFillMaxRegFP);
            this.Controls.Add(this.chkFindUserFromFP);
            this.Controls.Add(this.chkSaveUnAuthorizedFPImg);
            this.Controls.Add(this.chkRegSameFP);
            this.Controls.Add(this.btnSetFPRank);
            this.Controls.Add(this.lblMessage);
            this.Name = "ucSetFPOption";
            this.Size = new System.Drawing.Size(716, 552);
            this.MouseEnter += new System.EventHandler(this.ucSetFPOption_MouseEnter);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.RibbonButton btnSetFPRank;
        private unis.controls.CheckBoxEx chkRegSameFP;
        private unis.controls.CheckBoxEx chkFillMaxRegFP;
        private System.Windows.Forms.ComboBox cbbTemplateFormat;
        private System.Windows.Forms.ComboBox cbbFPRegCount;
        private System.Windows.Forms.Label lblTemplateFormat;
        private System.Windows.Forms.Label lblFPRegCount;
        private System.Windows.Forms.Label lblDownFPMaxCount;
        private unis.controls.CheckBoxEx chkSaveUnAuthorizedFPImg;
        private unis.controls.CheckBoxEx chkSaveAuthorizedFPImg;
        private System.Windows.Forms.Label lblFPImgSavePath;
        private System.Windows.Forms.TextBox txtFPSavePath;
        private System.Windows.Forms.Button btnSetFPSavePath;
        private System.Windows.Forms.ComboBox cbbDownFPMaxCount;
        private System.Windows.Forms.Label lblDeviceID;
        private System.Windows.Forms.TextBox txtDeviceID;
        private System.Windows.Forms.ComboBox cbbCaptureQulity;
        private System.Windows.Forms.Label lblCaptureQulity;
        private controls.CheckBoxEx chkFindUserFromFP;
        private System.Windows.Forms.ComboBox cbbLFDLevel;
        private System.Windows.Forms.Label lblLFDLevel;
    }
}
