namespace unis.presentation.view.access
{
    partial class InfoAccessAreaFm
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
            this.gbAreaSchedule = new System.Windows.Forms.GroupBox();
            this.cbAccessTime4 = new System.Windows.Forms.ComboBox();
            this.cbAccessTime3 = new System.Windows.Forms.ComboBox();
            this.cbAccessTime2 = new System.Windows.Forms.ComboBox();
            this.cbAccessTime1 = new System.Windows.Forms.ComboBox();
            this.lbDoor4 = new System.Windows.Forms.Label();
            this.lbDoor3 = new System.Windows.Forms.Label();
            this.lbDoor2 = new System.Windows.Forms.Label();
            this.lbDoor1 = new System.Windows.Forms.Label();
            this.lbAreaCode = new System.Windows.Forms.Label();
            this.cbAreaCode = new System.Windows.Forms.ComboBox();
            this.lbAreaName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.gbTerminalAdd = new System.Windows.Forms.GroupBox();
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_access = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClose = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.gbAreaSchedule.SuspendLayout();
            this.gbTerminalAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // gbAreaSchedule
            // 
            this.gbAreaSchedule.Controls.Add(this.cbAccessTime4);
            this.gbAreaSchedule.Controls.Add(this.cbAccessTime3);
            this.gbAreaSchedule.Controls.Add(this.cbAccessTime2);
            this.gbAreaSchedule.Controls.Add(this.cbAccessTime1);
            this.gbAreaSchedule.Controls.Add(this.lbDoor4);
            this.gbAreaSchedule.Controls.Add(this.lbDoor3);
            this.gbAreaSchedule.Controls.Add(this.lbDoor2);
            this.gbAreaSchedule.Controls.Add(this.lbDoor1);
            this.gbAreaSchedule.Location = new System.Drawing.Point(43, 163);
            this.gbAreaSchedule.Name = "gbAreaSchedule";
            this.gbAreaSchedule.Size = new System.Drawing.Size(432, 130);
            this.gbAreaSchedule.TabIndex = 0;
            this.gbAreaSchedule.TabStop = false;
            this.gbAreaSchedule.Text = "#출입시간";
            // 
            // cbAccessTime4
            // 
            this.cbAccessTime4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccessTime4.FormattingEnabled = true;
            this.cbAccessTime4.Location = new System.Drawing.Point(97, 96);
            this.cbAccessTime4.Name = "cbAccessTime4";
            this.cbAccessTime4.Size = new System.Drawing.Size(310, 20);
            this.cbAccessTime4.TabIndex = 6;
            // 
            // cbAccessTime3
            // 
            this.cbAccessTime3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccessTime3.FormattingEnabled = true;
            this.cbAccessTime3.Location = new System.Drawing.Point(97, 74);
            this.cbAccessTime3.Name = "cbAccessTime3";
            this.cbAccessTime3.Size = new System.Drawing.Size(310, 20);
            this.cbAccessTime3.TabIndex = 5;
            // 
            // cbAccessTime2
            // 
            this.cbAccessTime2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccessTime2.FormattingEnabled = true;
            this.cbAccessTime2.Location = new System.Drawing.Point(97, 52);
            this.cbAccessTime2.Name = "cbAccessTime2";
            this.cbAccessTime2.Size = new System.Drawing.Size(310, 20);
            this.cbAccessTime2.TabIndex = 4;
            // 
            // cbAccessTime1
            // 
            this.cbAccessTime1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccessTime1.FormattingEnabled = true;
            this.cbAccessTime1.Location = new System.Drawing.Point(97, 29);
            this.cbAccessTime1.Name = "cbAccessTime1";
            this.cbAccessTime1.Size = new System.Drawing.Size(310, 20);
            this.cbAccessTime1.TabIndex = 3;
            // 
            // lbDoor4
            // 
            this.lbDoor4.AutoSize = true;
            this.lbDoor4.Location = new System.Drawing.Point(15, 99);
            this.lbDoor4.Name = "lbDoor4";
            this.lbDoor4.Size = new System.Drawing.Size(57, 12);
            this.lbDoor4.TabIndex = 1;
            this.lbDoor4.Text = "#출입문 4";
            // 
            // lbDoor3
            // 
            this.lbDoor3.AutoSize = true;
            this.lbDoor3.Location = new System.Drawing.Point(15, 77);
            this.lbDoor3.Name = "lbDoor3";
            this.lbDoor3.Size = new System.Drawing.Size(57, 12);
            this.lbDoor3.TabIndex = 1;
            this.lbDoor3.Text = "#출입문 3";
            // 
            // lbDoor2
            // 
            this.lbDoor2.AutoSize = true;
            this.lbDoor2.Location = new System.Drawing.Point(15, 55);
            this.lbDoor2.Name = "lbDoor2";
            this.lbDoor2.Size = new System.Drawing.Size(57, 12);
            this.lbDoor2.TabIndex = 1;
            this.lbDoor2.Text = "#출입문 2";
            // 
            // lbDoor1
            // 
            this.lbDoor1.AutoSize = true;
            this.lbDoor1.Location = new System.Drawing.Point(15, 32);
            this.lbDoor1.Name = "lbDoor1";
            this.lbDoor1.Size = new System.Drawing.Size(57, 12);
            this.lbDoor1.TabIndex = 1;
            this.lbDoor1.Text = "#출입문 1";
            // 
            // lbAreaCode
            // 
            this.lbAreaCode.AutoSize = true;
            this.lbAreaCode.Location = new System.Drawing.Point(41, 128);
            this.lbAreaCode.Name = "lbAreaCode";
            this.lbAreaCode.Size = new System.Drawing.Size(39, 12);
            this.lbAreaCode.TabIndex = 1;
            this.lbAreaCode.Text = "#코 드";
            // 
            // cbAreaCode
            // 
            this.cbAreaCode.FormattingEnabled = true;
            this.cbAreaCode.Location = new System.Drawing.Point(98, 125);
            this.cbAreaCode.MaxLength = 4;
            this.cbAreaCode.Name = "cbAreaCode";
            this.cbAreaCode.Size = new System.Drawing.Size(121, 20);
            this.cbAreaCode.TabIndex = 1;
            this.cbAreaCode.SelectedIndexChanged += new System.EventHandler(this.cbAreaCode_SelectedIndexChanged);
            // 
            // lbAreaName
            // 
            this.lbAreaName.AutoSize = true;
            this.lbAreaName.Location = new System.Drawing.Point(280, 128);
            this.lbAreaName.Name = "lbAreaName";
            this.lbAreaName.Size = new System.Drawing.Size(39, 12);
            this.lbAreaName.TabIndex = 1;
            this.lbAreaName.Text = "#이 름";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(325, 124);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(149, 21);
            this.txtName.TabIndex = 2;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // gbTerminalAdd
            // 
            this.gbTerminalAdd.Controls.Add(this.lsvTerminal);
            this.gbTerminalAdd.Location = new System.Drawing.Point(43, 308);
            this.gbTerminalAdd.Name = "gbTerminalAdd";
            this.gbTerminalAdd.Size = new System.Drawing.Size(431, 273);
            this.gbTerminalAdd.TabIndex = 4;
            this.gbTerminalAdd.TabStop = false;
            this.gbTerminalAdd.Text = "#단말기 추가";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_access});
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvTerminal.Location = new System.Drawing.Point(9, 22);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(416, 238);
            this.lsvTerminal.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 0;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            this.lsvTerminal.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lsvTerminal_ItemChecked);
            // 
            // col_id
            // 
            this.col_id.Text = "#아이디";
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 100;
            // 
            // col_access
            // 
            this.col_access.Text = "#출입 구역";
            this.col_access.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_access.Width = 100;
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
            this.btnClose.Location = new System.Drawing.Point(374, 592);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 25);
            this.btnClose.TabIndex = 10;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnCancel_Click);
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
            this.btnApply.Location = new System.Drawing.Point(268, 592);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 25);
            this.btnApply.TabIndex = 9;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // InfoAccessAreaFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "코드별로 출입 가능한 단말기를 설정한다. 설정한 값은 출입그룹을 설정할 때 사용 됩니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(434, 65);
            this.ClientSize = new System.Drawing.Size(514, 646);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.gbTerminalAdd);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cbAreaCode);
            this.Controls.Add(this.lbAreaName);
            this.Controls.Add(this.lbAreaCode);
            this.Controls.Add(this.gbAreaSchedule);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "InfoAccessAreaFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "InfoAccessAreaFm";
            this.Load += new System.EventHandler(this.InfoAccessAreaFm_Load);
            this.Controls.SetChildIndex(this.gbAreaSchedule, 0);
            this.Controls.SetChildIndex(this.lbAreaCode, 0);
            this.Controls.SetChildIndex(this.lbAreaName, 0);
            this.Controls.SetChildIndex(this.cbAreaCode, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.gbTerminalAdd, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.gbAreaSchedule.ResumeLayout(false);
            this.gbAreaSchedule.PerformLayout();
            this.gbTerminalAdd.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAreaSchedule;
        private System.Windows.Forms.Label lbAreaCode;
        private System.Windows.Forms.ComboBox cbAreaCode;
        private System.Windows.Forms.Label lbAreaName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cbAccessTime4;
        private System.Windows.Forms.ComboBox cbAccessTime3;
        private System.Windows.Forms.ComboBox cbAccessTime2;
        private System.Windows.Forms.ComboBox cbAccessTime1;
        private System.Windows.Forms.Label lbDoor4;
        private System.Windows.Forms.Label lbDoor3;
        private System.Windows.Forms.Label lbDoor2;
        private System.Windows.Forms.Label lbDoor1;
        private System.Windows.Forms.GroupBox gbTerminalAdd;
        private unis.controls.ListViewEx lsvTerminal;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_access;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnApply;
    }
}