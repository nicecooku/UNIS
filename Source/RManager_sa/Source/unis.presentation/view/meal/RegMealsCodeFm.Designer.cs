namespace unis.presentation.view.meal
{
    partial class RegMealsCodeFm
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
            this.cbbCode = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDayLimit = new unis.controls.TextBoxEx();
            this.txtMonthLimit = new unis.controls.TextBoxEx();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.chkPeriod = new unis.controls.CheckBoxEx();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblDayLimit = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblMonthLimit = new System.Windows.Forms.Label();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lsvMeal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_meal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_mealLimit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnApply = new unis.controls.ColorButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbCode
            // 
            this.cbbCode.FormattingEnabled = true;
            this.cbbCode.Location = new System.Drawing.Point(86, 20);
            this.cbbCode.MaxLength = 4;
            this.cbbCode.Name = "cbbCode";
            this.cbbCode.Size = new System.Drawing.Size(108, 20);
            this.cbbCode.TabIndex = 8;
            this.cbbCode.SelectedIndexChanged += new System.EventHandler(this.cbbCode_SelectedIndexChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(285, 20);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(160, 21);
            this.txtName.TabIndex = 9;
            // 
            // txtDayLimit
            // 
            this.txtDayLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtDayLimit.ExceptChar = null;
            this.txtDayLimit.Location = new System.Drawing.Point(86, 57);
            this.txtDayLimit.MaxLength = 3;
            this.txtDayLimit.Name = "txtDayLimit";
            this.txtDayLimit.Size = new System.Drawing.Size(108, 21);
            this.txtDayLimit.TabIndex = 9;
            this.txtDayLimit.Text = "0";
            this.txtDayLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDayLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDayLimit.WaterMarkContensText = "";
            // 
            // txtMonthLimit
            // 
            this.txtMonthLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMonthLimit.ExceptChar = null;
            this.txtMonthLimit.Location = new System.Drawing.Point(285, 57);
            this.txtMonthLimit.MaxLength = 3;
            this.txtMonthLimit.Name = "txtMonthLimit";
            this.txtMonthLimit.Size = new System.Drawing.Size(108, 21);
            this.txtMonthLimit.TabIndex = 9;
            this.txtMonthLimit.Text = "0";
            this.txtMonthLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonthLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMonthLimit.WaterMarkContensText = "";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(125, 84);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(108, 21);
            this.dtpStart.TabIndex = 10;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(259, 84);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(108, 21);
            this.dtpEnd.TabIndex = 10;
            // 
            // chkPeriod
            // 
            this.chkPeriod.AutoSize = true;
            this.chkPeriod.BackColor = System.Drawing.Color.Transparent;
            this.chkPeriod.Checked = false;
            this.chkPeriod.CheckedImg = null;
            this.chkPeriod.CheckText = "#기간 설정";
            this.chkPeriod.Location = new System.Drawing.Point(12, 86);
            this.chkPeriod.Name = "chkPeriod";
            this.chkPeriod.NotCheckedImg = null;
            this.chkPeriod.Size = new System.Drawing.Size(85, 18);
            this.chkPeriod.TabIndex = 11;
            this.chkPeriod.CheckedChanged += new System.EventHandler(this.chkPeriod_CheckedChanged);
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(10, 23);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 12;
            this.lblCode.Text = "#코드";
            // 
            // lblDayLimit
            // 
            this.lblDayLimit.AutoSize = true;
            this.lblDayLimit.Location = new System.Drawing.Point(10, 60);
            this.lblDayLimit.Name = "lblDayLimit";
            this.lblDayLimit.Size = new System.Drawing.Size(51, 12);
            this.lblDayLimit.TabIndex = 12;
            this.lblDayLimit.Text = "#일 제한";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(200, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "#이름";
            // 
            // lblMonthLimit
            // 
            this.lblMonthLimit.AutoSize = true;
            this.lblMonthLimit.Location = new System.Drawing.Point(200, 60);
            this.lblMonthLimit.Name = "lblMonthLimit";
            this.lblMonthLimit.Size = new System.Drawing.Size(51, 12);
            this.lblMonthLimit.TabIndex = 12;
            this.lblMonthLimit.Text = "#월 제한";
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(239, 90);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 12;
            this.lblFromTo.Text = "~";
            // 
            // lsvMeal
            // 
            this.lsvMeal.CheckBoxes = true;
            this.lsvMeal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_meal,
            this.col_mealLimit,
            this.col_time});
            this.lsvMeal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvMeal.FullRowSelect = true;
            this.lsvMeal.GridLines = true;
            this.lsvMeal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvMeal.Location = new System.Drawing.Point(40, 252);
            this.lsvMeal.Message = null;
            this.lsvMeal.Name = "lsvMeal";
            this.lsvMeal.Size = new System.Drawing.Size(565, 230);
            this.lsvMeal.SortList = true;
            this.lsvMeal.TabIndex = 13;
            this.lsvMeal.UseCompatibleStateImageBehavior = false;
            this.lsvMeal.View = System.Windows.Forms.View.Details;
            this.lsvMeal.SelectedIndexChanged += new System.EventHandler(this.lsvMeal_SelectedIndexChanged);
            // 
            // col_check
            // 
            this.col_check.Width = 40;
            // 
            // col_time
            // 
            this.col_time.Width = 112;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbbCode);
            this.groupBox1.Controls.Add(this.lblFromTo);
            this.groupBox1.Controls.Add(this.dtpEnd);
            this.groupBox1.Controls.Add(this.lblMonthLimit);
            this.groupBox1.Controls.Add(this.chkPeriod);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.lblDayLimit);
            this.groupBox1.Controls.Add(this.txtDayLimit);
            this.groupBox1.Controls.Add(this.lblCode);
            this.groupBox1.Controls.Add(this.txtMonthLimit);
            this.groupBox1.Controls.Add(this.dtpStart);
            this.groupBox1.Location = new System.Drawing.Point(40, 130);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(458, 116);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnClose.ButtonEnter = null;
            this.btnClose.ButtonLeave = null;
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextSize = 9;
            this.btnClose.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnClose.Location = new System.Drawing.Point(514, 207);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 16;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(514, 176);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 36;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnApply
            // 
            this.btnApply.AccessibleDescription = "";
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnApply.Location = new System.Drawing.Point(514, 145);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 35;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // RegMealsCodeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "식수코드를 설정합니다. 기존 끼니코드를 조합하여 식수코드를 생성합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(564, 65);
            this.ClientSize = new System.Drawing.Size(644, 500);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lsvMeal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegMealsCodeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Controls.SetChildIndex(this.lsvMeal, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbCode;
        private System.Windows.Forms.TextBox txtName;
        private unis.controls.TextBoxEx txtDayLimit;
        private unis.controls.TextBoxEx txtMonthLimit;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private unis.controls.CheckBoxEx chkPeriod;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblDayLimit;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblMonthLimit;
        private System.Windows.Forms.Label lblFromTo;
        private unis.controls.ListViewEx lsvMeal;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_meal;
        private System.Windows.Forms.ColumnHeader col_mealLimit;
        private System.Windows.Forms.ColumnHeader col_time;
        private System.Windows.Forms.GroupBox groupBox1;
        private unis.controls.PictureBoxEx btnClose;
        private controls.ColorButton btnDelete;
        private controls.ColorButton btnApply;
    }
}