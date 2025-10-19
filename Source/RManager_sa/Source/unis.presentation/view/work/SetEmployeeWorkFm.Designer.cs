namespace unis.presentation.view.work
{
    partial class SetEmployeeWorkFm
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
            this.lsvData = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_unique = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_wCode = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbbSetWork = new System.Windows.Forms.ComboBox();
            this.lblSetWork = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSet = new unis.controls.ColorButton();
            this.SuspendLayout();
            // 
            // lsvData
            // 
            this.lsvData.CheckBoxes = true;
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_unique,
            this.col_wCode});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvData.Location = new System.Drawing.Point(40, 164);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(438, 390);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 8;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 31;
            // 
            // col_id
            // 
            this.col_id.Width = 77;
            // 
            // col_name
            // 
            this.col_name.Width = 80;
            // 
            // col_unique
            // 
            this.col_unique.Width = 87;
            // 
            // col_wCode
            // 
            this.col_wCode.Width = 111;
            // 
            // cbbSetWork
            // 
            this.cbbSetWork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSetWork.FormattingEnabled = true;
            this.cbbSetWork.Location = new System.Drawing.Point(151, 131);
            this.cbbSetWork.Name = "cbbSetWork";
            this.cbbSetWork.Size = new System.Drawing.Size(229, 20);
            this.cbbSetWork.TabIndex = 9;
            // 
            // lblSetWork
            // 
            this.lblSetWork.AutoSize = true;
            this.lblSetWork.Location = new System.Drawing.Point(58, 134);
            this.lblSetWork.Name = "lblSetWork";
            this.lblSetWork.Size = new System.Drawing.Size(63, 12);
            this.lblSetWork.TabIndex = 10;
            this.lblSetWork.Text = "#근태 지정";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(378, 565);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 27);
            this.btnClose.TabIndex = 19;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSet
            // 
            this.btnSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSet.ButtonText = "#설정";
            this.btnSet.ButtonTextColor = System.Drawing.Color.White;
            this.btnSet.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(200)))), ((int)(((byte)(24)))));
            this.btnSet.ForeColor = System.Drawing.Color.White;
            this.btnSet.Location = new System.Drawing.Point(386, 128);
            this.btnSet.Name = "btnSet";
            this.btnSet.Size = new System.Drawing.Size(91, 27);
            this.btnSet.TabIndex = 18;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // SetEmployeeWorkFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "사원 근태 지정에서는 등록된 사원들의 근태 코드를 일괄지정 할 수 있습니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(438, 65);
            this.ClientSize = new System.Drawing.Size(518, 618);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSet);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.cbbSetWork);
            this.Controls.Add(this.lblSetWork);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetEmployeeWorkFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetEmployeeWorkFm";
            this.Controls.SetChildIndex(this.lblSetWork, 0);
            this.Controls.SetChildIndex(this.cbbSetWork, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.btnSet, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.ComboBox cbbSetWork;
        private System.Windows.Forms.Label lblSetWork;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_unique;
        private System.Windows.Forms.ColumnHeader col_wCode;
        private unis.controls.ColorButton btnClose;
        private unis.controls.ColorButton btnSet;
    }
}