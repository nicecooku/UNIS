namespace unis.presentation.view.work.wizard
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
            this.chkSetEmp = new unis.controls.CheckBoxEx();
            this.chkRegPay = new unis.controls.CheckBoxEx();
            this.lblWorkCode = new System.Windows.Forms.Label();
            this.lblWorkName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // chkSetEmp
            // 
            this.chkSetEmp.BackColor = System.Drawing.Color.Transparent;
            this.chkSetEmp.Checked = true;
            this.chkSetEmp.CheckedImg = null;
            this.chkSetEmp.CheckText = "#사원 근태 지정";
            this.chkSetEmp.Location = new System.Drawing.Point(101, 136);
            this.chkSetEmp.Name = "chkSetEmp";
            this.chkSetEmp.NotCheckedImg = null;
            this.chkSetEmp.Size = new System.Drawing.Size(125, 16);
            this.chkSetEmp.TabIndex = 2;
            // 
            // chkRegPay
            // 
            this.chkRegPay.BackColor = System.Drawing.Color.Transparent;
            this.chkRegPay.Checked = false;
            this.chkRegPay.CheckedImg = null;
            this.chkRegPay.CheckText = "#근태 지급액 등록";
            this.chkRegPay.Location = new System.Drawing.Point(101, 158);
            this.chkRegPay.Name = "chkRegPay";
            this.chkRegPay.NotCheckedImg = null;
            this.chkRegPay.Size = new System.Drawing.Size(125, 16);
            this.chkRegPay.TabIndex = 2;
            // 
            // lblWorkCode
            // 
            this.lblWorkCode.AutoSize = true;
            this.lblWorkCode.Location = new System.Drawing.Point(99, 59);
            this.lblWorkCode.Name = "lblWorkCode";
            this.lblWorkCode.Size = new System.Drawing.Size(119, 12);
            this.lblWorkCode.TabIndex = 34;
            this.lblWorkCode.Text = "#근무 시간 등록 코드";
            // 
            // lblWorkName
            // 
            this.lblWorkName.AutoSize = true;
            this.lblWorkName.Location = new System.Drawing.Point(99, 87);
            this.lblWorkName.Name = "lblWorkName";
            this.lblWorkName.Size = new System.Drawing.Size(91, 12);
            this.lblWorkName.TabIndex = 35;
            this.lblWorkName.Text = "#근무 시간 명칭";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(256, 57);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(232, 21);
            this.txtCode.TabIndex = 30;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(256, 84);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(232, 21);
            this.txtName.TabIndex = 31;
            // 
            // ucFinish
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblWorkCode);
            this.Controls.Add(this.lblWorkName);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.chkRegPay);
            this.Controls.Add(this.chkSetEmp);
            this.Name = "ucFinish";
            this.Size = new System.Drawing.Size(690, 300);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWorkCode;
        private System.Windows.Forms.Label lblWorkName;
        public System.Windows.Forms.TextBox txtCode;
        public System.Windows.Forms.TextBox txtName;
        public controls.CheckBoxEx chkSetEmp;
        public controls.CheckBoxEx chkRegPay;
    }
}
