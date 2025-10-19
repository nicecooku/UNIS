namespace unis.presentation.view.terminal
{
    partial class SetAdminTerminalFm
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
            this.cbbAdmin = new System.Windows.Forms.ComboBox();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.grbSetTerminal = new System.Windows.Forms.GroupBox();
            this.btnLeftAll = new unis.controls.PictureBoxEx();
            this.btnRightAll = new unis.controls.PictureBoxEx();
            this.btnLeft = new unis.controls.PictureBoxEx();
            this.btnRight = new unis.controls.PictureBoxEx();
            this.lblSelectionTid = new System.Windows.Forms.Label();
            this.lblPossibeTid = new System.Windows.Forms.Label();
            this.lsvSelect = new unis.controls.ListViewEx();
            this.col_check1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_selectID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_selectName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvAble = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ableID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ableName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnClose = new unis.controls.PictureBoxEx();
            this.grbSetTerminal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbAdmin
            // 
            this.cbbAdmin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbAdmin.FormattingEnabled = true;
            this.cbbAdmin.Location = new System.Drawing.Point(105, 127);
            this.cbbAdmin.Name = "cbbAdmin";
            this.cbbAdmin.Size = new System.Drawing.Size(370, 20);
            this.cbbAdmin.TabIndex = 5;
            this.cbbAdmin.SelectedIndexChanged += new System.EventHandler(this.cbbAdmin_SelectedIndexChanged);
            // 
            // lblAdmin
            // 
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Location = new System.Drawing.Point(51, 131);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(47, 12);
            this.lblAdmin.TabIndex = 6;
            this.lblAdmin.Text = "#관리자";
            // 
            // grbSetTerminal
            // 
            this.grbSetTerminal.Controls.Add(this.btnLeftAll);
            this.grbSetTerminal.Controls.Add(this.btnRightAll);
            this.grbSetTerminal.Controls.Add(this.btnLeft);
            this.grbSetTerminal.Controls.Add(this.btnRight);
            this.grbSetTerminal.Controls.Add(this.lblSelectionTid);
            this.grbSetTerminal.Controls.Add(this.lblPossibeTid);
            this.grbSetTerminal.Controls.Add(this.lsvSelect);
            this.grbSetTerminal.Controls.Add(this.lsvAble);
            this.grbSetTerminal.Location = new System.Drawing.Point(39, 164);
            this.grbSetTerminal.Name = "grbSetTerminal";
            this.grbSetTerminal.Size = new System.Drawing.Size(445, 299);
            this.grbSetTerminal.TabIndex = 7;
            this.grbSetTerminal.TabStop = false;
            this.grbSetTerminal.Text = "#관리 단말기 지정";
            // 
            // btnLeftAll
            // 
            this.btnLeftAll.BackColor = System.Drawing.Color.Transparent;
            this.btnLeftAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_04;
            this.btnLeftAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeftAll.ButtonDown = null;
            this.btnLeftAll.ButtonEnter = null;
            this.btnLeftAll.ButtonLeave = null;
            this.btnLeftAll.ButtonText = "";
            this.btnLeftAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeftAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeftAll.ButtonTextSize = 1;
            this.btnLeftAll.ButtonUp = null;
            this.btnLeftAll.Location = new System.Drawing.Point(207, 180);
            this.btnLeftAll.Name = "btnLeftAll";
            this.btnLeftAll.Size = new System.Drawing.Size(31, 23);
            this.btnLeftAll.TabIndex = 6;
            this.btnLeftAll.TabStop = false;
            this.btnLeftAll.Click += new System.EventHandler(this.btnLeftAll_Click);
            // 
            // btnRightAll
            // 
            this.btnRightAll.BackColor = System.Drawing.Color.Transparent;
            this.btnRightAll.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_03;
            this.btnRightAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRightAll.ButtonDown = null;
            this.btnRightAll.ButtonEnter = null;
            this.btnRightAll.ButtonLeave = null;
            this.btnRightAll.ButtonText = "";
            this.btnRightAll.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRightAll.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRightAll.ButtonTextSize = 1;
            this.btnRightAll.ButtonUp = null;
            this.btnRightAll.Location = new System.Drawing.Point(207, 154);
            this.btnRightAll.Name = "btnRightAll";
            this.btnRightAll.Size = new System.Drawing.Size(31, 23);
            this.btnRightAll.TabIndex = 7;
            this.btnRightAll.TabStop = false;
            this.btnRightAll.Click += new System.EventHandler(this.btnRightAll_Click);
            // 
            // btnLeft
            // 
            this.btnLeft.BackColor = System.Drawing.Color.Transparent;
            this.btnLeft.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_02;
            this.btnLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeft.ButtonDown = null;
            this.btnLeft.ButtonEnter = null;
            this.btnLeft.ButtonLeave = null;
            this.btnLeft.ButtonText = "";
            this.btnLeft.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLeft.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnLeft.ButtonTextSize = 1;
            this.btnLeft.ButtonUp = null;
            this.btnLeft.Location = new System.Drawing.Point(207, 122);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(31, 23);
            this.btnLeft.TabIndex = 4;
            this.btnLeft.TabStop = false;
            this.btnLeft.Click += new System.EventHandler(this.btnLeft_Click);
            // 
            // btnRight
            // 
            this.btnRight.BackColor = System.Drawing.Color.Transparent;
            this.btnRight.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_01;
            this.btnRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRight.ButtonDown = null;
            this.btnRight.ButtonEnter = null;
            this.btnRight.ButtonLeave = null;
            this.btnRight.ButtonText = "";
            this.btnRight.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRight.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnRight.ButtonTextSize = 1;
            this.btnRight.ButtonUp = null;
            this.btnRight.Location = new System.Drawing.Point(207, 96);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(31, 23);
            this.btnRight.TabIndex = 5;
            this.btnRight.TabStop = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // lblSelectionTid
            // 
            this.lblSelectionTid.AutoSize = true;
            this.lblSelectionTid.Location = new System.Drawing.Point(242, 17);
            this.lblSelectionTid.Name = "lblSelectionTid";
            this.lblSelectionTid.Size = new System.Drawing.Size(103, 12);
            this.lblSelectionTid.TabIndex = 1;
            this.lblSelectionTid.Text = "#관리 대상 단말기";
            // 
            // lblPossibeTid
            // 
            this.lblPossibeTid.AutoSize = true;
            this.lblPossibeTid.Location = new System.Drawing.Point(6, 17);
            this.lblPossibeTid.Name = "lblPossibeTid";
            this.lblPossibeTid.Size = new System.Drawing.Size(115, 12);
            this.lblPossibeTid.TabIndex = 1;
            this.lblPossibeTid.Text = "#관리 가능한 단말기";
            // 
            // lsvSelect
            // 
            this.lsvSelect.CheckBoxes = true;
            this.lsvSelect.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check1,
            this.col_selectID,
            this.col_selectName});
            this.lsvSelect.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvSelect.GridLines = true;
            this.lsvSelect.GridLinesColor = System.Drawing.Color.White;
            this.lsvSelect.Location = new System.Drawing.Point(244, 32);
            this.lsvSelect.Message = null;
            this.lsvSelect.Name = "lsvSelect";
            this.lsvSelect.Size = new System.Drawing.Size(192, 261);
            this.lsvSelect.SortList = false;
            this.lsvSelect.TabIndex = 0;
            this.lsvSelect.UseCompatibleStateImageBehavior = false;
            this.lsvSelect.View = System.Windows.Forms.View.Details;
            // 
            // col_check1
            // 
            this.col_check1.Width = 25;
            // 
            // lsvAble
            // 
            this.lsvAble.CheckBoxes = true;
            this.lsvAble.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_ableID,
            this.col_ableName});
            this.lsvAble.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvAble.GridLines = true;
            this.lsvAble.GridLinesColor = System.Drawing.Color.White;
            this.lsvAble.Location = new System.Drawing.Point(8, 32);
            this.lsvAble.Message = null;
            this.lsvAble.Name = "lsvAble";
            this.lsvAble.Size = new System.Drawing.Size(192, 261);
            this.lsvAble.SortList = false;
            this.lsvAble.TabIndex = 0;
            this.lsvAble.UseCompatibleStateImageBehavior = false;
            this.lsvAble.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Width = 25;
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
            this.btnApply.Location = new System.Drawing.Point(298, 472);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 11;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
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
            this.btnClose.Location = new System.Drawing.Point(394, 472);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 10;
            this.btnClose.TabStop = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SetAdminTerminalFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(442, 65);
            this.ClientSize = new System.Drawing.Size(522, 522);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grbSetTerminal);
            this.Controls.Add(this.lblAdmin);
            this.Controls.Add(this.cbbAdmin);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetAdminTerminalFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetAdminTerminalFm";
            this.Controls.SetChildIndex(this.cbbAdmin, 0);
            this.Controls.SetChildIndex(this.lblAdmin, 0);
            this.Controls.SetChildIndex(this.grbSetTerminal, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.grbSetTerminal.ResumeLayout(false);
            this.grbSetTerminal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeftAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRightAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbAdmin;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.GroupBox grbSetTerminal;
        private System.Windows.Forms.Label lblPossibeTid;
        private unis.controls.ListViewEx lsvSelect;
        private unis.controls.ListViewEx lsvAble;
        private System.Windows.Forms.Label lblSelectionTid;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_ableID;
        private System.Windows.Forms.ColumnHeader col_check1;
        private System.Windows.Forms.ColumnHeader col_selectID;
        private System.Windows.Forms.ColumnHeader col_ableName;
        private System.Windows.Forms.ColumnHeader col_selectName;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.PictureBoxEx btnClose;
        private unis.controls.PictureBoxEx btnLeftAll;
        private unis.controls.PictureBoxEx btnRightAll;
        private unis.controls.PictureBoxEx btnLeft;
        private unis.controls.PictureBoxEx btnRight;
    }
}