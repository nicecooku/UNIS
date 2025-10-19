namespace unis.presentation.view.meal
{
    partial class RegMealCodeFm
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
            this.grbMealInfo = new System.Windows.Forms.GroupBox();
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
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.grbMealInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvMeal
            // 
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
            this.lsvMeal.Location = new System.Drawing.Point(40, 252);
            this.lsvMeal.Message = null;
            this.lsvMeal.Name = "lsvMeal";
            this.lsvMeal.Size = new System.Drawing.Size(535, 230);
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
            this.col_name.Width = 85;
            // 
            // col_meal
            // 
            this.col_meal.Text = "#식사";
            this.col_meal.Width = 84;
            // 
            // col_limit
            // 
            this.col_limit.Text = "#끼니제한";
            // 
            // col_time
            // 
            this.col_time.Text = "#식시시간";
            this.col_time.Width = 119;
            // 
            // grbMealInfo
            // 
            this.grbMealInfo.Controls.Add(this.lblFromTo);
            this.grbMealInfo.Controls.Add(this.lblMealLimit);
            this.grbMealInfo.Controls.Add(this.lblTime);
            this.grbMealInfo.Controls.Add(this.lblName);
            this.grbMealInfo.Controls.Add(this.lblMeal);
            this.grbMealInfo.Controls.Add(this.lblCode);
            this.grbMealInfo.Controls.Add(this.cbbMeal);
            this.grbMealInfo.Controls.Add(this.txtName);
            this.grbMealInfo.Controls.Add(this.txtEndTime);
            this.grbMealInfo.Controls.Add(this.txtMealLimit);
            this.grbMealInfo.Controls.Add(this.txtStartTime);
            this.grbMealInfo.Controls.Add(this.txtCode);
            this.grbMealInfo.Location = new System.Drawing.Point(40, 128);
            this.grbMealInfo.Name = "grbMealInfo";
            this.grbMealInfo.Size = new System.Drawing.Size(429, 118);
            this.grbMealInfo.TabIndex = 9;
            this.grbMealInfo.TabStop = false;
            this.grbMealInfo.Text = "#끼니 정보";
            // 
            // lblFromTo
            // 
            this.lblFromTo.AutoSize = true;
            this.lblFromTo.Location = new System.Drawing.Point(330, 62);
            this.lblFromTo.Name = "lblFromTo";
            this.lblFromTo.Size = new System.Drawing.Size(14, 12);
            this.lblFromTo.TabIndex = 2;
            this.lblFromTo.Text = "~";
            // 
            // lblMealLimit
            // 
            this.lblMealLimit.AutoSize = true;
            this.lblMealLimit.Location = new System.Drawing.Point(194, 90);
            this.lblMealLimit.Name = "lblMealLimit";
            this.lblMealLimit.Size = new System.Drawing.Size(59, 12);
            this.lblMealLimit.TabIndex = 2;
            this.lblMealLimit.Text = "#끼니제한";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(194, 62);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(59, 12);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "#식수시간";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(194, 23);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "#이름";
            // 
            // lblMeal
            // 
            this.lblMeal.AutoSize = true;
            this.lblMeal.Location = new System.Drawing.Point(18, 62);
            this.lblMeal.Name = "lblMeal";
            this.lblMeal.Size = new System.Drawing.Size(35, 12);
            this.lblMeal.TabIndex = 2;
            this.lblMeal.Text = "#식사";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(18, 23);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "#코드";
            // 
            // cbbMeal
            // 
            this.cbbMeal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbMeal.FormattingEnabled = true;
            this.cbbMeal.Location = new System.Drawing.Point(79, 59);
            this.cbbMeal.Name = "cbbMeal";
            this.cbbMeal.Size = new System.Drawing.Size(100, 20);
            this.cbbMeal.TabIndex = 1;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(259, 20);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(157, 21);
            this.txtName.TabIndex = 0;
            // 
            // txtEndTime
            // 
            this.txtEndTime.Location = new System.Drawing.Point(348, 59);
            this.txtEndTime.MaxLength = 6;
            this.txtEndTime.Name = "txtEndTime";
            this.txtEndTime.Size = new System.Drawing.Size(68, 21);
            this.txtEndTime.TabIndex = 0;
            this.txtEndTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMealLimit
            // 
            this.txtMealLimit.AllowedChar = unis.controls.TextBoxEx.AllowedCharType.OnlyDigit;
            this.txtMealLimit.ExceptChar = null;
            this.txtMealLimit.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.txtMealLimit.Location = new System.Drawing.Point(259, 86);
            this.txtMealLimit.MaxLength = 3;
            this.txtMealLimit.Name = "txtMealLimit";
            this.txtMealLimit.Size = new System.Drawing.Size(68, 21);
            this.txtMealLimit.TabIndex = 0;
            this.txtMealLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMealLimit.WaterMarkColor = System.Drawing.Color.Gray;
            this.txtMealLimit.WaterMarkContensText = "";
            // 
            // txtStartTime
            // 
            this.txtStartTime.Location = new System.Drawing.Point(259, 59);
            this.txtStartTime.MaxLength = 6;
            this.txtStartTime.Name = "txtStartTime";
            this.txtStartTime.Size = new System.Drawing.Size(68, 21);
            this.txtStartTime.TabIndex = 0;
            this.txtStartTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(79, 20);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 21);
            this.txtCode.TabIndex = 0;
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
            this.btnClose.Location = new System.Drawing.Point(484, 206);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 11;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            this.btnApply.Location = new System.Drawing.Point(484, 144);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 34;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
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
            this.btnDelete.Location = new System.Drawing.Point(484, 175);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // RegMealCodeFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "각 끼니에 대한 정보를 설정합니다. 끼니 코드를 조합하여 식수코드를 구성합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(535, 65);
            this.ClientSize = new System.Drawing.Size(615, 500);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grbMealInfo);
            this.Controls.Add(this.lsvMeal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegMealCodeFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Controls.SetChildIndex(this.lsvMeal, 0);
            this.Controls.SetChildIndex(this.grbMealInfo, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.grbMealInfo.ResumeLayout(false);
            this.grbMealInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewEx lsvMeal;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_meal;
        private System.Windows.Forms.ColumnHeader col_time;
        private System.Windows.Forms.GroupBox grbMealInfo;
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
        private unis.controls.PictureBoxEx btnClose;
        private controls.ColorButton btnApply;
        private controls.ColorButton btnDelete;
    }
}