namespace unis.presentation.view.meal.wizard
{
    partial class ucMealsCode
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
            this.lblCode = new System.Windows.Forms.Label();
            this.lblDayLimit = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblMonthLimit = new System.Windows.Forms.Label();
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lsvMeal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_meal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_mealLimit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chkPeriod = new unis.controls.CheckBoxEx();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnModify = new unis.presentation.ucSubBtn();
            this.btnAdd = new unis.presentation.ucSubBtn();
            this.SuspendLayout();
            // 
            // cbbCode
            // 
            this.cbbCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbCode.FormattingEnabled = true;
            this.cbbCode.Location = new System.Drawing.Point(556, 36);
            this.cbbCode.MaxLength = 4;
            this.cbbCode.Name = "cbbCode";
            this.cbbCode.Size = new System.Drawing.Size(185, 20);
            this.cbbCode.TabIndex = 1;
            this.cbbCode.SelectedIndexChanged += new System.EventHandler(this.cbbCode_SelectedIndexChanged);
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Location = new System.Drawing.Point(556, 62);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(185, 14);
            this.txtName.TabIndex = 2;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDayLimit
            // 
            this.txtDayLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtDayLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDayLimit.ExceptChar = null;
            this.txtDayLimit.Location = new System.Drawing.Point(556, 89);
            this.txtDayLimit.MaxLength = 3;
            this.txtDayLimit.Name = "txtDayLimit";
            this.txtDayLimit.Size = new System.Drawing.Size(185, 14);
            this.txtDayLimit.TabIndex = 3;
            this.txtDayLimit.Text = "0";
            this.txtDayLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtDayLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtDayLimit.WaterMarkContensText = "";
            // 
            // txtMonthLimit
            // 
            this.txtMonthLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMonthLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMonthLimit.ExceptChar = null;
            this.txtMonthLimit.Location = new System.Drawing.Point(556, 116);
            this.txtMonthLimit.MaxLength = 3;
            this.txtMonthLimit.Name = "txtMonthLimit";
            this.txtMonthLimit.Size = new System.Drawing.Size(185, 14);
            this.txtMonthLimit.TabIndex = 4;
            this.txtMonthLimit.Text = "0";
            this.txtMonthLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonthLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMonthLimit.WaterMarkContensText = "";
            // 
            // dtpStart
            // 
            this.dtpStart.CustomFormat = "yyyy-MM-dd";
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStart.Location = new System.Drawing.Point(556, 167);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(81, 21);
            this.dtpStart.TabIndex = 6;
            // 
            // dtpEnd
            // 
            this.dtpEnd.CustomFormat = "yyyy-MM-dd";
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEnd.Location = new System.Drawing.Point(660, 167);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(81, 21);
            this.dtpEnd.TabIndex = 7;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(468, 39);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 12;
            this.lblCode.Text = "#코드";
            // 
            // lblDayLimit
            // 
            this.lblDayLimit.AutoSize = true;
            this.lblDayLimit.Location = new System.Drawing.Point(468, 92);
            this.lblDayLimit.Name = "lblDayLimit";
            this.lblDayLimit.Size = new System.Drawing.Size(51, 12);
            this.lblDayLimit.TabIndex = 12;
            this.lblDayLimit.Text = "#일 제한";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(468, 65);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "#이름";
            // 
            // lblMonthLimit
            // 
            this.lblMonthLimit.AutoSize = true;
            this.lblMonthLimit.Location = new System.Drawing.Point(468, 119);
            this.lblMonthLimit.Name = "lblMonthLimit";
            this.lblMonthLimit.Size = new System.Drawing.Size(51, 12);
            this.lblMonthLimit.TabIndex = 12;
            this.lblMonthLimit.Text = "#월 제한";
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(640, 172);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 12;
            this.lblFromTo.Text = "~";
            // 
            // lsvMeal
            // 
            this.lsvMeal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsvMeal.CheckBoxes = true;
            this.lsvMeal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_code,
            this.col_name,
            this.col_meal,
            this.col_mealLimit,
            this.col_time});
            this.lsvMeal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvMeal.FullRowSelect = true;
            this.lsvMeal.GridLines = true;
            this.lsvMeal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvMeal.Location = new System.Drawing.Point(5, 5);
            this.lsvMeal.Message = null;
            this.lsvMeal.Name = "lsvMeal";
            this.lsvMeal.Size = new System.Drawing.Size(450, 200);
            this.lsvMeal.SortList = true;
            this.lsvMeal.TabIndex = 13;
            this.lsvMeal.UseCompatibleStateImageBehavior = false;
            this.lsvMeal.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 38;
            // 
            // col_code
            // 
            this.col_code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // col_name
            // 
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 85;
            // 
            // col_meal
            // 
            this.col_meal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_meal.Width = 85;
            // 
            // col_mealLimit
            // 
            this.col_mealLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // col_time
            // 
            this.col_time.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_time.Width = 100;
            // 
            // chkPeriod
            // 
            this.chkPeriod.AutoSize = true;
            this.chkPeriod.BackColor = System.Drawing.Color.Transparent;
            this.chkPeriod.Checked = false;
            this.chkPeriod.CheckedImg = null;
            this.chkPeriod.CheckText = "#기간지정";
            this.chkPeriod.Location = new System.Drawing.Point(556, 143);
            this.chkPeriod.Name = "chkPeriod";
            this.chkPeriod.NotCheckedImg = null;
            this.chkPeriod.Size = new System.Drawing.Size(81, 18);
            this.chkPeriod.TabIndex = 5;
            this.chkPeriod.CheckedChanged += new System.EventHandler(this.chkPeriod_CheckedChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnDelete.Location = new System.Drawing.Point(642, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(86, 25);
            this.btnDelete.TabIndex = 18;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnModify
            // 
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnModify.ButtonText = "#수정";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModify.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnModify.Location = new System.Drawing.Point(556, 5);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 25);
            this.btnModify.TabIndex = 17;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnAdd.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(121)))), ((int)(((byte)(231)))));
            this.btnAdd.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnAdd.ButtonText = "#추가";
            this.btnAdd.ButtonTextColor = System.Drawing.Color.White;
            this.btnAdd.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnAdd.ButtonTextFont = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAdd.Location = new System.Drawing.Point(470, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 25);
            this.btnAdd.TabIndex = 16;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ucMealsCode
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.cbbCode);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.chkPeriod);
            this.Controls.Add(this.lblMonthLimit);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtMonthLimit);
            this.Controls.Add(this.lblDayLimit);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtDayLimit);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lsvMeal);
            this.Controls.Add(this.lblCode);
            this.Name = "ucMealsCode";
            this.Size = new System.Drawing.Size(750, 210);
            this.ResumeLayout(false);
            this.PerformLayout();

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
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_meal;
        private System.Windows.Forms.ColumnHeader col_mealLimit;
        private System.Windows.Forms.ColumnHeader col_time;
        private ucSubBtn btnDelete;
        private ucSubBtn btnModify;
        private ucSubBtn btnAdd;
    }
}