namespace unis.presentation.view.map
{
    partial class RegTerminalDrawFm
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
            this.lblName = new System.Windows.Forms.Label();
            this.lsvRegData = new System.Windows.Forms.ListView();
            this.col_tid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnlDrawing = new unis.controls.PanelEx();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnOk = new unis.controls.ColorButton();
            this.btnCancel = new unis.controls.ColorButton();
            this.btnGetImg = new unis.controls.ColorButton();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(197, 129);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "#이름";
            // 
            // lsvRegData
            // 
            this.lsvRegData.AllowDrop = true;
            this.lsvRegData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_tid,
            this.col_name});
            this.lsvRegData.FullRowSelect = true;
            this.lsvRegData.GridLines = true;
            this.lsvRegData.Location = new System.Drawing.Point(40, 163);
            this.lsvRegData.MultiSelect = false;
            this.lsvRegData.Name = "lsvRegData";
            this.lsvRegData.Size = new System.Drawing.Size(180, 480);
            this.lsvRegData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvRegData.TabIndex = 8;
            this.lsvRegData.UseCompatibleStateImageBehavior = false;
            this.lsvRegData.View = System.Windows.Forms.View.Details;
            this.lsvRegData.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lsvRegData_ItemDrag);
            this.lsvRegData.DragEnter += new System.Windows.Forms.DragEventHandler(this.lsvRegData_DragEnter);
            this.lsvRegData.DragOver += new System.Windows.Forms.DragEventHandler(this.lsvRegData_DragOver);
            // 
            // col_tid
            // 
            this.col_tid.Text = "#Terminal ID";
            this.col_tid.Width = 67;
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 99;
            // 
            // pnlDrawing
            // 
            this.pnlDrawing.AllowDrop = true;
            this.pnlDrawing.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pnlDrawing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlDrawing.DoubleBuffered = true;
            this.pnlDrawing.Location = new System.Drawing.Point(226, 163);
            this.pnlDrawing.Name = "pnlDrawing";
            this.pnlDrawing.ShowScrollbar = false;
            this.pnlDrawing.Size = new System.Drawing.Size(640, 480);
            this.pnlDrawing.TabIndex = 14;
            this.pnlDrawing.DragDrop += new System.Windows.Forms.DragEventHandler(this.picDrawing_DragDrop);
            this.pnlDrawing.DragEnter += new System.Windows.Forms.DragEventHandler(this.picDrawing_DragEnter);
            this.pnlDrawing.DragOver += new System.Windows.Forms.DragEventHandler(this.pnlDrawing_DragOver);
            this.pnlDrawing.DragLeave += new System.EventHandler(this.pnlDrawing_DragLeave);
            this.pnlDrawing.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDrawing_Paint);
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(50, 129);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 13;
            this.lblCode.Text = "#코드";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(100, 126);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(69, 21);
            this.txtCode.TabIndex = 10;
            this.txtCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(250, 126);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(151, 21);
            this.txtName.TabIndex = 11;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnOk
            // 
            this.btnOk.AccessibleDescription = "";
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOk.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnOk.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnOk.ButtonText = "#확인";
            this.btnOk.ButtonTextColor = System.Drawing.Color.White;
            this.btnOk.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnOk.Location = new System.Drawing.Point(679, 125);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(90, 25);
            this.btnOk.TabIndex = 39;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.AccessibleDescription = "";
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnCancel.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnCancel.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnCancel.ButtonText = "#취소";
            this.btnCancel.ButtonTextColor = System.Drawing.Color.White;
            this.btnCancel.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnCancel.Location = new System.Drawing.Point(775, 125);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.TabIndex = 38;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnGetImg
            // 
            this.btnGetImg.AccessibleDescription = "";
            this.btnGetImg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonText = "#이미지 선택";
            this.btnGetImg.ButtonTextColor = System.Drawing.Color.White;
            this.btnGetImg.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnGetImg.Location = new System.Drawing.Point(416, 125);
            this.btnGetImg.Name = "btnGetImg";
            this.btnGetImg.Size = new System.Drawing.Size(90, 25);
            this.btnGetImg.TabIndex = 39;
            this.btnGetImg.Click += new System.EventHandler(this.btnGetImg_Click);
            // 
            // RegTerminalDrawFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleTopSize = new System.Drawing.Size(826, 65);
            this.ClientSize = new System.Drawing.Size(906, 672);
            this.Controls.Add(this.btnGetImg);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lsvRegData);
            this.Controls.Add(this.pnlDrawing);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            //this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegTerminalDrawFm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegTerminalDrawFm";
            this.Load += new System.EventHandler(this.RegTerminalDrawFm_Load);
            this.Controls.SetChildIndex(this.btnOk, 0);
            this.Controls.SetChildIndex(this.btnCancel, 0);
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.txtCode, 0);
            this.Controls.SetChildIndex(this.lblCode, 0);
            this.Controls.SetChildIndex(this.pnlDrawing, 0);
            this.Controls.SetChildIndex(this.lsvRegData, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.btnGetImg, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.ListView lsvRegData;
        private System.Windows.Forms.ColumnHeader col_tid;
        private System.Windows.Forms.ColumnHeader col_name;
        private unis.controls.PanelEx pnlDrawing;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtName;
        private unis.controls.ColorButton btnOk;
        private unis.controls.ColorButton btnCancel;
        private unis.controls.ColorButton btnGetImg;
    }
}