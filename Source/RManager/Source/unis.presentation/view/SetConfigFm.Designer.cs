namespace unis.presentation.view
{
    partial class SetConfigFm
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
            this.lbSelectColumnView = new System.Windows.Forms.Label();
            this.lsvSelectColumn = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_content = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_size = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_remark = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnReset = new unis.controls.ColorButton();
            this.btnMovePrev = new unis.controls.ColorButton();
            this.btnMoveNext = new unis.controls.ColorButton();
            this.btnMoveTop = new unis.controls.ColorButton();
            this.btnMoveBottom = new unis.controls.ColorButton();
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // lbSelectColumnView
            // 
            this.lbSelectColumnView.AutoSize = true;
            this.lbSelectColumnView.Location = new System.Drawing.Point(39, 128);
            this.lbSelectColumnView.Name = "lbSelectColumnView";
            this.lbSelectColumnView.Size = new System.Drawing.Size(91, 12);
            this.lbSelectColumnView.TabIndex = 8;
            this.lbSelectColumnView.Text = "#조회 항목 지정";
            // 
            // lsvSelectColumn
            // 
            this.lsvSelectColumn.CheckBoxes = true;
            this.lsvSelectColumn.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_content,
            this.col_size,
            this.col_remark});
            this.lsvSelectColumn.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvSelectColumn.FullRowSelect = true;
            this.lsvSelectColumn.GridLines = true;
            this.lsvSelectColumn.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lsvSelectColumn.Location = new System.Drawing.Point(40, 153);
            this.lsvSelectColumn.Message = null;
            this.lsvSelectColumn.MultiSelect = false;
            this.lsvSelectColumn.Name = "lsvSelectColumn";
            this.lsvSelectColumn.Size = new System.Drawing.Size(334, 369);
            this.lsvSelectColumn.SortList = true;
            this.lsvSelectColumn.TabIndex = 0;
            this.lsvSelectColumn.UseCompatibleStateImageBehavior = false;
            this.lsvSelectColumn.View = System.Windows.Forms.View.Details;
            // 
            // col_check
            // 
            this.col_check.Text = "#체크";
            this.col_check.Width = 50;
            // 
            // col_content
            // 
            this.col_content.Text = "#항목 내용";
            this.col_content.Width = 130;
            // 
            // col_size
            // 
            this.col_size.Text = "#사이즈";
            this.col_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_size.Width = 50;
            // 
            // col_remark
            // 
            this.col_remark.Text = "#비고";
            this.col_remark.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_remark.Width = 80;
            // 
            // btnReset
            // 
            this.btnReset.AccessibleDescription = "";
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnReset.ButtonText = "#초기화";
            this.btnReset.ButtonTextColor = System.Drawing.Color.White;
            this.btnReset.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnReset.Location = new System.Drawing.Point(380, 153);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(78, 29);
            this.btnReset.TabIndex = 33;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnMovePrev
            // 
            this.btnMovePrev.AccessibleDescription = "";
            this.btnMovePrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMovePrev.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMovePrev.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnMovePrev.ButtonText = "#앞으로";
            this.btnMovePrev.ButtonTextColor = System.Drawing.Color.White;
            this.btnMovePrev.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnMovePrev.Location = new System.Drawing.Point(380, 231);
            this.btnMovePrev.Name = "btnMovePrev";
            this.btnMovePrev.Size = new System.Drawing.Size(78, 29);
            this.btnMovePrev.TabIndex = 33;
            this.btnMovePrev.Click += new System.EventHandler(this.btnMovePrev_Click);
            // 
            // btnMoveNext
            // 
            this.btnMoveNext.AccessibleDescription = "";
            this.btnMoveNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveNext.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveNext.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnMoveNext.ButtonText = "#뒤로";
            this.btnMoveNext.ButtonTextColor = System.Drawing.Color.White;
            this.btnMoveNext.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnMoveNext.Location = new System.Drawing.Point(380, 266);
            this.btnMoveNext.Name = "btnMoveNext";
            this.btnMoveNext.Size = new System.Drawing.Size(78, 29);
            this.btnMoveNext.TabIndex = 33;
            this.btnMoveNext.Click += new System.EventHandler(this.btnMoveNext_Click);
            // 
            // btnMoveTop
            // 
            this.btnMoveTop.AccessibleDescription = "";
            this.btnMoveTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveTop.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveTop.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnMoveTop.ButtonText = "#맨 앞으로";
            this.btnMoveTop.ButtonTextColor = System.Drawing.Color.White;
            this.btnMoveTop.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnMoveTop.Location = new System.Drawing.Point(380, 310);
            this.btnMoveTop.Name = "btnMoveTop";
            this.btnMoveTop.Size = new System.Drawing.Size(78, 29);
            this.btnMoveTop.TabIndex = 33;
            this.btnMoveTop.Click += new System.EventHandler(this.btnMoveTop_Click);
            // 
            // btnMoveBottom
            // 
            this.btnMoveBottom.AccessibleDescription = "";
            this.btnMoveBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveBottom.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnMoveBottom.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnMoveBottom.ButtonText = "#맨 뒤로";
            this.btnMoveBottom.ButtonTextColor = System.Drawing.Color.White;
            this.btnMoveBottom.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnMoveBottom.Location = new System.Drawing.Point(380, 345);
            this.btnMoveBottom.Name = "btnMoveBottom";
            this.btnMoveBottom.Size = new System.Drawing.Size(78, 29);
            this.btnMoveBottom.TabIndex = 33;
            this.btnMoveBottom.Click += new System.EventHandler(this.btnMoveBottom_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.ButtonDown = global::unis.presentation.Properties.Resources.bt_gry_click;
            this.btnCancel.ButtonEnter = null;
            this.btnCancel.ButtonLeave = null;
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextSize = 9;
            this.btnCancel.ButtonUp = global::unis.presentation.Properties.Resources.bt_gry;
            this.btnCancel.Location = new System.Drawing.Point(367, 533);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(95, 27);
            this.btnCancel.TabIndex = 38;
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
            this.btnApply.Location = new System.Drawing.Point(266, 533);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(95, 27);
            this.btnApply.TabIndex = 37;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // SetConfigFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(417, 65);
            this.ClientSize = new System.Drawing.Size(497, 587);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnMoveBottom);
            this.Controls.Add(this.btnMoveTop);
            this.Controls.Add(this.btnMoveNext);
            this.Controls.Add(this.btnMovePrev);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lsvSelectColumn);
            this.Controls.Add(this.lbSelectColumnView);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetConfigFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetConfigFm";
            this.Load += new System.EventHandler(this.SetConfigFm_Load);
            this.Controls.SetChildIndex(this.lbSelectColumnView, 0);
            this.Controls.SetChildIndex(this.lsvSelectColumn, 0);
            this.Controls.SetChildIndex(this.btnReset, 0);
            this.Controls.SetChildIndex(this.btnMovePrev, 0);
            this.Controls.SetChildIndex(this.btnMoveNext, 0);
            this.Controls.SetChildIndex(this.btnMoveTop, 0);
            this.Controls.SetChildIndex(this.btnMoveBottom, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbSelectColumnView;
        private unis.controls.ListViewEx lsvSelectColumn;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_content;
        private System.Windows.Forms.ColumnHeader col_remark;
        private controls.ColorButton btnReset;
        private controls.ColorButton btnMovePrev;
        private controls.ColorButton btnMoveNext;
        private controls.ColorButton btnMoveTop;
        private controls.ColorButton btnMoveBottom;
        private System.Windows.Forms.ColumnHeader col_size;
        private controls.PictureBoxEx btnCancel;
        private controls.PictureBoxEx btnApply;
    }
}