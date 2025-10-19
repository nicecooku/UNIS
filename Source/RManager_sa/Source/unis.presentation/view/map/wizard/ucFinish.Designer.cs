namespace unis.presentation.view.map
{
    partial class ucFinish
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
            this.grbMapList = new System.Windows.Forms.GroupBox();
            this.lsvMap = new System.Windows.Forms.ListView();
            this.col_code = new System.Windows.Forms.ColumnHeader();
            this.col_name = new System.Windows.Forms.ColumnHeader();
            this.grbTerminalLocation = new System.Windows.Forms.GroupBox();
            this.lsvTerminal = new System.Windows.Forms.ListView();
            this.col_mapCode = new System.Windows.Forms.ColumnHeader();
            this.col_tid = new System.Windows.Forms.ColumnHeader();
            this.grbMapList.SuspendLayout();
            this.grbTerminalLocation.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbMapList
            // 
            this.grbMapList.Controls.Add(this.lsvMap);
            this.grbMapList.Location = new System.Drawing.Point(9, 11);
            this.grbMapList.Name = "grbMapList";
            this.grbMapList.Size = new System.Drawing.Size(400, 470);
            this.grbMapList.TabIndex = 0;
            this.grbMapList.TabStop = false;
            this.grbMapList.Text = "#이미지 맵";
            // 
            // lsvMap
            // 
            this.lsvMap.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMap.FullRowSelect = true;
            this.lsvMap.GridLines = true;
            this.lsvMap.Location = new System.Drawing.Point(3, 17);
            this.lsvMap.Name = "lsvMap";
            this.lsvMap.Size = new System.Drawing.Size(394, 450);
            this.lsvMap.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvMap.TabIndex = 0;
            this.lsvMap.UseCompatibleStateImageBehavior = false;
            this.lsvMap.View = System.Windows.Forms.View.Details;
            // 
            // col_code
            // 
            this.col_code.Width = 88;
            // 
            // col_name
            // 
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 167;
            // 
            // grbTerminalLocation
            // 
            this.grbTerminalLocation.Controls.Add(this.lsvTerminal);
            this.grbTerminalLocation.Location = new System.Drawing.Point(415, 11);
            this.grbTerminalLocation.Name = "grbTerminalLocation";
            this.grbTerminalLocation.Size = new System.Drawing.Size(400, 470);
            this.grbTerminalLocation.TabIndex = 0;
            this.grbTerminalLocation.TabStop = false;
            this.grbTerminalLocation.Text = "#단말기 위치";
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_mapCode,
            this.col_tid});
            this.lsvTerminal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.Location = new System.Drawing.Point(3, 17);
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(394, 450);
            this.lsvTerminal.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvTerminal.TabIndex = 0;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // col_mapCode
            // 
            this.col_mapCode.Width = 97;
            // 
            // col_tid
            // 
            this.col_tid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_tid.Width = 165;
            // 
            // ucFinish
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grbTerminalLocation);
            this.Controls.Add(this.grbMapList);
            this.Name = "ucFinish";
            this.Size = new System.Drawing.Size(825, 490);
            this.grbMapList.ResumeLayout(false);
            this.grbTerminalLocation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbMapList;
        private System.Windows.Forms.ListView lsvMap;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.GroupBox grbTerminalLocation;
        private System.Windows.Forms.ListView lsvTerminal;
        private System.Windows.Forms.ColumnHeader col_mapCode;
        private System.Windows.Forms.ColumnHeader col_tid;
    }
}
