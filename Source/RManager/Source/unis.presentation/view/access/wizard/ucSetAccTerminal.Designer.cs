namespace unis.presentation.view.access.wizard
{
    partial class ucSetAccTerminal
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
            this.lsvTerminal = new unis.controls.ListViewEx();
            this.col_check = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_id = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_access = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblAccTerminal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lsvTerminal
            // 
            this.lsvTerminal.CheckBoxes = true;
            this.lsvTerminal.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_check,
            this.col_id,
            this.col_name,
            this.col_access});
            this.lsvTerminal.CurRectSize = new System.Drawing.Rectangle(0, 0, 0, 0);
            this.lsvTerminal.FullRowSelect = true;
            this.lsvTerminal.GridLines = true;
            this.lsvTerminal.GridLinesColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(244)))));
            this.lsvTerminal.Location = new System.Drawing.Point(16, 26);
            this.lsvTerminal.Message = null;
            this.lsvTerminal.Name = "lsvTerminal";
            this.lsvTerminal.Size = new System.Drawing.Size(618, 270);
            this.lsvTerminal.SortList = true;
            this.lsvTerminal.TabIndex = 1;
            this.lsvTerminal.UseCompatibleStateImageBehavior = false;
            this.lsvTerminal.View = System.Windows.Forms.View.Details;
            // 
            // col_id
            // 
            this.col_id.Text = "#아이디";
            this.col_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_id.Width = 100;
            // 
            // col_name
            // 
            this.col_name.Text = "#이름";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 100;
            // 
            // col_access
            // 
            this.col_access.Text = "#출입 구역";
            this.col_access.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_access.Width = 100;
            // 
            // lblAccTerminal
            // 
            this.lblAccTerminal.AutoSize = true;
            this.lblAccTerminal.Location = new System.Drawing.Point(14, 11);
            this.lblAccTerminal.Name = "lblAccTerminal";
            this.lblAccTerminal.Size = new System.Drawing.Size(137, 12);
            this.lblAccTerminal.TabIndex = 2;
            this.lblAccTerminal.Text = "출입 가능한 단말기 선택";
            // 
            // ucSetAccTerminal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblAccTerminal);
            this.Controls.Add(this.lsvTerminal);
            this.Name = "ucSetAccTerminal";
            this.Size = new System.Drawing.Size(650, 310);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColumnHeader col_check;
        private System.Windows.Forms.ColumnHeader col_id;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.ColumnHeader col_access;
        private System.Windows.Forms.Label lblAccTerminal;
        public unis.controls.ListViewEx lsvTerminal;
    }
}
