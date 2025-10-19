namespace unis.presentation.view.meal.wizard
{
    partial class ucMealCode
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
            this.lsvMeal = new unis.controls.ListViewEx();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_meal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_limit = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblFromTo = new System.Windows.Forms.Label();
            this.lblMealLimit = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblMeal = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.cbbMeal = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEndTime = new System.Windows.Forms.TextBox();
            this.txtMealLimit = new unis.controls.TextBoxEx();
            this.txtStartTime = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnModify = new unis.presentation.ucSubBtn();
            this.btnAdd = new unis.presentation.ucSubBtn();
            this.SuspendLayout();
            // 
            // lsvMeal
            // 
            this.lsvMeal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lsvMeal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name,
            this.col_meal,
            this.col_limit,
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
            this.lsvMeal.TabIndex = 8;
            this.lsvMeal.UseCompatibleStateImageBehavior = false;
            this.lsvMeal.View = System.Windows.Forms.View.Details;
            this.lsvMeal.SelectedIndexChanged += new System.EventHandler(this.lsvMeal_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Text = "#코드";
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 85;
            // 
            // col_meal
            // 
            this.col_meal.Text = "#식사";
            this.col_meal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_meal.Width = 85;
            // 
            // col_limit
            // 
            this.col_limit.Text = "#끼니제한";
            this.col_limit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // col_time
            // 
            this.col_time.Text = "#식시시간";
            this.col_time.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_time.Width = 100;
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(641, 120);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 2;
            this.lblFromTo.Text = "~";
            // 
            // lblMealLimit
            // 
            this.lblMealLimit.AutoSize = true;
            this.lblMealLimit.Location = new System.Drawing.Point(468, 147);
            this.lblMealLimit.Name = "lblMealLimit";
            this.lblMealLimit.Size = new System.Drawing.Size(59, 12);
            this.lblMealLimit.TabIndex = 2;
            this.lblMealLimit.Text = "#끼니제한";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(468, 119);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(59, 12);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "#식수시간";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(468, 66);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "#이름";
            // 
            // lblMeal
            // 
            this.lblMeal.AutoSize = true;
            this.lblMeal.Location = new System.Drawing.Point(468, 93);
            this.lblMeal.Name = "lblMeal";
            this.lblMeal.Size = new System.Drawing.Size(35, 12);
            this.lblMeal.TabIndex = 2;
            this.lblMeal.Text = "#식사";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(468, 39);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "#코드";
            // 
            // cbbMeal
            // 
            this.cbbMeal.BackColor = System.Drawing.Color.White;
            this.cbbMeal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbMeal.FormattingEnabled = true;
            this.cbbMeal.Location = new System.Drawing.Point(556, 90);
            this.cbbMeal.Name = "cbbMeal";
            this.cbbMeal.Size = new System.Drawing.Size(185, 20);
            this.cbbMeal.TabIndex = 3;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Location = new System.Drawing.Point(556, 63);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(185, 14);
            this.txtName.TabIndex = 2;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtEndTime
            // 
            this.txtEndTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEndTime.Location = new System.Drawing.Point(658, 116);
            this.txtEndTime.MaxLength = 6;
            this.txtEndTime.Name = "txtEndTime";
            this.txtEndTime.Size = new System.Drawing.Size(83, 14);
            this.txtEndTime.TabIndex = 5;
            this.txtEndTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMealLimit
            // 
            this.txtMealLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMealLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMealLimit.ExceptChar = null;
            this.txtMealLimit.Location = new System.Drawing.Point(556, 143);
            this.txtMealLimit.MaxLength = 3;
            this.txtMealLimit.Name = "txtMealLimit";
            this.txtMealLimit.Size = new System.Drawing.Size(185, 14);
            this.txtMealLimit.TabIndex = 6;
            this.txtMealLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtStartTime
            // 
            this.txtStartTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStartTime.Location = new System.Drawing.Point(556, 116);
            this.txtStartTime.MaxLength = 6;
            this.txtStartTime.Name = "txtStartTime";
            this.txtStartTime.Size = new System.Drawing.Size(83, 14);
            this.txtStartTime.TabIndex = 4;
            this.txtStartTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCode
            // 
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCode.Location = new System.Drawing.Point(556, 36);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(185, 14);
            this.txtCode.TabIndex = 1;
            this.txtCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.btnDelete.Size = new System.Drawing.Size(80, 25);
            this.btnDelete.TabIndex = 11;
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
            this.btnModify.TabIndex = 11;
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
            this.btnAdd.Location = new System.Drawing.Point(471, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 25);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // ucMealCode
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.lblMealLimit);
            this.Controls.Add(this.lblFromTo);
            this.Controls.Add(this.txtMealLimit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtEndTime);
            this.Controls.Add(this.lblMeal);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtStartTime);
            this.Controls.Add(this.cbbMeal);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lsvMeal);
            this.Controls.Add(this.txtCode);
            this.Name = "ucMealCode";
            this.Size = new System.Drawing.Size(750, 210);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_meal;
        private System.Windows.Forms.ColumnHeader col_time;
        private System.Windows.Forms.Label lblFromTo;
        private System.Windows.Forms.Label lblMealLimit;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblMeal;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.ComboBox cbbMeal;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEndTime;
        private unis.controls.TextBoxEx txtMealLimit;
        private System.Windows.Forms.TextBox txtStartTime;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.ColumnHeader col_limit;
        private ucSubBtn btnAdd;
        private ucSubBtn btnModify;
        private ucSubBtn btnDelete;
        public unis.controls.ListViewEx lsvMeal;
    }
}