namespace unis.presentation.view.work
{
    partial class SetWorkMenuFm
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
            this.timer_close = new System.Windows.Forms.Timer(this.components);
            this.btnRegPayMoney = new unis.controls.LabelEx();
            this.btnSetEmployeeWork = new unis.controls.LabelEx();
            this.btnRegWorkType = new unis.controls.LabelEx();
            this.btnWizard = new unis.controls.LabelEx();
            this.btnRegWorkShift = new unis.controls.LabelEx();
            this.SuspendLayout();
            // 
            // timer_close
            // 
            this.timer_close.Interval = 1000;
            this.timer_close.Tick += new System.EventHandler(this.timer_close_Tick);
            // 
            // btnRegPayMoney
            // 
            this.btnRegPayMoney.AutoSize = true;
            this.btnRegPayMoney.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnRegPayMoney.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRegPayMoney.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegPayMoney.Location = new System.Drawing.Point(489, 17);
            this.btnRegPayMoney.Name = "btnRegPayMoney";
            this.btnRegPayMoney.Size = new System.Drawing.Size(133, 14);
            this.btnRegPayMoney.TabIndex = 1;
            this.btnRegPayMoney.Text = "#근태 지급액 등록";
            this.btnRegPayMoney.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegPayMoney.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegPayMoney.TextLength = 10F;
            this.btnRegPayMoney.Click += new System.EventHandler(this.btnRegPayMoney_Click);
            this.btnRegPayMoney.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnSetEmployeeWork
            // 
            this.btnSetEmployeeWork.AutoSize = true;
            this.btnSetEmployeeWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnSetEmployeeWork.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSetEmployeeWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSetEmployeeWork.Location = new System.Drawing.Point(356, 17);
            this.btnSetEmployeeWork.Name = "btnSetEmployeeWork";
            this.btnSetEmployeeWork.Size = new System.Drawing.Size(118, 14);
            this.btnSetEmployeeWork.TabIndex = 1;
            this.btnSetEmployeeWork.Text = "#사원 근태 지정";
            this.btnSetEmployeeWork.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSetEmployeeWork.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSetEmployeeWork.TextLength = 10F;
            this.btnSetEmployeeWork.Click += new System.EventHandler(this.btnSetEmployeeWork_Click);
            this.btnSetEmployeeWork.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnRegWorkType
            // 
            this.btnRegWorkType.AutoSize = true;
            this.btnRegWorkType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnRegWorkType.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRegWorkType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegWorkType.Location = new System.Drawing.Point(228, 17);
            this.btnRegWorkType.Name = "btnRegWorkType";
            this.btnRegWorkType.Size = new System.Drawing.Size(112, 14);
            this.btnRegWorkType.TabIndex = 1;
            this.btnRegWorkType.Text = "#근무형태 등록";
            this.btnRegWorkType.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegWorkType.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegWorkType.TextLength = 10F;
            this.btnRegWorkType.Click += new System.EventHandler(this.btnRegWorkType_Click);
            this.btnRegWorkType.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnWizard
            // 
            this.btnWizard.AutoSize = true;
            this.btnWizard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnWizard.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnWizard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnWizard.Location = new System.Drawing.Point(21, 17);
            this.btnWizard.Name = "btnWizard";
            this.btnWizard.Size = new System.Drawing.Size(61, 14);
            this.btnWizard.TabIndex = 1;
            this.btnWizard.Text = "#마법사";
            this.btnWizard.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnWizard.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnWizard.TextLength = 10F;
            this.btnWizard.Click += new System.EventHandler(this.btnWizard_Click);
            this.btnWizard.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnRegWorkShift
            // 
            this.btnRegWorkShift.AutoSize = true;
            this.btnRegWorkShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnRegWorkShift.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRegWorkShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegWorkShift.Location = new System.Drawing.Point(100, 17);
            this.btnRegWorkShift.Name = "btnRegWorkShift";
            this.btnRegWorkShift.Size = new System.Drawing.Size(112, 14);
            this.btnRegWorkShift.TabIndex = 1;
            this.btnRegWorkShift.Text = "#근무시간 등록";
            this.btnRegWorkShift.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnRegWorkShift.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnRegWorkShift.TextLength = 10F;
            this.btnRegWorkShift.Click += new System.EventHandler(this.btnRegWorkShift_Click);
            this.btnRegWorkShift.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // SetWorkMenuFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(636, 45);
            this.Controls.Add(this.btnRegPayMoney);
            this.Controls.Add(this.btnSetEmployeeWork);
            this.Controls.Add(this.btnRegWorkType);
            this.Controls.Add(this.btnWizard);
            this.Controls.Add(this.btnRegWorkShift);
            //this.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SetWorkMenuFm";
            this.ShowInTaskbar = false;
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.Load += new System.EventHandler(this.SetWorkMenuFm_Load);
            this.MouseEnter += new System.EventHandler(this.SetWorkMenuFm_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.SetWorkMenuFm_MouseLeave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Timer timer_close;
        private unis.controls.LabelEx btnRegWorkShift;
        private unis.controls.LabelEx btnRegWorkType;
        private unis.controls.LabelEx btnSetEmployeeWork;
        private unis.controls.LabelEx btnRegPayMoney;
        private controls.LabelEx btnWizard;


    }
}