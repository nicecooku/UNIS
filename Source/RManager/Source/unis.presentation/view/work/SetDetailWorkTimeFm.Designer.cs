namespace unis.presentation.view.work
{
    partial class SetDetailWorkTimeFm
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
            this.grbSetWorkTime = new System.Windows.Forms.GroupBox();
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblTimeRate = new System.Windows.Forms.Label();
            this.lblMaxTime = new System.Windows.Forms.Label();
            this.lblDelTimeCondition = new System.Windows.Forms.Label();
            this.lblAddTimeCondition = new System.Windows.Forms.Label();
            this.lblMinTime = new System.Windows.Forms.Label();
            this.lblDelTime = new System.Windows.Forms.Label();
            this.lblAddTime = new System.Windows.Forms.Label();
            this.lblTimeUnit = new System.Windows.Forms.Label();
            this.txtTimeRate = new System.Windows.Forms.TextBox();
            this.txtMaxTime = new System.Windows.Forms.TextBox();
            this.txtMinTime = new System.Windows.Forms.TextBox();
            this.txtDelTime = new System.Windows.Forms.TextBox();
            this.txtAddTime = new System.Windows.Forms.TextBox();
            this.txtDelTimeCondition = new System.Windows.Forms.TextBox();
            this.txtAddTimeCondition = new System.Windows.Forms.TextBox();
            this.cbbTimeUnit = new System.Windows.Forms.ComboBox();
            this.grbSetSummary = new System.Windows.Forms.GroupBox();
            this.cbbSummTrans = new System.Windows.Forms.ComboBox();
            this.txtSummMinTime = new System.Windows.Forms.TextBox();
            this.txtSummMaxTime = new System.Windows.Forms.TextBox();
            this.txtDelSumm = new System.Windows.Forms.TextBox();
            this.lblSummMaxTime = new System.Windows.Forms.Label();
            this.lblSummTrans = new System.Windows.Forms.Label();
            this.lblSummMinTime = new System.Windows.Forms.Label();
            this.lblDelSummCondition = new System.Windows.Forms.Label();
            this.lblDelSumm = new System.Windows.Forms.Label();
            this.lblAddSummCondition = new System.Windows.Forms.Label();
            this.txtDelSummCondition = new System.Windows.Forms.TextBox();
            this.lblAddSumm = new System.Windows.Forms.Label();
            this.txtAddSumm = new System.Windows.Forms.TextBox();
            this.txtAddSummCondition = new System.Windows.Forms.TextBox();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnSet = new unis.controls.PictureBoxEx();
            this.grbSetWorkTime.SuspendLayout();
            this.grbSetSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSet)).BeginInit();
            this.SuspendLayout();
            // 
            // grbSetWorkTime
            // 
            this.grbSetWorkTime.Controls.Add(this.lblPercent);
            this.grbSetWorkTime.Controls.Add(this.lblTimeRate);
            this.grbSetWorkTime.Controls.Add(this.lblMaxTime);
            this.grbSetWorkTime.Controls.Add(this.lblDelTimeCondition);
            this.grbSetWorkTime.Controls.Add(this.lblAddTimeCondition);
            this.grbSetWorkTime.Controls.Add(this.lblMinTime);
            this.grbSetWorkTime.Controls.Add(this.lblDelTime);
            this.grbSetWorkTime.Controls.Add(this.lblAddTime);
            this.grbSetWorkTime.Controls.Add(this.lblTimeUnit);
            this.grbSetWorkTime.Controls.Add(this.txtTimeRate);
            this.grbSetWorkTime.Controls.Add(this.txtMaxTime);
            this.grbSetWorkTime.Controls.Add(this.txtMinTime);
            this.grbSetWorkTime.Controls.Add(this.txtDelTime);
            this.grbSetWorkTime.Controls.Add(this.txtAddTime);
            this.grbSetWorkTime.Controls.Add(this.txtDelTimeCondition);
            this.grbSetWorkTime.Controls.Add(this.txtAddTimeCondition);
            this.grbSetWorkTime.Controls.Add(this.cbbTimeUnit);
            this.grbSetWorkTime.Location = new System.Drawing.Point(12, 34);
            this.grbSetWorkTime.Name = "grbSetWorkTime";
            this.grbSetWorkTime.Size = new System.Drawing.Size(462, 136);
            this.grbSetWorkTime.TabIndex = 8;
            this.grbSetWorkTime.TabStop = false;
            this.grbSetWorkTime.Text = "#근태 처리시 상세 설정";
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.Location = new System.Drawing.Point(441, 104);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(15, 12);
            this.lblPercent.TabIndex = 3;
            this.lblPercent.Text = "%";
            // 
            // lblTimeRate
            // 
            this.lblTimeRate.AutoSize = true;
            this.lblTimeRate.Location = new System.Drawing.Point(316, 104);
            this.lblTimeRate.Name = "lblTimeRate";
            this.lblTimeRate.Size = new System.Drawing.Size(63, 12);
            this.lblTimeRate.TabIndex = 2;
            this.lblTimeRate.Text = "#시간 할증";
            // 
            // lblMaxTime
            // 
            this.lblMaxTime.AutoSize = true;
            this.lblMaxTime.Location = new System.Drawing.Point(173, 104);
            this.lblMaxTime.Name = "lblMaxTime";
            this.lblMaxTime.Size = new System.Drawing.Size(63, 12);
            this.lblMaxTime.TabIndex = 2;
            this.lblMaxTime.Text = "#최대 시간";
            // 
            // lblDelTimeCondition
            // 
            this.lblDelTimeCondition.AutoSize = true;
            this.lblDelTimeCondition.Location = new System.Drawing.Point(222, 77);
            this.lblDelTimeCondition.Name = "lblDelTimeCondition";
            this.lblDelTimeCondition.Size = new System.Drawing.Size(147, 12);
            this.lblDelTimeCondition.TabIndex = 2;
            this.lblDelTimeCondition.Text = "#공제 조건 최소 근무 시간";
            // 
            // lblAddTimeCondition
            // 
            this.lblAddTimeCondition.AutoSize = true;
            this.lblAddTimeCondition.Location = new System.Drawing.Point(222, 50);
            this.lblAddTimeCondition.Name = "lblAddTimeCondition";
            this.lblAddTimeCondition.Size = new System.Drawing.Size(147, 12);
            this.lblAddTimeCondition.TabIndex = 2;
            this.lblAddTimeCondition.Text = "#추가 조건 최소 근무 시간";
            // 
            // lblMinTime
            // 
            this.lblMinTime.AutoSize = true;
            this.lblMinTime.Location = new System.Drawing.Point(17, 104);
            this.lblMinTime.Name = "lblMinTime";
            this.lblMinTime.Size = new System.Drawing.Size(63, 12);
            this.lblMinTime.TabIndex = 2;
            this.lblMinTime.Text = "#최소 시간";
            // 
            // lblDelTime
            // 
            this.lblDelTime.AutoSize = true;
            this.lblDelTime.Location = new System.Drawing.Point(17, 77);
            this.lblDelTime.Name = "lblDelTime";
            this.lblDelTime.Size = new System.Drawing.Size(63, 12);
            this.lblDelTime.TabIndex = 2;
            this.lblDelTime.Text = "#공제 시간";
            // 
            // lblAddTime
            // 
            this.lblAddTime.AutoSize = true;
            this.lblAddTime.Location = new System.Drawing.Point(17, 50);
            this.lblAddTime.Name = "lblAddTime";
            this.lblAddTime.Size = new System.Drawing.Size(63, 12);
            this.lblAddTime.TabIndex = 2;
            this.lblAddTime.Text = "#추가 시간";
            // 
            // lblTimeUnit
            // 
            this.lblTimeUnit.Location = new System.Drawing.Point(19, 23);
            this.lblTimeUnit.Name = "lblTimeUnit";
            this.lblTimeUnit.Size = new System.Drawing.Size(271, 12);
            this.lblTimeUnit.TabIndex = 2;
            this.lblTimeUnit.Text = "#시간 산출 단위";
            this.lblTimeUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTimeRate
            // 
            this.txtTimeRate.Location = new System.Drawing.Point(388, 100);
            this.txtTimeRate.Name = "txtTimeRate";
            this.txtTimeRate.Size = new System.Drawing.Size(49, 21);
            this.txtTimeRate.TabIndex = 1;
            // 
            // txtMaxTime
            // 
            this.txtMaxTime.Location = new System.Drawing.Point(244, 100);
            this.txtMaxTime.Name = "txtMaxTime";
            this.txtMaxTime.Size = new System.Drawing.Size(60, 21);
            this.txtMaxTime.TabIndex = 1;
            // 
            // txtMinTime
            // 
            this.txtMinTime.Location = new System.Drawing.Point(96, 100);
            this.txtMinTime.Name = "txtMinTime";
            this.txtMinTime.Size = new System.Drawing.Size(60, 21);
            this.txtMinTime.TabIndex = 1;
            // 
            // txtDelTime
            // 
            this.txtDelTime.Location = new System.Drawing.Point(96, 73);
            this.txtDelTime.Name = "txtDelTime";
            this.txtDelTime.Size = new System.Drawing.Size(60, 21);
            this.txtDelTime.TabIndex = 1;
            // 
            // txtAddTime
            // 
            this.txtAddTime.Location = new System.Drawing.Point(96, 46);
            this.txtAddTime.Name = "txtAddTime";
            this.txtAddTime.Size = new System.Drawing.Size(60, 21);
            this.txtAddTime.TabIndex = 1;
            // 
            // txtDelTimeCondition
            // 
            this.txtDelTimeCondition.Location = new System.Drawing.Point(377, 73);
            this.txtDelTimeCondition.Name = "txtDelTimeCondition";
            this.txtDelTimeCondition.Size = new System.Drawing.Size(60, 21);
            this.txtDelTimeCondition.TabIndex = 1;
            // 
            // txtAddTimeCondition
            // 
            this.txtAddTimeCondition.Location = new System.Drawing.Point(377, 46);
            this.txtAddTimeCondition.Name = "txtAddTimeCondition";
            this.txtAddTimeCondition.Size = new System.Drawing.Size(60, 21);
            this.txtAddTimeCondition.TabIndex = 1;
            // 
            // cbbTimeUnit
            // 
            this.cbbTimeUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTimeUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbTimeUnit.FormattingEnabled = true;
            this.cbbTimeUnit.Location = new System.Drawing.Point(296, 20);
            this.cbbTimeUnit.Name = "cbbTimeUnit";
            this.cbbTimeUnit.Size = new System.Drawing.Size(144, 20);
            this.cbbTimeUnit.TabIndex = 0;
            // 
            // grbSetSummary
            // 
            this.grbSetSummary.Controls.Add(this.cbbSummTrans);
            this.grbSetSummary.Controls.Add(this.txtSummMinTime);
            this.grbSetSummary.Controls.Add(this.txtSummMaxTime);
            this.grbSetSummary.Controls.Add(this.txtDelSumm);
            this.grbSetSummary.Controls.Add(this.lblSummMaxTime);
            this.grbSetSummary.Controls.Add(this.lblSummTrans);
            this.grbSetSummary.Controls.Add(this.lblSummMinTime);
            this.grbSetSummary.Controls.Add(this.lblDelSummCondition);
            this.grbSetSummary.Controls.Add(this.lblDelSumm);
            this.grbSetSummary.Controls.Add(this.lblAddSummCondition);
            this.grbSetSummary.Controls.Add(this.txtDelSummCondition);
            this.grbSetSummary.Controls.Add(this.lblAddSumm);
            this.grbSetSummary.Controls.Add(this.txtAddSumm);
            this.grbSetSummary.Controls.Add(this.txtAddSummCondition);
            this.grbSetSummary.Location = new System.Drawing.Point(12, 176);
            this.grbSetSummary.Name = "grbSetSummary";
            this.grbSetSummary.Size = new System.Drawing.Size(462, 135);
            this.grbSetSummary.TabIndex = 9;
            this.grbSetSummary.TabStop = false;
            this.grbSetSummary.Text = "#집계 처리시 상세 설정";
            // 
            // cbbSummTrans
            // 
            this.cbbSummTrans.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSummTrans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbSummTrans.FormattingEnabled = true;
            this.cbbSummTrans.Location = new System.Drawing.Point(320, 101);
            this.cbbSummTrans.Name = "cbbSummTrans";
            this.cbbSummTrans.Size = new System.Drawing.Size(121, 20);
            this.cbbSummTrans.TabIndex = 2;
            // 
            // txtSummMinTime
            // 
            this.txtSummMinTime.Location = new System.Drawing.Point(138, 74);
            this.txtSummMinTime.Name = "txtSummMinTime";
            this.txtSummMinTime.Size = new System.Drawing.Size(60, 21);
            this.txtSummMinTime.TabIndex = 1;
            // 
            // txtSummMaxTime
            // 
            this.txtSummMaxTime.Location = new System.Drawing.Point(378, 74);
            this.txtSummMaxTime.Name = "txtSummMaxTime";
            this.txtSummMaxTime.Size = new System.Drawing.Size(60, 21);
            this.txtSummMaxTime.TabIndex = 1;
            // 
            // txtDelSumm
            // 
            this.txtDelSumm.Location = new System.Drawing.Point(138, 47);
            this.txtDelSumm.Name = "txtDelSumm";
            this.txtDelSumm.Size = new System.Drawing.Size(60, 21);
            this.txtDelSumm.TabIndex = 1;
            // 
            // lblSummMaxTime
            // 
            this.lblSummMaxTime.AutoSize = true;
            this.lblSummMaxTime.Location = new System.Drawing.Point(218, 78);
            this.lblSummMaxTime.Name = "lblSummMaxTime";
            this.lblSummMaxTime.Size = new System.Drawing.Size(91, 12);
            this.lblSummMaxTime.TabIndex = 2;
            this.lblSummMaxTime.Text = "#집계 최대 시간";
            // 
            // lblSummTrans
            // 
            this.lblSummTrans.AutoSize = true;
            this.lblSummTrans.Location = new System.Drawing.Point(127, 104);
            this.lblSummTrans.Name = "lblSummTrans";
            this.lblSummTrans.Size = new System.Drawing.Size(183, 12);
            this.lblSummTrans.TabIndex = 2;
            this.lblSummTrans.Text = "#집계 시간 다른 근무시간에 합산";
            // 
            // lblSummMinTime
            // 
            this.lblSummMinTime.AutoSize = true;
            this.lblSummMinTime.Location = new System.Drawing.Point(17, 78);
            this.lblSummMinTime.Name = "lblSummMinTime";
            this.lblSummMinTime.Size = new System.Drawing.Size(91, 12);
            this.lblSummMinTime.TabIndex = 2;
            this.lblSummMinTime.Text = "#집계 최소 시간";
            // 
            // lblDelSummCondition
            // 
            this.lblDelSummCondition.AutoSize = true;
            this.lblDelSummCondition.Location = new System.Drawing.Point(218, 51);
            this.lblDelSummCondition.Name = "lblDelSummCondition";
            this.lblDelSummCondition.Size = new System.Drawing.Size(147, 12);
            this.lblDelSummCondition.TabIndex = 2;
            this.lblDelSummCondition.Text = "#공제 조건 최소 근무 일수";
            // 
            // lblDelSumm
            // 
            this.lblDelSumm.AutoSize = true;
            this.lblDelSumm.Location = new System.Drawing.Point(17, 51);
            this.lblDelSumm.Name = "lblDelSumm";
            this.lblDelSumm.Size = new System.Drawing.Size(103, 12);
            this.lblDelSumm.TabIndex = 2;
            this.lblDelSumm.Text = "#집계시 공제 시간";
            // 
            // lblAddSummCondition
            // 
            this.lblAddSummCondition.AutoSize = true;
            this.lblAddSummCondition.Location = new System.Drawing.Point(218, 24);
            this.lblAddSummCondition.Name = "lblAddSummCondition";
            this.lblAddSummCondition.Size = new System.Drawing.Size(143, 12);
            this.lblAddSummCondition.TabIndex = 2;
            this.lblAddSummCondition.Text = "#추가 조건 최소 근무일수";
            // 
            // txtDelSummCondition
            // 
            this.txtDelSummCondition.Location = new System.Drawing.Point(378, 47);
            this.txtDelSummCondition.Name = "txtDelSummCondition";
            this.txtDelSummCondition.Size = new System.Drawing.Size(60, 21);
            this.txtDelSummCondition.TabIndex = 1;
            // 
            // lblAddSumm
            // 
            this.lblAddSumm.AutoSize = true;
            this.lblAddSumm.Location = new System.Drawing.Point(17, 24);
            this.lblAddSumm.Name = "lblAddSumm";
            this.lblAddSumm.Size = new System.Drawing.Size(103, 12);
            this.lblAddSumm.TabIndex = 2;
            this.lblAddSumm.Text = "#집계시 추가 시간";
            // 
            // txtAddSumm
            // 
            this.txtAddSumm.Location = new System.Drawing.Point(138, 20);
            this.txtAddSumm.Name = "txtAddSumm";
            this.txtAddSumm.Size = new System.Drawing.Size(60, 21);
            this.txtAddSumm.TabIndex = 1;
            // 
            // txtAddSummCondition
            // 
            this.txtAddSummCondition.Location = new System.Drawing.Point(378, 20);
            this.txtAddSummCondition.Name = "txtAddSummCondition";
            this.txtAddSummCondition.Size = new System.Drawing.Size(60, 21);
            this.txtAddSummCondition.TabIndex = 1;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#닫기";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(374, 328);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 27);
            this.btnCancel.TabIndex = 38;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSet
            // 
            this.btnSet.BackColor = System.Drawing.Color.Transparent;
            this.btnSet.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSet.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnSet.ButtonEnter = null;
            this.btnSet.ButtonLeave = null;
            this.btnSet.ButtonText = "#설정";
            this.btnSet.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSet.ButtonTextColor = System.Drawing.Color.White;
            this.btnSet.ButtonTextSize = 9;
            this.btnSet.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnSet.Location = new System.Drawing.Point(268, 328);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(100, 27);
            this.btnSet.TabIndex = 37;
            this.btnSet.TabStop = false;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // SetDetailWorkTimeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(488, 368);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSet);
            this.Controls.Add(this.grbSetWorkTime);
            this.Controls.Add(this.grbSetSummary);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetDetailWorkTimeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetDetailWorkTimeFm";
            this.Load += new System.EventHandler(this.SetDetailWorkTimeFm_Load);
            this.Controls.SetChildIndex(this.grbSetSummary, 0);
            this.Controls.SetChildIndex(this.grbSetWorkTime, 0);
            this.Controls.SetChildIndex(this.btnSet, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.grbSetWorkTime.ResumeLayout(false);
            this.grbSetWorkTime.PerformLayout();
            this.grbSetSummary.ResumeLayout(false);
            this.grbSetSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbSetWorkTime;
        private System.Windows.Forms.Label lblTimeRate;
        private System.Windows.Forms.Label lblMaxTime;
        private System.Windows.Forms.Label lblDelTimeCondition;
        private System.Windows.Forms.Label lblAddTimeCondition;
        private System.Windows.Forms.Label lblMinTime;
        private System.Windows.Forms.Label lblDelTime;
        private System.Windows.Forms.Label lblAddTime;
        private System.Windows.Forms.Label lblTimeUnit;
        private System.Windows.Forms.TextBox txtTimeRate;
        private System.Windows.Forms.TextBox txtMaxTime;
        private System.Windows.Forms.TextBox txtMinTime;
        private System.Windows.Forms.TextBox txtDelTime;
        private System.Windows.Forms.TextBox txtAddTime;
        private System.Windows.Forms.TextBox txtDelTimeCondition;
        private System.Windows.Forms.TextBox txtAddTimeCondition;
        private System.Windows.Forms.ComboBox cbbTimeUnit;
        private System.Windows.Forms.GroupBox grbSetSummary;
        private System.Windows.Forms.ComboBox cbbSummTrans;
        private System.Windows.Forms.TextBox txtSummMinTime;
        private System.Windows.Forms.TextBox txtSummMaxTime;
        private System.Windows.Forms.TextBox txtDelSumm;
        private System.Windows.Forms.TextBox txtDelSummCondition;
        private System.Windows.Forms.TextBox txtAddSumm;
        private System.Windows.Forms.TextBox txtAddSummCondition;
        private System.Windows.Forms.Label lblSummMaxTime;
        private System.Windows.Forms.Label lblSummTrans;
        private System.Windows.Forms.Label lblSummMinTime;
        private System.Windows.Forms.Label lblDelSummCondition;
        private System.Windows.Forms.Label lblDelSumm;
        private System.Windows.Forms.Label lblAddSummCondition;
        private System.Windows.Forms.Label lblAddSumm;
        private System.Windows.Forms.Label lblPercent;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnSet;
    }
}