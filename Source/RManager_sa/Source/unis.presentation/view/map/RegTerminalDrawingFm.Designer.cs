namespace unis.presentation.view.map
{
    partial class RegTerminalDrawingFm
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
            this.lsvRegData = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_fileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.ptbDrawing = new System.Windows.Forms.PictureBox();
            this.pnlImg = new System.Windows.Forms.Panel();
            this.btnDelete = new unis.controls.ColorButton();
            this.btnModify = new unis.controls.ColorButton();
            this.btnGetImg = new unis.controls.ColorButton();
            this.btnRegist = new unis.controls.ColorButton();
            this.btnClose = new unis.controls.ColorButton();
            ((System.ComponentModel.ISupportInitialize)(this.ptbDrawing)).BeginInit();
            this.pnlImg.SuspendLayout();
            this.SuspendLayout();
            // 
            // lsvRegData
            // 
            this.lsvRegData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name,
            this.col_fileName});
            this.lsvRegData.FullRowSelect = true;
            this.lsvRegData.GridLines = true;
            this.lsvRegData.Location = new System.Drawing.Point(40, 170);
            this.lsvRegData.Name = "lsvRegData";
            this.lsvRegData.Size = new System.Drawing.Size(194, 486);
            this.lsvRegData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvRegData.TabIndex = 0;
            this.lsvRegData.UseCompatibleStateImageBehavior = false;
            this.lsvRegData.View = System.Windows.Forms.View.Details;
            this.lsvRegData.SelectedIndexChanged += new System.EventHandler(this.lsvRegData_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Text = "#code";
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 85;
            // 
            // col_fileName
            // 
            this.col_fileName.Text = "#filename";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(240, 127);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(151, 21);
            this.txtName.TabIndex = 2;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(90, 127);
            this.txtCode.MaxLength = 4;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(69, 21);
            this.txtCode.TabIndex = 2;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(40, 130);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(35, 12);
            this.lblCode.TabIndex = 3;
            this.lblCode.Text = "#코드";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(187, 130);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(35, 12);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "#이름";
            // 
            // ptbDrawing
            // 
            this.ptbDrawing.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ptbDrawing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ptbDrawing.Location = new System.Drawing.Point(4, 3);
            this.ptbDrawing.Name = "ptbDrawing";
            this.ptbDrawing.Size = new System.Drawing.Size(640, 480);
            this.ptbDrawing.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbDrawing.TabIndex = 4;
            this.ptbDrawing.TabStop = false;
            this.ptbDrawing.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ptbDrawing_MouseClick);
            // 
            // pnlImg
            // 
            this.pnlImg.AutoScroll = true;
            this.pnlImg.Controls.Add(this.ptbDrawing);
            this.pnlImg.Location = new System.Drawing.Point(235, 170);
            this.pnlImg.Name = "pnlImg";
            this.pnlImg.Size = new System.Drawing.Size(648, 489);
            this.pnlImg.TabIndex = 5;
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(696, 126);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 43;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnModify
            // 
            this.btnModify.AccessibleDescription = "";
            this.btnModify.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnModify.ButtonText = "#변경";
            this.btnModify.ButtonTextColor = System.Drawing.Color.White;
            this.btnModify.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnModify.Location = new System.Drawing.Point(600, 126);
            this.btnModify.Name = "btnModify";
            this.btnModify.Size = new System.Drawing.Size(90, 25);
            this.btnModify.TabIndex = 42;
            this.btnModify.Click += new System.EventHandler(this.btnModify_Click);
            // 
            // btnGetImg
            // 
            this.btnGetImg.AccessibleDescription = "";
            this.btnGetImg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnGetImg.ButtonText = "#이미지 지정";
            this.btnGetImg.ButtonTextColor = System.Drawing.Color.White;
            this.btnGetImg.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnGetImg.Location = new System.Drawing.Point(397, 126);
            this.btnGetImg.Name = "btnGetImg";
            this.btnGetImg.Size = new System.Drawing.Size(90, 25);
            this.btnGetImg.TabIndex = 45;
            this.btnGetImg.Click += new System.EventHandler(this.btnGetImg_Click);
            // 
            // btnRegist
            // 
            this.btnRegist.AccessibleDescription = "";
            this.btnRegist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnRegist.ButtonText = "#등록";
            this.btnRegist.ButtonTextColor = System.Drawing.Color.White;
            this.btnRegist.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnRegist.Location = new System.Drawing.Point(504, 126);
            this.btnRegist.Name = "btnRegist";
            this.btnRegist.Size = new System.Drawing.Size(90, 25);
            this.btnRegist.TabIndex = 44;
            this.btnRegist.Click += new System.EventHandler(this.btnRegist_Click);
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
            this.btnClose.Location = new System.Drawing.Point(792, 126);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 43;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // RegTerminalDrawingFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "해당된 단말기 위치를 지정합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(841, 65);
            this.ClientSize = new System.Drawing.Size(921, 687);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnModify);
            this.Controls.Add(this.btnGetImg);
            this.Controls.Add(this.btnRegist);
            this.Controls.Add(this.pnlImg);
            this.Controls.Add(this.lsvRegData);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.txtName);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "RegTerminalDrawingFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RegTerminalDrawingFm";
            this.Controls.SetChildIndex(this.txtName, 0);
            this.Controls.SetChildIndex(this.txtCode, 0);
            this.Controls.SetChildIndex(this.lblCode, 0);
            this.Controls.SetChildIndex(this.lblName, 0);
            this.Controls.SetChildIndex(this.lsvRegData, 0);
            this.Controls.SetChildIndex(this.pnlImg, 0);
            this.Controls.SetChildIndex(this.btnRegist, 0);
            this.Controls.SetChildIndex(this.btnGetImg, 0);
            this.Controls.SetChildIndex(this.btnModify, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            ((System.ComponentModel.ISupportInitialize)(this.ptbDrawing)).EndInit();
            this.pnlImg.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox ptbDrawing;
        private System.Windows.Forms.ListView lsvRegData;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Panel pnlImg;
        private System.Windows.Forms.ColumnHeader col_fileName;
        private unis.controls.ColorButton btnDelete;
        private unis.controls.ColorButton btnModify;
        private unis.controls.ColorButton btnGetImg;
        private unis.controls.ColorButton btnRegist;
        private unis.controls.ColorButton btnClose;
    }
}