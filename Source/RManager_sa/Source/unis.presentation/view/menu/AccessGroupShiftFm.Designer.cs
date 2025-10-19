namespace unis.presentation.view.menu.tool
{
    partial class AccessGroupShiftFm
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
            this.lsvAccessGroupShift = new unis.controls.ListViewEx();
            this.col_accGroup = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_startDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_spinCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_shiftCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.gbSchedule = new System.Windows.Forms.GroupBox();
            this.btnDelete = new unis.presentation.ucSubBtn();
            this.btnModify = new unis.presentation.ucSubBtn();
            this.btnAdd = new unis.presentation.ucSubBtn();
            this.lsvSchedule = new unis.controls.ListViewEx();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dayWeek = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_accShift = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dirInput = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbRepeat = new System.Windows.Forms.ComboBox();
            this.dtStartDate = new System.Windows.Forms.DateTimePicker();
            this.cbAccessGroup = new System.Windows.Forms.ComboBox();
            this.lbRepeat = new System.Windows.Forms.Label();
            this.lbStartDate = new System.Windows.Forms.Label();
            this.lbSetAccessGroup = new System.Windows.Forms.Label();
            this.btnSave = new unis.controls.ColorButton();
            this.btnSendToTerminal = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            this.gbSchedule.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvAccessGroupShift
            // 
            this.lsvAccessGroupShift.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_accGroup,
            this.col_startDate,
            this.col_spinCount,
            this.col_shiftCode});
            this.lsvAccessGroupShift.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvAccessGroupShift.FullRowSelect = true;
            this.lsvAccessGroupShift.GridLines = true;
            this.lsvAccessGroupShift.GridLinesColor = System.Drawing.Color.White;
            this.lsvAccessGroupShift.Location = new System.Drawing.Point(40, 125);
            this.lsvAccessGroupShift.Message = null;
            this.lsvAccessGroupShift.Name = "lsvAccessGroupShift";
            this.lsvAccessGroupShift.Size = new System.Drawing.Size(656, 204);
            this.lsvAccessGroupShift.SortList = true;
            this.lsvAccessGroupShift.TabIndex = 0;
            this.lsvAccessGroupShift.UseCompatibleStateImageBehavior = false;
            this.lsvAccessGroupShift.View = System.Windows.Forms.View.Details;
            this.lsvAccessGroupShift.SelectedIndexChanged += new System.EventHandler(this.lsvAccessGroupShift_SelectedIndexChanged);
            // 
            // col_accGroup
            // 
            this.col_accGroup.Width = 75;
            // 
            // col_startDate
            // 
            this.col_startDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_startDate.Width = 80;
            // 
            // col_spinCount
            // 
            this.col_spinCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_spinCount.Width = 70;
            // 
            // col_shiftCode
            // 
            this.col_shiftCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_shiftCode.Width = 300;
            // 
            // gbSchedule
            // 
            this.gbSchedule.Controls.Add(this.btnDelete);
            this.gbSchedule.Controls.Add(this.btnModify);
            this.gbSchedule.Controls.Add(this.btnAdd);
            this.gbSchedule.Controls.Add(this.lsvSchedule);
            this.gbSchedule.Controls.Add(this.cbRepeat);
            this.gbSchedule.Controls.Add(this.dtStartDate);
            this.gbSchedule.Controls.Add(this.cbAccessGroup);
            this.gbSchedule.Controls.Add(this.lbRepeat);
            this.gbSchedule.Controls.Add(this.lbStartDate);
            this.gbSchedule.Controls.Add(this.lbSetAccessGroup);
            this.gbSchedule.Location = new System.Drawing.Point(41, 345);
            this.gbSchedule.Name = "gbSchedule";
            this.gbSchedule.Size = new System.Drawing.Size(469, 328);
            this.gbSchedule.TabIndex = 1;
            this.gbSchedule.TabStop = false;
            this.gbSchedule.Text = "Access Shift Schedule";
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(23)))), ((int)(((byte)(23)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.Empty;
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnDelete.Location = new System.Drawing.Point(189, 292);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(86, 25);
            this.btnDelete.TabIndex = 21;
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
            this.btnModify.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnModify.Location = new System.Drawing.Point(103, 292);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(80, 25);
            this.btnModify.TabIndex = 20;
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
            this.btnAdd.ButtonTextFont = new System.Drawing.Font("굴림", 9F);
            this.btnAdd.Location = new System.Drawing.Point(17, 292);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(80, 25);
            this.btnAdd.TabIndex = 19;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lsvSchedule
            // 
            this.lsvSchedule.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_date,
            this.col_dayWeek,
            this.col_accShift,
            this.col_dirInput});
            this.lsvSchedule.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvSchedule.FullRowSelect = true;
            this.lsvSchedule.GridLines = true;
            this.lsvSchedule.GridLinesColor = System.Drawing.Color.White;
            this.lsvSchedule.Location = new System.Drawing.Point(17, 102);
            this.lsvSchedule.Message = null;
            this.lsvSchedule.Name = "lsvSchedule";
            this.lsvSchedule.Size = new System.Drawing.Size(430, 183);
            this.lsvSchedule.SortList = false;
            this.lsvSchedule.TabIndex = 4;
            this.lsvSchedule.UseCompatibleStateImageBehavior = false;
            this.lsvSchedule.View = System.Windows.Forms.View.Details;
            // 
            // col_date
            // 
            this.col_date.Width = 75;
            // 
            // col_dayWeek
            // 
            this.col_dayWeek.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_dayWeek.Width = 40;
            // 
            // col_accShift
            // 
            this.col_accShift.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_accShift.Width = 160;
            // 
            // col_dirInput
            // 
            this.col_dirInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_dirInput.Width = 45;
            // 
            // cbRepeat
            // 
            this.cbRepeat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRepeat.FormattingEnabled = true;
            this.cbRepeat.Location = new System.Drawing.Point(363, 67);
            this.cbRepeat.Name = "cbRepeat";
            this.cbRepeat.Size = new System.Drawing.Size(84, 20);
            this.cbRepeat.TabIndex = 3;
            this.cbRepeat.SelectedIndexChanged += new System.EventHandler(this.cbRepeat_SelectedIndexChanged);
            // 
            // dtStartDate
            // 
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtStartDate.Location = new System.Drawing.Point(80, 67);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Size = new System.Drawing.Size(131, 21);
            this.dtStartDate.TabIndex = 2;
            this.dtStartDate.ValueChanged += new System.EventHandler(this.cbRepeat_SelectedIndexChanged);
            // 
            // cbAccessGroup
            // 
            this.cbAccessGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccessGroup.FormattingEnabled = true;
            this.cbAccessGroup.Location = new System.Drawing.Point(138, 30);
            this.cbAccessGroup.Name = "cbAccessGroup";
            this.cbAccessGroup.Size = new System.Drawing.Size(309, 20);
            this.cbAccessGroup.TabIndex = 1;
            // 
            // lbRepeat
            // 
            this.lbRepeat.AutoSize = true;
            this.lbRepeat.Location = new System.Drawing.Point(284, 71);
            this.lbRepeat.Name = "lbRepeat";
            this.lbRepeat.Size = new System.Drawing.Size(73, 12);
            this.lbRepeat.TabIndex = 0;
            this.lbRepeat.Text = "Repeat After";
            // 
            // lbStartDate
            // 
            this.lbStartDate.AutoSize = true;
            this.lbStartDate.Location = new System.Drawing.Point(15, 71);
            this.lbStartDate.Name = "lbStartDate";
            this.lbStartDate.Size = new System.Drawing.Size(59, 12);
            this.lbStartDate.TabIndex = 0;
            this.lbStartDate.Text = "Start Date";
            // 
            // lbSetAccessGroup
            // 
            this.lbSetAccessGroup.AutoSize = true;
            this.lbSetAccessGroup.Location = new System.Drawing.Point(15, 34);
            this.lbSetAccessGroup.Name = "lbSetAccessGroup";
            this.lbSetAccessGroup.Size = new System.Drawing.Size(108, 12);
            this.lbSetAccessGroup.TabIndex = 0;
            this.lbSetAccessGroup.Text = "Set Access Group";
            // 
            // btnSave
            // 
            this.btnSave.AccessibleDescription = "";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSave.ButtonText = "#저장";
            this.btnSave.ButtonTextColor = System.Drawing.Color.White;
            this.btnSave.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSave.Location = new System.Drawing.Point(527, 354);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(169, 30);
            this.btnSave.TabIndex = 50;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSendToTerminal
            // 
            this.btnSendToTerminal.AccessibleDescription = "";
            this.btnSendToTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSendToTerminal.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSendToTerminal.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnSendToTerminal.ButtonText = "#단말로 전송";
            this.btnSendToTerminal.ButtonTextColor = System.Drawing.Color.White;
            this.btnSendToTerminal.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSendToTerminal.Location = new System.Drawing.Point(527, 390);
            this.btnSendToTerminal.Name = "btnSendToTerminal";
            this.btnSendToTerminal.Size = new System.Drawing.Size(169, 30);
            this.btnSendToTerminal.TabIndex = 49;
            this.btnSendToTerminal.Click += new System.EventHandler(this.btnSendToTerminal_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(527, 426);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(169, 30);
            this.btnClose.TabIndex = 49;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // AccessGroupShiftFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(656, 65);
            this.ClientSize = new System.Drawing.Size(736, 698);
            this.Controls.Add(this.gbSchedule);
            this.Controls.Add(this.lsvAccessGroupShift);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSendToTerminal);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "AccessGroupShiftFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AccessGroupShiftFm";
            this.Controls.SetChildIndex(this.btnSendToTerminal, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.lsvAccessGroupShift, 0);
            this.Controls.SetChildIndex(this.gbSchedule, 0);
            this.gbSchedule.ResumeLayout(false);
            this.gbSchedule.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewEx lsvAccessGroupShift;
        private System.Windows.Forms.GroupBox gbSchedule;
        private System.Windows.Forms.ComboBox cbAccessGroup;
        private System.Windows.Forms.Label lbSetAccessGroup;
        private unis.controls.ListViewEx lsvSchedule;
        private System.Windows.Forms.ComboBox cbRepeat;
        private System.Windows.Forms.DateTimePicker dtStartDate;
        private System.Windows.Forms.Label lbRepeat;
        private System.Windows.Forms.Label lbStartDate;
        private System.Windows.Forms.ColumnHeader col_accGroup;
        private System.Windows.Forms.ColumnHeader col_startDate;
        private System.Windows.Forms.ColumnHeader col_spinCount;
        private System.Windows.Forms.ColumnHeader col_shiftCode;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_dayWeek;
        private System.Windows.Forms.ColumnHeader col_accShift;
        private System.Windows.Forms.ColumnHeader col_dirInput;
        private unis.controls.ColorButton btnSave;
        private unis.controls.ColorButton btnSendToTerminal;
        private unis.controls.ColorButton btnClose;
        private ucSubBtn btnDelete;
        private ucSubBtn btnModify;
        private ucSubBtn btnAdd;
    }
}