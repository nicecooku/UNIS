namespace unis.presentation.view.menu
{
    partial class SetCSVFormatFm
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
            this.lsvAble = new unis.controls.ListViewEx();
            this.col_ableNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_ableName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblPossible = new System.Windows.Forms.Label();
            this.lsvSelected = new unis.controls.ListViewEx();
            this.col_selectNo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_selectName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblSelected = new System.Windows.Forms.Label();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnAllLeft = new unis.controls.PictureBoxEx();
            this.btnAllRight = new unis.controls.PictureBoxEx();
            this.btnLeft = new unis.controls.PictureBoxEx();
            this.btnRight = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvAble
            // 
            this.lsvAble.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_ableNo,
            this.col_ableName});
            this.lsvAble.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvAble.FullRowSelect = true;
            this.lsvAble.GridLines = true;
            this.lsvAble.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvAble.Location = new System.Drawing.Point(12, 52);
            this.lsvAble.Message = null;
            this.lsvAble.Name = "lsvAble";
            this.lsvAble.Size = new System.Drawing.Size(229, 300);
            this.lsvAble.SortList = false;
            this.lsvAble.TabIndex = 0;
            this.lsvAble.UseCompatibleStateImageBehavior = false;
            this.lsvAble.View = System.Windows.Forms.View.Details;
            // 
            // col_ableName
            // 
            this.col_ableName.Width = 138;
            // 
            // lblPossible
            // 
            this.lblPossible.Location = new System.Drawing.Point(13, 31);
            this.lblPossible.Name = "lblPossible";
            this.lblPossible.Size = new System.Drawing.Size(228, 15);
            this.lblPossible.TabIndex = 1;
            this.lblPossible.Text = "#관리 가능한 단말기";
            this.lblPossible.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lsvSelected
            // 
            this.lsvSelected.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_selectNo,
            this.col_selectName});
            this.lsvSelected.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvSelected.FullRowSelect = true;
            this.lsvSelected.GridLines = true;
            this.lsvSelected.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvSelected.Location = new System.Drawing.Point(290, 52);
            this.lsvSelected.Message = null;
            this.lsvSelected.Name = "lsvSelected";
            this.lsvSelected.Size = new System.Drawing.Size(229, 300);
            this.lsvSelected.SortList = false;
            this.lsvSelected.TabIndex = 0;
            this.lsvSelected.UseCompatibleStateImageBehavior = false;
            this.lsvSelected.View = System.Windows.Forms.View.Details;
            // 
            // col_selectName
            // 
            this.col_selectName.Width = 141;
            // 
            // lblSelected
            // 
            this.lblSelected.Location = new System.Drawing.Point(292, 31);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(231, 15);
            this.lblSelected.TabIndex = 1;
            this.lblSelected.Text = "#관리 대상 단말기";
            this.lblSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#닫기";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(428, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.TabIndex = 57;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            this.btnApply.Location = new System.Drawing.Point(332, 360);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 58;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnAllLeft
            // 
            this.btnAllLeft.BackColor = System.Drawing.Color.Transparent;
            this.btnAllLeft.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_04;
            this.btnAllLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAllLeft.ButtonDown = null;
            this.btnAllLeft.ButtonEnter = null;
            this.btnAllLeft.ButtonLeave = null;
            this.btnAllLeft.ButtonText = "";
            this.btnAllLeft.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAllLeft.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnAllLeft.ButtonTextSize = 1;
            this.btnAllLeft.ButtonUp = null;
            this.btnAllLeft.Location = new System.Drawing.Point(250, 226);
            this.btnAllLeft.Name = "btnAllLeft";
            this.btnAllLeft.Size = new System.Drawing.Size(31, 23);
            this.btnAllLeft.TabIndex = 61;
            this.btnAllLeft.TabStop = false;
            this.btnAllLeft.Click += new System.EventHandler(this.btnAllLeft_Click);
            // 
            // btnAllRight
            // 
            this.btnAllRight.BackColor = System.Drawing.Color.Transparent;
            this.btnAllRight.BackgroundImage = global::unis.presentation.Properties.Resources.bt_arw_03;
            this.btnAllRight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAllRight.ButtonDown = null;
            this.btnAllRight.ButtonEnter = null;
            this.btnAllRight.ButtonLeave = null;
            this.btnAllRight.ButtonText = "";
            this.btnAllRight.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAllRight.ButtonTextColor = System.Drawing.Color.Empty;
            this.btnAllRight.ButtonTextSize = 1;
            this.btnAllRight.ButtonUp = null;
            this.btnAllRight.Location = new System.Drawing.Point(250, 200);
            this.btnAllRight.Name = "btnAllRight";
            this.btnAllRight.Size = new System.Drawing.Size(31, 23);
            this.btnAllRight.TabIndex = 62;
            this.btnAllRight.TabStop = false;
            this.btnAllRight.Click += new System.EventHandler(this.btnAllRight_Click);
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
            this.btnLeft.Location = new System.Drawing.Point(250, 168);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(31, 23);
            this.btnLeft.TabIndex = 59;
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
            this.btnRight.Location = new System.Drawing.Point(250, 142);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(31, 23);
            this.btnRight.TabIndex = 60;
            this.btnRight.TabStop = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
            // 
            // SetCSVFormatFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(530, 394);
            this.Controls.Add(this.btnAllLeft);
            this.Controls.Add(this.btnAllRight);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.btnRight);
            this.Controls.Add(this.lblSelected);
            this.Controls.Add(this.lblPossible);
            this.Controls.Add(this.lsvSelected);
            this.Controls.Add(this.lsvAble);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetCSVFormatFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetCSVFormatFm";
            this.Load += new System.EventHandler(this.SetCSVFormatFm_Load);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.lsvAble, 0);
            this.Controls.SetChildIndex(this.lsvSelected, 0);
            this.Controls.SetChildIndex(this.lblPossible, 0);
            this.Controls.SetChildIndex(this.lblSelected, 0);
            this.Controls.SetChildIndex(this.btnRight, 0);
            this.Controls.SetChildIndex(this.btnLeft, 0);
            this.Controls.SetChildIndex(this.btnAllRight, 0);
            this.Controls.SetChildIndex(this.btnAllLeft, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private unis.controls.ListViewEx lsvAble;
        private System.Windows.Forms.Label lblPossible;
        private unis.controls.ListViewEx lsvSelected;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.ColumnHeader col_ableNo;
        private System.Windows.Forms.ColumnHeader col_ableName;
        private System.Windows.Forms.ColumnHeader col_selectNo;
        private System.Windows.Forms.ColumnHeader col_selectName;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.PictureBoxEx btnAllLeft;
        private unis.controls.PictureBoxEx btnAllRight;
        private unis.controls.PictureBoxEx btnLeft;
        private unis.controls.PictureBoxEx btnRight;
    }
}