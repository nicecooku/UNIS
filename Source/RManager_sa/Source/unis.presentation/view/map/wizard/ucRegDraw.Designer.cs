namespace unis.presentation.view.map
{
    partial class ucRegDraw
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
            this.lsvRegData = new System.Windows.Forms.ListView();
            this.col_code = new System.Windows.Forms.ColumnHeader();
            this.col_name = new System.Windows.Forms.ColumnHeader();
            this.col_fileName = new System.Windows.Forms.ColumnHeader();
            this.pnlDrawing = new unis.controls.PanelEx();
            this.SuspendLayout();
            // 
            // lsvRegData
            // 
            this.lsvRegData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.lsvRegData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name,
            this.col_fileName});
            this.lsvRegData.FullRowSelect = true;
            this.lsvRegData.GridLines = true;
            this.lsvRegData.Location = new System.Drawing.Point(5, 5);
            this.lsvRegData.MultiSelect = false;
            this.lsvRegData.Name = "lsvRegData";
            this.lsvRegData.Size = new System.Drawing.Size(169, 480);
            this.lsvRegData.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsvRegData.TabIndex = 2;
            this.lsvRegData.UseCompatibleStateImageBehavior = false;
            this.lsvRegData.View = System.Windows.Forms.View.Details;
            this.lsvRegData.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lsvRegData_ItemDrag);
            // 
            // col_code
            // 
            this.col_code.Text = "#code";
            // 
            // col_name
            // 
            this.col_name.Text = "#name";
            this.col_name.Width = 99;
            // 
            // col_fileName
            // 
            this.col_fileName.Text = "#filename";
            // 
            // pnlDrawing
            // 
            this.pnlDrawing.AllowDrop = true;
            this.pnlDrawing.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pnlDrawing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlDrawing.DoubleBuffered = true;
            this.pnlDrawing.Location = new System.Drawing.Point(180, 5);
            this.pnlDrawing.Name = "pnlDrawing";
            this.pnlDrawing.ShowScrollbar = false;
            this.pnlDrawing.Size = new System.Drawing.Size(640, 480);
            this.pnlDrawing.TabIndex = 15;
            this.pnlDrawing.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDrawing_Paint);
            this.pnlDrawing.DragOver += new System.Windows.Forms.DragEventHandler(this.pnlDrawing_DragOver);
            this.pnlDrawing.DragDrop += new System.Windows.Forms.DragEventHandler(this.pnlDrawing_DragDrop);
            this.pnlDrawing.DragLeave += new System.EventHandler(this.pnlDrawing_DragLeave);
            this.pnlDrawing.DragEnter += new System.Windows.Forms.DragEventHandler(this.pnlDrawing_DragEnter);
            // 
            // ucRegDraw
            // 
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlDrawing);
            this.Controls.Add(this.lsvRegData);
            this.Name = "ucRegDraw";
            this.Size = new System.Drawing.Size(825, 490);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView lsvRegData;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_fileName;
        public unis.controls.PanelEx pnlDrawing;
    }
}
