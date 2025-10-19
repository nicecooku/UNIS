namespace unis.presentation.view.access.wizard
{
    partial class ucFinish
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
            this.lsvAccGroup = new System.Windows.Forms.ListView();
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accArea = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblNewAccGroupList = new System.Windows.Forms.Label();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnRegist = new unis.presentation.ucSubBtn();
            this.chkSetUser = new unis.controls.CheckBoxEx();
            this.chkSetTerminal = new unis.controls.CheckBoxEx();
            this.SuspendLayout();
            // 
            // lsvAccGroup
            // 
            this.lsvAccGroup.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_name,
            this.col_accTime,
            this.col_accArea,
            this.col_accGroup});
            this.lsvAccGroup.FullRowSelect = true;
            this.lsvAccGroup.GridLines = true;
            this.lsvAccGroup.Location = new System.Drawing.Point(34, 45);
            this.lsvAccGroup.Name = "lsvAccGroup";
            this.lsvAccGroup.Size = new System.Drawing.Size(574, 171);
            this.lsvAccGroup.TabIndex = 8;
            this.lsvAccGroup.UseCompatibleStateImageBehavior = false;
            this.lsvAccGroup.View = System.Windows.Forms.View.Details;
            // 
            // col_name
            // 
            this.col_name.Text = "#명칭";
            this.col_name.Width = 100;
            // 
            // col_accTime
            // 
            this.col_accTime.Text = "#출입 시간";
            this.col_accTime.Width = 100;
            // 
            // col_accArea
            // 
            this.col_accArea.Text = "#출입 구역";
            this.col_accArea.Width = 100;
            // 
            // col_accGroup
            // 
            this.col_accGroup.Text = "#추입 그룹";
            this.col_accGroup.Width = 100;
            // 
            // lblNewAccGroupList
            // 
            this.lblNewAccGroupList.AutoSize = true;
            this.lblNewAccGroupList.Location = new System.Drawing.Point(34, 27);
            this.lblNewAccGroupList.Name = "lblNewAccGroupList";
            this.lblNewAccGroupList.Size = new System.Drawing.Size(131, 12);
            this.lblNewAccGroupList.TabIndex = 9;
            this.lblNewAccGroupList.Text = "#새로 생성한 출입 그룹";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.Location = new System.Drawing.Point(528, 14);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 26;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnRegist.ButtonText = "#추가 등록";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegist.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRegist.Location = new System.Drawing.Point(412, 14);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(110, 25);
            this.btnRegist.TabIndex = 25;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // chkSetUser
            // 
            this.chkSetUser.AutoSize = true;
            this.chkSetUser.BackColor = System.Drawing.Color.Transparent;
            this.chkSetUser.Checked = false;
            this.chkSetUser.CheckedImg = null;
            this.chkSetUser.CheckText = "#설정된 출입그룹을 사용자에 적용합니다.";
            this.chkSetUser.Location = new System.Drawing.Point(34, 262);
            this.chkSetUser.Name = "chkSetUser";
            this.chkSetUser.NotCheckedImg = null;
            this.chkSetUser.Size = new System.Drawing.Size(253, 19);
            this.chkSetUser.TabIndex = 7;
            // 
            // chkSetTerminal
            // 
            this.chkSetTerminal.AutoSize = true;
            this.chkSetTerminal.BackColor = System.Drawing.Color.Transparent;
            this.chkSetTerminal.Checked = false;
            this.chkSetTerminal.CheckedImg = null;
            this.chkSetTerminal.CheckText = "#설정된 출입그룹을 단말기에 적용합니다.";
            this.chkSetTerminal.Location = new System.Drawing.Point(34, 237);
            this.chkSetTerminal.Name = "chkSetTerminal";
            this.chkSetTerminal.NotCheckedImg = null;
            this.chkSetTerminal.Size = new System.Drawing.Size(253, 19);
            this.chkSetTerminal.TabIndex = 6;
            // 
            // ucFinish
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.lblNewAccGroupList);
            this.Controls.Add(this.lsvAccGroup);
            this.Controls.Add(this.chkSetUser);
            this.Controls.Add(this.chkSetTerminal);
            this.Name = "ucFinish";
            this.Size = new System.Drawing.Size(650, 310);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lsvAccGroup;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Label lblNewAccGroupList;
        private ucSubBtn btnDelete;
        private ucSubBtn btnRegist;
        private System.Windows.Forms.ColumnHeader col_accGroup;
        private System.Windows.Forms.ColumnHeader col_accArea;
        private System.Windows.Forms.ColumnHeader col_accTime;
        public controls.CheckBoxEx chkSetTerminal;
        public controls.CheckBoxEx chkSetUser;

    }
}
