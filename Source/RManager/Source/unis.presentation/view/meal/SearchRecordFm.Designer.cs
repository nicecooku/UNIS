namespace unis.presentation.view.meal
{
    partial class SearchRecordFm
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
            this.btnClose = new unis.controls.ColorButton();
            this.btnSearch = new unis.controls.ColorButton();
            this.btnSaveFile = new unis.controls.ColorButton();
            this.cbResult = new unis.controls.ComboBoxEx();
            this.cbDetail2 = new unis.controls.ComboBoxEx();
            this.cbMealType = new unis.controls.ComboBoxEx();
            this.cbPost = new unis.controls.ComboBoxEx();
            this.cbOffice = new unis.controls.ComboBoxEx();
            this.cbDetail1 = new unis.controls.ComboBoxEx();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.lbResult = new System.Windows.Forms.Label();
            this.lbPost = new System.Windows.Forms.Label();
            this.lbDetail2 = new System.Windows.Forms.Label();
            this.lbOffice = new System.Windows.Forms.Label();
            this.lbMealType = new System.Windows.Forms.Label();
            this.lbDetail1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbPeriod = new System.Windows.Forms.Label();
            this.lsvResult = new unis.controls.ListViewEx();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtFind = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClose.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(124)))), ((int)(((byte)(126)))));
            this.btnClose.ButtonText = "#닫기";
            this.btnClose.ButtonTextColor = System.Drawing.Color.White;
            this.btnClose.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnClose.Location = new System.Drawing.Point(825, 43);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 25);
            this.btnClose.TabIndex = 51;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#찾기";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(729, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 35;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.AccessibleDescription = "";
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSaveFile.ButtonText = "#파일로 저장";
            this.btnSaveFile.ButtonTextColor = System.Drawing.Color.White;
            this.btnSaveFile.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSaveFile.Location = new System.Drawing.Point(825, 12);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(90, 25);
            this.btnSaveFile.TabIndex = 33;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // cbResult
            // 
            this.cbResult.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbResult.FormattingEnabled = true;
            this.cbResult.Location = new System.Drawing.Point(374, 81);
            this.cbResult.Name = "cbResult";
            this.cbResult.Size = new System.Drawing.Size(159, 20);
            this.cbResult.TabIndex = 2;
            // 
            // cbDetail2
            // 
            this.cbDetail2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDetail2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDetail2.FormattingEnabled = true;
            this.cbDetail2.Location = new System.Drawing.Point(374, 55);
            this.cbDetail2.Name = "cbDetail2";
            this.cbDetail2.Size = new System.Drawing.Size(159, 20);
            this.cbDetail2.TabIndex = 2;
            // 
            // cbMealType
            // 
            this.cbMealType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMealType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbMealType.FormattingEnabled = true;
            this.cbMealType.Location = new System.Drawing.Point(120, 81);
            this.cbMealType.Name = "cbMealType";
            this.cbMealType.Size = new System.Drawing.Size(159, 20);
            this.cbMealType.TabIndex = 2;
            // 
            // cbPost
            // 
            this.cbPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPost.FormattingEnabled = true;
            this.cbPost.Location = new System.Drawing.Point(615, 55);
            this.cbPost.Name = "cbPost";
            this.cbPost.Size = new System.Drawing.Size(159, 20);
            this.cbPost.TabIndex = 2;
            // 
            // cbOffice
            // 
            this.cbOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOffice.FormattingEnabled = true;
            this.cbOffice.Location = new System.Drawing.Point(373, 55);
            this.cbOffice.Name = "cbOffice";
            this.cbOffice.Size = new System.Drawing.Size(159, 20);
            this.cbOffice.TabIndex = 2;
            // 
            // cbDetail1
            // 
            this.cbDetail1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDetail1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbDetail1.FormattingEnabled = true;
            this.cbDetail1.Location = new System.Drawing.Point(120, 55);
            this.cbDetail1.Name = "cbDetail1";
            this.cbDetail1.Size = new System.Drawing.Size(159, 20);
            this.cbDetail1.TabIndex = 2;
            this.cbDetail1.SelectedIndexChanged += new System.EventHandler(this.cbDetail1_SelectedIndexChanged);
            // 
            // dtEnd
            // 
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtEnd.Location = new System.Drawing.Point(312, 19);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.ShowCheckBox = true;
            this.dtEnd.Size = new System.Drawing.Size(159, 21);
            this.dtEnd.TabIndex = 1;
            // 
            // dtStart
            // 
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtStart.Location = new System.Drawing.Point(120, 19);
            this.dtStart.Name = "dtStart";
            this.dtStart.ShowCheckBox = true;
            this.dtStart.Size = new System.Drawing.Size(159, 21);
            this.dtStart.TabIndex = 1;
            // 
            // lbResult
            // 
            this.lbResult.AutoSize = true;
            this.lbResult.Location = new System.Drawing.Point(288, 84);
            this.lbResult.Name = "lbResult";
            this.lbResult.Size = new System.Drawing.Size(29, 12);
            this.lbResult.TabIndex = 0;
            this.lbResult.Text = "결과";
            // 
            // lbPost
            // 
            this.lbPost.AutoSize = true;
            this.lbPost.Location = new System.Drawing.Point(543, 59);
            this.lbPost.Name = "lbPost";
            this.lbPost.Size = new System.Drawing.Size(29, 12);
            this.lbPost.TabIndex = 0;
            this.lbPost.Text = "부서";
            // 
            // lbDetail2
            // 
            this.lbDetail2.AutoSize = true;
            this.lbDetail2.Location = new System.Drawing.Point(288, 59);
            this.lbDetail2.Name = "lbDetail2";
            this.lbDetail2.Size = new System.Drawing.Size(53, 12);
            this.lbDetail2.TabIndex = 0;
            this.lbDetail2.Text = "세부지정";
            // 
            // lbOffice
            // 
            this.lbOffice.AutoSize = true;
            this.lbOffice.Location = new System.Drawing.Point(288, 59);
            this.lbOffice.Name = "lbOffice";
            this.lbOffice.Size = new System.Drawing.Size(41, 12);
            this.lbOffice.TabIndex = 0;
            this.lbOffice.Text = "사업장";
            // 
            // lbMealType
            // 
            this.lbMealType.AutoSize = true;
            this.lbMealType.Location = new System.Drawing.Point(14, 84);
            this.lbMealType.Name = "lbMealType";
            this.lbMealType.Size = new System.Drawing.Size(29, 12);
            this.lbMealType.TabIndex = 0;
            this.lbMealType.Text = "식사";
            // 
            // lbDetail1
            // 
            this.lbDetail1.AutoSize = true;
            this.lbDetail1.Location = new System.Drawing.Point(14, 59);
            this.lbDetail1.Name = "lbDetail1";
            this.lbDetail1.Size = new System.Drawing.Size(53, 12);
            this.lbDetail1.TabIndex = 0;
            this.lbDetail1.Text = "기본지정";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(289, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "~";
            // 
            // lbPeriod
            // 
            this.lbPeriod.AutoSize = true;
            this.lbPeriod.Location = new System.Drawing.Point(14, 25);
            this.lbPeriod.Name = "lbPeriod";
            this.lbPeriod.Size = new System.Drawing.Size(53, 12);
            this.lbPeriod.TabIndex = 0;
            this.lbPeriod.Text = "기간지정";
            // 
            // lsvResult
            // 
            this.lsvResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvResult.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvResult.FullRowSelect = true;
            this.lsvResult.GridLines = true;
            this.lsvResult.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvResult.Location = new System.Drawing.Point(40, 277);
            this.lsvResult.Message = null;
            this.lsvResult.Name = "lsvResult";
            this.lsvResult.Size = new System.Drawing.Size(921, 401);
            this.lsvResult.SortList = true;
            this.lsvResult.TabIndex = 9;
            this.lsvResult.UseCompatibleStateImageBehavior = false;
            this.lsvResult.View = System.Windows.Forms.View.Details;
            // 
            // txtResult
            // 
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResult.Location = new System.Drawing.Point(40, 250);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(921, 21);
            this.txtResult.TabIndex = 10;
            this.txtResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.txtFind);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Controls.Add(this.btnSaveFile);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.lbPeriod);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cbResult);
            this.panel1.Controls.Add(this.lbDetail1);
            this.panel1.Controls.Add(this.cbDetail2);
            this.panel1.Controls.Add(this.lbMealType);
            this.panel1.Controls.Add(this.cbMealType);
            this.panel1.Controls.Add(this.lbOffice);
            this.panel1.Controls.Add(this.cbPost);
            this.panel1.Controls.Add(this.lbDetail2);
            this.panel1.Controls.Add(this.cbOffice);
            this.panel1.Controls.Add(this.lbPost);
            this.panel1.Controls.Add(this.cbDetail1);
            this.panel1.Controls.Add(this.lbResult);
            this.panel1.Controls.Add(this.dtEnd);
            this.panel1.Controls.Add(this.dtStart);
            this.panel1.Location = new System.Drawing.Point(40, 125);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(920, 122);
            this.panel1.TabIndex = 11;
            // 
            // txtFind
            // 
            this.txtFind.Location = new System.Drawing.Point(615, 55);
            this.txtFind.Name = "txtFind";
            this.txtFind.Size = new System.Drawing.Size(124, 21);
            this.txtFind.TabIndex = 58;
            this.txtFind.TextChanged += new System.EventHandler(this.txtFind_TextChanged);
            // 
            // SearchRecordFm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BasicStyleMessage = "사용자가 선택한 조회 조건에 따라 식수기록을 조회합니다.";
            this.BasicStyleTopSize = new System.Drawing.Size(920, 65);
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lsvResult);
            this.Font = new System.Drawing.Font("굴림", 9F);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.IsResize = true;
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "SearchRecordFm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SearchRecordFm";
            this.Move += new System.EventHandler(this.SearchRecordFm_Move);
            this.Resize += new System.EventHandler(this.SearchRecordFm_Resize);
            this.Controls.SetChildIndex(this.lsvResult, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private unis.controls.ComboBoxEx cbDetail2;
        private unis.controls.ComboBoxEx cbDetail1;
        private System.Windows.Forms.Label lbDetail2;
        private System.Windows.Forms.Label lbDetail1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbPeriod;
        private unis.controls.ComboBoxEx cbResult;
        private unis.controls.ComboBoxEx cbMealType;
        private unis.controls.ComboBoxEx cbPost;
        private unis.controls.ComboBoxEx cbOffice;
        private System.Windows.Forms.Label lbResult;
        private System.Windows.Forms.Label lbPost;
        private System.Windows.Forms.Label lbOffice;
        private System.Windows.Forms.Label lbMealType;
        private unis.controls.ListViewEx lsvResult;
        private System.Windows.Forms.TextBox txtResult;
        public System.Windows.Forms.DateTimePicker dtEnd;
        public System.Windows.Forms.DateTimePicker dtStart;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnSaveFile;
        private unis.controls.ColorButton btnClose;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtFind;
    }
}