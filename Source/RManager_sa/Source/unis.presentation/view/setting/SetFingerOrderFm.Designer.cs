namespace unis.presentation.view.setting
{
    partial class SetFingerOrderFm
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
            this.lsvFinger = new System.Windows.Forms.ListView();
            this.col_index = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_finger = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnCancel = new unis.controls.PictureBoxEx();
            this.btnApply = new unis.controls.PictureBoxEx();
            this.btnReset = new unis.controls.ColorButton();
            this.btnTop = new unis.controls.ColorButton();
            this.btnPrev = new unis.controls.ColorButton();
            this.btnNext = new unis.controls.ColorButton();
            this.btnBottom = new unis.controls.ColorButton();
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).BeginInit();
            this.SuspendLayout();
            // 
            // lsvFinger
            // 
            this.lsvFinger.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_index,
            this.col_finger});
            this.lsvFinger.FullRowSelect = true;
            this.lsvFinger.GridLines = true;
            this.lsvFinger.Location = new System.Drawing.Point(12, 76);
            this.lsvFinger.Name = "lsvFinger";
            this.lsvFinger.Size = new System.Drawing.Size(216, 273);
            this.lsvFinger.TabIndex = 8;
            this.lsvFinger.UseCompatibleStateImageBehavior = false;
            this.lsvFinger.View = System.Windows.Forms.View.Details;
            // 
            // col_index
            // 
            this.col_index.Width = 0;
            // 
            // col_finger
            // 
            this.col_finger.Width = 201;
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
            this.btnCancel.Location = new System.Drawing.Point(223, 359);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.TabIndex = 32;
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
            this.btnApply.Location = new System.Drawing.Point(127, 359);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 25);
            this.btnApply.TabIndex = 31;
            this.btnApply.TabStop = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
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
            this.btnReset.Location = new System.Drawing.Point(234, 87);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(80, 25);
            this.btnReset.TabIndex = 69;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnTop
            // 
            this.btnTop.AccessibleDescription = "";
            this.btnTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnTop.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnTop.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnTop.ButtonText = "#맨 앞으로";
            this.btnTop.ButtonTextColor = System.Drawing.Color.White;
            this.btnTop.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnTop.Location = new System.Drawing.Point(234, 127);
            this.btnTop.Name = "btnTop";
            this.btnTop.Size = new System.Drawing.Size(80, 25);
            this.btnTop.TabIndex = 69;
            this.btnTop.Click += new System.EventHandler(this.btnTop_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.AccessibleDescription = "";
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrev.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnPrev.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnPrev.ButtonText = "#앞으로";
            this.btnPrev.ButtonTextColor = System.Drawing.Color.White;
            this.btnPrev.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnPrev.Location = new System.Drawing.Point(234, 153);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(80, 25);
            this.btnPrev.TabIndex = 69;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.AccessibleDescription = "";
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnNext.ButtonText = "#뒤로";
            this.btnNext.ButtonTextColor = System.Drawing.Color.White;
            this.btnNext.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnNext.Location = new System.Drawing.Point(234, 184);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(80, 25);
            this.btnNext.TabIndex = 69;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnBottom
            // 
            this.btnBottom.AccessibleDescription = "";
            this.btnBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnBottom.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnBottom.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnBottom.ButtonText = "#맨 뒤로";
            this.btnBottom.ButtonTextColor = System.Drawing.Color.White;
            this.btnBottom.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnBottom.Location = new System.Drawing.Point(234, 210);
            this.btnBottom.Name = "btnBottom";
            this.btnBottom.Size = new System.Drawing.Size(80, 25);
            this.btnBottom.TabIndex = 69;
            this.btnBottom.Click += new System.EventHandler(this.btnBottom_Click);
            // 
            // SetFingerOrderFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(319, 45);
            this.ClientSize = new System.Drawing.Size(325, 396);
            this.Controls.Add(this.btnBottom);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnTop);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.lsvFinger);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "SetFingerOrderFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SetFingerOrderFm";
            this.Controls.SetChildIndex(this.lsvFinger, 0);
            this.Controls.SetChildIndex(this.btnApply, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.btnReset, 0);
            this.Controls.SetChildIndex(this.btnTop, 0);
            this.Controls.SetChildIndex(this.btnPrev, 0);
            this.Controls.SetChildIndex(this.btnNext, 0);
            this.Controls.SetChildIndex(this.btnBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnCancel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnApply)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvFinger;
        private System.Windows.Forms.ColumnHeader col_finger;
        private System.Windows.Forms.ColumnHeader col_index;
        private unis.controls.PictureBoxEx btnCancel;
        private unis.controls.PictureBoxEx btnApply;
        private unis.controls.ColorButton btnReset;
        private unis.controls.ColorButton btnTop;
        private unis.controls.ColorButton btnPrev;
        private unis.controls.ColorButton btnNext;
        private unis.controls.ColorButton btnBottom;
    }
}