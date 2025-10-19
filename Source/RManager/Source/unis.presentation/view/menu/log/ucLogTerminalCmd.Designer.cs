namespace unis.presentation.view.menu
{
    partial class ucLogTerminalCmd
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.col_userID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_command = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_dataLen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_index = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_terminalID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lsvData = new unis.controls.ListViewEx();
            this.col_date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_clientID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_retry = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.btnSearch = new unis.controls.ColorButton();
            this.btnDelete = new unis.controls.ColorButton();
            this.SuspendLayout();
            // 
            // col_userID
            // 
            this.col_userID.Text = "#작업 내용";
            this.col_userID.Width = 100;
            // 
            // col_command
            // 
            this.col_command.Width = 120;
            // 
            // col_type
            // 
            this.col_type.Width = 100;
            // 
            // col_dataLen
            // 
            this.col_dataLen.Width = 100;
            // 
            // col_index
            // 
            this.col_index.Text = "#작업 대상";
            this.col_index.Width = 80;
            // 
            // col_terminalID
            // 
            this.col_terminalID.Text = "#작업 분류";
            this.col_terminalID.Width = 146;
            // 
            // lsvData
            // 
            this.lsvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lsvData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_date,
            this.col_clientID,
            this.col_terminalID,
            this.col_index,
            this.col_userID,
            this.col_command,
            this.col_type,
            this.col_dataLen,
            this.col_retry});
            this.lsvData.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvData.FullRowSelect = true;
            this.lsvData.GridLines = true;
            this.lsvData.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvData.Location = new System.Drawing.Point(3, 50);
            this.lsvData.Message = "There are no items to show in this view";
            this.lsvData.Name = "lsvData";
            this.lsvData.Size = new System.Drawing.Size(932, 446);
            this.lsvData.SortList = true;
            this.lsvData.TabIndex = 29;
            this.lsvData.UseCompatibleStateImageBehavior = false;
            this.lsvData.View = System.Windows.Forms.View.Details;
            // 
            // col_date
            // 
            this.col_date.Text = "#지정 날짜";
            this.col_date.Width = 140;
            // 
            // col_clientID
            // 
            this.col_clientID.Text = "#아이디";
            this.col_clientID.Width = 100;
            // 
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 5000;
            this.toolTip.InitialDelay = 100;
            this.toolTip.ReshowDelay = 100;
            // 
            // btnSearch
            // 
            this.btnSearch.AccessibleDescription = "";
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(70)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(60)))), ((int)(((byte)(123)))));
            this.btnSearch.ButtonText = "#조회";
            this.btnSearch.ButtonTextColor = System.Drawing.Color.White;
            this.btnSearch.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnSearch.Location = new System.Drawing.Point(749, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 25);
            this.btnSearch.TabIndex = 48;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AccessibleDescription = "";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this.btnDelete.ButtonText = "#삭제";
            this.btnDelete.ButtonTextColor = System.Drawing.Color.White;
            this.btnDelete.ButtonTextDownColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(205)))), ((int)(((byte)(25)))));
            this.btnDelete.Location = new System.Drawing.Point(845, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 25);
            this.btnDelete.TabIndex = 47;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // ucLogTerminalCmd
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lsvData);
            this.Name = "ucLogTerminalCmd";
            this.Size = new System.Drawing.Size(940, 500);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ColumnHeader col_userID;
        private System.Windows.Forms.ColumnHeader col_command;
        private System.Windows.Forms.ColumnHeader col_type;
        private System.Windows.Forms.ColumnHeader col_dataLen;
        private System.Windows.Forms.ColumnHeader col_index;
        private System.Windows.Forms.ColumnHeader col_terminalID;
        private unis.controls.ListViewEx lsvData;
        private System.Windows.Forms.ColumnHeader col_date;
        private System.Windows.Forms.ColumnHeader col_clientID;
        private System.Windows.Forms.ColumnHeader col_retry;
        private System.Windows.Forms.ToolTip toolTip;
        private unis.controls.ColorButton btnSearch;
        private unis.controls.ColorButton btnDelete;
    }
}
