namespace unis.presentation.view.work.wizard
{
    partial class ucSpecificTime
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblWorkTimeName = new System.Windows.Forms.Label();
            this.lblInoutMode = new System.Windows.Forms.Label();
            this.lsvWork = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblWorkTimeCode = new System.Windows.Forms.Label();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnRegist = new unis.presentation.ucSubBtn();
            this.cbbInoutMode = new unis.controls.CustomComboBox();
            this.txtCode = new unis.controls.TextBoxEx();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(271, 40);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(232, 21);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.txtWorkName_TextChanged);
            // 
            // lblWorkTimeName
            // 
            this.lblWorkTimeName.AutoSize = true;
            this.lblWorkTimeName.Location = new System.Drawing.Point(114, 43);
            this.lblWorkTimeName.Name = "lblWorkTimeName";
            this.lblWorkTimeName.Size = new System.Drawing.Size(91, 12);
            this.lblWorkTimeName.TabIndex = 0;
            this.lblWorkTimeName.Text = "#근무 시간 명칭";
            // 
            // lblInoutMode
            // 
            this.lblInoutMode.AutoSize = true;
            this.lblInoutMode.Location = new System.Drawing.Point(114, 69);
            this.lblInoutMode.Name = "lblInoutMode";
            this.lblInoutMode.Size = new System.Drawing.Size(103, 12);
            this.lblInoutMode.TabIndex = 0;
            this.lblInoutMode.Text = "#출퇴근 인증 모드";
            // 
            // lsvWork
            // 
            this.lsvWork.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvWork.FullRowSelect = true;
            this.lsvWork.GridLines = true;
            this.lsvWork.Location = new System.Drawing.Point(111, 146);
            this.lsvWork.Name = "lsvWork";
            this.lsvWork.Size = new System.Drawing.Size(462, 148);
            this.lsvWork.TabIndex = 6;
            this.lsvWork.UseCompatibleStateImageBehavior = false;
            this.lsvWork.View = System.Windows.Forms.View.Details;
            // 
            // col_code
            // 
            this.col_code.Text = "#근무 시간 코드";
            this.col_code.Width = 124;
            // 
            // col_name
            // 
            this.col_name.Text = "#근무시간 명칭";
            this.col_name.Width = 272;
            // 
            // lblWorkTimeCode
            // 
            this.lblWorkTimeCode.AutoSize = true;
            this.lblWorkTimeCode.Location = new System.Drawing.Point(114, 15);
            this.lblWorkTimeCode.Name = "lblWorkTimeCode";
            this.lblWorkTimeCode.Size = new System.Drawing.Size(119, 12);
            this.lblWorkTimeCode.TabIndex = 0;
            this.lblWorkTimeCode.Text = "#근무 시간 등록 코드";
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
            this.btnDelete.Location = new System.Drawing.Point(493, 115);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 5;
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
            this.btnRegist.Location = new System.Drawing.Point(377, 115);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(110, 25);
            this.btnRegist.TabIndex = 4;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
            // 
            // cbbInoutMode
            // 
            this.cbbInoutMode.BackColor = System.Drawing.Color.White;
            this.cbbInoutMode.CheckText = "";
            this.cbbInoutMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cbbInoutMode.Location = new System.Drawing.Point(271, 67);
            this.cbbInoutMode.Name = "cbbInoutMode";
            this.cbbInoutMode.SelectedIndex = -1;
            this.cbbInoutMode.Size = new System.Drawing.Size(232, 20);
            this.cbbInoutMode.TabIndex = 3;
            this.cbbInoutMode.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // txtCode
            // 
            this.txtCode.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtCode.ExceptChar = null;
            this.txtCode.Location = new System.Drawing.Point(271, 13);
            this.txtCode.MaxLength = 2;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(232, 21);
            this.txtCode.TabIndex = 2;
            this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
            // 
            // ucSpecificTime
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.lsvWork);
            this.Controls.Add(this.lblInoutMode);
            this.Controls.Add(this.lblWorkTimeCode);
            this.Controls.Add(this.lblWorkTimeName);
            this.Controls.Add(this.cbbInoutMode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtName);
            this.Name = "ucSpecificTime";
            this.Size = new System.Drawing.Size(690, 300);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWorkTimeName;
        private System.Windows.Forms.Label lblInoutMode;
        private ucSubBtn btnDelete;
        private ucSubBtn btnRegist;
        private System.Windows.Forms.ListView lsvWork;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        public System.Windows.Forms.TextBox txtName;
        public controls.CustomComboBox cbbInoutMode;
        public unis.controls.TextBoxEx txtCode;
        private System.Windows.Forms.Label lblWorkTimeCode;
    }
}
