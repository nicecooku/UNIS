namespace unis.presentation.view.menu
{
    partial class SearchTerminalDataFm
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
            this.components = new System.ComponentModel.Container();
            this.cbbTarget = new System.Windows.Forms.ComboBox();
            this.lblTarget = new System.Windows.Forms.Label();
            this.lblFind = new System.Windows.Forms.Label();
            this.btnClose = new unis.controls.ColorButton();
            this.btnSaveFile = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.lsvData = new unis.controls.ListViewEx();
            this.timer_event = new System.Windows.Forms.Timer(this.components);
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.picTerminal = new System.Windows.Forms.PictureBox();
            this.lsvTerminal = new System.Windows.Forms.ListView();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblDetail = new System.Windows.Forms.Label();
            this.cbbDetail = new unis.controls.ComboBoxEx();
            ((System.ComponentModel.ISupportInitialize)(this.picTerminal)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbTarget
            // 
            this.cbbTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTarget.FormattingEnabled = true;
            this.cbbTarget.Location = new System.Drawing.Point(138, 143);
            this.cbbTarget.Name = "cbbTarget";
            this.cbbTarget.Size = new System.Drawing.Size(156, 20);
            this.cbbTarget.TabIndex = 8;
            this.cbbTarget.SelectedIndexChanged += new System.EventHandler(this.cbbTarget_SelectedIndexChanged);
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(43, 147);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(63, 12);
            this.lblTarget.TabIndex = 11;
            this.lblTarget.Text = "#조건 지정";
            // 
            // lblFind
            // 
            this.lblFind.AutoSize = true;
            this.lblFind.Location = new System.Drawing.Point(559, 147);
            this.lblFind.Name = "lblFind";
            this.lblFind.Size = new System.Drawing.Size(35, 12);
            this.lblFind.TabIndex = 12;
            this.lblFind.Text = "#찾기";
            this.lblFind.Click += new System.EventHandler(this.lblFind_Click);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(114)))), ((int)(((byte)(114)))), ((int)(((byte)(116)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(869, 160);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 63;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.AccessibleDescription = "";
            this.btnSaveFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonText = "#파일 저장";
            this.btnSaveFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSaveFile.Location = new System.Drawing.Point(869, 129);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(90, 25);
            this.btnSaveFile.TabIndex = 62;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(773, 129);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 64;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.CheckBoxes = true;
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.White;
            this.lsvData.Location = new System.Drawing.Point(40, 191);
            this.lsvData.Message = null;
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(921, 426);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 65;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // timer_event
            // 
            this.timer_event.Interval = 10000;
            this.timer_event.Tick += new System.EventHandler(this.timer_event_Tick);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(38, 622);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(41, 12);
            this.lblStatus.TabIndex = 66;
            this.lblStatus.Text = "Ready";
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(605, 143);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(147, 21);
            this.txtFind.TabIndex = 67;
            this.txtFind.TextChanged += new System.EventHandler(this.txtFind_TextChanged);
            // 
            // picTerminal
            // 
            this.picTerminal.BackColor = System.Drawing.Color.Transparent;
            this.picTerminal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picTerminal.Image = global::unis.presentation.Properties.Resources.AC6000;
            this.picTerminal.Location = new System.Drawing.Point(763, 167);
            this.picTerminal.Name = "picTerminal";
            this.picTerminal.Size = new System.Drawing.Size(29, 18);
            this.picTerminal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picTerminal.TabIndex = 68;
            this.picTerminal.TabStop = false;
            this.picTerminal.Visible = false;
            this.picTerminal.Click += new System.EventHandler(this.picTerminal_Click);
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_status});
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.Location = new System.Drawing.Point(718, 200);
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(230, 332);
            this.lsvTerminal.TabIndex = 69;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            this.lsvTerminal.Visible = false;
            // 
            // col_check
            // 
            this.col_check.Width = 37;
            // 
            // col_name
            // 
            this.col_name.Text = "ColumnHeader";
            // 
            // lblDetail
            // 
            this.lblDetail.AutoSize = true;
            this.lblDetail.Location = new System.Drawing.Point(299, 147);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(59, 12);
            this.lblDetail.TabIndex = 71;
            this.lblDetail.Text = "#세부지정";
            // 
            // cbbDetail
            // 
            this.cbbDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDetail.FormattingEnabled = true;
            this.cbbDetail.Location = new System.Drawing.Point(399, 143);
            this.cbbDetail.Name = "cbbDetail";
            this.cbbDetail.Size = new System.Drawing.Size(156, 20);
            this.cbbDetail.TabIndex = 70;
            // 
            // SearchTerminalDataFm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BasicStyleTopSize = new System.Drawing.Size(920, 60);
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.lblDetail);
            this.Controls.Add(this.cbbDetail);
            this.Controls.Add(this.lsvTerminal);
            this.Controls.Add(this.picTerminal);
            this.Controls.Add(this.txtFind);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lsvData);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveFile);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cbbTarget);
            this.Controls.Add(this.lblTarget);
            this.Controls.Add(this.lblFind);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "SearchTerminalDataFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchTerminalDataFm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SearchTerminalDataFm_FormClosing);
            this.Load += new System.EventHandler(this.SearchTerminalDataFm_Load);
            this.Controls.SetChildIndex(this.lblFind, 0);
            this.Controls.SetChildIndex(this.lblTarget, 0);
            this.Controls.SetChildIndex(this.cbbTarget, 0);
            this.Controls.SetChildIndex(this.btnSearch, 0);
            this.Controls.SetChildIndex(this.btnSaveFile, 0);
            this.Controls.SetChildIndex(this.btnClose, 0);
            this.Controls.SetChildIndex(this.lsvData, 0);
            this.Controls.SetChildIndex(this.lblStatus, 0);
            this.Controls.SetChildIndex(this.txtFind, 0);
            this.Controls.SetChildIndex(this.picTerminal, 0);
            this.Controls.SetChildIndex(this.lsvTerminal, 0);
            this.Controls.SetChildIndex(this.cbbDetail, 0);
            this.Controls.SetChildIndex(this.lblDetail, 0);
            ((System.ComponentModel.ISupportInitialize)(this.picTerminal)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbTarget;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.Label lblFind;
        private controls.ColorButton btnClose;
        private controls.ColorButton btnSaveFile;
        private controls.ColorButton btnSearch;
        private controls.ListViewEx lsvData;
        private System.Windows.Forms.Timer timer_event;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtFind;
        private System.Windows.Forms.PictureBox picTerminal;
        private System.Windows.Forms.ListView lsvTerminal;
        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_status;
        private System.Windows.Forms.Label lblDetail;
        private unis.controls.ComboBoxEx cbbDetail;
    }
}