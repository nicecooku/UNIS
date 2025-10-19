namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_InOut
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
            this.btnInApply = new unis.controls.ColorButton();
            this.cbbInType = new unis.controls.CustomComboBox();
            this.lblInput = new System.Windows.Forms.Label();
            this.cbbInput = new unis.controls.CustomComboBox();
            this.txtInParam = new unis.controls.TextBoxEx();
            this.txtInTime = new unis.controls.TextBoxEx();
            this.lblInParam = new System.Windows.Forms.Label();
            this.lblInTime = new System.Windows.Forms.Label();
            this.lblInType = new System.Windows.Forms.Label();
            this.grbOutput = new unis.controls.GradationGroupBox();
            this.chkOutInverted = new unis.controls.CheckBoxEx();
            this.btnOutApply = new unis.controls.ColorButton();
            this.cbbOutType = new unis.controls.CustomComboBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.cbbOutput = new unis.controls.CustomComboBox();
            this.txtOutParam = new unis.controls.TextBoxEx();
            this.txtOutTime = new unis.controls.TextBoxEx();
            this.lblOutParam = new System.Windows.Forms.Label();
            this.lblOutTime = new System.Windows.Forms.Label();
            this.lblOutType = new System.Windows.Forms.Label();
            this.grbInput.SuspendLayout();
            this.grbOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbInput
            // 
            this.grbInput.BackgroundColor = System.Drawing.Color.White;
            this.grbInput.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbInput.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbInput.BorderColor = System.Drawing.Color.Silver;
            this.grbInput.BorderThickness = 1F;
            this.grbInput.Controls.Add(this.btnInApply);
            this.grbInput.Controls.Add(this.cbbInType);
            this.grbInput.Controls.Add(this.lblInput);
            this.grbInput.Controls.Add(this.cbbInput);
            this.grbInput.Controls.Add(this.txtInParam);
            this.grbInput.Controls.Add(this.txtInTime);
            this.grbInput.Controls.Add(this.lblInParam);
            this.grbInput.Controls.Add(this.lblInTime);
            this.grbInput.Controls.Add(this.lblInType);
            this.grbInput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInput.GroupImage = null;
            this.grbInput.GroupTitle = "#입력";
            this.grbInput.Location = new System.Drawing.Point(401, 10);
            this.grbInput.Name = "grbInput";
            this.grbInput.Padding = new System.Windows.Forms.Padding(20);
            this.grbInput.PaintGroupBox = false;
            this.grbInput.RoundCorners = 1;
            this.grbInput.ShadowColor = System.Drawing.Color.Silver;
            this.grbInput.ShadowControl = false;
            this.grbInput.ShadowThickness = 3;
            this.grbInput.Size = new System.Drawing.Size(390, 355);
            this.grbInput.TabIndex = 36;
            // 
            // btnInApply
            // 
            this.btnInApply.AccessibleDescription = "";
            this.btnInApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnInApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnInApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnInApply.ButtonText = "#적용";
            this.btnInApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnInApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnInApply.Location = new System.Drawing.Point(278, 21);
            this.btnInApply.Name = "btnInApply";
            this.btnInApply.Size = new System.Drawing.Size(67, 27);
            this.btnInApply.TabIndex = 38;
            this.btnInApply.Click += new System.EventHandler(this.btnInApply_Click);
            // 
            // cbbInType
            // 
            this.cbbInType.BackColor = System.Drawing.Color.White;
            this.cbbInType.CheckText = "";
            this.cbbInType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbInType.Location = new System.Drawing.Point(155, 65);
            this.cbbInType.Name = "cbbInType";
            this.cbbInType.SelectedIndex = -1;
            this.cbbInType.Size = new System.Drawing.Size(190, 21);
            this.cbbInType.TabIndex = 17;
            this.cbbInType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblInput
            // 
            this.lblInput.AutoSize = true;
            this.lblInput.Location = new System.Drawing.Point(28, 32);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(35, 12);
            this.lblInput.TabIndex = 37;
            this.lblInput.Text = "#입력";
            // 
            // cbbInput
            // 
            this.cbbInput.BackColor = System.Drawing.Color.White;
            this.cbbInput.CheckText = "";
            this.cbbInput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbInput.Location = new System.Drawing.Point(155, 23);
            this.cbbInput.Name = "cbbInput";
            this.cbbInput.SelectedIndex = -1;
            this.cbbInput.Size = new System.Drawing.Size(117, 21);
            this.cbbInput.TabIndex = 35;
            this.cbbInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbInput.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbInput_SelectedIndexChanged);
            // 
            // txtInParam
            // 
            this.txtInParam.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtInParam.ExceptChar = null;
            this.txtInParam.Location = new System.Drawing.Point(155, 119);
            this.txtInParam.Name = "txtInParam";
            this.txtInParam.Size = new System.Drawing.Size(190, 21);
            this.txtInParam.TabIndex = 15;
            this.txtInParam.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtInParam.WaterMarkContensText = "";
            // 
            // txtInTime
            // 
            this.txtInTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtInTime.ExceptChar = null;
            this.txtInTime.Location = new System.Drawing.Point(155, 92);
            this.txtInTime.Name = "txtInTime";
            this.txtInTime.Size = new System.Drawing.Size(190, 21);
            this.txtInTime.TabIndex = 15;
            this.txtInTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtInTime.WaterMarkContensText = "";
            // 
            // lblInParam
            // 
            this.lblInParam.AutoSize = true;
            this.lblInParam.Location = new System.Drawing.Point(28, 118);
            this.lblInParam.Name = "lblInParam";
            this.lblInParam.Size = new System.Drawing.Size(59, 12);
            this.lblInParam.TabIndex = 14;
            this.lblInParam.Text = "#파라미터";
            // 
            // lblInTime
            // 
            this.lblInTime.AutoSize = true;
            this.lblInTime.Location = new System.Drawing.Point(26, 91);
            this.lblInTime.Name = "lblInTime";
            this.lblInTime.Size = new System.Drawing.Size(59, 12);
            this.lblInTime.TabIndex = 1;
            this.lblInTime.Text = "#발생시각";
            // 
            // lblInType
            // 
            this.lblInType.AutoSize = true;
            this.lblInType.Location = new System.Drawing.Point(26, 68);
            this.lblInType.Name = "lblInType";
            this.lblInType.Size = new System.Drawing.Size(35, 12);
            this.lblInType.TabIndex = 1;
            this.lblInType.Text = "#타입";
            // 
            // grbOutput
            // 
            this.grbOutput.BackgroundColor = System.Drawing.Color.White;
            this.grbOutput.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbOutput.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbOutput.BorderColor = System.Drawing.Color.Silver;
            this.grbOutput.BorderThickness = 1F;
            this.grbOutput.Controls.Add(this.chkOutInverted);
            this.grbOutput.Controls.Add(this.btnOutApply);
            this.grbOutput.Controls.Add(this.cbbOutType);
            this.grbOutput.Controls.Add(this.lblOutput);
            this.grbOutput.Controls.Add(this.cbbOutput);
            this.grbOutput.Controls.Add(this.txtOutParam);
            this.grbOutput.Controls.Add(this.txtOutTime);
            this.grbOutput.Controls.Add(this.lblOutParam);
            this.grbOutput.Controls.Add(this.lblOutTime);
            this.grbOutput.Controls.Add(this.lblOutType);
            this.grbOutput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbOutput.GroupImage = null;
            this.grbOutput.GroupTitle = "#출력";
            this.grbOutput.Location = new System.Drawing.Point(5, 10);
            this.grbOutput.Name = "grbOutput";
            this.grbOutput.Padding = new System.Windows.Forms.Padding(20);
            this.grbOutput.PaintGroupBox = false;
            this.grbOutput.RoundCorners = 1;
            this.grbOutput.ShadowColor = System.Drawing.Color.Silver;
            this.grbOutput.ShadowControl = false;
            this.grbOutput.ShadowThickness = 3;
            this.grbOutput.Size = new System.Drawing.Size(390, 355);
            this.grbOutput.TabIndex = 36;
            // 
            // chkOutInverted
            // 
            this.chkOutInverted.AutoSize = true;
            this.chkOutInverted.BackColor = System.Drawing.Color.Transparent;
            this.chkOutInverted.Checked = false;
            this.chkOutInverted.CheckedImg = null;
            this.chkOutInverted.CheckText = "#사용";
            this.chkOutInverted.Location = new System.Drawing.Point(30, 162);
            this.chkOutInverted.Name = "chkOutInverted";
            this.chkOutInverted.NotCheckedImg = null;
            this.chkOutInverted.Size = new System.Drawing.Size(315, 18);
            this.chkOutInverted.TabIndex = 39;
            // 
            // btnOutApply
            // 
            this.btnOutApply.AccessibleDescription = "";
            this.btnOutApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnOutApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnOutApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnOutApply.ButtonText = "#적용";
            this.btnOutApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnOutApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnOutApply.Location = new System.Drawing.Point(278, 21);
            this.btnOutApply.Name = "btnOutApply";
            this.btnOutApply.Size = new System.Drawing.Size(67, 27);
            this.btnOutApply.TabIndex = 38;
            this.btnOutApply.Click += new System.EventHandler(this.btnOutApply_Click);
            // 
            // cbbOutType
            // 
            this.cbbOutType.BackColor = System.Drawing.Color.White;
            this.cbbOutType.CheckText = "";
            this.cbbOutType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbOutType.Location = new System.Drawing.Point(155, 65);
            this.cbbOutType.Name = "cbbOutType";
            this.cbbOutType.SelectedIndex = -1;
            this.cbbOutType.Size = new System.Drawing.Size(190, 21);
            this.cbbOutType.TabIndex = 17;
            this.cbbOutType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(28, 32);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(35, 12);
            this.lblOutput.TabIndex = 37;
            this.lblOutput.Text = "#출력";
            // 
            // cbbOutput
            // 
            this.cbbOutput.BackColor = System.Drawing.Color.White;
            this.cbbOutput.CheckText = "";
            this.cbbOutput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbOutput.Location = new System.Drawing.Point(155, 23);
            this.cbbOutput.Name = "cbbOutput";
            this.cbbOutput.SelectedIndex = -1;
            this.cbbOutput.Size = new System.Drawing.Size(117, 21);
            this.cbbOutput.TabIndex = 35;
            this.cbbOutput.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbOutput.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbOutput_SelectedIndexChanged);
            // 
            // txtOutParam
            // 
            this.txtOutParam.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtOutParam.ExceptChar = null;
            this.txtOutParam.Location = new System.Drawing.Point(155, 119);
            this.txtOutParam.Name = "txtOutParam";
            this.txtOutParam.Size = new System.Drawing.Size(190, 21);
            this.txtOutParam.TabIndex = 15;
            this.txtOutParam.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtOutParam.WaterMarkContensText = "";
            // 
            // txtOutTime
            // 
            this.txtOutTime.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtOutTime.ExceptChar = null;
            this.txtOutTime.Location = new System.Drawing.Point(155, 92);
            this.txtOutTime.Name = "txtOutTime";
            this.txtOutTime.Size = new System.Drawing.Size(190, 21);
            this.txtOutTime.TabIndex = 15;
            this.txtOutTime.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtOutTime.WaterMarkContensText = "";
            // 
            // lblOutParam
            // 
            this.lblOutParam.AutoSize = true;
            this.lblOutParam.Location = new System.Drawing.Point(28, 118);
            this.lblOutParam.Name = "lblOutParam";
            this.lblOutParam.Size = new System.Drawing.Size(59, 12);
            this.lblOutParam.TabIndex = 14;
            this.lblOutParam.Text = "#파라미터";
            // 
            // lblOutTime
            // 
            this.lblOutTime.AutoSize = true;
            this.lblOutTime.Location = new System.Drawing.Point(26, 91);
            this.lblOutTime.Name = "lblOutTime";
            this.lblOutTime.Size = new System.Drawing.Size(59, 12);
            this.lblOutTime.TabIndex = 1;
            this.lblOutTime.Text = "$발생시각";
            // 
            // lblOutType
            // 
            this.lblOutType.AutoSize = true;
            this.lblOutType.Location = new System.Drawing.Point(26, 68);
            this.lblOutType.Name = "lblOutType";
            this.lblOutType.Size = new System.Drawing.Size(35, 12);
            this.lblOutType.TabIndex = 1;
            this.lblOutType.Text = "#타입";
            // 
            // ucTerminalMCPOption_InOut
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbInput);
            this.Controls.Add(this.grbOutput);
            this.Name = "ucTerminalMCPOption_InOut";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbInput.ResumeLayout(false);
            this.grbInput.PerformLayout();
            this.grbOutput.ResumeLayout(false);
            this.grbOutput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private controls.ColorButton btnOutApply;
        private System.Windows.Forms.Label lblOutput;
        private controls.GradationGroupBox grbOutput;
        private controls.TextBoxEx txtOutParam;
        private controls.TextBoxEx txtOutTime;
        private System.Windows.Forms.Label lblOutParam;
        private System.Windows.Forms.Label lblOutTime;
        private System.Windows.Forms.Label lblOutType;
        public controls.CustomComboBox cbbOutput;
        public controls.CustomComboBox cbbOutType;
        private controls.GradationGroupBox grbInput;
        private controls.ColorButton btnInApply;
        public controls.CustomComboBox cbbInType;
        private System.Windows.Forms.Label lblInput;
        public controls.CustomComboBox cbbInput;
        private controls.TextBoxEx txtInParam;
        private controls.TextBoxEx txtInTime;
        private System.Windows.Forms.Label lblInParam;
        private System.Windows.Forms.Label lblInTime;
        private System.Windows.Forms.Label lblInType;
        private controls.CheckBoxEx chkOutInverted;


    }
}
