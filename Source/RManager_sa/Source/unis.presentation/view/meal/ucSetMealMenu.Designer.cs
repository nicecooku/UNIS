namespace unis.presentation.view.meal
{
    partial class ucSetMealMenu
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
            this.btnRegMealsCode = new unis.controls.LabelEx();
            this.btnRegMealPay = new unis.controls.LabelEx();
            this.btnWizard = new unis.controls.LabelEx();
            this.btnSetCode = new unis.controls.LabelEx();
            this.timer_close = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btnRegMealsCode
            // 
            this.btnRegMealsCode.AutoSize = true;
            this.btnRegMealsCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegMealsCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegMealsCode.Location = new System.Drawing.Point(321, 16);
            this.btnRegMealsCode.Name = "btnRegMealsCode";
            this.btnRegMealsCode.Size = new System.Drawing.Size(63, 12);
            this.btnRegMealsCode.TabIndex = 11;
            this.btnRegMealsCode.Text = "#식수 코드";
            this.btnRegMealsCode.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegMealsCode.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegMealsCode.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRegMealsCode.TextLength = 9F;
            this.btnRegMealsCode.Click += new System.EventHandler(this.btnRegMealsCode_Click);
            this.btnRegMealsCode.MouseEnter += new System.EventHandler(this.ucSetMealMenu_MouseEnter);
            // 
            // btnRegMealPay
            // 
            this.btnRegMealPay.AutoSize = true;
            this.btnRegMealPay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegMealPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegMealPay.Location = new System.Drawing.Point(468, 16);
            this.btnRegMealPay.Name = "btnRegMealPay";
            this.btnRegMealPay.Size = new System.Drawing.Size(75, 12);
            this.btnRegMealPay.TabIndex = 12;
            this.btnRegMealPay.Text = "#식단가 설정";
            this.btnRegMealPay.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegMealPay.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegMealPay.TextEnterColor = System.Drawing.Color.Empty;
            this.btnRegMealPay.TextLength = 9F;
            this.btnRegMealPay.Click += new System.EventHandler(this.btnRegMealPay_Click);
            this.btnRegMealPay.MouseEnter += new System.EventHandler(this.ucSetMealMenu_MouseEnter);
            // 
            // btnWizard
            // 
            this.btnWizard.AutoSize = true;
            this.btnWizard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnWizard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnWizard.Location = new System.Drawing.Point(74, 16);
            this.btnWizard.Name = "btnWizard";
            this.btnWizard.Size = new System.Drawing.Size(47, 12);
            this.btnWizard.TabIndex = 9;
            this.btnWizard.Text = "#마법사";
            this.btnWizard.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnWizard.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWizard.TextEnterColor = System.Drawing.Color.Empty;
            this.btnWizard.TextLength = 9F;
            this.btnWizard.Click += new System.EventHandler(this.btnWizard_Click);
            this.btnWizard.MouseEnter += new System.EventHandler(this.ucSetMealMenu_MouseEnter);
            // 
            // btnSetCode
            // 
            this.btnSetCode.AutoSize = true;
            this.btnSetCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSetCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSetCode.Location = new System.Drawing.Point(184, 16);
            this.btnSetCode.Name = "btnSetCode";
            this.btnSetCode.Size = new System.Drawing.Size(63, 12);
            this.btnSetCode.TabIndex = 10;
            this.btnSetCode.Text = "#끼니 코드";
            this.btnSetCode.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSetCode.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetCode.TextEnterColor = System.Drawing.Color.Empty;
            this.btnSetCode.TextLength = 9F;
            this.btnSetCode.Click += new System.EventHandler(this.btnSetCode_Click);
            this.btnSetCode.MouseEnter += new System.EventHandler(this.ucSetMealMenu_MouseEnter);
            // 
            // timer_close
            // 
            this.timer_close.Interval = 1000;
            this.timer_close.Tick += new System.EventHandler(this.timer_close_Tick);
            // 
            // ucSetMealMenu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnRegMealsCode);
            this.Controls.Add(this.btnRegMealPay);
            this.Controls.Add(this.btnWizard);
            this.Controls.Add(this.btnSetCode);
            this.Name = "ucSetMealMenu";
            this.Size = new System.Drawing.Size(616, 45);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ucSetMealMenu_Paint);
            this.MouseEnter += new System.EventHandler(this.ucSetMealMenu_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ucSetMealMenu_MouseLeave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.LabelEx btnRegMealsCode;
        private controls.LabelEx btnRegMealPay;
        private controls.LabelEx btnWizard;
        private controls.LabelEx btnSetCode;
        private System.Windows.Forms.Timer timer_close;
    }
}
