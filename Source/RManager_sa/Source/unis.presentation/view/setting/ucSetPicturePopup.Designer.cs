namespace unis.presentation.view.setting
{
    partial class ucSetPicturePopup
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
            this.lblMaxCount = new System.Windows.Forms.Label();
            this.lblWndSize = new System.Windows.Forms.Label();
            this.lblCloseTime = new System.Windows.Forms.Label();
            this.lsvTerminalList = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label4 = new System.Windows.Forms.Label();
            this.grbTerminalList = new unis.controls.GradationGroupBox();
            this.chkRegPictureMain = new unis.controls.CheckBoxEx();
            this.grbPopLocation = new unis.controls.GradationGroupBox();
            this.lblPosY = new System.Windows.Forms.Label();
            this.lblPosX = new System.Windows.Forms.Label();
            this.txtPosY = new unis.controls.TextBoxEx();
            this.txtPosX = new unis.controls.TextBoxEx();
            this.chkAutoPosition = new unis.controls.CheckBoxEx();
            this.lblMessage = new unis.controls.RibbonLabel();
            this.txtCloseTime = new unis.controls.TextBoxEx();
            this.txtWndSize = new unis.controls.TextBoxEx();
            this.txtMaxCount = new unis.controls.TextBoxEx();
            this.chkTopMost = new unis.controls.CheckBoxEx();
            this.chkOnlySuccess = new unis.controls.CheckBoxEx();
            this.grbTerminalList.SuspendLayout();
            this.grbPopLocation.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMaxCount
            // 
            this.lblMaxCount.AutoSize = true;
            this.lblMaxCount.Location = new System.Drawing.Point(15, 15);
            this.lblMaxCount.Name = "lblMaxCount";
            this.lblMaxCount.Size = new System.Drawing.Size(160, 12);
            this.lblMaxCount.TabIndex = 1;
            this.lblMaxCount.Text = "#화면 표시 최대 개수 (0~50)";
            // 
            // lblWndSize
            // 
            this.lblWndSize.AutoSize = true;
            this.lblWndSize.Location = new System.Drawing.Point(15, 45);
            this.lblWndSize.Name = "lblWndSize";
            this.lblWndSize.Size = new System.Drawing.Size(110, 12);
            this.lblWndSize.TabIndex = 1;
            this.lblWndSize.Text = "#윈도우 크기 (0~2)";
            // 
            // lblCloseTime
            // 
            this.lblCloseTime.AutoSize = true;
            this.lblCloseTime.Location = new System.Drawing.Point(15, 70);
            this.lblCloseTime.Name = "lblCloseTime";
            this.lblCloseTime.Size = new System.Drawing.Size(150, 12);
            this.lblCloseTime.TabIndex = 1;
            this.lblCloseTime.Text = "#자동 사라짐 시간 (0~500)";
            // 
            // lsvTerminalList
            // 
            this.lsvTerminalList.CheckBoxes = true;
            this.lsvTerminalList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name});
            this.lsvTerminalList.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminalList.FullRowSelect = true;
            this.lsvTerminalList.GridLines = true;
            this.lsvTerminalList.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvTerminalList.Location = new System.Drawing.Point(13, 32);
            this.lsvTerminalList.Message = null;
            this.lsvTerminalList.Name = "lsvTerminalList";
            this.lsvTerminalList.Size = new System.Drawing.Size(269, 405);
            this.lsvTerminalList.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvTerminalList.SortList = true;
            this.lsvTerminalList.TabIndex = 2;
            this.lsvTerminalList.UseCompatibleStateImageBehavior = false;
            this.lsvTerminalList.View = System.Windows.Forms.View.Details;
            this.lsvTerminalList.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lsvTerminalList_ItemChecked);
            this.lsvTerminalList.MouseEnter += new System.EventHandler(this.lsvTerminalList_MouseEnter);
            // 
            // col_check
            // 
            this.col_check.Text = "Check";
            this.col_check.Width = 35;
            // 
            // col_id
            // 
            this.col_id.Text = "Terminal ID";
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 77;
            // 
            // col_name
            // 
            this.col_name.Text = "Name";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 128;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(330, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "sec";
            // 
            // grbTerminalList
            // 
            this.grbTerminalList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grbTerminalList.BackgroundColor = System.Drawing.Color.White;
            this.grbTerminalList.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbTerminalList.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbTerminalList.BorderColor = System.Drawing.Color.Silver;
            this.grbTerminalList.BorderThickness = 1F;
            this.grbTerminalList.Controls.Add(this.lsvTerminalList);
            this.grbTerminalList.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbTerminalList.GroupImage = null;
            this.grbTerminalList.GroupTitle = "팝업할 단말기 리스트";
            this.grbTerminalList.Location = new System.Drawing.Point(377, 13);
            this.grbTerminalList.Name = "grbTerminalList";
            this.grbTerminalList.Padding = new System.Windows.Forms.Padding(20);
            this.grbTerminalList.PaintGroupBox = false;
            this.grbTerminalList.RoundCorners = 10;
            this.grbTerminalList.ShadowColor = System.Drawing.Color.DarkGray;
            this.grbTerminalList.ShadowControl = false;
            this.grbTerminalList.ShadowThickness = 3;
            this.grbTerminalList.Size = new System.Drawing.Size(296, 449);
            this.grbTerminalList.TabIndex = 4;
            this.grbTerminalList.TabStop = false;
            // 
            // chkRegPictureMain
            // 
            this.chkRegPictureMain.AutoSize = true;
            this.chkRegPictureMain.BackColor = System.Drawing.Color.Transparent;
            this.chkRegPictureMain.Checked = false;
            this.chkRegPictureMain.CheckedImg = null;
            this.chkRegPictureMain.CheckText = "#등록된 사진을 메인으로";
            this.chkRegPictureMain.Location = new System.Drawing.Point(17, 98);
            this.chkRegPictureMain.Name = "chkRegPictureMain";
            this.chkRegPictureMain.NotCheckedImg = null;
            this.chkRegPictureMain.Size = new System.Drawing.Size(189, 19);
            this.chkRegPictureMain.TabIndex = 6;
            this.chkRegPictureMain.CheckedChanged += new System.EventHandler(this.chkRegPictureMain_CheckedChanged);
            this.chkRegPictureMain.MouseEnter += new System.EventHandler(this.chkRegPictureMain_MouseEnter);
            // 
            // grbPopLocation
            // 
            this.grbPopLocation.BackgroundColor = System.Drawing.Color.White;
            this.grbPopLocation.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbPopLocation.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbPopLocation.BorderColor = System.Drawing.Color.Silver;
            this.grbPopLocation.BorderThickness = 1F;
            this.grbPopLocation.Controls.Add(this.lblPosY);
            this.grbPopLocation.Controls.Add(this.lblPosX);
            this.grbPopLocation.Controls.Add(this.txtPosY);
            this.grbPopLocation.Controls.Add(this.txtPosX);
            this.grbPopLocation.Controls.Add(this.chkAutoPosition);
            this.grbPopLocation.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbPopLocation.GroupImage = null;
            this.grbPopLocation.GroupTitle = "#팝업 위치";
            this.grbPopLocation.Location = new System.Drawing.Point(3, 185);
            this.grbPopLocation.Name = "grbPopLocation";
            this.grbPopLocation.Padding = new System.Windows.Forms.Padding(20);
            this.grbPopLocation.PaintGroupBox = false;
            this.grbPopLocation.RoundCorners = 10;
            this.grbPopLocation.ShadowColor = System.Drawing.Color.DarkGray;
            this.grbPopLocation.ShadowControl = false;
            this.grbPopLocation.ShadowThickness = 3;
            this.grbPopLocation.Size = new System.Drawing.Size(368, 86);
            this.grbPopLocation.TabIndex = 7;
            this.grbPopLocation.TabStop = false;
            // 
            // lblPosY
            // 
            this.lblPosY.AutoSize = true;
            this.lblPosY.Location = new System.Drawing.Point(140, 55);
            this.lblPosY.Name = "lblPosY";
            this.lblPosY.Size = new System.Drawing.Size(43, 12);
            this.lblPosY.TabIndex = 2;
            this.lblPosY.Text = "#Y좌표";
            // 
            // lblPosX
            // 
            this.lblPosX.AutoSize = true;
            this.lblPosX.Location = new System.Drawing.Point(12, 55);
            this.lblPosX.Name = "lblPosX";
            this.lblPosX.Size = new System.Drawing.Size(43, 12);
            this.lblPosX.TabIndex = 2;
            this.lblPosX.Text = "#X좌표";
            // 
            // txtPosY
            // 
            this.txtPosY.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPosY.ExceptChar = null;
            this.txtPosY.Location = new System.Drawing.Point(201, 51);
            this.txtPosY.MaxLength = 4;
            this.txtPosY.Name = "txtPosY";
            this.txtPosY.Size = new System.Drawing.Size(60, 21);
            this.txtPosY.TabIndex = 1;
            this.txtPosY.Text = "0";
            this.txtPosY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPosY.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPosY.WaterMarkContensText = "";
            this.txtPosY.TextChanged += new System.EventHandler(this.txtPosY_TextChanged);
            this.txtPosY.MouseEnter += new System.EventHandler(this.txtPosY_MouseEnter);
            // 
            // txtPosX
            // 
            this.txtPosX.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtPosX.ExceptChar = null;
            this.txtPosX.Location = new System.Drawing.Point(63, 51);
            this.txtPosX.MaxLength = 4;
            this.txtPosX.Name = "txtPosX";
            this.txtPosX.Size = new System.Drawing.Size(60, 21);
            this.txtPosX.TabIndex = 1;
            this.txtPosX.Text = "0";
            this.txtPosX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPosX.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtPosX.WaterMarkContensText = "";
            this.txtPosX.TextChanged += new System.EventHandler(this.txtPosX_TextChanged);
            this.txtPosX.MouseEnter += new System.EventHandler(this.txtPosX_MouseEnter);
            // 
            // chkAutoPosition
            // 
            this.chkAutoPosition.AutoSize = true;
            this.chkAutoPosition.BackColor = System.Drawing.Color.Transparent;
            this.chkAutoPosition.Checked = false;
            this.chkAutoPosition.CheckedImg = null;
            this.chkAutoPosition.CheckText = "#자동 위치 조절";
            this.chkAutoPosition.Location = new System.Drawing.Point(14, 30);
            this.chkAutoPosition.Name = "chkAutoPosition";
            this.chkAutoPosition.NotCheckedImg = null;
            this.chkAutoPosition.Size = new System.Drawing.Size(141, 19);
            this.chkAutoPosition.TabIndex = 0;
            this.chkAutoPosition.CheckedChanged += new System.EventHandler(this.chkAutoPosition_CheckedChanged);
            this.chkAutoPosition.MouseEnter += new System.EventHandler(this.chkAutoPosition_MouseEnter);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblMessage.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.lblMessage.BackColorScheme = unis.controls.BackColorSchemeType.OSXLightGray;
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Location = new System.Drawing.Point(0, 470);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.ShowShadow = false;
            this.lblMessage.Size = new System.Drawing.Size(690, 50);
            this.lblMessage.TabIndex = 5;
            this.lblMessage.TextAlign = unis.controls.TextAlignStyle.TAlignLeftMiddle;
            // 
            // txtCloseTime
            // 
            this.txtCloseTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtCloseTime.ExceptChar = null;
            this.txtCloseTime.Location = new System.Drawing.Point(197, 66);
            this.txtCloseTime.MaxLength = 3;
            this.txtCloseTime.Name = "txtCloseTime";
            this.txtCloseTime.Size = new System.Drawing.Size(127, 21);
            this.txtCloseTime.TabIndex = 0;
            this.txtCloseTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCloseTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtCloseTime.WaterMarkContensText = "";
            this.txtCloseTime.TextChanged += new System.EventHandler(this.txtCloseTime_TextChanged);
            this.txtCloseTime.MouseEnter += new System.EventHandler(this.txtCloseTime_MouseEnter);
            // 
            // txtWndSize
            // 
            this.txtWndSize.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtWndSize.ExceptChar = null;
            this.txtWndSize.Location = new System.Drawing.Point(197, 41);
            this.txtWndSize.MaxLength = 1;
            this.txtWndSize.Name = "txtWndSize";
            this.txtWndSize.Size = new System.Drawing.Size(127, 21);
            this.txtWndSize.TabIndex = 0;
            this.txtWndSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWndSize.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtWndSize.WaterMarkContensText = "";
            this.txtWndSize.TextChanged += new System.EventHandler(this.txtWndSize_TextChanged);
            this.txtWndSize.MouseEnter += new System.EventHandler(this.txtWndSize_MouseEnter);
            // 
            // txtMaxCount
            // 
            this.txtMaxCount.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMaxCount.ExceptChar = null;
            this.txtMaxCount.Location = new System.Drawing.Point(197, 11);
            this.txtMaxCount.MaxLength = 2;
            this.txtMaxCount.Name = "txtMaxCount";
            this.txtMaxCount.Size = new System.Drawing.Size(127, 21);
            this.txtMaxCount.TabIndex = 0;
            this.txtMaxCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaxCount.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMaxCount.WaterMarkContensText = "";
            this.txtMaxCount.TextChanged += new System.EventHandler(this.txtMaxCount_TextChanged);
            this.txtMaxCount.MouseEnter += new System.EventHandler(this.txtMaxCount_MouseEnter);
            // 
            // chkTopMost
            // 
            this.chkTopMost.AutoSize = true;
            this.chkTopMost.BackColor = System.Drawing.Color.Transparent;
            this.chkTopMost.Checked = false;
            this.chkTopMost.CheckedImg = null;
            this.chkTopMost.CheckText = "#최상의 폼으로";
            this.chkTopMost.Location = new System.Drawing.Point(17, 120);
            this.chkTopMost.Name = "chkTopMost";
            this.chkTopMost.NotCheckedImg = null;
            this.chkTopMost.Size = new System.Drawing.Size(109, 19);
            this.chkTopMost.TabIndex = 6;
            this.chkTopMost.CheckedChanged += new System.EventHandler(this.chkTopMost_CheckedChanged);
            this.chkTopMost.MouseEnter += new System.EventHandler(this.chkTopMost_MouseEnter);
            // 
            // chkOnlySuccess
            // 
            this.chkOnlySuccess.AutoSize = true;
            this.chkOnlySuccess.BackColor = System.Drawing.Color.Transparent;
            this.chkOnlySuccess.Checked = false;
            this.chkOnlySuccess.CheckedImg = null;
            this.chkOnlySuccess.CheckText = "#인증 성공만";
            this.chkOnlySuccess.Location = new System.Drawing.Point(17, 145);
            this.chkOnlySuccess.Name = "chkOnlySuccess";
            this.chkOnlySuccess.NotCheckedImg = null;
            this.chkOnlySuccess.Size = new System.Drawing.Size(109, 19);
            this.chkOnlySuccess.TabIndex = 6;
            this.chkOnlySuccess.CheckedChanged += new System.EventHandler(this.chkOnlySuccess_CheckedChanged);
            this.chkOnlySuccess.MouseEnter += new System.EventHandler(this.chkTopMost_MouseEnter);
            // 
            // ucSetPicturePopup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grbPopLocation);
            this.Controls.Add(this.chkOnlySuccess);
            this.Controls.Add(this.chkTopMost);
            this.Controls.Add(this.chkRegPictureMain);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.grbTerminalList);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblCloseTime);
            this.Controls.Add(this.lblWndSize);
            this.Controls.Add(this.lblMaxCount);
            this.Controls.Add(this.txtCloseTime);
            this.Controls.Add(this.txtWndSize);
            this.Controls.Add(this.txtMaxCount);
            this.Name = "ucSetPicturePopup";
            this.Size = new System.Drawing.Size(690, 520);
            this.Load += new System.EventHandler(this.ucSetPicturePopup_Load);
            this.MouseEnter += new System.EventHandler(this.ucSetPicturePopup_MouseEnter);
            this.grbTerminalList.ResumeLayout(false);
            this.grbPopLocation.ResumeLayout(false);
            this.grbPopLocation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.TextBoxEx txtMaxCount;
        private unis.controls.TextBoxEx txtWndSize;
        private unis.controls.TextBoxEx txtCloseTime;
        private System.Windows.Forms.Label lblMaxCount;
        private System.Windows.Forms.Label lblWndSize;
        private System.Windows.Forms.Label lblCloseTime;
        private unis.controls.ListViewEx lsvTerminalList;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Label label4;
        private unis.controls.GradationGroupBox grbTerminalList;
        private unis.controls.RibbonLabel lblMessage;
        private unis.controls.CheckBoxEx chkRegPictureMain;
        private unis.controls.GradationGroupBox grbPopLocation;
        private System.Windows.Forms.Label lblPosY;
        private System.Windows.Forms.Label lblPosX;
        private unis.controls.TextBoxEx txtPosY;
        private unis.controls.TextBoxEx txtPosX;
        private unis.controls.CheckBoxEx chkAutoPosition;
        private unis.controls.CheckBoxEx chkTopMost;
        private controls.CheckBoxEx chkOnlySuccess;
    }
}
