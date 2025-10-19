namespace unis.presentation.view.work
{
    partial class ProcWorkMenuFm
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
            this.btnSearchPeriodResult = new unis.controls.LabelEx();
            this.btnSearchPersonResult = new unis.controls.LabelEx();
            this.btnModWorkResult = new unis.controls.LabelEx();
            this.btnProcEmpWork = new unis.controls.LabelEx();
            this.SuspendLayout();
            // 
            // timer_close
            // 
            this.timer_close.Interval = 1000;
            this.timer_close.Tick += new System.EventHandler(this.timer_close_Tick);
            // 
            // btnSearchPeriodResult
            // 
            this.btnSearchPeriodResult.AutoSize = true;
            this.btnSearchPeriodResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnSearchPeriodResult.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSearchPeriodResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSearchPeriodResult.Location = new System.Drawing.Point(309, 15);
            this.btnSearchPeriodResult.Name = "btnSearchPeriodResult";
            this.btnSearchPeriodResult.Size = new System.Drawing.Size(133, 14);
            this.btnSearchPeriodResult.TabIndex = 4;
            this.btnSearchPeriodResult.Text = "#기간별 근태 조회";
            this.btnSearchPeriodResult.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSearchPeriodResult.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchPeriodResult.TextLength = 10F;
            this.btnSearchPeriodResult.Click += new System.EventHandler(this.btnSearchPeriodResult_Click);
            this.btnSearchPeriodResult.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnSearchPersonResult
            // 
            this.btnSearchPersonResult.AutoSize = true;
            this.btnSearchPersonResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnSearchPersonResult.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSearchPersonResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSearchPersonResult.Location = new System.Drawing.Point(456, 15);
            this.btnSearchPersonResult.Name = "btnSearchPersonResult";
            this.btnSearchPersonResult.Size = new System.Drawing.Size(133, 14);
            this.btnSearchPersonResult.TabIndex = 5;
            this.btnSearchPersonResult.Text = "#개인별 근태 조회";
            this.btnSearchPersonResult.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnSearchPersonResult.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnSearchPersonResult.TextLength = 10F;
            this.btnSearchPersonResult.Click += new System.EventHandler(this.btnSearchPersonResult_Click);
            this.btnSearchPersonResult.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnModWorkResult
            // 
            this.btnModWorkResult.AutoSize = true;
            this.btnModWorkResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnModWorkResult.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnModWorkResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnModWorkResult.Location = new System.Drawing.Point(172, 15);
            this.btnModWorkResult.Name = "btnModWorkResult";
            this.btnModWorkResult.Size = new System.Drawing.Size(118, 14);
            this.btnModWorkResult.TabIndex = 2;
            this.btnModWorkResult.Text = "#근태 결과 수정";
            this.btnModWorkResult.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnModWorkResult.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnModWorkResult.TextLength = 10F;
            this.btnModWorkResult.Click += new System.EventHandler(this.btnModWorkResult_Click);
            this.btnModWorkResult.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // btnProcEmpWork
            // 
            this.btnProcEmpWork.AutoSize = true;
            this.btnProcEmpWork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            //this.btnProcEmpWork.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnProcEmpWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnProcEmpWork.Location = new System.Drawing.Point(44, 15);
            this.btnProcEmpWork.Name = "btnProcEmpWork";
            this.btnProcEmpWork.Size = new System.Drawing.Size(118, 14);
            this.btnProcEmpWork.TabIndex = 3;
            this.btnProcEmpWork.Text = "#사원 근태 처리";
            this.btnProcEmpWork.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(57)))));
            this.btnProcEmpWork.TextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(163)))), ((int)(((byte)(232)))), ((int)(((byte)(17)))));
            this.btnProcEmpWork.TextLength = 10F;
            this.btnProcEmpWork.Click += new System.EventHandler(this.btnProcEmpWork_Click);
            this.btnProcEmpWork.MouseEnter += new System.EventHandler(this.btn_MouseEnter);
            // 
            // ProcWorkMenuFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(616, 45);
            this.Controls.Add(this.btnSearchPeriodResult);
            this.Controls.Add(this.btnSearchPersonResult);
            this.Controls.Add(this.btnModWorkResult);
            this.Controls.Add(this.btnProcEmpWork);
            //this.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ProcWorkMenuFm";
            this.ShowInTaskbar = false;
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.Load += new System.EventHandler(this.ProcWorkMenuFm_Load);
            this.MouseEnter += new System.EventHandler(this.ProcWorkMenuFm_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ProcWorkMenuFm_MouseLeave);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timer_close;
        public controls.LabelEx btnSearchPeriodResult;
        public controls.LabelEx btnSearchPersonResult;
        public controls.LabelEx btnModWorkResult;
        public controls.LabelEx btnProcEmpWork;



    }
}