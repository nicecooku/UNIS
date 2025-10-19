namespace unis.presentation.view.access.wizard
{
    partial class ucSetAccGroup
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
            this.lblAccName = new System.Windows.Forms.Label();
            this.txtAccName = new System.Windows.Forms.TextBox();
            this.lblAccTime = new System.Windows.Forms.Label();
            this.txtAccTime = new System.Windows.Forms.TextBox();
            this.lblAccArea = new System.Windows.Forms.Label();
            this.txtAccArea = new System.Windows.Forms.TextBox();
            this.lblAccGroup = new System.Windows.Forms.Label();
            this.txtAccGroup = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblAccName
            // 
            this.lblAccName.AutoSize = true;
            this.lblAccName.Location = new System.Drawing.Point(27, 26);
            this.lblAccName.Name = "lblAccName";
            this.lblAccName.Size = new System.Drawing.Size(87, 12);
            this.lblAccName.TabIndex = 0;
            this.lblAccName.Text = "#출입그룹 명칭";
            // 
            // txtAccName
            // 
            this.txtAccName.Location = new System.Drawing.Point(154, 23);
            this.txtAccName.MaxLength = 30;
            this.txtAccName.Name = "txtAccName";
            this.txtAccName.Size = new System.Drawing.Size(332, 21);
            this.txtAccName.TabIndex = 1;
            this.txtAccName.TextChanged += new System.EventHandler(this.txtAccName_TextChanged);
            // 
            // lblAccTime
            // 
            this.lblAccTime.AutoSize = true;
            this.lblAccTime.Location = new System.Drawing.Point(27, 61);
            this.lblAccTime.Name = "lblAccTime";
            this.lblAccTime.Size = new System.Drawing.Size(63, 12);
            this.lblAccTime.TabIndex = 0;
            this.lblAccTime.Text = "#출입 시간";
            // 
            // txtAccTime
            // 
            this.txtAccTime.Enabled = false;
            this.txtAccTime.Location = new System.Drawing.Point(154, 58);
            this.txtAccTime.Name = "txtAccTime";
            this.txtAccTime.Size = new System.Drawing.Size(332, 21);
            this.txtAccTime.TabIndex = 1;
            // 
            // lblAccArea
            // 
            this.lblAccArea.AutoSize = true;
            this.lblAccArea.Location = new System.Drawing.Point(27, 88);
            this.lblAccArea.Name = "lblAccArea";
            this.lblAccArea.Size = new System.Drawing.Size(63, 12);
            this.lblAccArea.TabIndex = 0;
            this.lblAccArea.Text = "#출입 구역";
            // 
            // txtAccArea
            // 
            this.txtAccArea.Enabled = false;
            this.txtAccArea.Location = new System.Drawing.Point(154, 85);
            this.txtAccArea.Name = "txtAccArea";
            this.txtAccArea.Size = new System.Drawing.Size(332, 21);
            this.txtAccArea.TabIndex = 1;
            // 
            // lblAccGroup
            // 
            this.lblAccGroup.AutoSize = true;
            this.lblAccGroup.Location = new System.Drawing.Point(27, 115);
            this.lblAccGroup.Name = "lblAccGroup";
            this.lblAccGroup.Size = new System.Drawing.Size(63, 12);
            this.lblAccGroup.TabIndex = 0;
            this.lblAccGroup.Text = "#출입 그룹";
            // 
            // txtAccGroup
            // 
            this.txtAccGroup.Enabled = false;
            this.txtAccGroup.Location = new System.Drawing.Point(154, 112);
            this.txtAccGroup.Name = "txtAccGroup";
            this.txtAccGroup.Size = new System.Drawing.Size(332, 21);
            this.txtAccGroup.TabIndex = 1;
            // 
            // ucSetAccGroup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.txtAccGroup);
            this.Controls.Add(this.lblAccGroup);
            this.Controls.Add(this.txtAccArea);
            this.Controls.Add(this.lblAccArea);
            this.Controls.Add(this.txtAccTime);
            this.Controls.Add(this.lblAccTime);
            this.Controls.Add(this.txtAccName);
            this.Controls.Add(this.lblAccName);
            this.Name = "ucSetAccGroup";
            this.Size = new System.Drawing.Size(650, 310);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAccName;
        private System.Windows.Forms.Label lblAccTime;
        private System.Windows.Forms.Label lblAccArea;
        private System.Windows.Forms.Label lblAccGroup;
        public System.Windows.Forms.TextBox txtAccName;
        public System.Windows.Forms.TextBox txtAccTime;
        public System.Windows.Forms.TextBox txtAccArea;
        public System.Windows.Forms.TextBox txtAccGroup;
    }
}
