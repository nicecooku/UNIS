namespace unis.presentation.view.access.wizard
{
    partial class ucSetTimezone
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
            unis.controls.GradientModeLineColor gradientModeLineColor1 = new unis.controls.GradientModeLineColor();
            unis.controls.LineValue lineValue1 = new unis.controls.LineValue();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSetTimezone));
            this.lsvTimezone = new System.Windows.Forms.ListView();
            this.col_code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.col_name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ucTimeLine = new unis.controls.ucTimeLine();
            this.lblSetTime = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lsvTimezone
            // 
            this.lsvTimezone.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.col_code,
            this.col_name});
            this.lsvTimezone.FullRowSelect = true;
            this.lsvTimezone.GridLines = true;
            this.lsvTimezone.Location = new System.Drawing.Point(29, 24);
            this.lsvTimezone.MultiSelect = false;
            this.lsvTimezone.Name = "lsvTimezone";
            this.lsvTimezone.Size = new System.Drawing.Size(587, 195);
            this.lsvTimezone.TabIndex = 7;
            this.lsvTimezone.UseCompatibleStateImageBehavior = false;
            this.lsvTimezone.View = System.Windows.Forms.View.Details;
            this.lsvTimezone.SelectedIndexChanged += new System.EventHandler(this.lsvTimezone_SelectedIndexChanged);
            // 
            // col_code
            // 
            this.col_code.Text = "Code";
            this.col_code.Width = 89;
            // 
            // col_name
            // 
            this.col_name.Text = "Name";
            this.col_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.col_name.Width = 450;
            // 
            // ucTimeLine
            // 
            this.ucTimeLine.BackColor = System.Drawing.Color.White;
            this.ucTimeLine.Cursor = System.Windows.Forms.Cursors.VSplit;
            this.ucTimeLine.IntervalDisplay = true;
            this.ucTimeLine.IsSetAllow = false;
            gradientModeLineColor1.GradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            gradientModeLineColor1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            gradientModeLineColor1.GradientStartColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(255)))));
            gradientModeLineColor1.Name = null;
            this.ucTimeLine.LineColors = new unis.controls.GradientModeLineColor[] {
        gradientModeLineColor1};
            lineValue1.ColorIndex = 0;
            lineValue1.Rect = new System.Drawing.RectangleF[] {
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect1"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect2"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect3"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect4"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect5"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect6"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect7"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect8"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect9"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect10"))),
        ((System.Drawing.RectangleF)(resources.GetObject("lineValue1.Rect11")))};
            this.ucTimeLine.LineValues = new unis.controls.LineValue[] {
        lineValue1};
            this.ucTimeLine.Location = new System.Drawing.Point(29, 252);
            this.ucTimeLine.Margin = new System.Windows.Forms.Padding(2);
            this.ucTimeLine.Name = "ucTimeLine";
            this.ucTimeLine.OutLineDisplay = true;
            this.ucTimeLine.RectColor = System.Drawing.Color.WhiteSmoke;
            this.ucTimeLine.Size = new System.Drawing.Size(587, 44);
            this.ucTimeLine.SplitColor = System.Drawing.Color.Silver;
            this.ucTimeLine.TabIndex = 2;
            this.ucTimeLine.TimeCount = 12;
            this.ucTimeLine.TimeDisplay = true;
            this.ucTimeLine.UnitTime = 60;
            // 
            // lblSetTime
            // 
            this.lblSetTime.AutoSize = true;
            this.lblSetTime.Location = new System.Drawing.Point(29, 235);
            this.lblSetTime.Name = "lblSetTime";
            this.lblSetTime.Size = new System.Drawing.Size(63, 12);
            this.lblSetTime.TabIndex = 8;
            this.lblSetTime.Text = "#시간 설정";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "TimeZone List";
            // 
            // ucSetTimezone
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblSetTime);
            this.Controls.Add(this.lsvTimezone);
            this.Controls.Add(this.ucTimeLine);
            this.Name = "ucSetTimezone";
            this.Size = new System.Drawing.Size(650, 310);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private controls.ucTimeLine ucTimeLine;
        private System.Windows.Forms.ListView lsvTimezone;
        private System.Windows.Forms.ColumnHeader col_code;
        private System.Windows.Forms.ColumnHeader col_name;
        private System.Windows.Forms.Label lblSetTime;
        private System.Windows.Forms.Label label1;

    }
}
