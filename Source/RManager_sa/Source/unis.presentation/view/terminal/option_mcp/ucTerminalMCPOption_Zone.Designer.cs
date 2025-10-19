namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Zone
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
            this.btnApply = new unis.controls.ColorButton();
            this.lblZone = new System.Windows.Forms.Label();
            this.cbbZone = new unis.controls.CustomComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.txtName = new unis.controls.TextBoxEx();
            this.chkResponse = new unis.controls.CheckBoxEx();
            this.chkPartition1 = new unis.controls.CheckBoxEx();
            this.cbbType = new unis.controls.CustomComboBox();
            this.grbAccessLevel = new unis.controls.GradationGroupBox();
            this.chkPartition4 = new unis.controls.CheckBoxEx();
            this.chkPartition3 = new unis.controls.CheckBoxEx();
            this.chkPartition2 = new unis.controls.CheckBoxEx();
            this.chkDouble = new unis.controls.CheckBoxEx();
            this.txtNumber = new unis.controls.TextBoxEx();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblPartition = new System.Windows.Forms.Label();
            this.grbAccessLevel.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.Location = new System.Drawing.Point(268, 8);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(67, 27);
            this.btnApply.TabIndex = 38;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblZone
            // 
            this.lblZone.AutoSize = true;
            this.lblZone.Location = new System.Drawing.Point(5, 10);
            this.lblZone.Name = "lblZone";
            this.lblZone.Size = new System.Drawing.Size(23, 12);
            this.lblZone.TabIndex = 37;
            this.lblZone.Text = "#존";
            // 
            // cbbZone
            // 
            this.cbbZone.BackColor = System.Drawing.Color.White;
            this.cbbZone.CheckText = "";
            this.cbbZone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbZone.Location = new System.Drawing.Point(145, 10);
            this.cbbZone.Name = "cbbZone";
            this.cbbZone.SelectedIndex = -1;
            this.cbbZone.Size = new System.Drawing.Size(117, 21);
            this.cbbZone.TabIndex = 35;
            this.cbbZone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.cbbZone.SelectedIndexChanged += new unis.controls.CustomComboBox.EventHandler(this.cbbZone_SelectedIndexChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(26, 38);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "#이름";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(26, 61);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(35, 12);
            this.lblType.TabIndex = 1;
            this.lblType.Text = "#타입";
            // 
            // txtName
            // 
            this.txtName.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtName.ExceptChar = null;
            this.txtName.Location = new System.Drawing.Point(155, 35);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(190, 21);
            this.txtName.TabIndex = 15;
            this.txtName.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtName.WaterMarkContensText = "";
            // 
            // chkResponse
            // 
            this.chkResponse.BackColor = System.Drawing.Color.Transparent;
            this.chkResponse.Checked = false;
            this.chkResponse.CheckedImg = null;
            this.chkResponse.CheckText = "#응답 (100ms)";
            this.chkResponse.Location = new System.Drawing.Point(28, 94);
            this.chkResponse.Name = "chkResponse";
            this.chkResponse.NotCheckedImg = null;
            this.chkResponse.Size = new System.Drawing.Size(317, 16);
            this.chkResponse.TabIndex = 16;
            // 
            // chkPartition1
            // 
            this.chkPartition1.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition1.Checked = false;
            this.chkPartition1.CheckedImg = null;
            this.chkPartition1.CheckText = "1";
            this.chkPartition1.Location = new System.Drawing.Point(155, 153);
            this.chkPartition1.Name = "chkPartition1";
            this.chkPartition1.NotCheckedImg = null;
            this.chkPartition1.Size = new System.Drawing.Size(40, 16);
            this.chkPartition1.TabIndex = 16;
            // 
            // cbbType
            // 
            this.cbbType.BackColor = System.Drawing.Color.White;
            this.cbbType.CheckText = "";
            this.cbbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbType.Location = new System.Drawing.Point(155, 62);
            this.cbbType.Name = "cbbType";
            this.cbbType.SelectedIndex = -1;
            this.cbbType.Size = new System.Drawing.Size(190, 21);
            this.cbbType.TabIndex = 17;
            this.cbbType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // grbAccessLevel
            // 
            this.grbAccessLevel.BackgroundColor = System.Drawing.Color.White;
            this.grbAccessLevel.BackgroundGradientColor = System.Drawing.Color.LightGray;
            this.grbAccessLevel.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbAccessLevel.BorderColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.BorderThickness = 1F;
            this.grbAccessLevel.Controls.Add(this.cbbType);
            this.grbAccessLevel.Controls.Add(this.chkPartition4);
            this.grbAccessLevel.Controls.Add(this.chkPartition3);
            this.grbAccessLevel.Controls.Add(this.chkPartition2);
            this.grbAccessLevel.Controls.Add(this.chkPartition1);
            this.grbAccessLevel.Controls.Add(this.chkDouble);
            this.grbAccessLevel.Controls.Add(this.chkResponse);
            this.grbAccessLevel.Controls.Add(this.txtNumber);
            this.grbAccessLevel.Controls.Add(this.lblNumber);
            this.grbAccessLevel.Controls.Add(this.lblPartition);
            this.grbAccessLevel.Controls.Add(this.txtName);
            this.grbAccessLevel.Controls.Add(this.lblType);
            this.grbAccessLevel.Controls.Add(this.lblName);
            this.grbAccessLevel.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbAccessLevel.GroupImage = null;
            this.grbAccessLevel.GroupTitle = "";
            this.grbAccessLevel.Location = new System.Drawing.Point(5, 30);
            this.grbAccessLevel.Name = "grbAccessLevel";
            this.grbAccessLevel.Padding = new System.Windows.Forms.Padding(20);
            this.grbAccessLevel.PaintGroupBox = false;
            this.grbAccessLevel.RoundCorners = 1;
            this.grbAccessLevel.ShadowColor = System.Drawing.Color.Silver;
            this.grbAccessLevel.ShadowControl = false;
            this.grbAccessLevel.ShadowThickness = 3;
            this.grbAccessLevel.Size = new System.Drawing.Size(790, 365);
            this.grbAccessLevel.TabIndex = 36;
            // 
            // chkPartition4
            // 
            this.chkPartition4.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition4.Checked = false;
            this.chkPartition4.CheckedImg = null;
            this.chkPartition4.CheckText = "4";
            this.chkPartition4.Location = new System.Drawing.Point(314, 153);
            this.chkPartition4.Name = "chkPartition4";
            this.chkPartition4.NotCheckedImg = null;
            this.chkPartition4.Size = new System.Drawing.Size(40, 16);
            this.chkPartition4.TabIndex = 16;
            // 
            // chkPartition3
            // 
            this.chkPartition3.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition3.Checked = false;
            this.chkPartition3.CheckedImg = null;
            this.chkPartition3.CheckText = "3";
            this.chkPartition3.Location = new System.Drawing.Point(261, 153);
            this.chkPartition3.Name = "chkPartition3";
            this.chkPartition3.NotCheckedImg = null;
            this.chkPartition3.Size = new System.Drawing.Size(40, 16);
            this.chkPartition3.TabIndex = 16;
            // 
            // chkPartition2
            // 
            this.chkPartition2.BackColor = System.Drawing.Color.Transparent;
            this.chkPartition2.Checked = false;
            this.chkPartition2.CheckedImg = null;
            this.chkPartition2.CheckText = "2";
            this.chkPartition2.Location = new System.Drawing.Point(208, 153);
            this.chkPartition2.Name = "chkPartition2";
            this.chkPartition2.NotCheckedImg = null;
            this.chkPartition2.Size = new System.Drawing.Size(40, 16);
            this.chkPartition2.TabIndex = 16;
            // 
            // chkDouble
            // 
            this.chkDouble.BackColor = System.Drawing.Color.Transparent;
            this.chkDouble.Checked = false;
            this.chkDouble.CheckedImg = null;
            this.chkDouble.CheckText = "#Double";
            this.chkDouble.Location = new System.Drawing.Point(28, 116);
            this.chkDouble.Name = "chkDouble";
            this.chkDouble.NotCheckedImg = null;
            this.chkDouble.Size = new System.Drawing.Size(326, 16);
            this.chkDouble.TabIndex = 16;
            // 
            // txtNumber
            // 
            this.txtNumber.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.All;
            this.txtNumber.ExceptChar = null;
            this.txtNumber.Location = new System.Drawing.Point(155, 233);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(190, 21);
            this.txtNumber.TabIndex = 15;
            this.txtNumber.Visible = false;
            this.txtNumber.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtNumber.WaterMarkContensText = "";
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Location = new System.Drawing.Point(28, 236);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(35, 12);
            this.lblNumber.TabIndex = 14;
            this.lblNumber.Text = "#숫자";
            this.lblNumber.Visible = false;
            // 
            // lblPartition
            // 
            this.lblPartition.AutoSize = true;
            this.lblPartition.Location = new System.Drawing.Point(28, 153);
            this.lblPartition.Name = "lblPartition";
            this.lblPartition.Size = new System.Drawing.Size(47, 12);
            this.lblPartition.TabIndex = 14;
            this.lblPartition.Text = "#파티션";
            // 
            // ucTerminalMCPOption_Zone
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lblZone);
            this.Controls.Add(this.grbAccessLevel);
            this.Controls.Add(this.cbbZone);
            this.Name = "ucTerminalMCPOption_Zone";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbAccessLevel.ResumeLayout(false);
            this.grbAccessLevel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.ColorButton btnApply;
        private System.Windows.Forms.Label lblZone;
        public controls.CustomComboBox cbbZone;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblType;
        private controls.TextBoxEx txtName;
        private controls.CheckBoxEx chkResponse;
        private controls.CheckBoxEx chkPartition1;
        public controls.CustomComboBox cbbType;
        private controls.GradationGroupBox grbAccessLevel;
        private controls.CheckBoxEx chkPartition4;
        private controls.CheckBoxEx chkPartition3;
        private controls.CheckBoxEx chkPartition2;
        private controls.CheckBoxEx chkDouble;
        private controls.TextBoxEx txtNumber;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblPartition;


    }
}
