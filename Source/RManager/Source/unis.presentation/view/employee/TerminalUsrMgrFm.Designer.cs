namespace unis.presentation.view.employee
{
    partial class TerminalUsrMgrFm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TerminalUsrMgrFm));
            this.cbbTerminal = new unis.controls.ComboBoxEx();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnUpLoad = new unis.controls.PictureBoxEx();
            this.lsvUser = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_class = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnLoad = new unis.controls.ColorButton();
            this.btnAllDelete = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnSave = new System.Windows.Forms.PictureBox();
            this.txtFind = new unis.controls.WaterMarkText();
            this.codeHelper = new unis.controls.PopupHelpCtrl();
            this.lblFind = new System.Windows.Forms.Label();
            this.chkConfirmUser = new unis.controls.CheckBoxEx();
            this.grbOption = new System.Windows.Forms.GroupBox();
            this.chkCheckDupleFA = new unis.controls.CheckBoxEx();
            this.chkCheckDupleFP = new unis.controls.CheckBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpLoad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).BeginInit();
            this.grbOption.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbTerminal
            // 
            this.cbbTerminal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTerminal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTerminal.FormattingEnabled = true;
            this.cbbTerminal.Location = new System.Drawing.Point(119, 126);
            this.cbbTerminal.Name = "cbbTerminal";
            this.cbbTerminal.Size = new System.Drawing.Size(459, 20);
            this.cbbTerminal.Sorted = true;
            this.cbbTerminal.TabIndex = 9;
            this.cbbTerminal.SelectedIndexChanged += new System.EventHandler(this.cbbTerminal_SelectedIndexChanged);
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Location = new System.Drawing.Point(40, 129);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.Size = new System.Drawing.Size(47, 12);
            this.lblTerminal.TabIndex = 10;
            this.lblTerminal.Text = "#단말기";
            // 
            // timer_event
            // 
            this.timer_event.Interval = 30000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(12, 572);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(834, 16);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(717, 552);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(11, 12);
            this.lblCount.TabIndex = 13;
            this.lblCount.Text = "0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(725, 323);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 32;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnUpLoad
            // 
            this.btnUpLoad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpLoad.BackColor = System.Drawing.Color.Transparent;
            this.btnUpLoad.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnUpLoad.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnUpLoad.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnUpLoad.ButtonEnter = null;
            this.btnUpLoad.ButtonLeave = null;
            this.btnUpLoad.ButtonText = "#가져오기";
            this.btnUpLoad.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpLoad.ButtonTextColor = System.Drawing.Color.White;
            this.btnUpLoad.ButtonTextSize = 9;
            this.btnUpLoad.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnUpLoad.Location = new System.Drawing.Point(725, 217);
            this.btnUpLoad.Name = "btnUpLoad";
            this.btnUpLoad.Size = new System.Drawing.Size(100, 25);
            this.btnUpLoad.TabIndex = 31;
            this.btnUpLoad.TabStop = false;
            this.btnUpLoad.Click += new System.EventHandler(this.btnUpLoad_Click);
            // 
            // lsvUser
            // 
            this.lsvUser.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvUser.CheckBoxes = true;
            this.lsvUser.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_type,
            this.col_accGroup,
            this.col_class,
            this.col_status,
            this.col_remark});
            this.lsvUser.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvUser.FullRowSelect = true;
            this.lsvUser.GridLinesColor = System.Drawing.Color.White;
            this.lsvUser.Location = new System.Drawing.Point(40, 237);
            this.lsvUser.Message = null;
            this.lsvUser.Name = "lsvUser";
            this.lsvUser.Size = new System.Drawing.Size(668, 332);
            this.lsvUser.SortList = true;
            this.lsvUser.TabIndex = 8;
            this.lsvUser.UseCompatibleStateImageBehavior = false;
            this.lsvUser.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 29;
            // 
            // col_id
            // 
            this.col_id.Text = "I D";
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "Name";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 100;
            // 
            // col_type
            // 
            this.col_type.Text = "Type";
            this.col_type.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_type.Width = 110;
            // 
            // col_accGroup
            // 
            this.col_accGroup.Text = "Access Group";
            this.col_accGroup.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_accGroup.Width = 100;
            // 
            // col_class
            // 
            this.col_class.Text = "Class";
            this.col_class.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_class.Width = 70;
            // 
            // col_status
            // 
            this.col_status.Text = "Status";
            this.col_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_status.Width = 112;
            // 
            // col_remark
            // 
            this.col_remark.Text = "Remark";
            // 
            // btnLoad
            // 
            this.btnLoad.AccessibleDescription = "";
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLoad.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnLoad.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnLoad.ButtonText = "#불러오기";
            this.btnLoad.ButtonTextColor = System.Drawing.Color.White;
            this.btnLoad.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnLoad.Location = new System.Drawing.Point(608, 124);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(100, 25);
            this.btnLoad.TabIndex = 30;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnAllDelete
            // 
            this.btnAllDelete.AccessibleDescription = "";
            this.btnAllDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAllDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnAllDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnAllDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAllDelete.ButtonText = "#전체 삭제";
            this.btnAllDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnAllDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnAllDelete.Location = new System.Drawing.Point(725, 279);
            this.btnAllDelete.Name = "btnAllDelete";
            this.btnAllDelete.Size = new System.Drawing.Size(100, 25);
            this.btnAllDelete.TabIndex = 30;
            this.btnAllDelete.Click += new System.EventHandler(this.btnAllDelete_Click);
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
            this.btnDelete.Location = new System.Drawing.Point(725, 248);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 25);
            this.btnDelete.TabIndex = 30;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Image = global::unis.presentation.Properties.Resources.FloppyDisk;
            this.btnSave.Location = new System.Drawing.Point(639, 50);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(20, 20);
            this.btnSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnSave.TabIndex = 33;
            this.btnSave.TabStop = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(77, 19);
            this.txtFind.MaxLength = 30;
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(559, 21);
            this.txtFind.TabIndex = 34;
            this.txtFind.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtFind.WaterMarkContensText = "";
            this.txtFind.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFind_KeyPress);
            // 
            // codeHelper
            // 
            this.codeHelper.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.codeHelper.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("codeHelper.BackgroundImage")));
            this.codeHelper.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.codeHelper.F1HelpText = "";
            this.codeHelper.Location = new System.Drawing.Point(814, 496);
            this.codeHelper.MaximumSize = new System.Drawing.Size(25, 25);
            this.codeHelper.MessageText = "Error Code";
            this.codeHelper.Name = "codeHelper";
            this.codeHelper.Size = new System.Drawing.Size(15, 15);
            this.codeHelper.TabIndex = 70;
            this.codeHelper.TextFontName = "Segoe UI";
            this.codeHelper.TitleText = "Count Info";
            this.codeHelper.Visible = false;
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(16, 23);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 71;
            this.lblFind.Text = "#검색";
            // 
            // chkConfirmUser
            // 
            this.chkConfirmUser.BackColor = System.Drawing.Color.Transparent;
            this.chkConfirmUser.Checked = false;
            this.chkConfirmUser.CheckedImg = null;
            this.chkConfirmUser.CheckText = "# 삭제 시 사용자 확인";
            this.chkConfirmUser.Location = new System.Drawing.Point(372, 51);
            this.chkConfirmUser.Name = "chkConfirmUser";
            this.chkConfirmUser.NotCheckedImg = null;
            this.chkConfirmUser.Size = new System.Drawing.Size(164, 16);
            this.chkConfirmUser.TabIndex = 72;
            // 
            // grbOption
            // 
            this.grbOption.Controls.Add(this.txtFind);
            this.grbOption.Controls.Add(this.chkCheckDupleFA);
            this.grbOption.Controls.Add(this.chkCheckDupleFP);
            this.grbOption.Controls.Add(this.chkConfirmUser);
            this.grbOption.Controls.Add(this.btnSave);
            this.grbOption.Controls.Add(this.lblFind);
            this.grbOption.Location = new System.Drawing.Point(42, 155);
            this.grbOption.Name = "grbOption";
            this.grbOption.Size = new System.Drawing.Size(666, 76);
            this.grbOption.TabIndex = 73;
            this.grbOption.TabStop = false;
            this.grbOption.Text = "#옵션";
            // 
            // chkCheckDupleFA
            // 
            this.chkCheckDupleFA.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckDupleFA.Checked = false;
            this.chkCheckDupleFA.CheckedImg = null;
            this.chkCheckDupleFA.CheckText = "# 얼굴 중복 체크";
            this.chkCheckDupleFA.Location = new System.Drawing.Point(195, 51);
            this.chkCheckDupleFA.Name = "chkCheckDupleFA";
            this.chkCheckDupleFA.NotCheckedImg = null;
            this.chkCheckDupleFA.Size = new System.Drawing.Size(164, 16);
            this.chkCheckDupleFA.TabIndex = 72;
            // 
            // chkCheckDupleFP
            // 
            this.chkCheckDupleFP.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckDupleFP.Checked = false;
            this.chkCheckDupleFP.CheckedImg = null;
            this.chkCheckDupleFP.CheckText = "# 지문 중복 체크";
            this.chkCheckDupleFP.Location = new System.Drawing.Point(18, 51);
            this.chkCheckDupleFP.Name = "chkCheckDupleFP";
            this.chkCheckDupleFP.NotCheckedImg = null;
            this.chkCheckDupleFP.Size = new System.Drawing.Size(164, 16);
            this.chkCheckDupleFP.TabIndex = 72;
            // 
            // TerminalUsrMgrFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "#단말기에 저장되어 있는 사용자 정보를 조회 및 서버로 가져올 수 있습니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(778, 65);
            this.ClientSize = new System.Drawing.Size(858, 600);
            this.Controls.Add(this.grbOption);
            this.Controls.Add(this.codeHelper);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnUpLoad);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cbbTerminal);
            this.Controls.Add(this.lsvUser);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnAllDelete);
            this.Controls.Add(this.btnDelete);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.Name = "TerminalUsrMgrFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "#단말기 사용자 관리";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TerminalUsrMgrFm_FormClosing);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnAllDelete, 0);
            this.Controls.SetChildIndex(this.btnLoad, 0);
            this.Controls.SetChildIndex(this.lblTerminal, 0);
            this.Controls.SetChildIndex(this.lsvUser, 0);
            this.Controls.SetChildIndex(this.cbbTerminal, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.lblCount, 0);
            this.Controls.SetChildIndex(this.btnUpLoad, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.codeHelper, 0);
            this.Controls.SetChildIndex(this.grbOption, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnUpLoad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSave)).EndInit();
            this.grbOption.ResumeLayout(false);
            this.grbOption.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvUser;
        private unis.controls.ComboBoxEx cbbTerminal;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.ColumnHeader col_accGroup;
        private System.Windows.Forms.ColumnHeader col_class;
        private System.Windows.Forms.ColumnHeader col_status;
        private System.Windows.Forms.Timer timer_event;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCount;
        private unis.controls.ColorButton btnLoad;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnAllDelete;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnUpLoad;
        private System.Windows.Forms.PictureBox btnSave;
        private controls.WaterMarkText txtFind;
        private controls.PopupHelpCtrl codeHelper;
        private System.Windows.Forms.Label lblFind;
        private controls.CheckBoxEx chkConfirmUser;
        private System.Windows.Forms.GroupBox grbOption;
        private controls.CheckBoxEx chkCheckDupleFA;
        private controls.CheckBoxEx chkCheckDupleFP;
        private System.Windows.Forms.ColumnHeader col_remark;
    }
}
