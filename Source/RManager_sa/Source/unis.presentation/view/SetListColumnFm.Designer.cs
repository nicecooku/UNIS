namespace unis.presentation.view
{
    partial class SetListColumnFm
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
            this.lblInvalid = new System.Windows.Forms.Label();
            this.lblValid = new System.Windows.Forms.Label();
            this.lsvAvailable = new System.Windows.Forms.ListView();
            this.lsvInUse = new System.Windows.Forms.ListView();
            this.btnAllLeft = new unis.controls.PictureBoxEx();
            this.btnAllRight = new unis.controls.PictureBoxEx();
            this.btnLeft = new unis.controls.PictureBoxEx();
            this.btnRight = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.lsvData = new unis.controls.ListViewEx();
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_size = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_visible = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            ((System.ComponentModel.ISupportInitialize)(this.btnAllLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInvalid
            // 
            this.lblInvalid.AutoSize = true;
            this.lblInvalid.Location = new System.Drawing.Point(743, 232);
            this.lblInvalid.Name = "lblInvalid";
            this.lblInvalid.Size = new System.Drawing.Size(105, 12);
            this.lblInvalid.TabIndex = 6;
            this.lblInvalid.Text = "<Invalid Column>";
            this.lblInvalid.Visible = false;
            // 
            // lblValid
            // 
            this.lblValid.AutoSize = true;
            this.lblValid.Location = new System.Drawing.Point(526, 232);
            this.lblValid.Name = "lblValid";
            this.lblValid.Size = new System.Drawing.Size(97, 12);
            this.lblValid.TabIndex = 5;
            this.lblValid.Text = "<Valid Column>";
            this.lblValid.Visible = false;
            // 
            // lsvAvailable
            // 
            this.lsvAvailable.AllowDrop = true;
            this.lsvAvailable.Location = new System.Drawing.Point(743, 247);
            this.lsvAvailable.Name = "lsvAvailable";
            this.lsvAvailable.Size = new System.Drawing.Size(167, 253);
            this.lsvAvailable.TabIndex = 3;
            this.lsvAvailable.UseCompatibleStateImageBehavior = false;
            this.lsvAvailable.View = System.Windows.Forms.View.List;
            this.lsvAvailable.Visible = false;
            this.lsvAvailable.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lsvUse_ItemDrag);
            this.lsvAvailable.DragDrop += new System.Windows.Forms.DragEventHandler(this.lsvUse_DragDrop);
            this.lsvAvailable.DragEnter += new System.Windows.Forms.DragEventHandler(this.lsvUse_DragEnter);
            // 
            // lsvInUse
            // 
            this.lsvInUse.AllowDrop = true;
            this.lsvInUse.Location = new System.Drawing.Point(526, 247);
            this.lsvInUse.Name = "lsvInUse";
            this.lsvInUse.Size = new System.Drawing.Size(167, 253);
            this.lsvInUse.TabIndex = 4;
            this.lsvInUse.UseCompatibleStateImageBehavior = false;
            this.lsvInUse.View = System.Windows.Forms.View.List;
            this.lsvInUse.Visible = false;
            this.lsvInUse.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lsvUnused_ItemDrag);
            this.lsvInUse.DragDrop += new System.Windows.Forms.DragEventHandler(this.lsvUnused_DragDrop);
            this.lsvInUse.DragEnter += new System.Windows.Forms.DragEventHandler(this.lsvUnused_DragEnter);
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
            this.btnAllLeft.Location = new System.Drawing.Point(703, 398);
            this.btnAllLeft.Name = "btnAllLeft";
            this.btnAllLeft.Size = new System.Drawing.Size(31, 23);
            this.btnAllLeft.TabIndex = 16;
            this.btnAllLeft.TabStop = false;
            this.btnAllLeft.Visible = false;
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
            this.btnAllRight.Location = new System.Drawing.Point(703, 372);
            this.btnAllRight.Name = "btnAllRight";
            this.btnAllRight.Size = new System.Drawing.Size(31, 23);
            this.btnAllRight.TabIndex = 17;
            this.btnAllRight.TabStop = false;
            this.btnAllRight.Visible = false;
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
            this.btnLeft.Location = new System.Drawing.Point(703, 340);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(31, 23);
            this.btnLeft.TabIndex = 14;
            this.btnLeft.TabStop = false;
            this.btnLeft.Visible = false;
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
            this.btnRight.Location = new System.Drawing.Point(703, 314);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(31, 23);
            this.btnRight.TabIndex = 15;
            this.btnRight.TabStop = false;
            this.btnRight.Visible = false;
            this.btnRight.Click += new System.EventHandler(this.btnRight_Click);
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
            this.btnApply.Location = new System.Drawing.Point(186, 432);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(80, 27);
            this.btnApply.TabIndex = 19;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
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
            this.btnCancel.Location = new System.Drawing.Point(272, 431);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 27);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.TabStop = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lsvData
            // 
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_name,
            this.col_size,
            this.col_visible});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(233)))), ((int)(((byte)(233)))));
            this.lsvData.Location = new System.Drawing.Point(15, 35);
            this.lsvData.Message = null;
            this.lsvData.MultiSelect = false;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(337, 387);
            this.lsvData.SortList = false;
            this.lsvData.TabIndex = 20;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 185;
            // 
            // col_size
            // 
            this.col_size.Text = "#size";
            this.col_size.Width = 70;
            // 
            // col_visible
            // 
            this.col_visible.Text = "#visible";
            this.col_visible.Width = 70;
            // 
            // SetListColumnFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(368, 474);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAllLeft);
            this.Controls.Add(this.btnAllRight);
            this.Controls.Add(this.btnLeft);
            this.Controls.Add(this.btnRight);
            this.Controls.Add(this.lblInvalid);
            this.Controls.Add(this.lblValid);
            this.Controls.Add(this.lsvAvailable);
            this.Controls.Add(this.lsvInUse);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetListColumnFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetListColumn";
            this.Controls.SetChildIndex(this.lsvInUse, 0);
            this.Controls.SetChildIndex(this.lsvAvailable, 0);
            this.Controls.SetChildIndex(this.lblValid, 0);
            this.Controls.SetChildIndex(this.lblInvalid, 0);
            this.Controls.SetChildIndex(this.btnRight, 0);
            this.Controls.SetChildIndex(this.btnLeft, 0);
            this.Controls.SetChildIndex(this.btnAllRight, 0);
            this.Controls.SetChildIndex(this.btnAllLeft, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnAllLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAllRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInvalid;
        private System.Windows.Forms.Label lblValid;
        private System.Windows.Forms.ListView lsvAvailable;
        private System.Windows.Forms.ListView lsvInUse;
        private unis.controls.PictureBoxEx btnAllLeft;
        private unis.controls.PictureBoxEx btnAllRight;
        private unis.controls.PictureBoxEx btnLeft;
        private unis.controls.PictureBoxEx btnRight;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.PictureBoxEx btnCancel;
        private controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_size;
        private System.Windows.Forms.ColumnHeader col_visible;
    }
}