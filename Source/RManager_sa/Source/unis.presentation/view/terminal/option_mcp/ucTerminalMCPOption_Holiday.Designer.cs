namespace unis.presentation.view.terminal
{
    partial class ucTerminalMCPOption_Holiday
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
            this.btnDelete = new unis.controls.ColorButton();
            this.btnAdd = new unis.controls.ColorButton();
            this.lblType = new System.Windows.Forms.Label();
            this.mcHoliday = new System.Windows.Forms.MonthCalendar();
            this.lsvHoliday = new System.Windows.Forms.ListView();
            this.col_num = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grbInput = new unis.controls.GradationGroupBox();
            this.cbbType = new unis.controls.CustomComboBox();
            this.grbInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(99)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(99)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(109)))), ((int)(((byte)(99)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(174, 240);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 27);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.AccessibleDescription = "";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(174)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(164)))), ((int)(((byte)(14)))));
            this.btnAdd.ButtonText = "#추가";
            this.btnAdd.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnAdd.Location = new System.Drawing.Point(93, 240);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 27);
            this.btnAdd.TabIndex = 34;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.ForeColor = System.Drawing.Color.Black;
            this.lblType.Location = new System.Drawing.Point(27, 34);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(35, 12);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "#타입";
            // 
            // mcHoliday
            // 
            this.mcHoliday.Location = new System.Drawing.Point(29, 66);
            this.mcHoliday.Name = "mcHoliday";
            this.mcHoliday.TabIndex = 1;
            // 
            // lsvHoliday
            // 
            this.lsvHoliday.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsvHoliday.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_num,
            this.col_date,
            this.col_type});
            this.lsvHoliday.FullRowSelect = true;
            this.lsvHoliday.GridLines = true;
            this.lsvHoliday.Location = new System.Drawing.Point(308, 10);
            this.lsvHoliday.Name = "lsvHoliday";
            this.lsvHoliday.Size = new System.Drawing.Size(471, 357);
            this.lsvHoliday.TabIndex = 1;
            this.lsvHoliday.UseCompatibleStateImageBehavior = false;
            this.lsvHoliday.View = System.Windows.Forms.View.Details;
            this.lsvHoliday.SelectedIndexChanged += new System.EventHandler(this.lsvHoliday_SelectedIndexChanged);
            // 
            // col_num
            // 
            this.col_num.Width = 80;
            // 
            // col_date
            // 
            this.col_date.Width = 104;
            // 
            // col_type
            // 
            this.col_type.Width = 172;
            // 
            // grbInput
            // 
            this.grbInput.BackgroundColor = System.Drawing.Color.White;
            this.grbInput.BackgroundGradientColor = System.Drawing.Color.Silver;
            this.grbInput.BackgroundGradientMode = unis.controls.GradationGroupBox.GroupBoxGradientMode.ForwardDiagonal;
            this.grbInput.BorderColor = System.Drawing.Color.Silver;
            this.grbInput.BorderThickness = 1F;
            this.grbInput.Controls.Add(this.cbbType);
            this.grbInput.Controls.Add(this.btnDelete);
            this.grbInput.Controls.Add(this.mcHoliday);
            this.grbInput.Controls.Add(this.btnAdd);
            this.grbInput.Controls.Add(this.lblType);
            this.grbInput.CustomGroupBoxColor = System.Drawing.Color.White;
            this.grbInput.GroupImage = null;
            this.grbInput.GroupTitle = "Input";
            this.grbInput.Location = new System.Drawing.Point(5, 10);
            this.grbInput.Name = "grbInput";
            this.grbInput.Padding = new System.Windows.Forms.Padding(20);
            this.grbInput.PaintGroupBox = false;
            this.grbInput.RoundCorners = 1;
            this.grbInput.ShadowColor = System.Drawing.Color.Silver;
            this.grbInput.ShadowControl = false;
            this.grbInput.ShadowThickness = 3;
            this.grbInput.Size = new System.Drawing.Size(281, 296);
            this.grbInput.TabIndex = 12;
            // 
            // cbbType
            // 
            this.cbbType.BackColor = System.Drawing.Color.White;
            this.cbbType.CheckText = "";
            this.cbbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbType.Location = new System.Drawing.Point(120, 29);
            this.cbbType.Name = "cbbType";
            this.cbbType.SelectedIndex = -1;
            this.cbbType.Size = new System.Drawing.Size(116, 25);
            this.cbbType.TabIndex = 35;
            this.cbbType.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // ucTerminalMCPOption_Holiday
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.grbInput);
            this.Controls.Add(this.lsvHoliday);
            this.Name = "ucTerminalMCPOption_Holiday";
            this.Size = new System.Drawing.Size(800, 400);
            this.grbInput.ResumeLayout(false);
            this.grbInput.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.MonthCalendar mcHoliday;
        private System.Windows.Forms.ListView lsvHoliday;
        private System.Windows.Forms.ColumnHeader col_num;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_type;
        private controls.ColorButton btnDelete;
        private controls.ColorButton btnAdd;
        private controls.GradationGroupBox grbInput;
        public controls.CustomComboBox cbbType;
    }
}
