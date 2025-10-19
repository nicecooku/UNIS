namespace unis.presentation.view.menu
{
    partial class SetUserBatchFm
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
            this.cbbTarget = new unis.controls.ComboBoxEx();
            this.cbbBranch = new unis.controls.ComboBoxEx();
            this.cbbDept = new unis.controls.ComboBoxEx();
            this.cbbPosition = new unis.controls.ComboBoxEx();
            this.lblTarget = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblBranch = new System.Windows.Forms.Label();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_branch = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_work = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_meal = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_result = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbbFunction = new unis.controls.ComboBoxEx();
            this.cbbSetValue = new unis.controls.ComboBoxEx();
            this.lblFunction = new System.Windows.Forms.Label();
            this.lblSetValue = new System.Windows.Forms.Label();
            this.grbCondition = new System.Windows.Forms.GroupBox();
            this.col_dept = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_Title = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.grbCondition.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbbTarget
            // 
            this.cbbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTarget.FormattingEnabled = true;
            this.cbbTarget.Location = new System.Drawing.Point(90, 21);
            this.cbbTarget.Name = "cbbTarget";
            this.cbbTarget.Size = new System.Drawing.Size(120, 20);
            this.cbbTarget.TabIndex = 6;
            this.cbbTarget.SelectedIndexChanged += new System.EventHandler(this.cbbTarget_SelectedIndexChanged);
            // 
            // cbbBranch
            // 
            this.cbbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBranch.FormattingEnabled = true;
            this.cbbBranch.Location = new System.Drawing.Point(307, 21);
            this.cbbBranch.Name = "cbbBranch";
            this.cbbBranch.Size = new System.Drawing.Size(120, 20);
            this.cbbBranch.TabIndex = 6;
            // 
            // cbbDept
            // 
            this.cbbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDept.FormattingEnabled = true;
            this.cbbDept.Location = new System.Drawing.Point(90, 45);
            this.cbbDept.Name = "cbbDept";
            this.cbbDept.Size = new System.Drawing.Size(120, 20);
            this.cbbDept.TabIndex = 6;
            // 
            // cbbPosition
            // 
            this.cbbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPosition.FormattingEnabled = true;
            this.cbbPosition.Location = new System.Drawing.Point(307, 45);
            this.cbbPosition.Name = "cbbPosition";
            this.cbbPosition.Size = new System.Drawing.Size(120, 20);
            this.cbbPosition.TabIndex = 6;
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(12, 25);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(35, 12);
            this.lblTarget.TabIndex = 68;
            this.lblTarget.Text = "#구분";
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(12, 49);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(35, 12);
            this.lblDept.TabIndex = 68;
            this.lblDept.Text = "#부서";
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(245, 25);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(47, 12);
            this.lblBranch.TabIndex = 68;
            this.lblBranch.Text = "#사업장";
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(245, 49);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(35, 12);
            this.lblPosition.TabIndex = 68;
            this.lblPosition.Text = "#직위";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(37, 671);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(41, 12);
            this.lblStatus.TabIndex = 69;
            this.lblStatus.Text = "Ready";
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(670, 20);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(83, 27);
            this.btnSearch.TabIndex = 67;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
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
            this.btnClose.Location = new System.Drawing.Point(697, 219);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 25);
            this.btnClose.TabIndex = 10;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.Transparent;
            this.btnApply.BackgroundImage = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnApply.ButtonDown = global::unis.presentation.Properties.Resources.bt_blue_click;
            this.btnApply.ButtonEnter = null;
            this.btnApply.ButtonLeave = null;
            this.btnApply.ButtonText = "#적용";
            this.btnApply.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnApply.ButtonTextColor = System.Drawing.Color.White;
            this.btnApply.ButtonTextSize = 9;
            this.btnApply.ButtonUp = global::unis.presentation.Properties.Resources.bt_blue;
            this.btnApply.Location = new System.Drawing.Point(600, 219);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(93, 25);
            this.btnApply.TabIndex = 9;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lsvData
            // 
            this.lsvData.CheckBoxes = true;
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_branch,
            this.col_dept,
            this.col_Title,
            this.col_accGroup,
            this.col_work,
            this.col_meal,
            this.col_result});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lsvData.Location = new System.Drawing.Point(37, 260);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(753, 400);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 7;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Text = "check";
            this.col_check.Width = 25;
            // 
            // col_id
            // 
            this.col_id.Text = "#ID";
            this.col_id.Width = 90;
            // 
            // col_name
            // 
            this.col_name.Text = "#Name";
            this.col_name.Width = 90;
            // 
            // col_unique
            // 
            this.col_unique.Text = "#Unique";
            this.col_unique.Width = 90;
            // 
            // col_branch
            // 
            this.col_branch.Text = "#Branch";
            this.col_branch.Width = 90;
            // 
            // col_accGroup
            // 
            this.col_accGroup.Text = "#Access group";
            this.col_accGroup.Width = 90;
            // 
            // col_work
            // 
            this.col_work.Text = "#Work";
            this.col_work.Width = 90;
            // 
            // col_meal
            // 
            this.col_meal.Text = "#meal";
            this.col_meal.Width = 90;
            // 
            // col_result
            // 
            this.col_result.Text = "#Result";
            this.col_result.Width = 90;
            // 
            // cbbFunction
            // 
            this.cbbFunction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbFunction.FormattingEnabled = true;
            this.cbbFunction.Location = new System.Drawing.Point(127, 224);
            this.cbbFunction.Name = "cbbFunction";
            this.cbbFunction.Size = new System.Drawing.Size(120, 20);
            this.cbbFunction.TabIndex = 6;
            this.cbbFunction.SelectedIndexChanged += new System.EventHandler(this.cbbFunction_SelectedIndexChanged);
            // 
            // cbbSetValue
            // 
            this.cbbSetValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSetValue.FormattingEnabled = true;
            this.cbbSetValue.Location = new System.Drawing.Point(344, 224);
            this.cbbSetValue.Name = "cbbSetValue";
            this.cbbSetValue.Size = new System.Drawing.Size(120, 20);
            this.cbbSetValue.TabIndex = 6;
            // 
            // lblFunction
            // 
            this.lblFunction.AutoSize = true;
            this.lblFunction.Location = new System.Drawing.Point(45, 228);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(35, 12);
            this.lblFunction.TabIndex = 68;
            this.lblFunction.Text = "#타겟";
            // 
            // lblSetValue
            // 
            this.lblSetValue.AutoSize = true;
            this.lblSetValue.Location = new System.Drawing.Point(282, 228);
            this.lblSetValue.Name = "lblSetValue";
            this.lblSetValue.Size = new System.Drawing.Size(47, 12);
            this.lblSetValue.TabIndex = 68;
            this.lblSetValue.Text = "#설정값";
            // 
            // grbCondition
            // 
            this.grbCondition.Controls.Add(this.btnSearch);
            this.grbCondition.Controls.Add(this.cbbTarget);
            this.grbCondition.Controls.Add(this.cbbBranch);
            this.grbCondition.Controls.Add(this.lblPosition);
            this.grbCondition.Controls.Add(this.cbbDept);
            this.grbCondition.Controls.Add(this.lblBranch);
            this.grbCondition.Controls.Add(this.cbbPosition);
            this.grbCondition.Controls.Add(this.lblTarget);
            this.grbCondition.Controls.Add(this.lblDept);
            this.grbCondition.Location = new System.Drawing.Point(37, 128);
            this.grbCondition.Name = "grbCondition";
            this.grbCondition.Size = new System.Drawing.Size(759, 82);
            this.grbCondition.TabIndex = 70;
            this.grbCondition.TabStop = false;
            this.grbCondition.Text = "#조회 조건";
            // 
            // col_dept
            // 
            this.col_dept.Text = "#Dept";
            this.col_dept.Width = 90;
            // 
            // col_Title
            // 
            this.col_Title.Text = "# Title";
            this.col_Title.Width = 90;
            // 
            // SetUserBatchFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(756, 65);
            this.ClientSize = new System.Drawing.Size(836, 700);
            this.Controls.Add(this.grbCondition);
            this.Controls.Add(this.cbbFunction);
            this.Controls.Add(this.cbbSetValue);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.lblSetValue);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetUserBatchFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetUserBatchFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SetUserBatchFm_FormClosing);
            this.Load += new System.EventHandler(this.SetUserBatchFm_Load);
            this.Move += new System.EventHandler(this.SetUserBatchFm_Move);
            this.Resize += new System.EventHandler(this.SetUserBatchFm_Resize);
            this.Controls.SetChildIndex(this.lblSetValue, 0);
            this.Controls.SetChildIndex(this.lblFunction, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.cbbSetValue, 0);
            this.Controls.SetChildIndex(this.cbbFunction, 0);
            this.Controls.SetChildIndex(this.grbCondition, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.grbCondition.ResumeLayout(false);
            this.grbCondition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ComboBoxEx cbbTarget;
        private unis.controls.ComboBoxEx cbbBranch;
        private unis.controls.ComboBoxEx cbbDept;
        private unis.controls.ComboBoxEx cbbPosition;
        private unis.controls.ListViewEx lsvData;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnApply;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private unis.controls.ColorButton btnSearch;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblStatus;
        private unis.controls.ComboBoxEx cbbFunction;
        private unis.controls.ComboBoxEx cbbSetValue;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Label lblSetValue;
        private System.Windows.Forms.GroupBox grbCondition;
        private System.Windows.Forms.ColumnHeader col_result;
        private System.Windows.Forms.ColumnHeader col_branch;
        private System.Windows.Forms.ColumnHeader col_accGroup;
        private System.Windows.Forms.ColumnHeader col_work;
        private System.Windows.Forms.ColumnHeader col_meal;
        private System.Windows.Forms.ColumnHeader col_dept;
        private System.Windows.Forms.ColumnHeader col_Title;
    }
}