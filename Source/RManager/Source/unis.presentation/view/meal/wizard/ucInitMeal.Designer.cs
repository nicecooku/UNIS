namespace unis.presentation.view.meal
{
    partial class ucInitMeal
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
            this.rdbInit = new System.Windows.Forms.RadioButton();
            this.rdbNotInit = new System.Windows.Forms.RadioButton();
            this.lblQustion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rdbInit
            // 
            this.rdbInit.AutoSize = true;
            this.rdbInit.Location = new System.Drawing.Point(32, 78);
            this.rdbInit.Name = "rdbInit";
            this.rdbInit.Size = new System.Drawing.Size(109, 16);
            this.rdbInit.TabIndex = 2;
            this.rdbInit.Text = "#초기화 합니다.";
            this.rdbInit.UseVisualStyleBackColor = true;
            // 
            // rdbNotInit
            // 
            this.rdbNotInit.AutoSize = true;
            this.rdbNotInit.Checked = true;
            this.rdbNotInit.Location = new System.Drawing.Point(32, 100);
            this.rdbNotInit.Name = "rdbNotInit";
            this.rdbNotInit.Size = new System.Drawing.Size(281, 16);
            this.rdbNotInit.TabIndex = 2;
            this.rdbNotInit.TabStop = true;
            this.rdbNotInit.Text = "#초기화를 하지 않고 기존 코드값을 유지합니다.";
            this.rdbNotInit.UseVisualStyleBackColor = true;
            // 
            // lblQustion
            // 
            this.lblQustion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQustion.Location = new System.Drawing.Point(13, 26);
            this.lblQustion.Name = "lblQustion";
            this.lblQustion.Size = new System.Drawing.Size(723, 49);
            this.lblQustion.TabIndex = 3;
            this.lblQustion.Text = "#기존 설정값을 초기화 할려고 합니다. 한번 초기화된 설정값은 되돌릴 수 없습니다. 기존 설정된 식수 코드를 모두 초기화 하시겠습니까?";
            // 
            // ucInitMeal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.lblQustion);
            this.Controls.Add(this.rdbNotInit);
            this.Controls.Add(this.rdbInit);
            this.Name = "ucInitMeal";
            this.Size = new System.Drawing.Size(750, 230);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbNotInit;
        private System.Windows.Forms.Label lblQustion;
        public System.Windows.Forms.RadioButton rdbInit;
    }
}
