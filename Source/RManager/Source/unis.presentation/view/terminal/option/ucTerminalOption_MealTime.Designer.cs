namespace unis.presentation.view.terminal
{
    partial class ucTerminalOption_MealTime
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
            this.grbInput = new unis.controls.GradationGroupBox();
            this.chkDuplicate = new unis.controls.CheckBoxEx();
            this.stBreakfast = new unis.controls.StartEndTimeControl();
            this.lblLateSack = new System.Windows.Forms.Label();
            this.stLunch = new unis.controls.StartEndTimeControl();
            this.lblSnack = new System.Windows.Forms.Label();
            this.stDiner = new unis.controls.StartEndTimeControl();
            this.lblDinner = new System.Windows.Forms.Label();
            this.stSnack = new unis.controls.StartEndTimeControl();
            this.lblLunch = new System.Windows.Forms.Label();
            this.stLateSnack = new unis.controls.StartEndTimeControl();
            this.lblBreakfast = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.grbInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbInput
            // 
            this.grbInput.BackgroundColor = System.Drawing.Color.White;
            this.grbInput.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbInput.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbInput.BorderColor = System.Drawing.Color.Silver;
            this.grbInput.BorderThickness = 1F;
            this.grbInput.Controls.Add(this.lblMsg);
            this.grbInput.Controls.Add(this.chkDuplicate);
            this.grbInput.Controls.Add(this.stBreakfast);
            this.grbInput.Controls.Add(this.lblLateSack);
            this.grbInput.Controls.Add(this.stLunch);
            this.grbInput.Controls.Add(this.lblSnack);
            this.grbInput.Controls.Add(this.stDiner);
            this.grbInput.Controls.Add(this.lblDinner);
            this.grbInput.Controls.Add(this.stSnack);
            this.grbInput.Controls.Add(this.lblLunch);
            this.grbInput.Controls.Add(this.stLateSnack);
            this.grbInput.Controls.Add(this.lblBreakfast);
            this.grbInput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInput.GroupImage = null;
            this.grbInput.GroupTitle = "Input";
            this.grbInput.Location = new System.Drawing.Point(10, 10);
            this.grbInput.Name = "grbInput";
            this.grbInput.Padding = new System.Windows.Forms.Padding(20);
            this.grbInput.PaintGroupBox = false;
            this.grbInput.RoundCorners = 5;
            this.grbInput.ShadowColor = System.Drawing.Color.Silver;
            this.grbInput.ShadowControl = true;
            this.grbInput.ShadowThickness = 3;
            this.grbInput.Size = new System.Drawing.Size(528, 295);
            this.grbInput.TabIndex = 13;
            // 
            // chkDuplicate
            // 
            this.chkDuplicate.AutoSize = true;
            this.chkDuplicate.BackColor = System.Drawing.Color.Transparent;
            this.chkDuplicate.Checked = false;
            this.chkDuplicate.CheckedImg = null;
            this.chkDuplicate.CheckText = "#중복 인증 허용";
            this.chkDuplicate.Location = new System.Drawing.Point(38, 229);
            this.chkDuplicate.Name = "chkDuplicate";
            this.chkDuplicate.NotCheckedImg = null;
            this.chkDuplicate.Size = new System.Drawing.Size(129, 19);
            this.chkDuplicate.TabIndex = 5;
            // 
            // stBreakfast
            // 
            this.stBreakfast.AllowInternalTab = false;
            this.stBreakfast.AutoHeight = true;
            this.stBreakfast.BackColor = System.Drawing.SystemColors.Window;
            this.stBreakfast.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stBreakfast.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stBreakfast.FieldCount = 4;
            this.stBreakfast.Location = new System.Drawing.Point(160, 46);
            this.stBreakfast.Name = "stBreakfast";
            this.stBreakfast.ReadOnly = false;
            this.stBreakfast.Size = new System.Drawing.Size(200, 21);
            this.stBreakfast.TabIndex = 0;
            this.stBreakfast.Text = ":~:";
            this.stBreakfast.Leave += new System.EventHandler(this.stBreakfast_Leave);
            // 
            // lblLateSack
            // 
            this.lblLateSack.AutoSize = true;
            this.lblLateSack.ForeColor = System.Drawing.Color.Black;
            this.lblLateSack.Location = new System.Drawing.Point(36, 189);
            this.lblLateSack.Name = "lblLateSack";
            this.lblLateSack.Size = new System.Drawing.Size(35, 12);
            this.lblLateSack.TabIndex = 1;
            this.lblLateSack.Text = "#야식";
            // 
            // stLunch
            // 
            this.stLunch.AllowInternalTab = false;
            this.stLunch.AutoHeight = true;
            this.stLunch.BackColor = System.Drawing.SystemColors.Window;
            this.stLunch.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stLunch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stLunch.FieldCount = 4;
            this.stLunch.Location = new System.Drawing.Point(160, 81);
            this.stLunch.Name = "stLunch";
            this.stLunch.ReadOnly = false;
            this.stLunch.Size = new System.Drawing.Size(200, 21);
            this.stLunch.TabIndex = 0;
            this.stLunch.Text = ":~:";
            this.stLunch.Leave += new System.EventHandler(this.stLunch_Leave);
            // 
            // lblSnack
            // 
            this.lblSnack.AutoSize = true;
            this.lblSnack.ForeColor = System.Drawing.Color.Black;
            this.lblSnack.Location = new System.Drawing.Point(36, 154);
            this.lblSnack.Name = "lblSnack";
            this.lblSnack.Size = new System.Drawing.Size(35, 12);
            this.lblSnack.TabIndex = 1;
            this.lblSnack.Text = "#간식";
            // 
            // stDiner
            // 
            this.stDiner.AllowInternalTab = false;
            this.stDiner.AutoHeight = true;
            this.stDiner.BackColor = System.Drawing.SystemColors.Window;
            this.stDiner.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stDiner.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stDiner.FieldCount = 4;
            this.stDiner.Location = new System.Drawing.Point(160, 116);
            this.stDiner.Name = "stDiner";
            this.stDiner.ReadOnly = false;
            this.stDiner.Size = new System.Drawing.Size(200, 21);
            this.stDiner.TabIndex = 0;
            this.stDiner.Text = ":~:";
            this.stDiner.Leave += new System.EventHandler(this.stDiner_Leave);
            // 
            // lblDinner
            // 
            this.lblDinner.AutoSize = true;
            this.lblDinner.ForeColor = System.Drawing.Color.Black;
            this.lblDinner.Location = new System.Drawing.Point(36, 119);
            this.lblDinner.Name = "lblDinner";
            this.lblDinner.Size = new System.Drawing.Size(35, 12);
            this.lblDinner.TabIndex = 1;
            this.lblDinner.Text = "#석식";
            // 
            // stSnack
            // 
            this.stSnack.AllowInternalTab = false;
            this.stSnack.AutoHeight = true;
            this.stSnack.BackColor = System.Drawing.SystemColors.Window;
            this.stSnack.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stSnack.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stSnack.FieldCount = 4;
            this.stSnack.Location = new System.Drawing.Point(160, 151);
            this.stSnack.Name = "stSnack";
            this.stSnack.ReadOnly = false;
            this.stSnack.Size = new System.Drawing.Size(200, 21);
            this.stSnack.TabIndex = 0;
            this.stSnack.Text = ":~:";
            this.stSnack.Leave += new System.EventHandler(this.stSnack_Leave);
            // 
            // lblLunch
            // 
            this.lblLunch.AutoSize = true;
            this.lblLunch.ForeColor = System.Drawing.Color.Black;
            this.lblLunch.Location = new System.Drawing.Point(36, 84);
            this.lblLunch.Name = "lblLunch";
            this.lblLunch.Size = new System.Drawing.Size(35, 12);
            this.lblLunch.TabIndex = 1;
            this.lblLunch.Text = "#중식";
            // 
            // stLateSnack
            // 
            this.stLateSnack.AllowInternalTab = false;
            this.stLateSnack.AutoHeight = true;
            this.stLateSnack.BackColor = System.Drawing.SystemColors.Window;
            this.stLateSnack.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.stLateSnack.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stLateSnack.FieldCount = 4;
            this.stLateSnack.Location = new System.Drawing.Point(160, 186);
            this.stLateSnack.Name = "stLateSnack";
            this.stLateSnack.ReadOnly = false;
            this.stLateSnack.Size = new System.Drawing.Size(200, 21);
            this.stLateSnack.TabIndex = 0;
            this.stLateSnack.Text = ":~:";
            this.stLateSnack.Leave += new System.EventHandler(this.stLateSnack_Leave);
            // 
            // lblBreakfast
            // 
            this.lblBreakfast.AutoSize = true;
            this.lblBreakfast.ForeColor = System.Drawing.Color.Black;
            this.lblBreakfast.Location = new System.Drawing.Point(36, 49);
            this.lblBreakfast.Name = "lblBreakfast";
            this.lblBreakfast.Size = new System.Drawing.Size(35, 12);
            this.lblBreakfast.TabIndex = 1;
            this.lblBreakfast.Text = "#조식";
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.Location = new System.Drawing.Point(24, 266);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(0, 12);
            this.lblMsg.TabIndex = 6;
            // 
            // ucTerminalOption_MealTime
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbInput);
            this.Name = "ucTerminalOption_MealTime";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbInput.ResumeLayout(false);
            this.grbInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public unis.controls.StartEndTimeControl stBreakfast;
        public unis.controls.StartEndTimeControl stLunch;
        public unis.controls.StartEndTimeControl stDiner;
        public unis.controls.StartEndTimeControl stSnack;
        private System.Windows.Forms.Label lblBreakfast;
        private System.Windows.Forms.Label lblLunch;
        private System.Windows.Forms.Label lblDinner;
        private System.Windows.Forms.Label lblSnack;
        public unis.controls.StartEndTimeControl stLateSnack;
        private System.Windows.Forms.Label lblLateSack;
        private controls.GradationGroupBox grbInput;
        public controls.CheckBoxEx chkDuplicate;
        private System.Windows.Forms.Label lblMsg;
    }
}
